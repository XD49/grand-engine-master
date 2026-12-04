# Build the World Book ch3 + ch4 phone pages (linked images). Reuses the ch1 page's CSS.
import html, re
from PIL import Image

ROOT = r"D:/Game Dev/Grand Engine Master"
A = ROOT + "/wt-art/reports/board/img/"; G = ROOT + "/wt-gm/reports/board/img/"
WB = ROOT + "/wt-gm/reports/world-book/"; IMGDIR = WB + "img/"
CSS = re.search(r"<style>(.*?)</style>", open(WB + "WB ch1 - phone page (linked).html", encoding="utf8").read(), re.S).group(1)
if ".chip-partly" not in CSS:  # "PARTLY decided": the decided colours, dashed edge
    CSS += ".chip-partly { background: var(--ok-bg); color: var(--ok-fg); outline: 1px dashed var(--ok-fg); outline-offset: -3px; }"

def two_up(paths, h=600, gap=8):  # several pictures side by side, same height
    ims = [Image.open(p).convert("RGB") for p in paths]
    ims = [i.resize((i.width * h // i.height, h), Image.LANCZOS) for i in ims]
    out = Image.new("RGB", (sum(i.width for i in ims) + gap * (len(ims) - 1), h), (35, 35, 37))
    x = 0
    for i in ims: out.paste(i, (x, 0)); x += i.width + gap
    return out

def img(ch, path, box, key, w=800):
    im = two_up(path) if isinstance(path, (list, tuple)) else Image.open(path).convert("RGB"); W, H = im.size
    l, t, r, b = box
    im = im.crop((int(l * W), int(t * H), int(r * W), int(b * H)))
    if im.width > w: im = im.resize((w, int(im.height * w / im.width)), Image.LANCZOS)
    name = f"gm-{ch}-{key}.jpg"; im.save(IMGDIR + name, "JPEG", quality=85, optimize=True)
    return "img/" + name

def chip(s, label=None):
    return f'<span class="chip chip-{s.split()[0].lower()}">{html.escape(label or s)}</span>'

def build(ch, num, title, chapter_file, lead, sent, cap, lead_chips, cards, opens, foot):
    out = []
    for i, (t, path, box, c, st, note) in enumerate(cards, 1):
        pic = f'<img src="{img(ch, path, box, f"{i:02d}")}" alt="{html.escape(t)}" loading="lazy">' if path else '<div class="missing">Picture missing</div>'
        n = f'<p class="note">{html.escape(note)}</p>' if note else ""
        out.append(f'''<article class="card">
  <div class="pic">{pic}</div>
  <div class="body">
    <div class="row"><span class="num">{i:02d}</span>{chip(st)}</div>
    <h2>{html.escape(t)}</h2>
    <p>{html.escape(c)}</p>{n}
  </div>
</article>''')
    ol = "".join(f'<li><span class="code">{a}</span><b>{html.escape(q)}</b><span class="pick">{html.escape(p)}</span></li>' for a, q, p in opens)
    page = f'''<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{html.escape(title)}</title>
<link rel="preconnect" href="https://fonts.googleapis.com">
<link href="https://fonts.googleapis.com/css2?family=Silkscreen&display=swap" rel="stylesheet">
<style>{CSS}</style>
</head>
<body>
<main class="wrap">
  <span class="tab">World Book · Ch {num}</span>
  <section class="lead">
    <img src="{img(ch, lead[0], lead[1], "00-lead")}" alt="{html.escape(lead[2])}">
    <h1>{html.escape(sent)}</h1>
    <p>{html.escape(cap)}</p>
    <div class="chips">{"".join(chip(s, l) for s, l in lead_chips)}</div>
  </section>
  {"".join(out)}
  <section class="open">
    <div class="row"><span class="num">Last</span>{chip("OPEN")}</div>
    <h2>Still open</h2>
    <ul>{ol}</ul>
  </section>
  <footer>
    <p><b>Full chapter:</b> World Book, “{html.escape(chapter_file)}”.</p>
    <p>{html.escape(foot)} The PS2 look is decided “sharp”: full-res screen, pixel look in the textures.</p>
    <p>GM, 2026-12-03. Nothing new is decided on this page.</p>
  </footer>
</main>
</body>
</html>
'''
    path = WB + f"WB {ch} - phone page (linked).html"
    open(path, "w", encoding="utf8").write(page)
    print(path, len(page) // 1024, "KB")

THRONE = A + "Art - Throne pyramid P1 growth.png"
build("ch3", 3, "The Grand Engine", "03 - The Grand Engine",
      (THRONE, (0.67, 0.09, 0.995, 0.40), "The Grand Engine with all four sides awake"),
      "The heart never broke. The body fell.",
      "Four faces, four arms of four cylinders, one stepped temple.",
      [("Locked", "Layout Locked"), ("PROPOSED", "P3-1 PROPOSED")],
      [
        ("One face, cut away", A + "Art - WB ch3 cutaway v01.png", (0.0, 0.0, 1.0, 1.0),
         "Flywheel, Casting Wheel, the Pulpit and Lectern, stairs, shelf, openings, cylinders, trays.", "Locked",
         "Art's cutaway with numbered callouts. Idea only: the build follows the grey box."),
        ("The trays", G + "Level Designer - Intake hoppers v06.png", (0.5, 0.1, 1.0, 0.315),
         "Fuel inside, ore outside: where the god breathes in.", "Locked", "On screen: “tray”."),
        ("The Casting Wheel", A + "Art - P1 casting wheel.png", (0.0, 0.08, 0.65, 0.6),
         "Each mould stamped with the plus: every bar is an offering.", "Locked", "Dark bronze wheel, like the Inspection Port and its grate (12-03 look rule). The port shows the wheel turning below."),
        ("The bar shelf", A + "Art - bar piles colour C iso.png", (0.0, 0.18, 1.0, 1.0),
         "Bars drop onto the shelf as a pile. Never taken from the engine by hand.", "Locked", None),
        ("The stairs and the Pulpit", A + "Art - Pulpit lever box v01.png", (0.0, 0.47, 0.5, 0.88),
         "The rite is a climb: you go up into the god, never round it.", "Locked", None),
        ("The Lectern", A + "Art - Lever box v02 glyphs and red zone.png", (0.0, 0.08, 0.55, 0.55),
         "Rev, shift, ship. The needle shows heat; the red zone is the Burnout's warning.", "Locked", "v02. Dark bronze body; brass only on the lever, quadrant and rails (12-03 look rule)."),
        ("The steps: four strokes you climb", ROOT + "/wt-art/reports/art/codex/pages/codex_page_ch3_step_marks_v01.png", (0.0, 0.28, 1.0, 0.8),
         "Intake, squeeze, power, exhaust, carved one per step.", "DRAFT", "Art's step-mark strip v01: one carved mark per stroke."),
        ("Ruin to whole", THRONE, (0.0, 0.55, 1.0, 0.86),
         "Each face you open rebuilds: steps clean, tower whole, its row lit.", "DRAFT", "DRAFT stages."),
        ("The rite in six icons", ROOT + "/wt-gm/reports/world-book/img/Mechanist - Rite icons strip v02.png", (0.0, 0.0, 1.0, 1.0),
         "Feed. Climb. Rev. Shift. Ship. Stop in time.", "Locked",
         "Mechanics Locked; rite names PROPOSED (P3-2). Icons DECIDED 12-03 (of-ui-rite-icons-r2): S1 riveted square, steel rivets (UI v02 final set). Red only on “Stop in time”."),
        ("The crown: the Governor", ROOT + "/wt-art/reports/art/codex/pages/codex_page_ch3_governor_v01.png", (0.0, 0.0, 1.0, 1.0),
         "The part that kept the god in balance, overridden in the Burnout.", "DRAFT",
         "P3-3. Art's codex page v01: dark bronze balls on a stone seat; the Master shows the scale."),
      ],
      [("S1", "Two clocks", "Heat grows per ship stage; faces open per tier. Keep them apart, or tie them? (Systems' card)"),
       ("Mend", "The mend at 0%", "At 0% the god goes dark and everything stops; feed parts and ship to mend it (the run goes on). What is the mend called?"),
       ("P3-3", "The crown in play", "Does the Governor do something in the game? (the heat-tree branch)")],
      "Pictures are Art's and the Level Designer's existing sheets, cropped.")

FROZEN = A + "Art - Frozen ground heat v04.png"; SMOKE = A + "Art - Smoke front looks v0.png"
build("ch4", 4, "Places", "04 - Places",
      (A + "Art - L2 map heat as ground v01.png", (0.005, 0.06, 0.73, 0.99), "The L2 court from above, heat shown as thawed ground"),
      "Heat is the map: where it reaches, you can build.",
      "A square court, the Gasket round it, the warm ground opening south first.",
      [("Locked", "L2 Locked"), ("Locked", "Heat = build area")],
      [
        ("The Gasket", A + "Art - Gasket port B v1.png", (0.33, 0.08, 0.75, 0.47),
         "The old seal, knocked to its footing. The Master reseals it: walls here are always buildable.", "Locked", "P4-1 PROPOSED."),
        ("Its gates", G + "Level Designer - court with port B (Z2).png", (0.0, 0.06, 1.0, 0.93),
         "Raiders come through the four gates.", "Locked", "names-3."),
        ("Ore reach", A + "Art - L2 map heat as ground v01.png", (0.1, 0.2, 0.62, 0.72),
         "First ore 15 m from the face; more inside the wall; the richest past it.", "Locked", None),
        ("Heat changes the land", FROZEN, (0.0, 0.07, 1.0, 0.44),
         "It grows, it never shrinks. Frost only creeps in as a look during a meltdown.", "Locked", None),
        ("The regions", A + "Art - Ch4 places v02.png", (0.0, 0.045, 1.0, 0.17),
         "Home, the Outskirts, the Wilds, the Deep, then the Cold Smoke.", "DECIDED", "Names DECIDED 12-03 (of-gm-region-names A). The old lore region map is STALE."),
        ("The Cold Smoke", SMOKE, (0.01, 0.12, 0.33, 0.30),
         "The gods' last breath: a brown-black wall at the edge.", "Locked", None),
        ("The Blow-by", SMOKE, (0.34, 0.39, 0.66, 0.59),
         "Raids come as the smoke leaking in, like burnt gas past a ring.", "Locked", "Rolling bank look."),
        ("Points of interest", [ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_06_salt_river_v01.png",
                                ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_01_sleepers_breath_v01.png"], (0.0, 0.0, 1.0, 1.0),
         "Salt pans where the coolant was; a crack where the god below still breathes.", "DRAFT",
         "Left: the salt river (Art concept 06). Right: the Sleeper's breath (concept 01)."),
        ("The west face: the Drive End", G + "Mechanist - West face card v01.png", (0.0, 0.11, 1.0, 0.47),
         "The crank comes out on the west. Old bronze bearing blocks lie along the Ancients' shaft lines.", "DECIDED",
         "Director 12-03 (of-gm-west-face, A). No new resource: the blocks pay for tier 4 bearings. Side 2, the last to wake. Tier 4 DECIDED 12-03 (of-sys-tier4-trains): shafts now, trains later (tier 5+, far outposts)."),
        ("The Sump and the Warm Crater", A + "Art - Nest final look v01.png", (0.0, 0.08, 0.57, 0.47),
         "Their fires burned so long that the ground keeps the heat.", "Locked",
         "Name DECIDED 12-03: the Sump. Fight Locked; lore PROPOSED. The look waits for the Frostpunk fix: a crooked scrap line, not a ring."),
      ],
      [("P4-3", "The barrier's form", "A chasm, a frozen sea or a cliff?"),
       ("Map", "How the regions fit the 240 m map", "Not drawn yet."),
       ("D19", "The boiling river", "A local exception to “the rivers froze or dried”?")],
      "Pictures are Art's and the Level Designer's existing sheets, cropped.")
