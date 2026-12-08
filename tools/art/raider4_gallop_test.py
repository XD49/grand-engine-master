# Raider4 code-movement test 2 (spike legs, two parts a leg): walk, turn, GALLOP at speed, then break apart on death.
# Everything is computed by rules (no hand animation), then keyframed so it can be watched.
import bpy, bmesh, math, sys, random
from mathutils import Matrix, Vector, Quaternion
out_blend, out_mp4 = sys.argv[sys.argv.index("--")+1], sys.argv[sys.argv.index("--")+2]
D = bpy.data.objects; sc = bpy.context.scene; random.seed(4)
FPS = 24; SUB = 5; T_DIE = 8.5; DUR = 11.5
GALLOP_V = 3.0; G_DUTY = 0.32; G_OFF = {"BL":0.0,"BR":0.08,"FL":0.48,"FR":0.56}
sc.render.fps = FPS; sc.frame_start = 1; sc.frame_end = int(DUR*FPS)
body, head = D["Body"], D["Head"]; BASE_Z = body.location.z
legs = {}
for tag in ("FL","FR","BL","BR"):
    u, l = D[f"Leg_{tag}_Upper"], D[f"Leg_{tag}_Lower"]
    hip = u.matrix_local.translation.copy(); kv = l.matrix_local.translation.copy(); av = Vector(l["tip"])
    legs[tag] = dict(u=u,l=l,hip=hip,L1=math.hypot(kv.x,kv.z),L2=math.hypot(av.x,av.z),a1=math.atan2(kv.z,kv.x),a2=math.atan2(av.z,av.x),
                     rest=(u.matrix_local @ l.matrix_local @ av), pos=None, step=None)
    for o in (u,l): o.rotation_mode='XYZ'
ADJ = {"FL":("FR","BL"),"FR":("FL","BR"),"BL":("FL","BR"),"BR":("FR","BL")}
def Bmat(p, yaw, pitch, roll): return Matrix.Translation(p) @ Matrix.Rotation(yaw,4,'Z') @ Matrix.Rotation(pitch,4,'X') @ Matrix.Rotation(roll,4,'Y')
def speed_at(t): return 1.5*min(1,t/0.6) if t < 3.5 else min(5.0, 1.5 + (t-3.5)*4.0)
def turn_at(t): return math.radians(40) if 1.5 <= t < 3.0 else 0.0
pos = Vector((0,0,BASE_Z)); yaw = 0.0; bob = 0.0; pitch = 0.0; roll = 0.0; hyaw = 0.0; prev_v = 0.0; gph = 0.0; gmix = 0.0
aim = Vector((-14.0,-22.0,1.0))
for L in legs.values(): L["pos"] = Bmat(pos,yaw,0,0) @ L["rest"]
maxstretch = 0.0; steps = 0; path = []; t = 0.0; dt = 1.0/(FPS*SUB)
cam = D.get("Cam") or bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
if cam.name not in sc.collection.all_objects: sc.collection.objects.link(cam)
sc.camera = cam; cam.data.lens = 35
f_die = int(T_DIE*FPS); vel = Vector((0,0,0))
for frame in range(1, f_die+1):
    for _ in range(SUB):
        v = speed_at(t); w = turn_at(t); yaw += w*dt
        fwd = Matrix.Rotation(yaw,3,'Z') @ Vector((0,-1,0)); vel = fwd*v
        pos.x += vel.x*dt; pos.y += vel.y*dt
        acc = (v-prev_v)/dt; prev_v = v
        gallop = v >= GALLOP_V
        gmix += ((1.0 if gallop else 0.0) - gmix) * min(1, dt*6)
        T = 0.50 - 0.02*v                      # gallop cycle, seconds (0.40 s at 5 m/s = 2 m a bound)
        if gallop: gph = (gph + dt/T) % 1.0
        dur = max(0.10, 0.24 - 0.028*v); thr = 0.22 + 0.05*v
        B0 = Bmat(Vector((pos.x,pos.y,BASE_Z)), yaw, 0, 0)
        order = sorted(legs, key=lambda k: -((B0 @ legs[k]["rest"]) - legs[k]["pos"]).length)
        for tag in order:
            L = legs[tag]; home = B0 @ L["rest"] + vel*0.12
            if L["step"] is None:
                if gallop:
                    ph = (gph - G_OFF[tag]) % 1.0
                    if G_DUTY <= ph < G_DUTY + 0.12:
                        L["step"] = dict(t=0.0, a=L["pos"].copy(), dur=(1.0-ph)*T, lift=0.30, lead=G_DUTY*T*0.5 - 0.12); steps += 1
                elif (home - L["pos"]).length > thr and all(legs[a]["step"] is None for a in ADJ[tag]):
                    L["step"] = dict(t=0.0, a=L["pos"].copy(), dur=dur, lift=0.16 + 0.02*v, lead=0.55*dur); steps += 1
            if L["step"] is not None:
                s = L["step"]; s["t"] += dt; k = min(1.0, s["t"]/s["dur"])
                target = home + vel*(s["dur"]*(1-k) + s["lead"])
                e = k*k*(3-2*k); p = s["a"].lerp(target, e)
                p.z = (B0 @ L["rest"]).z + math.sin(math.pi*k)*s["lift"]
                L["pos"] = p
                if k >= 1.0: L["pos"].z = (B0 @ L["rest"]).z; L["step"] = None
        air = sum(1 for L in legs.values() if L["step"] is not None)
        gb = 0.09*math.sin(2*math.pi*(gph-0.20)) * gmix          # body rises between the back push and the front landing
        gp = 0.13*math.sin(2*math.pi*(gph-0.02)) * gmix          # nose up on the back push, nose down on the front landing
        bob += ((-0.035*air*(1-gmix)) - bob) * min(1, dt*14)
        pitch += ((0.012*v + 0.006*acc) - pitch) * min(1, dt*6)
        roll += ((-0.25*w*min(1,v/1.5)) - roll) * min(1, dt*5)
        want = math.atan2(aim.y-pos.y, aim.x-pos.x) + math.pi/2 - yaw
        want = (want + math.pi) % (2*math.pi) - math.pi
        hyaw += max(-math.radians(120)*dt, min(math.radians(120)*dt, want - hyaw))
        t += dt
    B = Bmat(Vector((pos.x,pos.y,BASE_Z + bob + gb)), yaw, pitch + gp, roll); Bi = B.inverted()
    body.location = B.translation; body.rotation_mode='ZXY'; body.rotation_euler = (pitch + gp, roll, yaw)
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
        L["u"].rotation_euler = (0, -d1, psi); L["l"].rotation_euler = (0, -d2, 0)
        for o in (L["u"],L["l"]): o.keyframe_insert("rotation_euler", frame=frame)
    path.append((pos.x, pos.y))
print("STEPS", steps, "MAXSTRETCH", round(maxstretch,3), "END", [round(a,1) for a in pos])
# death: every part becomes a loose piece (hidden copies swap in on the death frame), thrown out and dropped by simple physics
sc.frame_set(f_die); bpy.context.view_layer.update()
parts = [o for o in bpy.data.collections["Raider4"].all_objects if o.type=='MESH' and o.name not in ("Scale_Person_1p8m",)]
centre = body.matrix_world.translation.copy()
for o in parts:
    mw = o.matrix_world.copy()
    for fr,h in ((1,False),(f_die,False),(f_die+1,True)):
        o.hide_render = h; o.keyframe_insert("hide_render", frame=fr)
    c = bpy.data.objects.new("Piece_"+o.name, o.data); sc.collection.objects.link(c); c.matrix_world = mw
    for fr,h in ((1,True),(f_die,True),(f_die+1,False)):
        c.hide_render = h; c.keyframe_insert("hide_render", frame=fr)
    c.rotation_mode='QUATERNION'; p = mw.translation.copy(); q = mw.to_quaternion(); c.scale = mw.to_scale()
    bbc = sum((mw @ Vector(b) for b in o.bound_box), Vector())/8; rad = max(0.05, min(o.dimensions)/2)
    out = (bbc - centre); out.z = 0; out = out.normalized() if out.length > 0.01 else Vector((random.uniform(-1,1),random.uniform(-1,1),0)).normalized()
    pv = vel*0.7 + out*random.uniform(1.5,4.5) + Vector((0,0,random.uniform(2.5,5.5)))
    ax = Vector((random.uniform(-1,1),random.uniform(-1,1),random.uniform(-1,1))).normalized(); spin = random.uniform(4,12)
    off = bbc - p
    for fr in range(f_die+1, sc.frame_end+1):
        for _ in range(SUB):
            pv.z -= 9.81*dt; dq = Quaternion(ax, spin*dt)
            cen = p + off; cen += pv*dt; off = dq @ off; q = dq @ q
            if cen.z < rad and pv.z < 0:
                cen.z = rad; pv.z = -pv.z*0.3; pv.x *= 0.6; pv.y *= 0.6; spin *= 0.5
                if abs(pv.z) < 0.6: pv.z = 0; spin *= 0.6
            p = cen - off
        c.location = p; c.rotation_quaternion = q
        c.keyframe_insert("location", frame=fr); c.keyframe_insert("rotation_quaternion", frame=fr)
for i in range(sc.frame_end): 
    fr = i+1; x,y = path[min(i, len(path)-1)]
    cam.location = Vector((x+4.4, y-5.6, 3.1)); look = Vector((x, y-0.3, 0.7)) - cam.location
    cam.rotation_euler = look.to_track_quat('-Z','Y').to_euler(); cam.keyframe_insert("location", frame=fr); cam.keyframe_insert("rotation_euler", frame=fr)
cells = set()
for x,y in path[::6]:
    for ix in range(int(x)-9, int(x)+10):
        for iy in range(int(y)-9, int(y)+10):
            if (ix+iy) % 2 == 0: cells.add((ix,iy))
me = bpy.data.meshes.new("Ground"); bm = bmesh.new()
for ix,iy in cells:
    r = bmesh.ops.create_grid(bm, x_segments=1, y_segments=1, size=0.5); bmesh.ops.translate(bm, vec=(ix, iy, -0.001), verts=r['verts'])
bm.to_mesh(me); bm.free(); g = bpy.data.objects.new("Ground", me); sc.collection.objects.link(g)
gm = bpy.data.materials.new("GroundTile"); gm.diffuse_color = (0.78,0.8,0.84,1); me.materials.append(gm)
tg = bpy.data.objects.get("Scale_Person_1p8m")
if tg: tg.location = (aim.x, aim.y, 0)
sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.light='STUDIO'; sc.display.shading.color_type='MATERIAL'; sc.display.shading.show_cavity=True; sc.display.shading.show_shadows=True
sc.world = sc.world or bpy.data.worlds.new("W"); sc.render.film_transparent = False
sc.render.resolution_x=960; sc.render.resolution_y=540; sc.render.resolution_percentage=100
bpy.ops.wm.save_as_mainfile(filepath=out_blend)
stills = out_mp4[:-4]
for nm,fr in (("walk",50),("gallop_a",int(6.5*FPS)),("gallop_b",int(6.5*FPS)+5),("death_a",f_die+5),("death_b",f_die+40)):
    sc.frame_set(fr); sc.render.image_settings.file_format='PNG'; sc.render.filepath = f"{stills}_{nm}.png"; bpy.ops.render.render(write_still=True)
try: sc.render.image_settings.media_type = 'VIDEO'
except Exception as ex: print("media_type", ex)
sc.render.image_settings.file_format='FFMPEG'; sc.render.ffmpeg.format='MPEG4'; sc.render.ffmpeg.codec='H264'; sc.render.ffmpeg.constant_rate_factor='MEDIUM'
sc.render.filepath = out_mp4
bpy.ops.render.render(animation=True)
print("RENDERED")
