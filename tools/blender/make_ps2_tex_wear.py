# PS2-method textures, round 3: imperfections (work list #19). Art Director, 2026-12-01.
# Director on round 2: "almost there" but too clean. Add edge wear, grime, maybe decals. Redo the in-game frame.
# Same steps as make_ps2_tex.py (photo -> grade -> bake -> paint -> 128 px / 16 colours), plus three PS2-era layers:
#   wear (in the texture, before the reduce): chipped block corners and edges, rain streaks under joints and rivets,
#        scratches, dirt blotches. Tiles still repeat, so wear is kept small and scattered.
#   grime (on the model, like PS2 vertex colours): low-frequency darkening, strongest at ground contact,
#        so the same tile looks different up and down the tower. No extra texture memory.
#   decals (a few alpha quads, as PS2 games did): soot drips under the lit dot row, oil stains under the Siphons,
#        a scorch ring at the tower foot. 64 px, 16 colours.
# Run: blender -b --factory-startup --python tools/blender/make_ps2_tex_wear.py -- render   then   -- cards
# Output: ArtSource/Concept/T19_Calib/tex/v06/, T19_P_ingame_v06.png, reports/board/img/Art - PS2 calib v3 *.png
import bpy, math, os, sys, zlib
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_tex as T
S, V, R = T.S, T.V, T.S.R
VER = "v10"                                           # v09: decals tiny / edge-on at PS2 res                                           # v08: blended decals invisible in the haze                                           # v07: decals inside the square body / out of frame                                           # v07 = grime fix; v06: grime too dark (hide under 0.25), drips hidden behind the door, oil invisible on dark ground
T.VER = VER; T.TEX = os.path.join(S.OUT, "tex", VER); os.makedirs(T.TEX, exist_ok=True)

def blur(a, k):
    for _ in range(k): a = (a + np.roll(a, 1, 0) + np.roll(a, -1, 0) + np.roll(a, 1, 1) + np.roll(a, -1, 1)) / 5
    return a

def noise(h, w, cell, rng):
    n = rng.random((h // cell + 2, w // cell + 2))
    n = np.kron(n, np.ones((cell, cell)))[:h, :w]
    return blur(n, 6)

def wear(c, key, seed):
    rng = np.random.default_rng(seed + 1)
    h, w = c.shape[:2]; y, x = np.mgrid[0:h, 0:w]
    m = 0.86 + 0.2 * noise(h, w, 128, rng)                                     # dirt blotches, low frequency
    if key in ("stone", "steel", "steel_lo", "liner", "scrap"):                 # rain streaks run down from the top edges
        streak = np.zeros((h, w))
        for _ in range(14):
            cx = rng.integers(0, w); y0 = rng.choice((0, h // 2) if key == "stone" else (0,)) + 22
            L = rng.integers(h // 6, h // 2); wd = rng.integers(4, 12)
            s = (np.abs(x - cx) < wd) & (y >= y0) & (y < y0 + L)
            streak = np.maximum(streak, s * (1 - (y - y0) / L))
        m *= 1 - 0.28 * blur(streak, 3)
    if key == "stone":                                                          # chipped block corners: pale nicks on the edges
        ch = h // 2; row = y // ch; yy = y % ch; xx = (x + (row % 2) * (w // 4)) % (w // 2)
        for _ in range(26):
            cx, cy = rng.integers(0, w), rng.integers(0, h); r = rng.integers(8, 22)
            near = (np.abs(yy - 14) < 18) | (np.abs(xx - 14) < 18)
            m = np.where((np.hypot(x - cx, y - cy) < r) & near, m * 1.25, m)
    if key in ("steel", "steel_lo", "scrap"):                                   # scratches: thin bright strokes; worn bright seam edges
        for _ in range(18):
            x0, y0 = rng.integers(0, w), rng.integers(0, h); a = rng.uniform(-0.6, 0.6); L = rng.integers(60, 220)
            t = np.linspace(0, L, L * 2); px = (x0 + t * math.cos(a)).astype(int) % w; py = (y0 + t * math.sin(a)).astype(int) % h
            m[py, px] *= 1.3
        edge = (((x >= 16) & (x < 30)) | ((y >= 16) & (y < 30))) & (noise(h, w, 16, rng) > 0.5)
        m = np.where(edge, m * 1.15, m)
    if key in ("Hide", "HideDark"):                                             # scars across the plates
        for _ in range(8):
            x0, y0 = rng.integers(0, w), rng.integers(0, h); a = rng.uniform(0, math.pi); L = rng.integers(80, 200)
            t = np.linspace(0, L, L * 2); px = (x0 + t * math.cos(a)).astype(int) % w; py = (y0 + t * math.sin(a)).astype(int) % h
            for d in range(3): m[(py + d) % h, px] *= 0.7
    return np.clip(c * m[..., None], 0, 1)

def make(key, base):                                                            # T.make with the wear step before the reduce
    sid = T.PHOTO[key]; seed = zlib.crc32(key.encode())
    photo = T.jpg(sid, "Color"); ao = T.lum(T.jpg(sid, "AmbientOcclusion")); nrm = T.jpg(sid, "NormalGL")
    st = [photo]
    g = T.grade(photo, base, T.CONTRAST[key], 0.25); st.append(g)
    b = T.bake(g, ao, nrm); st.append(b)
    p = T.paint(b, T.PAINT[key], seed) if key in T.PAINT else b
    p = wear(p, key, seed); st.append(p)
    f = T.reduce16(T.sharpen(T.shrink(p), 0.2 if key == "frost" else 0.7), seed); st.append(f)
    return [T.shrink(s) for s in st[:-1]] + [f]
T.make = make

def grime(m):
    """vertex-colour style: darker near the ground, slow patches; multiplies the albedo"""
    nt = m.node_tree; b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    tex = b.inputs["Base Color"].links[0].from_node
    tc = nt.nodes.new("ShaderNodeTexCoord"); sep = nt.nodes.new("ShaderNodeSeparateXYZ")
    nt.links.new(tc.outputs["Object"], sep.inputs[0])
    hz = nt.nodes.new("ShaderNodeMapRange"); hz.inputs["From Min"].default_value = 0.0; hz.inputs["From Max"].default_value = 1.6
    hz.inputs["To Min"].default_value = 0.78; hz.inputs["To Max"].default_value = 1.0
    nt.links.new(sep.outputs["Z"], hz.inputs["Value"])
    nz = nt.nodes.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 0.35; nz.inputs["Detail"].default_value = 0.0
    nt.links.new(tc.outputs["Object"], nz.inputs["Vector"])
    nr = nt.nodes.new("ShaderNodeMapRange"); nr.inputs["To Min"].default_value = 0.88; nr.inputs["To Max"].default_value = 1.06
    nt.links.new(nz.outputs["Fac"], nr.inputs["Value"])
    mul = nt.nodes.new("ShaderNodeMath"); mul.operation = "MULTIPLY"
    nt.links.new(hz.outputs[0], mul.inputs[0]); nt.links.new(nr.outputs[0], mul.inputs[1])
    mix = nt.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"; mix.blend_type = "MULTIPLY"; mix.inputs["Factor"].default_value = 1.0
    nt.links.new(tex.outputs["Color"], mix.inputs[6]); nt.links.new(mul.outputs[0], mix.inputs[7])
    nt.links.new(mix.outputs[2], b.inputs["Base Color"])

def decal_tex(name, kind, seed, n=64):
    p = os.path.join(T.TEX, "D_%s.png" % name)
    rng = np.random.default_rng(seed); y, x = np.mgrid[0:n, 0:n] / n
    if kind == "drip":                                                          # soot running down from the top
        a = np.zeros((n, n))
        for _ in range(6):
            cx = rng.uniform(0.15, 0.85); L = rng.uniform(0.4, 1.0); wd = rng.uniform(0.03, 0.08)
            a = np.maximum(a, (np.abs(x - cx) < wd) * np.clip(1 - y / L, 0, 1))
        a = np.maximum(a, np.clip(1 - y / 0.18, 0, 1) * 0.9); col = (0.09, 0.08, 0.07)
    else:                                                                       # stain / scorch: a ragged blob
        d = np.hypot(x - 0.5, y - 0.5) * 2
        a = np.clip((1 - d) * 1.6 + (rng.random((n, n)) - 0.5) * 0.5, 0, 1) ** 1.4
        if kind == "scorch": a *= np.clip(d * 1.8, 0, 1)                        # a ring, clean in the middle
        col = {"scorch": (0.07, 0.065, 0.06), "oil": (0.05, 0.05, 0.06), "frost": (0.78, 0.8, 0.82)}[kind]
    a = np.round(a * 0.95 * 15) / 15                                             # 16 alpha steps
    img = np.dstack([np.full((n, n), c) for c in col] + [a]).astype(np.float32)
    if not os.path.exists(p): V.write(img, p)
    return p

def decal(name, kind, seed, origin, target, size, spin=0.0):
    """ray cast from origin toward target; lay an alpha quad on the surface it hits (like a PS2 decal quad)"""
    from mathutils import Vector
    o0, d = Vector(origin), (Vector(target) - Vector(origin)).normalized()
    dg = bpy.context.evaluated_depsgraph_get()
    hit, loc, nrm, *_ = bpy.context.scene.ray_cast(dg, o0, d)
    if not hit: print("DECAL MISS", name); return
    bpy.ops.mesh.primitive_plane_add(size=1, location=loc + nrm * 0.015); o = bpy.context.object
    q = nrm.to_track_quat("Z", "Y") if abs(nrm.z) < 0.9 else nrm.to_track_quat("Z", "X")
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = q; o.rotation_mode = "XYZ"; o.rotation_euler.rotate_axis("Z", spin)
    o.name = "Decal_" + name; o.scale = (size[0], size[1], 1)
    m = bpy.data.materials.new("DCL_" + name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); b = nt.nodes.new("ShaderNodeBsdfPrincipled")
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(decal_tex(name, kind, seed)); t.interpolation = "Closest"
    nt.links.new(t.outputs["Color"], b.inputs["Base Color"]); nt.links.new(t.outputs["Alpha"], b.inputs["Alpha"])
    b.inputs["Roughness"].default_value = 0.9; nt.links.new(b.outputs[0], out.inputs[0])
    # EEVEE default (dithered) alpha: the BLENDED method did not show inside the scene's haze volume
    o.data.materials.append(m)

def pix(u, v):
    """world point on the camera's frame for render pixel (u, v) of the 500 x 282 picture, for aiming a decal ray"""
    from mathutils import Vector
    sc = bpy.context.scene; cam = sc.camera; tr, br, bl, tl = cam.data.view_frame(scene=sc)
    fu, fv = u / sc.render.resolution_x, v / sc.render.resolution_y
    p = tl.lerp(tr, fu).lerp(bl.lerp(br, fu), fv)
    return tuple(cam.matrix_world @ p), tuple(cam.matrix_world.translation)

def decals():
    # soot drips aimed by screen pixel: under the lit dot row on the stone band, and down both door-frame pillars
    for i, (u, v, sx, sy) in enumerate(((236, 124, 0.7, 1.6), (266, 124, 0.7, 1.4), (211, 150, 0.6, 2.2), (285, 160, 0.55, 2.0), (250, 52, 0.9, 1.2))):
        sc = bpy.context.scene; f = sc.render.resolution_percentage / 100
        tgt, org = pix(u * sc.render.resolution_x / 500, v * sc.render.resolution_y / 282)
        decal("drip%d" % i, "drip", 30 + i, org, tgt, (sx, sy))
    # (ground decals are edge-on from this low camera; they belong on the game's higher third-person camera)

def render():
    p = os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER)
    sc = S.build(); T.texture_scene()
    for m in bpy.data.materials:
        if m.use_nodes and any(n.type == "TEX_IMAGE" for n in m.node_tree.nodes) and not m.name.startswith("DCL_")                 and "Hide" not in m.name: grime(m)                                # creatures keep their readable hide
    decals()
    if os.path.exists(p): print("EXISTS", p)
    else: sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
    bl = os.path.join(S.OUT, "T19_P_scene_%s.blend" % VER)
    if not os.path.exists(bl): V.save_blend(bl)

def cards():
    P = V.load(os.path.join(S.OUT, "T19_P_ingame_%s.png" % VER)); P5 = V.load(os.path.join(S.OUT, "T19_P_ingame_v05.png"))
    S.out(S.frame(S.up(P, 2), S.ORANGE), "Art - PS2 calib v3 worn in-game.png")
    g = np.zeros((S.PH * 2, S.PW * 2, 4), np.float32); g[..., 3] = 1           # round 2 | round 3 / zooms
    y0, x0, h, w = 130, 110, 141, 250
    for i, t in enumerate((P5, S.frame(P, S.ORANGE, 4), S.up(P5[y0:y0 + h, x0:x0 + w], 2)[:S.PH, :S.PW], S.up(P[y0:y0 + h, x0:x0 + w], 2)[:S.PH, :S.PW])):
        r, c = divmod(i, 2); hh, ww = t.shape[:2]
        g[r * S.PH:r * S.PH + hh, c * S.PW:c * S.PW + ww] = t
    S.out(g, "Art - PS2 calib v3 clean vs worn.png")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "render"
    render() if arg == "render" else cards()
