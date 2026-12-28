# LD-ROCK-1: hidden floor of whole groups, on Art's real meshes, by the game's own test (two points, 1.6 and 0.9 m).
# blender -b ArtSource/Props/CoverRocks/v01/CoverRocks_v01.blend --python rock_groups.py -- <out.npz>
import bpy,sys,math,numpy as np,json; from mathutils import Vector,Matrix; from mathutils.bvhtree import BVHTree
out=sys.argv[sys.argv.index('--')+1]
M={}
for k in('A','B','C','D','E','Low_A','Low_B'):
    o=bpy.data.objects['CoverRock_'+k]; v=np.array([p.co[:] for p in o.data.vertices])*np.array(o.scale); M[k]=(v,[tuple(p.vertices) for p in o.data.polygons]); print('SIZE',k,(v.max(0)-v.min(0)).round(2),'low',v[:,2].min().round(2))
# rock, along the wall (x), away from the Watcher (y), turn deg. The Watcher is at -y.
G={'A':[('A',0,0,0)],'B':[('B',0,0,0)],'C':[('C',0,0,0)],'D':[('D',0,0,0)],
   'Long wall':[('A',-3.2,0,0),('D',3.2,.6,0)],'Two stones':[('C',-2.6,0,0),('E',2.9,.8,0),('Low_A',6.6,1.6,20)],'Lone rock':[('B',0,0,0),('Low_B',4.0,1.2,-15)]}
def tree(rs,sink):
    V=[];F=[]
    for k,x,y,t in rs:
        v,f=M[k]; c,s=math.cos(math.radians(t)),math.sin(math.radians(t)); n=len(V); z=0 if k.startswith('Low') else -sink; V+=[(c*a-s*b+x,s*a+c*b+y,q+z) for a,b,q in v]; F+=[tuple(i+n for i in p) for p in f]
    return BVHTree.FromPolygons(V,F)
st=.2; g=np.arange(-14,14.01,st); res={}
def hid(rs,elev,yaw,sink=.3,keep=False):   # yaw: the Watcher stands this many degrees off the straight-on side
    T=tree(rs,sink); y=math.radians(yaw); e=math.radians(elev); d=Vector((math.sin(y)*math.cos(e),-math.cos(y)*math.cos(e),math.sin(e))); H=np.zeros((len(g),len(g)),bool); S=H.copy()
    for i,yy in enumerate(g):
        for j,xx in enumerate(g):
            if T.ray_cast(Vector((xx,yy,30)),Vector((0,0,-1)))[0] is not None and T.ray_cast(Vector((xx,yy,30)),Vector((0,0,-1)))[0].z>.25: S[i,j]=True; continue
            nr=T.find_nearest(Vector((xx,yy,.5)))
            if nr[3] is not None and nr[3]<.3: continue      # no room for his body
            H[i,j]=all(T.ray_cast(Vector((xx,yy,p))+d*.4,d)[0] is not None for p in(1.6,.9))
    return (H,S) if keep else round(float(H.sum()*st*st),1)
for n,rs in G.items():
    r={'elev':[hid(rs,e,0) for e in(20,25,27,30,35)],'back':hid(rs,25,180),'yaw25':[hid(rs,25,a) for a in(-90,-60,-45,-30,-15,0,15,30,45,60,90)]}; print('GROUP',n,json.dumps(r)); 
    if ' ' in n: H,S=hid(rs,25,0,keep=True); res[n+'|H']=H; res[n+'|S']=S
np.savez(out,g=g,**res)
