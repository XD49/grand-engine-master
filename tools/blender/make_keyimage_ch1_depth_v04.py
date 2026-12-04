"""Depth hint for the ch 1 key image paint-over (ControlNet depth). Office Art Director, 2026-12-02.
Opens ArtSource/KeyArt/ch1_home_dusk/KA_ch1_home_dusk_v04.blend, swaps every material for an emission of camera depth
(white = near, black = far / sky), renders in Eevee (ray tracing on). Does not save the blend.
Run: blender -b --factory-startup --python tools/blender/make_keyimage_ch1_depth_v04.py
"""
import bpy, os, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
D = os.path.join(ROOT, "ArtSource", "KeyArt", "ch1_home_dusk")
OUT = os.path.join(D, "KA_ch1_home_dusk_depth_v04.png")
if os.path.exists(OUT): sys.exit("exists")
bpy.ops.wm.open_mainfile(filepath=os.path.join(D, "KA_ch1_home_dusk_v04.blend"))
sc = bpy.context.scene
m = bpy.data.materials.new("KA_depth"); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
cd = nt.nodes.new("ShaderNodeCameraData"); mr = nt.nodes.new("ShaderNodeMapRange"); em = nt.nodes.new("ShaderNodeEmission")
out = nt.nodes.new("ShaderNodeOutputMaterial")
mr.inputs["From Min"].default_value = 15; mr.inputs["From Max"].default_value = 260
mr.inputs["To Min"].default_value = 1.0; mr.inputs["To Max"].default_value = 0.08
nt.links.new(cd.outputs["View Z Depth"], mr.inputs["Value"]); nt.links.new(mr.outputs["Result"], em.inputs["Color"])
nt.links.new(em.outputs[0], out.inputs["Surface"])
# far smoke and the R1 shadow get a faint flat value so their outline survives
m2 = bpy.data.materials.new("KA_depth_far"); m2.use_nodes = True; b = m2.node_tree.nodes["Principled BSDF"]
b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Emission Color"].default_value = (1, 1, 1, 1); b.inputs["Emission Strength"].default_value = 0.035
for o in bpy.data.objects:
    if o.type == "MESH":
        mat = m2 if o.name.startswith(("KA_smoke", "KA_R1")) else m
        o.data.materials.clear(); o.data.materials.append(mat)
        o.material_slots[0].link = "DATA" if o.material_slots else None
    if o.type == "LIGHT": o.hide_render = True
w = sc.world; w.node_tree.nodes.clear()
bg = w.node_tree.nodes.new("ShaderNodeBackground"); bg.inputs["Color"].default_value = (0, 0, 0, 1)
w.node_tree.links.new(bg.outputs[0], w.node_tree.nodes.new("ShaderNodeOutputWorld").inputs["Surface"])
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 16
sc.view_settings.view_transform = "Standard"; sc.render.filepath = OUT
bpy.ops.render.render(write_still=True); print("KA depth", OUT)
