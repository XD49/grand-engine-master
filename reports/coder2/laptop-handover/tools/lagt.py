import sys,re
for l in open(sys.argv[1],encoding="utf-8"):
    p=l.rstrip("\n").split("|")
    if p[0]=="P" and p[3]=="main" and p[4]=="self": print("\n"+p[1],p[5],"SELF",[q for q in p[6:] if "LAGT" in q or "WoodFireRig" in q or "GC." in q][:14])
    if p[0]=="L" and p[2]=="main": print("   ",p[3],[re.sub(r"^\S+dll!","",q) for q in p[4:15]])
