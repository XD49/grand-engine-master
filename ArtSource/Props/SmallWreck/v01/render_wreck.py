# blender -b --factory-startup -P render_wreck.py -- <out folder> [look ...] [only:close,fog,night,in]      ART-WRECK-S1 stills on level snow, about 38 m over the crash. Blender, not the game
import sys, os, math; HS = os.path.dirname(os.path.abspath(__file__)); AS = sys.argv[sys.argv.index("--")+1:]; os.makedirs(AS[0], exist_ok=True); sys.path[:0] = [HS, HS+"/../../CrashMast/v02"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AS[0]]
import render_mast2 as M2; from render_mast2 import *; import wreck
W0 = [a for a in AS[1:] if a in wreck.LOOK] or ["N", "T"]; ONLY = next((a[5:].split(",") for a in AS if a.startswith("only:")), None); on = lambda k: ONLY is None or k in ONLY
MT = MT+[mat("PlateGrid_Frosted")]; MT[4].use_backface_culling = True
def camp(x, y, z=.05):
    """the approved campfire model and its embers"""
    bpy.ops.import_scene.fbx(filepath=HS+"/../../../Buildings/Campfire/d0_256_A/CampfireA_d0_256.fbx"); T = [o for o in bpy.context.selected_objects]; D_ = HS+"/../../../Buildings/Campfire/d0_256_A/"
    for o in T:
        if o.type != "MESH": OBJ.append(o); continue
        em = "Ember" in o.name; m = bpy.data.materials.new("camp"); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; i = m.node_tree.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(D_+("CAMP_Ember_albedo_64.png" if em else "CampfireA_d0_atlas_256.png"), check_existing=True); m.node_tree.links.new(i.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = .9
        if em: e = m.node_tree.nodes.new("ShaderNodeTexImage"); e.image = bpy.data.images.load(D_+"CAMP_Ember_emit_64.png", check_existing=True); m.node_tree.links.new(e.outputs[0], b.inputs["Emission Color"]); b.inputs["Emission Strength"].default_value = 3
        fog(m, b); o.data.materials.clear(); o.data.materials.append(m); mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = Matrix.Translation((x, y, z)) @ mw; OBJ.append(o)
from mathutils import Matrix
def flames(x, y, z=.05, h=.75):
    """a plain stand-in flame, three crossed blades"""
    m = bpy.data.materials.get("flame") or bpy.data.materials.new("flame"); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Emission Color"].default_value = (1, .33, .06, 1); b.inputs["Emission Strength"].default_value = 3.2; v, F = [], []
    for k in range(3): a = k*1.05; c, s_ = math.cos(a), math.sin(a); n = len(v); v += [(x+q*c*.24, y+q*s_*.24, z+t*h) for q, t in ((-1, .12), (1, .12), (.55, .5), (.05, 1.-.18*k), (-.7, .45))]; F.append(tuple(range(n, n+5)))
    fog(m, b) if not m.get("fogged") else 0; m["fogged"] = 1; me = bpy.data.meshes.new("flame"); me.from_pydata(v, [], F); me.materials.append(m); o = bpy.data.objects.new("flame", me); sc.collection.objects.link(o); OBJ.append(o)
def ground_():
    r = np.random.default_rng(3); xs = np.linspace(-90, 90, 61); X, Y = np.meshgrid(xs, xs, indexing="ij"); Z = .30*np.sin(X/11+1)*np.sin(Y/14)+.14*np.sin(X/4.1+Y/6.3); d = np.hypot(X, Y-3); Z = Z*np.clip((d-9)/14, 0, 1)+np.where(d < 9, .0, .0); n = 61
    me = bpy.data.meshes.new("hill"); me.from_pydata(np.stack([X, Y, Z+.004], 2).reshape(-1, 3).tolist(), [], [(i*n+j, (i+1)*n+j, (i+1)*n+j+1, i*n+j+1) for i in range(n-1) for j in range(n-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
def standw(k, turn=0., fireon=True, shut=False, things=True):
    """the way in faces -Y; turn = degrees the whole wreck is turned"""
    clear(); ground_(); n0 = len(OBJ); T, li, f = wreck.make_w(k, MT, sc.collection.objects.link)
    if len(T) > 2 and not shut: bpy.data.objects.remove(T.pop())
    OBJ.extend(T)
    if things: camp(*f["fire"])
    if things and fireon: flames(*f["fire"])
    Q = Matrix.Rotation(math.radians(turn), 4, "Z")
    for o in OBJ[n0:]: o.matrix_world = Q @ o.matrix_world
    bpy.context.view_layer.update(); P = lambda x, y, z: Q @ V((x, y, z)); return P, P(*li), f
def air_(k): air(k); fogsync(); [setattr(q, "default_value", 48.) for q in FOOT]          # 38 m over the crash: a little less fog than down there
def lampon(p, e): fl.energy = e; fire.location = p
if __name__ == "__main__":
    R(1600, 900)
    for k in W0:
        side = {"N": 1, "T": -1}[k]
        if on("close"):
            P, li, f = standw(k, shut=True, fireon=False, things=k == "N"); air_("clear"); a = (-2.6, -2.2) if k == "N" else (-5.0, 1.0); body(*a, .5); aim((-6.2, -7.2, 2.3), (-.6, 2.4, 2.9), 72) if k == 'N' else aim((-8.6, -3.6, 2.4), (-.2, 3.9, 2.9), 72); shoot(f"{OUT}/{k}_close.png"); aim((6.6, -6.2, 2.6), (-.4, 2.6, 2.9), 72); shoot(f"{OUT}/{k}_close2.png"); aim((-9, 14, 3.5), (0, 3.6, 2.4), 60); shoot(f"{OUT}/{k}_back.png")
        if on("door") and k == "T":
            P, li, f = standw(k); b = body(-3.6, 1.9, 1.9); air_("clear"); lampon((*f["fire"], .65), 45); aim((-6.0, .2, 1.8), (-.6, 3.0, 1.4), 60); shoot(f"{OUT}/T_door.png"); lampon((0, 0, 0), 0)
        if on("fog") or on("night"):
            P, li, f = standw(k); s_ = {"N": .45, "T": -.80}[k]
            for d in (60, 25):
                c = V((math.sin(s_)*d, -math.cos(s_)*d, 1.75)); q = body(c.x*.80+1.2, c.y*.80, .3)
                if on("fog"): air_("game"); light("day", 0); aim(c, (0, 2, 2.8), 70 if d == 60 else 60); shoot(f"{OUT}/{k}_fog{d}.png")
                bpy.data.objects.remove(OBJ.pop())
                if on("night"):
                    air_("night"); sun.data.energy = .02; fl.color = (1, .55, .25); e2 = bpy.data.objects.new("fire2", fl.copy()); sc.collection.objects.link(e2); e2.data.energy = 60; e2.location = (*f["fire"], .75); lampon(li+V((0, -.35, .1)), 700); aim(c, (0, 2, 2.8), 70 if d == 60 else 60); g = glow(li, 1.6); shoot(f"{OUT}/{k}_night{d}.png"); bpy.data.objects.remove(OBJ.pop()); bpy.data.objects.remove(e2); lampon((0, 0, 0), 0)
        if on("in"):
            P, li, f = standw(k); b = body(*f["man"][:2], 2.6); b.location.z = .05; air_("clear"); lampon((*f["fire"], .65), 45); c, t = (((.0, -1.5, 1.75), (0, 4, .95)) if k == "N" else ((-.3, .5, 1.8), (-.1, 5, .85))); aim(c, t, 75); shoot(f"{OUT}/{k}_in.png"); lampon((0, 0, 0), 0)
