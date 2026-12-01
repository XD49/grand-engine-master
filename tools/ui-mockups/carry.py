from mock import *
from final import fix

SV = scene(full_tray=True, ghost=False)

def plate(val, col="#E6DDC8", extra="", op=1.0, power=False):
    pw = ('<div style="display:flex;justify-content:space-between;margin-top:6px"><span class="lab">Power</span><span style="font:700 22px Bahnschrift;color:#FFD98A">72%</span></div>'
          '<div style="height:8px;background:#4C4F57;margin-top:4px;border:1px solid #D8A24A88"><div style="width:72%;height:100%;background:#D8A24A"></div></div>') if power else ""
    return (f'<div class="abs plate" style="left:24px;bottom:8px;padding:10px 16px;width:300px;opacity:{op}">'
            f'<div style="display:flex;justify-content:space-between;align-items:baseline"><span class="lab">Carry</span><span style="font:700 22px Bahnschrift;color:{col}">{val}{extra}</span></div>{pw}</div>')

def shot(inner, title, note):
    slots = [slot(1, "belt", 30, sel=True), slot(2, "ins", 8), slot(3, "chest", 2), slot(4, "drill", 3)] + [slot(i, locked=True) for i in (5, 6, 7, 8, 9, 0)]
    hb = fix('<div class="abs" style="left:0;top:1004px;width:1920px;display:flex;justify-content:center;gap:8px">' + "".join(slots) + '</div>')
    # crop: bottom-left 900 x 360 of the screen, scaled 0.48
    return (f'<div style="width:432px"><div style="font:700 20px Bahnschrift;color:#D8A24A;margin-bottom:6px">{title}</div>'
            f'<div style="width:432px;height:190px;overflow:hidden;border:2px solid #8E919966;position:relative">'
            f'<div style="position:absolute;left:0;top:0;width:1920px;height:1080px;transform:scale(.675) translate(0,-800px);transform-origin:0 0">'
            f'<div class="frame">{SV}{hb}{inner}</div></div></div>'
            f'<div style="font:400 16px Bahnschrift;color:#D9D3C4;line-height:1.35;margin-top:8px">{note}</div></div>')

def carry():
    a = shot("", "1. Nothing changed: hidden", "Walking, building, looking. The bottom-left corner is empty; the world shows through.")
    b = shot(plate("24 / 50", extra='<span style="color:#FFD98A;font-size:18px">&nbsp;+6</span>'), "2. You pick up: 3 s",
             "Picking up or dropping shows the plate for 3 s with the change (+6). It fades over 0.3 s. Each new change restarts the 3 s.")
    c = shot(plate("44 / 50", col="#FFD98A"), "3. Near the cap: stays",
             "At 80% or more it stays and turns amber, because now it matters. At 50 / 50 it reads FULL in white-heat.")
    d = shot(plate("18 / 50", power=True), "4. Power below 100%: stays",
             "Power rules are unchanged: the plate stays while Power is below 100% or in a blackout, with carry in it.")
    body = ('<div style="padding:28px 34px">'
            '<div style="font:700 36px Bahnschrift;color:#E6DDC8">Proposal: Carry hides itself when nothing changed</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 18px">From the PS2-era HUDs (Jak, Ratchet): show a number when it changes or when it matters, otherwise let the world have the corner. '
            'A small change to the locked HUD v1 (corner 5 was "Carry always"), so it is the director\'s call.</div>'
            f'<div style="display:flex;gap:28px">{a}{b}{c}{d}</div>'
            '<div style="font:400 18px Bahnschrift;color:#D9D3C4;line-height:1.5;margin-top:20px">'
            '<b style="color:#D8A24A">Also shows</b> while you stand at a tray or basin with E (so you see what you can pour), and while TAB is open. '
            '<b style="color:#D8A24A">Never hides</b> in the tutorial\'s first 3 steps (players are learning to carry). '
            '<b style="color:#D8A24A">Settings</b>: "Always show carry" for players who want it. '
            '<b style="color:#D8A24A">Cost</b>: Coder, one timer and two thresholds; nothing for Art.</div></div>')
    render("Proposal Carry auto-hide", page(body, h=510), h=510)

if __name__ == "__main__":
    carry()
