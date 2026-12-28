# Raider4: copy each material's viewport colour into its shader, and make "Glow Eye" emit. Saves in place.
import bpy
for m in bpy.data.materials:
    if not m.use_nodes: continue
    b = next((n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'), None)
    if not b: continue
    if tuple(round(c,3) for c in b.inputs["Base Color"].default_value[:3]) == (0.8,0.8,0.8):
        b.inputs["Base Color"].default_value = m.diffuse_color
    if m.name in ("Glow Eye","Lantern_Glass"):
        c = (1.0,0.08,0.03,1.0) if m.name=="Glow Eye" else m.diffuse_color
        b.inputs["Emission Color"].default_value = c
        b.inputs["Emission Strength"].default_value = 12.0 if m.name=="Glow Eye" else 3.0
        m.diffuse_color = c
bpy.ops.wm.save_mainfile()
