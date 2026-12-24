# blender -b --factory-startup -P render_plane.py -- <out folder> [A B C] [only:side,top,three,rear,parts]     concept stills, Blender, not the game
import sys, os, math; HP = os.path.dirname(os.path.abspath(__file__)); PR = HP+"/../../../Props"; AP = sys.argv[sys.argv.index("--")+1:]; os.makedirs(AP[0], exist_ok=True); sys.path[:0] = [HP, PR+"/CrashMast/v02"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[AP[0]]
from render_mast2 import *; import plane, rig; ST = [rig.mat(n) for n in ('PlateGrid_Dry', 'TrimSteel_Dry')]; from mathutils import Matrix
KS = [a for a in AP[1:] if a in plane.ALL] or list("ABC"); ONLY = next((a[5:].split(",") for a in AP if a.startswith("only:")), None); on = lambda k: ONLY is None or k in ONLY; OUT = AP[0]
def tint(m, c, rough=None):
    """the same steel picture, washed with a colour"""
    m = m.copy(); t = m.node_tree; b = next(n for n in t.nodes if n.type == "BSDF_PRINCIPLED"); l = next((l for l in t.links if l.to_socket == b.inputs["Base Color"]), None); x = t.nodes.new("ShaderNodeMix"); x.data_type = "RGBA"; x.blend_type = "MULTIPLY"; x.inputs[0].default_value = 1; x.inputs[7].default_value = (*c, 1)
    if l: t.links.new(l.from_socket, x.inputs[6])
    N, K = t.nodes.new, t.links.new; g = N("ShaderNodeNewGeometry"); z = N("ShaderNodeSeparateXYZ"); K(g.outputs["True Normal"], z.inputs[0]); o = N("ShaderNodeTexCoord"); n = N("ShaderNodeTexNoise"); n.inputs["Scale"].default_value = .55; n.inputs["Detail"].default_value = 6; n.inputs["Roughness"].default_value = .62; K(o.outputs["Object"], n.inputs["Vector"])
    a = N("ShaderNodeMath"); a.operation = "MULTIPLY_ADD"; a.inputs[1].default_value = .55; K(z.outputs[2], a.inputs[0]); K(n.outputs[0], a.inputs[2]); e = N("ShaderNodeMapRange"); e.inputs[1].default_value, e.inputs[2].default_value = .985, 1.06; K(a.outputs[0], e.inputs[0])          # packed snow in big patches on what looks up
    s = N("ShaderNodeMix"); s.data_type = "RGBA"; K(e.outputs[0], s.inputs[0]); K(x.outputs[2], s.inputs[6]); s.inputs[7].default_value = (.50, .55, .62, 1); K(s.outputs[2], b.inputs["Base Color"])
    for q, v in (("Metallic", 0.), ("Roughness", .95)):
        l = next((l for l in t.links if l.to_socket == b.inputs[q]), None)
        if l: s = N("ShaderNodeMix"); K(e.outputs[0], s.inputs[0]); K(l.from_socket, s.inputs[2]); s.inputs[3].default_value = v; K(s.outputs[0], b.inputs[q])
    return m
def plain(name, c, r, e=0, m=0.):
    q = bpy.data.materials.new(name); q.use_nodes = True; b = q.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = m
    if e: b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = e
    return q
M = [tint(ST[0], (.88, .92, 1.0)), tint(ST[1], (.8, .83, .9)), plain("glass", (.012, .016, .02), .4), tint(ST[1], (1.35, .95, .75)), tint(ST[1], (3.2, 3.0, 2.75)), plain("dark", (.012, .012, .013), .8), plain("lamp", (1, .36, .07), .5, 2.5)]
def put(s, T=Matrix()):
    me = bpy.data.meshes.new("p"); me.from_pydata(s.v, [], s.F); [me.materials.append(m) for m in M]; u = me.uv_layers.new(name="tile"); me.uv_layers.new(name="UVMap")
    for lay in me.uv_layers: lay.data.foreach_set("uv", [c for f in s.uv for p in f for c in p])
    me.polygons.foreach_set("material_index", s.mi); o = bpy.data.objects.new("p", me); sc.collection.objects.link(o); o.matrix_world = T; OBJ.append(o); return o
def floor_(z=0.):
    me = bpy.data.meshes.new("fl"); n = 60; me.from_pydata([((i-n/2)*8, (j-n/2)*8, z+.12*math.sin(i*.9+j*.4)*(abs(i-n/2)+abs(j-n/2) > 9)-.02) for i in range(n+1) for j in range(n+1)], [], [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("fl", me); sc.collection.objects.link(o); OBJ.append(o)
def ortho(c, t, w): cam.data.type = "ORTHO"; cam.data.ortho_scale = w; aim(c, t, 50); cam.data.type = "ORTHO"; cam.data.ortho_scale = w
def persp(c, t, f): cam.data.type = "PERSP"; aim(c, t, f)
def bounds(P): v = [p for s in P.values() for p in s.v]; return [(min(p[i] for p in v), max(p[i] for p in v)) for i in range(3)]
TODAY = {}
def frame(x, y, z, yaw=0, pitch=0, roll=0): return Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(yaw), 4, "Z") @ Matrix.Rotation(math.radians(pitch), 4, "Y") @ Matrix.Rotation(math.radians(roll), 4, "X")
def bring(f, keep, T, m=None):
    """one of today's models, laid beside the new aircraft"""
    bpy.ops.import_scene.fbx(filepath=f); L = list(bpy.context.selected_objects); bpy.context.view_layer.update()
    for o in L:
        mw = o.matrix_world.copy()
        if o.type == "MESH" and keep(o.name):
            o.parent = None; o.matrix_world = T @ mw; OBJ.append(o); o.data.materials.clear() if m else 0; [o.data.materials.append(q) for q in (m or [])]
        else: o.hide_render = True; OBJ.append(o)
if __name__ == "__main__":
    cam.data.clip_end = 2000
    for k in KS if ONLY != ["map"] else ():
        P, up = plane.ALL[k](); B = bounds(P); L, W, H = [b-a for a, b in B]; print("SIZE", k, "long %.1f wide %.1f high %.1f" % (L, W, H), "tris", sum(len(f)-2 for s in P.values() for f in s.F)); cx = (B[0][0]+B[0][1])/2; T = Matrix.Translation((-cx, 0, up))
        clear(); floor_(); [put(s, T) for s in P.values()]; b = body(-L/2-1.6, -3.4, 1.2); b.location.z = 0; air("clear"); fogsync(); Z = H/2-.4; S = 21; sun.data.energy = 2.3; sc.view_settings.exposure = -.75; sun.rotation_euler = (math.radians(52), 0, math.radians(-58))
        if on("side"): R(1920, 760); ortho((0, -120, Z+1), (0, 0, Z+1), S); shoot(f"{OUT}/{k}_side.png")
        if on("three"): R(1920, 1080); persp((-L*.72, -L*.56, 3.6), (-.5, -1.2, 4.0), 53) if k != 'B' else persp((-25, -17, 3.4), (0, -2.2, 5.0), 54); shoot(f"{OUT}/{k}_three.png")
        if on("rear"): R(1920, 1080); persp((L*.78, -L*.60, 9.5), (1, 0, 3.2), 48); shoot(f"{OUT}/{k}_rear.png")
        if on("top"): R(1920, 1760); ortho((0, .001, 150), (0, 0, 0), 48); shoot(f"{OUT}/{k}_top.png")
        if on("apart"):
            clear(); floor_(-1.5); A = plane.APART[k]; [put(s, Matrix.Translation(V(A[n])) @ T) for n, s in P.items() if n != "gear"]; b = body(-L/2-3, -9, 1.2); b.location.z = -1.5; air("clear"); fogsync(); sun.data.energy = 2.3; R(1500, 1173); persp((-L*.62, -L*.90, L*.50), (.5, .5, 1.5), 60); shoot(f"{OUT}/{k}_apart.png")
    if on("map"):
        MA = [M[0], M[1], MATS["snow"], M[1]]; grey = [plain("today", (.30, .30, .31), .8)]; CS = HP+"/../../../Levels/CrashSite/v03_drifts/CrashSite_v03.fbx"; Q180 = Matrix.Rotation(math.pi, 4, "Z")
        P, up = plane.hauler(); T = Matrix.Translation((-18.3, 0, 0))
        def go(): air("clear"); fogsync(); sun.data.energy = 2.3; sc.view_settings.exposure = -.75; sun.rotation_euler = (math.radians(52), 0, math.radians(-58))
        import plane as pl
        # 1: the three hulls of the crash field (grey box) set back in line, under the new aircraft
        clear(); floor_(-40); [put(P[n], Matrix.Translation((0, 0, 9)) @ T) for n in P if n not in ("gear",)]
        mid = math.degrees(math.atan2(.57, .82))
        for nm, F, X in (("Tail", frame(16.5, -33.0, .05, yaw=-95., roll=6.), Matrix.Translation((25.6, 0, 0))), ("Mid", frame(8.5, -.5, -.15, yaw=mid, roll=-4.), Matrix.Translation((25.6, 0, 0)) @ Q180), ("Nose", frame(22., 30., 0., yaw=80., pitch=3., roll=5.), Matrix.Translation((10.6, 0, 0)) @ Q180)):
            bring(CS, lambda n, nm=nm: n.startswith("HULL_"+nm) or (nm == "Mid" and n.startswith(("WING_Stub", "ENG_Stub"))), T @ X @ F.inverted(), grey)
        b = body(-20.5, -4, 1.2); b.location.z = 0; b = body(-20.5, -4, 1.2); b.location.z = 9; go(); R(1920, 1150); ortho((0, -120, 9), (0, 0, 9), 24.5); shoot(f"{OUT}/map_field.png")
        # 2: the small wreck beside the tail of a sister ship
        clear(); floor_(-.35); bring(PR+"/SmallWreck/v04/fbx/Small_Wreck_T4.fbx", lambda n: n == "Small_Wreck_T4", Matrix.Translation((-14, 0, 0)) @ Matrix.Rotation(math.radians(-90), 4, "Z"), MA)
        [put(P[n], Matrix.Translation((-24.5, 0, -.35))) for n in ("tail", "fin", "stabL", "stabR")]; b = body(-2.0, -4, 1.2); b.location.z = -.35; go(); R(1920, 860); ortho((-1, -120, 4.2), (-1, 0, 4.2), 13); shoot(f"{OUT}/map_tail.png"); persp((-3, -21, 5.5), (-1, 0, 3.6), 70); shoot(f"{OUT}/map_tail3.png")
        # 3: the torn wing beside the end of the new wing, set upright in the snow
        clear(); floor_(); bring(PR+"/SmallSigns/v01/fbx/Sign_Wing.fbx", lambda n: n == "Sign_Wing", Matrix.Translation((-3.2, 0, 0)), MA)
        put(P["outR"], Matrix.Translation((2.0, .4, 3.7)) @ Matrix.Rotation(math.radians(-90+8), 4, "X") @ Matrix.Translation((-17, 22, -5.1))); b = body(-.4, -.8, 1.2); b.location.z = 0; go(); R(1920, 1080); persp((-.4, -11, 2.0), (-.4, 0, 2.0), 50); shoot(f"{OUT}/map_wing.png")
        # 4: what has to go through the door: the crate, the pilot's seat, and a man
        clear(); floor_(); [put(P[n], Matrix.Translation((-9.2, 0, up))) for n in P]; bring(PR+"/Pickups/SupplyCrate/v02_closed/SupplyCrateA_v02.fbx", lambda n: n == "SupplyCrateA", Matrix.Translation((2.3, -3.9, 0)) @ Matrix.Rotation(math.radians(70), 4, "Z"), [M[3]]); bring(PR+"/CrashPilot/v01/fbx/CF_PlaneSeat.fbx", lambda n: n == "CF_PlaneSeat", Matrix.Translation((-2.4, -4.4, .22)), [M[1]])
        b = body(.9, -3.6, 1.2); b.location.z = 0; go(); R(1920, 1080); persp((-1.5, -12.5, 2.2), (0, -2, 2.4), 60); shoot(f"{OUT}/map_door.png")
