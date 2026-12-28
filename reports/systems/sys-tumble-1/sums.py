# SYS-TUMBLE-1, version 2: a drop hurts by its height, a tumble hurts by his highest speed down the slope.
# fall() is the game's own rule (MoveSettings.cs FallRules.Hurt). Everything about the tumble's speed is Systems' stand-in.
import math
G=9.81; RUB=.5; TOP42=8.; PERDEG=.25; BRAKE=8.   # drag of the slope; most speed at 42 degrees, m/s; more for each degree; how fast he loses speed over the most, m/s2
def fall(h,soft=False):
    if h<1.5: return 0.
    x=20*(h-1.5) if h<=2 else 10+10*(h-2)
    return x*(.5 if soft else 1)
def top(deg): return TOP42+PERDEG*(deg-42)
def gain(deg): a=math.radians(deg); return G*(math.sin(a)-RUB*math.cos(a))
def tumble(v,soft=False): return fall(v*v/2/G,soft)          # as a straight drop that ends with the same speed
def run(parts,dt=.002):                                      # parts: (degrees, metres of height); gives the highest speed, seconds, and the track (height lost, speed)
    v=t=z=best=0.; tr=[]
    for deg,h in parts:
        end=z+h
        while z<end-1e-9:
            m=top(deg); v=min(m,v+gain(deg)*dt) if v<=m else max(m,v-BRAKE*dt)
            z+=v*math.sin(math.radians(deg))*dt; t+=dt; best=max(best,v); tr.append((z,v))
    return best,t,tr
def hurt(deg,h,soft=False): return tumble(run([(deg,h)])[0],soft) if h>0 else 0.
if __name__=="__main__":
    print("deg | gain m/s2 | most m/s | most hurt"); [print(d,round(gain(d),1),round(top(d),2),round(tumble(top(d)))) for d in (42,45,50,55,60,75)]
    print("speed -> hurt",{v:round(tumble(v)) for v in (5,5.4,6,7,8,10,12,12.5,14.7,16.25)})
    print("height | fall | tumble at 42 45 50 60 75, hard | 60 loose")
    for h in (2,3,4,6,8,11,15,30): print(h,round(fall(h)),[round(hurt(d,h)) for d in (42,45,50,60,75)],round(hurt(60,h,1)))
    print("seconds for 6 m",{d:round(run([(d,6)])[1],1) for d in (42,50,60)})
    b=run([(60,6),(45,10),(55,5)]); print("changing slope",round(b[0],1),round(tumble(b[0])),round(b[1],1))
    for f,d,h in ((4,45,6),(6,50,8),(6,60,8),(8,60,11)): print("falls",f,"then tumbles",h,"at",d,":",round(fall(f)),"+",round(hurt(d,h)),"=",round(fall(f)+hurt(d,h)))
    print("today's speed in the rule: any slope, 8 m/s after",8*8/2/8,"m along the slope; hurt",round(tumble(8)))
    for h in (.7,6,6.2,6.4): print("place",h,"at 61:",round(hurt(61,h)),round(hurt(61,h,1)))
