"""Investigate repeated orders and confirm a candidate on independent seeds."""
import argparse
from collections import Counter, defaultdict
from pathlib import Path
from statistics import median
import balance as b
from compare_versions import load

def investigate(path):
    header,data=load(path)
    if any(k[2]!="machiavelli" for k in data):raise ValueError("Expected a Machiavelli panel")
    if any(k[:-1]+("control",) not in data for k in data) or not any(k[-1]!="control" for k in data):
        raise ValueError("Each strategy requires a paired control")
    loops=defaultdict(list)
    tech=Counter()
    for r in b.lines(path):
        if r["type"]=="run":
            state={}
            run=r["run"]
            prev=None
        elif r["type"] in ("turn","terminal-state"):
            before=int(state.get("iMoney",0))
            for change in r["changes"]:state[change["field"]]=change["value"] or "0"
            if prev:
                for order in prev:loops[run,order].append(int(state.get("iMoney",0))-before)
            prev={a[2].split(" / ")[0] for a in r["actions"] if a[1]=="action"} if r["siege"] else None
    ranked=[]
    for k,e in data.items():
        tech.update(e["technologies"])
        if k[-1]=="control":continue
        control=data[k[:-1]+("control",)]
        ranked.append(dict(run=e["run"],control=control["run"],strategy=k[-1],seed=k[0],focus=k[1],
                           won=e["won"],win_gain=int(e["won"])-int(control["won"]),
                           days=e["siege_days"]-control["siege_days"],
                           gold=e["final_stats"]["iMoney"]-control["final_stats"]["iMoney"]))
    # Earlier victory beats later victory. For paired losses prefer longer survival.
    def score(x):
        won=x["won"]
        return x["win_gain"],(-1 if won else 1)*x["days"],x["gold"]
    candidates=sorted(ranked,key=score,reverse=True)
    repeat=[dict(run=r,order=o,count=len(v),median_next_gold_change=median(v),total=sum(v))
            for (r,o),v in loops.items() if len(v)>=3]
    return dict(candidates=candidates,observed_technologies_rarest_first=sorted(tech.items(),key=lambda x:x[1]),
                repeated_orders=sorted(repeat,key=lambda x:x["median_next_gold_change"],reverse=True))

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("report",type=Path)
    parser.add_argument("--confirm",help="Comma-separated fresh seeds for full-save confirmation")
    args=parser.parse_args()
    path=args.report.resolve()
    result=investigate(path)
    folder=b.new_batch("hunt")
    b.h.save(folder/"findings.json",result)
    top=result["candidates"][0]
    print(folder,top,flush=True)
    if not args.confirm:return 0
    header=next(b.lines(path))
    seeds=[int(s) for s in args.confirm.split(",")]
    if set(seeds).intersection(header["seeds"]) or len(set(seeds))!=len(seeds) or not all(0<=s<2**31 for s in seeds):
        parser.error("Use distinct fresh seeds")
    if header["cases"][0]["route"]!="normal":parser.error("Use 1452 starts for fresh preparation")
    if b.replay(path,top["run"],full=True):return 1
    originals=[c for c in header["cases"] if c["run"] in (top["control"],top["run"])]
    cases=[dict(c,seed=s) for s in seeds for c in originals]
    for i,c in enumerate(cases,1):c["run"]=f"{i:03}"
    header.update(panel="confirmation",seeds=seeds,master_seed=None,cases=cases,mode="reference")
    if b.run_batch(folder,header,min(4,len(cases))):return 1
    _,data=load(folder/"balance-runs.jsonl")
    pairs=[]
    for s in seeds:
        control,test=[data[s,top["focus"],"machiavelli","normal","Normal",v] for v in ("control",top["strategy"])]
        pairs.append(dict(seed=s,wins=[control["won"],test["won"]],days=[control["siege_days"],test["siege_days"]],
                          gold=[control["final_stats"]["iMoney"],test["final_stats"]["iMoney"]]))
    b.h.save(folder/"confirmation.json",dict(candidate=top,pairs=pairs))
    print(pairs)
    return 0

if __name__=="__main__":raise SystemExit(main())
