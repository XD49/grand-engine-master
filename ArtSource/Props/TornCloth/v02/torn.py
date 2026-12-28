# ART-CLOTH-2: ../v01 with fewer triangles: rows only where a tear starts (spec's J), and each strip's mesh stops where its picture stops.
# The torn cloth's mesh. A sheet that is cut along the painted tears; each strip between two tears hangs, turns and curls on its own. Two sided: the back lies 5 mm behind the front, so each side can be shaded smooth.
import sys, os, math, random, numpy as np; HT = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HT]; from spec import CLOTH, SHEETS; from mathutils import Vector as V, Matrix
def alpha(k, _c={}):
    """the cloth's holes, read from its picture"""
    import bpy, numpy as np; c = CLOTH[k]
    if c["sheet"] not in _c: i = bpy.data.images.load(f"{HT}/tex/{c['sheet']}.png"); w, h = i.size; a = np.empty(w*h*4, np.float32); i.pixels.foreach_get(a); _c[c["sheet"]] = a.reshape(h, w, 4)[::-1, :, 3] > .5; bpy.data.images.remove(i)
    x, y = c["at"]; w, h = c["px"]; return _c[c["sheet"]][y:y+h, x:x+w]
TIP = {}                                                             # where each strip ends, for ropes tied to it
def sheet(k, pos, out, blow=.5, curl=.18, seed=1, step=(1, 1), solid=False):
    """pos(u, v) -> point; u 0..1 along the top, v 0..1 down. out = the way the wind pushes the strips. -> (points, faces, uvs) of one side, merged. step = (1, 1) near file, anything else the far file (step[0] columns, spec's Jf rows). solid = the uncut sheet, no holes, for the wind"""
    c = CLOTH[k]; N, M = c["N"], c["M"]; r = random.Random(seed); A = alpha(k); w, h = c["px"]; x0, y0 = c["at"]; W, H = SHEETS[c["sheet"]]; cut = [0]+sorted(c["slits"])+[N]; out = V(out); v, F, U, ix = [], [], [], {}
    J = list(range(0, M, step[1]))+[M] if solid else c["J" if step == (1, 1) else "Jf"]; S = [(r.uniform(.35, 1.)*blow, r.uniform(-.22, .22)*blow, r.uniform(-1.0, 1.0), r.uniform(.5, 1.)*curl) for _ in cut]
    for s, (a, b) in enumerate(zip(cut, cut[1:])):
        ja = c["slits"][a][0] if a in c["slits"] else (0 if "l" not in c["hem"] and s == 0 else 99); jb = c["slits"][b][0] if b in c["slits"] else (0 if "r" not in c["hem"] and b == N else 99); fw, sd, tw, cu = S[s]
        def P(i, j):
            p = V(pos(i/N, j/M))
            if solid: return p
            t = (i-a)/(b-a); d = (max(0, j-ja)*(1-t)+max(0, j-jb)*t)/M          # how far this point is below the tears beside it
            if not d: return p
            m = V(pos((a+b)/2/N, j/M)); q = p-m; e = V(pos(min(1, (a+b)/2/N+.02), j/M))-V(pos(max(0, (a+b)/2/N-.02), j/M)); e.normalize(); an = tw*d*1.5; L = q.dot(e); q = q+(e*(math.cos(an)*(1-.25*d))-e+out*math.sin(an))*L          # it turns on itself and rolls in a little
            e_ = c["ends"][s]; z = max(0, j/M-e_+.30)
            return m+q+out*(fw*d**1.3+cu*(z*3)**2*.35*(1 if tw > 0 else -.6))+e*sd*d+V((0, 0, .10*blow*d*d))
        TIP[k, s] = P((a+b)/2, min(1, c["ends"][s])*M*.93)
        rows = np.nonzero(A[:, int(a*w/N):int(b*w/N)].any(1))[0]; e1 = M if solid or not len(rows) else min(M, (rows[-1]+2)/h*M); JJ = [q for q in J if q < e1-.35]+[e1]          # this strip ends here
        for i in range(a, b, step[0]):
            i1 = min(b, i+step[0])
            for j, j1 in zip(JJ, JJ[1:]):
                if not solid and not A[int(j*h/M):int(math.ceil(j1*h/M)), int(i*w/N):int(i1*w/N)].any(): continue
                q = [(i, j1), (i1, j1), (i1, j), (i, j)]; f = []
                for n in q:
                    p = P(*n); key = tuple(round(z, 4) for z in p)
                    if key not in ix: ix[key] = len(v); v.append(p)
                    f.append(ix[key])
                uv = [((x0+min(max(n[0]/N*w, .5), w-.5))/W, 1-(y0+min(max(n[1]/M*h, .5), h-.5))/H) for n in q]
                for t in ((0, 1, 3), (1, 2, 3)) if (i+JJ.index(j)) % 2 else ((0, 1, 2), (0, 2, 3)): F.append([f[z] for z in t]); U.append([uv[z] for z in t])
    return v, F, U
def cloth_obj(parts, name, mats, link):
    """parts = [(sheet(...), slot), ...] -> one mesh, both sides, smooth. mats = {picture's name: material}"""
    import bpy, numpy as np; v, F, UV, mi, nn = [], [], [], [], []; use = []
    for (p, f, u), m in parts:
        n = [V((0, 0, 0)) for _ in p]
        for q in f:
            c = (p[q[1]]-p[q[0]]).cross(p[q[2]]-p[q[0]])
            for i in q: n[i] += c
        n = [a.normalized() if a.length else V((0, 0, 1)) for a in n]; m not in use and use.append(m)
        for sg in (1, -1):
            o = len(v); v += [a+b*.0025*sg for a, b in zip(p, n)]; nn += [b*sg for b in n]; F += [[i+o for i in (q if sg > 0 else q[::-1])] for q in f]; UV += [x if sg > 0 else x[::-1] for x in u]; mi += [use.index(m)]*len(f)
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], F); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro"); [me.materials.append(mats[m]) for m in use]
    for p, u, m in zip(me.polygons, UV, mi):
        p.use_smooth = True; p.material_index = m
        for l, x in zip(p.loop_indices, u): a.data[l].uv = x; co = me.vertices[me.loops[l].vertex_index].co; b.data[l].uv = ((co.x+co.y*.7+3.3)/7.3, co.z/7.3)
    me.normals_split_custom_set_from_vertices(nn); o = bpy.data.objects.new(name, me); link(o); return o
def material(sheet, base):
    """for the test pictures: base = a cloth material that already has the game's fog; the holes are cut hard at half, as the game's cutout does"""
    import bpy; m = base.copy(); q = m.node_tree; b = q.nodes["Principled BSDF"]; i = next(n for n in q.nodes if n.type == "TEX_IMAGE" and any(l.to_node == b for l in n.outputs[0].links)); i.image = bpy.data.images.load(f"{HT}/tex/{sheet}.png"); i.interpolation = "Linear"; o = next(n for n in q.nodes if n.type == "OUTPUT_MATERIAL" and n.is_active_output); s = o.inputs[0].links[0].from_socket
    g = q.nodes.new("ShaderNodeMath"); g.operation = "GREATER_THAN"; g.inputs[1].default_value = .5; q.links.new(i.outputs[1], g.inputs[0]); t = q.nodes.new("ShaderNodeBsdfTransparent"); x = q.nodes.new("ShaderNodeMixShader"); q.links.new(g.outputs[0], x.inputs[0]); q.links.new(t.outputs[0], x.inputs[1]); q.links.new(s, x.inputs[2]); q.links.new(x.outputs[0], o.inputs[0]); m.use_backface_culling = True; m.name = sheet; return m
