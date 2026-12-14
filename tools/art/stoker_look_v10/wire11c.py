# MOB-LOOK-8 v11c (core holds orange at night, dead scene fully cold) = v11b step 3: wire the graded maps onto the atlas-UV rig (tex11b.py rig_uv.blend) as one game material, bilinear.
# Core (c6*) and stick (m6wood) keep their own materials; glowing slots (firebox, visor) get a copy with their emission.
# dead: albedoDead + roughDead, glow copies off, and frost/rime on up faces from the live world normal (render-time mask; the dead pose decides what is up).
# usage: blender -b rig_uv.blend --python wire11b.py -- <texdir> <out.blend> <albedoKey e.g. albedoB> <res> [dead]
import bpy, sys, os
A = sys.argv[sys.argv.index("--") + 1:]; TEX, OUTB, AK, RES = A[0], A[1], A[2], int(A[3]); DEAD = len(A) > 4 and A[4] == "dead"
RIME = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Frost/v01/rime_albedo_256.png"
OB = bpy.data.objects; MESH = [o for o in OB if o.type == "MESH" and not o.hide_render]
CORE = lambda m: m is not None and m.name.startswith(("c6", "m6wood"))
def load(k, nc):
    fp = f"{TEX}/stoker_v11c_{k}_{RES}.png"; im = bpy.data.images.load(fp, check_existing=True); im.colorspace_settings.name = "Non-Color" if nc else "sRGB"; return im
m = bpy.data.materials.new("m11c_atlas"); m.use_nodes = True; nt = m.node_tree; b = nt.nodes["Principled BSDF"]
def tex(k, nc, yy, slot):
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = load(k, nc); t.interpolation = "Linear"; t.name = f"T_{slot}"; t.location = (-900, yy)
    uv = nt.nodes.new("ShaderNodeUVMap"); uv.uv_map = "atlas"; uv.location = (-1100, yy); nt.links.new(uv.outputs[0], t.inputs[0]); return t
ta = tex(AK, False, 300, "albedo"); tr = tex("roughDead" if DEAD else "rough", True, 0, "rough"); tm = tex("metal", True, -300, "metal"); tn = tex("normal", True, -600, "normal")
nm = nt.nodes.new("ShaderNodeNormalMap"); nm.uv_map = "atlas"; nt.links.new(tn.outputs[0], nm.inputs["Color"]); nt.links.new(nm.outputs[0], b.inputs["Normal"])
nt.links.new(tm.outputs[0], b.inputs["Metallic"])
if not DEAD:
    nt.links.new(ta.outputs[0], b.inputs["Base Color"]); nt.links.new(tr.outputs[0], b.inputs["Roughness"])
else:
    # frost: up-facing (world normal z) + noise breakup, sits in cavities first (AO-like via the albedo darkness); rime texture box-mapped in object space
    geo = nt.nodes.new("ShaderNodeNewGeometry"); sep = nt.nodes.new("ShaderNodeSeparateXYZ"); nt.links.new(geo.outputs["Normal"], sep.inputs[0])
    mr = nt.nodes.new("ShaderNodeMapRange"); mr.inputs["From Min"].default_value = 0.25; mr.inputs["From Max"].default_value = 0.8; nt.links.new(sep.outputs["Z"], mr.inputs["Value"])
    tc = nt.nodes.new("ShaderNodeTexCoord"); no = nt.nodes.new("ShaderNodeTexNoise"); no.inputs["Scale"].default_value = 28.0; no.inputs["Detail"].default_value = 6.0
    nt.links.new(tc.outputs["Object"], no.inputs["Vector"])
    nr = nt.nodes.new("ShaderNodeMapRange"); nr.inputs["From Min"].default_value = 0.30; nr.inputs["From Max"].default_value = 0.50; nt.links.new(no.outputs["Fac"], nr.inputs["Value"])
    mul = nt.nodes.new("ShaderNodeMath"); mul.operation = "MULTIPLY"; mul.use_clamp = True; nt.links.new(mr.outputs[0], mul.inputs[0]); nt.links.new(nr.outputs[0], mul.inputs[1])
    ri = nt.nodes.new("ShaderNodeTexImage"); ri.image = bpy.data.images.load(RIME, check_existing=True); ri.projection = "BOX"; ri.projection_blend = 0.3
    mp = nt.nodes.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = (6, 6, 6); nt.links.new(tc.outputs["Object"], mp.inputs[0]); nt.links.new(mp.outputs[0], ri.inputs[0])
    mix = nt.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"; nt.links.new(mul.outputs[0], mix.inputs["Factor"]); nt.links.new(ta.outputs[0], mix.inputs["A"]); nt.links.new(ri.outputs[0], mix.inputs["B"])
    nt.links.new(mix.outputs["Result"], b.inputs["Base Color"])
    mr2 = nt.nodes.new("ShaderNodeMix"); mr2.data_type = "FLOAT"; nt.links.new(mul.outputs[0], mr2.inputs["Factor"]); nt.links.new(tr.outputs[0], mr2.inputs["A"]); mr2.inputs["B"].default_value = 0.85
    nt.links.new(mr2.outputs["Result"], b.inputs["Roughness"])
    mm = nt.nodes.new("ShaderNodeMath"); mm.operation = "MULTIPLY"; mi = nt.nodes.new("ShaderNodeMath"); mi.operation = "SUBTRACT"; mi.inputs[0].default_value = 1.0
    nt.links.new(mul.outputs[0], mi.inputs[1]); nt.links.new(tm.outputs[0], mm.inputs[0]); nt.links.new(mi.outputs[0], mm.inputs[1]); nt.links.new(mm.outputs[0], b.inputs["Metallic"])
GL = {}
for o in MESH:
    for i, mt in enumerate(o.data.materials):
        if mt is None or CORE(mt): continue
        bb = mt.node_tree.nodes.get("Principled BSDF") if mt.use_nodes else None; es = bb.inputs["Emission Strength"].default_value if bb else 0.0
        if es > 0:                                                     # dead: same named copy, glow off (dead10b finds the firebox slot by name)
            if mt.name not in GL:
                g2 = m.copy(); g2.name = f"m11c_atlas_{mt.name}"; b2 = g2.node_tree.nodes["Principled BSDF"]
                b2.inputs["Emission Color"].default_value = bb.inputs["Emission Color"].default_value[:]; b2.inputs["Emission Strength"].default_value = 0.0 if DEAD else es; GL[mt.name] = g2
            o.data.materials[i] = GL[mt.name]
        else: o.data.materials[i] = m
CORE_GLOW = {"c6emb": 0.16, "c6seg": 0.12, "c6hot": 0.09}                   # v11c: lower + deeper orange so the core stays saturated at night exposure (same in day and night)
for mt in bpy.data.materials:
    k = next((p for p in CORE_GLOW if mt.name.startswith(p)), None)
    if k and mt.use_nodes:
        bb = mt.node_tree.nodes["Principled BSDF"]; bb.inputs["Emission Color"].default_value = (1.0, 0.13, 0.004, 1); bb.inputs["Emission Strength"].default_value = CORE_GLOW[k]
if DEAD:                                                               # dead: the ember point light inside the firebox goes out too
    for o in OB:
        if o.type == "LIGHT": o.data.energy = 0.0; o.hide_render = True
if DEAD:                                                               # cold dead: the kept core materials stop glowing too
    for mt in bpy.data.materials:
        if mt.name.startswith("c6") and mt.use_nodes:
            for n in mt.node_tree.nodes:
                if n.type == "BSDF_PRINCIPLED": n.inputs["Emission Strength"].default_value = 0.0
                if n.type == "EMISSION": n.inputs["Strength"].default_value = 0.0
for im in list(bpy.data.images):
    if im.users == 0: bpy.data.images.remove(im)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, relative_remap=True)
print("WIRED", OUTB, AK, RES, "dead" if DEAD else "alive", sorted({mt.name for o in MESH for mt in o.data.materials if mt}))
