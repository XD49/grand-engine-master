"""Knocker A production v01, step 5 sheet: cleaned model in 4 views beside the Master, bone-colour check, key-pose strips per action,
plus the walk GIF and the export checklist md.
Run: python reports/art/tripo/prod-v01/compose_knocker_prod_rig_v02.py  (Pillow only, no GPU)
Reads renders/KnA_prod_clean_v01r_*.png, renders/KnA_rig_v02_*.png, renders/gif_walk_v02/*.png, stats_rig_v02.json, stats_prod_clean_v01.json.
Writes (refuses to overwrite): art-knocker-a-prod-rig-v02.png, renders/KnA_rig_v02_walk.gif, Knocker A prod v01 - export checklist.md
"""
import os, sys, json, glob
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); R = os.path.join(HERE, "renders")
OUT = os.path.join(HERE, "art-knocker-a-prod-rig-v02.png"); GIF = os.path.join(R, "KnA_rig_v02_walk.gif")
MD = os.path.join(HERE, "Knocker A prod v01 - export checklist.md")
if any(os.path.exists(p) for p in (OUT, GIF, MD)): sys.exit("exists: bump the version")
st = json.load(open(os.path.join(HERE, "stats_rig_v02.json"))); s1 = json.load(open(os.path.join(HERE, "stats_prod_clean_v01.json")))
F = "C:/Windows/Fonts/"
title = ImageFont.truetype(F + "arialbd.ttf", 32); sub = ImageFont.truetype(F + "arial.ttf", 18)
lab = ImageFont.truetype(F + "arialbd.ttf", 20); body = ImageFont.truetype(F + "arial.ttf", 18); small = ImageFont.truetype(F + "arial.ttf", 16)
BG, ORA, TXT, DIM, FRAME = (34, 34, 34), (240, 164, 64), (230, 230, 230), (160, 160, 160), (80, 80, 80)
PAD, GAP = 40, 12
T = 420; W = PAD * 2 + 5 * T + 4 * GAP
im = Image.new("RGB", (W, 4200), BG); d = ImageDraw.Draw(im)
A = st["actions"]; HIT = st["hit_frame"]["frame"]
d.text((PAD, 26), "Knocker A production v01: rigged and animated (director's Tripo Studio model, cleaned by hand; no credits)", font=title, fill=ORA)
d.text((PAD, 72), "%s tris, %d bones (11 deform, rigid weights), 5 actions at 30 fps, 1024 PS2 atlas, 5.3 m. Front = Blender -Y -> Unity +Z. "
       "Same s1 cameras, Master 1.8 m, Eevee." % (format(st["tris"], ","), len(st["bones"])), font=sub, fill=DIM)
def tile(path, x, y, size, cap=None):
    im.paste(Image.open(path).convert("RGB").resize((size, size), Image.LANCZOS), (x, y)); d.rectangle((x - 1, y - 1, x + size, y + size), outline=FRAME)
    if cap: d.text((x + 6, y + 6), cap, font=lab, fill=ORA)
y = 120
d.text((PAD, y), "Cleaned model, 4 views + bone colours", font=lab, fill=ORA); y += 30
for i, k in enumerate(("front", "side", "back", "threeq")):
    tile(os.path.join(R, "KnA_prod_clean_v01r_%s.png" % k), PAD + i * (T + GAP), y, T, {"front": "Front", "side": "Left (claw)", "back": "Back", "threeq": "3/4"}[k])
tile(os.path.join(R, "KnA_rig_v02_bones_front.png"), PAD + 4 * (T + GAP), y, T, "Bones")
y += T + 10
d.text((PAD + 4 * (T + GAP), y), "green hammer, cyan shoulder, red head, blue spine,", font=small, fill=DIM)
d.text((PAD + 4 * (T + GAP), y + 20), "yellow hips, orange/blue legs, pink claw", font=small, fill=DIM); y += 56
KEYS = {"idle": [0, 30], "walk": [0, 10, 20, 30], "smash": [0, 16, 22, HIT, 40], "hit_react": [0, 4, 12], "death": [8, 24, 36, 46, 70]}
CAP = {("smash", 16): "wind-up", ("smash", HIT): "HIT", ("smash", 22): "swing", ("walk", 0): "R contact", ("walk", 20): "L contact",
       ("walk", 10): "passing", ("walk", 30): "passing", ("hit_react", 4): "peak", ("death", 24): "knees go", ("death", 46): "lands", ("death", 70): "still"}
P = 330
for an, frames in KEYS.items():
    a = A[an]
    d.text((PAD, y), "%s   frames %d-%d (%.2f s)%s   %s" % (an, a["frames"][0], a["frames"][1], a["seconds"], ", loop" if a["loop"] else "", a["notes"]), font=lab, fill=ORA); y += 30
    for i, f in enumerate(frames):
        x = PAD + i * (P + GAP)
        tile(os.path.join(R, "KnA_rig_v02_%s_f%02d.png" % (an, f)), x, y, P)
        d.text((x + 6, y + P - 26), "f%d %s" % (f, CAP.get((an, f), "")), font=lab, fill=(255, 90, 70) if CAP.get((an, f)) == "HIT" else TXT)
    y += P + 24
d.text((PAD, y), "Walk GIF: renders/KnA_rig_v02_walk.gif (20 frames, every 2nd frame). Rig: knocker_prod_rig_v02.py (v01 sent two hammer rivets to the "
       "wrong bone). FBX: export/KnockerA_rig_v02.fbx + T_KnockerA_rig_v02.png + _emit.png", font=sub, fill=DIM)
im = im.crop((0, 0, W, y + 44)); im.save(OUT); print("WROTE", OUT, im.size)

fr = [Image.open(p).convert("P", palette=Image.ADAPTIVE, colors=128) for p in sorted(glob.glob(os.path.join(R, "gif_walk_v02", "walk_*.png")))]
fr[0].save(GIF, save_all=True, append_images=fr[1:], duration=int(2000 / 30), loop=0); print("WROTE", GIF, len(fr))

rows = "\n".join("| %s | %d-%d | %.2f s | %s | %s |" % (n, a["frames"][0], a["frames"][1], a["seconds"], "yes" if a["loop"] else "no", a["notes"]) for n, a in A.items())
ppb = ", ".join("%s %d" % kv for kv in sorted(st["parts_per_bone"].items()))
md = f"""# Knocker A, production v01: export checklist

Source: the director's Tripo Studio model (`studio-director-v01`), cleaned, rigged and animated by hand in Blender 5.1. No Tripo or Meshy credits.

## Files (all out of git; the Office Lead decides how they reach the Unity coder)

- `reports/art/tripo/prod-v01/export/KnockerA_rig_v02.fbx`: armature + mesh + all 5 actions
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02.png`: albedo atlas (the FBX names it by file name only, so keep it beside the FBX)
- `reports/art/tripo/prod-v01/export/T_KnockerA_rig_v02_emit.png`: emission mask (only the slit, #FF3B2E; black elsewhere)
- Source: `prod-v01/PH_KnockerA_rig_v02.blend` (rig and actions), `prod-v01/PH_KnockerA_prod_clean_v01.blend` (step 1)

## Mesh

| Item | Value |
|---|---|
| Triangles | {st['tris']:,} (budget about 5k; Tripo raw {s1['raw_tris']:,}) |
| Vertices | {st['verts']:,} |
| Size | {st['size_m'][0]} x {st['size_m'][1]} x {st['size_m'][2]} m (W x D x H); the s1 v02 height of 5.3 m |
| Origin | between the feet, on the ground (the feet midpoint was moved to x = 0) |
| Materials | 1 (`M_KnockerA_prod_v01`) |
| Texture | {st['texture'][0]} x {st['texture'][1]}, about {s1['texel_px_per_m']:.0f} px/m (stage 1 target 64), 16 colours. Set Filter Mode = Point, no mipmaps or Point mips, Compression none |
| Emission | use `_emit.png` as the emission map, colour #FF3B2E, strength about 3 |
| Open edges | {s1['open_edges']} on thin single-sided plates; left as they are (no holes at game distance). Use a two-sided or cull-off shader only if gaps show |

## Axis and import settings

- Built facing Blender -Y with Z up (the project rule, as in `tools/blender/make_creatures_s0.py`).
- Exported with Forward -Z, Up Y, Apply Scalings = FBX All, scale 1.0, Apply Unit on, no leaf bones.
- In Unity it faces **+Z** (LookRotation forward) with its feet at the root. Import with Scale Factor 1 and Convert Units on. Checked by re-importing the FBX into Blender: head on the front side, height 5.30 m, scale 1.0.

## Rig

- {len(st['bones'])} bones: {', '.join(st['bones'])}. `root` does not deform; it carries the death fall.
- Hierarchy: root > hips > spine > head / shoulder_R > hammer / claw_upper > claw_lower; hips > thigh > shin (per side).
- `hammer` pivots at the shoulder bracket and carries the whole column, the bracket, the top spikes and the spiked head.
- Rigid weights: every part sits whole on one bone at weight 1.0; 0 unweighted vertices. The 228 tiny parts (rivets, spikes, chain links) follow the bone of the nearest big part (hammer-zone parts always go to `hammer`).
- Parts per bone: {ppb}.
- Animation type: Generic (not Humanoid).

## Actions (30 fps; Blender's importer shows each range one frame later, starting at 1)

| Action | Frames | Length | Loop | Notes |
|---|---|---|---|---|
{rows}

**Hit frame: smash frame {HIT} ({st['hit_frame']['seconds']:.3f} s)**. Put the damage or shake event here. The wind-up top is at frame 16; the swing eases in, so it speeds up into the hit.

Walk is in place (no root motion); the root and hips stay over the origin. Drive the move speed from code, about 1.2 m/s to match the stride.

## Known limits

- The death fall uses `root` rotation, so turn root motion off in Unity, or the capsule will tip over.
- The front tabard is on `hips`, so it does not swing on its own.
- No blend shapes, no IK, no LODs.
"""
open(MD, "w", encoding="utf-8").write(md); print("WROTE", MD)
