# The strength for each growth past the top, the warning, the bad day. Run: python -B pick.py
from grow import *
for p in((0,0),(0,20),(0,40),(0,60),(0,80),(5,40)):
    for G in(1.6,1.7,1.8,1.9,2.):
        a=[walkY(s,x,v,p,G=G) for s in W for x,v in CASES]; n=[walkY(s,x,v,p,False,G) for s in W for x,v in CASES]; f=[walkY(s,1/1.15,1.2,p,False,G) for s in W]
        print(p,G,'suit',sum(z.dead is None for z in a),'health',round(min(0 if z.dead else z.lowh for z in a)),'| no suit lives',sum(z.dead is None for z in n),'hurried lives',sum(z.dead is None for z in f),'| bite, last turn, s past the top',[( (walkY(s,1,1.2,p,False,G).sg['bite'][0]-walkY(s,1,1.2,p,False,G).top), latest(s,p,G=G)) for s in W])
print('health lost by the one who turns late: health at the foot after n s, pick (0,40) 1.8')
for n in(15,30,45,60,75,90): print(' ',n,[str(back(s,n,(0,40),G=1.8)) for s in W])
print('windy day 2 m/s, no suit: bite, last turn',[(round(walkY(s,1,2.,(0,40),False,1.8).sg['bite'][0]-walkY(s,1,2.,(0,40),False,1.8).top),latest(s,(0,40),G=1.8,wind=2.)) for s in W])
print('who fails when it grows before the top');
for p in((10,0),(20,0),(40,0)): print(' ',p,[(s,round(1/x,2),v,str(z)) for s in W for x,v in CASES if (z:=walkY(s,x,v,p)).dead])
print('bad day in the suit, low 2, extra by growth')
for p in((0,0),(0,40)):
    for G in(2.5,3.,3.5):
        r=[]
        for s in W:
            z=walkY(s,1,2.,p,True,G); r.append((str(z),'bite',round(z.sg.get('bite',(0,0))[0]-z.top),{k:round(v[0]-z.top) for k,v in z.sg.items()},'last turn',latest(s,p,G=G,wind=2.,suit=True)))
        print(p,G,r)
for s in W: z=walkY(s,1,1.2,(0,40),False,1.8); print('signs at the pick, normal day, no suit',s,{k:round(t-z.top) for k,(t,_) in z.sg.items()},'dead',round(z.dead*60-z.top))
