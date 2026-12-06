"""Information audit v01 (6 Dec). Director: "Check each screen. What are the most important information... too much text."
Every NOW picture is a real game capture from reports/playtest/ (4 Dec build). LEAN = the same capture with the old HUD painted
out, greyed, and plain grey boxes for what stays (same style on every screen). Tiers: A must read at a glance (max 3),
B glance sometimes, C on demand, D remove or merge.
Run: python audit_v01.py -> reports/explore/ui/UI - Information audit v01 - <screen>.png"""
import os
from PIL import Image, ImageDraw, ImageEnhance
from look_v04 import DST, fb, BONE, BONE_D
from rev_real_v01 import paint_out

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
PT = os.path.join(ROOT, "reports", "playtest")
GOLD, BONEC, GREY, DARK = (242, 178, 38), (226, 216, 192), (140, 144, 150), (80, 82, 88)
TC = {"A": GOLD, "B": BONEC, "C": GREY, "D": DARK}

OBJ, TRAYS, RING, HOTBAR = (12, 30, 532, 66), (1440, 28, 1724, 146), (1728, 10, 1900, 186), (646, 822, 1274, 888)
BBOX = (680, 295, 1240, 608)

# each element: (number, what it is / says, box on the capture or None = not in this capture (from code), words now, tier, goes to, words after)
S = {}
S["walk"] = dict(
    title="1. Walking, third person", cap="2026-12-04_08-03_third_2_walk.png", one="Is the engine still hot, and for how long?",
    old=[OBJ, TRAYS, RING],
    els=[(1, "Objective line 'Wake engine stage 2: smelt 2,000 bars'", OBJ, 6, "B", "short, quiet: 'Stage 2' + a thin bar + '2,000'", 3),
         (2, "Trays plate FUEL / ORE / BARS / STAGE (4 bars, 8 numbers)", TRAYS, 9, "C", "hold Alt, or the engine window; the stage bar merges into 1", 0),
         (3, "Engine ring 'COLD coal 0' / 'LIT burning' / 'm:ss until cold' + Noise dots", RING, 3, "A", "keep: the time to cold, no sub word; Noise dots stay", 1),
         (4, "Hotbar, 10 slots, digits + counts", HOTBAR, 15, "A", "keep (hotbar A lock); held-item line per C4", 15),
         (5, "Prompt band 'Hold E: ...' (near things)", None, 8, "A", "keep, one line, only near something", 6),
         (6, "SmeltLine, centre screen: 'BONUS 40% 2:10 ~12 bars/min 24 ore in the trays coal 11'", None, 14, "D", "merge: hot time into the ring's arc; the rest to C", 0),
         (7, "Research line 'Researching X' + bar + %", None, 3, "B", "keep small, only while researching", 3),
         (8, "Hint line (tutorial / once-hints)", None, 9, "C", "only in the state it is about", 0),
         (9, "Centre pop '{BAR} x2!' / 'ENGINE LEVEL n' + sub lines", None, 14, "D", "remove (loud, casino feel)", 0),
         (10, "Flash banners (about 30 kinds, many 8-15 words)", None, 10, "D", "keep only danger flashes, 4 words max", 3),
         (11, "Carry plate CARRY n / POWER (auto-hides)", None, 2, "B", "keep (carry auto-hide lock)", 2)],
    lean=[((1750, 24, 1890, 164), "Engine ring: 2:10\nhot-time arc\nNoise dots", "A"),
          ((646, 822, 1274, 888), "Hotbar (lock A)", "A"),
          ((740, 740, 1180, 790), "Prompt, only near something", "A"),
          ((20, 24, 420, 70), "Stage 2  ===--  2,000", "B"),
          ((20, 836, 250, 882), "carry (auto-hides)", "B")])

S["build"] = dict(
    title="2. Building, iso view", cap="2026-12-04_08-03_third_b_belt_placed.png", one="Can I place it here?",
    old=[OBJ, TRAYS, RING, BBOX, (920, 792, 1000, 820), (1080, 525, 1210, 552)],
    els=[(1, "Objective line", OBJ, 6, "B", "as walking", 3),
         (2, "Trays plate", TRAYS, 9, "C", "Alt / engine window", 0),
         (3, "Engine ring '3:22 until cold'", RING, 3, "B", "keep, ring only", 1),
         (4, "Black Box report over the build view (about 70 words, 'Press any key')", BBOX, 71, "D", "never over play: last ship goes to the engine window (C)", 0),
         (5, "Held name 'Belt' over the hotbar", (920, 792, 1000, 820), 1, "A", "C4 held-item line: '[LMB] Place [RMB] Remove [R] Rotate' for 3 s", 7),
         (6, "Hotbar, selected slot raised", HOTBAR, 15, "A", "keep (hotbar A)", 15),
         (7, "Cursor label '23 Belt  R rotate' / errors 'Tile is taken' (red)", (1080, 525, 1210, 552), 3, "A", "keep at the cursor; errors in bone + hatch ghost (lock), not red", 3),
         (8, "Alt labels on buildings (hold Alt)", None, 4, "C", "keep, on demand", 4),
         (9, "State icons over buildings", None, 0, "B", "keep (icons, no words)", 0)],
    lean=[((940, 506, 1330, 566), "cursor: Belt / can't place", "A"),
          ((700, 768, 1220, 814), "held: Place  Remove  Rotate (3 s)", "A"),
          ((646, 822, 1274, 888), "Hotbar (lock A)", "A"),
          ((1750, 24, 1890, 164), "Engine ring", "B"),
          ((20, 24, 420, 70), "Stage 2  ===--  2,000", "B")])

S["rev"] = dict(
    title="3. Revving at the lever (REV section view)", cap="2026-12-04_08-03_third_8_rev_view.png",
    one="Where is the needle against the green window (and is the heat near the red)?",
    old=[(660, 6, 1262, 238), TRAYS, RING, (1132, 498, 1418, 788)],
    els=[(1, "RATIO 'x1'", (668, 18, 800, 80), 2, "B", "onto the rev gauge (gear drum)", 0),
         (2, "FORGES IF SHIPPED NOW '3 bars' + '12 ore +90 score'", (812, 18, 955, 88), 9, "D", "one drum '3' BARS under the gauge ('score' goes)", 2),
         (3, "PERFECT STREAK '0' + '2 in a row: fire'", (955, 18, 1095, 88), 8, "D", "remove ('streak' is a casino word); a 0.45 s grade stamp at the needle instead", 1),
         (4, "COAL LEFT '11' + 'dry in 27s'", (1095, 18, 1245, 88), 6, "B", "a coal arc inside the heat dial", 0),
         (5, "Firing row, 4 dots", (668, 85, 800, 110), 4, "D", "merge into the shift lights", 0),
         (6, "SHIFT help sentence (11 words)", (850, 112, 1190, 132), 11, "C", "tutorial once, then gone", 0),
         (7, "Key line 'HOLD Q rev, E shift HOLD F ship V vent'", (850, 150, 1120, 170), 10, "B", "one painted key line; hides after the first 15 min (C4 rule)", 11),
         (8, "Heat half-dial + 'HEAT: nothing melts below the red'", (668, 110, 840, 225), 7, "A", "own heat dial (A) or heat sub-dial in the rev gauge (B)", 1),
         (9, "Trays plate", TRAYS, 9, "C", "hidden while revving", 0),
         (10, "LIT ring", RING, 2, "D", "hidden while revving (the view shows it)", 0),
         (11, "Rev gauge panel: 270 deg, 2..20, gear '1', 'x100 rpm . gear', 10 lights", (1132, 498, 1418, 788), 23, "A", "the hero: bigger, painted, above-right of the Master; 6 numbers", 7),
         (12, "SmeltLine row 2 'SHIP NOW: BONUS 40% for 2:10 hold F'", None, 9, "D", "one drum '2:10' HOT ('bonus' goes)", 2),
         (13, "Flashes: 'IN THE RED: PAYS DOUBLE. HOW FAR WILL IT GO?' etc.", None, 9, "D", "remove ('pays', 'double' = casino); danger only", 0)],
    lean=[((1450, 70, 1850, 520), "REV gauge (hero)\nneedle, green window,\nshift lights, gear,\nship-hold ring on the hub", "A"),
          ((1232, 100, 1428, 300), "HEAT dial\n(or a sub-dial in\nthe rev gauge)", "A"),
          ((1530, 540, 1770, 620), "drums: BARS 3  HOT 2:10", "B"),
          ((700, 822, 1220, 866), "key line (hides after 15 min)", "B")])

S["ship"] = dict(
    title="4. Just after a ship", cap="2026-12-04_08-03_third_9_after_ship.png", one="It shipped: how many bars?",
    old=[OBJ, TRAYS, RING, BBOX, (820, 232, 1100, 285)],
    els=[(1, "Flash 'BATCH DONE'", (820, 232, 1100, 285), 2, "D", "merge into one stamp", 0),
         (2, "Black Box report, modal, 'Press any key to continue' (about 70 words of maths)", BBOX, 71, "D", "never blocks play; history page in the engine window (C)", 0),
         (3, "Objective line", OBJ, 6, "B", "bar ticks up", 3),
         (4, "Trays plate", TRAYS, 9, "C", "Alt / engine window", 0),
         (5, "Engine ring '3:25 until cold'", RING, 3, "B", "ring only", 1),
         (6, "Hotbar", HOTBAR, 15, "B", "keep (lock)", 15)],
    lean=[((700, 228, 1220, 290), "stamp: SHIPPED  3 bars  (1.5 s)", "A"),
          ((1750, 24, 1890, 164), "Engine ring", "B"),
          ((20, 24, 420, 70), "Stage 2  ===--  2,000", "B"),
          ((646, 822, 1274, 888), "Hotbar (lock A)", "B")])

S["fight"] = dict(
    title="5. Fight (gun out, third person)", cap="2026-12-04_08-03_third_6_gun_out.png", one="Am I about to die, and how many rounds are left?",
    old=[OBJ, RING, (18, 786, 270, 864)],
    els=[(1, "Objective line (dims to 55%)", OBJ, 6, "B", "hidden in fight unless it is the seal task", 0),
         (2, "Engine ring 'COLD coal 0' + Noise", RING, 3, "B", "keep, ring only", 1),
         (3, "Crosshair + hit marker", (935, 420, 985, 465), 0, "A", "keep", 0),
         (4, "Health plate 'HEALTH 100', 10 cells, 'carry 0', '30/30'", (18, 786, 270, 864), 5, "A", "keep: cells + ammo; labels go after the tutorial", 2),
         (5, "Power Stroke plate + pips (bottom right)", None, 2, "B", "pips only", 0),
         (6, "Edge arrow 'SEAL' / 'BREAK-IN'", None, 1, "A", "keep; the threat direction", 1),
         (7, "Fight flashes (about 15 kinds, up to 14 words)", None, 10, "D", "danger only, 4 words max", 3),
         (8, "One-time key hints 'WASD move SHIFT run ...'", None, 12, "C", "tutorial only", 0)],
    lean=[((935, 420, 985, 465), "+", "A"),
          ((20, 800, 270, 862), "health cells  30/30", "A"),
          ((1540, 410, 1900, 470), "edge arrow (threat side)", "A"),
          ((1750, 24, 1890, 164), "Engine ring", "B"),
          ((1640, 820, 1890, 862), "power stroke pips", "B")])

S["tutorial"] = dict(
    title="6. Tutorial step 1 (prompts)", cap="2026-12-04_07-45_tutorial_step1.png", one="What do I press now?",
    old=[(12, 30, 512, 66), TRAYS, RING, (785, 755, 1135, 792), (18, 838, 270, 884)],
    els=[(1, "Tutorial goal 'Gather the spilled coal and ore (0/30)'", (12, 30, 512, 66), 7, "A", "keep, short: 'Gather the spill 0/30'", 4),
         (2, "Prompt band 'Hold E  Gather the spill (30 coal)'", (785, 755, 1135, 792), 7, "A", "keep", 6),
         (3, "Trays plate (empty at step 1)", TRAYS, 9, "D", "not shown until feeding is taught", 0),
         (4, "Engine ring 'COLD coal 0'", RING, 3, "B", "keep, ring only", 1),
         (5, "Carry 'CARRY 0'", (18, 838, 270, 884), 2, "B", "auto-hides at 0 (lock)", 0),
         (6, "Hotbar, 10 slots, 1 filled", HOTBAR, 11, "B", "keep (lock)", 11),
         (7, "Hint line 'Hold Q, press E when the needle is in the green' shown while gathering (tutorial_hint capture)", None, 11, "D", "hints only in their own state (at the lever)", 0),
         (8, "World count '30' over the spill", (800, 422, 840, 446), 1, "A", "keep (world, not HUD)", 1)],
    lean=[((20, 24, 470, 70), "Gather the spill  0/30", "A"),
          ((740, 740, 1180, 790), "Hold E  Gather the spill", "A"),
          ((1750, 24, 1890, 164), "Engine ring", "B"),
          ((646, 822, 1274, 888), "Hotbar (lock A)", "B")])


def chip(d, x, y, s, tier, px=18):
    f = fb(px)
    w = d.textlength(s, font=f) + 12
    d.rectangle([x, y, x + w, y + px + 6], fill=TC[tier] if tier != "D" else (60, 62, 68))
    d.text((x + 6, y + 2), s, font=f, fill=(20, 20, 22) if tier in "AB" else BONEC)


def now_img(sc):
    im = Image.open(os.path.join(PT, sc["cap"])).convert("RGB")
    d = ImageDraw.Draw(im, "RGBA")
    for n, _, box, _, tier, _, _ in sc["els"]:
        if box is None:
            continue
        w = 4 if tier == "A" else 2
        if tier == "D":
            x0, y0, x1, y1 = box
            for x in range(x0, x1, 16):
                d.line([(x, y0), (x + 8, y0)], fill=(200, 200, 205, 230), width=3)
                d.line([(x, y1), (x + 8, y1)], fill=(200, 200, 205, 230), width=3)
            d.line([(x0, y0), (x1, y1)], fill=(200, 200, 205, 120), width=2)
        else:
            d.rectangle(box, outline=TC[tier] + (255,), width=w)
        chip(d, box[0], max(0, box[1] - 36) if box[1] > 40 else box[3] + 2, f"{n} {tier}", tier, 28)
    return im


def lean_img(sc):
    base = Image.open(os.path.join(PT, sc["cap"])).convert("RGB")
    im = paint_out(base, sc["old"], iters=900)
    im = ImageEnhance.Brightness(ImageEnhance.Color(im).enhance(0.2)).enhance(0.62)
    d = ImageDraw.Draw(im, "RGBA")
    for box, s, tier in sc["lean"]:
        d.rectangle(box, fill=(62, 64, 70, 230), outline=TC[tier], width=4 if tier == "A" else 2)
        lines = s.split("\n")
        f = fb(30)
        cy = (box[1] + box[3]) / 2 - (len(lines) - 1) * 17
        for i, ln in enumerate(lines):
            d.text(((box[0] + box[2]) / 2, cy + i * 34), ln, font=f, fill=BONEC, anchor="mm")
        chip(d, box[0], box[1] - 36 if box[1] > 40 else box[3] + 2, tier, tier, 28)
    return im


def sheet(key):
    sc = S[key]
    els = sc["els"]
    tw, th = 960, 444
    rows = len(els)
    H = 150 + th + 60 + 34 * (rows + 1) + 90
    sh = Image.new("RGB", (2 * tw + 120, H), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 18), f"Information audit v01   {sc['title']}", font=fb(30), fill=BONEC)
    d.text((40, 60), "The one thing the player must see:  " + sc["one"], font=fb(24), fill=GOLD)
    sh.paste(now_img(sc).resize((tw, th), Image.LANCZOS), (40, 140))
    sh.paste(lean_img(sc).resize((tw, th), Image.LANCZOS), (80 + tw, 140))
    d.text((40, 108), f"NOW  (game capture {sc['cap'][:10]}, numbered; A gold, B bone, D dashed)", font=fb(20), fill=BONE_D)
    d.text((80 + tw, 108), "LEAN  (same capture, old HUD painted out; grey boxes = what stays)", font=fb(20), fill=BONE_D)
    y = 140 + th + 30
    cols = [40, 90, 1010, 1110, 1170]
    for x, s in zip(cols, ("#", "Element now (what it says)", "words", "tier", "goes to")):
        d.text((x, y), s, font=fb(20), fill=BONE_D)
    f = fb(19)
    for i, (n, what, box, wn, tier, to, wa) in enumerate(els):
        yy = y + 34 * (i + 1)
        d.text((cols[0], yy), str(n), font=f, fill=BONEC)
        d.text((cols[1], yy), what + ("" if box else "   (not in this capture; from code)"), font=f, fill=BONEC if box else GREY)
        d.text((cols[2], yy), str(wn), font=f, fill=BONEC)
        chip(d, cols[3], yy - 2, tier, tier)
        d.text((cols[4], yy), to, font=f, fill=BONEC)
    vis = [e for e in els if e[2] is not None]
    nw, aw = sum(e[3] for e in els), sum(e[6] for e in els)
    vw = sum(e[3] for e in vis)
    yy = y + 34 * (rows + 1) + 20
    d.text((40, yy), f"Elements: {len(vis)} on this capture ({len(els)} incl. code)  ->  {len(sc['lean'])} in LEAN.    "
                     f"Words: {vw} on this capture ({nw} incl. code)  ->  {aw} in LEAN.    A items: "
                     + ", ".join(str(e[0]) for e in els if e[4] == "A"), font=fb(21), fill=GOLD)
    name = {"walk": "1 walking", "build": "2 building", "rev": "3 revving grey-box", "ship": "4 after a ship", "fight": "5 fight",
            "tutorial": "6 tutorial"}[key]
    sh.save(os.path.join(DST, f"UI - Information audit v01 - {name}.png"))
    return len(vis), len(els), len(sc["lean"]), vw, nw, aw


if __name__ == "__main__":
    for k in S:
        print(k, sheet(k))
