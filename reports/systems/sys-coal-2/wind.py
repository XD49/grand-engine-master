# SYS-COAL-2: how long a crate really burns behind walls, and when it goes out. python -B wind.py > wind_out.txt
# Rule in the game (WindShelter.cs, eatPerMs 0.25): fuel burns away x(1 + 0.25 x wind that reaches the fire). Day = minutes 0-20 after dawn, night = 20-30.
from sums import *
def wind(t): t%=30; return C.DAYWIND if t<20 else C.nwind(t-20)
def lasts(crate,start,cut):
    left=crate; t=start
    while left>0: left-=(1+.25*wind(t)*(1-cut))/60; t+=1/60
    return t-start
if __name__=="__main__":
    print("crate (still air) | walls cut the wind by | lasts, shortest-longest | fed at which whole minute of the day does he lose health or die, nobody relights")
    for crate in(90,95,100,105,110):
        for cut in(.85,.75,.59,.25):
            L=[lasts(crate,s,cut) for s in range(0,21)]; bad=[];hurt=[]
            for s,l in enumerate(L):
                out=(s+l)%30
                if out>=20:
                    off=out-20; r=C.night(6,lambda x:HOT if x<off else 0,shelter=cut/.85)
                    if r[0] is not None: bad.append(s)
                    elif r[2]<100: hurt.append(s)
            print("  %3d | %2d%% | %.0f-%.0f min | dies: %s | hurt: %s"%(crate,cut*100,min(L),max(L),bad or "-",hurt or "-"))
