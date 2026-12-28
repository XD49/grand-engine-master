# Seen faces only: the backs inside the hill carry about 1 px/m on purpose, so faces under 8 px/m are left out.
# texture pixels per metre and triangles per square metre of every piece. blender -b --factory-startup -P dens8.py -- <kit blend>
import bpy, sys, numpy as np
with bpy.data.libraries.load(sys.argv[-1]) as (s, d): d.objects = list(s.objects)
T = [0, 0]
for o in sorted(d.objects, key=lambda o: o.name):
    m = o.data; m.calc_loop_triangles()
    if o.name.startswith("COL_"): T[1] += len(m.loop_triangles); continue
    T[0] += len(m.loop_triangles); u = m.uv_layers[0].data; q = []; A = n = 0; snow = "Snow" in o.name
    for t in m.loop_triangles:
        a, b, c = (u[i].uv for i in t.loops); s = abs((b-a).cross(c-a))/2; k = (s/max(t.area, 1e-9))**.5*2048
        if snow or k >= 8: A += t.area; n += 1
        if t.area > 1e-4 and (k >= 8 or snow): q.append(((s/t.area)**.5*2048, t.area))
    q = np.array(q); i = np.argsort(q[:, 0]); w = np.cumsum(q[i, 1])/q[:, 1].sum(); g = lambda p: q[i, 0][np.searchsorted(w, p)]
    print("DENS %-28s %5d tris | %6.1f m2 seen | %4.1f tris/m2 | px/m middle %.0f, lowest tenth %.0f, highest tenth %.0f" % (o.name, len(m.loop_triangles), A, n/A, g(.5), g(.1), g(.9)))
print("SUM drawn", T[0], "solid", T[1])
