# Art, 2026-12-04: REBUILD STORYBOARD v03 sheet (GM round 3: G4 Turn, fallen crown pieces lifted, first fire 10 s). Ten frames from
# tools/blender/make_art_rebuild_storyboard_v03.py (Blender only, Eevee, no AI): one face (east, the NE tower, the 2nd face woken) and the crown.
# Beats from GM's "Rebuild sequence v02" (office/gm 3ad6c12); timings from Systems' "Rebuild timing v01" (office/systems 0abed61).
# Run: python tools/art2d/compose_rebuild_storyboard_v02.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FD = os.path.join(ROOT, "ArtSource", "Concept", "EngineRebuild")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Tower rebuild storyboard v03.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, GLD = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (255, 200, 90)
FP = lambda f: os.path.join(FD, "ART_Rebuild_E_%s_v03.png" % f)
FRAMES = [
 ("f01_ruin", "1  RUIN", "0 s: the face's first ship", ["The east tower is a stub; the crane lies folded in its well.", "Snow and frost over everything. The camera takes over for", "the firer only; raids, frost and heat freeze; the factory runs."]),
 ("f02_heat_crane", "2  HEAT, THE CRANE RISES", "0-2 s", ["Dull orange glow through the cracks. The bronze crane", "rises out of the stub, its arm against the sky. The thaw", "starts at the tower foot: wet dark stone, a hard frost edge."]),
 ("f03_tower_lift", "3  THE TOWER LIFT", "2-5 s, on the beats", ["Blocks seat one per beat in the 1-3-4-2 order. One hangs", "on the chain, ash and snow streaming off it. The talus", "thins; the wet stone spreads down the east tiers."]),
 ("f04_tower_whole", "4  THE TOWER WHOLE", "5-7 s", ["Rebuilt, not renewed: soot-dark blocks toward the top, worn", "edges, one block left missing, the old crack kept. The crane", "turns to the face and lifts the first step block."]),
 ("f05_face_lift", "5  THE FACE LIFT", "7-10 s, on the beats", ["Step blocks go back on the east tiers in the 1-3-4-2 order.", "The rubble slope still covers the stairs. The snow is gone", "from the face; the frost edge is out on the ground."]),
 ("f06_stairs_back", "6  THE STAIRS BACK", "10-12 s", ["Both stone flights are clear again (stone: GM's call).", "The rubble slope is gone. The thaw has reached the", "foot of the face; the snow bank stands beyond it."]),
 ("f07_keystone", "7  THE KEYSTONE (beat left open)", "on the beat, no time added", ["The crane hovers the keystone, the Turn (G4) carved on it, over", "its gold-lit slot behind the Pulpit, on the beat.", "PLAYER-PLACED OR REWARD, DIRECTOR TO PICK."]),
 ("f08_face_dressed", "8  THE FACE DRESSED", "12-15 s", ["The keystone is in. The tower top fire lights; the east dot", "glows on the step row. Inset (plan from above, parts over the", "seat cut away): the Turn's EAST arm lit, three arms dark."]),
 ("f09_crown_rises", "9  THE CROWN RISES (4th face)", "4th face 15 s, then crown 10 s", ["The cranes lift the FALLEN crown from the north foot, one", "piece per bar: cap, collar and ribs are up; the ring rises", "on the 4th bar. All four Turn arms lit; the ground thawed."]),
 ("f10_crown_seated", "10  THE CROWN SEATED", "end of the 10 s: spin-up", ["The crown seats and spins up; four fires lit. The north", "foot is empty but for the impact craters (they stay). Bonus:", "one unbroken bar, hold on the dot flash, still 10 s."]),
]
PAD, TW, TH, COLS = 24, 1152, 768, 4; CAP = 200
W = PAD + COLS * (TW + PAD); HEAD = 380
ROWS = 3; PH = 260
H = HEAD + ROWS * (TH + CAP + PAD) + 70 + PH + 200
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 22), "TOWER REBUILD STORYBOARD v03: one face (east, the 2nd face woken) and the crown", font=F(58, True), fill=AMB)
d.multiline_text((PAD, 104),
    "GM round 3: the v02 fixes are in (the Turn in the approved G4 shape; the cranes lift the FALLEN crown pieces; first fire 10 s). The v01 notes stay: (1) LOW AND NEAR: frames 1-4 are one hero camera at standing height, a gentle push-in, the tower and the crane arm against the sky;\n"
    "frames 5, 6, 8 are one low east camera; the crown is low from the north-north-east. (2) THAW: heat = the build area = the frost line; inside it the snow and frost go and the stone\n"
    "turns wet and dark; a hard snow bank stands at the line, further out each frame. (3) REBUILT, NOT RENEWED: soot-dark blocks toward the top, worn edges, one missing block, the crack.\n"
    "Beats: GM's Rebuild sequence v02 (office/gm 3ad6c12). Times: Systems' Rebuild timing v01 (office/systems 0abed61): first fire 10 s (12 at most); each face 15 s, starting on the face's FIRST SHIP;\n"
    "the 4th face 15 s + a 10 s crown. Times inside a face are Art's split of Systems' 15 s, for Systems to set. On the GM-approved ruin v03 (40d4f65); that file was opened, never saved.\n"
    "Blender only, Eevee, no AI. The swing crane is placeholder shapes (its design sheet comes next). Grey box: no textures, carvings or murals beyond the Turn.",
    font=F(27), fill=TXT, spacing=9)

def fit(im, w, h):
    s = min(w / im.width, h / im.height); return im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
def beat_dots(x, y):   # the play reading of the keystone: four beat dots in the 1-3-4-2 order, the keystone on the last
    d.rectangle((x, y, x + 470, y + 150), fill=(18, 18, 20)); d.text((x + 14, y + 8), "if player-placed: press on the beat", font=F(24, True), fill=TXT)
    for i, n in enumerate(("1", "3", "4", "2")):
        cx = x + 60 + i * 110; last = i == 3
        d.ellipse((cx - 26, y + 52, cx + 26, y + 104), fill=GLD if last else (90, 90, 95), outline=(255, 255, 255) if last else None, width=4)
        d.text((cx - 8, y + 62), n, font=F(28, True), fill=(20, 20, 20))
    d.text((x + 14, y + 112), "the keystone seats on the last beat", font=F(22), fill=DIM)

for i, (f, title, t, lines) in enumerate(FRAMES):
    col, row = i % COLS, i // COLS
    x = PAD + col * (TW + PAD); y = HEAD + row * (TH + CAP + PAD)
    sheet.paste(fit(Image.open(FP(f)).convert("RGB"), TW, TH), (x, y))
    if f == "f08_face_dressed" and os.path.exists(FP(f + "_inset")):
        ins = fit(Image.open(FP(f + "_inset")).convert("RGB"), 460, 307); ix, iy = x + TW - ins.width - 12, y + 12
        d.rectangle((ix - 4, iy - 4, ix + ins.width + 3, iy + ins.height + 3), fill=GLD); sheet.paste(ins, (ix, iy))
        d.rectangle((ix, iy + ins.height - 36, ix + 420, iy + ins.height), fill=(18, 18, 20)); d.text((ix + 8, iy + ins.height - 32), "crown seat, cut-away plan: EAST arm lit", font=F(22, True), fill=TXT)
        for lab, px_, py_ in (("S", ins.width // 2 - 8, 4), ("E", 6, ins.height // 2 - 14), ("W", ins.width - 26, ins.height // 2 - 14)):
            d.text((ix + px_, iy + py_), lab, font=F(26, True), fill=GLD)
    if f == "f07_keystone":
        d.rectangle((x, y, x + TW - 1, y + 62), fill=(120, 70, 10)); d.text((x + 16, y + 12), "PLAYER-PLACED OR REWARD, DIRECTOR TO PICK", font=F(34, True), fill=(255, 235, 190))
        beat_dots(x + 12, y + TH - 162)
    d.text((x, y + TH + 10), title, font=F(34, True), fill=AMB)
    d.text((x + TW - d.textlength(t, font=F(26)) - 4, y + TH + 16), t, font=F(26), fill=DIM)
    d.multiline_text((x, y + TH + 58), "\n".join(lines), font=F(27), fill=TXT, spacing=7)

# the notes block fills the last two tiles of row 3
x = PAD + 2 * (TW + PAD); y = HEAD + 2 * (TH + CAP + PAD); bw = 2 * TW + PAD
d.rectangle((x, y, x + bw, y + TH + CAP - 10), fill=(26, 26, 28))
NOTES = [("CAMERA AND PLAY RULES (Systems)", AMB, True),
         ("- The trigger is the face's FIRST SHIP. The camera takes over for the firer only; other players keep their own view.", TXT, False),
         ("- Raids, frost and heat freeze for the scene. The factory keeps running.", TXT, False),
         ("- The first viewing is never skippable.", TXT, False),
         ("- First fire (the south tower, 10 s, 12 at most) is not drawn here: its crane only rises, lights and folds; the crack stays.", TXT, False),
         ("", TXT, False),
         ("THE KEYSTONE (frame 7), left open", AMB, True),
         ("- One frame that reads both ways: the crane hovers the keystone over its slot, on the beat.", TXT, False),
         ("- Player-placed: the player presses on the beat (the dots show the play reading). Reward: the same shot, watched.", TXT, False),
         ("- No time is added either way: it sits inside the face's 15 s. The director picks.", TXT, False),
         ("", TXT, False),
         ("THE CROWN (frames 9-10)", AMB, True),
         ("- 10 s: four pieces, one per bar, then the spin-up. Hidden 1-3-4-2 bonus: the crown lifts in one unbroken bar", TXT, False),
         ("  and holds on the dot flash; still 10 s.", TXT, False),
         ("", TXT, False),
         ("KEPT AS GREY BOX", AMB, True),
         ("- The other faces' stone damage is left as in ruin v03; only the east face is rebuilt in frames 1-8.", TXT, False),
         ("- Faces go in free order, the south always first; this board shows the east as the 2nd face.", TXT, False),
         ("- The crown is rebuilt from its own fallen pieces; the craters at the north foot stay forever.", TXT, False)]
yy = y + 20
for ln, col, b in NOTES:
    d.text((x + 24, yy), ln, font=F(28 if b else 26, b), fill=col); yy += 42 if ln else 18

# phone-size read test: all ten frames at the width they get on a phone
y = HEAD + ROWS * (TH + CAP + PAD) + 10
d.text((PAD, y), "PHONE-SIZE READ TEST: each frame at 360 px wide (about a phone in landscape, half screen)", font=F(32, True), fill=AMB)
x = PAD; y += 56
for f, *_ in FRAMES:
    im = fit(Image.open(FP(f)).convert("RGB"), 360, 240)
    if x + im.width > W - PAD: break
    sheet.paste(im, (x, y)); x += im.width + 16
y += PH - 10
d.multiline_text((PAD, y),
    "Frame: +y south, -y north, -x east. The towers sit on the corners; the east face's tower is the NE corner tower. Art's beat times inside the 15 s are a split for Systems to set.\n"
    "Next after GM approval: the swing crane design sheet (cast dark bronze, curved, pinned, one stone counterweight, cast links; it rhymes with the Jib's outline, never its bolts).",
    font=F(27), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
