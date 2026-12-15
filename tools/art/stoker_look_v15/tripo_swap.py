import bpy, sys
a=sys.argv[sys.argv.index("--")+1:]
m=bpy.data.materials["m15_atlas"]; nt=m.node_tree; P=nt.nodes["Principled BSDF"]
nt.nodes["T_albedo"].image=bpy.data.images.load(a[0])
for s in ("Roughness","Metallic","Normal"):
    for l in list(P.inputs[s].links): nt.links.remove(l)
P.inputs["Roughness"].default_value=0.9; P.inputs["Metallic"].default_value=0.0
bpy.ops.wm.save_as_mainfile(filepath=a[1])
