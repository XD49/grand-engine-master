import bpy, numpy as np, sys
from mathutils import kdtree
bpy.ops.wm.open_mainfile(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB_v01.blend")
b=bpy.data.objects["Body_B"]; me=b.data
img=bpy.data.images["Color.jpg"]; W,H=img.size
px=np.array(img.pixels[:],dtype=np.float32).reshape(H,W,4)[:,:,:3]
np.save(sys.argv[-1]+"/atlas.npy",px)
uv=me.uv_layers.active.data
def isp(p): return all(0.667<=uv[i].uv[0]<=0.733 and 0.267<=uv[i].uv[1]<=0.329 for i in p.loop_indices)
pan=[p for p in me.polygons if isp(p)]
pv={v for p in pan for v in p.vertices}
kd=kdtree.KDTree(len(pv))
for v in pv: kd.insert(me.vertices[v].co,v)
kd.balance()
out=[]
for p in me.polygons:
    if isp(p): continue
    c=p.center
    if c.y<0.0: continue  # back half only (front is -Y)
    co,idx,d=kd.find(c)
    if d<0.08: out.append(p)
def samp(polys):
    s=[]
    for p in polys:
        for i in p.loop_indices:
            u,v=uv[i].uv; s.append(px[min(H-1,int(v*H)),min(W-1,int(u*W))])
    return np.array(s)
a=samp(pan); n=samp(out)
lum=lambda x:(x@np.array([0.2126,0.7152,0.0722]))
print("PANEL faces",len(pan),"lum mean",lum(a).mean(),"rgb",a.mean(0))
print("NEIGH faces",len(out),"lum mean",lum(n).mean(),"sd",lum(n).std(),"rgb",n.mean(0))
# neighbour UV islands: list uv bbox of neighbour loops
U=np.array([uv[i].uv[:] for p in out for i in p.loop_indices]); print("neigh uv min",U.min(0),"max",U.max(0))
np.save(sys.argv[-1]+"/neighuv.npy",U)
