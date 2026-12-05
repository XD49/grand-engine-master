# Gun turret (working name) cards, Level Designer 2026-12-05:
#  1. "LD - Turret pads v01.png": top-down plans of the turret pads in the Fight Gym F4 base and around the engine (PROPOSED)
#  2. "LD - Turret s0 v01 card.png": the stage-0 grey box renders with sizes and the Coder's hook points
# Run after tools/blender/make_ld_turret_s0.py:  python tools/level/ld_turret_cards.py
import os, sys, math
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle, Circle, Wedge, Polygon
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
sys.path.insert(0, os.path.dirname(__file__))
import ld_gyms_layout as G

TD = os.path.join(ROOT, "ArtSource", "Buildings", "Turret")
RD = os.path.join(TD, "renders")
BG, INK, DIM, GOLD, RNG, PADC, HATCH = "#1c1b1a", "#ece8e0", "#aaa49a", "#e8c020", "#e8c020", "#ffd34a", "#d8b040"
RANGE = G.TURRET_RANGE


def turret_fp(ax, x, y, label, opt=False):
    # 2x2 footprint, the ammo hatch on the east side + the inserter tile east of it
    ax.add_patch(Rectangle((x - 1, y - 1), 2, 2, fc="#8a8378", ec=PADC, lw=1.6, ls="--" if opt else "-", zorder=5))
    ax.add_patch(Rectangle((x + 1, y - 0.5), 1, 1, fc=HATCH, ec="none", alpha=0.85, zorder=5))
    ax.add_patch(Circle((x, y), RANGE, fc=RNG, ec=RNG, alpha=0.07 if not opt else 0.04, lw=0, zorder=2))
    ax.add_patch(Circle((x, y), RANGE, fc="none", ec=RNG, lw=1.0, ls="--" if opt else "-", alpha=0.8, zorder=3))
    ax.text(x, y - 2.6, label, color=INK, fontsize=8.5, ha="center", va="top", weight="bold", zorder=6,
            bbox=dict(fc="#000000", ec="none", alpha=0.45, pad=1.2))


def spot(ax, x, y, col, label, dy=2.0):
    ax.plot([x], [y], marker="o", ms=7, color=col, zorder=6)
    ax.text(x + 1.6, y + dy, label, color=col, fontsize=8.5, weight="bold", zorder=6, bbox=dict(fc="#000000", ec="none", alpha=0.45, pad=1.2))


def style(ax, title, xl, yl):
    ax.set_facecolor("#5d5953"); ax.set_aspect("equal"); ax.set_xlim(*xl); ax.set_ylim(*yl)
    ax.set_title(title, color=INK, fontsize=12.5, weight="bold", loc="left")
    ax.tick_params(colors=DIM, labelsize=8)
    for s in ax.spines.values(): s.set_color("#444")
    ax.grid(True, color="#6c675f", lw=0.4)


def pads_card():
    fig, (a, b) = plt.subplots(1, 2, figsize=(17, 9.6), facecolor=BG, gridspec_kw=dict(width_ratios=[1, 1.15]))
    # ---------------- A: Fight Gym F4 base (map-local, the numbers from ld_gyms_layout.py)
    style(a, "A. Fight Gym F4 base: turret pads behind the wall", (-40, 40), (22, 100))
    a.add_patch(Rectangle((-20, 50), 18, 1, fc="#b8b0a4", ec="none", zorder=4))
    a.add_patch(Rectangle((2, 50), 18, 1, fc="#b8b0a4", ec="none", zorder=4))
    a.add_patch(Rectangle((-20, 48.5), 40, 1.5, fc="#d9d2c5", ec="none", alpha=0.6, zorder=4))
    a.text(21, 50.5, "wall 2.2 m, 4 m gap", color=INK, fontsize=8.5, va="center")
    a.text(21, 48.0, "firing step 1 m", color=DIM, fontsize=8, va="center")
    for i, (x, y) in enumerate(G.TURRETS):
        turret_fp(a, x, y, "T%d" % (i + 1))
    for i, x in enumerate((-16, 16)):
        turret_fp(a, x, 46.5, "T%d (opt.)" % (i + 3), opt=True)
    spot(a, *G.CALLER_SPOT, "#ffb040", "Caller plant (0, 68): 22.9 m from T1/T2 = range + 4.9")
    spot(a, *G.RANGED_SPOT, "#e05040", "Ranged stand (0, 84): out of reach (35 m range)")
    spot(a, 0, 40, "#6fa0e0", "player (F4 start)", dy=-3.5)
    a.annotate("", xy=(0, 50), xytext=(0, 96), arrowprops=dict(arrowstyle="->", color="#c06050", lw=1.5))
    a.text(0.8, 94, "raiders from the lane (north)", color="#e08070", fontsize=8.5)
    a.text(-39, 23.5, "T1/T2 are the pads already in Gym v01 (±8, 46.5). T3/T4 (±16, 46.5) are optional,\n"
                      "for the bot's 3-6 turret test. Each pad: 2x2 + 1 free tile east for the inserter / hand feed.",
           color=DIM, fontsize=8.5, va="bottom")
    # ---------------- B: around the engine (engine-local: origin = engine centre, +y = north; south = the open face)
    style(b, "B. Around the engine: early pads (heat R 50) and port pads (R 80)", (-85, 85), (-100, 46))
    for R, lab, al in ((80, "R 80 (stage 2)", 0.05), (65, "R 65", 0.05), (50, "R 50 (start)", 0.10)):
        b.add_patch(Wedge((0, 0), R, 225, 315, fc="#ff9a40", ec="#ff9a40", alpha=al, lw=0.8, zorder=1))
        b.text(R * math.cos(math.radians(300)) + 1, R * math.sin(math.radians(300)), lab, color="#ffb070", fontsize=8)
    b.add_patch(Rectangle((-23.5, -23.5), 47, 47, fc="#3a3733", ec="#999", lw=1.2, zorder=4))
    b.text(0, 0, "ENGINE\n(47 m)", color=INK, ha="center", va="center", fontsize=10, weight="bold", zorder=5)
    b.text(0, -21, "open face (south)", color=GOLD, ha="center", fontsize=8.5, zorder=5)
    b.add_patch(Rectangle((-85, -74), 72.5, 1, fc="#b8b0a4", ec="none", zorder=4))
    b.add_patch(Rectangle((12.5, -74), 72.5, 1, fc="#b8b0a4", ec="none", zorder=4))
    b.text(-84, -77.5, "Gasket wall (row 73)", color=INK, fontsize=8.5)
    b.text(0, -78, "port 25 m", color=INK, fontsize=8.5, ha="center")
    b.annotate("", xy=(0, -70), xytext=(0, -97), arrowprops=dict(arrowstyle="->", color="#c06050", lw=1.5))
    b.text(1, -96, "raids come in at the port", color="#e08070", fontsize=8.5)
    for i, (x, y) in enumerate(((-17, -38), (0, -44), (17, -38))):
        turret_fp(b, x, y, "E%d" % (i + 1))
    for i, x in enumerate((-16, 16)):
        turret_fp(b, x, -69, "P%d" % (i + 1))
    b.text(-84, 45, "Heat = build area (Locked 12-02): the turret needs heat, so the first pads sit inside R 50 in the south fan.\n"
                    "E1-E3 (r 41-44) guard the open face. When heat passes the wall (stage 2, R 80), P1/P2 (±16, -69)\n"
                    "cover the port mouth (16.8 m) and 18 m out. The orange wedges = the heat in the south quarter (simplified).",
           color=DIM, fontsize=8.5, va="top")
    fig.suptitle("Gun turret (working name): pad positions v01, top-down, metres. PROPOSED", color=INK, fontsize=16, weight="bold", x=0.01, ha="left")
    fig.text(0.01, 0.935, "Yellow circle = 18 m range.  Grey square = the 2x2 turret.  Yellow tile = the ammo hatch side (east), keep it free for an inserter.",
             color=GOLD, fontsize=10.5, weight="bold")
    fig.tight_layout(rect=(0, 0, 1, 0.93))
    out = os.path.join(TD, "LD - Turret pads v01.png"); fig.savefig(out, dpi=100, facecolor=BG); print("WROTE", out)


def F(s, b=False):
    return ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)


def model_card():
    TILES = [("LD_Turret_s0_hero_34.png", "3/4 view with the Master (1.8 m). Yellow = ammo hatch (east side)", None),
             ("LD_Turret_s0_ortho_side.png", "Side (ortho): 2 x 2 m, 1.8 m tall; barrel axis 1.3 m; muzzle 0.85 m past the edge", None),
             ("LD_Turret_s0_eye_6m.png", "Third person, 6 m away", ((800, 470), 700)),
             ("LD_Turret_s0_eye_18m_range.png", "Third person at its range edge, 18 m (inset = true size)", ((800, 460), 380)),
             ("LD_Turret_s0_ortho_top.png", "Top: copper heat fins west, ammo bin + hatch east, barrel rests north (+Y)", None),
             ("LD_Turret_s0_f4_context_eye.png", "In the F4 base: T1/T2 on their pads behind the wall", None)]
    TW, TH, Gp = 780, 439, 14
    W = Gp * 3 + TW * 2; H = 110 + 3 * (TH + 38 + Gp) + 190
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    d.text((Gp, 14), "Gun turret (working name): stage-0 grey box v01", font=F(28, True), fill=INK)
    d.text((Gp, 54), "Spec: Systems E3 v01 §9: 2x2, needs heat, no power, range 18 m, 10 clips, inserter feed.  228 verts / 380 tris.  Workbench, grey-box colours only.",
           font=F(16), fill=DIM)
    d.text((Gp, 80), "Head + barrel turn on TUR_Pivot.  Art does the look later (PS2 style: forged steel, not near-black).", font=F(16, True), fill=GOLD)
    for i, (f, cap, crop) in enumerate(TILES):
        x = Gp + (i % 2) * (TW + Gp); y = 110 + (i // 2) * (TH + 38 + Gp)
        src = Image.open(os.path.join(RD, f)).convert("RGB")
        if crop is None:
            tile = src.resize((TW, TH), Image.LANCZOS)
        else:
            (cx, cy), cw = crop; ch = cw * TH / TW
            tile = src.crop((int(cx - cw / 2), int(cy - ch / 2), int(cx + cw / 2), int(cy + ch / 2))).resize((TW, TH), Image.LANCZOS)
            ins = src.resize((240, 135), Image.LANCZOS); ImageDraw.Draw(ins).rectangle((0, 0, 239, 134), outline=INK, width=2)
            tile.paste(ins, (TW - 248, TH - 143))
        im.paste(tile, (x, y)); d.text((x, y + TH + 8), cap, font=F(17, True), fill=INK)
    y0 = 110 + 3 * (TH + 38 + Gp) + 6
    d.text((Gp, y0), "For the Coder (FBX: ArtSource/Buildings/Turret/PH_Turret_s0_v01.fbx; origin = footprint centre on the ground)", font=F(18, True), fill=GOLD)
    rows = ["TUR_Pivot    (0, 0, 1.0)      yaw pivot. Head, shield, jacket, barrel, brake and sight are its children: rotate it about up",
            "TUR_Muzzle   (0, 1.85, 1.3)   muzzle point, child of TUR_Pivot; its arrow = the shot direction (Blender +Y = the barrel at rest)",
            "TUR_AmmoIn   (1.0, 0, 0.6)    ammo hatch on the east side: where the inserter drops clips (arrow points into the bin)",
            "Static parts: Footing (2x2 x 0.1), Base, Pedestal, SlewRing, AmmoBin, AmmoHatch, FeedLip, FeedChute, HeatFin0-3.  Collider: one 2x2 x 1.8 box"]
    for i, r in enumerate(rows):
        d.text((Gp, y0 + 34 + i * 30), r, font=ImageFont.truetype("C:/Windows/Fonts/consola.ttf", 17), fill=INK)
    out = os.path.join(TD, "LD - Turret s0 v01 card.png"); im.save(out); print("WROTE", out)


if __name__ == "__main__":
    pads_card(); model_card()
