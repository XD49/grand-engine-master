# blender -b --factory-startup -P render_trim.py -- <out folder> [Steel Wood Stone]
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from rig import *; import trim; from mathutils import Matrix, Vector as V
O, *A = sys.argv[sys.argv.index("--")+1:]; TW = dict(Steel=("PlateGrid", "PostGrid", "TrimSteel"), Wood=("WoodGrid", "BarkGrid", "TrimWood"), Stone=("StoneGrid", "ColumnGrid", "TrimStone")); PC = {}; COUNT = {}
[PC.update(f()) for f in trim.TIERS.values()]
def put(name, x, z, turn, mats, y=0.):                                 # one piece on its cell
    p = PC[name]; COUNT[name] = COUNT.get(name, 0)+1; o = trim.build(name, p, mats if 1 in p.mi else mats[:1]); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z); o.rotation_euler = (0, 0, math.pi if turn else 0); me = o.data; b = me.uv_layers.new(name="macro"); s = -1 if turn else 1
    for l in me.loops: c = me.vertices[l.vertex_index].co; b.data[l.index].uv = ((c.x*s+x+c.y*s*.7+3.3)/7.3, (c.z+z)/7.3)
def newwall(kind, st, x0, n, lv, models=True, snow=0., seams=(), braces=()):
    m, q, r = (mat(f"{a}_{st}", False, snow) for a in TW[kind]); T = kind+"_"; w = flat("snow piece", (.62, .66, .72)); box(x0, x0+n, -.1875, .1875, 0, lv-.125, m, lambda a, z, i, L: ((a+x0*0+(.5 if i in (1, 3) else 0))/2, z/2))
    for x in (x0, x0+n):
        if not (models and kind == "Wood"): box(x-.25, x+.25, -.25, .25, 0, lv, q, lambda a, z, i, L: ((a+i*.5)/2, z/2))
    if not models: return
    for l in range(lv):
        for c in range(n+1):
            for t in (0, 1):
                if (c == n and not t) or (c == 0 and t): continue
                top = l == lv-1; put(T+("Belt" if not top else "Cap" if kind != "Stone" else "CapA" if (c*3+t) % 5 < 3 else "CapB"), x0+c, l, t, [r])
                if l == 0: put(T+"Base", x0+c, 0, t, [r])
                if top and snow: put(("Snow_CapEndRound" if kind == "Wood" else "Snow_CapEnd") if c in (0, n) else "Snow_Cap", x0+c, l, t, [w])
        for c in seams: put(T+"SeamV", x0+c, l, 0, [r])
        for c, f in braces:
            if kind == "Wood": put("Wood_Brace", x0+c, l, f, [r])
        for x in (x0, x0+n): put(T+"Corner", x, l, (l+(x > x0)) % 2, [r]); kind == "Wood" and put("Wood_Post", x, l, l % 2, [q, q])
    for x in (x0, x0+n):
        put(T+"PostCap", x, lv-1, x > x0, [r, q]); put(T+"PostBase", x, 0, 0, [r, q])
        if snow and kind != "Wood": put("Snow_Post", x, lv+(.08 if kind == "Steel" else .12), 0, [w])
SE = dict(Steel=(1, 3), Wood=(2,), Stone=(2,)); BR = ((1, 0), (4, 1)); FR = (110, 170, 1810, 960); CL = (460, 60, 1560, 860)
def setup(k, how):
    clear(); COUNT.clear(); st = "Dry"
    if how == "before": oldwall(k, "_80", -2.5, 5, 2)
    elif how == "texture": newwall(k, "Dry", -2.5, 5, 2, False)
    elif how == "after": newwall(k, "Dry", -2.5, 5, 2, True, 0., SE[k], BR)
    elif how == "snow": newwall(k, "Frosted", -2.5, 5, 2, True, .6, SE[k], BR)
for k in A or ("Steel", "Wood", "Stone"):
    for how in ("before", "texture", "after", "snow"):
        setup(k, how); body(-1.35, -.75, math.radians(12)); fire.location = (1.5, -1.5, .5)
        if how == "after": print("COUNT", k, sum(trim.tris(PC[n])*c for n, c in COUNT.items()), COUNT)
        for lt in ("day", "night"):
            light(lt); look((0, -3.45, 1.6), (0, 0, 1.0)); shoot(f"{O}/{k}_{how}_front_{lt}.png", FR); look((3.9, -1.9, 2.25), (1.75, 0, 1.35), 60); shoot(f"{O}/{k}_{how}_end_{lt}.png", CL)
    clear(); newwall(k, "Dry", 0, 3, 2, True, 0., (), ((1, 0),)); bpy.context.view_layer.update()       # an L corner: the same wall again, turned a quarter round its first post
    for o in list(OBJ):
        c = o.matrix_world @ (sum((V(b) for b in o.bound_box), V())/8)
        if o.type == "MESH" and math.hypot(c.x, c.y) > .06 and "snow" not in o.name.lower(): d = o.copy(); sc.collection.objects.link(d); OBJ.append(d); d.matrix_world = Matrix.Rotation(math.pi/2, 4, "Z") @ o.matrix_world
    fire.location = (.2, -1.9, .5)
    for lt in ("day", "night"): light(lt); look((-1.7, -2.3, 1.7), (.45, .35, 1.05), 60); shoot(f"{O}/{k}_corner_{lt}.png", CL)
    clear(); newwall(k, "Dry", -4.4, 2, 1, True, 0., (), ((1, 0),)); newwall(k, "Dry", -1.0, 2, 2, True, 0., (), ((1, 0),)); newwall(k, "Dry", 2.4, 2, 3, True, 0., (), ((1, 0),)); body(-1.7, -.6, math.radians(12)); light("day"); look((0, -6.2, 1.7), (0, 0, 1.3), 60); shoot(f"{O}/{k}_heights_day.png", (180, 80, 1740, 900))
