import bpy, bmesh, math, sys
from mathutils import Matrix, Vector
out = sys.argv[sys.argv.index("--")+1]
col = bpy.data.collections["Raider4"]
dg = bpy.context.evaluated_depsgraph_get()
for o in bpy.data.objects:
    for m in getattr(o,'modifiers',[]):
        if m.type=='MIRROR': print("MIRROR", o.name, list(m.use_axis), m.mirror_object.name if m.mirror_object else None, [round(a,3) for a in (m.mirror_object.matrix_world.translation if m.mirror_object else (0,0,0))])
def world_mesh(o, mirrors):
    for m in o.modifiers:
        if m.type=='MIRROR': m.show_viewport = mirrors or m.mirror_object is None
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get()
    ev = o.evaluated_get(dg); me = bpy.data.meshes.new_from_object(ev)
    me.transform(o.matrix_world); return me
def bbox(me):
    cs=[v.co for v in me.vertices]; return [round(min(c[i] for c in cs),3) for i in range(3)]+[round(max(c[i] for c in cs),3) for i in range(3)]
quads = {"FR":(1,1),"FL":(-1,1),"BR":(1,-1),"BL":(-1,-1)}   # multipliers on world x,y relative to the FR source
made = {}
src = [o for o in list(col.objects) if o.type=='MESH' and "_FR_" in o.name]
full = {}
for o in src: full[o.name] = bbox(world_mesh(o, True))
names = {o: o.name for o in src}; pars = {o: (o.parent.name if o.parent else None) for o in src}
for o in src: o.name = "SRC_" + o.name
for o in src:
    base = world_mesh(o, False)
    is_armor = names[o].startswith("Armor")
    org = (o.parent.matrix_world.translation if is_armor else o.matrix_world.translation).copy()
    allbb=[9,9,9,-9,-9,-9]
    for tag,(mx,my) in quads.items():
        me = base.copy(); nm = names[o].replace("FR",tag); me.name = nm
        M = Matrix.Diagonal((mx,my,1,1)); me.transform(M)
        if mx*my < 0: me.flip_normals()
        p = Vector((org.x*mx, org.y*my, org.z))
        yaw = math.atan2(p.y, p.x) if not is_armor or True else 0
        hip = Vector((-0.255*mx, -0.255*my, 0)); yaw = math.atan2(hip.y, hip.x)
        W = Matrix.Translation(p) @ Matrix.Rotation(yaw,4,'Z')
        me.transform(W.inverted())
        n = bpy.data.objects.new(nm, me); col.objects.link(n); made[nm]=(n,W,pars[o].replace("FR",tag) if pars[o] else None)
        b=bbox(world_mesh(n,False)) if False else None
    
for o in src: bpy.data.objects.remove(o)
for name,(n,W,par) in made.items():
    n.parent = made[par][0] if par in made else bpy.data.objects.get(par)
    n.matrix_parent_inverse = Matrix.Identity(4)
bpy.context.view_layer.update()
for name,(n,W,par) in made.items():
    n.matrix_world = W; bpy.context.view_layer.update()
# head armour: apply its modifiers, origin with the head
ha = bpy.data.objects.get("Head Armor")
if ha:
    me = world_mesh(ha, True); W = ha.parent.matrix_world.copy(); me.transform(W.inverted()); me.name="Armor_Head"
    n = bpy.data.objects.new("Armor_Head", me); col.objects.link(n); n.parent = ha.parent; n.matrix_parent_inverse = Matrix.Identity(4); bpy.data.objects.remove(ha)
body = bpy.data.objects["Body"]; mw = body.matrix_world.copy(); body.parent=None; body.matrix_world=mw
bpy.context.view_layer.update()
tris=0
for o in sorted(col.objects,key=lambda o:o.name):
    if o.type!='MESH': continue
    t=sum(len(p.vertices)-2 for p in o.data.polygons); tris+=t
    me=o.data.copy(); me.transform(o.matrix_world)
    print("PART",o.name,"| parent",o.parent.name if o.parent else "-","| origin",[round(a,3) for a in o.matrix_world.translation],"| bb",bbox(me),"| tris",t)
print("FULLBB", full); print("TRIS", tris)
bpy.ops.wm.save_as_mainfile(filepath=out)
