# ART-PILOT-1 stills at the foot of the mast.  blender -b --factory-startup -P render_pilot.py -- <out folder>      Blender, not the game
import sys, os, math; HR = os.path.dirname(os.path.abspath(__file__)); AR = sys.argv[sys.argv.index("--")+1:]; os.makedirs(AR[0], exist_ok=True); sys.path[:0] = [HR+"/../../CrashMast/v02"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AR[0]]
import render_mast2 as M2; from render_mast2 import *; from mathutils import Matrix
LK = []                                                              # every textured prop gets the game's day fog the way the cloth does
def fogged(img, nrm, ms):
    m = MATS["snow"].copy(); q = m.node_tree; pb = q.nodes["Principled BSDF"]; [q.links.remove(l) for l in list(q.links) if l.to_node == pb]; pb.inputs["Emission Strength"].default_value = 0; N = q.nodes.new
    def im(p, cs): i = N("ShaderNodeTexImage"); i.image = bpy.data.images.load(p, check_existing=True); i.image.colorspace_settings.name = cs; i.image.alpha_mode = "CHANNEL_PACKED"; return i
    a, n, s = im(img, "sRGB"), im(nrm, "Non-Color"), im(ms, "Non-Color"); nm = N("ShaderNodeNormalMap"); iv = N("ShaderNodeInvert"); L_ = q.links.new; L_(a.outputs[0], pb.inputs["Base Color"]); L_(n.outputs[0], nm.inputs["Color"]); L_(nm.outputs[0], pb.inputs["Normal"]); L_(s.outputs[0], pb.inputs["Metallic"]); L_(s.outputs[1], iv.inputs["Color"]); L_(iv.outputs[0], pb.inputs["Roughness"]); LK.append(m); return m
def sync():
    keep = M2.fm
    for m in [keep]+LK: M2.fm = m; M2.fogsync()
    M2.fm = keep
SRC = {}
with bpy.data.libraries.load(HR+"/CrashPilot_v01.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("CF_")]
for o in b.objects: SRC[o.name] = o; o.data.materials[0] = fogged(*[f"{HR}/tex/{o.name}_{k}.png" for k in ("A", "N", "MS")])
def ground(x, y): return float(base(np.array(float(x)), np.array(float(y)))[0])+UP
def top(x, y):                                                       # the snow as it is drawn, drift at the mast's foot included
    dg = bpy.context.evaluated_depsgraph_get(); p = V((x, y, ground(x, y)+3)); best = -1e9
    for o in OBJ:
        if o.type == "MESH" and (o.name.endswith("_Snow") or not o.name.startswith(("Crash_", "CF_", "body", "glow", "Mannequin", "Body"))):
            i = o.matrix_world.inverted(); h, q, *_ = o.ray_cast(i @ p, i.to_3x3() @ V((0, 0, -1)))
            if h: best = max(best, (o.matrix_world @ q).z)
    return best if best > -1e8 else ground(x, y)
def put(n, x, y, turn, sink=.0):
    f = V((math.sin(turn), -math.cos(turn), 0))*.6; pitch = -math.asin(max(-.4, min(.4, (top(x+f.x, y+f.y)-top(x, y))/.6)))          # lie with the slope of the drift
    o = SRC[n].copy(); sc.collection.objects.link(o); OBJ.append(o); z = top(x, y)-sink; o.matrix_world = Matrix.Translation((x, y, z)) @ Matrix.Rotation(turn, 4, "Z") @ Matrix.Rotation(pitch, 4, "X"); print("PUT", n, round(x, 2), round(y, 2), round(z-UP, 2)); return o
PLACE = {"Sit": (-.55, 9.62, -.25), "Seat": (-2.9, 9.3, -.55)}         # A leans on the plate at the mast's front; B stands 3 m to the side
def scene(look, suit=True, bodies=1, at=(1.35, -.1)):
    li = stand2("TC"); x, y, t = PLACE[look]; sfx = "" if suit else "_NoSuit"; put(f"CF_Pilot_{look}{sfx}", x, y, t)
    if look == "Seat": put("CF_PlaneSeat", x, y, t)
    if bodies: q = body(x+at[0], y+at[1], .5); q.location.z = top(x+at[0], y+at[1])
    bpy.context.view_layer.update(); return li, V((x, y, top(x, y)))
if __name__ == "__main__":
    R(1920, 1080)
    for k in ("Sit", "Seat"):
        for suit in (1, 0):
            li, p = scene(k, suit, 0); air("clear"); sync(); aim(p+V((-1.1, -2.3, 1.25)), p+V((.05, -.1, .50)), 50); shoot(f"{OUT}/{k}_{suit}_close.png")
            if suit: aim(p+V((2.2, -1.9, 1.5)), p+V((0, -.05, .45)), 50); shoot(f"{OUT}/{k}_{suit}_close2.png")
        li, p = scene(k, at=(.2, -1.9)); air("game"); sync()
        for t, d in (("L", (-.95, -.12)), ("R", (.95, .05)))[k == "Seat":]:          # 20 m to the left of the seat there is no cliff any more
            D = V((*d, 0)).normalized()*20; c = p+D; c.z = top(c.x, c.y)+1.75; print("CAM", k, t, "drop to eye", round(c.z-p.z, 2)); aim(c, p+V((0, 0, 1.6)), 70); shoot(f"{OUT}/{k}_20{t}.png")
        air("night"); sync(); sun.data.energy = .02; MASTL, HAND = (2500, li+V((0, -.7, .1))), (28, p+V((-1.0, -1.5, 1.0)))          # the mast lamp stronger than real, so that it reaches the foot 16 m below; a small lamp in the hand
        for t, d, dd, (fl.energy, fire.location) in (("nmast", (-1.1, -2.3), 1, MASTL), ("nclose", (-1.1, -2.3), 1, HAND), ("n20", (-.95, -.12) if k == "Sit" else (.95, .05), 0, HAND)):
            fl.color = (1, .62, .32)
            c = p+(V((*d, 1.25)) if dd else V((*d, 0)).normalized()*20)
            if not dd: c.z = top(c.x, c.y)+1.75
            aim(c, p+V((0, 0, .5 if dd else 1.6)), 50 if dd else 70); g = glow(li, 3.); shoot(f"{OUT}/{k}_{t}.png"); bpy.data.objects.remove(OBJ.pop())
