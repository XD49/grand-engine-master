# Hoop (token) rail: 8 example layouts, what the player faces, where it fails (Lead, 5 Dec, ideation)
import sys
OUT = sys.argv[1]
W, H = 1400, 1030
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>',
     '<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">Hoop rail: 8 layouts a player will build, where they fail, and the fix (ideation, not locked) - Lead, 5 Dec</text>']
RED, BLU, PUR, GRN, ORG = "#D85A30", "#378ADD", "#7F77DD", "#1D9E75", "#BA7517"
def t(x, y, s, sz=12, c="#2C2C2A", b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s}</text>')
def tr(pts, c="#2C2C2A", w=5):
    d = "M" + " L".join(f"{x},{y}" for x, y in pts)
    o.append(f'<path d="{d}" fill="none" stroke="{c}" stroke-width="{w}" stroke-linejoin="round"/>')
def seg(pts, hc):  # track stretch tinted with its hoop colour underneath
    d = "M" + " L".join(f"{x},{y}" for x, y in pts)
    o.append(f'<path d="{d}" fill="none" stroke="{hc}" stroke-width="11" opacity="0.28" stroke-linejoin="round"/>')
    tr(pts)
def post(x, y, plat=1):
    h = 12 + 10 * (plat - 1)
    o.append(f'<rect x="{x-13}" y="{y-h/2-2}" width="26" height="{h+4}" rx="3" fill="#D3CFC2" stroke="#3F3E3A" stroke-width="1.2"/>')
    for i in range(plat):
        yy = y - (plat-1)*5 + i*10
        o.append(f'<line x1="{x-11}" y1="{yy}" x2="{x+11}" y2="{yy}" stroke="#2C2C2A" stroke-width="2"/>')
def hoop(x, y, c, r=7): o.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="none" stroke="{c}" stroke-width="3"/>')
def train(x, y, c="#993C1D", rot=0, held=None):
    o.append(f'<rect x="{x-14}" y="{y-5}" width="28" height="10" rx="2" fill="{c}" transform="rotate({rot} {x} {y})"/>')
    if held: hoop(x, y-13, held, 5)
def stuck(x, y): o.append(f'<g stroke="#E24B4A" stroke-width="3" stroke-linecap="round"><line x1="{x-7}" y1="{y-7}" x2="{x+7}" y2="{y+7}"/><line x1="{x+7}" y1="{y-7}" x2="{x-7}" y2="{y+7}"/></g>')
PW, PH = 333, 480
def panel(i, title, verdict, vc, face, fix):
    col, row = i % 4, i // 4
    x0, y0 = 20 + col * (PW + 9), 46 + row * (PH + 12)
    o.append(f'<rect x="{x0}" y="{y0}" width="{PW}" height="{PH}" rx="10" fill="#FFFFFF" stroke="#B4B2A9"/>')
    o.append(f'<rect x="{x0}" y="{y0}" width="{PW}" height="30" rx="10" fill="#F1EFE8"/><rect x="{x0}" y="{y0+20}" width="{PW}" height="10" fill="#F1EFE8"/>')
    t(x0 + 12, y0 + 20, f"{i+1}. {title}", 13, b=True)
    o.append(f'<rect x="{x0+PW-92}" y="{y0+7}" width="82" height="17" rx="8" fill="{vc}"/>'); t(x0 + PW - 51, y0 + 20, verdict, 11, "#FFFFFF", True, "middle")
    o.append(f'<rect x="{x0+8}" y="{y0+38}" width="{PW-16}" height="200" rx="6" fill="#E9E4D6"/>')
    yy = y0 + 262
    t(x0 + 12, yy, "WHAT YOU FACE", 11.5, "#854F0B", True); yy += 18
    for l in face: t(x0 + 12, yy, l, 12); yy += 17
    yy += 8
    t(x0 + 12, yy, "THE FIX / THE RULE", 11.5, "#0F6E56", True); yy += 18
    for l in fix: t(x0 + 12, yy, l, 12); yy += 17
    return x0, y0 + 38
OK, FAIL, PRO = "#1D9E75", "#E24B4A", "#7F77DD"
# 1 one line one train
x, y = panel(0, "One line, one train", "WORKS", OK,
             ["Home yard to a mine, one train.", "The train takes the red hoop out", "and brings it back each trip.", "No thinking needed: your first line."],
             ["Nothing to do. This is the start", "of the game (and the hand-crank", "trolley in Side 2)."])
seg([(x+40, y+100), (x+277, y+100)], RED); post(x+30, y+100); post(x+287, y+100)
train(x+150, y+100, held=RED); t(x+30, y+130, "Home", 11, b=True, a="middle"); t(x+287, y+130, "Mine", 11, b=True, a="middle")
# 2 two trains, one platform
x, y = panel(1, "Two trains, posts too small", "FAILS", FAIL,
             ["You add a 2nd train. Train A waits", "at the mine post for the hoop.", "Train B brings it back, but the post", "has one platform and A is on it.", "B can't get in, A can't get out."],
             ["Give a post 2 platforms (a siding)", "if trains meet there. The game", "warns: 'This post can jam: 2 trains,", "1 platform.' and shows the fix."])
seg([(x+40, y+100), (x+277, y+100)], RED); post(x+30, y+100); post(x+287, y+100)
train(x+287, y+80, "#5F5E5A"); t(x+287, y+64, "A", 11, b=True, a="middle")
train(x+250, y+100, held=RED); t(x+228, y+122, "B", 11, b=True); stuck(x+268, y+120)
# 3 passing siding
x, y = panel(2, "Long line, add a passing post", "WORKS", OK,
             ["One long stretch = one train at a", "time, so ore arrives too slowly.", "You build a post with 2 platforms", "in the middle. Now 2 stretches,", "2 hoops: 2 trains can run at once."],
             ["More posts = more trains. This is", "the main 'puzzle' of the system:", "where to split, how many sidings."])
seg([(x+40, y+100), (x+150, y+100)], RED); seg([(x+176, y+100), (x+277, y+100)], BLU)
post(x+30, y+100); post(x+163, y+100, 2); post(x+287, y+100)
train(x+95, y+100, held=RED); train(x+225, y+100, "#5F5E5A", held=BLU)
# 4 branch
x, y = panel(3, "A branch to a second mine", "WORKS", OK,
             ["You split the track to reach a new", "mine. The split point becomes a", "post by itself (you can't skip it).", "Main line and branch each get", "their own hoop."],
             ["Junction = post, always. Give it 2", "platforms if trains from the branch", "and the main line meet there."])
seg([(x+40, y+70), (x+150, y+70)], RED); seg([(x+176, y+70), (x+277, y+70)], BLU); seg([(x+170, y+82), (x+270, y+170)], PUR)
post(x+30, y+70); post(x+163, y+70, 2); post(x+287, y+70); post(x+280, y+178)
train(x+225, y+70, held=BLU); train(x+222, y+128, "#5F5E5A", 42, held=PUR)
t(x+287, y+100, "Mine 1", 11, b=True, a="middle"); t(x+235, y+196, "Mine 2", 11, b=True, a="middle")
# 5 crossing
x, y = panel(4, "Two lines cross", "WORKS", OK,
             ["Your ore line crosses a tram line.", "The crossing square becomes its", "own tiny stretch with an orange", "hoop. Whoever holds it crosses;", "the other waits a moment."],
             ["Automatic. Keep crossings few:", "every crossing is a small wait.", "A bridge (later tech) removes it."])
seg([(x+30, y+100), (x+140, y+100)], RED); seg([(x+180, y+100), (x+290, y+100)], RED)
seg([(x+160, y+20), (x+160, y+80)], BLU); seg([(x+160, y+120), (x+160, y+185)], BLU)
seg([(x+140, y+100), (x+180, y+100)], ORG); seg([(x+160, y+80), (x+160, y+120)], ORG)
train(x+100, y+100, held=ORG); train(x+160, y+55, "#5F5E5A", 90); stuck(x+182, y+55)
t(x+200, y+150, "tram waits", 11, "#E24B4A", True)
# 6 loop
x, y = panel(5, "A loop with too many trains", "FAILS", FAIL,
             ["A one-way loop with 3 stretches", "and 3 trains. Each train holds a", "hoop and wants the next one.", "Nobody can move: a ring jam."],
             ["Rule: trains on a loop must be fewer", "than its stretches (or posts need", "a free platform). The game counts", "and warns before you add the train."])
cx, cy, r = x+160, y+100, 70
import math
pts = [(cx + r*math.cos(math.radians(a)), cy + r*math.sin(math.radians(a))) for a in range(0, 361, 10)]
for a0, a1, c in ((0, 120, RED), (120, 240, BLU), (240, 360, PUR)):
    seg([(cx + r*math.cos(math.radians(a)), cy + r*math.sin(math.radians(a))) for a in range(a0, a1+1, 10)], c)
for a in (0, 120, 240):
    post(cx + r*math.cos(math.radians(a)), cy + r*math.sin(math.radians(a)))
for a, c in ((100, RED), (220, BLU), (340, PUR)):
    xx, yy = cx + r*math.cos(math.radians(a)), cy + r*math.sin(math.radians(a))
    train(xx, yy, "#993C1D", a+90); hoop(xx + (16 if a == 340 else -16), yy - 6, c, 5)
stuck(cx, cy)
# 7 double track
x, y = panel(6, "Busy main line: double track", "PRO", PRO,
             ["Late game: two one-way tracks,", "each split by posts every Head.", "Trains never meet head-on, and", "each stretch has its own hoop:", "many trains, high flow."],
             ["The 'expert' layout. The upgrade", "here is an automatic post (really", "a signal) to split stretches even", "shorter, for players who want it."])
seg([(x+40, y+75), (x+150, y+75)], RED); seg([(x+176, y+75), (x+277, y+75)], BLU)
seg([(x+40, y+125), (x+150, y+125)], GRN); seg([(x+176, y+125), (x+277, y+125)], PUR)
for px in (30, 163, 287): post(x+px, y+75); post(x+px, y+125)
train(x+100, y+75, held=RED); train(x+225, y+75, held=BLU); train(x+90, y+125, "#5F5E5A", held=GRN); train(x+220, y+125, "#5F5E5A", held=PUR)
t(x+160, y+48, "outbound  →", 11, b=True, a="middle"); t(x+160, y+160, "←  inbound", 11, b=True, a="middle")
# 8 raid
x, y = panel(7, "A raid wrecks a train", "FAILS*", FAIL,
             ["Raiders destroy a train that holds", "the red hoop. The hoop drops on the", "track. The stretch stays locked:", "every other train waits."],
             ["Go and get the hoop back (a short", "fight). Or the post forges a spare", "after a few minutes. *A fail by", "design: it gives raids a real goal."])
seg([(x+40, y+100), (x+277, y+100)], RED); post(x+30, y+100); post(x+287, y+100)
o.append(f'<g fill="#5F5E5A"><polygon points="{x+140},{y+94} {x+168},{y+90} {x+175},{y+108} {x+145},{y+112}"/></g>')
hoop(x+190, y+120, RED); t(x+204, y+124, "dropped hoop", 11, "#E24B4A", True)
train(x+70, y+100, "#5F5E5A"); stuck(x+70, y+80)
for dx, dy in ((150, 50), (178, 40), (200, 62), (128, 150), (215, 150)):
    o.append(f'<circle cx="{x+dx}" cy="{y+dy}" r="5" fill="#2C2C2A"/>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
