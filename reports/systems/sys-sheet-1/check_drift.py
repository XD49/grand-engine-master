# SYS-SHEET-1, the check that catches a rule changed in the code while the sheet still looks right. No Unity needed.
#   python -B check_drift.py [commit]            numbers and rule code of that commit against the sheet's
#   python -B check_drift.py --results file.csv  results the game printed (name,value) against the sheet's
#   python -B check_drift.py --accept commit     take the rule code of this commit as known, AFTER the sheet's formulas were changed to match
import sys,os,re,csv,hashlib,subprocess,json
sys.dont_write_bytecode=True; HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,HERE); import data as D
SEAL=os.path.join(HERE,"rules_seal.json"); CSVF=os.path.join(HERE,"numbers.csv"); BAD=0; cache={}; OVER={}
def text(path,commit):
    if path[0]=="/": commit="HEAD"       # papers live on main
    p=path[1:] if path[0]=="/" else D.ROOT+path
    if p in OVER: return OVER[p]
    if (p,commit) not in cache:
        q=subprocess.run(["git","show",f"{commit}:{p}"],capture_output=True,cwd=HERE); cache[p,commit]=q.stdout.decode("utf-8","replace").replace("\r","") if q.returncode==0 else None
    return cache[p,commit]
def code(t): return "\n".join(re.sub(r"\[Tooltip\((?:\"(?:\\.|[^\"\\])*\")\)\]",lambda m:"",l) if "Tooltip" in l else l for l in t.split("\n"))
def find(path,pat,commit):      # -> (value, line) or (None, why)
    t=text(path,commit)
    if t is None: return None,"file gone"
    if path.endswith(".cs"): t="\n".join("" if l.strip().startswith("//") else l for l in code(t).split("\n"))
    if pat.startswith("@count:"): k=pat[7:]; ls=[i+1 for i,l in enumerate(t.split("\n")) if k in l]; return float(len(ls)),ls[0] if ls else 0
    if pat=="@case":
        ls=[(i+1,l) for i,l in enumerate(t.split("\n")) if "FindModel.AmmoCase, at" in l]; n={1. if (m:=re.search(r"magazines?(?: x(\d+))?",l)) and not m[1] else float(m[1]) if m else 0. for _,l in ls}
        return (n.pop(),ls[0][0]) if len(n)==1 else (None,"cases differ")
    if pat=="@boxfull": pat=r"\bboxFullMags\s*=\s*"+D.N
    m=re.search(pat,t); return (float(m[1]),t[:m.start(1)].count("\n")+1) if m else (None,"not found")
def allrows():
    for x in D.R: yield x["name"],x["today"],x["homes"]
    for n,w,u,v,h in D.CONST: yield n,v,h
    for i,(a,n) in enumerate(D.WAVE): yield f"raid.wave{i+1}_at_s",a,[(D.RC,D.arr("atS",i),True,"This one counts")]; yield f"raid.wave{i+1}_machines",n,[(D.RC,D.arr("machines",i),True,"This one counts")]
def rule(f,start,n,commit):
    t=text(f,commit)
    if t is None: return None,0
    ls=t.split("\n"); at=[i for i,l in enumerate(ls) if start in l and not l.strip().startswith("//")]
    if not at: return None,0
    b=[re.sub(r"\s+"," ",re.sub(r"\s//.*$","",re.sub(r"/\*.*?\*/","",l))).strip() for l in ls[at[0]:at[0]+n]]
    return hashlib.sha256("\n".join(b).encode()).hexdigest()[:16],at[0]+1
def main(commit):
    bad=0; seal=json.load(open(SEAL)) if os.path.exists(SEAL) else {}
    k=0
    for name,today,homes in allrows():
        for f,p,used,why in homes:
            v,l=find(f,p,commit); k+=1
            if v is None: print(f"NUMBER LOST     {name}: {f}: {l}"); bad+=1
            elif used and abs(v-today)>1e-6: print(f"NUMBER CHANGED  {name}: the sheet was filled with {today:g}, the code has {v:g} ({f}:{l})"); bad+=1
    for what,tabs,f,s,n in D.RULES:
        h,l=rule(f,s,n,commit)
        if h is None: print(f"RULE LOST       {what} ({f}). The tabs that copy it: {tabs}"); bad+=1
        elif h!=seal.get(what): print(f"RULE CHANGED    {what} ({f}:{l}). The tabs that copy it: {tabs}"); bad+=1
    print(f"{commit}: {k} places and {len(D.RULES)} rules read, {bad} differ from the sheet"); return bad
def results(path):
    sheet={r[0]:float(r[1]) for r in csv.reader(open(CSVF,encoding="utf-8-sig")) if r and r[0].startswith("check.")}; game={r[0]:float(r[1]) for r in csv.reader(open(path,encoding="utf-8-sig")) if r and r[0].startswith("check.")}; bad=0
    for n,v in sheet.items():
        if n not in game: print(f"RESULT MISSING  {n}: the game did not print it"); bad+=1
        elif abs(game[n]-v)>max(.01,abs(v)*.01): print(f"RESULT DIFFERS  {n}: sheet {v:g}, game {game[n]:g}. A rule has changed"); bad+=1
    print(f"{len(sheet)} results, {bad} differ"); return bad
if __name__=="__main__":
    a=sys.argv[1:]
    if a[:1]==["--accept"]: json.dump({w:rule(f,s,n,a[1])[0] for w,_,f,s,n in D.RULES},open(SEAL,"w"),indent=1); print("sealed",a[1]); sys.exit(0)
    sys.exit(1 if (results(a[1]) if a[:1]==["--results"] else main(a[0] if a else D.COMMIT)) else 0)
