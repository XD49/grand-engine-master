# BODY-B build: cut the pack (+ hip hoses) off Body A2b into its own skinned mesh; close the back with a fitted coat panel.
import bpy, bmesh, math, sys, os, json
HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from sel import pack_faces
from mathutils import Vector, kdtree
from mathutils.bvhtree import BVHTree
P = dict(TMAX=82.0, HOOK_Y=0.10, SINK=-0.008, GMAX=120, SH=0.010, AY=-0.02, TH=100.0, DTH=7.0, Z0=0.90, Z1=1.66, DZ=0.022, OFF=0.004, PAD=0.012, Q=0.004, QP=0.075, REM_Y_HI=0.19, REM_Y_LO=0.21)
P.update(json.loads(os.environ.get("BP","{}")))
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A2b/BodyA2b.fbx")
arm=bpy.data.objects["Armature"]; body=bpy.data.objects["Body_A2b"]; me=body.data
bm=bmesh.new(); bm.from_mesh(me); seed, sel = pack_faces(bm)
bm.faces.ensure_lookup_table()
# remnants: back-facing leftovers far behind the coat
def is_rem(f):
    c=f.calc_center_median()
    if abs(c.x)>0.34: return False
    if 0.95<c.z<1.62 and c.y>P["REM_Y_HI"]: return True
    if 1.50<c.z<1.75 and 0.10<abs(c.x)<0.26 and c.y>P["HOOK_Y"]: return True
    if 0.60<c.z<=0.95 and c.y>P["REM_Y_LO"]: return True
    return False
rem={f.index for f in bm.faces if f.index not in sel and is_rem(f)}
cut=sel|rem; print("CUT", len(sel), "+rem", len(rem))
bm.free()
# separate into the pack object (keeps vertex groups + armature modifier)
bpy.context.view_layer.objects.active=body; body.select_set(True)
for v in me.vertices: v.select=False
for e in me.edges: e.select=False
for f in me.polygons: f.select = f.index in cut
for f in me.polygons:
    if f.select:
        for vi in f.vertices: me.vertices[vi].select=True
bpy.context.tool_settings.mesh_select_mode=(False,False,True)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_mode(type="FACE"); bpy.ops.mesh.separate(type="SELECTED"); bpy.ops.object.mode_set(mode="OBJECT")
pack=[o for o in bpy.data.objects if o.type=="MESH" and o!=body][0]; pack.name="PackA"; pack.data.name="PackA"
# clean body: loose verts, tiny islands behind the back, fill small new holes (hose stubs)
bm=bmesh.new(); bm.from_mesh(me)
bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
bm.verts.ensure_lookup_table(); comp={}; cid=0; isl=[]
for v in bm.verts:
    if v.index in comp: continue
    st=[v]; comp[v.index]=cid; L=[v]
    while st:
        a=st.pop()
        for e in a.link_edges:
            b=e.other_vert(a)
            if b.index not in comp: comp[b.index]=cid; st.append(b); L.append(b)
    isl.append(L); cid+=1
dead=[]
for L in isl:
    if len(L)<80:
        cy=sum(v.co.y for v in L)/len(L)
        if cy>0.12: dead+=L
bmesh.ops.delete(bm, geom=dead, context="VERTS"); print("ISLAND verts removed", len(dead))
bm.to_mesh(me); bm.free()
# ---- fit the coat back: field over (theta, z) around a vertical torso axis at (0, AY); theta 0 = straight back (+y)
nt=int(2*P["TH"]/P["DTH"])+1; nz=int((P["Z1"]-P["Z0"])/P["DZ"])+1
TH=[math.radians(-P["TH"]+i*P["DTH"]) for i in range(nt)]; ZZ=[P["Z0"]+j*P["DZ"] for j in range(nz)]
def dirv(t): return Vector((math.sin(t), math.cos(t), 0))
import collections
CAP=[0.3]*1000
def fit():
    bm=bmesh.new(); bm.from_mesh(me); bvh=BVHTree.FromBMesh(bm); bm.free()
    R=[[None]*nz for _ in range(nt)]; HIT=[[False]*nz for _ in range(nt)]
    for i,t in enumerate(TH):
        for j,z in enumerate(ZZ):
            loc,n,fi,d=bvh.ray_cast(Vector((0,P["AY"],z)), dirv(t), 0.45)
            if loc is not None and d>0.06: R[i][j]=d; HIT[i][j]=True
    hole=[[(not HIT[i][j]) and abs(math.degrees(TH[i]))<=P['TMAX'] for j in range(nz)] for i in range(nt)]
    # close small gaps: a hit node with hole on both sides (theta or z) is a remnant
    for _ in range(2):
        h2=[r[:] for r in hole]
        for i in range(1,nt-1):
            for j in range(nz):
                if not hole[i][j] and ((hole[i-1][j] and hole[i+1][j]) or (0<j<nz-1 and hole[i][j-1] and hole[i][j+1])): h2[i][j]=True
        hole=h2
    # two fills over the hole: depth D = r*cos(theta) (flat back) and plain radius; blend by angle
    D=[[(R[i][j]*math.cos(TH[i]) if not hole[i][j] and R[i][j] else None) for j in range(nz)] for i in range(nt)]
    L=[[(R[i][j] if not hole[i][j] and R[i][j] else None) for j in range(nz)] for i in range(nt)]
    for F in (D, L):
        for i in range(nt):
            for j in range(nz):
                if F[i][j] is None: F[i][j]=0.14
        for it in range(1500):
            for i in range(nt):
                for j in range(nz):
                    if not hole[i][j]: continue
                    nb=[F[a][b] for a,b in ((i-1,j),(i+1,j),(i,j-1),(i,j+1)) if 0<=a<nt and 0<=b<nz]
                    F[i][j]=sum(nb)/len(nb)
    RR=[[None]*nz for _ in range(nt)]
    for i in range(nt):
        a=abs(math.degrees(TH[i])); w=min(1,max(0,(75-a)/30)); w=w*w*(3-2*w)
        for j in range(nz):
            RR[i][j]= R[i][j] if not hole[i][j] else w*D[i][j]/max(0.26,math.cos(TH[i]))+(1-w)*L[i][j]
    for j in range(nz):
        hs=[R[i][j] for i in range(nt) if not hole[i][j] and R[i][j] and abs(math.degrees(TH[i]))<=55]
        cap=(max(hs) if hs else 0.22)+0.02; CAP[j]=cap
        for i in range(nt):
            if hole[i][j] and RR[i][j]>cap: RR[i][j]=cap
    return RR, hole
R, hole = fit()
# delete leftovers/shards sticking out past the fitted surface near the hole, then refit (2 passes)
def prune(R, hole):
    bm=bmesh.new(); bm.from_mesh(me); bad=set()
    def rr(co):
        t=math.atan2(co.x, co.y-P["AY"]); i=int(round((math.degrees(t)+P["TH"])/P["DTH"])); j=int(round((co.z-P["Z0"])/P["DZ"]))
        if not (0<=i<nt and 0<=j<nz): return None
        if not any(hole[a][b] for a in range(max(0,i-2),min(nt,i+3)) for b in range(max(0,j-2),min(nz,j+3))): return None
        if R[i][j] is None: return None
        return Vector((co.x, co.y-P["AY"], 0)).length - R[i][j]
    dl=bm.verts.layers.deform.active
    ARMG={g.index for g in body.vertex_groups if any(k in g.name for k in ('LowerArm','Hand','Thumb','Index','Middle','Ring','Pinky'))}
    UAG={g.index for g in body.vertex_groups if 'UpperArm' in g.name}
    def armw2(v): return sum(w for g,w in v[dl].items() if g in UAG) if dl else 0
    def armw(v): return sum(w for g,w in v[dl].items() if g in ARMG) if dl else 0
    for f in bm.faces:
        for v in f.verts:
            if armw(v)>0.25 or (armw2(v)>0.5 and v.co.z<1.45): continue
            d=rr(v.co)
            if d is not None and d>P["SH"]: bad.add(f); break
    # group the outside faces by connectivity: big groups = real surface (arms), small groups = shards
    left=set(bad); dead=[]
    while left:
        f0=left.pop(); grp=[f0]; st=[f0]
        while st:
            a=st.pop()
            for e in a.edges:
                for g in e.link_faces:
                    if g in left: left.discard(g); grp.append(g); st.append(g)
        if len(grp)<P["GMAX"]: dead+=grp
    bmesh.ops.delete(bm, geom=dead, context="FACES"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    bm.to_mesh(me); bm.free(); return len(dead)
for k in range(2):
    print("SHARDS removed", prune(R, hole)); R, hole = fit()
R, hole = fit()
print("HOLE nodes", sum(sum(r) for r in hole), "of", nt*nz)
json.dump({"hole":hole}, open(os.path.join(HERE,"hole.json"),"w"))
keep=[[False]*nz for _ in range(nt)]
for i in range(nt):
    for j in range(nz):
        if R[i][j] is not None and any(hole[a][b] for a in range(max(0,i-2),min(nt,i+3)) for b in range(max(0,j-2),min(nz,j+3))): keep[i][j]=True
dist=[[99]*nz for _ in range(nt)]; dq=collections.deque()
for i in range(nt):
    for j in range(nz):
        if not hole[i][j]: dist[i][j]=0; dq.append((i,j))
while dq:
    i,j=dq.popleft()
    for a,b in ((i-1,j),(i+1,j),(i,j-1),(i,j+1)):
        if 0<=a<nt and 0<=b<nz and dist[a][b]>dist[i][j]+1: dist[a][b]=dist[i][j]+1; dq.append((a,b))
for it in range(2):
    R2=[r[:] for r in R]
    for i in range(nt):
        for j in range(nz):
            if not keep[i][j] or R[i][j] is None: continue
            nb=sorted(R[a][b] for a in range(max(0,i-2),min(nt,i+3)) for b in range(max(0,j-2),min(nz,j+3)) if R[a][b] is not None)
            m=nb[len(nb)//2]
            if R[i][j]>m+0.025: R2[i][j]=m
    R=R2
# light smoothing of the radius inside the kept region (hole nodes only move) to remove steps
for it in range(30):
    R2=[r[:] for r in R]
    for i in range(1,nt-1):
        for j in range(1,nz-1):
            if hole[i][j]:
                nb=[R[a][b] if R[a][b] is not None else R[i][j] for a,b in ((i-1,j),(i+1,j),(i,j-1),(i,j+1))]
                R2[i][j]=0.5*R[i][j]+0.125*sum(nb)
    R=R2
pm=bpy.data.meshes.new("Back"); pb=bmesh.new(); V={}; NODE=[]
for i,t in enumerate(TH):
    for j,z in enumerate(ZZ):
        if not keep[i][j]: continue
        d=dist[i][j]; w=min(1.0, d/4.0); w=w*w*(3-2*w)
        r=R[i][j]+(P["SINK"] if d==0 else P["OFF"])+P["PAD"]*w + P["Q"]*w*(0.5+0.5*math.cos(2*math.pi*(z-P["Z0"])/P["QP"]))
        p=Vector((0,P["AY"],z))+dirv(t)*r
        V[(i,j)]=pb.verts.new(p); NODE.append((i,j,dist[i][j]))
for i in range(nt-1):
    for j in range(nz-1):
        q=[(i,j),(i+1,j),(i+1,j+1),(i,j+1)]
        if all(k in V for k in q):
            f=pb.faces.new([V[k] for k in q])
bmesh.ops.recalc_face_normals(pb, faces=pb.faces[:])
for f in pb.faces: f.smooth=True
# normals outward: check one
pb.to_mesh(pm); pb.free()
back=bpy.data.objects.new("BackPanel", pm); bpy.context.scene.collection.objects.link(back)
for f in pm.polygons:
    c=f.center; out=Vector((c.x, c.y-P["AY"], 0))
    if f.normal.dot(out)<0: pm.flip_normals(); break
a=pm.attributes.new("node","FLOAT_VECTOR","POINT")
for k,(i,j,d) in enumerate(NODE): a.data[k].vector=(i/(nt-1), j/(nz-1), d)
print("PANEL verts", len(pm.vertices), "faces", len(pm.polygons))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE,"bodyb_stage1.blend"))
