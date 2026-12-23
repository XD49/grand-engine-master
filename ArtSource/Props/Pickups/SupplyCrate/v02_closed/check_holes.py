# draws a model as Unity does: back faces are not drawn. Magenta = you look through a hole at the inside.
import bpy,sys,math,mathutils
f,atlas,out=sys.argv[sys.argv.index('--')+1:][:3]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=f)
sc=bpy.context.scene
mt=bpy.data.materials.new('m');mt.use_nodes=True;nt=mt.node_tree;nt.nodes.clear()
o=nt.nodes.new('ShaderNodeOutputMaterial');mix=nt.nodes.new('ShaderNodeMixShader');g=nt.nodes.new('ShaderNodeNewGeometry')
im=nt.nodes.new('ShaderNodeTexImage');im.image=bpy.data.images.load(atlas)
e=nt.nodes.new('ShaderNodeEmission');e.inputs[0].default_value=(1,0,1,1)
b=nt.nodes.new('ShaderNodeBsdfDiffuse')
L=nt.links.new;L(im.outputs[0],b.inputs[0]);L(g.outputs['Backfacing'],mix.inputs[0]);L(b.outputs[0],mix.inputs[1]);L(e.outputs[0],mix.inputs[2]);L(mix.outputs[0],o.inputs[0])
for x in bpy.data.objects:
    if x.type=='MESH':x.data.materials.clear();x.data.materials.append(mt)
w=bpy.data.worlds.new('w');sc.world=w;w.use_nodes=True;w.node_tree.nodes['Background'].inputs[0].default_value=(.8,.8,.8,1)
s=bpy.data.objects.new('s',bpy.data.lights.new('s','SUN'));s.data.energy=2;s.rotation_euler=(.7,.3,.5);sc.collection.objects.link(s)
c=bpy.data.objects.new('c',bpy.data.cameras.new('c'));sc.collection.objects.link(c);sc.camera=c;c.data.lens=45
sc.render.engine='BLENDER_EEVEE';sc.render.resolution_x=sc.render.resolution_y=560;sc.view_settings.view_transform='Standard'
t=mathutils.Vector((0,0,.4))
V=[(30,20),(120,20),(210,20),(300,20),(30,-35),(210,-60),(30,2),(300,2)]+[(a,e) for e in (-50,-15,8,40) for a in range(0,360,30)]
for i,(az,el) in enumerate(V):
    a=math.radians(az);l=math.radians(el);c.location=t+3*mathutils.Vector((math.cos(a)*math.cos(l),math.sin(a)*math.cos(l),math.sin(l)))
    c.rotation_euler=(t-c.location).to_track_quat('-Z','Y').to_euler()
    sc.render.filepath=f'{out}_{i}.png';bpy.ops.render.render(write_still=True)
