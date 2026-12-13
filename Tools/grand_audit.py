"""Grand audit. From repo root run Tools/grand_audit.py output/ga52 (existing 100 Historian pilot)."""
from pathlib import Path
import random,json,sys,shutil,subprocess,time,statistics,concurrent.futures,os
import balance as b,headless as h
root=h.ROOT
D=Path(sys.argv[1]).resolve()
T=root/'Tools'
origin=b.read(D/'manifest.json')
qa=root/'output/QA52Balance'
seeds=origin['seeds']+random.Random(520002).sample(range(1,2**30),40)
def put(p,s):
    p.parent.mkdir(parents=True,exist_ok=True)
    if p.exists() and p.read_text(encoding="utf-8")!=s:raise RuntimeError('Frozen input differs '+str(p))
    if not p.exists():p.write_text(s,encoding='utf-8')
def replace(s,a,z):
    if s.count(a)!=1:raise RuntimeError(a)
    return s.replace(a,z)
def overlay(old=False):
    stage=D/('probe51' if old else 'probe')
    for rel in ['Assets/Scripts/'+i for i in h.PROBES]+['Tools/balance/'+i for i in ['BalanceTrace.cs','Smoke.cs','Historian.cs']]+['Tools/balance.py']:
        s=(root/rel).read_text(encoding='utf-8-sig')
        if not old and rel.endswith('Historian.cs'):
            s=replace(s,'if(tax!=SiegeTreasury.PlannedTax)','if(Custom && G(4)<4)tax=G(4)==3 && I("iFocus")!=2 ? 2 : G(4);\n        if(tax!=SiegeTreasury.PlannedTax)')
            s=replace(s,'bool siege=VariableSingleton.HasSiegeStarted();','if(Custom){Grand(manager);return;}\n        bool siege=VariableSingleton.HasSiegeStarted();')
            s+='\n'+(T/'GrandPolicies.cs').read_text(encoding='utf-8-sig').replace('using System;\nusing System.Linq;','')
        if not old and rel.endswith('TwentyCampaignProbe.cs'):
            s=replace(s,'yield return null;yield return null;yield return null;', '''yield return null;yield return null;yield return null;
            if(Custom && G(7)==4)typeof(SaveGames).GetProperty("CampaignId").SetValue(null,seed.ToString("x32"));''')
            s=replace(s,'if(next==null && FinalStand.Active)next=buttons.FirstOrDefault(b=>b.GetComponentInChildren<TMPro.TMP_Text>()?.text==FinalStand.Order(FinalStand.Mode==1&&FinalStand.Order(0)==null?6:0));','''if(next==null && FinalStand.Active){
                int pick=StandChoice();
                next=buttons.FirstOrDefault(b=>b.GetComponentInChildren<TMPro.TMP_Text>()?.text==FinalStand.Order(pick));
                if(next!=null && Custom) LogOrder("stand",FinalStand.Stage+" "+pick);
            }''')
            s=replace(s,'if(Historian)chosen=Prepare','if(Historian && (!Custom || G(6)!=3))chosen=Prepare')
            s=replace(s,'if(Historian)option=Deliberate','if(Historian && (!Custom || G(6)!=3))option=Deliberate')
            s=replace(s,'b.Shelter(group==8?1:.65f);','if(Custom && G(6)==3)score=(float)policy.NextDouble()*.5f-.25f;b.Shelter(group==8?1:.65f);')
        put(stage/rel,s)
    h.ROOT=stage
    h.BASE=root/'output/h51'
def prep(build,old=False):
    overlay(old)
    h.BUILD=build
    players,identity,_=b.player_set('reference',4)
    if build==qa and origin['build_hash']!=b.fingerprint(identity['base_files']):raise ValueError('baseline changed')
    h.save(D/(build.name+'-inputs.json'),identity)
    return players
def case(i,name,strategy,seed,focus):
    return dict(run=str(i),policy='historian' if strategy!='random' else 'baseline',archetype=name,strategy=strategy,seed=seed,focus=focus,difficulty='Normal',route='normal')
def one(slot,c):
    out=D/'extra'
    out.mkdir(exist_ok=True)
    file=out/(c['run']+'.part')
    if file.exists():
        records=list(b.lines(file))
        if not c.items()<=records[0].items():raise RuntimeError('case changed')
        if records[-1]['status']=='passed':return records[-1]
        retry=out/('Re'+c['run']+'.part')
        if retry.exists():
            replay=list(b.lines(retry))
            if replay[-1]['status']=='passed' and dict(c,run='Re'+c['run']).items()<=replay[0].items():
                return replay[-1]
        file.rename(file.with_suffix('.failed'+str(time.time_ns())))
    # Keep disk-backed production checkpoint logic. Only skip the duplicate full gzip dumps.
    return b.execute(out,*players[slot],c,'light')[0]
def batch(cases):
    pending=iter(cases)
    done={}
    with concurrent.futures.ThreadPoolExecutor(4) as pool:
        running={}
        free=[0,1,2,3]
        while True:
            while free and not (D/'HALT').exists():
                c=next(pending,None)
                if c is None:break
                slot=free.pop(0)
                running[pool.submit(one,slot,c)]=slot,c
            if not running:break
            for f in concurrent.futures.wait(running,return_when=concurrent.futures.FIRST_COMPLETED)[0]:
                slot,c=running.pop(f)
                free.append(slot)
                e=f.result()
                done[c['run']]=e
                with (D/'progress.txt').open('a') as log:print(time.ctime(),c['run'],c['archetype'],e['status'],e['won'],e['siege_days'],file=log)
                if e['status']!='passed':print(c,e['issues'],flush=True)
                if sum(d['status']!='passed' for d in done.values())>=10:raise RuntimeError('Inspect failures')
    if len(done)!=len(cases):raise RuntimeError('halt')
    return done
def gene(*v):return 'g'+'_'.join(map(str,v))
def panel(prefix,name,policy,n,start=0):
    return [case(prefix+str(i).zfill(3),name,policy[i%len(policy)] if isinstance(policy,list) else policy,seeds[start+i//5],i%5) for i in range(n)]
def evolve():
    rng=random.Random(921451)
    bounds=[[0,35,60,80,95],[0,1,2,4,8],[0,10,25,55,80],list(range(7)),list(range(6)),[0,1,2],[0,1,2],list(range(5)),[35,50,65,75]]
    pop=[[rng.choice(v) for v in bounds] for _ in range(6)]
    history=[]
    for generation in range(3):
        jobs=[case(f'T{generation}{j}{i}','training',gene(*g),seeds[31+generation*4+i],(i+generation)%5) for j,g in enumerate(pop) for i in range(4)]
        results=batch(jobs)
        if any(e['status']!='passed' for e in results.values()):raise ValueError('training failures')
        def fitness(j):
            es=[results[f'T{generation}{j}{i}'] for i in range(4)]
            return sum(int(e['won'])*1000+(0 if e['won'] else e['siege_days']) for e in es)
        ranking=sorted(range(len(pop)),key=fitness,reverse=True)
        history.append([(pop[j],fitness(j)) for j in ranking])
        h.save(D/'evolution.json',history)
        a,z=[pop[j] for j in ranking[:2]]
        pop=[a,z]+[[rng.choice(v) if rng.random()<.22 else rng.choice([a[k],z[k]]) for k,v in enumerate(bounds)] for _ in range(4)]
    return gene(*a)
def check():
    checks=panel('V','validation','control',4)
    res=batch(checks)
    for i,c in enumerate(checks):
        file=D/(str(i+1).zfill(3)+'.part')
        def rows():
            for r in b.lines(file if file.exists() else D/'balance-runs.jsonl'):
                if r.get('run')==str(i+1).zfill(3) and r['type'] in ('turn','terminal-state'):yield r
        diff=b.compare(rows(),(r for r in b.lines(D/'extra'/(c['run']+'.part')) if r['type'] in ('turn','terminal-state')))
        if diff or res[c['run']]['status']!='passed':raise RuntimeError((c,diff))
    print('Four paired traces agree',flush=True)

def survey():
    jobs=panel('H','Historian','control',50,20)
    # 37 matched quartets plus a control and reserve pair
    jobs+=[case(f'M{i:03}','Machiavelli',b.STRATEGIES[i%4],seeds[(i//4)//5],(i//4)%5) for i in range(150)]
    jobs+=panel('A','adaptive',gene(75,2,35,1,5,1,1,0,45),100)
    jobs+=panel('B','aggressive',[gene(55,4,20,4,4,1,1,1,40),gene(65,4,20,5,4,2,1,4,40)],75)
    jobs+=panel('C','economy',[gene(60,4,75,0,t,1,0,0,55) for t in (0,1,3)],75)
    jobs+=panel('D','diplomat',gene(65,1,25,0,5,1,1,0,40),75)
    jobs+=panel('F','fortress',gene(95,0,25,1,4,1,1,0,40),75)
    jobs+=panel('N','naval',gene(70,4,25,3,4,1,1,0,45),50)
    jobs+=panel('I','novice',gene(35,0,10,0,1,0,0,0,70),75)
    jobs+=panel('U','unconventional',gene(45,0,0,4,0,0,2,3,40),50)
    jobs+=panel('X','exploit',[gene(0,0,0,6,0,0,1,0,70),gene(80,4,25,0,4,1,2,0,55),gene(0,0,0,0,0,0,2,0,70)],75)
    jobs+=panel('R','chaos',gene(20,8,10,0,2,0,3,3,65),50)
    assert len(jobs)==900
    random.Random(913).shuffle(jobs)
    put(D/'survey.json',json.dumps(jobs,indent=1))
    return jobs
if __name__=='__main__':
    if 'prep' not in sys.argv:
        subprocess.run([sys.executable,T/'grand_experiments.py',D,'freeze'],check=True)
    players=prep(qa)
    if 'prep' in sys.argv:sys.exit(0)
    while not (D/'balance-runs.jsonl').exists():
        if (D/'STOP').exists() or (D/'HALT').exists():raise RuntimeError('pilot stopped')
        time.sleep(5)
    check()
    jobs=survey()
    champion=evolve()
    hold=panel('E','evolved',champion,50,45)+panel('K','holdout','control',50,45)
    batch(hold)
    results=batch(jobs)
    for c in jobs:
        if results[c['run']]['status']!='passed':
            r=case('Z'+c['run'],c['archetype'],c['strategy'],seeds[56],c['focus'])
            batch([r])
    print('Main survey completed',flush=True)
    subprocess.run([sys.executable,T/'grand_experiments.py',D],check=True)
