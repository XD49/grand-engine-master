# Build the World Book ch1 phone page as one self-contained HTML file.
import base64, io, html
from PIL import Image

ROOT = r"D:/Game Dev/Grand Engine Master"
A = ROOT + "/wt-art/reports/board/img/"; G = ROOT + "/wt-gm/reports/board/img/"
OUT = ROOT + "/wt-gm/reports/world-book/WB ch1 - phone page.html"

import sys
LINKED = "--linked" in sys.argv
IMGDIR = ROOT + "/wt-gm/reports/world-book/img/"
def img(path, box, w=800, key="x"):
    im = Image.open(path).convert("RGB"); W, H = im.size
    l, t, r, b = box
    im = im.crop((int(l * W), int(t * H), int(r * W), int(b * H)))
    if im.width > w: im = im.resize((w, int(im.height * w / im.width)), Image.LANCZOS)
    if LINKED:
        name = f"gm-ch1-{key}.jpg"; im.save(IMGDIR + name, "JPEG", quality=85, optimize=True)
        return "img/" + name
    buf = io.BytesIO(); im.save(buf, "JPEG", quality=82, optimize=True)
    return "data:image/jpeg;base64," + base64.b64encode(buf.getvalue()).decode()

LEAD = (A + "Art - Ch1 key image v01.png", (0.005, 0.075, 0.66, 0.545))
CARDS = [
    ("The gods were engines", A + "Art - God Engine R1 horizon strip.png", (0.0, 0.57, 0.5, 0.93),
     "The world was run by God Engines. Their heat warmed the land; their coolant was its rivers.", "Locked", None),
    ("The Great Burnout", A + "Art - WB ch1 Great Burnout v01.png", (0.1, 0.12, 0.9, 0.92),
     "The Ancients pushed the gods past the redline. The gods stalled. Their last breath is the Cold Smoke.", "Locked", None),
    ("The Grand Engine", A + "Art - Throne pyramid P1 growth.png", (0.0, 0.09, 0.333, 0.40),
     "One machine survived: the Ancients' starter for the gods. No one has known its rites since.", "Locked", None),
    ("You: the Master", ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_17_master_heat_states_v01.png", (0.0, 0.0, 1.0, 1.0),
     "Crank, feed, shift, ship. Each stage you complete pushes the frost back further.", "Locked",
     "Picture: Art's concept 17, the Master hot, base and cold (concept, not in-game)."),
    ("Truth 1: everything is an engine", G + "Mechanist - world cross-section.png", (0.0, 0.06, 1.0, 0.6),
     "Gods, places, enemies and words all grow from real engine parts.", "Locked", None),
    ("Truth 2: heat is life", A + "Art - Frozen ground heat v04.png", (0.0, 0.07, 1.0, 0.44),
     "The frost line is the engine's heat: where you can build, where you're safe, how far you've come.", "Locked",
     "R 50 m → 110 m, +15 m per stage. It never shrinks."),
    ("Truth 3: old and new never mix", A + "Art - WB ch1 three materials v03.png", (0.0, 0.0, 1.0, 1.0),
     "Ancient = stone and dark bronze, brass only where hands wear it. Yours = bolted steel. Theirs = scrap and spikes.", "Locked",
     "Art's v03 sheet. Metal order per the 12-03 look rule."),
    ("Truth 4: the sin was not stopping", A + "Art - first look v03 Home dusk and stalled.png", (0.0, 0.545, 1.0, 1.0),
     "A good ship at the right gear is the virtue. A meltdown is a small echo of the Burnout.", "DRAFT", None),
    ("The world's colour", A + "Art - World palette v01.png", (0.0, 0.06, 1.0, 0.35),
     "A cold desert, slate above, warm only where the engine reaches.", "Locked", None),
]
OPEN = [
    ("D1", "One engine voice, or four?", "GM pick: one voice; each woken arm adds weight to it (Sound's reading)."),
    ("D4", "Who are the Siphons?", "GM pick (PROPOSED): the Ancients' last tenders, who kept only one rite: stealing fire."),
    ("P1-1", "The opening line", "GM pick: keep it as above. “The gods were engines. They stalled. You are the one who knows the crank.”"),
]

def chip(s):
    k = s.split()[0].lower()
    return f'<span class="chip chip-{k}">{html.escape(s)}</span>'

cards_html = []
for i, (title, path, box, cap, st, note) in enumerate(CARDS, 1):
    if path:
        pic = f'<img src="{img(path, box, key=f"{i:02d}")}" alt="{html.escape(title)}" loading="lazy">'
    else:
        pic = '<div class="missing">Picture missing</div>'
    n = f'<p class="note">{html.escape(note)}</p>' if note else ""
    cards_html.append(f'''<article class="card">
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
<title>World in One Page</title>
<link rel="preconnect" href="https://fonts.googleapis.com">
<link href="https://fonts.googleapis.com/css2?family=Silkscreen&display=swap" rel="stylesheet">
<style>
:root {{
  --bg: #ECEAE6; --panel: #FFFFFF; --panel2: #F4F2EE; --line: #C9C5BE;
  --text: #232325; --muted: #5E5A54; --accent: #3A3A40;
  --ok-bg: #D9E8D2; --ok-fg: #2F4A2A; --draft-bg: #F0E2C4; --draft-fg: #5A4520;
  --open-bg: #EBD7E1; --open-fg: #5A2F44; --prop-bg: #F0E2C4; --prop-fg: #5A4520;
}}
@media (prefers-color-scheme: dark) {{
  :root:not([data-theme="light"]) {{
    --bg: #232325; --panel: #2E2E32; --panel2: #38383D; --line: #4A4A52;
    --text: #E6E2DA; --muted: #A39E95; --accent: #C8C2B8;
    --ok-bg: #3F5A3A; --ok-fg: #CFE3C4; --draft-bg: #5A4A2A; --draft-fg: #F0D9A8;
    --open-bg: #4A3440; --open-fg: #E9C6D6; --prop-bg: #5A4A2A; --prop-fg: #F0D9A8;
  }}
}}
:root[data-theme="dark"] {{
  --bg: #232325; --panel: #2E2E32; --panel2: #38383D; --line: #4A4A52;
  --text: #E6E2DA; --muted: #A39E95; --accent: #C8C2B8;
  --ok-bg: #3F5A3A; --ok-fg: #CFE3C4; --draft-bg: #5A4A2A; --draft-fg: #F0D9A8;
  --open-bg: #4A3440; --open-fg: #E9C6D6; --prop-bg: #5A4A2A; --prop-fg: #F0D9A8;
}}
* {{ box-sizing: border-box; }}
html, body {{ margin: 0; background: var(--bg); color: var(--text); }}
body {{ font: 16px/1.5 system-ui, -apple-system, "Segoe UI", Roboto, sans-serif; }}
.wrap {{ max-width: 480px; margin: 0 auto; padding: 16px 16px 40px; }}
.tab {{ font-family: "Silkscreen", monospace; font-size: 12px; letter-spacing: .04em; color: var(--muted);
  border: 2px solid var(--line); display: inline-block; padding: 2px 8px; margin-bottom: 12px; }}
.lead img {{ width: 100%; display: block; image-rendering: auto; border: 2px solid var(--line); }}
h1 {{ font-size: 24px; line-height: 1.25; margin: 14px 0 6px; font-weight: 700; }}
.lead p {{ color: var(--muted); margin: 0 0 8px; }}
.chip {{ font-family: "Silkscreen", monospace; font-size: 11px; padding: 2px 8px; display: inline-block; }}
.chip-locked, .chip-decided {{ background: var(--ok-bg); color: var(--ok-fg); }}
.chip-draft {{ background: var(--draft-bg); color: var(--draft-fg); }}
.chip-open {{ background: var(--open-bg); color: var(--open-fg); }}
.chip-proposed {{ background: var(--prop-bg); color: var(--prop-fg); }}
.chips {{ display: flex; gap: 6px; flex-wrap: wrap; margin: 6px 0 20px; }}
.card {{ background: var(--panel); border: 2px solid var(--line); margin: 0 0 14px; }}
.pic img {{ width: 100%; display: block; }}
.missing {{ aspect-ratio: 16/9; display: grid; place-items: center; background: var(--panel2);
  color: var(--muted); font-family: "Silkscreen", monospace; font-size: 13px; border-bottom: 2px dashed var(--line); }}
.body {{ padding: 12px 14px 14px; }}
.row {{ display: flex; justify-content: space-between; align-items: center; }}
.num {{ font-family: "Silkscreen", monospace; font-size: 12px; color: var(--muted); }}
.card h2 {{ font-size: 18px; margin: 6px 0 4px; }}
.card p {{ margin: 0; }}
.card .note {{ margin-top: 8px; font-size: 14px; color: var(--muted); border-left: 3px solid var(--line); padding-left: 8px; }}
.open {{ background: var(--panel); border: 2px solid var(--line); padding: 12px 14px; margin-top: 22px; }}
.open h2 {{ font-size: 18px; margin: 6px 0 8px; }}
.open ul {{ list-style: none; padding: 0; margin: 0; }}
.open li {{ padding: 10px 0; border-top: 1px solid var(--line); display: grid; gap: 2px; }}
.open .code {{ font-family: "Silkscreen", monospace; font-size: 11px; color: var(--muted); }}
.open .pick {{ font-size: 14px; color: var(--muted); }}
footer {{ margin-top: 22px; font-size: 13px; color: var(--muted); }}
footer b {{ color: var(--text); }}
</style>
</head>
<body>
<main class="wrap">
  <span class="tab">World Book · Ch 1</span>
  <section class="lead">
    <img src="{img(*LEAD, key="00-lead")}" alt="Home at dusk: only the south face is warm">
    <h1>The gods were engines. They stalled. You are the one who knows the crank.</h1>
    <p>Home at dusk. Only the south face is warm. The Cold Smoke waits on the horizon.</p>
    <div class="chips">{chip("DRAFT")}<span class="chip chip-proposed">Line P1-1 PROPOSED</span></div>
  </section>
  {"".join(cards_html)}
  <section class="open">
    <div class="row"><span class="num">Last</span>{chip("OPEN")}</div>
    <h2>Still open</h2>
    <ul>{open_html}</ul>
  </section>
  <footer>
    <p><b>Full chapter:</b> World Book, “01 - The world in one page”.</p>
    <p>Pictures are Art's existing sheets, cropped. DRAFT = AI paint-over or first look, reference only. The PS2 look is decided “sharp”: full-res screen, pixel look in the textures.</p>
    <p>GM, 2026-12-03. Nothing new is decided on this page.</p>
  </footer>
</main>
</body>
</html>
'''
OUT = OUT.replace(".html", " (linked).html") if LINKED else OUT
open(OUT, "w", encoding="utf8").write(page)
print(len(page) // 1024, "KB")
