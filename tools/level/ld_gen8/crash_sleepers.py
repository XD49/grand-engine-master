import json,os,subprocess,sys,re
S=os.environ['S']; O=S+'/cpl'; R={r['seed']:r for r in json.load(open(S+'/cp.json'))}; OLD={w['seed']:w for w in json.load(open('reports/level/ld-sleeper-game-2/sleepers_game_land_40.json'))['worlds']}
def dump(s,x,z,lst):
    e=dict(os.environ,EDGE='5000',SCALE='0.75',SLEEPERS=lst,OX=str(x),OZ=str(z)); o=subprocess.run(["C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data/DotNetSdk/dotnet.exe","exec",S+"/patch/M/raid.dll",".claude/worktrees/coder3-crash-watcher-460f05/GrandEngine/Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset",str(s),f"{O}/live{s}",str(x-600),str(z-600),"1200","1200"],env=e,capture_output=True,text=True); open(f'{O}/log{s}.txt','w').write(o.stdout+o.stderr); return o.stdout
for s in map(int,sys.argv[1:]):
    dx,dz=R[s]['from_old']; x,z=8+dx,-130+dz; open(f'{O}/none{s}.txt','w').close(); dump(s,x,z,f'{O}/none{s}.txt'); bad=[]
    keep=[f"keep={p['sleeper_from_crash_xz'][0]-dx},{p['sleeper_from_crash_xz'][1]-dz},{int(p['easy'])}" for p in OLD[s]['proof_places']]
    for go in range(12):
        q=subprocess.run([sys.executable,'-W','ignore','tools/level/ld_gen8/sleeper_game2.py',O,f'{O}/out{s}.json',str(s)]+keep+bad,env=dict(os.environ,OXZ=f'{x},{z}'),capture_output=True,text=True)
        if q.returncode: print(s,'FAIL',q.stderr[-400:]); break
        P=json.load(open(f'{O}/out{s}.json'))['places']; open(f'{O}/list{s}.txt','w',newline='\n').write(f"{s} {x} {z}"+''.join(f" {o['xz'][0]:.1f} {o['xz'][1]:.1f} {o['faces']} {int(o['easy'])} {o['way_steep']} {o['way_ice']}" for o in P)+'\n'); l=dump(s,x,z,f'{O}/list{s}.txt'); no=re.findall(r'SEEN (\S+) (\S+) .*False',l)
        if not no: break
        bad+=[f'{a},{b}' for a,b in no]
    print(s,(dx,dz),q.stdout.strip()[:420],'| game check:',l.count('as listed'),'listed',l.count('moved'),'moved',l.count('LEFT'),'fail',l.count('TOO NEAR'),'near, not seen',bad,'kept',len([1 for k in keep if any(abs(float(k[5:].split(',')[0])-o['xz'][0])<.2 and abs(float(k.split(',')[1])-o['xz'][1])<.2 for o in P)]),flush=True)
