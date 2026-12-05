# The director's fuel idea (5 Dec): the Primer start, wood first, the engine as the grand bottleneck (Lead, ideation)
import sys
OUT = sys.argv[1]
W, H = 1400, 900
INK, FUEL, ORE, ENG, GREY = "#2C2C2A", "#BA7517", "#378ADD", "#993C1D", "#5F5E5A"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    s = s.replace("&", "&amp;")
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def box(x, y, w, h, fill, stroke=None, rx=8):
    st = f'stroke="{stroke}" stroke-width="2"' if stroke else ""
    o.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}" fill="{fill}" {st}/>')
def arrow(x1, y1, x2, y2, c=INK, w=3):
    o.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{c}" stroke-width="{w}" marker-end="url(#ah)"/>')
o.append(f'<defs><marker id="ah" markerWidth="12" markerHeight="12" refX="10" refY="6" orient="auto" markerUnits="userSpaceOnUse"><path d="M0,0 L12,6 L0,12 Z" fill="{INK}"/></marker></defs>')

t(20, 36, "Fuel first: the director's idea, drawn (ideation, not locked)", 22, b=True)
t(20, 60, "Top: how the game opens. Bottom: the shape of the whole factory. The engine sits in the narrow middle of an hourglass.", 15, GREY)

# ---------- 1: the opening, 4 steps
t(20, 100, "1. THE OPENING", 17, "#854F0B", True)
STEPS = [("The gift", ["Before the trip, the Master's", "brother gives a rare fuel:", "end-game engine fuel nobody", "uses. Working name: the Primer."]),
         ("Lost in the cold", ["The expedition is lost. In the", "pocket: only the Primer.", "The player feeds it to the", "dead engine in the forest."]),
         ("The roar", ["The engine wakes at full power", "for a short time: a taste of the", "end game. Lights, heat, noise,", "the size of what it can be."]),
         ("Back to wood", ["The Primer burns out. The engine", "drops to a crawl. The only fuel", "around is frozen wood: slow,", "weak, but enough to survive."])]
for i, (nm, lines) in enumerate(STEPS):
    x0 = 20 + i * 345
    box(x0, 112, 330, 170, "#FBF6EC" if i != 2 else "#FCEDE6", "#E2D4B5" if i != 2 else ENG)
    o.append(f'<circle cx="{x0+24}" cy="{136}" r="14" fill="{INK}"/>'); t(x0+24, 141, str(i+1), 14, "#FFFFFF", True, "middle")
    t(x0 + 46, 142, nm, 17, b=True)
    for j, l in enumerate(lines): t(x0 + 16, 176 + j * 22, l, 15)
    if i < 3: arrow(x0 + 332, 197, x0 + 343, 197)
# power meter under the steps
t(20, 312, "Engine power over those minutes:", 14, GREY, True)
pts = [(260, 330), (440, 330), (500, 292), (900, 292), (980, 326), (1380, 326)]
o.append(f'<polyline points="{" ".join(f"{x},{y}" for x, y in pts)}" fill="none" stroke="{ENG}" stroke-width="4"/>')
o.append(f'<line x1="260" y1="334" x2="1380" y2="334" stroke="#C9C6BC"/>')
t(560, 314, "Primer: full power (end-game taste)", 13, ENG, True)
t(1010, 320, "wood: a crawl. Now the real game starts.", 13, ENG, True)

# ---------- 2: hourglass
t(20, 380, "2. THE WHOLE FACTORY: AN HOURGLASS", 17, "#3C3489", True)
cx, top, mid, bot = 700, 400, 620, 860
o.append(f'<path d="M{cx-560} {top} L{cx+560} {top} L{cx+70} {mid-40} L{cx-70} {mid-40} Z" fill="#FBF1E1"/>')
o.append(f'<path d="M{cx-70} {mid+40} L{cx+70} {mid+40} L{cx+560} {bot} L{cx-560} {bot} Z" fill="#E7F0FA"/>')
t(cx - 540, top + 28, "FUEL SIDE (new: this is where most crafting is)", 15, FUEL, True)
FUELS = ["wood", "charcoal", "coal", "coke", "... better fuels", "Primer (end game)"]
for i, f in enumerate(FUELS):
    x = cx - 470 + i * 188
    box(x - 70, top + 48, 140, 34, "#FFFFFF", FUEL, 17); t(x, top + 70, f, 14, FUEL, True, "middle")
    if i < len(FUELS) - 1: arrow(x + 72, top + 65, x + 114, top + 65)
t(cx, top + 118, "Gather, dry, burn down, refine, blend: fuel is carried in and worked before it may enter the engine.", 15, a="middle")
t(cx, top + 142, "Better fuel = more engine power = more heat and more ore per minute.", 15, a="middle", b=True)
arrow(cx, top + 152, cx, mid - 46, FUEL, 4)
# engine
box(cx - 150, mid - 38, 300, 76, ENG, None, 12)
t(cx, mid - 6, "THE ENGINE", 20, "#FFFFFF", True, "middle")
t(cx, mid + 18, "the grand bottleneck: fast, but only as fast as its fuel", 12.5, "#FFFFFF", False, "middle")
box(cx + 190, mid - 30, 230, 60, "#FFFFFF", ORE)
t(cx + 202, mid - 8, "raw ore goes in here too", 14, ORE, True)
t(cx + 202, mid + 14, "and comes out very fast", 14, ORE)
arrow(cx + 188, mid, cx + 154, mid, ORE)
box(cx - 420, mid - 30, 230, 60, "#FFFFFF", "#D85A30")
t(cx - 408, mid - 8, "also: the only heat", 14, "#D85A30", True)
t(cx - 408, mid + 14, "in the frozen land", 14, "#D85A30")
arrow(cx, mid + 42, cx, mid + 92, ORE, 4)
t(cx, mid + 116, "ITEM SIDE: what comes out still needs lots of work", 15, ORE, True, "middle")
ITEMS = ["broken ore", "bars", "parts", "machines", "engine upgrades"]
for i, f in enumerate(ITEMS):
    x = cx - 400 + i * 200
    box(x - 75, mid + 134, 150, 34, "#FFFFFF", ORE, 17); t(x, mid + 156, f, 14, ORE, True, "middle")
    if i < len(ITEMS) - 1: arrow(x + 77, mid + 151, x + 123, mid + 151)
t(cx, mid + 200, "Engine upgrades loop back: a bigger engine takes more fuel and more ore. The squeeze in the middle is the game.", 15, a="middle", b=True)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
