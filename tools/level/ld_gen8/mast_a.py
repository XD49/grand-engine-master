# blender -b --factory-startup -P mast_a.py -- <report dir> <out.json> : how much of the 10 m mast beside hand way A shows from the crash, past Art's rock and cap
import sys,os; A=sys.argv; i=A.index('--'); src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'test1_still.py'),encoding='utf8').read(); src=src[:src.index("sc.render.engine=")]; OUT=A[i+2]; exec(compile(src,'scene','exec'))
p=[p for p in csv.DictReader(open(R+'/pieces.csv')) if p['file']=='Cliff_Hand_A1'][0]; t=math.radians(float(p['turn'])); f=np.array((math.sin(t),math.cos(t))); f=-f if f[1]>0 else f; s=np.array((f[1],-f[0])); o=np.array((float(p['x']),float(p['z']))); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); res=[]
for b in (8.5,10,13):
    for u in (-5.5,5.5):
        q=o+s*u-f*b; g=h(*q)
        for name,E_ in (('crash',Vector((0,0,1.7))),):
            low=None
            for k in np.arange(0,10.01,.1):
                T_=Vector((q[0],q[1],g+k)); d=T_-E_; hit,loc,_,_,ob,_=sc.ray_cast(dg,E_,d.normalized(),distance=d.length-.05)
                if not hit: low=float(k); break
            res.append(dict(behind=b,side=u,x=float(q[0]),z=float(q[1]),foot=float(g),hidden=low)); print('MAST',res[-1],ob.name if hit else '')
json.dump(res,open(OUT,'w'))
