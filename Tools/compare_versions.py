"""Strict paired comparisons of archived campaign traces. No player required."""
from collections import Counter, defaultdict
import random
from statistics import mean, median
import json
from balance import lines, fingerprint, ending_id, compare

def key(c):
    return tuple(c[k] for k in ("seed","focus","policy","route","difficulty"))+(c.get("strategy",""),)

def load(path):
    stream=lines(path)
    header=next(stream)
    if header["type"]!="batch" or header["format"]!=1:raise ValueError("Unsupported report")
    cases={c["run"]:key(c) for c in header["cases"]}
    if not cases or len(set(cases.values()))!=len(cases) or len(cases)!=len(header["cases"]):
        raise ValueError("Missing or duplicate cases")
    data={}
    active=None
    complete=False
    for r in stream:
        kind=r["type"]
        if complete:raise ValueError("Trailing records")
        if kind=="run":
            if active or cases[r["run"]]!=key(r) or key(r) in data:raise ValueError("Invalid run")
            if r.get("actual_focus",r["focus"])!=r["focus"] or r.get("actual_route",r["route"])!=r["route"]:
                raise ValueError("Observed settings differ")
            active=r
            trace=[]
            hunger=None
        elif kind=="summary":
            complete=True
        elif not active or active["run"]!=r["run"]:
            raise ValueError("Unpaired records")
        elif kind in ("turn","terminal-state"):
            if hunger is None and r["siege"] and any(c["field"]=="iHungerDays" and int(c["value"] or 0)>0 for c in r["changes"]):
                hunger=r["siegeDay"]
            trace.append((r["turn"],fingerprint({k:v for k,v in r.items() if k!="run"}),kind))
        elif kind=="end":
            if r["status"]!="passed" or r["issues"] or not isinstance(r["won"],bool) or not trace or trace[-1][2]!="terminal-state" or len(trace)!=1+r["turns"]:
                raise ValueError("Incomplete or failed run "+r["run"])
            r.update(trace=trace,hunger=hunger,ending=ending_id(r["cause"]))
            data[key(active)]=r
            active=None
        else:raise ValueError("Unexpected record "+kind)
    if not complete or active or len(data)!=len(cases):raise ValueError("Incomplete panel")
    return header,data

def effect(rows):
    # All focus/strategy observations from a seed travel together.
    groups=defaultdict(list)
    for k,a,b in rows:groups[k[0]].append(int(b["won"])-int(a["won"]))
    rng=random.Random(5100)
    clusters=list(groups.values())
    ci=None
    if len(clusters)>=2:
        draws=sorted(mean(x for group in rng.choices(clusters,k=len(clusters)) for x in group) for _ in range(2000))
        ci=[draws[49],draws[1949]]
    days=[b["siege_days"]-a["siege_days"] for k,a,b in rows if a["reached_siege"] and b["reached_siege"]]
    return dict(pairs=len(rows),seeds=len(groups),wins=[sum(r[i]["won"] for r in rows) for i in (1,2)],
                win_rate_change=mean(x for g in clusters for x in g),seed_bootstrap_95=ci,
                paired_sieges=len(days),median_days_change=median(days) if days else None,
                hunger_cases=[sum(r[i]["hunger"] is not None for r in rows) for i in (1,2)],
                endings=[Counter(r[i]["ending"] for r in rows) for i in (1,2)],
                focus_options=[sum((Counter(r[i]["focus_opportunities"]) for r in rows),Counter()) for i in (1,2)],
                technologies=[Counter(t for r in rows for t in r[i].get("technologies",[])) for i in (1,2)])

def comparison(old,new):
    a,left=load(old)
    b,right=load(new)
    if left.keys()!=right.keys() or a.get("preset_hashes")!=b.get("preset_hashes"):
        raise ValueError("Use identical seeds, settings, strategies and presets")
    if a.get("policy_hash")!=b.get("policy_hash") or a["revision"]["tester"]!=b["revision"]["tester"]:
        raise ValueError("Tester changed. Re-run both players with the same harness.")
    rows=[(k,left[k],right[k]) for k in sorted(left)]
    builds=[dict(label=x.get("build","unknown"),mode=x.get("mode","light"),
                 sha256=fingerprint(x["revision"]["build_files"])) for x in (a,b)]
    changes=[]
    for k,l,r in rows:
        diff=next((x[0] for x,y in zip(l["trace"],r["trace"]) if x!=y),None)
        if diff is not None or any(l[n]!=r[n] for n in ("won","ending","siege_days","cause","final_stats")):
            changes.append(dict(case=k,runs=[l["run"],r["run"]],first_difference=diff,
                                endings=[l["ending"],r["ending"]],hunger=[l["hunger"],r["hunger"]],
                                days=[l["siege_days"],r["siege_days"]],wins=[l["won"],r["won"]]))
    if changes:
        # Keep memory bounded. Load only the first divergent pair for the field-level diagnostic.
        def trace(path,run):
            for r in lines(path):
                if r.get("run")==run and r["type"] in ("turn","terminal-state"):yield r
        l,r=changes[0]["runs"]
        changes[0]["first_detail"]=compare(trace(old,l),trace(new,r))
    return dict(builds=builds,tester=fingerprint(a["revision"]["tester"]),overall=effect(rows),
                focuses={f:effect([r for r in rows if r[0][1]==f]) for f in sorted(set(k[1] for k in left))},
                changes=changes)

def compare_reports(old,new,out):
    try:report=comparison(old,new)
    except ValueError as e:raise SystemExit(str(e))
    if out:
        if out.exists():raise SystemExit("Choose a new report path")
        with out.open("x",encoding="utf-8") as dst:json.dump(report,dst,indent=2,ensure_ascii=False)
    print(json.dumps(report,indent=2))
    return int(bool(report["changes"]))
