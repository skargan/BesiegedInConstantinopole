"""Summarise only terminal campaigns. Python standard library, offline."""
import sys,json,csv,statistics as st,collections as co,random,math,hashlib
from pathlib import Path
from balance import lines,FOCUSES
D=Path(sys.argv[1]).resolve()
dest=D/'review'
dest.mkdir(exist_ok=True)
def chunks():
    batch=[]
    for r in lines(D/'balance-runs.jsonl'):
        if r['type']=='run':batch=[r]
        elif batch:
            batch.append(r)
            if r['type']=='end':
                yield batch
                batch=[]
    for p in sorted((D/'extra').glob('*.part')):
        if p.exists():yield list(lines(p))
def write(file,rows):
    with (dest/file).open('w',newline='',encoding='utf-8-sig') as f:
        w=csv.DictWriter(f,fieldnames=rows[0].keys());w.writeheader();w.writerows(rows)
def score(r):
    return sum(a['win'] for a in r)
def pct(x):return round(100*x,1)
def mean(r,k):return round(st.mean(a[k] for a in r),2)
def summarise(r):
    return dict(n=len(r),wins=score(r),rate=pct(score(r)/len(r)),days=st.median(a['days'] for a in r),stand=sum(a['wave']>0 for a in r),field=sum(a['ending']=='field-victory' for a in r),popular=sum(a['ending']=='popular-support' for a in r),hunger=sum(a['hunger'] for a in r),gold=mean(r,'gold'),assaults=mean(r,'assaults'),repair=mean(r,'repair'),relief=mean(r,'relief'),blockade=mean(r,'blockadeDays'),rests=mean(r,'rests'))
def group(r,key):
    d=co.defaultdict(list)
    for a in r:d[a[key]].append(a)
    return [{key:k,**summarise(v)} for k,v in sorted(d.items())]
def process(rows):
    c=rows[0];e=rows[-1];i=c['run'];p=i[0]
    cohort={'S':'Stress','O':'Fleet','L':'V51','J':'Dev','P':'Strict','Q':'Middle','W':'Hard','V':'Replay','T':'Training','K':'Holdout','E':'Holdout','Y':'Orders'}.get(p,'Main')
    if p=='Z':cohort='Spare'
    role=c.get('archetype','Historian')
    s={}; actions=co.Counter();strong=0; last=0;recruits=0;early='';orders=[];faults=0;minmorale=100;minfood=10**9; opens=0
    def n(key):return int(s.get(key,0) or 0)
    def mounted():return sum(n('iOttUnit'+k) for k in ('HouseHorse','Timariot','Akinci','Serb'))
    pre=None; observations=0; supportWarning=None; firstHunger=None
    for t in rows[1:-1]:
        for x in t.get('changes',[]):
            s[x['field']]=x['value']
        if t['type']=='turn' and t['siege']:
            last+=1;observations+=1
            if supportWarning is None and 0<float(s.get('fPeopleRep') or 0)<.25:supportWarning=t['siegeDay']
            if firstHunger is None and n('iHungerDays')>0:firstHunger=t['siegeDay']
            if n('iTurkShips')*2>3*n('iShips'):strong+=1
            if n('iShips')*2>3*n('iTurkShips'):opens+=1
            minmorale=min(minmorale,n('iMorale'))
            minfood=min(minfood,n('iProvisions'))
            if n('iSiegeTaxPlan')==4 and n('iFocus')!=2:faults+=1
        for node,kind,d in t.get('actions',[]):
            actions[kind]+=1
            if kind=='choice':early=node
            if kind=='commission':recruits+=int(d.split()[1])
            if kind=='stand':orders.append(d)
            if kind=='modal' and d.startswith('Hold the square'):actions['hold']+=1
    end=e['ending_id']
    if n('iFinalStandStage')==5:end='martyr-win'
    if e['won'] and n('iFinalStandSultanDead'):end='standard-win'
    return dict(id=i,cohort=cohort,role=role,policy=c.get('strategy','control'),focus=c['focus'],seed=c['seed'],win=int(e['won']),days=e['siege_days'],ending=end,turns=e['turns'],wave=n('iFinalStandLastWave'),gold=n('iMoney'),grain=n('iProvisions'),population=n('iPopulation'),ships=n('iShips'),enemyShips=n('iTurkShips'),siegeSamples=observations,blockadeDays=strong,seaControlDays=opens,ammo=n('iAmmunition'),warningDay=supportWarning,hungerDay=firstHunger,hunger=int(e['first_hunger']!=None),minimumGrain=minfood if last else -1,peopleRep=round(100*float(s.get('fPeopleRep') or 0)),personality=n('iOttPersonality'),moraleMin=minmorale if last else -1,discipline=n('iOttLastDiscipline'),mounted=mounted(),specialists=n('iOttUnitMiner')+n('iOttUnitEngineer'),assaults=actions['assault'],rests=actions['order'],commissioned=recruits,commissions=actions['commission'],purchases=actions['purchase'],audiences=e['orders'].get('audience',0),repair=e['orders'].get('repair',0),relief=e['orders'].get('relief',0),battery=e['orders'].get('battery',0),sally=sum(v for k,v in e['orders'].items() if k.startswith('sally')),taxFaults=faults,orders=' | '.join(orders),lastEvent=early,tech=len(e['technologies']),date=next(t['date'] for t in rows if t['type']=='terminal-state'),cause=e['cause'],elapsed=e['elapsed'])
runs=[];bad=[];digests={}
for p in (D/'extra').glob('*.failed*'):
    r=list(lines(p));bad.append([r[0],r[-1]])
for rows in chunks():
    if rows[-1]['status']!='passed':
        bad.append([rows[0],rows[-1]]);continue
    runs.append(process(rows))
    digests[rows[0]['run']]=hashlib.sha256(json.dumps([t['fingerprint'] for t in rows if t['type'] in ('turn','terminal-state')]).encode()).hexdigest()
(dest/'invalid.json').write_text(json.dumps(bad,indent=2))
write('campaigns.csv',runs)
main=[a for a in runs if a['cohort']=='Main']
print('Main',summarise(main),'invalid',len(bad),'total incl extra',len(runs),'taxFaults',sum(a['taxFaults'] for a in runs))
for k in ['role','focus','ending','personality','cohort','policy']:
    rows=group(main if k!='cohort' else runs,k)
    write(k+'.csv',rows)
    if k in ['role','ending','focus']:print(k,[(list(d.values())[0],d['wins'],d['n'],d['days']) for d in rows])
def pairs(a,z):
    left={(x['seed'],x['focus']):x for x in a}
    return [(left[x['seed'],x['focus']],x) for x in z if (x['seed'],x['focus']) in left]
def paired(label,a,z):
    ps=pairs(a,z)
    if not ps:return
    diffs=co.defaultdict(list)
    for x,y in ps:diffs[x['seed']].append(y['win']-x['win'])
    rnd=random.Random(921);means=[st.mean(v) for v in diffs.values()]
    boot=sorted(sum(rnd.choices(means,k=len(means)))/len(means) for _ in range(3000))
    return dict(comparison=label,n=len(ps),seeds=len(means),base=sum(x['win'] for x,y in ps),test=sum(y['win'] for x,y in ps),gain=sum(y['win']>x['win'] for x,y in ps),loss=sum(y['win']<x['win'] for x,y in ps),clusterDelta=pct(st.mean(means)),lo=pct(boot[75]),hi=pct(boot[2924]),medianDayChange=st.median(y['days']-x['days'] for x,y in ps))
def ids(prefix):return [a for a in runs if a['id'].removeprefix('Re').startswith(prefix)]
hist=[a for a in main if a['role']=='Historian']
controls=pairs(hist,[a for a in ids('M') if a['policy']=='control'])
print('Matched control traces',sum(digests[x['id']]==digests[y['id']] for x,y in controls),'/',len(controls))
write('replication.csv',[dict(control=x['id'],repeat=y['id'],sameTrace=digests[x['id']]==digests[y['id']],sameEnding=x['ending']==y['ending'],sameDays=x['days']==y['days']) for x,y in controls])
if ids('S'):write('stress.csv',group(ids('S'),'role'))
if '--verify' in sys.argv:
    assert len(main)==1000 and len(digests)==len(runs)
    assert len(controls)==38
    assert all((x['ending'],x['days'])==(y['ending'],y['days']) for x,y in controls)
    assert all(not a['taxFaults'] for a in runs)
    assert all(len(ids(p))==n for p,n in [('K',50),('E',50),('L',30),('J',50),('P',25),('Q',25),('W',25),('V',4),('Y',50),('O',30),('T',72),('S',195)])
    assert not {x['seed'] for x in main+ids('T')} & {x['seed'] for x in ids('K')+ids('E')+ids('S')}
comparisons=[paired('evolution vs Historian',ids('K'),ids('E')),paired('52 vs 51',ids('L'),hist),paired('dev vs 52',hist,ids('J')),paired('final orders vs hold',hist,ids('Y'))]
comparisons.append(paired('early fleet vs naval',ids('N'),ids('O')))
for p in 'DRF':comparisons.append(paired('S'+p+' vs fresh adaptive',ids('SA'),ids('S'+p)))
for p in 'PQW':comparisons.append(paired(p+' vs dev',ids('J'),ids(p)))
for p in 'ABCD FNIUXR'.replace(' ',''):comparisons.append(paired(p+' vs Historian',hist,ids(p)))
for v in ('reserve','granary','envoys'):
    comparisons.append(paired(v+' vs control',[a for a in ids('M') if a['policy']=='control'],[a for a in ids('M') if a['policy']==v]))
comparisons=[a for a in comparisons if a]
if comparisons:write('paired.csv',comparisons)
print('extra',co.Counter(r['cohort'] for r in runs))
print('field',[(r['id'],r['mounted']) for r in main if r['ending']=='field-victory'][:8])
print('roots',co.Counter((r['ending'],r['lastEvent']) for r in main if not r['days']).most_common(6))
print('early',sorted((r['days'],r['id']) for r in main if r['win'])[:6])
template=Path(__file__).with_name('grand_dashboard.html')
if template.exists():
    (dest/'dashboard.html').write_text(template.read_text(encoding='utf-8-sig').replace('/*DATA*/',json.dumps(runs,ensure_ascii=False).replace('</','<\\/')).replace('/*PAIRS*/',json.dumps(comparisons)),encoding='utf-8')
