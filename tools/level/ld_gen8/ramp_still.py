# LD-MAP8-1 still, part 2 (Eevee). blender -b --python ramp_still.py -- <patch.npz> <A or B> <out.png>
import bpy,sys,numpy as np,math,mathutils
a=sys.argv[sys.argv.index('--')+1:]; P=np.load(a[0]); Y=P[a[1]]; R,st,f0,Ln=[float(P[k]) for k in('R','st','f','Ln')]; pu,pv=P['pu'],P['pv']; W=a[1]=='A'; n=Y.shape[0]
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
try: sc.render.engine='BLENDER_EEVEE'
except TypeError: sc.render.engine='BLENDER_EEVEE_NEXT'
g=np.arange(n)*st-R; U,V=np.meshgrid(g,g)
if W:       # the sled's track, pressed into the snow
    s_=np.r_[0,np.cumsum(np.hypot(np.diff(pu),np.diff(pv)))]; from_=np.arange(0,s_[-1],.4); ker=np.hanning(91)/np.hanning(91).sum(); pu,pv=[np.interp(from_,s_,q) for q in(pu,pv)]; pu,pv=[np.convolve(np.pad(q,45,'edge'),ker,'valid') for q in(pu,pv)]
    dd=np.full(Y.shape,9.); 
    for u,v in zip(pu,pv):
        i0,j0=int((v+R)/st),int((u+R)/st); sl_=(slice(max(0,i0-5),i0+6),slice(max(0,j0-5),j0+6)); dd[sl_]=np.minimum(dd[sl_],np.hypot(U[sl_]-u,V[sl_]-v))
    Y=Y-.10*np.exp(-(dd/.7)**2)
me=bpy.data.meshes.new('land'); co=np.stack([U,V,Y],2).reshape(-1,3); i=np.arange(n*n).reshape(n,n); f=np.stack([i[:-1,:-1],i[:-1,1:],i[1:,1:],i[1:,:-1]],2).reshape(-1,4)
me.vertices.add(len(co)); me.vertices.foreach_set('co',co.ravel()); me.loops.add(f.size); me.loops.foreach_set('vertex_index',f.ravel()); me.polygons.add(len(f)); me.polygons.foreach_set('loop_start',np.arange(0,f.size,4)); me.update(); me.validate()
me.polygons.foreach_set('use_smooth',np.ones(len(f),bool)); ob=bpy.data.objects.new('land',me); sc.collection.objects.link(ob)
CU,CV=-128.,-92.
FOG=(.60,.625,.65)
def mat(name,base,rock=None,k=.0012):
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
rng=np.random.default_rng(6); tm=mat('tree',(.05,.047,.045)); gy,gx=np.gradient(P['B'][::4,::4],st*4); SL=np.degrees(np.arctan(np.hypot(gx,gy))); on=P['on']
def tree(u,v,H):
    z=h(u,v); bpy.ops.mesh.primitive_cone_add(vertices=7,radius1=.2,radius2=.04,depth=H,location=(u,v,z+H/2-.3),rotation=(rng.uniform(-.06,.06),rng.uniform(-.06,.06),0)); bpy.context.object.data.materials.append(tm)
    for k in range(9):
        q=rng.uniform(.35,.95); l=(1.1-q)*2.6; an=rng.uniform(0,6.28); d=mathutils.Vector((math.cos(an),math.sin(an),.35)).normalized(); bpy.ops.mesh.primitive_cone_add(vertices=4,radius1=.05,radius2=.01,depth=l,location=mathutils.Vector((u,v,z+H*q))+d*l/2,rotation=d.to_track_quat('Z','Y').to_euler()); bpy.context.object.data.materials.append(tm)
c=0
while c<75:
    u,v=rng.uniform(-150,150),rng.uniform(-150,150); s=SL[int((v+R)/st/4),int((u+R)/st/4)]
    if s>30 or np.hypot(pu-u,pv-v).min()<9 or np.hypot(u-CU,v-CV)<34 or (on[int((v+R)/st),int((u+R)/st)] and rng.random()<.75): continue
    tree(u,v,rng.uniform(5,10)); c+=1
rk=mat('rock',(.62,.64,.66),True)
if W:       # rubble the stream left: more and bigger near the top, half sunk
    for _ in range(260):
        r=Ln*rng.power(1.4); an=rng.uniform(-1.25,1.25); u,v=r*math.sin(an),f0-r*math.cos(an)
        if abs(u)>R-5 or abs(v)>R-5 or not on[int((v+R)/st),int((u+R)/st)] or np.hypot(pu-u,pv-v).min()<4.5: continue
        s=min(2.0,.22*(1+rng.pareto(2.2)))*(1.25-.6*r/Ln); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=s,location=(u,v,h(u,v)+s*.12),rotation=tuple(rng.uniform(0,6,3))); o=bpy.context.object; o.scale=(1,rng.uniform(.6,.95),rng.uniform(.5,.8))
        for q in o.data.vertices: q.co*=1+rng.uniform(-.13,.13)
        o.data.materials.append(rk)
k=int(np.argmin(np.abs(np.cumsum(np.r_[0,np.hypot(np.diff(pu),np.diff(pv))])-62)))
MU=[(float(pu[k]),float(pv[k])),(float(pu[-3]),float(pv[-3]))]
for u,v in MU: man(u,v)
if W:       # the sled behind the lower man
    k2=max(0,k-9); u,v=float(pu[k2]),float(pv[k2]); bpy.ops.mesh.primitive_cube_add(size=1,location=(u,v,h(u,v)+.35)); o=bpy.context.object; o.scale=(.8,1.9,.45); o.rotation_euler[2]=math.atan2(pv[k]-v,pu[k]-u)-math.pi/2; o.data.materials.append(dark)
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(*FOG,1); w.node_tree.nodes['Background'].inputs[1].default_value=.42; wt=w.node_tree; lp=wt.nodes.new('ShaderNodeLightPath'); mr=wt.nodes.new('ShaderNodeMapRange'); mr.inputs[3].default_value=.42; mr.inputs[4].default_value=1.; wt.links.new(lp.outputs[0],mr.inputs[0]); wt.links.new(mr.outputs[0],wt.nodes['Background'].inputs[1])
su=bpy.data.lights.new('s','SUN'); su.energy=3.4; su.angle=.12; su.color=(1,.985,.96); so=bpy.data.objects.new('s',su); so.rotation_euler=(math.radians(71),0,math.radians(62)); sc.collection.objects.link(so)
ca=bpy.data.cameras.new('c'); ca.lens=31; co=bpy.data.objects.new('c',ca); sc.collection.objects.link(co); co.location=(CU,CV,max(float(P['A'][int((CV+R)/st),int((CU+R)/st)]),h(CU,CV))+9); tg=mathutils.Vector((-8,f0-58,float(P['A'][int((f0-58+R)/st),int(R/st)])+1)); co.rotation_euler=(tg-co.location).to_track_quat('-Z','Y').to_euler(); sc.camera=co
bpy.context.view_layer.update()
from bpy_extras.object_utils import world_to_camera_view as wc
def px(nm,u,v,up=0): p=wc(sc,co,mathutils.Vector((u,v,h(u,v)+up))); print('PX',a[1],nm,round(p.x*1080),round((1-p.y)*1080),round(p.z))
px('pass',0,f0); px('man0',*MU[0],1); px('man1',*MU[1],1)
for q in range(0,len(pu),40): px('way',float(pu[q]),float(pv[q]))
sc.render.resolution_x=1080; sc.render.resolution_y=1080; sc.view_settings.view_transform='Standard'
try: sc.eevee.use_raytracing=True; sc.eevee.taa_render_samples=48
except Exception as q: print(q)
sc.render.filepath=a[2]; bpy.ops.render.render(write_still=True)
