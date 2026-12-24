# blender -b --factory-startup -P render_mast.py -- <out folder> <double> [kit blend]     the two masts on the cliff's top beside the hand way: close, from its foot, and from the crash 300 m away and 25 m lower
import sys, os; HM = os.path.dirname(os.path.abspath(__file__)); K = HM+"/../../CliffKit"; sys.path[:0] = [HM, K+"/v13_notch", K+"/../../Materials/MaterialMakerTrial/v4_density_trim"]; AM = sys.argv[sys.argv.index("--")+1:]
from rig import *; import mast
ST = [mat("PlateGrid_Frosted", snow=.6), mat("TrimSteel_Frosted", snow=.6), MATS["snow"]]
for m in ST[:2]: r = next(n for n in m.node_tree.nodes if n.type == "MAP_RANGE" and abs(n.inputs[3].default_value-.78) < .01); r.inputs[3].default_value, r.inputs[4].default_value = .47, .73       # the crash steel is darker
import foot13; from foot13 import *; aim = look; OUT = AM[0]; os.makedirs(OUT, exist_ok=True); UP = 25.; AT = V((-.5, 11.5, 0)); base = R8.ground
def low(x, y): z, t = base(x, y); return z-UP*np.clip((-12-y)/278, 0, 1), t          # the land falls 25 m from the cliff's foot to the crash
def hill():
    xs = np.unique(np.round(np.concatenate([np.arange(-400, -140, 5.), np.arange(-140, 140.1, .5), np.arange(145, 401, 5.)]), 3)); ys = np.unique(np.round(np.concatenate([np.arange(-520, -40, 8.), np.arange(-40, 4, 1.), np.arange(4, 10, .2), np.arange(10, 24, 1.), np.arange(24, 130, 6.)]), 3)); X, Y = np.meshgrid(xs, ys, indexing="ij"); Z = low(X, Y)[0]; n, m = X.shape
    me = bpy.data.meshes.new("hill"); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
R8.hill = hill
gm = bpy.data.materials.new("glow"); gm.use_nodes = True; gt = gm.node_tree; ge = gt.nodes.new("ShaderNodeEmission"); gg = gt.nodes.new("ShaderNodeTexCoord"); gv = gt.nodes.new("ShaderNodeVectorMath"); gv.operation = "LENGTH"; gr = gt.nodes.new("ShaderNodeValToRGB"); gx = gt.nodes.new("ShaderNodeMixShader"); gs = gt.nodes.new("ShaderNodeBsdfTransparent")
gt.links.new(gg.outputs["Object"], gv.inputs[0]); gt.links.new(gv.outputs["Value"], gr.inputs[0]); gt.links.new(gr.outputs[0], gx.inputs[0]); gt.links.new(gs.outputs[0], gx.inputs[1]); gt.links.new(ge.outputs[0], gx.inputs[2]); gt.links.new(gx.outputs[0], gt.nodes["Material Output"].inputs[0]); ge.inputs[0].default_value = (1, .62, .32, 1)
el = gr.color_ramp.elements                                                                    # the same falloff as the game's own glow that fog does not swallow (GE/NoFogGlow)
for i, r in enumerate((0, .15, .3, .5, .7, 1)): a = 1-r; a = a*a*(.35+.65*a); q = el[i] if i < 2 else el.new(r); q.position = r; q.color = (a, a, a, 1)
gm.surface_render_method = "BLENDED"
def glow(p, r):
    me = bpy.data.meshes.new("glow"); me.from_pydata([(-1, -1, 0), (1, -1, 0), (1, 1, 0), (-1, 1, 0)], [], [(0, 1, 2, 3)]); me.materials.append(gm); o = bpy.data.objects.new("glow", me); sc.collection.objects.link(o); OBJ.append(o); d = (cam.location-p).normalized(); o.location = p+d*.5; o.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); o.scale = (r,)*3; return o
def stand(k, w="A"):
    clear(); R8.scene(w)
    if k:
        a, b, li, _ = mast.make(k, ST, sc.collection.objects.link); z = float(base(np.array(AT.x), np.array(AT.y))[0])
        for o in (a, b): OBJ.append(o); o.location = (AT.x, AT.y, z)
    for o in OBJ: o.location.z += UP
    bpy.context.view_layer.update(); return (V((AT.x, AT.y, z+UP))+li) if k else None
if __name__ == "__main__":
    R(1920, 1080); T0 = 24+UP
    for k in ("A", "B", ""):
        li = stand(k)
        if k:
            b = body(-3.6, 9.2, .4); b.location.z = float(base(np.array(-3.6), np.array(9.2))[0])+UP; air("clear"); aim((-8.5, -.5+2, T0+3.2), (-.3, 11.5, T0+4.6), 70); shoot(f"{OUT}/{k}_close.png"); aim((9.5, 4., T0+3), (-.5, 11.5, T0+4.6), 70); shoot(f"{OUT}/{k}_close2.png")
            air("game"); aim((-26, -48, UP+2), (-6, 5, UP+17), 70); shoot(f"{OUT}/{k}_foot50.png")
        for d in (300, 400): air("game"); aim((-30, -d, 1.7), (0, 0, UP+14), 70); shoot(f"{OUT}/{k or 'none'}_day{d}.png")
        air("night"); aim((-30, -300, 1.8), (0, 0, UP+14), 70)
        if k: glow(li, 4.)
        shoot(f"{OUT}/{k or 'none'}_night300.png")
        if k: aim((-26, -48, UP+2), (-6, 5, UP+17), 70); bpy.data.objects.remove(OBJ.pop()); glow(li, 1.6); shoot(f"{OUT}/{k}_night50.png")
