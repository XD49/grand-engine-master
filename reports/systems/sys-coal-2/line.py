# SYS-COAL-2, the line at the fire: how much fuel a night eats, in the ordinary night and in a blizzard night, behind walls. Run: python -B line.py > line_out.txt
# Burning rule: x(1 + 0.25 x wind at the fire) (WindShelter.cs). Blizzard: the shape and numbers of WeatherSim.cs / ClimateProfile.cs: wind to 15 m/s at the peak, 10 to 14 minutes long in all, 3.8 m/s around it; the burning feels at most 12 m/s (WoodFire.cs 361). The crash world does not run that weather yet.
import math; from sums import *
_NW=C.nwind; QUIET=float(os.environ.get('Q','3.8')); PEAK=15.
def storm(start,length): return lambda t: QUIET+(PEAK-QUIET)*math.sin(math.pi*(t-start)/length) if start<t<start+length else QUIET
NIGHTS={'ordinary night':_NW,'blizzard 10 min, dusk to dawn':storm(0,10),'blizzard 14 min, over the whole night':storm(-2,14),'late blizzard, starts at 01:00':storm(5,10),'as calm as at dusk all night':lambda t:_NW(1.25)}
def eats(w,cut,a=0.,b=10.):
    t=a; u=0.
    while t<b-1e-9: u+=(1+.25*min(12,w(t)*(1-cut)))/60; t+=1/60
    return u
def go(w,cut,left):          # minute at which this fuel is gone
    t=0.
    while left>0 and t<60: left-=(1+.25*min(12,(w(t) if t<10 else C.DAYWIND)*(1-cut)))/60; t+=1/60
    return t
def clock(t): m=round((19+t/C.HOUR)*60)%1440; return f'{m//60:02}:{m%60:02}' if t<10 else 'morning'
if __name__=="__main__":
    CUT=(.85,.76,.59,.42,.25,0)
    print('fuel for dusk to dawn, in still-air minutes. walls keep out',[f'{c:.0%}' for c in CUT])
    for n,w in NIGHTS.items(): print(f'  {n:40}',[round(eats(w,c),1) for c in CUT],'| loads of 2 logs (7 min)',[round(eats(w,c)/LOG,1) for c in CUT],'| share of a crate',[f'{eats(w,c)/COAL:.0%}' for c in CUT])
    print('what the fire has at dusk -> gone at')
    for left in(7,14,17,20,21,28,35):
        for c in(.85,.76,.59,.25): print(f'  {left} min, walls {c:.0%}:',{n.split(",")[0]:clock(go(w,c,left)) for n,w in NIGHTS.items()})
    print('does he stay warm if the fire lasts? made clothes, wood / coal, same air as an ordinary night (guess)')
    for n,w in NIGHTS.items():
        C.nwind=w
        for s in(.89,.7,.5,.3): print('  ',n+',',f'{s*85:.0f}%',*[C.say(C.night(6,lambda t:k*(C.openfire(w(t))+(WOOD-C.openfire(w(t)))*s),shelter=s)) for k in(1,UP)],sep=' | ')
    C.nwind=_NW
    print('THE WIND OF DUSK KEPT ALL NIGHT (1.2 m/s): fuel needed',[round(10*(1+.25*1.2*(1-c)),1) for c in CUT])
    for c in(.85,.76,.59,.25): f=10*(1+.25*1.2*(1-c)); print('  ',c,'just enough by that count, really out at',clock(go(NIGHTS['ordinary night'],c,f)),'; 12 min out at',clock(go(NIGHTS['ordinary night'],c,12)))
