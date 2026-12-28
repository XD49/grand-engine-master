# blender -b --factory-startup -P render_band.py -- <out> <picture ...>      the v02 stills on the v03 band, and pictures on the paths. Blender, not the game
import os, sys; H3 = os.path.dirname(os.path.abspath(__file__)); P2 = H3+"/../v02"; s = open(P2+"/render_band.py", encoding="utf-8").read(); s, tail = s.split('if __name__ == "__main__":')
for a, b in (('HBAND = os.path.dirname(os.path.abspath(__file__))', 'HBAND = H3'), ('HBAND+"/Lumps_v02.blend"', 'P2+"/Lumps_v02.blend"'), ('else ""; M = Matrix', 'else o["mesh"]; M = Matrix')): assert s.count(a) == 1, a; s = s.replace(a, b)
s = s.replace('LP = {o.name: o for o in b.objects}', 'LP = {o.name: o for o in b.objects}\nwith bpy.data.libraries.load(HBAND+"/PathRocks.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_")]\nLP.update({o.name: o for o in b.objects})')
exec(s); PA = np.load(H3+"/paths.npy"); VIEW["wide"] = ((95, 300, 0), (225, 100, 112), 74, (118, 283, .5)); VIEW["path"] = ((250, 205, 0), (250, 100, 108), 62, (244, 193, .4))
def foot(i, f, up=0.): L = PA[PA[:, 2] == i]; k = int(len(L)*f); return L[k, 0], L[k, 1]
if __name__ == "__main__":
    for q in list(ABAND):
        if q.startswith("walk"):                                         # walk<path><tenths of the way>: over his shoulder on the path
            i, f = int(q[4]), int(q[5:])/10; R(1600, 900); stand(); x, y = foot(i, f); u, v = foot(i, f+.09); a, b = foot(i, f-.055); shot(q, (a, b, 0), (u, v, gh(u, v)+1.2), 70, "game", (x, y, math.atan2(v-y, u-x)-math.pi/2), 2.1); ABAND.remove(q)
    if "marked" in ABAND:                                                # both paths as orange dots, seen from above and from the valley
        R(1600, 900); ABAND.remove("marked")
        for q, v, rad in (("marked_above", "above", .7), ("marked_valley", "far300", .55)):
            stand(); m = glow((1, .35, .02))
            for p in PA[::5]: bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=rad, location=(p[0], p[1], gh(p[0], p[1])+.6)); o = bpy.context.object; o.data.materials.append(m); OBJ.append(o)
            e, t, f, me = VIEW[v]; shot(q, e, t, f, "clear", me, 0 if v == "above" else 1.7)
    exec('if 1:'+tail.replace('LD+"patch_height.npy"', 'LD+"patch_height.npy"'))
