# blender -b --factory-startup -P render4.py -- <out>      ART-WRECK-S4 stills. Blender, not the game
import sys, os; HF = os.path.dirname(os.path.abspath(__file__)); O4 = sys.argv[sys.argv.index("--")+1]; sys.path[:0] = [HF, HF+"/../v03", HF+"/../v02", HF+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[O4, "none"]; import tail4
p = HF+"/../v03/render3.py"; __file__ = p; exec(compile(open(p, encoding="utf8").read(), p, "exec"), globals()); from tail4 import GUN, RAG, rag, lay
GM = flat_(HF+"/../../Pistol/worn_v01/LightGun_Worn_256.png"); RM = flat_(None, (.42, .39, .33)); [(o.data.materials.clear(), o.data.materials.append(GM)) for o in PG]
bb = [Matrix([o["w"][i*4:i*4+4] for i in range(4)]) @ v.co for o in PG for v in o.data.vertices]; mid = V([(min(q[k] for q in bb)+max(q[k] for q in bb))/2 for k in range(3)])
def gun(col=None):
    M = Matrix.Translation(GUN[0]) @ Matrix.Rotation(GUN[1], 4, "Z") @ Matrix.Rotation(math.pi/2, 4, "Y") @ Matrix.Translation(-mid)
    [add(o.copy(), M @ Matrix([o["w"][i*4:i*4+4] for i in range(4)])) for o in PG]; s = rag(); me = bpy.data.meshes.new("rag"); me.from_pydata([tuple(v) for v in s.v], [], s.F); me.materials.append(RM); add(bpy.data.objects.new("rag", me), Matrix.Translation(RAG[0]) @ Matrix.Rotation(RAG[1], 4, "Z"))
def outs(sl):
    G_ = OBJ[0]
    def hit(x, y): return max((o.matrix_world @ h[1]).z for o in OBJ if o.type == "MESH" and ("Snow" in o.name or o is G_) for h in [o.ray_cast(o.matrix_world.inverted() @ V((x, y, 9)), (0, 0, -1))] if h[0])
    for i, (x, y, t) in enumerate(tail3.WOOD_OUT): q, k = lay(hit, x, y, t); piece((0, 0, 0), 0, seed=i); OBJ[-1].matrix_world = Matrix.Translation(q) @ Matrix.Rotation(t, 4, "Z") @ Matrix.Rotation(k, 4, "Y")
def full4(sl, **k): r_ = put(sl, **k); gun(); outs(sl); bpy.context.view_layer.update(); return r_
FIRE = (-.30, 4.05, .65)
[setattr(o, "hide_render", False) for o in HIDE]; full4(3); air2("clear"); fl.color = (1, .55, .25); RW.lampon(FIRE, 80)
for n, c, t, l in (("door", (-2.5, 2.35, 1.72), (.6, 3.35, .45), 68), ("gun", (-.55, 3.25, 1.35), (.62, 3.72, .38), 42), ("in", (-.75, 2.6, 1.7), (.75, 3.6, .3), 66), ("bed", (-1.0, 4.3, 1.45), (.75, 1.9, .25), 56), ("room", (-.9, .5, 2.1), (.1, 3.4, .3), 84)): aim(c, t, l); shoot(f"{OUT}/{n}.png")
full4(3, fire=False); air2("clear"); fl.color = (1, 1, 1); RW.lampon((-1.6, 2.4, 1.5), 12); aim((-2.5, 2.35, 1.72), (.6, 3.35, .45), 68); shoot(f"{OUT}/door_day.png")
[setattr(o, "hide_render", True) for o in HIDE]
for sl in (3, 11, 15, 20):
    g = tail3.rise(sl); full4(sl, shut=True, fire=False); man(-5.0, 2.4, 1.6, g(2.4)); air2("clear"); aim((-10.5, 3.6, g(3.6)+1.9), (-1.2, .9, g(.9)+1.0), 62); shoot(f"{OUT}/out{sl}.png"); aim((-3.6, 2.2, g(2.2)+1.75), (-1.5, -1.3, g(-1.3)+.2), 62); shoot(f"{OUT}/foot{sl}.png")
