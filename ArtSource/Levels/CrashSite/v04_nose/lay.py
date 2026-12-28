# Lays the nose and the banks on a sloping plane as CrashWatchRig does (lean, fit, drape), then asks at every spot how wide a body fits.
import bpy, sys, json, math, numpy as np; from mathutils import Vector as V, Matrix as M, Quaternion as Q; from mathutils.bvhtree import BVHTree as B
SINK=.2
def load(fs):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    for f in fs: bpy.ops.import_scene.fbx(filepath=f)
    o={}
    for x in bpy.data.objects:
        if x.type=="MESH": x.data.calc_loop_triangles(); o[x.name]=([x.matrix_world@v.co for v in x.data.vertices],[tuple(t.vertices) for t in x.data.loop_triangles])
    return o
def lay(o,g,part="Nose"):
    G=lambda x,y:g[0]*x+g[1]*y
    hv,ht=o["HULL_"+part]; lo=[min(v[i] for v in hv) for i in range(3)]; hi=[max(v[i] for v in hv) for i in range(3)]; c=V(((lo[0]+hi[0])/2,(lo[1]+hi[1])/2,0))
    q=V((0,0,1)).rotation_difference(V((-g[0],-g[1],1)).normalized()); grp={n:v for n,v in o.items() if n.startswith("HULL_"+part)}
    T=M.Translation((0,0,G(c.x,c.y)))@M.Translation(c)@q.to_matrix().to_4x4()@M.Translation(-c)
    ax0=V((1.,0,0)); P=o["HULL_"+part][0]; A=np.array([v[:2] for v in P]); w,e=np.linalg.eigh(np.cov(A.T)); ax=V((e[0,1],e[1,1],0)).normalized()
    for k in range(4):
        W=[T@v for v in hv]; b=B.FromPolygons(W,ht); L=[]
        x0,x1=min(v.x for v in W),max(v.x for v in W); y0,y1=min(v.y for v in W),max(v.y for v in W); zt=max(v.z for v in W)
        for x in np.arange(x0,x1,.4):
            for y in np.arange(y0,y1,.4):
                z=zt+1; top=None
                for n in range(16):
                    h=b.ray_cast(V((x,y,z)),V((0,0,-1)))
                    if h[0] is None: break
                    if abs(h[1].z)>.8 and b.ray_cast(h[0]+V((0,0,.1)),V((0,0,1)),12)[0] is not None: top=h[0].z
                    z=h[0].z-.02
                if top is not None and top-G(x,y)<1: L.append(((V((x,y,0))-c).dot(ax),top-G(x,y)))
        s0,s1=min(l[0] for l in L),max(l[0] for l in L); a=[l for l in L if l[0]<s0+1.5]; d=[l for l in L if l[0]>s1-1.5]; m=lambda l,i:sum(t[i] for t in l)/len(l)
        a0,a1=m(a,1),m(d,1); deg=math.atan2(a1-a0,m(d,0)-m(a,0)); drop=-SINK-(a0+a1)/2; piv=V((c.x,c.y,sum(v.z for v in W)/len(W)))+ax*((m(a,0)+m(d,0))/2)
        T=M.Translation((0,0,drop))@M.Translation(piv)@Q(V((0,0,1)).cross(ax)*-1,-deg).to_matrix().to_4x4()@M.Translation(-piv)@T
        if abs(deg)<.005 and abs(drop)<.03: break
    out={n:([T@v for v in vs],t) for n,(vs,t) in grp.items()}
    for n,(vs,t) in o.items():
        if n.startswith("COL_BERM"): out[n]=([V((v.x,v.y,v.z+G(v.x,v.y))) for v in vs],t)
    return out,G,(a0,a1,T)
class Field:
    def __init__(s,o,G):
        s.G=G; s.h={n:B.FromPolygons(v,t) for n,(v,t) in o.items() if n.startswith("HULL")}; s.b={n:B.FromPolygons(v,t) for n,(v,t) in o.items() if n.startswith("COL")}
    def stand(s,x,y):
        z=s.G(x,y); f=z
        for b in s.b.values():
            h=b.ray_cast(V((x,y,z+6)),V((0,0,-1)))
            if h[0] is not None: f=max(f,h[0].z)
        for b in s.h.values():                    # the steel floor bare over the snow
            h=b.ray_cast(V((x,y,f+.6)),V((0,0,-1)))
            if h[0] is not None and abs(h[1].z)>.8: f=max(f,h[0].z)
        return f
    def clear(s,x,y,z,step,which):                # widest half width free from step to 1.8 m over his feet, against hull and bank
        def d(bs,r):
            m=9
            for t in np.arange(z+step+r,z+1.8-r+.01,.06):
                for b in bs.values():
                    n=b.find_nearest(V((x,y,t)),2.); 
                    if n[0] is not None: m=min(m,n[3])
            return m
        return d(s.h,.39),d(s.b,.39)
