# ART-CLOTH-1 (b) stills: the made clothes from the game's own camera in its day fog.  blender -b --factory-startup -P render_wear.py -- <out folder>      Blender, not the game
import sys, os, json; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from render_dead import *
YAW = json.load(open(HD+"/pose.json"))
with bpy.data.libraries.load(HD+"/Wear_posed.blend") as (a, b): b.objects = list(a.objects)
FM = {"Wool": flat(HD+"/tex/Wool.png"), "Ochre": flat(HD+"/tex/Ochre.png"), "Pack": flat(HD+"/../../../Characters/Stoker/G/tex_v15g/stoker_v15g_albedoB_128.png", alpha=False), "body": plain((.15, .15, .15)), "PackRope": plain((.24, .21, .17)), "PackRag": plain((.20, .185, .165)), "PackIron": plain((.07, .066, .062)), "PackFire": plain((.5, .20, .06))}
for o in b.objects:
    for i, m in enumerate(o.data.materials): o.data.materials[i] = FM[m.name.split(".")[0]] if m and m.name.split(".")[0] in FM else FM["body"]
W = {}; [W.setdefault((o.name.split("_")[1], int(o.name.split("_")[2])), []).append(o) for o in b.objects]
def man(ps, k, x, y, D):
    """D = the way he faces"""
    yaw, hx, hy, _ = YAW[ps]; X = Matrix.Translation((x, y, top(x, y))) @ Matrix.Rotation(math.atan2(D.x, -D.y)-yaw, 4, "Z") @ Matrix.Translation((-hx, -hy, 0))
    for s in W[ps, k]: o = s.copy(); sc.collection.objects.link(o); OBJ.append(o); o.matrix_world = X
R(1920, 1080); D = V((*WAY, 0)).normalized(); x, y = AT0
if "mantle" in AD[1:]:                                               # the approved one alone: the play camera, then the same camera with him turned to it
    for t, turn in (("play", -1), ("play_turned", 1)):
        p = field("A", "Slumped"); mx, my = x+D.x*10, y+D.y*10; mz = top(mx, my); man("idle", 2, mx, my, D*turn); bpy.context.view_layer.update(); air("game"); sync(); aim_(V((mx, my, mz)), p); shoot(f"{AD[0]}/mantle_{t}.png")
    sys.exit()
for ps in ("idle", "run"):
    for k in range(4):
        p = field("A", "Slumped"); mx, my = x+D.x*10, y+D.y*10; mz = top(mx, my); man(ps, k, mx, my, -D); bpy.context.view_layer.update(); air("game"); sync(); aim_(V((mx, my, mz)), p); shoot(f"{AD[0]}/fog_{ps}_{k}.png")
p = field("-", "Slumped", junk=False); q = V((-D.y, D.x, 0))                 # all four side by side, 15 m off, seen from behind and from the front
W_ = -1                                                              # left to right: coat, 1, 2, 3
for t, s in (("back", -1), ("front", 1)):
    if s > 0: p = field("-", "Slumped", junk=False)
    c0 = V((x, y, 0))+D*12
    for k in range(4): a = c0+q*(1.5-k)*1.5*W_; man("idle", k, a.x, a.y, D*s)
    bpy.context.view_layer.update(); air("game"); sync(); e = c0+D*15; e.z = top(e.x, e.y)+1.8; aim(e, V((c0.x, c0.y, top(c0.x, c0.y)+.95)), 28); shoot(f"{AD[0]}/line_{t}.png")
