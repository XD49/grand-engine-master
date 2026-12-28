# LD-RAID-GROUND-1: how many good places on the game's land also have the coder's straight way (nothing over N degrees in 2 m steps, no water within 3 m)
import sys; _z=sys.argv; sys.argv=['raid2.py',_z[1],'x']; s2=open('tools/level/ld_gen8/raid2.py',encoding='utf8').read(); exec(s2[:s2.index('F=_y[1]; O=[]')]); F=_z[1]; exec(s2[s2.index('SEAT={'):s2.index('for s,((sx')])
for s,((sx,sy,sz),h0) in SEAT.items():
    L=Land(f'{F}/live{s}_0',-600,-600,1200,1200); ex,ez=sx-8,sz+130; k=1-65/math.hypot(ex,ez); eye=(ex*k,sy+925,ez*k); n=dict(all=0,flat=0,seen=0,steep=0,water=0,both=0,good=0); B=[]; dg=[]
    def line(x,z):
        m=math.hypot(x,z); t=np.arange(0,m,2.)/m; g=L.at(L.raw,x*t,z*t); return math.degrees(math.atan(np.abs(np.diff(g)).max()/2)),2*int((L.at(L.dw,x*t,z*t)<=3).sum())
    for z in range(-590,591,10):
        for x in range(-590,591,10):
            r=math.hypot(x,z)
            if not 300<=r<=580: continue
            n['all']+=1
            if float(L.at(L.dw,x,z)[0])<=25 or L.steep(x,z)>20: continue
            n['flat']+=1
            if not sight(L,eye,x,z): continue
            n['seen']+=1; a,w=line(x,z); n['steep']+=a>25; n['water']+=w>0; n['both']+=a>25 and w>0; n['good']+=a<=25 and w==0; dg.append(a)
    print('seed',s,n,'straight way steepest: least',round(min(dg)),'median',round(float(np.median(dg))))
    for o in json.load(open(_z[2])):
        if o['land']=='game' and o['seed']==s: a,w=line(*o['xz']); print('   place',o['place'],'straight way steepest',round(a),'deg, water',w,'m')
