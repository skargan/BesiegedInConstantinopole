"""Replay interrupted QA cases with the Council visit-state validator correction."""
import grand_audit as g
import json
from pathlib import Path
import sys
def corrected(build=g.qa,old=False):
    g.overlay(old)
    original=g.h.ROOT
    stage=g.D/('fixed51' if old else 'fixed')
    for f in original.rglob('*'):
        if not f.is_file():continue
        s=f.read_text(encoding='utf-8')
        if f.name=='TwentyCampaignProbe.cs' and 'case "iCounselSea":' not in s:
            s=g.replace(s,'switch(key){\n            case "iCommander":','''switch(key){
            case "iCounselSea": case "iCounselWalls": case "iCounselFood":
                if(value==-1 || value==-2)return;
                break;
            case "iCommander":''')
        g.put(stage/f.relative_to(original),s)
    g.h.ROOT=stage
    g.h.BUILD=build
    g.players,identity,_=g.b.player_set('reference',4)
    if build==g.qa:assert g.b.fingerprint(identity['base_files'])==g.origin['build_hash']
    g.h.save(g.D/(build.name+'-fixed.json'),identity)
if __name__=='__main__':
    corrected()
    if 'prep' not in sys.argv:
        jobs=[]
        for c in g.b.read(g.D/'survey.json'):
            f=g.D/'extra'/(c['run']+'.part')
            if not f.exists():continue
            last=list(g.b.lines(f))[-1]
            if last['status']=='passed':continue
            jobs.append(dict(c,run='Re'+c['run']))
        if jobs:
            res=g.batch(jobs)
            assert all(e['status']=='passed' for e in res.values())
