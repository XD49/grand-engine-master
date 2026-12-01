from mock import *
import shutil

K = 1920 / 1175
SRC = r"D:\Game Dev\Dopamine Factory\reports\board\img\Coder - tutorial step 1.png"
COL = {"keep": "#3E9B4F", "move": "#D08A1E", "debug": "#6B6E78", "drop": "#C23A2A"}
# id, x, y (original px), verdict
ITEMS = [(1, 228, 14, "move"), (2, 228, 46, "keep"), (3, 228, 66, "debug"), (4, 228, 86, "move"), (5, 228, 142, "keep"),
         (6, 948, 12, "keep"), (7, 948, 40, "debug"), (8, 948, 62, "keep"), (9, 948, 78, "debug"), (10, 948, 96, "drop"),
         (11, 948, 146, "move"), (12, 948, 166, "debug"), (13, 948, 188, "move"), (14, 440, 276, "debug"), (15, 368, 432, "keep"),
         (16, 700, 492, "keep"), (17, 880, 514, "drop"), (18, 612, 206, "keep")]

def audit():
    shutil.copy(SRC, os.path.join(HERE, "shot.png"))
    marks = "".join(f'<div class="abs" style="left:{x*K:.0f}px;top:{y*K:.0f}px;width:34px;height:34px;border-radius:50%;background:{COL[v]};color:#fff;'
                    f'font:700 18px Bahnschrift;display:flex;align-items:center;justify-content:center;border:3px solid #fff;box-shadow:0 2px 6px #000">{i}</div>'
                    for i, x, y, v in ITEMS)
    leg = "".join(f'<span style="display:inline-flex;align-items:center;margin-right:30px"><span style="width:22px;height:22px;border-radius:50%;background:{c};margin-right:8px;border:2px solid #fff"></span>{t}</span>'
                  for t, c in [("keep (reworked into HUD v1)", COL["keep"]), ("move (to a window, the world, or another place)", COL["move"]),
                               ("debug mode (F12)", COL["debug"]), ("drop", COL["drop"])])
    names = ["Stage + integrity", "Stage goal (smelt / score)", "Omen line", "Power, field, embers, carry", "Objective line",
             "Engine coal / ore", "Factory value, yield, variety", "Bar tray count", "Milestones line", "Engine state sentence",
             "Engine level / XP strip", "Surge odds, Swell, spills", "Noise, sides open, pry bar", "Layout test tag", "Quickbar + its help line",
             "Hand prompt (Hold E)", "Controls line", "Spill pile count"]
    lst = "".join(f'<div><b style="background:{COL[ITEMS[i][3]]}">{i+1}</b>{n}</div>' for i, n in enumerate(names))
    body = (f'<div style="padding:24px 0 0 0"><div style="padding:0 34px 14px;font:700 34px Bahnschrift;color:#E6DDC8">UI audit: the screen today (Playtest build, tutorial step 1)</div>'
            f'<div style="position:relative;width:1920px;height:{548*K:.0f}px"><img src="shot.png" style="width:1920px">{marks}</div>'
            f'<div style="padding:16px 34px;font:500 20px Bahnschrift;color:#D9D3C4">{leg}</div>'
            f'<div class="legend" style="grid-template-columns:repeat(6,1fr)">{lst}</div>'
            '<div style="padding:10px 34px 20px;font:400 19px Bahnschrift;color:#C9CBD1">18 pieces on one idle screen, nearly all of them always on. HUD v1 keeps 6 in build mode. Not shown here: the burn panel, the cards, the black box, the fight HUD (full list in the report).</div></div>')
    render("UI audit today", page(body, h=1250), h=1250)

if __name__ == "__main__":
    audit()
