# Board card for art-ps2-try round 2 (board round 8 Revise): flow grime, courses into the door, per-element depth,
# GM's lore-accurate details. Art, 2026-12-02. Run after tools/blender/make_ps2_bigtex_r2.py (v15).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
C = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib")
IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(p, w, h, box=None, f=Image.NEAREST):
    im = Image.open(p).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), f)
def cap(d, xy, t, s=17, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
BTX = os.path.join(C, "bigtex"); TX = os.path.join(C, "tex", "v15")

img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "PS2 texture test, round 2: dirt follows the stone, courses run into the door, lore-true marks", font=F(26), fill=ORANGE)
# row 1: before / after (close camera) + the door close-up
W, H = 520, 293
img.paste(ld(os.path.join(BTX, "BT_close_B_sheets_v13.png"), W, H), (8, 50)); cap(d, (18, 58), "Round 1: grime splatted everywhere, made-up runes")
img.paste(ld(os.path.join(BTX, "BT_close_R2_v15.png"), W, H), (8 + W + 8, 50)); cap(d, (18 + W + 8, 58), "Round 2: each stroke has its own band", 17, ORANGE)
img.paste(ld(os.path.join(BTX, "BT_door_R2_v15.png"), 528, 298, (80, 56, 480, 282)), (1064, 50))
cap(d, (1074, 58), "Door close-up (test wall)", 17, ORANGE)
# row 2: the sheets themselves, labelled
y = 362
d.text((16, y), "The sheets (128 px = 1 m, 16 colours). Every stain starts at an element and runs where water would run:", font=F(19), fill=TXT)
y += 32; sw = 250
names = (("step1", "Step 1 intake: open-valve marks,", "coolant drains (green + salt)"), ("step2", "Step 2 compression:", "closed-valve marks, tighter courses"),
         ("step3", "Step 3 power: the big 1-3-4-2", "dot row, iron clamps, rust runs"), ("step4", "Step 4 exhaust: vent slots,", "soot climbing up (heat rises)"))
for i, (n, t1, t2) in enumerate(names):
    x = 8 + i * (sw + 8); img.paste(ld(os.path.join(TX, "SHEET_%s.png" % n), sw, sw), (x, y))
    d.text((x, y + sw + 4), t1, font=F(15), fill=TXT); d.text((x, y + sw + 22), t2, font=F(15, False), fill=GREY)
xt = 8 + 4 * (sw + 8)
img.paste(ld(os.path.join(TX, "SHEET_tower.png"), 230, 460), (xt, y))
d.text((xt + 238, y), "Tower (south face)", font=F(16), fill=ORANGE)
for j, t in enumerate(("Cast-iron liner bands on", "course lines: rust and rain", "run down, stop on the next band.", "",
                       "Louvre under the cap: soot", "runs down to the band.", "", "Order mark: the plus with", "the south arm filled, 1 dot.",
                       "", "Round seal-door: ring stones", "sit in the courses; bronze", "toothed ring; 1-3-4-2 lock dots;", "plus at the centre.", "",
                       "Heat-blued burn rays and", "cracks at the top (the", "Burnout blew out of the top).")):
    d.text((xt + 238, y + 24 + j * 19), t, font=F(14, False), fill=TXT)
# bottom: what changed
y = 720
d.text((16, y), "What changed (director round 8 notes)", font=F(19), fill=ORANGE)
for j, t in enumerate(("1. Dirt follows the architecture: rain streaks hang from the cornice, rust from each clamp and band, soot from vents; a streak stops",
                       "    on the next ledge and collects there; damp pools at the plinth. The global noise streaks in the dirt bake are switched off.",
                       "2. Courses run into the door: the ring stones and the order-mark panel are cut into the courses, joints line up with them.",
                       "3. Each element has its own depth: a height map per sheet gives bevel light, cavity shadow and a short cast shadow (no extra polygons),",
                       "    and its own wear: bare iron on clamp edges, chipped stone lips.",
                       "4. Details agreed with the GM (reports/engine-brief/GM - Engine details lore list.md): timing marks only, no letters or runes;",
                       "    cast iron mid grey, bronze for holy parts; the four steps = the four strokes.")):
    d.text((16, y + 30 + j * 26), t, font=F(16, False), fill=TXT)
d.text((16, 970), "Same SE corner as round 1 (1.5x engine v1) in the calib light at PS2 size (500 x 282, shown 2x). Shape not final; the steps wait for the play test.", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - PS2 texture test round 2.png"); img.save(p); print("WROTE", p)
