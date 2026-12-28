# cc.py <worktree> <out dir> <assembly> ...: compiles the assemblies in order with Unity's own compiler and the main worktree's last inputs, with the worktree's sources in place of the same files
import sys,os,re,subprocess,glob
wt,out=sys.argv[1:3]; G='D:/Game Dev/GE-coder2-loopc/GrandEngine'; B=G+'/Library/Bee/artifacts/1900b0aEDbg.dag'; os.makedirs(out,exist_ok=True)
D='C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data/DotNetSdk'; dn=glob.glob(D+'/dotnet.exe')[0]; csc=glob.glob(D+'/sdk/*/Roslyn/bincore/csc.dll')[0]; built={}
for a in sys.argv[3:]:
    L=open(f'{B}/{a}.rsp',encoding='utf-8-sig').read().split('\n'); o=[]; srcs=set(); swapped=0
    for l in L:
        l=l.strip()
        if re.match(r'[-/](out|refout|analyzer|additionalfile|pdb)',l): continue
        m=re.match(r'^"?(Assets/.*\.cs)"?$',l.replace('\\','/'))
        if m:
            srcs.add(m.group(1).lower()); continue
        for b,p in built.items():
            if re.search(r'/'+re.escape(b)+r'(\.ref)?\.dll"?$',l.replace('\\','/')): l=f'-r:"{p}"'
        o.append(l)
    if a.endswith('FireScene.Tests') and not any('GE.Survival.One.' in x for x in o): o.append('-r:"'+(glob.glob(B+'/GE.Survival.One.ref.dll')+glob.glob(B+'/GE.Survival.One.dll'))[0].replace('\\','/')+'"')
    # sources: the worktree's own list for the folders of this assembly, so new files are in
    allsrc=[x for x in open(f'{B}/{a}.rsp',encoding='utf-8-sig').read().replace('\\','/').split('\n') if re.match(r'^"?Assets/.*\.cs',x)]
    names=[x.strip().strip('"') for x in allsrc]; dirs={os.path.dirname(n) for n in names}; use=set()
    for d in dirs:
        for n in subprocess.run(['git','-C',wt,'ls-tree','--name-only','HEAD',f'GrandEngine/{d}/'],capture_output=True,text=True).stdout.split('\n'):
            if n.endswith('.cs'): use.add(n[len('GrandEngine/'):])
    for n in names: use.add(n)
    for d in dirs:
        for f in glob.glob(f'{wt}/GrandEngine/{d}/*.cs'): use.add(d+'/'+os.path.basename(f))
    for n in sorted(use):
        w=f'{wt}/GrandEngine/{n}'
        if os.path.exists(w): o.append(f'"{w}"'); swapped+=1
        else: # not laid out in a sparse worktree: from the branch itself
            q=subprocess.run(['git','-C',wt,'show',f'HEAD:GrandEngine/{n}'],capture_output=True)
            if q.returncode==0: x=f'{out}/src/{n}'; os.makedirs(os.path.dirname(x),exist_ok=True); open(x,'wb').write(q.stdout); o.append(f'"{os.path.abspath(x)}"')
    if a.endswith('WatchBeam.Editor'): o.append('-r:"'+(glob.glob(B+'/GE.Survival.Dig2.ref.dll')+glob.glob(B+'/GE.Survival.Dig2.dll'))[0].replace(chr(92),'/')+'"')
    dll=os.path.abspath(f'{out}/{a}.dll').replace('\\','/'); o.append(f'-out:"{dll}"'); r=os.path.abspath(f'{out}/{a}.rsp'); open(r,'w',encoding='utf-8').write('\n'.join(o))
    p=subprocess.run([dn,csc,'-nologo','-noconfig','@'+r],cwd=G,capture_output=True,text=True); e=sorted({x[-330:] for x in (p.stdout+p.stderr).split('\n') if ' error ' in x or 'error CS' in x})
    print(a,'exit',p.returncode,'errors',len(e),'from the worktree',swapped); print('\n'.join(e[:8])); built[a]=dll
