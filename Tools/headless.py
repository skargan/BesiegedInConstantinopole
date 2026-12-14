"""Windows Mono development-player acceptance tests. Python 3.10+; standard library only."""
import argparse
import csv
import gzip
import hashlib
import json
import os
import shutil
import subprocess
import sys
import time
import uuid
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BUILD = ROOT / "Builds/Version-51"
BASE = ROOT / "output/h51"
EXE = "Saving Constantinople.exe"
DATA = "Saving Constantinople_Data"
V51_DLL = "332b8332d8de5ce03dd1d08abe03207f96faad69333092dd676b8e472ad8f679"
PROBES = ["TwentyCampaignProbe.cs", "HeadlessAssaultChecks.cs"]
UNITY = Path(os.environ.get("UNITY_EDITOR_DATA", "C:/Program Files/Unity/Hub/Editor/2022.3.15f1/Editor/Data"))


def save(path, value):
    tmp = path.with_suffix(".tmp")
    tmp.write_text(json.dumps(value, indent=2, ensure_ascii=False), encoding="utf-8")
    tmp.replace(path)


def digest(path):
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def offline_runtime(source_hash):
    variants = UNITY / "PlaybackEngines/WindowsStandaloneSupport/Variations"
    runtime = variants / "win64_player_nondevelopment_mono/UnityPlayer.dll"
    fingerprint = digest(runtime)
    if source_hash != fingerprint and source_hash != digest(
            variants / "win64_player_development_mono/UnityPlayer.dll"):
        raise ValueError("UnityPlayer mismatch. Set UNITY_EDITOR_DATA to the matching Windows Mono Editor Data directory.")
    return runtime, fingerprint


def prepare(balance=None, worker=0, manifest=None):
    # Fingerprint actual shipped bytes, including scene/Yarn data and native dependencies.
    files = sorted(p for p in BUILD.rglob("*") if p.is_file() and
                   p.relative_to(BUILD).parts[0] not in {"Saves","Captures"} and "DoNotShip" not in p.relative_to(BUILD).parts[0] and p.suffix.lower()!=".log")
    manifest = manifest or {p.relative_to(BUILD).as_posix(): digest(p) for p in files}
    runtime, runtime_hash = offline_runtime(manifest["UnityPlayer.dll"])
    sources = [ROOT / "Assets/Scripts" / name for name in PROBES]
    identity = {"version": BUILD.name, "base_files": manifest, "harness": {
        p.name: digest(p) for p in [*sources, Path(__file__).resolve()]}}
    identity["harness"]["offline_UnityPlayer.dll"] = runtime_hash
    if balance:
        extra = ROOT/"Tools/balance"
        sources.extend([extra/"BalanceTrace.cs", extra/"Historian.cs", extra/"Smoke.cs"])
        identity.update(mode=balance,worker=worker)
        for path in [*extra.glob("*.cs"),ROOT/"Tools/balance.py"]:
            identity["harness"][path.name]=digest(path)
    key = hashlib.sha256(json.dumps(identity, sort_keys=True).encode()).hexdigest()
    target = BASE / "players" / key[:24]
    ready = target / "verified.json"
    if ready.is_file() and json.loads(ready.read_bytes())["base_files"] == manifest:
        if digest(target/"UnityPlayer.dll") != runtime_hash:
            raise RuntimeError("Private QA runtime changed. Quarantine this player before retrying.")
        return target, key
    target.mkdir(parents=True, exist_ok=True)
    # Only this private copy receives the QA assembly and a separate Unity preference identity.
    for p in files:
        dst = target / p.relative_to(BUILD)
        dst.parent.mkdir(parents=True, exist_ok=True)
        if p == BUILD/"UnityPlayer.dll":
            # Never write through a link into the original build.
            tmp = target / (uuid.uuid4().hex + ".tmp")
            shutil.copyfile(runtime, tmp)
            if digest(tmp) != runtime_hash:
                raise RuntimeError("Runtime changed during preparation")
            tmp.replace(dst)
            continue
        if balance and p.name not in {"globalgamemanagers","app.info","ScriptingAssemblies.json","RuntimeInitializeOnLoads.json","Assembly-CSharp.dll"}:
            if not dst.exists():os.link(p,dst)
            continue
        shutil.copyfile(p, dst)
        if digest(dst) != manifest[p.relative_to(BUILD).as_posix()]:
            raise RuntimeError(f"Build changed during copy: {p.name}")
    data = target / DATA
    boot = data / "boot.config"
    if boot.exists():
        settings = boot.read_bytes().splitlines(keepends=True)
        tmp = target / (uuid.uuid4().hex + ".tmp")
        tmp.write_bytes(b"".join(line for line in settings if not line.startswith(b"player-connection-")))
        tmp.replace(boot)
    for name in ("globalgamemanagers", "app.info"):
        p = data / name
        raw = p.read_bytes()
        company = b"AF Headless Test" if raw.count(b"AF Headless Test")==1 else b"Amazed Creations"
        if raw.count(company) != 1:
            raise ValueError(f"Unrecognised preference identity in {name}")
        p.write_bytes(raw.replace(company, (f"AF Balance QA {worker:02}".encode() if balance else b"AF Headless Test")))
    managed = data / "Managed"
    if balance=="light":
        original=managed/"Assembly-CSharp.dll"
        if digest(original)!=V51_DLL:
            raise ValueError("Checkpoint adapter requires the reviewed V51 assembly")
        mono=UNITY/"MonoBleedingEdge"
        cecil=next((mono/"lib/mono/gac/Mono.Cecil").glob("0.11.*/Mono.Cecil.dll"))
        adapter=target/"checkpoint-adapter.exe"
        subprocess.run([mono/"bin/mono.exe",mono/"lib/mono/4.5/mcs.exe","-r:"+str(cecil),"-out:"+str(adapter),extra/"BalanceCheckpoint.cs"],check=True,timeout=120)
        subprocess.run([mono/"bin/mono.exe",adapter,original,original.with_suffix(".new")],check=True,timeout=120)
        original.with_suffix(".new").replace(original)
    dll = managed / "AgainstFateQA.dll"
    rsp = target / "qa.rsp"
    rsp.write_text("\n".join(["/target:library", "/nostdlib+", "/define:DEVELOPMENT_BUILD;AF_QA_OVERLAY"+(";AF_BALANCE" if balance else ""),
        f'/out:"{dll}"', *[f'/reference:"{p}"' for p in sorted(managed.glob("*.dll")) if p!=dll],
        *[f'"{p}"' for p in sources]]), encoding="utf-8")
    subprocess.run([UNITY/"NetCoreRuntime/dotnet.exe", UNITY/"DotNetSdkRoslyn/csc.dll", "@"+str(rsp)],check=True,timeout=120)
    p = data / "ScriptingAssemblies.json"
    registry = json.loads(p.read_bytes())
    registry["types"].append(registry["types"][registry["names"].index("Assembly-CSharp.dll")])
    registry["names"].append(dll.name)
    save(p, registry)
    p = data / "RuntimeInitializeOnLoads.json"
    registry = json.loads(p.read_bytes())
    # V51 already ships the opt-in driver. Register exactly one driver in this copy.
    registry["root"] = [entry for entry in registry["root"] if not (
        entry["assemblyName"] == "Assembly-CSharp" and entry["className"] == "TwentyCampaignProbe"
        and entry["methodName"] in ("IsolateSaves", "Boot"))]
    for method, phase in [("Boot",0), ("IsolateSaves",1)]:
        registry["root"].append(dict(assemblyName=dll.stem,nameSpace="AgainstFateQA",className="TwentyCampaignProbe",
                                     methodName=method,loadTypes=phase,isUnityClass=False))
    save(p,registry)
    identity["qa_dll"] = digest(dll)
    save(ready,identity)
    return target,key


def rows(path):
    if not path.exists():
        return []
    with path.open(encoding="utf-8-sig",newline="") as f:
        return list(csv.DictReader(f))


def peak_working_set(proc):
    import ctypes
    from ctypes import wintypes
    class Counters(ctypes.Structure):
        _fields_=[("size",wintypes.DWORD),("faults",wintypes.DWORD)]+[(n,ctypes.c_size_t) for n in
            ("peak","current","peak_paged","paged","peak_nonpaged","nonpaged","pagefile","peak_pagefile")]
    data=Counters()
    data.size=ctypes.sizeof(data)
    if ctypes.windll.psapi.GetProcessMemoryInfo(wintypes.HANDLE(int(proc._handle)),ctypes.byref(data),data.size):
        return data.peak
    return 0


def cpu_seconds(proc):
    import ctypes
    from ctypes import wintypes
    times = [ctypes.c_ulonglong() for _ in range(4)]
    if ctypes.windll.kernel32.GetProcessTimes(wintypes.HANDLE(int(proc._handle)), *(ctypes.byref(t) for t in times)):
        return round((times[2].value + times[3].value) / 10000000, 3)


def run_case(player, key, session, spec, tag, preset=None):
    folder = session/tag
    folder.mkdir()
    if preset:
        saves = folder/"Saves"
        saves.mkdir()
        shutil.copyfile(preset,saves/"preparation-preset-v1.json")
    save(folder/"case.json",dict(build=key, preset_sha256=digest(preset) if preset else None, **spec))
    if preset:
        shutil.copyfile(preset,folder/"input-preset.json")
    args=[str(player/EXE),"-batchmode","-nographics","-screen-width","1280","-screen-height","720",
          "-af-headless",spec["suite"],"-first-seed",str(spec["seed"]),"-cases","1","-policy",spec["policy"],
          "-focus",str(spec["focus"]),"-route",spec["route"],"-results",str(folder),"-logFile",str(folder/"unity.log")]
    # V52 UI needs TMP fallback materials even in unattended batch mode.
    if digest(player/DATA/"Managed/Assembly-CSharp.dll")!=V51_DLL:
        args.remove("-nographics")
    if spec.get("decision_script"):args.extend(["-decision-script",spec["decision_script"]])
    if spec.get("mode"):
        args.append("-balance-trace")
        if spec["mode"]=="light":args.append("-balance-light")
        if spec.get("winter"):args.append("-winter-siege")
        if spec.get("start_level"):args.extend(["-start-level",str(spec["start_level"])])
        if spec.get("historian"):args.extend(["-historian","-strategy",spec.get("strategy","control")])
        if spec.get("prefer_focus"):args.append("-prefer-focus")
    if spec.get("fixture"):
        args.extend(["-fixture",spec["fixture"]])
    if spec.get("fixture")=="tour" and digest(player/DATA/"Managed/Assembly-CSharp.dll")==V51_DLL:
        args.extend(["-details","8"])
    started=time.monotonic()
    proc=subprocess.Popen(args,cwd=player,creationflags=getattr(subprocess,"CREATE_NO_WINDOW",0))
    status="failed"
    last_progress=started
    peak=0
    marker=-1
    try:
        while proc.poll() is None:
            now=time.monotonic()
            if spec.get("mode"):peak=max(peak,peak_working_set(proc))
            trace=folder/("samples.jsonl" if spec.get("mode") and not spec.get("fixture") else "trace.csv")
            size=trace.stat().st_size if trace.exists() else -1
            if size!=marker:
                marker,last_progress=size,now
            if (session/"STOP").exists():
                status="stopped"
                break
            idle=8 if spec.get("fixture")=="stall" and marker>60 else 60
            if now-last_progress>idle or now-started>300:
                status="timeout"
                break
            time.sleep(.25)
    finally:
        if proc.poll() is None:
            proc.terminate()
            try: proc.wait(5)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait(5)
    result_rows=rows(folder/"runs.csv")
    issues=rows(folder/"issues.csv")
    complete=(folder/"complete.txt").is_file() and len(result_rows)==1
    if status=="failed" and complete and proc.returncode==0 and not issues:
        if spec["suite"]=="assault" or result_rows[0]["end"].startswith("campaign ended"):
            status="passed"
    if spec.get("fixture")=="tour" and status=="failed" and proc.returncode==0 and not issues and (folder/"tour.ok").is_file():
        status="passed"
    trace=rows(folder/"trace.csv")
    result=dict(tag=tag,status=status,exit=proc.returncode,elapsed=round(time.monotonic()-started,2),
                cpu_seconds=cpu_seconds(proc), peak_bytes=peak, issues=issues, last_action=trace[-1] if trace else None,case=spec)
    if spec.get("fixture")=="invalid-resource":
        result["expected_detected"]=(status=="failed" and complete and proc.returncode==1 and
                                    [x["detail"] for x in issues]==["iInfantry=-1"])
    if spec.get("fixture")=="stall":
        result["expected_detected"]=(status=="timeout" and bool(trace) and trace[-1]["kind"]=="start")
    log = folder/"unity.log"
    if log.exists() and b"Multi-casting" in log.read_bytes():
        result.update(status="failed", expected_detected=False, error="Unexpected Unity discovery traffic")
    save(folder/"result.json",result)
    return result


def snapshot(path):
    with gzip.open(path,"rt",encoding="utf-8-sig") as f:
        s=json.load(f)
    for name in ("ints","floats","bools"):
        s[name]={item["key"]:item["value"] for item in s[name]}
    return s


def first_diff(left,right,path=""):
    if type(left)!=type(right):
        return path,left,right
    if isinstance(left,dict):
        for k in sorted(left.keys()|right.keys()):
            if k not in left or k not in right:
                return path+"."+k,left.get(k),right.get(k)
            diff=first_diff(left[k],right[k],path+"."+k)
            if diff:return diff
    elif isinstance(left,list):
        if len(left)!=len(right):return path+".length",len(left),len(right)
        for i,(a,b) in enumerate(zip(left,right)):
            diff=first_diff(a,b,f"{path}[{i}]")
            if diff:return diff
    elif left!=right:return path,left,right


def compare(original,replay):
    names=sorted({p.name for d in (original,replay) for p in d.glob("state-*.json.gz")})
    for name in names:
        a,b=original/name,replay/name
        if not a.exists() or not b.exists():return [name,"missing checkpoint",a.exists(),b.exists()]
        left,right=snapshot(a),snapshot(b)
        # Compare resource/state changes first, then the saved RNG cursor.
        lrand,rrand=left.pop("randomState"),right.pop("randomState")
        diff=first_diff(left,right) or first_diff(lrand,rrand,"randomState")
        if diff:return [name,*diff]
    a,b=rows(original/"trace.csv"),rows(replay/"trace.csv")
    return first_diff(a,b,"decisions")


def spec(seed, suite="campaign", focus=0, route="normal", fixture=""):
    return dict(seed=seed,suite=suite,focus=focus,route=route,policy="mixed",fixture=fixture)


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command",choices=["run","smoke","replay","stop"])
    parser.add_argument("path",nargs="?",type=Path)
    opts=parser.parse_args()
    if opts.command=="stop":
        session=opts.path.resolve() if opts.path else Path((BASE/"latest.txt").read_text())
        (session/"STOP").touch()
        return 0
    if opts.command=="replay":
        if opts.path is None:parser.error("replay requires the original case folder")
        original=opts.path.resolve()
        key=json.loads((original/"case.json").read_text())["build"]
        player=BASE/"players"/key[:24]
        if not (player/"verified.json").exists():raise ValueError("Original private player is unavailable")
        identity = json.loads((player/"verified.json").read_bytes())
        if identity["harness"].get("offline_UnityPlayer.dll") != digest(player/"UnityPlayer.dll"):
            raise ValueError("Legacy or modified player. Record a fresh offline run before replay.")
    else:
        player,key=prepare()
    session=BASE/("run-"+time.strftime("%Y%m%d-%H%M%S")+"-"+uuid.uuid4().hex[:6])
    session.mkdir()
    (BASE/"latest.txt").write_text(str(session))
    print(session,flush=True)
    start=time.monotonic()
    results=[]
    def execute(case,tag,preset=None,original=None):
        result=run_case(player,key,session,case,tag,preset)
        if original:
            result["difference"]=compare(original,session/tag)
            if result["difference"] and result["status"]=="passed":result["status"]="diverged"
            save(session/tag/"result.json",result)
        results.append(result)
        save(session/"report.json",dict(build=key,elapsed=round(time.monotonic()-start,1),results=results))
        print(tag,result["status"],flush=True)
        return result
    if opts.command=="replay":
        original=opts.path.resolve()
        case=json.loads((original/"case.json").read_text())
        if case.pop("build")!=key:raise ValueError("Build or harness differs from the original run")
        signature=case.pop("preset_sha256")
        preset=original/"input-preset.json" if signature else None
        if preset and digest(preset)!=signature:raise ValueError("Input preset differs")
        r=execute(case,"replay",preset,original)
        return int(r["status"]!="passed" and not r.get("expected_detected"))
    # Fixtures consume two of twenty system slots. Known seeds are first in the campaign queue.
    for fixture in (() if opts.command=="smoke" else ("invalid-resource","stall")):
        r=execute(spec(4530,fixture=fixture),fixture)
        if not r.get("expected_detected"):return 1
    def stop():
        if (session/"STOP").exists():return True
        signatures=[]
        for r in results:
            if r.get("expected_detected") or r["status"]=="passed":continue
            if r["status"]=="diverged":signatures.append("replay divergence")
            elif r["issues"]:signatures.append(r["issues"][0].get("issue"))
            else:signatures.append(r["status"])
        return any(signatures.count(x)>=2 for x in set(signatures))
    def campaign(i):
        focus=(i//2)%5
        route="normal" if i<10 or i%2==0 else "siege"
        if i>=50:route="siege"
        preset=None
        if route=="siege":
            preset=next((p for p in sorted(session.glob("campaign-*/Saves/preparation-preset-v1.json"))
                         if json.loads((p.parents[1]/"case.json").read_text())["focus"]==focus),None)
            if not preset:raise RuntimeError(f"No completed preparation preset for focus {focus}")
        return execute(spec(4530+i,focus=focus,route=route),f"campaign-{i:02}",preset)
    def replay(i):
        d=session/f"campaign-{i:02}"
        c=json.loads((d/"case.json").read_text())
        preset=d/"input-preset.json" if c.pop("preset_sha256") else None
        c.pop("build")
        return execute(c,f"replay-{i:02}",preset,d)
    for i in range(2):
        campaign(i)
        if stop():return 1
    for i in (1,0):
        replay(i)
        if stop():return 1
    if opts.command=="smoke":
        return int(any(r["status"]!="passed" for r in results))
    for i in range(18):
        execute(spec(4530+i,"assault"),f"assault-{i:02}")
        if stop():return 1
    for i in range(2,60):
        campaign(i)
        if stop():return 1
    for i in reversed(range(10,28)):
        replay(i)
        if stop():return 1
    return int(any(not r.get("expected_detected") and r["status"]!="passed" for r in results))


if __name__=="__main__":
    sys.exit(main())
