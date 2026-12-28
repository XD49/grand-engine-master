# SYS-SMALL-FINDS-1: what the finds give together. Run: python -B sums.py > sums_out.txt
# kind: (how many in my example, what each gives). Kinds that take turns are written as halves.
K={'torn piece':(4,dict(metal=2,powder=.5,matches=1)),'crate, chute':(2,dict(powder=1,tin=1,cloth=3)),'dead soldier, camp':(1,dict(powder=1,matches=2,cloth=1)),
'dead soldier, alone':(4,dict(cloth=1,injector=1/8,ration=1/4,powder=5/16,tin=5/16)),'pilot and mast':(1,dict(suit=1)),'small wreck':(1,dict(wood=10,matches=2,injector=1,ration=1,pistol=1,powder=2,metal=40))}
def total(mul=1):
    t={}
    for n,(c,g) in K.items():
        c*=mul if 'pilot' not in n and 'small' not in n else 1
        for k,v in g.items(): t[k]=t.get(k,0)+c*v
    return t
for m in(1,2,3): t=total(m); print(f'finds x{m}:',sum((c*m if "pilot" not in n and "small" not in n else 1) for n,(c,g) in K.items()),'man-made;',t,'| magazines he can make from the powder:',t['powder'])
print('the crash itself (CrashWatchSettings.finds): 5 magazines + 5 powder tins = 10; cloth 4, tins 2, matches 2')
t=total(); print('cloth: finds',t['cloth'],'+ crash 4 =',t['cloth']+4,'| needed 3 + 3 = 6 | magazines: wakes with 1 + 5 at the crash = 6 = spareMagsMax, so full')
print('the raid by SYS-RAID-DAY-1: 362 rounds at 25% hits =',round(362/45,1),'magazines; at most about 440 =',round(440/45,1))
print('a detour: 60 m aside and 60 m back at 100 m a minute (SYS-COST-1) =',120/100,'min =',f'{1.2/20:.0%} of the light')
print('sticks by chopping a big tree: 48 in 3.9 min =',round(48/3.9,1),'a minute;',round(1.2*48/3.9),'in the time of that detour')
