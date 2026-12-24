# blender -b --factory-startup -P render_mast2.py -- <out folder> [close] [far]      ART-MAST-2: today's look B against three ways, 300 and 400 m, the game's day fog; then with a snow hill behind; then the far twins
import sys, os; HB = os.path.dirname(os.path.abspath(__file__)); AB = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [HB, HB+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AB[0], "double"]
import render_mast as RM, mast2; from render_mast import *
# the cloth needs the game's day fog too: copy the snow's fog nodes by copying the snow material and changing only its surface
fm = MATS["snow"].copy(); q = fm.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; i = q.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(HB+"/tex/Tarp_Dark_128.png"); u = q.nodes.new("ShaderNodeUVMap"); u.uv_map = "tile"; q.links.new(u.outputs[0], i.inputs[0]); q.links.new(i.outputs[0], pb.inputs["Base Color"]); pb.inputs["Roughness"].default_value = .95; pb.inputs["Metallic"].default_value = 0
MT = ST+[fm]
for m in (ST[0], ST[1], fm): m.use_backface_culling = True
def fogsync():
    """the copied material keeps its own fog switches: set them like the snow's"""
    a, c = MATS["snow"].node_tree, fm.node_tree
    for n in a.nodes:
        k = c.nodes.get(n.name)
        if k and n.type == "VALUE": k.outputs[0].default_value = n.outputs[0].default_value
        if k and n.type == "EMISSION": k.inputs[0].default_value = n.inputs[0].default_value; k.inputs[1].default_value = n.inputs[1].default_value
def back(o):
    for v in o.data.vertices:
        if v.co.y > 40: v.co.z += 24*float(ss(40, 95, v.co.y))
def trail(d):
    import random; r = random.Random(7); a, c = V((-30, -d+24, 0)), V((-9, -16, 0)); n = round((c-a).length/30); d_ = (c-a).normalized(); sd = V((d_.y, -d_.x, 0))
    for i in range(n+1):
        p = a.lerp(c, i/n)+sd*r.uniform(-4, 4); o = mast2.obj(mast2.plate(*mast2.PLATES[i % 3]), "plate", MT, sc.collection.objects.link); o.location = (p.x, p.y, float(low(np.array(p.x), np.array(p.y))[0])+UP-.12); o.rotation_euler = (r.uniform(-.12, .12), r.uniform(-.1, .1), r.uniform(-.7, .7)+(math.pi if i % 2 else 0)); OBJ.append(o)
    return n+1
def stand2(k, hill=False, tr=0, dist=False):
    """k: '' no mast, B today, T tall, C cloth, TC both"""
    clear(); R8.scene("A"); li = None
    if hill: back(next(o for o in OBJ if o.name.startswith("hill")))
    if k:
        T, li, _ = mast2.make(k, MT, sc.collection.objects.link, dist); z = float(base(np.array(AT.x), np.array(AT.y))[0])
        for o in T: OBJ.append(o); o.location = (AT.x, AT.y, z)
        li = V((AT.x, AT.y, z+UP))+li
    for o in OBJ: o.location.z += UP
    if tr: print("TRAIL", trail(tr), "plates")
    bpy.context.view_layer.update(); return li
def day(): air("game"); fogsync()
if __name__ == "__main__":
    R(1920, 1080); T0 = 24+UP; only = set(AB[1:])
    if not only or "close" in only:
        for k in ("B", "T", "C", "TC"):
            stand2(k); q = body(-3.6, 9.2, .4); q.location.z = float(base(np.array(-3.6), np.array(9.2))[0])+UP; air("clear"); fogsync(); aim((-9.5, -7, T0+3.2), (1.2, 11.5, T0+7), 70); shoot(f"{OUT}/{k}_close.png"); aim((14, -2, T0+3), (.5, 11.5, T0+7), 70); shoot(f"{OUT}/{k}_close2.png"); day(); aim((-26, -48, UP+2), (-2, 5, UP+19), 70); shoot(f"{OUT}/{k}_foot50.png")
        stand2("", tr=300); air("clear"); fogsync(); p = [o for o in OBJ if o.name.startswith("plate")]; c = p[1].location; q = body(c.x-2.2, c.y+.3, .4); q.location.z = float(low(np.array(c.x-2.2), np.array(c.y+.3))[0])+UP; aim((c.x-4, c.y-8, c.z+2.2), (c.x+1, c.y+6, c.z+.8), 70); shoot(f"{OUT}/plates_close.png")
    if not only or "day" in only:
        for hill in (0, 1):
            for k in ("", "B", "T", "C", "TC"):
                li = stand2(k, hill)
                for d in ((300, 400) if not hill else (346,)): day(); aim((-30, -d, 1.7), (0, 0, UP+14), 70); shoot(f"{OUT}/{'h' if hill else 'd'}{d}_{k or 'none'}.png")
                if k == "B" and not hill:
                    for d in (300, 400): aim((-30, -d, 1.7), (0, 0, UP+14), 70); g = glow(li, 3.); shoot(f"{OUT}/d{d}_lamp.png"); bpy.data.objects.remove(OBJ.pop())
        for d in (300, 400): stand2("B", tr=d); day(); aim((-30, -d, 1.7), (0, 0, UP+14), 70); shoot(f"{OUT}/d{d}_trail.png")
    if not only or "far" in only:
        for k in ("B", "T", "C", "TC"):
            for f in (0, 1):
                stand2(k, dist=bool(f))
                for D0 in (150, 210): day(); aim((-20, -D0, float(low(np.array(-20.), np.array(-float(D0)))[0])+UP+1.7), (0, 0, UP+20), 70); shoot(f"{OUT}/f{D0}_{k}_{f}.png")
            print("FAR", k, "|", " | ".join("%d m: worst patch %.1f" % (D0, change(f"{OUT}/f{D0}_{k}_0.png", f"{OUT}/f{D0}_{k}_1.png")[2]) for D0 in (150, 210)))
