# blender -b --factory-startup -P slope_scene.py -- <out dir> <poured|bolted> [save]: the same small building on flat ground, on 15 degrees on posts, on 30 degrees in steps
import os, sys; K_ = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; S2 = K_+"/../v02/scene.py"; src = open(S2, encoding="utf8").read(); cut = src.index("V_ = {")
exec(compile(src[:cut].replace("os.path.abspath(__file__)", "S2"), "scene.py", "exec")); sys.path.insert(0, K_); import posts as ps
from bpy_extras.object_utils import world_to_camera_view as wv
side = WANT; clear(); bk.Mesh = ps.Posted; GAP = 25; J = []; soil = flat("earth", (.16, .15, .145)); wob = lambda x, y: .5+.25*math.sin(x*.9+1.3*math.sin(y*.7))+.25*math.cos(y*.8+1.1*math.sin(x*.6))
for n, (deg, way) in enumerate(ps.WAYS):
    G, L = ps.small(side, deg, way); h = (lambda x, deg=deg, way=way: ps.hill(x, deg) if way != "flat" else 0.); ps.Posted.earth = staticmethod(lambda k, G=G, h=h: k not in G and k[2]+.6 < h(k[0]+.5)); at = (n*GAP, 0, 0); show(G, at, snow=.5, name=f"{side} {way}")
    X0, X1, Y0, Y1 = -7, 16, -5, 11; base = h(X0)-1.6; S_ = 2; vs, F, mi, idx = [], [], [], {}
    top = {}                                                             # a floor level lies on the snow, never under it
    def v(x, y, z):
        k = (round(x, 3), round(y, 3), round(z, 3))
        if k not in idx: idx[k] = len(vs); vs.append((x+at[0], y, z))
        return idx[k]
    def g(x, y): i = 0 <= x <= ps.W_ and 0 <= y <= ps.D_; return h(x)+(-.04 if i else .14*wob(x+n*7, y))
    for i in range((X1-X0)*S_):
        for j in range((Y1-Y0)*S_):
            x, y = X0+i/S_, Y0+j/S_; c = (int((x+.25)//1), int((y+.25)//1)); q = (x, x+1/S_)
            if way == "flat" and (*c, -1) in G: continue
            F.append(tuple(v(a, b, g(a, b)) for a, b in ((q[0], y), (q[1], y), (q[1], y+1/S_), (q[0], y+1/S_)))); mi.append(0)
    for i in range((X1-X0)*S_): a, b = X0+i/S_, X0+(i+1)/S_; F.append((v(a, Y0, base), v(b, Y0, base), v(b, Y0, g(b, Y0)), v(a, Y0, g(a, Y0)))); mi.append(1)
    for j in range((Y1-Y0)*S_): a, b = Y0+j/S_, Y0+(j+1)/S_; F.append((v(X0, b, base), v(X0, a, base), v(X0, a, g(X0, a)), v(X0, b, g(X0, b)))); mi.append(1)
    mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"], soil], mi, smooth=False, name=f"ground {way}")
    o = body(at[0]-4.6, -2.2, 0); o.location = (at[0]-4.6, -2.2, h(-4.6)+.05); J.append((way, at[0]+4.5, h(X0)))
    side == "poured" and lamp((at[0]+5.5, 3.5, L[5]+2.6), WARM, 90)
c = V((GAP+4.5, 3, .6)); d = V((-.50, -1, .42)).normalized(); look(tuple(c+d*160), tuple(c), 30); cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = 74; cam.data.clip_end = 900; cam.data.shift_x = 0
sc.render.resolution_percentage = 100; sc.render.resolution_x, sc.render.resolution_y = 2400, 860; sc.eevee.shadow_pool_size = "1024"; light("day", 0); [setattr(q.inputs[1], "default_value", -.0004) for q, _ in FOG]; sl.energy = 2.2
bpy.context.view_layer.update(); f = f"{OUT_}/slope_{side}.png"; shoot(f); json.dump([(w, *(lambda q: (q.x, 1-q.y))(wv(sc, cam, V((x, -5, z))))) for w, x, z in J], open(f[:-4]+".json", "w"))
if "save" in sys.argv: bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=f"{K_}/Slope_{side}_v01.blend", relative_remap=True, copy=True)
