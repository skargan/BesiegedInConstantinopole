"""V51 campaign balance survey. See Documentation/BALANCE-RUNS.md."""
import argparse
import base64
from collections import Counter, defaultdict
from concurrent.futures import FIRST_COMPLETED, ThreadPoolExecutor, wait
from contextlib import contextmanager
from itertools import combinations, zip_longest
import json
from pathlib import Path
import random
import statistics
import sys
import time
import uuid
import headless as h

PANEL = Path(__file__).with_name("balance")/"balance-20-v1.json"
FOCUSES = ["Fortifications and Artillery","Mobilisation","War Economy","Faith and Unity","Diplomacy and Spycraft"]
POLICIES = ["baseline", "focus-aware", "historian"]

def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))

def lines(path):
    with path.open(encoding="utf-8-sig") as src:
        for line in src:
            if line.strip():
                yield json.loads(line)

def emit(stream,record):
    stream.write(json.dumps(record,ensure_ascii=False,separators=(",",":"))+"\n")

def matrix(args):
    seeds=read(PANEL)
    panel=PANEL.stem
    if args.seeds:
        seeds=[int(s.strip()) for s in args.seeds.split(",")]
        panel="explicit"
    elif args.master_seed is not None:
        seeds=random.Random(args.master_seed).sample(range(1,2**31),20)
        panel="generated"
    if len(seeds)!=len(set(seeds)) or any(not 0<=s<2**31 for s in seeds):
        raise ValueError("Seeds must be distinct nonnegative 32-bit integers")
    focuses=range(5) if args.focus is None else [args.focus]
    cases=[dict(seed=s,focus=f,route=args.route,difficulty="Normal",policy=args.policy)
           for s in seeds for f in focuses]
    for i,c in enumerate(cases,1):c["run"]=f"{i:03}"
    return dict(type="batch",format=1,panel=panel,master_seed=args.master_seed,seeds=seeds,cases=cases)

def records(folder,case,result):
    actions=defaultdict(list)
    for row in h.rows(folder/"trace.csv"):
        if row["kind"] not in ("turn","start"):
            actions[int(row["turn"])].append([row["node"],row["kind"],row["detail"]])
    samples=folder/"samples.jsonl"
    raw=[]
    if samples.exists():
        with samples.open(encoding="utf-8-sig") as src:
            for line in src:
                try:raw.append(json.loads(line))
                except json.JSONDecodeError:
                    if result["status"]=="passed" or line.endswith("\n"):raise
                    break  # interrupted mid-record; retain the preceding complete turn
    turns=[s for s in raw if s["id"]!="final"]
    final=next((s for s in raw if s["id"]=="final"),None)
    actual=next((s["focus"] for s in raw if s["turn"]>0),None)
    route=("siege" if turns[0]["siege"] else "normal") if turns else None
    status=result["status"]
    issues=list(result["issues"])
    if status=="passed" and (not final or actual!=case["focus"] or route!=case["route"]):
        status="failed"
        issues.append(dict(issue="settings-or-final-state",actual_focus=actual,actual_route=route))
    yield dict(type="run",**case,actual_focus=actual,actual_route=route,
               difficulty_evidence="V51 Normal start handler; sole enabled difficulty")
    stats={}
    zeros=set()
    opportunities=Counter(action[2].rsplit(" ",1)[-1] for turn in actions.values() for action in turn if action[1]=="focus-option")
    for sample in raw:
        for change in sample["changes"]:
            if change["value"]=="":stats.pop(change["field"],None)
            else:stats[change["field"]]=change["value"]
        if sample["siege"]:
            zeros.update(k for k in ("iMoney","iProvisions","iMaterials","iInfantry","iArchers") if int(stats.get(k,0))==0)
        yield dict(type="terminal-state" if sample["id"]=="final" else "turn",
                   run=case["run"],**sample,actions=actions.pop(sample["turn"],[]))
    for turn,remaining in sorted(actions.items()):
        yield dict(type="partial-actions",run=case["run"],turn=turn,actions=remaining)
    ledger=h.rows(folder/"runs.csv")
    cause=ledger[0]["end"].removeprefix("campaign ended ").split("Siege days survived:")[0].strip() if ledger else None
    won=None
    if status=="passed":
        won=final["won"] or any((cause or "").startswith(v) for v in (
            "The Ottoman field army has been destroyed.", "After 240 days, the Ottoman siege collapses."))
    yield dict(type="end",run=case["run"],status=status,issues=issues,cause=cause,won=won,
               preparation_turns=sum(not s["siege"] for s in turns),turns=len(turns),
               reached_siege=any(s["siege"] for s in turns),siege_days=final["siegeDay"] if final else None,
               focus_opportunities=opportunities,last_turn=raw[-1]["turn"] if raw else None,zero_resources=sorted(zeros),
               final_stats={k:int(stats.get(k,0)) for k in ("iMoney","iProvisions","iInfantry","iArchers","iShips")},
               elapsed=result["elapsed"],cpu_seconds=result.get("cpu_seconds"),peak_bytes=result.get("peak_bytes"))

def summary(header,footers,elapsed):
    by=defaultdict(dict)
    for c in header["cases"]:
        e=footers.get(c["run"])
        if e and e["status"]=="passed":by[c["focus"]][c["seed"]]=e
    groups={}
    for f in sorted(set(c["focus"] for c in header["cases"])):
        es=list(by[f].values())
        siege=[e for e in es if e["reached_siege"]]
        wins=sum(e["won"] for e in es)
        groups[FOCUSES[f]]=dict(completed=len(es),wins=wins,win_rate=f"{wins}/{len(es)}" + (f" ({wins/len(es):.0%})" if es else ""),
            missing=[c["seed"] for c in header["cases"] if c["focus"]==f and c["seed"] not in by[f]],
            focus_opportunities=sum((Counter(e.get("focus_opportunities",{})) for e in es),Counter()),
            endings=Counter(e["cause"] for e in es),reached_siege=len(siege),
            median_siege_days=statistics.median([e["siege_days"] for e in siege]) if siege else None,
            zero_resource_campaigns=Counter(k for e in siege for k in e["zero_resources"]))
    pairs=[]
    for a,b in combinations(sorted(by),2):
        common=sorted(by[a].keys() & by[b].keys())
        days=[by[a][s]["siege_days"]-by[b][s]["siege_days"] for s in common if all(by[f][s]["reached_siege"] for f in (a,b))]
        pairs.append(dict(focuses=[a,b],eligible=len(common),different_winners=[s for s in common if by[a][s]["won"]!=by[b][s]["won"]],
                          both_reached_siege=len(days),median_paired_days=statistics.median(days) if days else None))
    total=sum(e["turns"] for e in footers.values() if e["status"]=="passed")
    return dict(type="summary",groups=groups,paired=pairs,status=Counter(e["status"] for e in footers.values()),
                turns_per_second=round(total/elapsed,3) if elapsed else None,
                campaigns_per_hour=round(3600*sum(e["status"]=="passed" for e in footers.values())/elapsed,2) if elapsed else None,
                peak_individual_worker_bytes=max((e.get("peak_bytes") or 0 for e in footers.values()),default=0),
                planned=len(header["cases"]),unstarted=len(header["cases"])-len(footers),verified_turns=total,elapsed=elapsed)

def report(batch,header,elapsed):
    tmp=batch/"assembled.tmp"
    footers={}
    with tmp.open("w",encoding="utf-8") as out:
        emit(out,header)
        for c in header["cases"]:
            part=batch/(c["run"]+".part")
            if part.exists():
                for r in lines(part):
                    emit(out,r)
                    if r["type"]=="end":footers[c["run"]]=r
        emit(out,summary(header,footers,elapsed))
    tmp.replace(batch/"balance-runs.jsonl")
    return footers

def execute(batch,player,key,case,mode,preset=None,fixture="",decisions=None):
    attempt=case["run"]+"-"+uuid.uuid4().hex[:8]
    spec=h.spec(case["seed"],focus=case["focus"],route=case["route"],fixture=fixture)
    spec.update(mode=mode,prefer_focus=case["policy"] in ("focus-aware","historian"),historian=case["policy"]=="historian")
    if decisions:spec["decision_script"]=str(decisions)
    with lock(h.BASE/("balance-slot-"+str(read(player/"verified.json")["worker"])+".lock")):
        result=h.run_case(player,key,batch,spec,attempt,preset)
    folder=batch/attempt
    part=batch/(case["run"]+".part")
    temp=part.with_suffix(".writing")
    with temp.open("w",encoding="utf-8") as out:
        for r in records(folder,case,result):emit(out,r)
    temp.replace(part)
    return r,result

def compare(a,b):
    for left,right in zip_longest(a,b):
        if left is None or right is None:return ["record-count",left,right]
        left=left.copy();right=right.copy()
        for d in (left,right):
            for k in ("run","elapsed","peak_bytes","cpu_seconds"):d.pop(k,None)
        if left!=right:
            if "changes" in left and "changes" in right:
                diff=h.first_diff({c["field"]:c["value"] for c in left["changes"]},{c["field"]:c["value"] for c in right["changes"]})
                if diff:return [left["turn"],*diff]
            return [left.get("turn"),*h.first_diff(left,right)]
    return None

@contextmanager
def lock(path):
    import msvcrt
    with path.open("a+b") as f:
        f.seek(0)
        msvcrt.locking(f.fileno(),msvcrt.LK_NBLCK,1)
        try:yield
        finally:
            f.seek(0)
            msvcrt.locking(f.fileno(),msvcrt.LK_UNLCK,1)

def restore_parts(batch,final):
    stream=None
    temp=None
    try:
        for record in lines(final):
            if record["type"]=="run":
                path=batch/(record["run"]+".part")
                if path.exists():continue
                temp=path.with_suffix(".restore")
                stream=temp.open("w",encoding="utf-8")
            if stream:
                emit(stream,record)
                if record["type"]=="end":
                    stream.close()
                    stream=None
                    temp.replace(path)
    finally:
        if stream:stream.close()


def player_set(mode,workers):
    started=time.monotonic()
    players=[]
    manifest=None
    for slot in range(workers):
        player,key=h.prepare(mode,slot,manifest)
        identity=read(player/"verified.json")
        manifest=identity["base_files"]
        players.append((player,key))
    return players,identity,time.monotonic()-started

def new_batch(label):
    path=h.BASE/(label.removeprefix('balance-')+"-"+uuid.uuid4().hex[:6])
    path.mkdir(parents=True)
    return path

def run_batch(batch,header,workers,resume=False):
    with lock(batch/"batch.lock"):
        players,identity,cold=player_set("light",workers)
        revision=dict(build_files=identity["base_files"],tester=identity["harness"])
        if resume and revision!=header["revision"]:raise ValueError("Build or tester differs")
        header["revision"]=revision
        h.save(batch/"manifest.json",header)
        if resume:(batch/"STOP").unlink(missing_ok=True)
        started=time.monotonic()
        # A previous completed consolidation may already have removed its temporary parts.
        final=batch/"balance-runs.jsonl"
        prior_elapsed=0
        if resume and final.exists():
            for record in lines(final):
                if record["type"]=="summary":prior_elapsed=record["elapsed"]
            restore_parts(batch,final)
        old=report(batch,header,0) if resume else {}
        pending=iter(c for c in header["cases"] if old.get(c["run"],{}).get("status")!="passed")
        failures=Counter()
        with ThreadPoolExecutor(max_workers=workers) as pool:
            free=list(range(workers))
            active={}
            while True:
                while free and not (batch/"STOP").exists():
                    c=next(pending,None)
                    if c is None:break
                    slot=free.pop(0)
                    preset=batch/("preset-"+str(c["focus"])+".json") if c["route"]=="siege" else None
                    if preset and h.digest(preset)!=header["preset_hashes"][str(c["focus"])]:
                        raise ValueError("Preparation preset differs from manifest")
                    future=pool.submit(execute,batch,*players[slot],c,"light",preset)
                    active[future]=slot
                if not active:break
                done,_=wait(active,return_when=FIRST_COMPLETED)
                for future in done:
                    free.append(active.pop(future))
                    footer,_=future.result()
                    print(footer["run"],footer["status"],flush=True)
                    if footer["status"]!="passed":
                        signature=tuple(i.get("issue") for i in footer["issues"]) or (footer["status"],)
                        failures[signature]+=1
                        if failures[signature]>=2:(batch/"STOP").touch()
        elapsed=time.monotonic()-started
        footers=report(batch,header,elapsed+prior_elapsed)
        # Read the published file back before deleting reproducible staging records.
        check={r["run"]:r for r in lines(final) if r["type"]=="end"}
        if check!=footers:raise ValueError("Consolidated footers differ from staging")
        for run,e in check.items():
            (batch/(run+".part")).unlink(missing_ok=True)
            if e["status"]=="passed":
                for folder in batch.glob(run+"-????????"):
                    if folder.is_dir() and folder.parent.resolve()==batch.resolve() and (folder/"result.json").exists():
                        for name in ("samples.jsonl","trace.csv","unity.log","runs.csv","issues.csv","method.txt","case.json","complete.txt","result.json","input-preset.json"):
                            (folder/name).unlink(missing_ok=True)
                        # Empty private save directories are expected for lightweight runs.
                        saves=folder/"Saves"
                        if saves.exists():
                            (saves/"preparation-preset-v1.json").unlink(missing_ok=True)
                            if not any(saves.iterdir()):saves.rmdir()
                        if not any(folder.iterdir()):folder.rmdir()
        print(batch/"balance-runs.jsonl",f"Preparation {cold:.2f}s; execution {elapsed:.2f}s",flush=True)
        if len(footers)==len(header["cases"]) and all(e["status"]=="passed" for e in footers.values()):
            return 0
        return 1

def replay(path,run):
    stream=lines(path)
    header=next(stream)
    case=next(c for c in header["cases"] if c["run"]==run)
    batch=new_batch("balance-replay")
    players,identity,_=player_set("light",1)
    if header["revision"]!=dict(build_files=identity["base_files"],tester=identity["harness"]):
        raise ValueError("Original build or tester differs")
    preset=path.parent/("preset-"+str(case["focus"])+".json") if case["route"]=="siege" else None
    if preset and h.digest(preset)!=header["preset_hashes"][str(case["focus"])]:raise ValueError("Changed siege preset")
    expected=[r for r in stream if r.get("run")==run]
    script=batch/"decisions.tsv"
    with script.open("w",encoding="utf-8") as out:
        for record in expected:
            for node,kind,value in record.get("actions",[]):
                if kind in ("choice-id","preparation"):
                    encoded=base64.b64encode(value.encode()).decode()
                    print(record["turn"],kind,node,encoded,sep="\t",file=out)
    footer,_=execute(batch,*players[0],case,"light",preset,decisions=script)
    diff=compare(expected,lines(batch/(run+".part")))
    h.save(batch/"comparison.json",dict(run=run,difference=diff))
    print(batch,diff or "Exact trace match")
    return int(bool(diff) or footer["status"]!="passed")

def verify():
    batch=new_batch("balance-verify")
    print(batch,flush=True)
    full,identity,cold=player_set("reference",1)
    light,_,cold2=player_set("light",2)
    result=dict(preparation_seconds=cold+cold2,checks=[])
    def record(label,**kw):
        result["checks"].append(dict(label=label,**kw))
        h.save(batch/"verification.json",result)
        print(label,kw,flush=True)
    def test(label,c,mode,player,preset=None,fixture=""):
        d=batch/label
        d.mkdir()
        footer,raw=execute(d,*player,c,mode,preset,fixture)
        return d,footer,raw
    def case(seed,focus,route="normal",policy="baseline"):
        return dict(run="001",seed=seed,focus=focus,route=route,difficulty="Normal",policy=policy)
    for fixture in ("invalid-resource","stall"):
        _,_,r=test(fixture,case(4530,0),"light",light[0],fixture=fixture)
        record(fixture,detected=r.get("expected_detected",False),elapsed=r["elapsed"])
        if not r.get("expected_detected"):return 1
    scenarios=[case(4530,0),case(4531,2,"siege","focus-aware")]
    presets=[None,None]
    refs=[]
    for i,c in enumerate(scenarios):
        if i:
            # Use a genuine preparation export with its actual focus. Never invent siege state.
            presets[i]=next(refs[0].glob("*/Saves/preparation-preset-v1.json"))
            c["focus"]=next(v["value"] for v in read(presets[i])["ints"] if v["key"]=="iFocus")
        d,f,_=test("reference-"+str(i),c,"reference",full[0],presets[i])
        record("reference-"+str(i),status=f["status"],turns=f["turns"],elapsed=f["elapsed"])
        if f["status"]!="passed":return 1
        refs.append(d)
    def checked(i,label,slot):
        d,f,_=test(label,scenarios[i],"light",light[slot],presets[i])
        diff=compare(lines(refs[i]/"001.part"),lines(d/"001.part"))
        return dict(status=f["status"],difference=diff,turns=f["turns"],elapsed=f["elapsed"],
                    peak_bytes=f["peak_bytes"],output_bytes=(d/"001.part").stat().st_size)
    started=time.monotonic()
    for i in (1,0):
        evidence=checked(i,"serial-"+str(i),0)
        record("serial-"+str(i),**evidence)
        if evidence["difference"] or evidence["status"]!="passed":return 1
    result["serial_seconds"]=time.monotonic()-started
    started=time.monotonic()
    with ThreadPoolExecutor(2) as pool:
        futures=[pool.submit(checked,i,"parallel-"+str(i),i) for i in (0,1)]
        for i,future in enumerate(futures):
            evidence=future.result()
            record("parallel-"+str(i),**evidence)
            if evidence["difference"] or evidence["status"]!="passed":return 1
    result["parallel_seconds"]=time.monotonic()-started
    h.save(batch/"verification.json",result)
    return 0

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command",choices=["preview","run","resume","stop","verify"],nargs="?",default="preview")
    parser.add_argument("--batch",type=Path)
    parser.add_argument("--replay",type=Path)
    parser.add_argument("--run",dest="number",type=int)
    seed=parser.add_mutually_exclusive_group()
    seed.add_argument("--seeds");seed.add_argument("--master-seed",type=int)
    parser.add_argument("--focus",type=int,choices=range(5))
    parser.add_argument("--route",choices=["normal","siege"],default="normal")
    parser.add_argument("--difficulty",choices=["Normal"],default="Normal")
    parser.add_argument("--policy",choices=POLICIES,default="baseline")
    parser.add_argument("--workers",type=int,choices=[1,2],default=1)
    parser.add_argument("--presets",type=Path,help="Directory containing focus-0.json through focus-4.json as needed")
    args=parser.parse_args()
    if args.replay:
        if args.number is None:parser.error("--replay requires --run")
        return replay(args.replay.resolve(),f"{args.number:03}")
    if args.command=="verify":return verify()
    if args.command in ("stop","resume"):
        if not args.batch or not (args.batch/"manifest.json").is_file():parser.error("Supply existing --batch directory")
        if args.command=="stop":
            (args.batch/"STOP").touch()
            return 0
        return run_batch(args.batch.resolve(),read(args.batch/"manifest.json"),args.workers,True)
    header=matrix(args)
    if args.command=="preview":
        for c in header["cases"]:print(c["run"],c["seed"],FOCUSES[c["focus"]],c["route"],c["policy"])
        print(len(header["cases"]),"campaigns")
        return 0
    batch=(args.batch.resolve() if args.batch else new_batch("balance"))
    if args.batch:batch.mkdir(parents=True,exist_ok=False)
    print(batch,flush=True)
    header["preset_hashes"]={}
    if args.route=="siege":
        if not args.presets:parser.error("Siege route requires --presets")
        for focus in sorted({c["focus"] for c in header["cases"]}):
            dest=batch/f"preset-{focus}.json"
            h.shutil.copyfile(args.presets/f"focus-{focus}.json",dest)
            header["preset_hashes"][str(focus)]=h.digest(dest)
    return run_batch(batch,header,args.workers)

if __name__=="__main__":
    sys.exit(main())
