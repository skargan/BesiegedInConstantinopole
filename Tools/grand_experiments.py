"""Freeze the development code and run private matched balance experiments on QA52 content."""
import grand_audit as g
import subprocess,sys,os,json,shutil
from pathlib import Path
h,b,D=g.h,g.b,g.D
src=D/'snapshot'
def freeze():
    if not (src/'sources.json').exists():
        files=[p for p in (g.root/'Assets').rglob('*.cs') if 'Editor' not in p.parts]
        hashes={}
        for p in files:
            rel=p.relative_to(g.root)
            out=src/rel
            out.parent.mkdir(parents=True,exist_ok=True)
            shutil.copyfile(p,out)
            hashes[rel.as_posix()]=h.digest(out)
        assert all(h.digest(g.root/p)==v for p,v in hashes.items())
        h.save(src/'sources.json',hashes)
        (src/'git.txt').write_bytes(subprocess.check_output(['git','rev-parse','HEAD'])+subprocess.check_output(['git','status','--short']))
    return b.read(src/'sources.json')
def build(name):
    files=freeze()
    dest=D/(name+'Yarn')
    for p in g.qa.rglob('*'):
        if not p.is_file():continue
        rel=p.relative_to(g.qa)
        if p.name=='Assembly-CSharp.dll' or rel.parts[0] in ('Saves','Captures'):continue
        target=dest/rel
        if not target.exists():
            target.parent.mkdir(parents=True,exist_ok=True)
            os.link(p,target)
    m=dest/h.DATA/'Managed'
    paths=[]
    for f,sha in files.items():
        p=src/f
        assert h.digest(p)==sha
        s=p.read_text(encoding='utf-8-sig')
        original=s
        if name in ('strict','middle','hard') and p.name=='CampaignHUD.cs':
            s=g.replace(s,'VariableSingleton.GetIntVariable("iJanissaries") == 0) reason','VariableSingleton.GetIntVariable("iJanissaries") + VariableSingleton.GetIntVariable("iOttLightCavalry") == 0) reason')
        if name in ('middle','hard') and p.name=='FinalStand.cs' and 'double pressure=attack/' in s:
            s=g.replace(s,'attack*=OttomanDirector.AssaultEffectiveness;', 'attack*=OttomanDirector.AssaultEffectiveness*'+('1.10' if name=='middle' else '1.25')+';')
        elif name in ('middle','hard') and p.name=='FinalStand.cs':
            s=g.replace(s,'incoming*.7)','incoming*'+('.85' if name=='middle' else '1.0')+')')
            s=s.replace('Stop 70% of this wave', 'Stop 85% of this wave' if name=='middle' else 'Stop 100% of this wave')
            if name=='hard':s=g.replace(s,'*.27*(choice','*.35*(choice')
        if s!=original:
            p=D/'variants'/name/p.name
            g.put(p,s)
        paths.append(p)
    dll=m/'Assembly-CSharp.dll'
    rsp=D/(name+'Yarn.rsp')
    if not dll.exists():
        rsp.write_text('\n'.join(['/target:library','/nostdlib+','/deterministic+','/analyzer:Packages/YarnSpinner-Unity-main/YarnSpinner-Unity-main/SourceGenerator/YarnSpinner.Unity.SourceCodeGenerator.dll','/define:DEVELOPMENT_BUILD;UNITY_STANDALONE_WIN;UNITY_STANDALONE;UNITY_2022_3_OR_NEWER',f'/out:"{dll}"',*[f'/r:"{p}"' for p in sorted(m.glob('*.dll')) if p!=dll],*[f'"{p}"' for p in paths]]))
        with (D/(name+'Yarn.log')).open('w') as log:
            subprocess.run([h.UNITY/'NetCoreRuntime/dotnet.exe',h.UNITY/'DotNetSdkRoslyn/csc.dll','@'+str(rsp)],check=True,stdout=log,stderr=subprocess.STDOUT,timeout=140)
    return dest
if __name__=='__main__':
    if 'freeze' in sys.argv:
        for name in ('dev','strict','middle','hard'):print(build(name))
    else:
        subprocess.run([sys.executable,g.T/'grand_retry.py',D],check=True)
        from grand_retry import corrected
        for name,id,n in [('Version-51','L',30),('dev','J',50),('strict','P',25),('middle','Q',25),('hard','W',25)]:
            if 'variants' in sys.argv and id=='L':continue
            old=id=='L'
            corrected(g.root/'Builds/Version-51' if old else build(name),old)
            cases=g.panel(id,name,'control',n)
            g.batch(cases)
        if 'variants' in sys.argv:sys.exit(0)
        corrected()
        g.batch(g.panel('Y','active-stand',g.gene(80,4,25,0,4,1,1,0,55),50))
        subprocess.run([sys.executable,g.T/'grand_naval.py',D],check=True)
