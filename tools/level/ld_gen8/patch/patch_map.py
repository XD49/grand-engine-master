import json,numpy as np,matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as p; from matplotlib.colors import LightSource
O='reports/level/ld-cliff-patch-1/'; J=json.load(open(O+'patch.json')); h=np.load(O+'patch_height.npy'); gz,gx=np.gradient(h,.5); g=np.degrees(np.arctan(np.hypot(gx,gz)))>42
s=LightSource(315,40).hillshade(h,vert_exag=1,dx=.5,dy=.5); c=np.repeat((.45+.45*s)[...,None],3,2); c[g]*=.55
f=p.figure(figsize=(10.8,12.2),dpi=100,facecolor='#e6e7e8'); a=f.add_axes([.085,.05,.89,.80]); a.imshow(c,origin='lower',extent=(0,400,0,400)); e=np.arange(401*2-1)*.5
q=a.contour(e,e,h,levels=np.arange(50,190,10),colors='#222',linewidths=.8,alpha=.6); a.clabel(q,levels=np.arange(60,190,20),fontsize=15,fmt='%d m')
for k,v in enumerate(J['patch']['finds']):
    x,y=v['patch_xy']; a.plot(x,y,'o',ms=15,mfc='#2f6fb5',mec='w',mew=2.5); a.text(x-9 if k==3 else x+9,y-3,f"find {k+1}\nclimb {v['climb']:.0f} m",fontsize=17,color='w',va='top',ha='right' if k==3 else 'left',bbox=dict(fc='#1d3a5c',ec='none',alpha=.8,pad=3))
x,y,_=J['patch']['places_xy_height']['small_wreck']; a.plot(x,y,'s',ms=15,mfc='#111',mec='w',mew=2.5); a.text(x-9,y+4,'small wreck',fontsize=17,ha='right',color='w',bbox=dict(fc='#111',ec='none',alpha=.8,pad=3))
a.set_xticks(range(0,401,100)); a.set_yticks(range(0,401,100)); a.tick_params(labelsize=16); a.set_xlabel('metres east in the patch',fontsize=17); a.set_ylabel('metres north in the patch',fontsize=17)
f.text(.03,.955,'The piece of land for Art: seed 2, 400 x 400 m',fontsize=27,weight='bold'); f.text(.03,.918,'Dark = steeper than 42 degrees (18% of it). That is where the rock goes.',fontsize=19); f.text(.03,.884,'Lines every 10 m of height. Drawn from the numbers, not a game picture.',fontsize=19); f.savefig(O+'patch_map.png')
