import bpy, bmesh, math, sys
from mathutils import Matrix, Vector
out_blend, out_mp4 = sys.argv[sys.argv.index("--")+1], sys.argv[sys.argv.index("--")+2]
D = bpy.data.objects; sc = bpy.context.scene
FPS = 24; SUB = 5; DUR = 9.0
sc.render.fps = FPS; sc.frame_start = 1; sc.frame_end = int(DUR*FPS)
body, head = D["Body"], D["Head"]
BASE_Z = body.location.z
legs = {}
for tag in ("FL","FR","BL","BR"):
    u, l, f = D[f"Leg_{tag}_Upper"], D[f"Leg_{tag}_Lower"], D[f"Leg_{tag}_Foot"]
    hip = u.matrix_local.translation.copy(); kv = l.matrix_local.translation.copy(); av = f.matrix_local.translation.copy()
    ankle_body = (u.matrix_local @ l.matrix_local @ f.matrix_local).translation.copy()
    legs[tag] = dict(u=u,l=l,f=f,hip=hip,L1=math.hypot(kv.x,kv.z),L2=math.hypot(av.x,av.z),a1=math.atan2(kv.z,kv.x),a2=math.atan2(av.z,av.x),rest=ankle_body,
                     yaw0=u.rotation_euler.z, pos=None, step=None)
    for o in (u,l,f): o.rotation_mode='XYZ'
ADJ = {"FL":("FR","BL"),"FR":("FL","BR"),"BL":("FL","BR"),"BR":("FR","BL")}
def Bmat(p, yaw, pitch, roll): return Matrix.Translation(p) @ Matrix.Rotation(yaw,4,'Z') @ Matrix.Rotation(pitch,4,'X') @ Matrix.Rotation(roll,4,'Y')
def speed_at(t): return 1.5*min(1,t/0.6) if t < 5.5 else min(5.0, 1.5 + (t-5.5)*5.0) if t < 8.3 else max(0.0, 5.0 - (t-8.3)*10)
def turn_at(t): return math.radians(40) if 2.5 <= t < 5.0 else 0.0
pos = Vector((0,0,BASE_Z)); yaw = 0.0; bob = 0.0; pitch = 0.0; roll = 0.0; hyaw = 0.0; prev_v = 0.0
aim = Vector((6.0,-14.0,1.0))
for tag,L in legs.items(): L["pos"] = Bmat(pos,yaw,0,0) @ L["rest"]
maxstretch = 0.0; steps = 0; log = []
t = 0.0; dt = 1.0/(FPS*SUB)
cam = D.get("Cam") or bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
if cam.name not in sc.collection.all_objects: sc.collection.objects.link(cam)
sc.camera = cam; cam.data.lens = 35
for frame in range(1, sc.frame_end+1):
    for _ in range(SUB):
        v = speed_at(t); w = turn_at(t); yaw += w*dt
        fwd = Matrix.Rotation(yaw,3,'Z') @ Vector((0,-1,0)); vel = fwd*v
        pos.x += vel.x*dt; pos.y += vel.y*dt
        acc = (v-prev_v)/dt; prev_v = v
        dur = max(0.10, 0.24 - 0.028*v); thr = 0.22 + 0.05*v
        B0 = Bmat(Vector((pos.x,pos.y,BASE_Z)), yaw, 0, 0)
        order = sorted(legs, key=lambda k: -((B0 @ legs[k]["rest"]) - legs[k]["pos"]).length)
        for tag in order:
            L = legs[tag]; home = B0 @ L["rest"] + vel*0.12
            if L["step"] is None:
                if (home - L["pos"]).length > thr and all(legs[a]["step"] is None for a in ADJ[tag]):
                    L["step"] = dict(t=0.0, a=L["pos"].copy(), dur=dur); steps += 1
            if L["step"] is not None:
                s = L["step"]; s["t"] += dt; k = min(1.0, s["t"]/s["dur"])
                target = home + vel*(s["dur"]*(1-k) + 0.55*dur)       # lands ahead of home, so it trails less
                e = k*k*(3-2*k); p = s["a"].lerp(target, e); p.z = L["rest"].z + BASE_Z - BASE_Z + 0.0
                p.z = (B0 @ L["rest"]).z + math.sin(math.pi*k)*(0.16 + 0.02*v)
                L["pos"] = p
                if k >= 1.0: L["pos"].z = (B0 @ L["rest"]).z; L["step"] = None
        air = sum(1 for L in legs.values() if L["step"] is not None)
        bob += ((-0.035*air) - bob) * min(1, dt*14)
        pitch += ((0.012*v + 0.006*acc) - pitch) * min(1, dt*6)
        roll += ((-0.25*w*min(1,v/1.5)) - roll) * min(1, dt*5)
        want = math.atan2(aim.y-pos.y, aim.x-pos.x) + math.pi/2 - yaw
        want = (want + math.pi) % (2*math.pi) - math.pi
        hyaw += max(-math.radians(120)*dt, min(math.radians(120)*dt, want - hyaw))
        t += dt
    B = Bmat(Vector((pos.x,pos.y,BASE_Z + bob)), yaw, pitch, roll); Bi = B.inverted()
    body.location = B.translation; body.rotation_mode='ZXY'; body.rotation_euler = (pitch, roll, yaw)
    body.keyframe_insert("location", frame=frame); body.keyframe_insert("rotation_euler", frame=frame)
    head.rotation_euler = (0,0,hyaw); head.keyframe_insert("rotation_euler", frame=frame)
    for tag,L in legs.items():
        tl = Bi @ L["pos"] - L["hip"]
        psi = math.atan2(tl.y, tl.x); dx = math.hypot(tl.x, tl.y); dz = tl.z
        d = math.hypot(dx,dz); reach = L["L1"]+L["L2"]; maxstretch = max(maxstretch, d/reach)
        d = min(d, reach*0.999); phi = math.atan2(dz,dx)
        c = (L["L1"]**2 + d*d - L["L2"]**2)/(2*L["L1"]*d); e1 = phi + math.acos(max(-1,min(1,c)))
        kx, kz = L["L1"]*math.cos(e1), L["L1"]*math.sin(e1)
        e2 = math.atan2(d*math.sin(phi)-kz, d*math.cos(phi)-kx)
        d1 = e1 - L["a1"]; d2 = (e2 - L["a2"]) - d1
        L["u"].rotation_euler = (0, -d1, psi); L["l"].rotation_euler = (0, -d2, 0); L["f"].rotation_euler = (0, d1+d2, 0)
        for o in (L["u"],L["l"],L["f"]): o.keyframe_insert("rotation_euler", frame=frame)
    cam.location = Vector((pos.x+4.2, pos.y-5.2, 3.0)); look = Vector((pos.x, pos.y-0.3, 0.7)) - cam.location
    cam.rotation_euler = look.to_track_quat('-Z','Y').to_euler(); cam.keyframe_insert("location", frame=frame); cam.keyframe_insert("rotation_euler", frame=frame)
    if frame % 24 == 0: log.append((round(t,1), round(speed_at(t),1), steps))
print("STEPS", steps, "MAXSTRETCH", round(maxstretch,3), "LOG", log, "END", [round(a,1) for a in pos])
# ground: 1 m tiles so the motion reads
me = bpy.data.meshes.new("Ground"); bm = bmesh.new()
for ix in range(-14, 16):
    for iy in range(-34, 6):
        if (ix+iy) % 2: continue
        r = bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=0.5)
        bmesh.ops.translate(bm, vec=(ix, iy, -0.001), verts=r['verts'])
bm.to_mesh(me); bm.free(); g = bpy.data.objects.new("Ground", me); sc.collection.objects.link(g)
gm = bpy.data.materials.new("GroundTile"); gm.diffuse_color = (0.78,0.8,0.84,1); me.materials.append(gm)
tg = bpy.data.objects.get("Scale_Person_1p8m")
if tg: tg.location = (aim.x, aim.y, 0)
sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.light='STUDIO'; sc.display.shading.color_type='MATERIAL'; sc.display.shading.show_cavity=True; sc.display.shading.show_shadows=True
sc.world = sc.world or bpy.data.worlds.new("W"); sc.render.film_transparent = False
sc.render.resolution_x=960; sc.render.resolution_y=540; sc.render.resolution_percentage=100
bpy.ops.wm.save_as_mainfile(filepath=out_blend)
try: sc.render.image_settings.media_type = 'VIDEO'
except Exception as ex: print("media_type", ex)
sc.render.image_settings.file_format='FFMPEG'; sc.render.ffmpeg.format='MPEG4'; sc.render.ffmpeg.codec='H264'; sc.render.ffmpeg.constant_rate_factor='MEDIUM'
sc.render.filepath = out_mp4
bpy.ops.render.render(animation=True)
print("RENDERED")
