# Hoop rail v02 (Lead, 5 Dec, ideation): one picture per scenario, 3 steps each, with Coder 1's rule
# usage: python rail_hoop_steps_v02.py OUT_DIR   -> writes hoop_v02_1.svg .. hoop_v02_8.svg
import sys, os, math, textwrap
OUTD = sys.argv[1]
W, H = 1400, 480
RED, BLU, PUR, GRN, ORG = "#D85A30", "#378ADD", "#7F77DD", "#1D9E75", "#BA7517"
INK, WAIT = "#2C2C2A", "#E24B4A"
o = []
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    s = s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def seg(pts, hc=None):
    d = "M" + " L".join(f"{x:.1f},{y:.1f}" for x, y in pts)
    if hc: o.append(f'<path d="{d}" fill="none" stroke="{hc}" stroke-width="16" opacity="0.35" stroke-linejoin="round"/>')
    o.append(f'<path d="{d}" fill="none" stroke="{INK}" stroke-width="6" stroke-linejoin="round"/>')
def post(x, y, plat=1, junction=False):
    if junction:
        o.append(f'<rect x="{x-12}" y="{y-12}" width="24" height="24" rx="4" fill="#FFFFFF" stroke="{INK}" stroke-width="2.5" stroke-dasharray="4 3"/>'); return
    h = 16 + 12 * (plat - 1)
    o.append(f'<rect x="{x-17}" y="{y-h/2-3}" width="34" height="{h+6}" rx="4" fill="#D3CFC2" stroke="#3F3E3A" stroke-width="1.5"/>')
    for i in range(plat):
        yy = y - (plat-1)*6 + i*12
        o.append(f'<line x1="{x-14}" y1="{yy}" x2="{x+14}" y2="{yy}" stroke="{INK}" stroke-width="3"/>')
def hoop(x, y, c, r=10): o.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="#FFFFFF" stroke="{c}" stroke-width="4.5"/>')
def train(x, y, lab, c="#993C1D", rot=0, held=()):
    o.append(f'<g transform="rotate({rot} {x} {y})"><rect x="{x-22}" y="{y-9}" width="44" height="18" rx="3" fill="{c}"/>'
             f'<text x="{x}" y="{y+5}" font-size="13" font-weight="bold" fill="#FFFFFF" text-anchor="middle">{lab}</text></g>')
    n = len(held)
    for i, hc in enumerate(held): hoop(x - (n-1)*12 + i*24, y - 24, hc, 8)
def waits(x, y, s="waits"):
    o.append(f'<rect x="{x-30}" y="{y-14}" width="60" height="20" rx="10" fill="{WAIT}"/>'); t(x, y+1, s, 12, "#FFFFFF", True, "middle")
def lab(x, y, s, c=INK, a="middle", sz=13): t(x, y, s, sz, c, True, a)
def boom(x, y):
    o.append(f'<polygon points="{x-18},{y-8} {x+16},{y-14} {x+22},{y+8} {x-12},{y+14}" fill="#5F5E5A"/>')
    for dx, dy in ((-10, -12), (8, -16), (18, 4), (-16, 8)):
        o.append(f'<line x1="{x}" y1="{y}" x2="{x+dx*2.2}" y2="{y+dy*2.2}" stroke="{ORG}" stroke-width="3"/>')
def raider(x, y): o.append(f'<circle cx="{x}" cy="{y}" r="7" fill="{INK}"/>')
def popup(x, y, w, lines, c=WAIT):
    hh = 14 + 18*len(lines)
    o.append(f'<rect x="{x}" y="{y}" width="{w}" height="{hh}" rx="6" fill="#FFFFFF" stroke="{c}" stroke-width="2"/>')
    for i, l in enumerate(lines): t(x + 10, y + 22 + i*18, l, 13, c if i == 0 else INK, i == 0)

def page(num, title, sub, frames):
    o.clear()
    o.append(f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">')
    o.append(f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>')
    t(20, 34, f"{num}. {title}", 24, b=True)
    t(20, 58, sub, 15, "#5F5E5A")
    for i, (draw, cap) in enumerate(frames):
        fx = 20 + i * 460
        o.append(f'<rect x="{fx}" y="72" width="440" height="230" rx="8" fill="#E9E4D6"/>')
        o.append(f'<circle cx="{fx+20}" cy="92" r="13" fill="{INK}"/>'); t(fx+20, 97, f"{i+1}", 14, "#FFFFFF", True, "middle")
        o.append(f'<g transform="translate({fx},72)">'); draw(); o.append('</g>')
        if i < 2: t(fx + 450, 195, "›", 34, "#8A867B", True, "middle")
        for j, l in enumerate(textwrap.wrap(cap, 54)): t(fx + 4, 328 + j*20, l, 15)
    # legend
    ly = 452
    o.append(f'<line x1="20" y1="{ly-24}" x2="{W-20}" y2="{ly-24}" stroke="#D3CFC2"/>')
    o.append(f'<g transform="translate(40,{ly-6})">'); post(0, 0); o.append('</g>'); t(66, ly, "post (lines = platforms where a train can stop)", 13)
    o.append(f'<g transform="translate(420,{ly-6})">'); post(0, 0, junction=True); o.append('</g>'); t(440, ly, "junction (no platforms, no stopping)", 13)
    hoop(720, ly-5, RED, 9); t(738, ly, "hoop (one per stretch)", 13)
    o.append(f'<path d="M900 {ly-5} L960 {ly-5}" stroke="{RED}" stroke-width="14" opacity="0.35"/><path d="M900 {ly-5} L960 {ly-5}" stroke="{INK}" stroke-width="5"/>'); t(970, ly, "stretch (colour = its hoop)", 13)
    train(1180, ly-5, "A"); t(1210, ly, "train", 13)
    o.append('</svg>')
    open(os.path.join(OUTD, f"hoop_v02_{num}.svg"), "w", encoding="utf-8").write("\n".join(o))

L, R, Y = 50, 390, 140   # line ends and track height inside a frame
# ---------------- 1 basics
def f(): seg([(L, Y), (R, Y)], RED); post(L, Y); post(R, Y); hoop(L, Y-38, RED); lab(L, Y+40, "Home"); lab(R, Y+40, "Mine")
def g(): seg([(L, Y), (R, Y)], RED); post(L, Y); post(R, Y); train(220, Y, "A", held=[RED]); lab(L, Y+40, "Home"); lab(R, Y+40, "Mine")
def h(): seg([(L, Y), (R, Y)], RED); post(L, Y); post(R, Y); train(R, Y-34, "A"); hoop(R, Y+34, RED); lab(L, Y+40, "Home"); lab(R, Y+62, "Mine")
page(1, "The basic idea: one hoop per stretch", "A stretch is the track between two posts. Only the train holding its hoop may be on it.",
     [(f, "Home to the Mine is one stretch, so it has one hoop (red). The hoop hangs at the Home post."),
      (g, "Train A picks up the red hoop and drives. While A holds it, no other train may enter this stretch."),
      (h, "At the Mine, A hangs the red hoop up. Now the next train may take it.")])
# ---------------- 2 two trains
def f():
    seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(230, Y, "A", held=[RED]); train(L, Y+52, "B", "#5F5E5A"); waits(L+70, Y+57)
def g():
    seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(260, Y, "A", held=[RED]); t(260, Y+40, "← coming back", 13, "#5F5E5A", True, "middle"); train(L, Y+52, "B", "#5F5E5A"); waits(L+70, Y+57)
def h():
    seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(L, Y-40, "A"); train(190, Y, "B", "#5F5E5A", held=[RED])
page(2, "Two trains on one line", "With one stretch, trains take turns. Safe, but slow.",
     [(f, "You add train B. A holds the red hoop and is on the way to the Mine. B waits at Home: no hoop, no go."),
      (g, "A loads at the Mine and brings the red hoop back home. B is still waiting."),
      (h, "A is home and hands over the hoop. Now B goes. Only one train on the line at a time = ore arrives slowly.")])
# ---------------- 3 passing post
M = 220
def f():
    seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(300, Y, "A", held=[RED]); train(L, Y+52, "B", "#5F5E5A"); waits(L+70, Y+57)
def g():
    seg([(L, Y), (M-20, Y)], RED); seg([(M+20, Y), (R, Y)], BLU); post(L, Y, 2); post(M, Y, 2); post(R, Y, 2); hoop(130, Y-36, RED); hoop(305, Y-36, BLU); lab(M, Y+46, "new post", "#3C3489")
def h():
    seg([(L, Y), (M-20, Y)], RED); seg([(M+20, Y), (R, Y)], BLU); post(L, Y, 2); post(M, Y, 2); post(R, Y, 2); train(305, Y, "A", held=[BLU]); train(130, Y, "B", "#5F5E5A", held=[RED])
page(3, "Too slow? Add a post in the middle", "More posts = more stretches = more trains at once. This is the main puzzle of the system.",
     [(f, "One long stretch: B always waits for A. Your smelter is starving."),
      (g, "You build a post halfway, with 2 platforms. The line is now two stretches, so it has two hoops: red and blue."),
      (h, "A runs on blue while B runs on red. They pass each other at the middle post. Two trains move at the same time.")])
# ---------------- 4 branch
J = (200, 100)
def br(hl=None):
    seg([(L, J[1]), (J[0]-14, J[1])], RED); seg([(J[0]+14, J[1]), (R, J[1])], BLU); seg([(J[0]+10, J[1]+10), (360, 200)], PUR)
    post(L, J[1], 2); post(*J, junction=True); post(R, J[1], 2); post(370, 200, 2); lab(R, J[1]-28, "Mine 1"); lab(300, 222, "Mine 2", a="end")
def f(): br(); lab(J[0], J[1]-26, "junction", "#3C3489")
def g(): br(); train(L, J[1]+48, "A", held=[RED, PUR]); lab(L+40, J[1]+88, "takes red + purple together", "#3C3489", "start", 12)
def h(): br(); train(L, J[1]+48, "A"); waits(L+70, J[1]+53); train(290, 155, "B", "#5F5E5A", 39, held=[PUR])
page(4, "A branch to a second mine", "Where track splits, the game adds a junction by itself. You never place one.",
     [(f, "You lay track to a second mine. The split point becomes a junction. Each arm of the split is its own stretch with its own hoop."),
      (g, "A junction has no platforms, so a train can never stop on it. To go Home to Mine 2, A takes the red AND purple hoops at the same moment."),
      (h, "If purple is busy (B is on it), A simply waits at Home. Nobody ever gets stuck in the middle of the split.")])
# ---------------- 5 crossing
C = (220, 120)
def cr():
    seg([(L, C[1]), (C[0]-14, C[1])], RED); seg([(C[0]+14, C[1]), (R, C[1])], BLU)
    seg([(C[0], 18), (C[0], C[1]-14)], GRN); seg([(C[0], C[1]+14), (C[0], 220)], GRN)
    post(L, C[1], 2); post(R, C[1], 2); post(*C, junction=True)
def f(): cr(); lab(C[0]+30, 40, "tram line", GRN, "start"); lab(L, C[1]+40, "ore line")
def g(): cr(); train(C[0]+60, C[1], "A", held=[BLU]); train(C[0], 46, "T", GRN, 90); waits(C[0]+60, 52)
def h(): cr(); train(R-50, C[1], "A", held=[BLU]); train(C[0], C[1]+60, "T", GRN, 90)
page(5, "Two lines cross", "A crossing works like a junction: one train through at a time.",
     [(f, "Your ore line crosses a tram line. The crossing becomes a junction by itself (no platforms)."),
      (g, "Ore train A goes through first. Tram T waits before the crossing until A is clear."),
      (h, "A is past, so T crosses. Each crossing is a short wait. Later, a bridge removes the wait.")])
# ---------------- 6 loop
cx, cy, rr = 220, 118, 78
def ring(plats):
    for a0, a1, c in ((-90, 30, RED), (30, 150, BLU), (150, 270, PUR)):
        seg([(cx + rr*math.cos(math.radians(a)), cy + rr*math.sin(math.radians(a))) for a in range(a0, a1+1, 10)], c)
    for k, a in enumerate((-90, 30, 150)):
        post(cx + rr*math.cos(math.radians(a)), cy + rr*math.sin(math.radians(a)), plats[k])
def tr_at(a, n, c="#993C1D"):
    x, y = cx + rr*math.cos(math.radians(a)), cy + rr*math.sin(math.radians(a)); train(x, y, n, c, ((a+180) % 180) - 90 if False else ((a+90+90) % 180) - 90)
def f(): ring((1, 1, 1)); tr_at(-30, "A"); tr_at(90, "B", "#5F5E5A"); lab(cx, cy+5, "one way ↻", "#5F5E5A")
def g(): ring((1, 1, 1)); tr_at(-30, "A"); tr_at(90, "B", "#5F5E5A"); popup(250, 150, 182, ["Can't add train C", "This loop fits 2 trains.", "Add a platform first."])
def h(): ring((2, 1, 1)); tr_at(-30, "A"); tr_at(90, "B", "#5F5E5A"); tr_at(200, "C", "#1F4E79"); lab(cx, cy-100+8, "", "#3C3489"); lab(cx+40, 22, "2 platforms now", "#3C3489", "start")
page(6, "A round line", "A loop can jam if every post is full. The game stops you before that happens.",
     [(f, "A one-way loop with 3 posts, one platform each. Two trains run round it: fine."),
      (g, "You try to add a third train. The game says no and tells you why: the loop only has room for 2."),
      (h, "You give one post a second platform. Now there is always a free spot, so 3 trains fit.")])
# ---------------- 7 raid
def f(): seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(220, Y, "A", held=[RED]); [raider(x, y) for x, y in ((180, 70), (250, 66), (280, 92), (160, 200))]; train(L, Y+52, "B", "#5F5E5A")
def g(): seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); boom(220, Y); lab(220, Y+44, "wreck blocks the track", WAIT); [raider(x, y) for x, y in ((180, 70), (250, 66), (280, 92))]; train(L, Y+52, "B", "#5F5E5A"); waits(L+70, Y+57)
def h(): seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); hoop(L, Y-38, RED); lab(L+20, Y-60, "new hoop", GRN, "start"); train(L, Y+52, "B", "#5F5E5A"); lab(220, Y+40, "track repaired", GRN)
page(7, "A raid wrecks a train", "Trains run over small enemies, but a big raid can still wreck one.",
     [(f, "Raiders attack train A on the red stretch. A is holding the red hoop."),
      (g, "A is wrecked. The wreck blocks the track and the red hoop is lost. B and every other train on this line wait."),
      (h, "You fight the raiders off and repair the track. The post makes a new red hoop and the line runs again.")])
# ---------------- 8 double track
def f():
    seg([(L, Y), (R, Y)], RED); post(L, Y, 2); post(R, Y, 2); train(220, Y, "A", held=[RED]); train(L, Y+52, "B", "#5F5E5A"); waits(L+70, Y+57); train(R, Y+52, "C", "#1F4E79"); waits(R-70, Y+57)
def g():
    for yy in (95, 175): seg([(L, yy), (R, yy)])
    post(L, 95); post(R, 95); post(L, 175); post(R, 175); lab(220, 75, "out →"); lab(220, 210, "← back")
def h():
    for yy, c1, c2 in ((95, RED, BLU), (175, GRN, PUR)):
        seg([(L, yy), (M-20, yy)], c1); seg([(M+20, yy), (R, yy)], c2); post(L, yy); post(M, yy); post(R, yy)
    train(130, 95, "A", held=[RED]); train(305, 95, "B", "#5F5E5A", held=[BLU]); train(130, 175, "C", "#1F4E79", held=[GRN]); train(305, 175, "D", "#3B6D11", held=[PUR])
page(8, "Late game: a busy main line", "The expert layout. Most players will never need it.",
     [(f, "Many trains on one track: they keep waiting for each other in both directions."),
      (g, "You build a second track. One only goes out, the other only comes back. Trains never meet head on."),
      (h, "Add posts along both tracks. Every stretch has its own hoop, so four (or more) trains move at once.")])
