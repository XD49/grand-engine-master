# ART-CLIFF-1c: two hand ways that look different and read from far. A = broken blocks, B = slanting ramps. Both end in a notch in the top line and start on a cone of snow and rubble.
# blender -b --factory-startup -P way.py -- [all | shape <blend>]     Same ends as v02. Rows 1, 2, 3 of one letter always stand straight above each other.
import sys, os; H3 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H3+"/../v02", H3+"/../v03_hand", H3+"/../v04_ledge"]
import cliff2 as C, ledge as LG, hand as HD, numpy as np; from cliff2 import *; from mathutils import Matrix; C.H0 = H3
LG.TOPS["NA"] = [(-4, 0), (-3.3, .35), (-2.5, .15), (-2.1, -1.2), (-1.7, -1.9), (.7, -2.05), (1.1, -1.1), (2.0, -.5), (2.3, .3), (3.3, .2), (4, 0)]
LG.TOPS["NB"] = [(-4, 0), (-3.2, -.2), (-1.4, .25), (-.9, -.9), (-.5, -1.7), (1.9, -1.9), (2.6, -1.2), (2.9, .3), (3.4, .4), (4, 0)]
def way(x, z, s):
    y = (LG.ledge if "floor" in s else C.steep)(x, z, s)
    for q in s["steps"]: y = HD.step(y, x, z, *q)
    return y
P = "Cliff_Hand_"; A = dict(f=way, cracks=[], broad=[], back=5.0)
KIT = {
 #  steps: middle, half width, height, lip, bite, tilt, turn
 P+"A1": dict(A, seed=71, floor=5.75, taper=2.0, mid=-.2, left=2.9, right=2.7, thin=(.35, 1.2), lip=1.2, bite=1.4, tilt=.10, steps=[(-1.9, 1.35, 1.5, .8, .8, .20, .05), (1.5, 1.7, 3.1, .7, .8, -.16, .06)]),
 P+"A2": dict(A, seed=73, floor=3.8, taper=1.5, mid=.4, left=2.6, right=2.4, thin=(1.0, .3), lip=1.1, bite=1.5, tilt=.09, steps=[(1.5, 1.35, .75, .6, .8, .22, -.05), (-1.5, .8, 1.9, .55, .8, .06, .05), (-1.2, 1.9, 6.35, .6, .75, -.14, .05)]),
 P+"A3": dict(A, seed=79, top="NA", crisp=1, floor=1.65, taper=1.2, mid=-.2, left=2.4, right=2.9, thin=(.4, 1.5), lip=1.0, bite=1.5, tilt=.12, steps=[(1.2, 1.15, 3.9, .65, .8, .22, -.05)]),
 P+"B1": dict(A, seed=97, steps=[(-.2, 2.6, 1.7, .8, .9, .36, .03), (.4, 2.4, 4.95, .75, .9, -.34, -.03)]),
 P+"B2": dict(A, seed=101, steps=[(-.6, 1.9, .60, .7, .85, .27, .03), (1.9, .9, 3.1, .55, .7, .08, 0), (-.3, 2.7, 5.55, .8, .9, -.26, -.03)]),
 P+"B3": dict(A, seed=103, top="NB", crisp=1, steps=[(-1.0, 1.7, .7, .7, .85, .26, .03), (1.0, 1.5, 3.3, .65, .8, -.2, .04)])}
def strip(p, mid, fine, big):
    """snow blown into the broken strip: patches that thin out to both sides"""
    e = 1-sm(1.9, 3.3, np.abs(p[:, 0]+.35*np.sin(p[:, 2]*.9))); return (.24+1.0*(big-.5)+1.0*(mid-.5)+.4*(fine-.5)-.75*(1-e))
R = dict(A=(6.6, 5.6, 2.9), B=(5.6, 6.4, 2.6))          # cone: half width, how far it runs out, height at the wall
def cone(name, k):
    w, l, h = R[k]; q = 0 if k == "A" else 2.1; n, m = 27, 11; vs, fs = [], []
    for i in range(n):
        a = math.pi*i/(n-1); r0 = 1+.11*math.sin(3*a+q)+.07*math.sin(7*a+2*q)
        for j in range(m):
            t = j/(m-1); x, y = -math.cos(a)*w*r0*t, -math.sin(a)*l*r0*t+.9; z = h*(1-t)**1.12*(1+.05*math.sin(9*a+q))+.10*math.sin(5*a+6*t+q)*t*(1-t)*4-.18*t**4; vs.append((x+(.5 if k == "A" else -.6)*(1-t), y, z))
    idx = lambda i, j: i*m+j; fs = [(idx(i, j), idx(i, j+1), idx(i+1, j+1), idx(i+1, j)) for i in range(n-1) for j in range(m-1)]
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], fs); b = bmesh.new(); b.from_mesh(me); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.01); b.verts.ensure_lookup_table(); rr = random.Random(5 if k == "A" else 9)
    for v in b.verts: v.co += V((rr.uniform(-.1, .1), rr.uniform(-.1, .1), rr.uniform(-.05, .05)))*(.02 < v.co.z < h-.1)
    bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces)
    if sum(f.normal.z for f in b.faces) < 0: bmesh.ops.reverse_faces(b, faces=b.faces)
    L = b.faces.layers.int.new("hid"); b.to_mesh(me); b.free()
    for i in range(11 if k == "A" else 8):                                    # rubble lying in it, the same broken blocks
        b = bmesh.new(); bmesh.ops.create_cube(b, size=1); a = rr.uniform(.25, 2.9); t = rr.uniform(.35, .9); z = h*(1-t)**1.12; sz = rr.uniform(.35, .95)*(1.2-.4*t); M = Matrix.Translation((-math.cos(a)*w*t, -math.sin(a)*l*t+.9, z)) @ Matrix.Rotation(rr.uniform(0, 6), 4, "Z") @ Matrix.Rotation(rr.uniform(-.5, .5), 4, "X")
        for v in b.verts: v.co = M @ V((v.co.x*sz*rr.uniform(1, 1.6), v.co.y*sz*rr.uniform(.8, 1.2), v.co.z*sz*rr.uniform(.6, .9)))
        bmesh.ops.triangulate(b, faces=b.faces); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.faces.layers.int.new("hid"); t = bpy.data.meshes.new("t"); b.to_mesh(t); b.free(); c = bmesh.new(); c.from_mesh(me); c.from_mesh(t); c.to_mesh(me); c.free()
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def paint_cone(o, no, ph, col, done, T):
    K = C.K; w = o.data.copy(); X, Y, Q, N, AO, dv, dc = K.light_and_edges(o, T, w); out = list(K.stone(Q+np.array([60+9.*no, 5, 2]), N, AO, dv, dc, ph, 0)[1:]); s, mid, fine, big = out[1:]
    bare = sm(.60, .78, mid+.35*(fine-.5))*sm(.35, .6, big); out[1] = np.where(N[:, 2] > .62, .95-1.3*bare+.25*(fine-.5), np.where(N[:, 2] > .3, .25+.8*(mid-.5), -.3)); col[Y, X] = K.snowed(*out, AO); done[Y, X] = True; bpy.data.meshes.remove(w)
if __name__ == "__main__":
    C.PRE, C.BLEND, C.TRIS, C.DRAPE, C.STRIP, C.BAND, C.LOOK = "CliffWay", "CliffWay_v05.blend", 760, .42, strip, .9, 1.6; C.KIT = KIT; C.SHEETS = [("A", ["Hand_A1", "Hand_A2", "Hand_A3"]), ("B", ["Hand_B1", "Hand_B2", "Hand_B3"])]
    C.EXTRA = ("Cones", {P+"Cone_A": lambda n: cone(n, "A"), P+"Cone_B": lambda n: cone(n, "B")}, paint_cone); C.main()
