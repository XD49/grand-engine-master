# art-ps2-try revise (board round 7): "Big objects need more detail in the texture ... painted-in panels, rivets, vents,
# plates. Can we do that?" Art, 2026-12-01.
# Test: the Grand Engine v1 south-east corner (steps 1-4 of the S and E sides, the corner tower and its exhaust, the deck)
# at 1.5x in the calib light, two ways, both with the round 4 baked dirt:
#   A = today: one 1 m photo tile (128 px) repeated over every face
#   B = detail SHEETS: 4 m wide painted sheets at the same 128 px/m (same pixel size, same 16 colours, point-filtered),
#       with the elements that only exist in the texture: dressed blocks of mixed sizes, a carved rune frieze,
#       iron clamp plates with rivets, drain vents (step sheet); bands, rivet rows, a louvre vent, a hatch,
#       a rune plate (tower sheet); plates, seams, rivet rows, a bolted cover (steel sheet).
# Run: blender -b --factory-startup --python tools/blender/make_ps2_bigtex.py
import bpy, math, os, sys
import numpy as np
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_ps2_tex_grime4 as G4
import make_ps2_tex_try as TRY
T, S, V = G4.T, G4.S, G4.V
VER = "v13"
T.VER = VER; T.TEX = os.path.join(S.OUT, "tex", VER); os.makedirs(T.TEX, exist_ok=True)
OUTR = os.path.join(S.OUT, "bigtex"); os.makedirs(OUTR, exist_ok=True)
ENG = os.path.join(V.ROOT, "ArtSource", "Relic", "EngineV1", "PH_GrandEngine_v1_s0_v01.blend")
OX, OY = 52.0, 40.0                                   # where the temple origin goes in the calib scene
SC = 1.5                                              # temple scale: 1 local unit = 1.5 m
PXM = 128                                             # px per metre (unchanged)
KEEP = ["Step%d%s" % (i, s) for i in (1, 2, 3, 4) for s in ("", "_E")] + ["CornerTower", "Exhaust", "TowerCapLit", "Deck",
                                                                          "Script1_lit", "Script2_lit", "Script1_E_lit", "Script2_E_lit"]
TIER_Z0 = [1.4, 4.0, 6.6, 9.2]

# ---------------- sheet painting (arrays are top row first; 128 px = 1 m) ----------------
def grain(key, base, n=512, h=None):
    sid = T.PHOTO[key]
    photo = T.jpg(sid, "Color"); ao = T.lum(T.jpg(sid, "AmbientOcclusion")); nrm = T.jpg(sid, "NormalGL")
    g = T.bake(T.grade(photo, base, T.CONTRAST[key], 0.25), ao, nrm)
    t = T.sharpen(T.shrink(g), 0.7)
    return np.tile(t, ((h or n) // 128, n // 128, 1))

class Sheet:
    def __init__(self, c): self.c = c.copy(); self.h, self.w = c.shape[:2]; self.m = np.ones((self.h, self.w))
    def mul(self, x0, y0, x1, y1, v): self.m[max(0, y0):y1, max(0, x0):x1] *= v
    def raised(self, x0, y0, x1, y1, e=2, lit=1.25, dark=0.6):
        self.mul(x0, y0, x1, y0 + e, lit); self.mul(x0, y0, x0 + e, y1, lit * 0.95)
        self.mul(x0, y1 - e, x1, y1, dark); self.mul(x1 - e, y0, x1, y1, dark * 1.1)
    def sunk(self, x0, y0, x1, y1, e=2, f=0.55):
        self.mul(x0, y0, x1, y1, f); self.mul(x0, y0, x1, y0 + e, 0.7); self.mul(x0, y1 - e, x1, y1, 1.4)
    def paste(self, x0, y0, x1, y1, src): self.c[y0:y1, x0:x1] = src[y0:y1, x0:x1]
    def rivet(self, x, y):
        self.mul(x - 1, y - 1, x + 2, y + 2, 1.05); self.mul(x - 1, y - 1, x + 1, y + 1, 1.35); self.mul(x + 1, y + 1, x + 3, y + 3, 0.55)
    def glyph(self, x, y, rng, w=10, h=14):
        for _ in range(3):                                # three incised strokes, lit lower lip
            if rng.random() < 0.5: yy = y + rng.integers(1, h - 2); self.mul(x + 1, yy, x + w - 1, yy + 2, 0.45); self.mul(x + 1, yy + 2, x + w - 1, yy + 3, 1.3)
            else: xx = x + rng.integers(1, w - 2); self.mul(xx, y + 1, xx + 2, y + h - 1, 0.45); self.mul(xx + 2, y + 1, xx + 3, y + h - 1, 1.2)
        if rng.random() < 0.6: self.mul(x + 3, y + 4, x + w - 3, y + h - 4, 0.6)
    def done(self, seed): return T.reduce16(np.clip(self.c * self.m[..., None], 0, 1), seed)

def stone_step_sheet(stone, iron, seed=3):
    """4 m x 4 m step face: plinth course, mixed ashlar, iron clamps, two drain vents, carved rune frieze at the top"""
    rng = np.random.default_rng(seed); s = Sheet(stone); W, H = s.w, s.h
    fr0, fr1 = 0, 56                                       # frieze: top 0.44 m (rows 0..56)
    s.raised(0, fr0, W, fr1, 3, 1.2, 0.55); s.mul(0, fr1, W, fr1 + 6, 0.5)            # projecting cornice and its shadow
    for x in range(8, W - 8, 16): s.glyph(x, 20, rng)                                   # rune frieze: one glyph per 12.5 cm
    s.mul(0, 10, W, 13, 0.7); s.mul(0, 44, W, 47, 0.7)
    y = fr1 + 6; row = 0
    while y < H - 52:                                     # ashlar courses 0.5 m, block lengths 0.75-1.5 m
        ch = 64 if row % 3 else 48
        x = -int(rng.integers(0, 96))
        while x < W:
            L = int(rng.choice((96, 128, 160, 192))); s.raised(x, y, min(x + L, W), y + ch, 3, 1.18, 0.62)
            s.mul(x, y, min(x + L, W), y + ch, rng.uniform(0.9, 1.08)); x += L
        y += ch; row += 1
    s.raised(0, H - 52, W, H, 4, 1.15, 0.5); s.mul(0, H - 52, W, H, 0.82)             # plinth course
    for _ in range(5):                                    # iron clamps across joints, two rivets each
        cx, cy = int(rng.integers(20, W - 40)), int(rng.integers(fr1 + 20, H - 80))
        s.paste(cx, cy, cx + 26, cy + 12, iron); s.raised(cx, cy, cx + 26, cy + 12, 2, 1.3, 0.5); s.rivet(cx + 5, cy + 5); s.rivet(cx + 19, cy + 5)
    for vx in (88, 344):                                  # drain vents low on the face: dark slot with bars
        s.sunk(vx, H - 46, vx + 64, H - 18, 3, 0.3)
        for bx in range(vx + 6, vx + 60, 10): s.paste(bx, H - 44, bx + 3, H - 20, iron); s.mul(bx, H - 44, bx + 1, H - 20, 1.4)
    return s.done(seed)

def tower_sheet(stone, iron, seed=5):
    """4 m wide x 8 m tall tower face: big blocks, two riveted iron bands, louvre vent under the cap, a hatch, a rune plate"""
    rng = np.random.default_rng(seed); s = Sheet(stone); W, H = s.w, s.h
    y = 0
    while y < H:
        ch = 80; x = -int(rng.integers(0, 120))
        while x < W:
            L = int(rng.choice((128, 192, 256))); s.raised(x, y, min(x + L, W), y + ch, 3, 1.16, 0.62); s.mul(x, y, min(x + L, W), y + ch, rng.uniform(0.9, 1.06)); x += L
        y += ch
    for by in (150, 560):                                 # iron bands 0.25 m with a rivet every 0.25 m
        s.paste(0, by, W, by + 32, iron); s.raised(0, by, W, by + 32, 3, 1.3, 0.5)
        for rx in range(16, W, 32): s.rivet(rx, by + 9); s.rivet(rx, by + 22)
    lv = (W // 2 - 96, 40, W // 2 + 96, 128)              # louvre vent (the exhaust breathes here)
    s.paste(*lv, iron); s.sunk(*lv, 3, 0.4)
    for ly in range(lv[1] + 6, lv[3] - 4, 12): s.mul(lv[0] + 4, ly, lv[2] - 4, ly + 4, 2.2); s.mul(lv[0] + 4, ly + 4, lv[2] - 4, ly + 7, 0.6)
    hx0, hx1 = W // 2 - 64, W // 2 + 64                   # hatch at the foot: iron door, frame, hinges
    s.paste(hx0, H - 240, hx1, H, iron); s.raised(hx0, H - 240, hx1, H, 4, 1.3, 0.45); s.sunk(hx0 + 10, H - 228, hx1 - 10, H, 2, 0.85)
    for hy in (H - 210, H - 60): s.paste(hx0 - 6, hy, hx0 + 18, hy + 12, iron); s.raised(hx0 - 6, hy, hx0 + 18, hy + 12, 2, 1.4, 0.5)
    s.rivet(hx1 - 24, H - 130)
    rp = (W // 2 - 48, 300, W // 2 + 48, 420)              # rune plate of the side's guardian order
    s.raised(*rp, 4, 1.25, 0.5); s.mul(*rp, 0.92)
    for gx in range(rp[0] + 10, rp[2] - 14, 16): s.glyph(gx, 330, rng, 12, 18); s.glyph(gx, 370, rng, 12, 18)
    return s.done(seed)

def steel_sheet(steel, seed=7):
    """4 m x 4 m forged steel: 1 x 0.5 m plates, lapped seams, rivet rows, a bolted cover, scuffed edges"""
    rng = np.random.default_rng(seed); s = Sheet(steel); W, H = s.w, s.h
    for y in range(0, H, 64):
        off = 0 if (y // 64) % 2 else 64
        for x in range(-off, W, 128):
            s.raised(x, y, x + 128, y + 64, 3, 1.25, 0.55); s.mul(x, y, x + 128, y + 64, rng.uniform(0.88, 1.1))
            for rx in range(x + 8, x + 124, 16): s.rivet(rx, y + 6)
    for _ in range(2):
        cx, cy = int(rng.integers(40, W - 140)), int(rng.integers(40, H - 120))
        s.raised(cx, cy, cx + 96, cy + 72, 4, 1.35, 0.45)
        for bx, by in ((cx + 8, cy + 8), (cx + 84, cy + 8), (cx + 8, cy + 60), (cx + 84, cy + 60)): s.rivet(bx, by)
    return s.done(seed)

def hexc(h): return [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]

def sheets():
    stone_base = hexc(S.R.PAL["stone"])
    iron_base = hexc(S.R.PAL["steel_lo"])
    blued_base = hexc(S.R.PAL["blued"])
    out = {}
    st = grain("stone", stone_base); ir = grain("steel_lo", iron_base)
    out["step"] = stone_step_sheet(st, ir)
    out["tower"] = tower_sheet(grain("stone", stone_base, 512, 1024), grain("steel_lo", iron_base, 512, 1024))
    out["steel"] = steel_sheet(grain("steel", blued_base))
    for k, a in out.items(): T.save(a, "SHEET_%s" % k)
    return {k: bpy.data.images.load(os.path.join(T.TEX, "SHEET_%s.png" % k), check_existing=True) for k in out}

# ---------------- scene ----------------
def append():
    with bpy.data.libraries.load(ENG) as (src, dst): dst.objects = [n for n in src.objects if n in KEEP + ["Temple"]]
    coll = bpy.data.collections.new("Corner"); bpy.context.scene.collection.children.link(coll)
    objs = []
    for o in dst.objects:
        if o is None: continue
        coll.objects.link(o)
        if o.type == "MESH": o.data = o.data.copy(); objs.append(o)
    t = bpy.data.objects["Temple"]; t.location = (OX, OY, 0); t.scale = (SC, SC, SC)
    return objs

def sheet_map(o, img, h_m, z0_local, x0_local=0.0, y0_local=0.0):
    """swap the albedo image for a sheet; sheet = 4 m wide, h_m tall, bottom row at z0, keep 128 px/m"""
    for slot in o.material_slots:
        nt = slot.material.node_tree
        t = next((n for n in nt.nodes if n.type == "TEX_IMAGE" and n.name != "DirtImg" and not n.name.startswith("DirtImg")), None)
        if t is None: continue
        mp = t.inputs["Vector"].links[0].from_node
        sx = SC / 4.0; sz = SC / h_m
        mp.inputs["Scale"].default_value = (sx, sx, sz)
        mp.inputs["Location"].default_value = (-x0_local * sx, -y0_local * sx, -z0_local * sz)
        t.image = img

def cams():
    R = S.R; c = Vector((OX + 12.9 * SC, OY - 12.9 * SC, 0))
    out = [("close", R.cam("C_bt_close", (c.x - 8.0, c.y - 15.0, 2.0), look=(c.x - 3.0, c.y + 1.0, 6.5), lens=24)),
           ("mid", R.cam("C_bt_mid", (c.x + 10.0, c.y - 30.0, 4.0), look=(c.x - 6.0, c.y + 6.0, 8.0), lens=26))]
    p, yw = math.radians(35), math.radians(-45); d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    tgt = Vector((c.x - 6.0, c.y + 4.0, 6.0)); out.append(("iso", R.cam("C_bt_iso", tuple(tgt - d * 300), look=tuple(tgt), ortho=34)))
    for _, cm in out: cm.data.clip_end = 2000
    return out

def render_all(cl, tag):
    sc = bpy.context.scene
    for n, cm in cl:
        sc.camera = cm; sc.render.filepath = os.path.join(OUTR, "BT_%s_%s_%s.png" % (n, tag, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)

if __name__ == "__main__":
    sc = S.build(); T.texture_scene()
    objs = append(); TRY.texture_new()
    bpy.context.view_layer.update()
    for o in objs:                                          # the joined dirt bake wants real mesh with transforms applied
        mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    cl = cams()
    eevee = sc.render.engine; sc.render.engine = "CYCLES"; sc.cycles.samples = 64
    try: sc.cycles.device = "GPU"
    except Exception: pass
    ng = G4.mask_group()
    for o in objs:
        if any(G4.grimeable(m) for m in o.data.materials): print("BAKED", G4.bake(o, ng))
    sc.render.engine = eevee
    render_all(cl, "A_tiles")
    SC_SAVE = SC; SC = 1.0                                   # scale applied: object coords are metres now
    im = sheets()
    for o in objs:
        n = o.name.split(".")[0]
        if n.startswith("Step"): i = int(n[4]) - 1; sheet_map(o, im["step"], 4.0, TIER_Z0[i] * SC_SAVE)
        elif n == "CornerTower": sheet_map(o, im["tower"], 8.0, 1.4 * SC_SAVE, (12.9 - 1.3) * SC_SAVE, (-12.9 - 1.3) * SC_SAVE)
        elif n == "Exhaust": sheet_map(o, im["steel"], 4.0, 0.0)
        elif n == "Deck": sheet_map(o, im["step"], 4.0, 0.0)
    render_all(cl, "B_sheets")
    V.save_blend(os.path.join(OUTR, "BT_scene_%s.blend" % VER))
