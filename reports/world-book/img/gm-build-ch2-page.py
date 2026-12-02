# Build the World Book ch2 phone page (linked images). Reuses the ch1 page's CSS.
import html, re
from PIL import Image

ROOT = r"D:/Game Dev/Grand Engine Master"
A = ROOT + "/wt-art/reports/board/img/"
WB = ROOT + "/wt-gm/reports/world-book/"
IMGDIR = WB + "img/"
OUT = WB + "WB ch2 - phone page (linked).html"
CSS = re.search(r"<style>(.*?)</style>", open(WB + "WB ch1 - phone page (linked).html", encoding="utf8").read(), re.S).group(1)

def img(path, box, key, w=800):
    im = Image.open(path).convert("RGB"); W, H = im.size
    l, t, r, b = box
    im = im.crop((int(l * W), int(t * H), int(r * W), int(b * H)))
    if im.width > w: im = im.resize((w, int(im.height * w / im.width)), Image.LANCZOS)
    name = f"gm-ch2-{key}.jpg"; im.save(IMGDIR + name, "JPEG", quality=85, optimize=True)
    return "img/" + name

CH2 = A + "Art - Ch2 history and the Ancients v02.png"
def frame(k):  # the five-age strip, frame k (0-4)
    return (0.012 + 0.1953 * k, 0.087, 0.2 + 0.1953 * k, 0.27)

LEAD = (CH2, (0.008, 0.084, 0.985, 0.275))
LEAD_SENT = "They counted time in strokes. The fifth stroke is the Stall, and it's now."
LEAD_CAP = "Five ages, read like an engine cycle: intake, squeeze, power, exhaust, then the Stall."
LEAD_CHIPS = [("Locked", "Frame Locked"), ("PROPOSED", "Age names PROPOSED")]

CARDS = [
    ("Intake: the gods run", CH2, frame(0), "The God Engines ran before anyone counted. Their coolant was the rivers.", "Locked", None),
    ("Compression: the Turning", CH2, frame(1), "A people learned to turn a crank, and found that tending was worship.", "Locked", None),
    ("Power: the Temples", CH2, frame(2), "They built engines as temples. Their masterpiece was the Grand Engine.", "Locked", None),
    ("Exhaust: the Great Burnout", CH2, frame(3), "They drove the gods past the redline. Cylinders burst; the last breath became the Cold Smoke.", "Locked", None),
    ("The Stall: now", A + "Art - first look v03 Home dusk and stalled.png", (0.0, 0.545, 1.0, 1.0),
     "The world is coasting down. Rivers froze or dried to salt.", "Locked", None),
    ("Three styles", CH2, (0.008, 0.355, 0.985, 0.68),
     "Bore temples, gear plazas, timing-mark script: each grows from one engine part.", "Locked", None),
    ("They never made figures", CH2, (0.62, 0.736, 0.83, 0.915),
     "Their holy shapes are only the circle and the plus. No faces, ever.", "PROPOSED", "P2-3"),
    ("What they left", ROOT + "/wt-art/reports/art/codex/pages/codex_page_ch2_tally_wall_service_plate_v01.png", (0.0, 0.0, 1.0, 1.0),
     "Rows of notches that get closer, then stop. “Feed. Turn. Listen. Stop at the mark.”", "PROPOSED",
     "P2-2. Left: the tally wall. Right: a dark bronze service plate, marks only. Art's codex page v01."),
    ("The unfinished works", ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_09_unfinished_works_v01.png", (0.0, 0.0, 1.0, 1.0),
     "Cranes still hang over half-built engines. The work stopped at the mark, and nobody came back.", "PROPOSED", "Art concept 09."),
    ("The gods still there", A + "Art - God Engine v2 under Home.png", (0.0, 0.25, 0.495, 0.74),
     "One sleeps under Home. The rest stand as shadows in the smoke.", "Locked", "R1, R2"),
]
OPEN = [
    ("GAP 1", "The name “the Ancients”", "Used everywhere, but no row locks it. Should they have a mythic name of their own? (ch6 names card)"),
    ("GAP 2", "Why they pushed past the redline", "Greed, desperation or deceit? The book says only “they wanted more”."),
    ("D4", "Who the Siphons are", "GM pick (PROPOSED): the Ancients' last tenders, who kept only one rite: stealing fire."),
]

def chip(s, label=None):
    return f'<span class="chip chip-{s.split()[0].lower()}">{html.escape(label or s)}</span>'

cards = []
for i, (title, path, box, cap, st, note) in enumerate(CARDS, 1):
    pic = f'<img src="{img(path, box, f"{i:02d}")}" alt="{html.escape(title)}" loading="lazy">' if path else '<div class="missing">Picture missing</div>'
    n = f'<p class="note">{html.escape(note)}</p>' if note else ""
    cards.append(f'''<article class="card">
  <div class="pic">{pic}</div>
  <div class="body">
    <div class="row"><span class="num">{i:02d}</span>{chip(st)}</div>
    <h2>{html.escape(title)}</h2>
    <p>{html.escape(cap)}</p>{n}
  </div>
</article>''')
open_html = "".join(f'<li><span class="code">{c}</span><b>{html.escape(q)}</b><span class="pick">{html.escape(p)}</span></li>' for c, q, p in OPEN)

page = f'''<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>History and the Ancients</title>
<link rel="preconnect" href="https://fonts.googleapis.com">
<link href="https://fonts.googleapis.com/css2?family=Silkscreen&display=swap" rel="stylesheet">
<style>{CSS}</style>
</head>
<body>
<main class="wrap">
  <span class="tab">World Book · Ch 2</span>
  <section class="lead">
    <img src="{img(*LEAD, "00-lead")}" alt="The five ages, one frame each">
    <h1>{html.escape(LEAD_SENT)}</h1>
    <p>{html.escape(LEAD_CAP)}</p>
    <div class="chips">{"".join(chip(s, l) for s, l in LEAD_CHIPS)}</div>
  </section>
  {"".join(cards)}
  <section class="open">
    <div class="row"><span class="num">Last</span>{chip("OPEN")}</div>
    <h2>Still open</h2>
    <ul>{open_html}</ul>
  </section>
  <footer>
    <p><b>Full chapter:</b> World Book, “02 - History and the Ancients”.</p>
    <p>Pictures are Art's existing sheets, cropped (mostly the ch2 sheet v02). The PS2 look is decided “sharp”: full-res screen, pixel look in the textures.</p>
    <p>GM, 2026-12-03. Nothing new is decided on this page.</p>
  </footer>
</main>
</body>
</html>
'''
open(OUT, "w", encoding="utf8").write(page)
print(len(page) // 1024, "KB")
