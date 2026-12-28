# Blender: open in the Scripting tab and Run, or  blender --python load_patch.py . X = east, Y = north, Z = up, 1 unit = 1 m. Makes: Patch (0.5 m), Wide (2 m, with a hole where Patch is), an empty at every find.
# The steep ground (over 42 degrees) is the point attribute "steep42" (0 or 1); use it in a material with an Attribute node.
import bpy,json,os,numpy as np
HERE=os.path.dirname(os.path.abspath(bpy.data.filepath if '__file__' not in globals() else __file__))
if not os.path.exists(HERE+'/patch.json'): HERE=r'D:/Game Dev/Dopamine Factory/reports/level/ld-cliff-patch-1'
J=json.load(open(HERE+'/patch.json')); px,pz=J['patch']['low_corner_from_crash_xz']
def land(name,step=1,hole=None):
    q=J[name]; s=q['metres_per_pixel']; h=np.load(f'{HERE}/{name}_height.npy'); gz,gx=np.gradient(h,s); st=np.degrees(np.arctan(np.hypot(gx,gz)))>42; h=h[::step,::step]; st=st[::step,::step]; s*=step; n=h.shape[0]
    ox,oz=q['low_corner_from_crash_xz'][0]-px,q['low_corner_from_crash_xz'][1]-pz; j,i=np.mgrid[0:n,0:n]; co=np.stack([ox+i*s,oz+j*s,h],-1).reshape(-1,3).astype('f4')
    a=(j[:-1,:-1]*n+i[:-1,:-1]).ravel(); f=np.stack([a,a+1,a+n+1,a+n],-1)
    if hole:
        x,y=co[a,0],co[a,1]; f=f[~((x>=0)&(x<hole)&(y>=0)&(y<hole))]
    m=bpy.data.meshes.new(name); m.vertices.add(n*n); m.vertices.foreach_set('co',co.ravel()); m.loops.add(f.size); m.loops.foreach_set('vertex_index',f.ravel().astype('i4')); m.polygons.add(len(f)); m.polygons.foreach_set('loop_start',np.arange(0,f.size,4,dtype='i4'))
    m.update(calc_edges=True); m.attributes.new('steep42','FLOAT','POINT').data.foreach_set('value',st.ravel().astype('f4')); m.shade_smooth()
    o=bpy.data.objects.new(name.capitalize(),m); bpy.context.collection.objects.link(o); return o
land('patch'); land('wide',1,J['patch']['side_m'])
def mark(name,p):
    e=bpy.data.objects.new(name,None); e.empty_display_type='ARROWS'; e.empty_display_size=6; e.location=p; bpy.context.collection.objects.link(e)
wx,wz=J['wide']['low_corner_from_crash_xz']
for k,q in enumerate(J['patch']['finds']): mark(f'Find_{k+1}',(*q['patch_xy'],q['height_m']))
for k,p in J['wide']['places_xy_height'].items(): mark(k,(p[0]+wx-px,p[1]+wz-pz,p[2]))
