# MOB-LOOK-1 step 3 of 3: wire the grade15.py maps onto every body part (tex15.py rig_uv.blend) as ONE game material m15_atlas, bilinear, UV map "atlas".
# m14_body, m14_iron, m12_soot, c12_basket_iron, c12_fuel_wood and m6wood faces -> m15_atlas. Own materials kept: m14_grille_glow (ring: emission colour =
# the glow map, strength driven by heat, see look15.py HEAT) and m14_embers.
# usage: blender -b rig_uv.blend --python wire15tex.py -- <texdir> <out.blend> <albedoKey e.g. albedoB> <res> [dead] [prefix=stoker_v15e]
import bpy, sys
A = sys.argv[sys.argv.index("--") + 1:]; TEX, OUTB, AK, RES = A[0], A[1], A[2], int(A[3]); DEAD = len(A) > 4 and A[4] == "dead"; PFX = A[5] if len(A) > 5 else "stoker_v15e"; import json
OB = bpy.data.objects
def load(k, nc):
    im = bpy.data.images.load(f"{TEX}/{PFX}_{k}_{RES}.png", check_existing=True); im.colorspace_settings.name = "Non-Color" if nc else "sRGB"; return im
m = bpy.data.materials.new("m15_atlas"); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
def tex(k, nc, yy, slot):
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = load(k, nc); t.interpolation = "Linear"; t.name = f"T_{slot}"; t.location = (-900, yy)
    uv = nt.nodes.new("ShaderNodeUVMap"); uv.uv_map = "atlas"; uv.location = (-1100, yy); nt.links.new(uv.outputs[0], t.inputs[0]); return t
ta = tex("albedoDead" if DEAD else AK, False, 300, "albedo"); tr = tex("roughDead" if DEAD else "rough", True, 0, "rough"); tm = tex("metal", True, -300, "metal"); tn = tex("normal", True, -600, "normal")
nm = nt.nodes.new("ShaderNodeNormalMap"); nm.uv_map = "atlas"; nt.links.new(tn.outputs[0], nm.inputs["Color"]); nt.links.new(nm.outputs[0], b.inputs["Normal"])
nt.links.new(tm.outputs[0], b.inputs["Metallic"]); nt.links.new(ta.outputs[0], b.inputs["Base Color"]); nt.links.new(tr.outputs[0], b.inputs["Roughness"])
TO_ATLAS = {"m14_body", "m14_iron", "m12_soot", "c12_basket_iron", "c12_fuel_wood", "m6wood"}; REP = {}   # v15f: fuel + stick on the atlas too
for n in [o.name for o in OB if o.type == "MESH" and "atlas" in o.data.uv_layers]:
    o = OB[n]; me = o.data; old = [s.material for s in o.material_slots]
    new = []; idx = {}
    for i, mt in enumerate(old):
        t = m if (mt and mt.name in TO_ATLAS) else mt
        if t not in new: new.append(t)
        idx[i] = new.index(t)
    fi = [idx[p.material_index] for p in me.polygons]
    keep = {idx[p.material_index] for p in me.polygons}
    new2 = [t for k, t in enumerate(new) if k in keep]; remap = {k: new2.index(t) for k, t in enumerate(new) if k in keep}
    me.materials.clear()
    for t in new2: me.materials.append(t)
    for p, f in zip(me.polygons, fi): p.material_index = remap[f]
    REP[n] = [t.name for t in new2]
gm = bpy.data.materials["m14_grille_glow"]; gn = gm.node_tree; gb = gn.nodes["Principled BSDF"]      # v15f: the ring glows by the glow map (atlas UV)
gt = gn.nodes.new("ShaderNodeTexImage"); gt.name = "T_glow"; gt.image = load("glow", False); gt.interpolation = "Linear"
gu = gn.nodes.new("ShaderNodeUVMap"); gu.uv_map = "atlas"; gn.links.new(gu.outputs[0], gt.inputs[0]); gn.links.new(gt.outputs[0], gb.inputs["Emission Color"])
if DEAD:
    g = bpy.data.materials.get("m14_grille_glow")
    if g: g.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 0.0
    e = bpy.data.materials.get("m14_embers")
    if e and "Principled BSDF" in e.node_tree.nodes: e.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 0.0
print("SLOTS", REP)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("WIRED", OUTB)
