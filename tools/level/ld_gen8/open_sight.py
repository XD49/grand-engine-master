# LD-GIANT-3: how much of the pocket's floor a man at the start sees, and how far aside of straight in front the start lies. LDGEN2_DATA=<folder> python open_sight.py <out.json> <seeds>
import sys,json; _o=sys.argv; from open_count import *
BOWL=[(760,330,180),(470,560,210),(150,690,200),(20,1050,180)]   # the pocket's floor in the massif's own frame, half widths; the lowest ramp left out
O=[]
for s in map(int,_o[2:]):
    d=field('n',s); C=d['n']*d['cell']/2; p=d['S']['peak']; a=np.arctan2(p[1]-C,p[0]-C); ca,sa=np.cos(a),np.sin(a); dx=d['X']-C-1700*ca; dz=d['Z']-C-1700*sa; w=-(dx*ca+dz*sa); u=dx*sa-dz*ca; m=np.zeros(u.shape,bool)
    for (a0,b0,r0),(a1,b1,r1) in zip(BOWL,BOWL[1:]): q=np.clip(((u-a0)*(a1-a0)+(w-b0)*(b1-b0))/((a1-a0)**2+(b1-b0)**2),0,1); m|=np.hypot(u-a0-q*(a1-a0),w-b0-q*(b1-b0))<=r0+q*(r1-r0)
    st=d['st']; v=seen(d['e'],(st[0],st[1],float(d['H'][d['i']])+1.7))[0].ravel(); i=int(d['i'][0]*d['n']+d['i'][1]); m=(m&d['L']).ravel() if m.ndim==2 else m&d['L'].ravel()
    O.append(dict(seed=s,floor_ha=round(float(m.sum()*d['cell']**2/1e4)),seen=round(float((v&m).sum()/m.sum()*100)),aside=round(float(np.degrees(np.arctan2(abs(u.ravel()[i]),w.ravel()[i])))))); print(O[-1],flush=True)
json.dump(O,open(_o[1],'w'),indent=1)
