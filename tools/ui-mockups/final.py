from mock import *
from scene import P

DEC = "file:///D:/Game%20Dev/Dopamine%20Factory/ArtSource/UI/Decals/"
FIX = {"#2A2D33ee": "#4C4F57e6", "#24262Bcc": "#3A3F46cc", "#2E3238e6": "#3A3F46e6", "#1E2024": "#4C4F57"}
def fix(h):
    for a, b in FIX.items(): h = h.replace(a, b)
    return h

def decal(src, x0, y0, z=0.01):
    # ground decal, 128 image px = 1 m; image u along +x, v along +y
    ox, oy = P(x0, y0, z)
    return (f'<img src="{src}" class="abs" style="left:0;top:0;transform-origin:0 0;'
            f'transform:matrix(.25,.125,-.25,.125,{ox:.1f},{oy:.1f});opacity:.95">')

def badge(n, x, y):
    return f'<div class="badge" style="left:{x}px;top:{y}px">{n}</div>'

def meas(y, label, x=1372, col="#D8A24A"):
    return (f'<div class="abs" style="left:{x}px;top:{y}px;width:150px;border-top:1px dashed {col}"></div>'
            f'<div class="abs" style="left:{x+156}px;top:{y-10}px;font:600 15px Bahnschrift;color:{col};text-shadow:0 1px 2px #000">{label}</div>')

def final():
    sv = scene(full_tray=True, ghost=True)
    tray = P(1, 0, 1.2)
    hud = []
    # world decals (Art): FULL stamp in front of the bar tray, frost ring on the fuel basin
    dec = decal(DEC + "DECAL_full_stamp_v01.png", 2.3, -0.5) + decal(DEC + "DECAL_frost_ring_v01.png", -0.5, 4.5)
    hud.append(f'<div class="abs" style="left:{tray[0]+40:.0f}px;top:{tray[1]-140:.0f}px;font:700 30px Bahnschrift;color:#FFD98A;text-shadow:0 2px 3px #000">+6</div>')
    # 1 objective (top left)
    hud.append('<div class="abs" style="left:40px;top:36px"><div class="L1"><span class="tick"></span>Lay a belt from the coal to the fuel tray&nbsp;&nbsp;<span style="color:#FFD98A">0 / 1</span></div>'
               '<div class="L3" style="margin:10px 0 0 30px;font-size:18px">Researching <b style="color:#E6DDC8">Inserters</b>'
               '<span style="display:inline-block;width:120px;height:8px;background:#4C4F57;border:1px solid #73B3FF88;margin:0 10px 2px 12px;vertical-align:middle"><span style="display:block;width:62%;height:100%;background:#73B3FF"></span></span>62%</div></div>')
    # 2+3 engine gauge + tray plate (top right)
    hud.append(fix(engine_cluster(1340, 24)))
    # ghost label
    g = P(11.5, 6, 0)
    hud.append(f'<div class="abs" style="left:{g[0]+34:.0f}px;top:{g[1]-14:.0f}px"><span style="font:500 18px Bahnschrift;color:#BFEFFF;text-shadow:0 1px 2px #000">8 belts&nbsp;&nbsp;<span style="color:#E6DDC8aa">R rotate</span></span></div>')
    # 4 bottom stack: prompt band 918-958, item name 970-992, slots 1004-1072
    hud.append('<div class="abs" style="left:0;top:918px;width:1920px;height:40px;display:flex;justify-content:center;align-items:center">'
               '<span style="position:relative"><span class="key">E</span><span class="L2" style="font-size:26px;font-weight:600">Pour 18 ore into the tray</span>'
               '<span style="position:absolute;left:0;right:0;bottom:-6px;height:3px;background:#4C4F57"><span style="display:block;width:45%;height:100%;background:#D8A24A"></span></span></span></div>')
    hud.append('<div class="abs" style="left:0;top:970px;width:1920px;height:22px;text-align:center;font:500 18px Bahnschrift;color:#E6DDC8cc;text-shadow:0 1px 2px #000">Belt</div>')
    slots = [slot(1, "belt", 30, sel=True), slot(2, "ins", 8), slot(3, "chest", 2), slot(4, "drill", 3), slot(5, "lab", 1, glow=True),
             slot(6, locked=True), slot(7, locked=True), slot(8, locked=True), slot(9, locked=True), slot(0, locked=True)]
    hud.append(fix('<div class="abs" style="left:0;top:1004px;width:1920px;display:flex;justify-content:center;gap:8px">' + "".join(slots) + '</div>'))
    # 5 carry + power (bottom left, bottom at 1072)
    hud.append('<div class="abs plate" style="left:24px;bottom:8px;padding:10px 16px;width:300px">'
               '<div style="display:flex;justify-content:space-between"><span class="lab">Carry</span><span style="font:700 22px Bahnschrift">18 / 50</span></div>'
               '<div style="display:flex;justify-content:space-between;margin-top:6px"><span class="lab">Power</span><span style="font:700 22px Bahnschrift;color:#FFD98A">72%</span></div>'
               '<div style="height:8px;background:#4C4F57;margin-top:4px;border:1px solid #D8A24A88"><div style="width:72%;height:100%;background:#D8A24A"></div></div></div>')
    # 6 craft queue (bottom right, only while crafting)
    q = "".join(f'<div style="position:relative;width:44px;height:44px;border-radius:6px;background:#4C4F57e6;border:2px solid #8E919966">'
                f'<svg width="40" height="40" style="position:absolute;left:0;top:0" viewBox="0 0 44 48">{ICONS[ic]}</svg>'
                f'<svg width="44" height="44" style="position:absolute;left:-2px;top:-2px"><path d="{arc(22,22,19,0,360*k-0.01)}" stroke="#D8A24A" stroke-width="3" fill="none"/></svg></div>'
                for ic, k in [("belt", .7), ("ins", 0.001)])
    hud.append(f'<div class="abs" style="right:24px;bottom:8px;display:flex;gap:8px;align-items:center"><span class="lab" style="margin-right:4px">Crafting</span>{q}</div>')
    # measurements (right of the hotbar)
    hud.append('<div class="abs" style="left:540px;top:918px;width:840px;height:40px;border:1px dashed #D8A24A99;border-radius:4px"></div>')
    hud += [meas(918, "918  prompt band top"), meas(958, "958  band bottom  /  970 item name"),
            meas(1004, "1004  slot tops"), meas(1072, "1072  slot bottoms: 8 px to the edge"), meas(1079, "", col="#E6DDC8")]
    hud += [badge(1, 22, 22), badge(2, 1880, 18), badge(3, 1306, 140), badge(4, 498, 918), badge(5, 22, 940),
            badge(6, 1706, 984), badge(8, 540, 1020), badge(7, g[0] + 20, g[1] - 52)]
    css = ('<style>.badge{background:#D8A24A!important;color:#1C1E22!important;border-color:#1C1E22!important}'
           '.legend b{background:#D8A24A!important;color:#1C1E22!important}</style>')
    legend = ('<div class="legend"><div class="title">HUD v1 FINAL A, BUILD MODE: four corners, the hotbar on the bottom edge (sizes at 1080p, x s)</div>'
              '<div><b>1</b>Objective line (30 px) at 40, 36. Research line under it only while research runs.</div>'
              '<div><b>2</b>Engine gauge: time until cold; Noise is the faint outer ring. Dial disc lifted to haze.</div>'
              '<div><b>3</b>Trays: fuel, ore, bars (3 output trays summed). FULL and frost are world decals now.</div>'
              '<div><b>4</b>Prompt band 918-958, fixed in every mode ("H  To arms" sits here too). Brass underline = progress.</div>'
              '<div><b>5</b>Carry + Power (Power only below 100%). Bottom at 1072, lined up with the hotbar.</div>'
              '<div><b>6</b>Craft queue, only while crafting. Same bottom line.</div>'
              '<div><b>7</b>Ghost label at the cursor: how many, and the one key that matters.</div>'
              '<div><b>8</b>Hotbar: 10 slots of 68 px, 8 px gaps, 8 px from the bottom edge; no panel, no help line.</div></div>')
    body = f'{css}<div class="frame">{sv}{dec}{"".join(hud)}</div>{legend}'
    render("HUD v1 final A build mode", page(body, h=1290), h=1290)

if __name__ == "__main__":
    final()
