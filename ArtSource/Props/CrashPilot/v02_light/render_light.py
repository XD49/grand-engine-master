# one cheap way the dead pilot (look B, in his seat) is found at night: a small dying cockpit light on the bent end of the seat's torn rail, dull red so it is not taken for a fire or for the mast's lamp.
#   blender -b --factory-startup -P render_light.py -- <out folder> [amber]      amber = the Lead's version: dull, weaker, meant to flicker out. Blender, not the game
import sys, os; AMB = "amber" in sys.argv; HL = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HL+"/../v01"]
import render_pilot as RP; from render_pilot import *
RED = (.62, .30, .07) if AMB else (1, .16, .07); R(1600, 900); li, p = scene("Seat", 1, 0); air("night"); sync(); sun.data.energy = .02
g2 = gm.copy(); next(n for n in g2.node_tree.nodes if n.type == "EMISSION").inputs[0].default_value = (*RED, 1)
seat = next(o for o in OBJ if o.name.startswith("CF_PlaneSeat")); at = max((seat.matrix_world @ v.co for v in seat.data.vertices), key=lambda v: v.z); at = at+V((0, 0, .02))
print("LIGHT", [round(q, 2) for q in at-p])
for on in (0, 1):
    for t, c in (("near", p+V((-1.5, -3.2, 1.45))), ("20", p+V((19.9, 1.0, 0))), ("40", p+V((38, 6, 0)))):
        if t != "near": c.z = top(c.x, c.y)+1.75
        aim(c, p+V((0, 0, .6 if t == "near" else 1.6)), 50 if t == "near" else 70); fl.color = RED; fl.energy = (5 if AMB else 9) if on else 0; fire.location = at+V((0, -.12, .05)); n = 1; glow(li, 3.)
        if on: q = glow(at, .16 if t == "near" else .55); q.data.materials[0] = g2; n = 2
        shoot(f"{OUT}/light{'_amber' if AMB else ''}_{t}_{on}.png"); [bpy.data.objects.remove(OBJ.pop()) for _ in range(n)]
