from mock import *
from burn import dial_svg
import math

def lamps(n_on, size=26):
    cols = ["#7FC86A"] * 3 + ["#FFB04A"] * 2 + ["#E8553C"] * 2
    return "".join(f'<div style="width:{size}px;height:{size}px;border-radius:50%;background:{c};opacity:{1 if i < n_on else .22};box-shadow:{"0 0 10px " + c if i < n_on else "none"};border:2px solid #111"></div>'
                   for i, c in enumerate(cols))

def fire_row(lit, size=22):
    lab = ["1", "3", "4", "2"]
    return "".join(f'<div style="width:{size}px;height:{size}px;border-radius:50%;background:{"#FFD98A" if i < lit else "#4C4F57"};border:2px solid #111;font:700 11px Bahnschrift;color:#1C1E22;display:flex;align-items:center;justify-content:center">{lab[i] if size > 16 else ""}</div>' for i in range(4))

def drum(val, label, w=170):
    digs = "".join(f'<span style="display:inline-block;width:{(w - 24) // len(val)}px;text-align:center;background:linear-gradient(#1f1d1a,#4a443c 50%,#1f1d1a);border-right:1px solid #000">{ch}</span>' for ch in val)
    return (f'<div style="width:{w}px"><div class="lab" style="text-align:center;margin-bottom:4px">{label}</div>'
            f'<div style="padding:6px 10px;background:#6B6E78;border:3px solid #D8A24A;border-radius:6px"><div style="font:700 40px Bahnschrift;color:#E6DDC8;line-height:52px;white-space:nowrap">{digs}</div></div></div>')

def leverbox():
    d = dial_svg(rev=.6).replace('#2E3238', '#3A3F46')
    glass = "".join(f'<div style="height:18px;margin-top:3px;background:{"#FF7A26" if i >= 3 else "#2b2a28"};border-radius:2px"></div>' for i in range(12))
    bolts = "".join(f'<div class="abs" style="left:{x}px;top:{y}px;width:14px;height:14px;border-radius:50%;background:#8E9199;border:2px solid #3A3F46"></div>' for x in (14, 826) for y in (14, 526))
    return (f'<div style="position:relative;width:860px;height:560px;background:linear-gradient(#6B6E78,#4C4F57);border:4px solid #8E9199;border-radius:10px;box-shadow:0 8px 24px #000a">{bolts}'
            f'<div class="abs" style="left:0;top:24px;width:860px;display:flex;justify-content:center;gap:10px">{lamps(5)}</div>'
            f'<div class="abs" style="left:0;top:64px;width:860px;display:flex;justify-content:center;gap:12px">{fire_row(2)}</div>'
            f'<div class="abs" style="left:150px;top:80px">{d}</div>'
            f'<div class="abs" style="left:34px;top:420px">{drum("2.75", "RATIO")}</div>'
            f'<div class="abs" style="left:656px;top:420px">{drum("018", "BARS IF SHIPPED")}</div>'
            f'<div class="abs" style="left:34px;top:110px;width:46px;padding:4px;background:#3A3F46;border:3px solid #D8A24A;border-radius:22px">{glass}</div>'
            '<div class="abs" style="left:22px;top:392px;width:70px;text-align:center"><span class="lab">FUEL</span></div>'
            '<div class="abs" style="left:880px;top:60px;width:30px;height:440px;background:linear-gradient(90deg,#8E9199,#4C4F57);border-radius:8px"></div>'
            '<div class="abs" style="left:866px;top:40px;width:58px;height:58px;border-radius:50%;background:#D8A24A;border:3px solid #7A5A22"></div>'
            '</div>')

def num(n, x, y):
    return f'<div class="badge" style="left:{x}px;top:{y}px">{n}</div>'

def mini():
    d = dial_svg(w=560, rev=.5).replace('#2E3238', '#3A3F46')
    bars = "".join(f'<div style="width:28px;height:10px;border-radius:5px;background:{c}"></div>' for c in ["#D8A24A", "#D8A24A", "#4C4F57"])
    return (f'<div style="position:relative;width:520px;height:330px;background:radial-gradient(#6a6660,#3c3a37);border:2px solid #8E919966;border-radius:6px;overflow:hidden">'
            '<div class="abs" style="left:250px;top:150px;font:700 28px Bahnschrift;color:#E6DDC8">+</div>'
            f'<div class="abs" style="left:300px;top:186px;width:150px;height:90px;overflow:hidden"><div style="transform:scale(.268);transform-origin:0 0">{d}</div></div>'
            f'<div class="abs" style="left:338px;top:168px;display:flex;gap:4px">{fire_row(1, 12)}</div>'
            f'<div class="abs" style="left:420px;top:300px;display:flex;gap:6px">{bars}</div>'
            '<div class="abs" style="left:14px;top:12px;font:600 16px Bahnschrift;color:#E6DDC8">Fight mode, Q held: the mini dial by the crosshair</div>'
            '<div class="abs" style="left:14px;top:296px;width:380px;font:400 15px Bahnschrift;color:#C9CBD1">bottom right: Power Stroke bars (2 ready)</div></div>')

def pulpit():
    body = ('<div style="padding:28px 34px">'
            '<div style="font:700 36px Bahnschrift;color:#E6DDC8">Engine instruments on the Stroke Pulpit: one face, three sizes</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 20px">F works only on the Pulpit (locked), so the instruments live on the lever box. The burn HUD is the same box in the same order, brought up to the screen. Art models the box; this is the layout and what each part reads.</div>'
            '<div style="display:flex;gap:150px">'
            f'<div style="position:relative"><div style="font:700 22px Bahnschrift;color:#D8A24A;margin-bottom:8px">A. The lever box (world, schematic)</div>{leverbox()}'
            + num(1, 250, 66) + num(2, 590, 100) + num(3, 300, 360) + num(4, 0, 462) + num(5, 830, 462) + num(6, 0, 150) + num(7, 890, 64) +
            '</div>'
            f'<div><div style="font:700 22px Bahnschrift;color:#D8A24A;margin-bottom:8px">C. The same face, small (proposal 5)</div>{mini()}'
            '<div style="font:400 17px Bahnschrift;color:#D9D3C4;line-height:1.4;margin-top:14px;width:520px">'
            '<b style="color:#D8A24A">B. Burn HUD</b> = the picture "HUD v1 burn at the Pulpit": the same order (lamps, firing row, dial, ratio left, bars right, fuel), at 560 px, with the chained-shift timing.<br><br>'
            '<b style="color:#D8A24A">Sizes.</b> HUD dial 560 px wide (burn) · mini dial 150 px (fight, Q held) · world dial about 0.6 m (Art), read from the F camera behind the platform.<br><br>'
            '<b style="color:#D8A24A">Moving parts.</b> The shift window moves every push, so the world dial needs a ring mesh or a shader for it, not a painted face. Lamps and drums are cheap: emissive dots and a number texture.</div></div>'
            '</div></div>')
    legend = ('<div class="legend"><div class="title">What each part reads</div>'
              '<div><b>1</b>Shift lamps (7): follow the live revs and blink in the window. Green, amber, red.</div>'
              '<div><b>2</b>Firing-order row 1-3-4-2: one lamp per shift in its grade colour = the rhythm.</div>'
              '<div><b>3</b>Rev dial: brass needle, orange window, gold perfect core, red melt zone.</div>'
              '<div><b>4</b>Ratio drum: rolls up over 0.25 s each push (number wheels, not a screen).</div>'
              '<div><b>5</b>Bars-if-shipped drum: the second number you act on.</div>'
              '<div><b>6</b>Fuel sight glass: 12 marks, drains down. "Dry in 6 s" is on the HUD only.</div>'
              '<div><b>7</b>The lever: hold F to pull it down and ship.</div>'
              '<div><b>C</b>Fight: the same dial at 150 px by the crosshair while Q is held, then gone.</div></div>')
    css = '<style>.badge{background:#D8A24A!important;color:#1C1E22!important;border-color:#1C1E22!important}.legend b{background:#D8A24A!important;color:#1C1E22!important}</style>'
    render("Pulpit instruments", page(css + body + legend, h=1010), h=1010)

if __name__ == "__main__":
    pulpit()
