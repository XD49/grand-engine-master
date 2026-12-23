# LD-CLIFF-1 still, part 2 (Eevee). blender -b --python cliff_still.py -- <patch.npz> <out.png>
import bpy,sys,numpy as np,math,mathutils
a=sys.argv[sys.argv.index('--')+1:]; P=np.load(a[0]); Y=P['Y']; sd=P['sd']; R,st=float(P['R']),float(P['st']); n=Y.shape[0]
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
try: sc.render.engine='BLENDER_EEVEE'
except TypeError: sc.render.engine='BLENDER_EEVEE_NEXT'
g=np.arange(n)*st-R; U,V=np.meshgrid(g,g); me=bpy.data.meshes.new('land'); co=np.stack([U,V,Y],2).reshape(-1,3); i=np.arange(n*n).reshape(n,n); f=np.stack([i[:-1,:-1],i[:-1,1:],i[1:,1:],i[1:,:-1]],2).reshape(-1,4)
me.vertices.add(len(co)); me.vertices.foreach_set('co',co.ravel()); me.loops.add(f.size); me.loops.foreach_set('vertex_index',f.ravel()); me.polygons.add(len(f)); me.polygons.foreach_set('loop_start',np.arange(0,f.size,4)); me.update(); me.validate()
me.polygons.foreach_set('use_smooth',np.ones(len(f),bool)); ob=bpy.data.objects.new('land',me); sc.collection.objects.link(ob)
FOG=(.60,.625,.65)
def mat(name,base,rock=None,k=.0050):
    m=bpy.data.materials.new(name); m.use_nodes=True; t=m.node_tree; N=t.nodes; L=t.links; N.clear(); b=N.new('ShaderNodeBsdfPrincipled'); b.inputs['Roughness'].default_value=.9; b.inputs['Base Color'].default_value=(*base,1)
    if rock:
        ge=N.new('ShaderNodeNewGeometry'); sp=N.new('ShaderNodeSeparateXYZ'); L.new(ge.outputs['Normal'],sp.inputs[0]); no=N.new('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=.9; no.inputs['Detail'].default_value=8; ad=N.new('ShaderNodeMath'); ad.operation='MULTIPLY_ADD'; L.new(no.outputs[0],ad.inputs[0]); ad.inputs[1].default_value=.30; L.new(sp.outputs['Z'],ad.inputs[2])
        r=N.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].position=.84; r.color_ramp.elements[1].position=.90; L.new(ad.outputs[0],r.inputs[0])
        n2=N.new('ShaderNodeTexNoise'); n2.inputs['Scale'].default_value=.35; n2.inputs['Detail'].default_value=10; r2=N.new('ShaderNodeValToRGB'); r2.color_ramp.elements[0].color=(.018,.019,.021,1); r2.color_ramp.elements[1].color=(.115,.113,.11,1); r2.color_ramp.elements[0].position=.35; r2.color_ramp.elements[1].position=.68; L.new(n2.outputs[0],r2.inputs[0])
        mp=N.new('ShaderNodeMapping'); tc=N.new('ShaderNodeTexCoord'); L.new(tc.outputs['Object'],mp.inputs[0]); mp.inputs['Scale'].default_value=(.5,.5,2.6); L.new(mp.outputs[0],n2.inputs['Vector'])
        mx=N.new('ShaderNodeMix'); mx.data_type='RGBA'; L.new(r.outputs[0],mx.inputs[0]); L.new(r2.outputs[0],mx.inputs[6]); mx.inputs[7].default_value=(*base,1); L.new(mx.outputs[2],b.inputs['Base Color'])
        bu=N.new('ShaderNodeBump'); bu.inputs['Strength'].default_value=.55; bu.inputs['Distance'].default_value=.35; L.new(n2.outputs[0],bu.inputs['Height']); L.new(bu.outputs[0],b.inputs['Normal'])
    c=N.new('ShaderNodeCameraData'); e=N.new('ShaderNodeMath'); e.operation='MULTIPLY'; e.inputs[1].default_value=-k; L.new(c.outputs['View Distance'],e.inputs[0]); x=N.new('ShaderNodeMath'); x.operation='EXPONENT'; L.new(e.outputs[0],x.inputs[0]); em=N.new('ShaderNodeEmission'); em.inputs[0].default_value=(*FOG,1); ms=N.new('ShaderNodeMixShader'); L.new(x.outputs[0],ms.inputs[0]); L.new(em.outputs[0],ms.inputs[1]); L.new(b.outputs[0],ms.inputs[2]); o=N.new('ShaderNodeOutputMaterial'); L.new(ms.outputs[0],o.inputs[0]); return m
me.materials.append(mat('snow_rock',(.62,.64,.66),True))
def h(u,v): return float(Y[int((v+R)/st),int((u+R)/st)])
dark=mat('man',(.03,.032,.036))
def man(u,v):
    z=h(u,v)-.05
    for r,l,zz,dx in((.13,.0,1.66,0),(.23,.62,1.12,0),(.1,.8,.42,-.12),(.1,.8,.42,.12)):
        if l==0: bpy.ops.mesh.primitive_uv_sphere_add(radius=r,location=(u,v,z+zz))
        else: bpy.ops.mesh.primitive_cylinder_add(radius=r,depth=l,location=(u+dx,v,z+zz))
        bpy.context.object.data.materials.append(dark)
row=lambda t,u=0: g[np.argmin(np.abs(sd[:,int((u+R)/st)]-t))]
rng=np.random.default_rng(4); tm=mat('tree',(.05,.047,.045))
for _ in range(46):
    u=rng.uniform(-110,110); s=rng.choice([rng.uniform(-60,-22),rng.uniform(16,60)]); v=row(s,u)
    if abs(u)<30 and s<0: continue
    H=rng.uniform(6,11); z=h(u,v)
    bpy.ops.mesh.primitive_cone_add(vertices=7,radius1=.2,radius2=.04,depth=H,location=(u,v,z+H/2-.3),rotation=(rng.uniform(-.06,.06),rng.uniform(-.06,.06),0)); bpy.context.object.data.materials.append(tm)
    for k in range(9):
        q=rng.uniform(.35,.95); l=(1.1-q)*2.6; an=rng.uniform(0,6.28); d=mathutils.Vector((math.cos(an),math.sin(an),.35)).normalized(); bpy.ops.mesh.primitive_cone_add(vertices=4,radius1=.05,radius2=.01,depth=l,location=mathutils.Vector((u,v,z+H*q))+d*l/2,rotation=d.to_track_quat('Z','Y').to_euler()); bpy.context.object.data.materials.append(tm)
man(-1.5,row(-15.5,-1)); man(1,row(3.6,1)); man(-1,row(17,-1))
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(*FOG,1); w.node_tree.nodes['Background'].inputs[1].default_value=1.
su=bpy.data.lights.new('s','SUN'); su.energy=1.5; su.angle=.6; su.color=(1,.985,.96); so=bpy.data.objects.new('s',su); so.rotation_euler=(math.radians(48),0,math.radians(-52)); sc.collection.objects.link(so)
cu,cv=19.,row(-37,19); ca=bpy.data.cameras.new('c'); ca.lens=25; co=bpy.data.objects.new('c',ca); sc.collection.objects.link(co); co.location=(cu,cv,h(cu,cv)+3.2); tg=mathutils.Vector((-1,row(0,0),h(0,row(0,0))+2.5)); co.rotation_euler=(tg-co.location).to_track_quat('-Z','Y').to_euler(); sc.camera=co
bpy.context.view_layer.update()
from bpy_extras.object_utils import world_to_camera_view as wc
for nm,u,t in(('foot',0,-13),('way1',0,-8),('way3',0,3.6),('top',0,14),('wallR',34,0),('wallL',-34,0),('man',-1.5,-15.5)): v=row(t,u); p=wc(sc,co,mathutils.Vector((u,v,h(u,v)))); print('PX',nm,round(p.x*1080),round((1-p.y)*1080))
sc.render.resolution_x=1080; sc.render.resolution_y=1080; sc.view_settings.view_transform='Standard'
try: sc.eevee.use_raytracing=True; sc.eevee.taa_render_samples=48
except Exception as q: print(q)
sc.render.filepath=a[1]; bpy.ops.render.render(write_still=True)
