# blender -b --factory-startup -P render_crate.py -- <out>     day and night scene of ART-MM-4; back faces are not drawn, as in Unity
import sys,os;H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'../../../../Materials/MaterialMakerTrial/v4_density_trim'))
from rig import *
from mathutils import Matrix
O=sys.argv[-1]
m=bpy.data.materials.new('crate');m.use_nodes=True;t=m.node_tree;b=t.nodes['Principled BSDF'];N=t.nodes.new;L=t.links.new
i=N('ShaderNodeTexImage');i.image=bpy.data.images.load(os.path.join(H,'SupplyCrateA_v02_atlas_256.png'));L(i.outputs[0],b.inputs['Base Color']);b.inputs['Roughness'].default_value=.85
g=N('ShaderNodeNewGeometry');tr=N('ShaderNodeBsdfTransparent');mx=N('ShaderNodeMixShader');L(g.outputs['Backfacing'],mx.inputs[0]);L(b.outputs[0],mx.inputs[1]);L(tr.outputs[0],mx.inputs[2]);L(mx.outputs[0],t.nodes['Material Output'].inputs[0])
def put(f,pose,at):
    bpy.ops.object.select_all(action='DESELECT');bpy.ops.import_scene.fbx(filepath=f);bpy.context.view_layer.update()
    o=[x for x in bpy.context.selected_objects if x.type=='MESH'][0];me=o.data.copy();me.transform(o.matrix_world)
    for x in list(bpy.context.selected_objects):bpy.data.objects.remove(x)
    if pose=='end':me.transform(Matrix.Rotation(math.radians(-90),4,'X'))
    n=bpy.data.objects.new('c',me);sc.collection.objects.link(n);me.materials.clear();me.materials.append(m)
    me.transform(Matrix.Rotation(math.radians(-60 if pose=='flat' else -10),4,'Z'));z=min(v.co.z for v in me.vertices);n.location=(at,0,-z-.01);OBJ.append(n)
F=dict(old=os.path.join(H,'..','d0_256_A','SupplyCrateA_d0_256.fbx'),new=os.path.join(H,'SupplyCrateA_v02.fbx'))
for k,f in F.items():
    for pose in('flat','end'):
        clear();put(f,pose,0);body(1.35,.25,math.radians(-15));fire.location=(-1.3,-1.6,.5)
        for lt in('day','night'):
            light(lt,120);look((-.3,-3.1,1.5),(.35,0,.72),50);shoot(f'{O}/{k}_{pose}_{lt}.png',(420,60,1620,1000))
