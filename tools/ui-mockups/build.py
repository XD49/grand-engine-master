from mock import *
from scene import P

def badge(n, x, y):
    return f'<div class="badge" style="left:{x}px;top:{y}px">{n}</div>'

def build():
    sv = scene(full_tray=True, ghost=True)
    tray = P(1, 0, 1.2)
    fuel = P(1, 6, 0)
    hud = []
    # 1 objective line (top left)
    hud.append('<div class="abs" style="left:40px;top:36px"><div class="L1"><span class="tick"></span>Lay a belt from the coal to the fuel tray&nbsp;&nbsp;<span style="color:#FFD98A">0 / 1</span></div>'
               '<div class="L3" style="margin:10px 0 0 30px;font-size:18px">Researching <b style="color:#E6DDC8">Inserters</b>'
               '<span style="display:inline-block;width:120px;height:8px;background:#1E2024;border:1px solid #73B3FF88;margin:0 10px 2px 12px;vertical-align:middle"><span style="display:block;width:62%;height:100%;background:#73B3FF"></span></span>62%</div></div>')
    # 2 engine cluster (top right)
    hud.append(engine_cluster(1340, 24))
    # world tags: bar tray FULL stamp, fuel tray low ring, +6 float
    hud.append(f'<div class="abs" style="left:{tray[0]-46:.0f}px;top:{tray[1]-86:.0f}px;padding:2px 10px;border:3px solid #FFD98A;color:#FFD98A;font:700 22px Bahnschrift;letter-spacing:2px;background:#2A2723cc;transform:rotate(-6deg)">FULL</div>')
    hud.append(f'<div class="abs" style="left:{fuel[0]-58:.0f}px;top:{fuel[1]-30:.0f}px;width:116px;height:60px;border:3px solid #9CC8F0;border-radius:50%;box-shadow:0 0 16px #9CC8F0"></div>')
    hud.append(f'<div class="abs" style="left:{tray[0]+40:.0f}px;top:{tray[1]-140:.0f}px;font:700 30px Bahnschrift;color:#FFD98A;text-shadow:0 2px 3px #000">+6</div>')
    # 3 ghost label at the cursor
    g = P(11.5, 6, 0)
    hud.append(f'<div class="abs" style="left:{g[0]+34:.0f}px;top:{g[1]-14:.0f}px" class="L3"><span style="font:500 18px Bahnschrift;color:#BFEFFF;text-shadow:0 1px 2px #000">8 belts&nbsp;&nbsp;<span style="color:#E6DDC8aa">R rotate</span></span></div>')
    # 4 context prompt + hotbar
    hud.append('<div class="abs" style="left:0;top:868px;width:1920px;text-align:center"><span class="key">E</span><span class="L2" style="font-size:26px;font-weight:600">Pour 18 ore into the tray</span></div>')
    hud.append('<div class="abs" style="left:0;top:922px;width:1920px;text-align:center;font:500 18px Bahnschrift;color:#E6DDC8cc;text-shadow:0 1px 2px #000">Belt</div>')
    slots = [slot(1, "belt", 30, sel=True), slot(2, "ins", 8), slot(3, "chest", 2), slot(4, "drill", 3), slot(5, "lab", 1, glow=True),
             slot(6, locked=True), slot(7, locked=True), slot(8, locked=True), slot(9, locked=True), slot(0, locked=True)]
    hud.append('<div class="abs" style="left:0;top:956px;width:1920px;display:flex;justify-content:center;gap:8px">' + "".join(slots) + '</div>')
    # 5 carry + power (bottom left)
    hud.append('<div class="abs plate" style="left:36px;top:964px;padding:10px 16px;width:300px">'
               '<div style="display:flex;justify-content:space-between"><span class="lab">Carry</span><span style="font:700 22px Bahnschrift">18 / 50</span></div>'
               '<div style="display:flex;justify-content:space-between;margin-top:6px"><span class="lab">Power</span><span style="font:700 22px Bahnschrift;color:#FFD98A">72%</span></div>'
               '<div style="height:8px;background:#1E2024;margin-top:4px;border:1px solid #D8A24A88"><div style="width:72%;height:100%;background:#D8A24A"></div></div></div>')
    # badges
    hud += [badge(1, 22, 22), badge(2, 1880, 18), badge(3, 1306, 140), badge(4, 1130, 862), badge(5, 22, 940),
            badge(6, g[0] + 20, g[1] - 52), badge(7, tray[0] - 98, tray[1] - 100), badge(8, fuel[0] - 92, fuel[1] - 48)]
    legend = ('<div class="legend"><div class="title">HUD v1, BUILD MODE (iso): four corners, the middle stays clear for the factory</div>'
              '<div><b>1</b>Objective line: one verb + a counter. Under it, research only while it runs.</div>'
              '<div><b>2</b>Engine gauge: time until the engine goes cold (big), Noise as the faint outer ring (no number).</div>'
              '<div><b>3</b>The three trays and the stage goal. Amber when a tray is full, frost-blue when fuel runs low.</div>'
              '<div><b>4</b>One context prompt with its key, then the hotbar. A new unlock glows. Item name fades after 1.5 s.</div>'
              '<div><b>5</b>Carry always; Power only when below 100% or in a blackout.</div>'
              '<div><b>6</b>Ghost label at the cursor: how many, and the one key that matters.</div>'
              '<div><b>7</b>In the world: a full bar tray gets a FULL stamp; bars land as small +N floats.</div>'
              '<div><b>8</b>In the world: a frost ring on a starving fuel tray. Everything else moves to debug (F12).</div></div>')
    body = f'<div class="frame">{sv}{"".join(hud)}</div>{legend}'
    render("HUD v1 build mode", page(body))

if __name__ == "__main__":
    build()
