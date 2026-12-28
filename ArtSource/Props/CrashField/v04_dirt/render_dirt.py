# Before and after the dirt pass, same light and same camera, Eevee + ray tracing.  blender -b ../v02_stage1/CrashField_v02_stage1.blend -P render_dirt.py -- <out folder> <prop>
# Light, fog and camera come from ../v03_frontier/render_props.py. "old" = v03 for metal, v02 for cloth; "new" = v04_dirt.
import bpy, sys, os, math
D4 = os.path.dirname(os.path.abspath(__file__)); RP = D4+"/../v03_frontier/render_props.py"; s = open(RP).read(); pre, post = s.split("def at(dist, px)"); __file__ = RP; exec(pre.replace('ME+"/tex/"', 'D4+"/tex/"'))
def swap(m, folder):
    for n in m.node_tree.nodes:
        if n.type == "TEX_IMAGE":
            f = folder+"/"+os.path.basename(bpy.path.abspath(n.image.filepath).replace("\\", "/")); assert os.path.exists(f), f
            q = n.image.colorspace_settings.name, n.image.alpha_mode; n.image = bpy.data.images.load(f); n.image.colorspace_settings.name, n.image.alpha_mode = q
metal = any(k in PROP for k in ("Locker", "Ammo"))
if metal: swap(cur, D4+"/../v03_frontier/tex")
swap(new, D4+"/tex"); exec("def at(dist, px)"+post)
