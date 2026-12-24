# The light gun beside the rifle in the raid of 20 Dec (machines 20 health). Fight from ../sys-raid-day-1/sums.py. GUESS: 4 pulls a second, 0.5 s to change guns, he hits as often with both. Run: python -B gun.py
import sys,os,random; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-raid-day-1'); sys.dont_write_bytecode=True
import sums as Q
R=dict(DMG=10,RPS=10,MAG=45,REL=2.0)
def use(**k):
    for a,b in {**R,**k}.items(): setattr(Q,a,b)
def sec(d,rps,mag,rel): n=-(-20//d); k=mag//n; return dict(shots_a_machine=n,machines_a_magazine=k,seconds_a_machine_firing=round(n/rps,2),damage_a_second=d*rps,with_reloads=round(d*mag/(mag/rps+rel)))
G={'rifle':(10,10,45,2.),'light gun as in the code':(10,4,14,1.4),'light gun, 20 damage':(20,4,14,1.4)}
for n,g in G.items(): print(n,sec(*g))
for n,(d,r,m,l) in G.items():
    use(DMG=d,RPS=r,MAG=m,REL=l); print(n,'alone, bottomless pockets of magazines')
    sp=Q.SPARE; Q.SPARE=99
    for h in(.3,.5,.7,.9): print('   hits',h,Q.many(h))
    Q.SPARE=sp
