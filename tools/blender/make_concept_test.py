# Concept-art method test (work list #18). Art Director, 2026-12-01.
# One test scene from the GM's lore v0: a Bore-temple stone circle in the Wilds at dusk, the Waking Engine's
# smoke on the horizon, Siphons in the haze. Rendered two ways:
#   blockout  = plain grey-box render (the layout an AI paint-over starts from, option 2)
#   npr       = "better Blender, no AI" (option 3): dusk backlight, volume fog, painterly Kuwahara filter, glow
# A TEST scene only, not a culture design (culture detail is on hold until lore #15 is approved).
# Run: blender -b --factory-startup --python tools/blender/make_concept_test.py
# Output: ArtSource/Concept/T18_StoneCircle/*_v01.png + .blend (never overwritten)
import bpy, math, os, sys, random
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_creatures_s0 as Cr
R = V.R

VER = "v01"
OUT = os.path.join(V.ROOT, "ArtSource", "Concept", "T18_StoneCircle")
os.makedirs(OUT, exist_ok=True)
W, H = 1600, 900
HAZE = 0.0028
V.PAL.update(dust="#6E6152", rock="#5A524A", stone="#8A8174", smoke="#3E3836")

def scene():
    V.reset(); Cr.MAT.clear()
    random.seed(18)
    V.obj("Ground", [R.p_box((-600, -600, -0.1), (600, 900, 0))], "dust")
    # rolling low mounds so the horizon is not a ruler line
    for i in range(14):
        x, y = random.uniform(-160, 160), random.uniform(90, 420)
        V.obj("Mound", [R.p_cyl((x, y, -2), (x, y, random.uniform(2, 7)), random.uniform(18, 40), 9, r2=random.uniform(6, 14))], "dust")
    # the stone circle: 7 bore towers round a dead small engine
    cx, cy, rr = 0.0, 34.0, 13.0
    hs = [6.0, 5.2, 6.4, 3.0, 5.8, 6.6, 4.8]
    for i, h in enumerate(hs):
        a = math.radians(90 + 360 * i / 7 + 8)
        V.temple_A(cx + rr * math.cos(a), cy + rr * math.sin(a), r=1.3, h=h, marks=(h > 4), throws=False)
    # a fallen tower lying in the circle
    V.obj("Fallen", [R.p_cyl((5.0, 25.0, 1.0), (10.5, 21.0, 1.0), 1.25, 12)], "stone")
    V.dead_relic(cx, cy, s=0.42)
    # rocks
    for i in range(40):
        x, y = random.uniform(-40, 40), random.uniform(4, 80)
        if abs(x - cx) < 16 and abs(y - cy) < 16: continue
        s = random.uniform(0.3, 1.4)
        V.obj("Rock", [R.p_cyl((x, y, 0), (x, y, s * 0.8), s, 6, r2=s * 0.5)], "rock")
    # the Waking Engine's smoke on the horizon (far away, left of centre)
    sx, sy = -60.0, 300.0
    puffs = []
    for i in range(10):
        z = 14 + i * 15; r = 7 + i * 3.6
        puffs.append(R.p_cyl((sx + i * i * 1.4, sy, z - r * 0.6), (sx + i * i * 1.4, sy, z + r * 0.6), r, 12, r2=r * 0.8))
    V.obj("Smoke", puffs, "smoke")
    V.obj("SmokeFire", [R.p_cyl((sx, sy, 0), (sx, sy, 8), 7, 10, r2=4)], "ember")
    # Siphons in the haze, coming round the left of the circle
    for (x, y, yaw) in ((-9, 16, 200), (-12.5, 21, 190), (-6.5, 22.5, 215), (-15, 28, 185), (-10.5, 33, 205), (-18, 40, 180)):
        root, _ = Cr.siphon()
        root.location = (x, y, 0); root.rotation_euler = (0, 0, math.radians(yaw)); root.scale = (1.15,) * 3
    cam = R.cam("C_concept", (7.0, -5.5, 2.1), look=(-2.0, 40.0, 5.5), lens=26)
    cam.data.clip_end = 3000
    sc = bpy.context.scene
    sc.render.resolution_x, sc.render.resolution_y = W, H
    sc.camera = cam
    return sc

def to_eevee(sc):
    for eng in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try: sc.render.engine = eng; break
        except TypeError: continue
    try: sc.eevee.taa_render_samples = 64
    except Exception: pass
    for key, m in list(V.MATS.items()):
        V.convert_mat(key, m)

def sun(sc, energy, col, elev, yaw):
    s = bpy.data.lights.new("Sun", "SUN"); s.energy = energy; s.color = col; s.angle = math.radians(2)
    o = bpy.data.objects.new("Sun", s); sc.collection.objects.link(o)
    o.rotation_euler = (math.radians(-(90 - elev)), 0, math.radians(yaw))
    return o

def world_plain(sc):
    w = sc.world; w.use_nodes = True; nt = w.node_tree; nt.nodes.clear()
    bg = nt.nodes.new("ShaderNodeBackground"); bg.inputs[0].default_value = (0.5, 0.5, 0.52, 1); bg.inputs[1].default_value = 0.8
    out = nt.nodes.new("ShaderNodeOutputWorld"); nt.links.new(bg.outputs[0], out.inputs[0])

def world_dusk(sc):
    w = sc.world; w.use_nodes = True; nt = w.node_tree; nt.nodes.clear()
    tc = nt.nodes.new("ShaderNodeTexCoord")
    sep = nt.nodes.new("ShaderNodeSeparateXYZ"); nt.links.new(tc.outputs["Generated"], sep.inputs[0])
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    cr = ramp.color_ramp
    cr.elements[0].position = 0.0; cr.elements[0].color = R.lin("#E8955A")
    cr.elements[1].position = 0.16; cr.elements[1].color = R.lin("#6B5466")
    e = cr.elements.new(0.05); e.color = R.lin("#C9706A")
    e = cr.elements.new(0.5); e.color = R.lin("#2A2838")
    nt.links.new(sep.outputs["Z"], ramp.inputs[0])
    bg = nt.nodes.new("ShaderNodeBackground"); bg.inputs[1].default_value = 1.0
    nt.links.new(ramp.outputs[0], bg.inputs[0])
    vol = nt.nodes.new("ShaderNodeVolumePrincipled")
    vol.inputs["Color"].default_value = R.lin("#C9A48A"); vol.inputs["Density"].default_value = 0.012
    vol.inputs["Anisotropy"].default_value = 0.55
    out = nt.nodes.new("ShaderNodeOutputWorld")
    nt.links.new(bg.outputs[0], out.inputs["Surface"])
    nt.nodes.remove(vol)
    # haze lives in a big box, not the world (an EEVEE world volume swallows the sky)
    m = bpy.data.materials.new("M_Haze"); m.use_nodes = True; mt = m.node_tree; mt.nodes.clear()
    pv = mt.nodes.new("ShaderNodeVolumePrincipled")
    pv.inputs["Color"].default_value = R.lin("#C9A48A"); pv.inputs["Density"].default_value = HAZE
    pv.inputs["Anisotropy"].default_value = 0.5
    mo = mt.nodes.new("ShaderNodeOutputMaterial"); mt.links.new(pv.outputs[0], mo.inputs["Volume"])
    v, f = R.p_box((-400, -20, -1), (400, 520, 90))
    me = bpy.data.meshes.new("Haze"); me.from_pydata(v, [], f); me.materials.append(m)
    ob = bpy.data.objects.new("Haze", me); sc.collection.objects.link(ob)
    for k, v in (("volumetric_end", 700.0), ("volumetric_tile_size", "4"), ("volumetric_samples", 96)):
        try: setattr(sc.eevee, k, v)
        except Exception as ex: print("eevee", k, ex)

def comp_paint(sc):
    """Kuwahara (painterly brush blobs) + soft glow, in the compositor. Handles the 5.x node-group compositor."""
    tree = None
    try:
        tree = bpy.data.node_groups.new("Paint", "CompositorNodeTree"); sc.compositing_node_group = tree; new_api = True
    except Exception as ex:
        print("old compositor api", ex); sc.use_nodes = True; tree = sc.node_tree; tree.nodes.clear(); new_api = False
    N = tree.nodes; L = tree.links
    rl = N.new("CompositorNodeRLayers")
    kw = N.new("CompositorNodeKuwahara")
    for k, v in (("Size", 9), ("Type", "Anisotropic"), ("Uniformity", 4), ("Sharpness", 0.6), ("Eccentricity", 1.0)):
        try: kw.inputs[k].default_value = v
        except Exception as ex: print("kuwahara", k, ex)
    L.new(rl.outputs["Image"], kw.inputs["Image"])
    gl = N.new("CompositorNodeGlare")
    for k, v in (("Type", "Bloom"), ("Quality", "High"), ("Threshold", 0.8), ("Strength", 0.6), ("Size", 0.6)):
        try: gl.inputs[k].default_value = v
        except Exception as ex: print("glare", k, ex)
    L.new(kw.outputs[0], gl.inputs["Image"])
    gl_out = gl.outputs["Image"]
    if new_api:
        tree.interface.new_socket("Image", in_out="OUTPUT", socket_type="NodeSocketColor")
        out = N.new("NodeGroupOutput"); L.new(gl_out, out.inputs[0])
    else:
        out = N.new("CompositorNodeComposite"); L.new(gl_out, out.inputs[0])

def render(sc, name):
    p = os.path.join(OUT, "T18_%s_%s.png" % (name, VER))
    if os.path.exists(p):
        print("EXISTS, not overwriting:", p); return
    sc.render.filepath = p
    bpy.ops.render.render(write_still=True)
    print("WROTE", p)

def main():
    # 1) plain grey-box render: neutral light, no fog, no filter
    sc = scene(); to_eevee(sc); world_plain(sc)
    sc.view_settings.view_transform = "Standard"
    sun(sc, 3.0, (1, 0.96, 0.9), 35, -30)
    render(sc, "blockout")
    # 2) better Blender, no AI
    sc = scene(); to_eevee(sc); world_dusk(sc)
    try: sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Punchy"
    except Exception: sc.view_settings.view_transform = "Filmic"
    sun(sc, 3.6, (1.0, 0.62, 0.38), 7, 40)
    fill = sun(sc, 0.9, (0.55, 0.6, 0.85), 45, -150)
    comp_paint(sc)
    render(sc, "npr")
    V.save_blend(os.path.join(OUT, "T18_scene_%s.blend" % VER))

if __name__ == "__main__":
    main()
