"""Independent matched naval experiment using a private probe only."""
import grand_audit as g
import sys
from pathlib import Path
# Use the same frozen overlay. Add only the early ship orders and alternate fleetOrder.
g.overlay()
original=g.h.ROOT
stage=g.D/'earlyProbe'
for f in original.rglob('*'):
    if not f.is_file():continue
    s=f.read_text(encoding='utf-8')
    if f.name=='Historian.cs':
        s=g.replace(s,'if(siege && hp>.4f && hire>0','if(!siege && hire==3 && hp>.4f && I("iShips")<60)Commission("iShips",6,25000);\n        if(siege && hp>.4f && hire>0')
        s=g.replace(s,'if(siege && hire!=2 && I("iFleet")!=3 && PreparationCampaign.ChangeFleet(3,out r))','int fleetOrder=FleetMissionRules.CanContestSea()?4:3;\n            if(siege && hire!=2 && I("iFleet")!=fleetOrder && PreparationCampaign.ChangeFleet(fleetOrder,out r))')
    g.put(stage/f.relative_to(original),s)
g.h.ROOT=stage
g.h.BUILD=g.qa
g.players,identity,_=g.b.player_set('reference',4)
assert g.b.fingerprint(identity['base_files'])==g.origin['build_hash']
g.h.save(g.D/'early-fleet-inputs.json',identity)
if 'prep' not in sys.argv:
    g.batch(g.panel('O','early fleet',g.gene(70,4,25,3,4,1,1,0,45),30))
