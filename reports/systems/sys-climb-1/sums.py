# SYS-CLIMB-1: stamina and warmth on the two cliff lines. Inputs: MoveSettings.asset (0.25 x 2 = 0.5 a metre, rest 5/s after 2 s),
# CLIMB-1e (35-48 a 6 m wall of 75 deg), LD-CLIFF-1 heights, 0.06 deg a metre, the cold from ../cold_rules.py.
# weather: the code's rule (FreeClimber.Drain): cold in full at -30 without the wind, wind in full at 15 m/s; the blizzard of CLIMB-1e is -15.8 air, 15 m/s
def storm(cold,wind,air=-15.8): return (1+(cold-1)*-air/30)*wind
H=25; WORST=storm(1.2,1.3)
print('blizzard x%.2f'%WORST,'| the rule against CLIMB-1e, 90 and 65 deg:',{m:[round(v*storm(m,m)) for v in (35,48)] for m in (1.25,1.5)},'measured 50 68, 67 91')
for n,a in (("bare, today",.5),("bare, my pick",1.0),("gear on a hand way, my pick",.5)):
    print("%-28s 25 m: %.1f | too heavy x2: %.1f | blizzard: %.1f | both: %.1f"%(n,a*H,a*H*2,a*H*WORST,a*H*2*WORST))
for lo in (35,48): print("gear, one 6 m wall:",lo,"| x2:",lo*2,"| blizzard: %.0f | both: %.0f"%(lo*WORST,lo*2*WORST))
print("gear, 25 m of wall: %.0f-%.0f"%(35*H/6,48*H/6),"| over 500: %.0f-%.0f, and no stamina back"%(70*H/6,96*H/6),"| rest after a blizzard wall: %.0f s"%(69/5+2))
print("a calm cold day (-7 felt) costs x%.2f"%(1+.2*7/30))
import os,sys; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); from cold_rules import felt,DAY,DAYWIND   # the game's own air: -6 by day, 1.2 m/s
for n,hs in (("top of line 1",(38,89,41)),("foot of line 2",(80,127,80)),("top of line 2",(105,152,105))):
    for c in (3,6,9): print(n,"+%d:"%c,["%+.1f, %s"%(f,"%.1f min"%(100/.104/-f/60) if f<0 else "for good") for f in (felt(DAY,DAYWIND,h,0,c) for h in hs)],"| no wind",["%+.1f"%felt(DAY,0,h,0,c) for h in hs])
