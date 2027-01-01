# BASE-BODY-1 textured under-suit (Art, 2 Jan 2027): photo-sourced 1024 texture baked onto the real v03 zoned mesh.
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python bb1_tex.py -- <out_dir> <take> <view> [tex_dir] [src_dir]
#   take: knit | quilt | cable          view: bake | frontback | shoulder | poses
# Method (same as TREE-LOOK-2 and the hull): real photos (CC0 fabrics and ash/soil, Rocketbox MIT skin and face) are projected
# in rest space (tri-planar, no mirroring; cloth grain runs along each limb), masked into suit / holes / scorch / dirt / skin,
# and baked (Cycles, the one allowed exception) into ONE 1024 atlas on a fresh non-mirrored UV layout; the stills then show
# only that atlas with nearest filtering, as the game draws it. Skeleton untouched; bones are only posed.
import bpy, os, sys, math
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import importlib, bb1_lib as L; importlib.reload(L)

args = sys.argv[sys.argv.index("--") + 1:]
OUT = args[0]; TAKE = args[1]; VIEW = args[2]
TEX = args[3] if len(args) > 3 else "D:/Game Dev/art-out/base-body-1/tex"
SRC = args[4] if len(args) > 4 else "D:/Game Dev/art-out/base-body-1/src"
TREE_SRC = "D:/Game Dev/art-out/tree-look-2/src/ph"
os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; vl = bpy.context.view_layer

TONE = (0.55, 0.36, 0.27)
BAND = (0.085, 0.020, 0.007)
TAKES = {
    # suit colour, main fabric photo + tile size (m), contrast
    "knit":  dict(col=(0.020, 0.022, 0.024), fab=f"{SRC}/acg/Fabric085/Fabric085_1K-JPG_Color.jpg", tile=0.26, con=1.5,
                  mot=f"{SRC}/ph/denmin_fabric_02_Diffuse.jpg", mtile=0.55, mcon=0.9),
    "quilt": dict(col=(0.034, 0.031, 0.022), fab=f"{SRC}/acg/Fabric049/Fabric049_1K-JPG_Color.jpg", tile=0.30, con=1.4,
                  mot=f"{SRC}/ph/denmin_fabric_02_Diffuse.jpg", mtile=0.55, mcon=0.7, hole=0.77, burn=0.64),
    "cable": dict(col=(0.024, 0.025, 0.022), fab=f"{SRC}/ph/scuba_suede_Diffuse.jpg", tile=0.25, con=1.6,
                  mot=f"{SRC}/ph/denmin_fabric_02_Diffuse.jpg", mtile=0.55, mcon=0.8, hole=0.74, burn=0.625),
}
T = TAKES[TAKE]
PHOTO = os.path.join(os.path.dirname(bpy.data.filepath), "..", "..", "..", "_PhotoSource", "ambientCG")   # ArtSource/_PhotoSource/ambientCG

# ------------------------------------------------------------------ mesh prep
arm, body = L.base_objects()
zones = list(body.values())

def rest_pose():
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    vl.update()

def shade_as_cloth(o):
    """drop the flat custom normals and shade the cloth smooth. Hard edges stay only where the suit has a reason:
    the fold round the flat top of each shoulder (the yoke panel's edge) and the zone cuts (separate objects = seams)."""
    import bmesh
    me = o.data
    if "custom_normal" in me.attributes:
        me.attributes.remove(me.attributes["custom_normal"])
    bm = bmesh.new(); bm.from_mesh(me); bm.normal_update()
    for f in bm.faces: f.smooth = True
    nsharp = 0
    for e in bm.edges:
        e.smooth = True
        if o.name == "Body_Torso" and len(e.link_faces) == 2:
            a, b = e.link_faces
            c = (e.verts[0].co + e.verts[1].co) / 2
            top = [f.normal.y > 0.55 for f in (a, b)]
            if top[0] != top[1] and c.y > 1.42 and abs(c.x) > 0.04:
                e.smooth = False; nsharp += 1
    bm.to_mesh(me); bm.free(); me.update()
    return nsharp

def unwrap(objs, big=None):
    """one shared non-mirrored UV layout for all zones (left and right get their own islands)."""
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.select_set(True)
    vl.objects.active = objs[0]
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(62), island_margin=0.02, area_weight=0.0, scale_to_bounds=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    for o in objs:     # more texels for the face and hands
        k = (big or {}).get(o.name, 1.0)
        if k != 1.0:
            for d in o.data.uv_layers.active.data: d.uv = d.uv * k
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.pack_islands(rotate=True, margin=0.006)
    bpy.ops.object.mode_set(mode="OBJECT")

# ------------------------------------------------------------------ photo sampling
def load(path, closest=False):
    im = bpy.data.images.load(path, check_existing=True)
    return im

def mean_lum(im):
    a = np.empty(len(im.pixels), np.float32); im.pixels.foreach_get(a)
    a = a.reshape(-1, 4)[:, :3]
    if im.colorspace_settings.name.lower().startswith("srgb"):     # pixels[] are display values; the shader sees linear
        a = np.where(a <= 0.04045, a / 12.92, ((a + 0.055) / 1.055) ** 2.4)
    return float((a @ np.array([0.2126, 0.7152, 0.0722])).mean())

class Tex:
    """tri-planar photo sampling in rest space. Body: grain runs up (y); arms (|x| > 0.19 above 1.28 m): grain runs along x."""
    def __init__(self, g):
        self.g = g
        gn = g.n.new("ShaderNodeNewGeometry"); vt = g.n.new("ShaderNodeVectorTransform")      # smooth shading normal, object space
        vt.vector_type = "NORMAL"; vt.convert_from = "WORLD"; vt.convert_to = "OBJECT"; g.l.new(gn.outputs["Normal"], vt.inputs[0])
        sn = g.n.new("ShaderNodeSeparateXYZ"); g.l.new(vt.outputs[0], sn.inputs[0])
        w = []
        for i in range(3):
            a = g.ab(sn.outputs[i]); a = g.mul(g.mul(a, a), g.mul(a, a)); w.append(a)
        self.wx, self.wy, self.wz = w
        self.nx, self.ny, self.nz_obj = sn.outputs[0], sn.outputs[1], sn.outputs[2]
        self.arm = g.mul(g.ramp(g.ab(g.x), 0.186, 0.196), g.ramp(g.y, 1.28, 1.30))
    def _img(self, im, u, v, tile, off):
        g = self.g
        cx = g.n.new("ShaderNodeCombineXYZ")
        g._in(cx.inputs[0], g.add(g.mul(u, 1.0 / tile), off[0])); g._in(cx.inputs[1], g.add(g.mul(v, 1.0 / tile), off[1]))
        t = g.n.new("ShaderNodeTexImage"); t.image = im; t.interpolation = "Linear"; t.extension = "REPEAT"
        g.l.new(cx.outputs[0], t.inputs[0]); return t.outputs["Color"]
    def _tri(self, cols, ws):
        g = self.g
        (a, b, c), (wa, wb, wc) = cols, ws
        ab = g.mixc(g.m("DIVIDE", wb, g.add(g.add(wa, wb), 1e-5)), a, b)
        return g.mixc(g.m("DIVIDE", wc, g.add(g.add(g.add(wa, wb), wc), 1e-5)), ab, c)
    def sample(self, im, tile, seed=0.0):
        g = self.g; x, y, z = g.x, g.y, g.z
        o = [(seed * 0.37, seed * 0.61)] * 3 + [(seed * 0.37 + 0.29, seed * 0.61 + 0.17)] * 3
        body = self._tri([self._img(im, x, y, tile, o[0]), self._img(im, z, y, tile, o[1]), self._img(im, x, z, tile, o[2])],
                         [self.wz, self.wx, self.wy])
        armc = self._tri([self._img(im, y, x, tile, o[3]), self._img(im, z, x, tile, o[4]), self._img(im, y, z, tile, o[5])],
                         [self.wz, self.wy, self.wx])
        return g.mixc(self.arm, body, armc)

def tint(g, col, rgb, mean, con=1.0):
    """keep the photo's light/dark detail, give it our colour: rgb * (1 + (lum/mean - 1) * con)."""
    bw = g.n.new("ShaderNodeRGBToBW"); g.l.new(col, bw.inputs[0])
    k = g.add(g.mul(g.sub(g.m("DIVIDE", bw.outputs[0], mean), 1.0), con), 1.0)
    vm = g.n.new("ShaderNodeVectorMath"); vm.operation = "SCALE"; vm.inputs[0].default_value = rgb
    g._in(vm.inputs[3], g.mx(k, 0.05))
    return vm.outputs[0]

def vmul(g, col, rgb):
    vm = g.n.new("ShaderNodeVectorMath"); vm.operation = "MULTIPLY"; g.l.new(col, vm.inputs[0]); vm.inputs[1].default_value = rgb
    return vm.outputs[0]

# ------------------------------------------------------------------ the suit texture (bake shader)
def rect(g, cx, cy, hw, hh, soft=0.003, ux=None):
    u = g.x if ux is None else ux
    return g.mul(g.band(u, cx - hw, cx + hw, soft), g.band(g.y, cy - hh, cy + hh, soft))

def take_details(g, tx, c, take):
    """what makes each take its own suit, drawn before the crash damage so burns and soot go over it."""
    x, y, z = g.x, g.y, g.z; ax = g.ab(x)
    front = g.ramp(z, 0.0, 0.03); back = g.inv(g.ramp(z, -0.03, 0.0))
    if take == "quilt":
        # hand-sewn sacking patches over old tears: thigh, chest, belly-back, both elbows; dark stitched rims
        hes = load(f"{SRC}/ph/hessian_230_Diffuse.jpg"); mh = mean_lum(hes)
        spots = [(-0.10, 0.64, 0.050, 0.070, front), (0.10, 1.20, 0.048, 0.040, front), (0.07, 1.04, 0.060, 0.045, back),
                 (0.11, 0.40, 0.040, 0.055, back)]
        arms = [(0.44, 1.41, 0.045, 0.06), (-0.40, 1.41, 0.040, 0.06)]
        pm = None; rimm = None
        for cx, cy, hw, hh, side in spots:
            a = g.mul(rect(g, cx, cy, hw, hh), side); r = g.mul(g.sub(a, g.mul(rect(g, cx, cy, hw - 0.006, hh - 0.006), side)), 1.0)
            pm = a if pm is None else g.mx(pm, a); rimm = r if rimm is None else g.mx(rimm, r)
        for cx, cy, hw, hh in arms:   # arms lie along x in rest: wrap all round the sleeve
            a = g.mul(g.band(x, cx - hw, cx + hw, 0.003), tx.arm); r = g.sub(a, g.mul(g.band(x, cx - hw + 0.007, cx + hw - 0.007, 0.003), tx.arm))
            pm = g.mx(pm, a); rimm = g.mx(rimm, r)
        pc = tint(g, tx.sample(hes, 0.22, 17.0), (0.085, 0.068, 0.045), mh, 1.5)
        c = g.mixc(pm, c, pc)
        c = g.mixc(g.mul(g.mul(rimm, g.ramp(g.noise(300, 0), 0.45, 0.55)), 0.9), c, (0.012, 0.010, 0.008))
        # laced front: a slit down the chest with a leather thong crossing it
        lea = load(f"{PHOTO}/Leather037/Leather037_1K-JPG_Color.jpg"); ml = mean_lum(lea)
        run = g.mul(g.mul(g.band(y, 1.12, 1.49, 0.004), front), g.inv(g.ramp(ax, 0.040, 0.046)))
        slit = g.mul(run, g.inv(g.ramp(ax, 0.004, 0.007)))
        tri = g.mul(g.ab(g.sub(g.m("FRACT", g.mul(y, 26.0)), 0.5)), 2.0)
        lace = g.mul(run, g.inv(g.ramp(g.ab(g.sub(ax, g.mul(tri, 0.030))), 0.0025, 0.0045)))
        eye = g.mul(run, g.mul(g.ramp(tri, 0.86, 0.92), g.band(ax, 0.026, 0.036, 0.002)))
        c = g.mixc(slit, c, (0.004, 0.004, 0.004))
        c = g.mixc(eye, c, (0.10, 0.09, 0.07))
        c = g.mixc(lace, c, tint(g, tx.sample(lea, 0.12, 19.0), (0.060, 0.036, 0.018), ml, 1.2))
    elif take == "cable":
        # rubber cable runs: down each sleeve's back, across the shoulders, down the spine; two on the front
        # from the chest heater socket to the hip tool sockets. Sockets = steel plates with a dark port.
        met = load(f"{PHOTO}/Metal032/Metal032_1K-JPG_Color.jpg"); mm = mean_lum(met)
        lea = load(f"{PHOTO}/Leather037/Leather037_1K-JPG_Color.jpg"); ml = mean_lum(lea)
        armc = g.mul(g.mul(g.ramp(g.sub(0.0, tx.nz_obj), 0.955, 0.985), tx.arm), g.inv(g.ramp(ax, 0.60, 0.61)))
        yoke = g.mul(g.mul(g.band(y, 1.432, 1.452, 0.003), back), g.inv(g.ramp(ax, 0.192, 0.196)))
        spine = g.mul(g.mul(g.band(x, -0.011, 0.011, 0.003), g.band(y, 0.96, 1.45, 0.003)), back)
        fr = g.mul(g.mul(g.band(ax, 0.052, 0.072, 0.003), g.band(y, 0.98, 1.27, 0.003)), front)
        cab = g.mx(g.mx(armc, yoke), g.mx(spine, fr))
        cc = tint(g, tx.sample(lea, 0.10, 23.0), (0.014, 0.014, 0.013), ml, 1.0)
        c = g.mixc(cab, c, cc)
        clip = g.mul(cab, g.ramp(g.m("FRACT", g.add(g.mul(y, 14.0), g.mul(ax, 14.0))), 0.90, 0.93))   # clips holding the runs down
        c = g.mixc(clip, c, (0.09, 0.085, 0.075))
        plates = g.mx(g.mx(g.mul(rect(g, 0.0, 1.29, 0.075, 0.042), front), g.mul(rect(g, 0.0, 1.44, 0.055, 0.045), back)),
                      g.mx(g.mul(rect(g, 0.062, 0.95, 0.030, 0.030, ux=ax), front), g.mul(g.mul(g.band(ax, 0.55, 0.60, 0.003), tx.arm), g.ramp(g.sub(0.0, tx.nz_obj), 0.6, 0.7))))
        pc = tint(g, tx.sample(met, 0.30, 29.0), (0.16, 0.15, 0.13), mm, 1.6)
        c = g.mixc(plates, c, pc)
        ports = g.mx(g.mul(rect(g, 0.0, 1.29, 0.030, 0.016), front), g.mul(rect(g, 0.0, 1.44, 0.020, 0.020), back))
        ports = g.mx(ports, g.mul(rect(g, 0.062, 0.95, 0.010, 0.010, ux=ax), front))
        c = g.mixc(ports, c, (0.006, 0.006, 0.006))
        glow = g.mul(g.mul(rect(g, 0.0, 1.29, 0.024, 0.004), front), 0.8)          # a dead amber pilot strip
        c = g.mixc(glow, c, (0.20, 0.08, 0.02))
    return c

def suit_color(g, take):
    tx = Tex(g)
    x, y, z = g.x, g.y, g.z
    ax = g.ab(x)
    fab = load(T["fab"]); rib = load(f"{SRC}/ph/cotton_jersey_Diffuse.jpg"); yok = load(f"{SRC}/ph/denim_fabric_06_Diffuse.jpg")
    ash = load(f"{SRC}/ph/burned_ground_01_Diffuse.jpg"); soil = load(f"{TREE_SRC}/excavated_soil_wall_Diffuse.jpg")
    skn = load(f"{TEX}/skin_tile.png"); face = load(f"{TEX}/face.png")
    hes = load(f"{SRC}/ph/hessian_230_Diffuse.jpg"); lea = load(f"{SRC}/ph/fabric_leather_02_Diffuse.jpg")
    m_fab, m_rib, m_yok, m_skn = mean_lum(fab), mean_lum(rib), mean_lum(yok), mean_lum(skn)
    col = T["col"]

    # --- skin (photo tile tinted to the tone) + the head photo wrapped round the head zone
    sk = vmul(g, tx.sample(skn, 0.11, 3.0), [TONE[i] / v for i, v in enumerate((0.717, 0.458, 0.364))])
    zc = 0.065
    at = g.m("ARCTAN2", x, g.sub(z, zc))
    u = g.add(0.5, g.mul(at, 1.0 / (2 * math.pi)))
    v = g.sub(1.0, g.add(0.283, g.mul(g.sub(1.665, y), 2.1)))
    cf = g.n.new("ShaderNodeCombineXYZ"); g._in(cf.inputs[0], u); g._in(cf.inputs[1], v)
    ft = g.n.new("ShaderNodeTexImage"); ft.image = face; ft.extension = "EXTEND"; g.l.new(cf.outputs[0], ft.inputs[0])
    headm = g.mul(g.ramp(y, 1.535, 1.56), g.inv(g.ramp(ax, 0.10, 0.12)))
    sk = g.mixc(headm, sk, vmul(g, ft.outputs["Color"], [TONE[i] / v for i, v in enumerate((0.70, 0.47, 0.38))]))
    # stubble on the jaw
    stub = g.mul(g.mul(g.band(y, 1.548, 1.618, 0.008), g.ramp(z, 0.085, 0.12)), g.mul(g.inv(g.band(y, 1.596, 1.606, 0.006)), 0.55))
    sk = g.mixc(g.mul(stub, g.ramp(g.noise(140, 2), 0.35, 0.6)), sk, (0.06, 0.045, 0.036))
    # cold: hands, feet, nose, ears red-purple; toes bruised
    hands = g.ramp(ax, 0.66, 0.80); feet = g.inv(g.ramp(y, 0.06, 0.20))
    nose = g.mul(g.band(y, 1.60, 1.665, 0.02), g.ramp(z, 0.13, 0.18))
    ears = g.mul(g.band(y, 1.60, 1.70, 0.01), g.ramp(ax, 0.060, 0.075))
    coldm = g.mx(g.mx(hands, feet), g.mx(g.mul(nose, 0.7), g.mul(ears, 0.8)))
    sk = g.mixc(g.mul(coldm, 0.55), sk, vmul(g, sk, (1.15, 0.42, 0.50)))
    sk = g.mixc(g.mul(g.mul(feet, g.ramp(g.noise(25, 2), 0.5, 0.7)), 0.45), sk, vmul(g, sk, (0.55, 0.45, 0.75)))

    # --- cloth
    c = tint(g, tx.sample(fab, T["tile"], 1.0), col, m_fab, T["con"])
    if "mot" in T:     # large-scale wash marks and creases from a worn-cloth photo: what still reads at 1024
        mot = load(T["mot"]); mm = mean_lum(mot)
        bw = g.n.new("ShaderNodeRGBToBW"); g.l.new(tx.sample(mot, T["mtile"], 2.0), bw.inputs[0])
        k = g.mx(g.add(g.mul(g.sub(g.m("DIVIDE", bw.outputs[0], mm), 1.0), T["mcon"]), 1.0), 0.1)
        vm = g.n.new("ShaderNodeVectorMath"); vm.operation = "SCALE"; g.l.new(c, vm.inputs[0]); g._in(vm.inputs[3], k); c = vm.outputs[0]
    # fading and pilling where it rubs: elbows, knees, shoulder tops, seat
    rubm = g.mx(g.mx(g.mul(g.band(ax, 0.40, 0.50, 0.03), g.ramp(y, 1.3, 1.32)), g.mul(g.band(y, 0.42, 0.56, 0.03), g.ramp(z, 0.03, 0.08))),
                g.mul(g.band(y, 0.86, 1.0, 0.03), g.inv(g.ramp(z, -0.04, 0.0))))
    c = g.mixc(g.mul(g.mul(rubm, g.ramp(g.noise(9, 4), 0.35, 0.7)), 0.7), c, vmul(g, c, (1.9, 1.85, 1.7)))
    # shoulder yoke: the flat tops of the shoulders (the hard-edged faces) are a denser woven panel, stitched at the fold
    up = g.ramp(tx.ny, 0.50, 0.62)
    yoke = g.mul(g.mul(up, g.ramp(y, 1.43, 1.45)), g.band(ax, 0.045, 0.192, 0.004))
    yc = tint(g, tx.sample(yok, 0.28, 5.0), (0.105, 0.102, 0.090), m_yok, 1.8)
    c = g.mixc(yoke, c, yc)
    seam_y = g.mul(g.mul(g.band(tx.ny, 0.44, 0.50, 0.01), g.ramp(y, 1.42, 1.45)), g.band(ax, 0.05, 0.19, 0.004))
    # armhole seam: on the cut where the sleeve meets the body (x = +-0.183), both sides
    seam_a = g.mul(g.band(ax, 0.176, 0.194, 0.002), g.ramp(y, 1.36, 1.38))
    seams = g.mx(seam_y, seam_a)
    c = g.mixc(g.mul(seams, 0.75), c, vmul(g, c, (0.35, 0.35, 0.35)))
    stitch = g.mul(seams, g.ramp(g.noise(260, 0), 0.52, 0.56))
    c = g.mixc(g.mul(stitch, 0.55), c, (0.11, 0.10, 0.085))
    # ribbed cuffs and collar (knit jersey), torn at the wrist and ankle
    cuff = g.mx(g.band(ax, 0.60, 0.70, 0.004), g.band(y, 0.14, 0.24, 0.004))
    collar = g.mul(g.ramp(y, 1.495, 1.51), g.inv(g.ramp(ax, 0.095, 0.11)))
    ribc = tint(g, tx.sample(rib, 0.06, 7.0), [t * 0.8 for t in col], m_rib, 2.5)
    c = g.mixc(g.mx(cuff, collar), c, ribc)
    # co-op colour: band on the left upper arm + two bars across the back
    bandm = g.mul(g.mul(g.band(x, 0.215, 0.300, 0.004), g.ramp(y, 1.30, 1.32)), g.ramp(g.noise(30, 3), 0.22, 0.34))
    back = g.inv(g.ramp(z, -0.03, 0.0))
    bars = g.mul(g.mx(g.mul(g.band(y, 1.34, 1.395, 0.004), g.band(x, -0.09, 0.09, 0.004)),
                      g.mul(g.band(y, 1.24, 1.275, 0.004), g.band(x, -0.06, 0.06, 0.004))), back)
    bars = g.mul(g.mul(bars, g.ramp(g.noise(25, 4), 0.30, 0.48)), 0.85)
    colm = g.mx(bandm, bars)
    c = g.mixc(colm, c, tint(g, tx.sample(fab, T["tile"], 9.0), BAND, m_fab, T["con"] * 0.8))
    c = take_details(g, tx, c, take)

    # --- crash damage: soot, dirt, scorch (ash photo), holes showing skin
    soilc = tx.sample(soil, 0.45, 11.0)
    dirt = g.mx(g.mul(g.inv(g.ramp(y, 0.25, 0.60)), 0.8), g.mul(rubm, 0.5))
    dirt = g.mul(dirt, g.ramp(g.noise(4, 6, w=2.0), 0.35, 0.65))
    c = g.mixc(g.mul(dirt, 0.75), c, vmul(g, soilc, (0.45, 0.42, 0.40)))
    ashc = tx.sample(ash, 0.40, 13.0)
    scn = g.add(g.noise(4.5, 6, 0.6, w=9.0), g.mul(x, -0.10))            # burns lean a little to his right side
    c = g.mixc(g.ramp(scn, 0.50, 0.535), c, vmul(g, c, (1.6, 0.95, 0.55)))   # singed brown edge
    burnt = g.ramp(scn, 0.535, 0.565)
    c = g.mixc(burnt, c, vmul(g, ashc, (0.30, 0.28, 0.27)))
    soot = g.mul(g.ramp(g.noise(6, 6, w=4.0), 0.60, 0.80), 0.5)
    c = g.mixc(soot, c, vmul(g, c, (0.45, 0.43, 0.42)))
    sv = g.n.new("ShaderNodeVectorMath"); sv.operation = "MULTIPLY"; g.l.new(g.rest, sv.inputs[0]); sv.inputs[1].default_value = (1.0, 0.45, 1.0)
    hn = g.noise(13, 5, 0.62, vec=sv.outputs[0], w=21.0)      # rips: small, ragged, stretched along the body
    thr = T.get("hole", 0.72)
    holes = g.mx(g.ramp(hn, thr, thr + 0.006), g.mul(g.ramp(scn, T.get("burn", 0.612), T.get("burn", 0.612) + 0.005), 1.0))   # torn holes + burnt-through
    rim = g.ramp(hn, thr - 0.05, thr)
    c = g.mixc(g.mul(rim, 0.9), c, vmul(g, c, (0.30, 0.28, 0.27)))

    # --- where the suit ends: hands, feet, head (ragged torn edges at wrist and ankle)
    rn = g.mul(g.sub(g.noise(14, 4, w=5.0), 0.5), 0.05)
    bare_h = g.ramp(g.add(ax, rn), 0.668, 0.672)
    bare_f = g.inv(g.ramp(g.add(y, rn), 0.168, 0.172))
    bare_head = g.mul(g.ramp(y, 1.546, 1.552), g.inv(g.ramp(ax, 0.10, 0.12)))
    bare = g.mx(g.mx(bare_h, bare_f), g.mx(bare_head, holes))
    fray = g.mx(g.inv(g.ramp(g.sub(0.668, g.add(ax, rn)), 0.0, 0.010)), g.inv(g.ramp(g.sub(g.add(y, rn), 0.172), 0.0, 0.012)))
    c = g.mixc(g.mul(fray, 0.6), c, vmul(g, c, (0.4, 0.38, 0.36)))
    # skin gets grime too: soot on the hands and feet, soil on the feet
    skd = g.mixc(g.mul(g.mx(hands, feet), g.mul(g.ramp(g.noise(8, 5, w=6.0), 0.4, 0.7), 0.6)), sk, vmul(g, sk, (0.35, 0.32, 0.30)))
    skd = g.mixc(g.mul(feet, g.mul(g.ramp(g.noise(5, 5, w=8.0), 0.35, 0.6), 0.7)), skd, vmul(g, soilc, (0.35, 0.32, 0.30)))
    return g.mixc(bare, c, skd)

def bake_atlas(res=1024):
    rest_pose()
    print("yoke hard edges", sum(shade_as_cloth(o) for o in zones))
    unwrap(zones, {"Body_Head": 1.7, "Body_Hand_L": 1.15, "Body_Hand_R": 1.15})
    img = bpy.data.images.new(f"bb1_{TAKE}", res, res, alpha=False)
    mt = bpy.data.materials.new(f"bake_{TAKE}"); g = L.G(mt)
    col = suit_color(g, TAKE)
    em = g.n.new("ShaderNodeEmission"); g.l.new(col, em.inputs[0]); g.l.new(em.outputs[0], g.out.inputs[0])
    it = g.n.new("ShaderNodeTexImage"); it.image = img; g.n.active = it
    for o in zones: L.set_mat(o, mt)
    for o in zones:                       # set_mat turned smooth on; keep the sharp edges from shade_as_cloth
        pass
    sc.render.engine = "CYCLES"; sc.cycles.samples = 16; sc.cycles.device = "CPU"
    sc.render.bake.margin = 6; sc.render.bake.use_clear = True
    bpy.ops.object.select_all(action="DESELECT")
    for o in zones: o.select_set(True)
    vl.objects.active = zones[0]
    bpy.ops.object.bake(type="EMIT")
    path = os.path.join(OUT, f"atlas_{TAKE}.png")
    img.filepath_raw = path; img.file_format = "PNG"; img.save()
    return img

def game_material(img):
    """what the game would draw: the atlas, nearest filtering, matte cloth; snow dust is a world effect on top."""
    mt = bpy.data.materials.new(f"game_{TAKE}"); g = L.G(mt)
    t = g.n.new("ShaderNodeTexImage"); t.image = img; t.interpolation = "Closest"
    uv = g.n.new("ShaderNodeUVMap"); uv.uv_map = zones[0].data.uv_layers.active.name; g.l.new(uv.outputs[0], t.inputs[0])
    g.set("Base Color", g.frost(t.outputs["Color"], 0.35, 0.72)); g.set("Roughness", 0.9)
    g.set("Specular IOR Level", 0.2)      # cloth and skin: little shine, or the dark suit greys out under the white sky
    return mt

# ------------------------------------------------------------------ poses for the shoulder check
def pose(name):
    L.pose_relaxed(arm)
    if name == "down": return
    if name == "forward":   # both arms straight forward (world -Y)
        for s, sg in (("Left", 1), ("Right", -1)):
            L.aim(arm, f"mixamorig:{s}Arm", (sg * 0.15, -1, 0.05)); L.aim(arm, f"mixamorig:{s}ForeArm", (sg * 0.1, -1, 0.05)); L.aim(arm, f"mixamorig:{s}Hand", (sg * 0.1, -1, 0))
    elif name == "side":
        for s, sg in (("Left", 1), ("Right", -1)):
            L.aim(arm, f"mixamorig:{s}Arm", (sg, 0, 0.05)); L.aim(arm, f"mixamorig:{s}ForeArm", (sg, 0, 0.05)); L.aim(arm, f"mixamorig:{s}Hand", (sg, 0, 0))
    elif name == "overhead":
        for s, sg in (("Left", 1), ("Right", -1)):
            L.aim(arm, f"mixamorig:{s}Arm", (sg * 0.25, -0.05, 1)); L.aim(arm, f"mixamorig:{s}ForeArm", (sg * 0.15, 0, 1)); L.aim(arm, f"mixamorig:{s}Hand", (sg * 0.1, 0, 1))
    elif name == "aim":      # rifle: right hand at the shoulder pocket, left hand far forward under the fore-end
        L.aim(arm, "mixamorig:RightArm", (-0.45, -0.55, -0.35)); L.aim(arm, "mixamorig:RightForeArm", (0.75, -0.6, 0.15)); L.aim(arm, "mixamorig:RightHand", (0.3, -1, 0))
        L.aim(arm, "mixamorig:LeftArm", (0.15, -0.85, -0.25)); L.aim(arm, "mixamorig:LeftForeArm", (-0.35, -0.9, 0.05)); L.aim(arm, "mixamorig:LeftHand", (-0.2, -1, 0))
    vl.update()

def hide_original():
    arm.hide_render = True
    for o in zones: o.hide_render = True

# ------------------------------------------------------------------ views
if __name__ == "__main__":
    before = []
    if VIEW == "shoulder":     # the game's body as it is now (flat custom normals, grey) - cloned before anything changes
        grey = L.flat_mat("game_grey", (0.42, 0.42, 0.42), 0.7)
        for i, n in enumerate(["down", "side"]):
            pose(n)
            a, b = L.clone_character(arm, body, (3.0 - 1.9 * i, 0, 0), "before_" + n)      # camera looks from +Y: this is his back
            for o in b.values(): o.data.materials.clear(); o.data.materials.append(grey)
            before.append(a)
    if VIEW in ("bake", "frontback", "poses", "shoulder"):
        img = bake_atlas()
        if VIEW == "bake": print("DONE"); sys.exit(0)
        gm = game_material(img)
        for o in zones: o.data.materials.clear(); o.data.materials.append(gm)
    if VIEW == "frontback":
        L.pose_relaxed(arm)
        a1, b1 = L.clone_character(arm, body, (-0.55, 0, 0), "F")
        a2, b2 = L.clone_character(arm, body, (0.55, 0, 0), "B"); a2.rotation_euler.z += math.pi
        hide_original()
        gnd = L.snow_scene((1920, 1080)); gnd.location.z = 0.015
        L.camera((0.0, -4.3, 1.05), (0, 0, 0.93), 50)
        L.render(os.path.join(OUT, f"tex_{TAKE}_frontback.png"))
    elif VIEW == "shoulder":   # before / after at the game camera distance: 5 m behind, 2 m up
        for i, n in enumerate(["down", "side"]):
            pose(n)
            a, b = L.clone_character(arm, body, (-0.8 - 1.9 * i, 0, 0), "after_" + n)
        hide_original()
        gnd = L.snow_scene((1920, 1080)); gnd.location.z = 0.015
        L.camera((0.0, 6.0, 2.1), (0.0, 0, 1.05), 26)
        L.render(os.path.join(OUT, f"shoulder_{TAKE}.png"))
    elif VIEW == "poses":      # my own check: every pose, seen from behind-right and from the front
        names = ["down", "forward", "side", "overhead", "aim"]
        for i, n in enumerate(names):
            pose(n)
            a, b = L.clone_character(arm, body, ((2 - i) * 1.9, 0, 0), n)
        hide_original()
        gnd = L.snow_scene((1920, 800)); gnd.location.z = 0.015
        L.camera((1.2, 8.6, 1.9), (0, 0, 1.15), 40)
        L.render(os.path.join(OUT, f"poses_{TAKE}_back.png"))
    print("DONE")
