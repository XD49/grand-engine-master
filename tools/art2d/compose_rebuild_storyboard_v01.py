# Art, 2026-12-04: TOWER REBUILD STORYBOARD v01 sheet. Six frames from tools/blender/make_art_rebuild_storyboard_v01.py
# (Blender only, Eevee, no AI), beats from GM's "Rebuild sequence v02" (office/gm 3ad6c12) §2A and §6.
# Run: python tools/art2d/compose_rebuild_storyboard_v01.py
import os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FD = os.path.join(ROOT, "ArtSource", "Concept", "EngineRebuild")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Tower rebuild storyboard v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178)
FRAMES = [("f1_ruin", "1  RUIN", "0 s", ["The stub at 0.38 of its height, jagged top, the cast lining", "standing above the stone. The crane lies folded in the", "hollow well, snow on its top. Night-cold value."]),
          ("f2_heat", "2  HEAT", "1-3 s", ["The lever is thrown. Dull orange glow through the cracks", "and up the cast spine. A heat line runs along the east", "face; the frost behind it melts back to wet dark stone."]),
          ("f3_crane_rises", "3  THE CRANE RISES", "3-5 s", ["The dark bronze jib rises out of the stub: gold at the", "shrink-fit rings, pins and sheave, one stone counterweight.", "The cast-link chain drops into the talus."]),
          ("f4_lift", "4  THE LIFT", "5-10 s", ["Two courses are back. One big block hangs on the chain,", "ash and snow streaming off it; dots (course) and notches", "(place in the ring) on its face. The talus is thinner."]),
          ("f5_seat", "5  THE SEAT", "on a firing beat", ["The block drops in: a dry thud, a puff of ash and frost at", "the seam. Course 3 is in. Hairline dry joints; old soot", "darkens the rebuilt stone toward the top."]),
          ("f6_whole_lit", "6  WHOLE AND LIT", "13-15 s", ["The whole tower (the original, unmoved) is back; the", "crane folded away inside; the top fire lit; the east face's", "dot on the step row glows. The talus is gone."])]
PAD, TW, TH = 24, 1152, 768
W = PAD + 3 * (TW + PAD); HEAD = 330; CAP = 190
H = HEAD + 2 * (TH + CAP + PAD) + 260
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 22), "TOWER REBUILD STORYBOARD v01: the god rebuilds its own body (the east tower, 2nd face woken)", font=F(54, True), fill=AMB)
d.multiline_text((PAD, 100),
    "Six key frames from GM's Rebuild sequence v02 §6 (office/gm 3ad6c12), on the GM-approved ruin v03 (40d4f65). Blender only, Eevee, no AI. One camera, so the frames cut cleanly.\n"
    "Timings are GM's guesses; Systems sets them in play. The east tower is the NE corner tower: the faces go round from the SE tower (south, first fire), so east = NE.\n"
    "The swing crane is a PROPOSED new Ancient part (GM §5.3): cast dark bronze, pinned joints, shrink-fit rings, a cast-link chain, one stone counterweight, thick curved arms,\n"
    "no bolts, rivets or welds. Its silhouette should rhyme with the Master's Jib, but the Jib is bolted angle iron. It lives in the stub's well and shows only during a rebuild.\n"
    "Storyboard only: the ruin v03 file was opened and never saved, and no locked part moved. Grey-box shapes; the look (soot rays, bronze wear, course marks) is for the texture pass.",
    font=F(27), fill=TXT, spacing=9)
y = HEAD
for i, (f, title, t, lines) in enumerate(FRAMES):
    col, row = i % 3, i // 3
    x = PAD + col * (TW + PAD); yy = y + row * (TH + CAP + PAD)
    im = Image.open(os.path.join(FD, "ART_Rebuild_NE_%s_v01.png" % f)).convert("RGB").resize((TW, TH), Image.LANCZOS)
    sheet.paste(im, (x, yy))
    d.text((x, yy + TH + 10), title, font=F(36, True), fill=AMB)
    d.text((x + TW - d.textlength(t, font=F(30)) - 4, yy + TH + 14), t, font=F(30), fill=DIM)
    d.multiline_text((x, yy + TH + 58), "\n".join(lines), font=F(27), fill=TXT, spacing=7)
y = HEAD + 2 * (TH + CAP + PAD) + 10
d.multiline_text((PAD, y),
    "Not shown in v01 (for later boards): the face lift, beat 5 of §2A (step blocks, then both stair flights; the rubble slope clears); the Turn arm lighting on the crown seat;\n"
    "first fire (the south tower's crane only rises, lights and folds, and the crack stays); the crown on the fourth face (four cranes, one piece per beat, 1-3-4-2); the Hands on side 3+.\n"
    "No figures in these frames: the Master (at the Lectern, frame 2) is off camera at this angle. The crane is placeholder shapes; its design sheet is the next Art step if GM wants it.",
    font=F(27), fill=DIM, spacing=10)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
