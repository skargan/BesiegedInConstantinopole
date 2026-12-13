"""Fresh matched focus panel, adaptive ablations, and QA repeats."""
import grand_audit as g
from grand_retry import corrected
import random,json
corrected()
seeds=random.Random(301453).sample(range(10000000,2000000000),15)
assert not set(seeds)&set(g.seeds)
specs={'P':('passive',g.gene(0,0,0,0,0,0,1,0,70)),
       'A':('adaptive-fresh',g.gene(75,2,35,1,5,1,1,0,45)),
       'D':('no-aid',g.gene(75,0,35,1,5,1,1,0,45)),
       'R':('no-recruit',g.gene(75,2,35,0,5,1,1,0,45)),
       'F':('lower-repairs',g.gene(35,2,35,1,5,1,1,0,45))}
jobs=[g.case(f'S{k}{i:02}{f}',role,policy,seed,f) for k,(role,policy) in specs.items() for i,seed in enumerate(seeds[:15 if k=='P' else 6]) for f in range(5)]
random.Random(124).shuffle(jobs)
g.put(g.D/'ablation.json',json.dumps(jobs,indent=1))
if __name__=='__main__':g.batch(jobs)
