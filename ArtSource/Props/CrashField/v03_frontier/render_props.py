# Old paint beside new paint in the light of the Frontier pictures, Eevee + ray tracing.  blender -b ../v02_stage1/CrashField_v02_stage1.blend -P render_props.py -- <out folder> <prop>
# Uses the same fog, fire and camera as ../../../Materials/MaterialMakerTrial/v2_frontier/render_frontier.py.
import bpy, sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); ME = HERE; RF = HERE+"/../../../Materials/MaterialMakerTrial/v2_frontier/render_frontier.py"
src = open(RF).read().split("for tag, m in ((")[0]; __file__ = RF; exec(src)
new = cur.copy(); new.name = "new"
for n in new.node_tree.nodes:
    if n.type == "TEX_IMAGE": cs, am = n.image.colorspace_settings.name, n.image.alpha_mode; n.image = bpy.data.images.load(ME+"/tex/"+os.path.basename(bpy.path.abspath(n.image.filepath).replace("\\", "/")), check_existing=True); n.image.colorspace_settings.name = cs; n.image.alpha_mode = am
FOG.append(tuple(next(n for n in new.node_tree.nodes if n.type == t and (t != "MATH" or n.operation == "MULTIPLY")) for t in ("MATH", "EMISSION")))
def at(dist, px):                                                      # the game camera's view angle at a real distance, cut to the prop: px pixels of a 1920x1080 picture
    H = .85 if TALL else .2; cam.data.angle = math.radians(42); look(V((0, 0, 1.75))-fwd*dist, (0, 0, H)); sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.use_border = sc.render.use_crop_to_border = True
    sc.render.border_min_x = .5-px/2/1920; sc.render.border_max_x = .5+px/2/1920; sc.render.border_min_y = max(0, .5-px/2/1080); sc.render.border_max_y = min(1, .5+px/2/1080)
for tag, m in (("old", cur), ("new", new)):
    me.materials[0] = m; e = math.radians(20 if TALL else 26); d = V((math.sin(az)*math.cos(e), -math.cos(az)*math.cos(e), math.sin(e))); D = (hi-lo).length*(2.05 if TALL else 1.95)
    for lt, f in (("day", day), ("night", night)):
        f(); fire.data.energy *= .35 if TALL else .16; fire.location = mid-right*(1.5 if TALL else 1.0)-fwd*(1.1 if TALL else .8)+V((0, 0, .1)); sc.render.use_border = False; sc.render.resolution_x = sc.render.resolution_y = 540; cam.data.angle = math.radians(28); look(mid+D*d, mid); shoot(f"{PROP}_{tag}_close_{lt}")
        at(3, 1000 if TALL else 400); shoot(f"{PROP}_{tag}_3m_{lt}"); f(); fire.location = -right*3.5-fwd*1.6+V((0, 0, .6)); at(15, 230 if TALL else 115); shoot(f"{PROP}_{tag}_15m_{lt}")
