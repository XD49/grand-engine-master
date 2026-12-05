# Factorio trains, explained simply, and compared with hoops (Lead, 5 Dec, ideation)
import sys
OUT = sys.argv[1]
W, H = 1400, 1240
RED, BLU, GRN, INK, WAIT = "#D85A30", "#378ADD", "#2E9D5A", "#2C2C2A", "#E24B4A"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    s = s.replace("&", "&amp;")
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def line(x1, y1, x2, y2, w=6): o.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{INK}" stroke-width="{w}"/>')
def sig(x, y, c): o.append(f'<rect x="{x-7}" y="{y-16}" width="14" height="22" rx="3" fill="#3F3E3A"/><circle cx="{x}" cy="{y-5}" r="5" fill="{c}"/>')
def train(x, y, lab, c="#993C1D", w=44): o.append(f'<rect x="{x-w/2}" y="{y-9}" width="{w}" height="18" rx="3" fill="{c}"/>'); t(x, y+5, lab, 13, "#FFFFFF", True, "middle")
def stop(x, y): o.append(f'<rect x="{x-8}" y="{y-26}" width="16" height="14" rx="2" fill="{BLU}"/>'); t(x, y-30, "stop", 11, BLU, True, "middle")
def box(x, y, w, h, fill="#E9E4D6"): o.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" fill="{fill}"/>')
def bad(x, y): o.append(f'<g stroke="{WAIT}" stroke-width="4" stroke-linecap="round"><line x1="{x-9}" y1="{y-9}" x2="{x+9}" y2="{y+9}"/><line x1="{x+9}" y1="{y-9}" x2="{x-9}" y2="{y+9}"/></g>')

t(20, 36, "How Factorio trains work, in simple words, and how hoops compare (ideation, not locked)", 22, b=True)
t(20, 60, "Sources: the Factorio wiki (train signals tutorial), Factorio dev blog 2024 (2.0 trains), Satisfactory wiki. Lead, 5 Dec.", 13, "#5F5E5A")

# ---------- 1: the kit
t(20, 100, "1. WHAT A FACTORIO PLAYER BUILDS AND LEARNS", 17, "#854F0B", True)
KIT = [("Track", "Lay it anywhere. One-way or two-way.", lambda x, y: line(x-40, y, x+40, y)),
       ("Train stop", "A named stop. Trains load and unload here.", lambda x, y: (line(x-40, y, x+40, y), stop(x, y))),
       ("Rail signal", "Cuts the track into blocks. One train per block.", lambda x, y: (line(x-40, y, x+40, y), sig(x, y-12, GRN))),
       ("Chain signal", "Before a junction: go only if the way OUT is free too.", lambda x, y: (line(x-40, y, x+40, y), sig(x, y-12, BLU))),
       ("Schedule", "Each train's list: go to A, wait till full, go to B ...", lambda x, y: (box(x-36, y-30, 72, 44, "#FFFFFF"), t(x-28, y-12, "1. Mine", 11), t(x-28, y+6, "2. Smelter", 11))),
       ("Extras (2.0)", "Train limits, stop priority, interrupts, circuit wires.", lambda x, y: (box(x-36, y-30, 72, 44, "#FFFFFF"), t(x, y-2, "+ + +", 18, "#7F77DD", True, "middle")))]
for i, (nm, d, draw) in enumerate(KIT):
    x0 = 20 + i * 228
    box(x0, 112, 218, 190)
    draw(x0 + 109, 170)
    t(x0 + 12, 224, nm, 16, b=True)
    words, ln, yy = d.split(), "", 248
    for w_ in words:
        if len(ln + " " + w_) > 27: t(x0 + 12, yy, ln.strip(), 14); yy += 19; ln = ""
        ln += " " + w_
    t(x0 + 12, yy, ln.strip(), 14)
t(20, 326, "The player places every signal by hand. The two rules to learn: \"rail signal after a junction, chain signal before it\", and \"signal gaps must fit your longest train\".", 15, b=True)

# ---------- 2: where they get stuck
t(20, 372, "2. WHERE FACTORIO PLAYERS GET STUCK (all from the official wiki and forums)", 17, WAIT, True)
def p1(x, y):  # train waits on a crossing
    line(x+20, y+70, x+300, y+70); line(x+160, y+5, x+160, y+150)
    sig(x+120, y+58, GRN); train(x+160, y+70, "A"); train(x+160, y+30, "B", "#5F5E5A"); bad(x+200, y+30)
def p2(x, y):  # loop too full
    o.append(f'<circle cx="{x+160}" cy="{y+78}" r="62" fill="none" stroke="{INK}" stroke-width="6"/>')
    for k, (dx, dy) in enumerate(((0, -62), (60, 16), (-54, 30))): train(x+160+dx, y+78+dy, "ABC"[k], "#993C1D", 36)
    bad(x+160, y+78)
def p3(x, y):  # two-way track, trains face each other
    line(x+20, y+78, x+300, y+78); train(x+110, y+78, "A →"); train(x+210, y+78, "← B", "#5F5E5A"); bad(x+160, y+48)
def p4(x, y):  # long train in short block
    line(x+20, y+78, x+300, y+78); sig(x+100, y+66, GRN); sig(x+200, y+66, RED)
    train(x+190, y+78, "long train", "#993C1D", 150); bad(x+160, y+40)
STUCK = [(p1, "Only plain signals at a crossing", "A train stops ON the crossing and blocks the other line. Fix: chain signals."),
         (p2, "Too many trains on a loop", "Every train waits for the one ahead. Fix: fewer trains, or no loop."),
         (p3, "Two-way track with many trains", "Trains meet head on and can't pass. Fix: two one-way tracks."),
         (p4, "Blocks shorter than the train", "A long train hangs into two blocks and blocks both. Fix: space signals out.")]
for i, (draw, nm, d) in enumerate(STUCK):
    x0 = 20 + i * 342
    box(x0, 384, 332, 165); draw(x0, 384)
    t(x0 + 6, 574, nm, 15, b=True)
    words, ln, yy = d.split(), "", 596
    for w_ in words:
        if len(ln + " " + w_) > 40: t(x0 + 6, yy, ln.strip(), 14); yy += 19; ln = ""
        ln += " " + w_
    t(x0 + 6, yy, ln.strip(), 14)

# ---------- 3: side by side
t(20, 690, "3. THE SAME IDEAS, SIDE BY SIDE", 17, "#3C3489", True)
cols = [(20, 300, "Idea"), (320, 520, "Factorio: the PLAYER does it"), (850, 530, "Hoops: the GAME does it")]
o.append('<rect x="20" y="702" width="1360" height="34" fill="#F1EFE8"/>')
for x, w, h in cols: t(x + 10, 725, h, 15, b=True)
ROWS = [("One train per piece of track", "Block between two rail signals", "Stretch between two posts, shown by a hoop"),
        ("Who cuts the track up", "You place every signal", "Your posts cut it; junctions are added for you"),
        ("Safe junctions", "You must use chain signals before them", "Automatic: a train takes all hoops through at once"),
        ("Loop with too many trains", "Jams; you find out later", "The game refuses the train and says why"),
        ("Long trains", "You space signals to fit them", "Platforms must fit the train (one length rule)"),
        ("Seeing what's wrong", "Read signal colours", "See who holds which hoop; wait reason on the train"),
        ("Flexibility / top speed", "Highest: dense, fast networks", "A bit lower; late 'automatic post' closes the gap"),
        ("Build cost (Coder 1)", "~4.5-6 weeks (free track)", "~3.5-4.5 weeks (free track); +1 week on two-tier rail")]
for i, (a, b, c) in enumerate(ROWS):
    y = 736 + i * 44
    if i % 2: o.append(f'<rect x="20" y="{y}" width="1360" height="44" fill="#FAF9F5"/>')
    t(30, y + 28, a, 15, b=True); t(330, y + 28, b, 15); t(860, y + 28, c, 15)
o.append('<rect x="20" y="1100" width="1360" height="122" rx="10" fill="#F3F1FC" stroke="#7F77DD"/>')
t(36, 1128, "THE KEY POINT", 16, "#3C3489", True)
t(36, 1154, "Hoops ARE Factorio's system underneath: a stretch is a block, a post is a rail signal, a junction is a chain signal.", 15)
t(36, 1178, "The only difference is who places them. In Factorio the player places every signal and learns the rules by jamming.", 15)
t(36, 1202, "With hoops the game places them and stops the jams before they happen. Same machine, easier to drive.", 15, b=True)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
