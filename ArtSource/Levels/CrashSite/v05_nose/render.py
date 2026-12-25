# blender -b --factory-startup -P render.py -- <out folder>     the nose opening before (v03, in the game now) and after (v05), by day and by firelight. Eevee, not the game.
import sys, os; H = os.path.dirname(os.path.abspath(__file__)); s = open(H+"/../v03_drifts/render_drifts.py", encoding="utf8").read(); s = s[:s.index("for f, tag in")]
__file__ = H+"/../v03_drifts/render_drifts.py"; exec(compile(s, "render_drifts.py", "exec"))
for f, tag in (("/CrashSite_v03.fbx", "old"), ("/../v05_nose/CrashSite_v05.fbx", "new")):
    new = site(f); bpy.context.view_layer.update(); light("day"); man = body(25.6, 28.2, 2); man.location.z = 0
    look((29.2, 24.2, 2.0), (22.9, 31.6, 1.0)); shoot(f"{OUT}/a_{tag}_day.png"); fire.location = (24.24, 26.6, .7); light("night", 420); shoot(f"{OUT}/a_{tag}_night.png"); man.location = (27.4, 30.6, 0); light("day"); look((28.6, 25.4, 1.9), (24.2, 30.4, 1.5)); shoot(f"{OUT}/b_{tag}_day.png"); clear()
    for o in new: bpy.data.objects.remove(o)
