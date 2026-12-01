from mock import *
from scene import P
from final import fix, decal, DEC
from icons import STATE, svg

def tag(x, y, z, name, val, col="#E6DDC8", icon=None):
    sx, sy = P(x, y, z)
    ic = f'<span style="display:inline-block;vertical-align:-6px;margin-right:6px">{svg(icon, 24)}</span>' if icon else ""
    return (f'<div class="abs" style="left:{sx:.0f}px;top:{sy:.0f}px;transform:translate(-50%,-100%)">'
            f'<div style="padding:3px 10px;background:#3A3F46e6;border:2px solid {col}99;border-radius:4px;white-space:nowrap;font:600 20px Bahnschrift;color:#E6DDC8">'
            f'{ic}<span style="color:#E6DDC8aa;font-weight:500">{name}</span>&nbsp;&nbsp;<b style="color:{col}">{val}</b></div>'
            f'<div style="width:2px;height:16px;background:{col}99;margin:0 auto"></div></div>')

def frame(alt):
    sv = scene(full_tray=True, ghost=False)
    hud = [decal(DEC + "DECAL_full_stamp_v01.png", 2.3, -0.5), decal(DEC + "DECAL_frost_ring_v01.png", -0.5, 4.5)]
    hud.append('<div class="abs" style="left:40px;top:36px"><div class="L1"><span class="tick"></span>Lay a belt from the coal to the fuel tray&nbsp;&nbsp;<span style="color:#FFD98A">0 / 1</span></div></div>')
    hud.append(fix(engine_cluster(1340, 24)))
    slots = [slot(1, "belt", 30, sel=True), slot(2, "ins", 8), slot(3, "chest", 2), slot(4, "drill", 3), slot(5, "lab", 1)] + [slot(i, locked=True) for i in (6, 7, 8, 9, 0)]
    hud.append(fix('<div class="abs" style="left:0;top:1004px;width:1920px;display:flex;justify-content:center;gap:8px">' + "".join(slots) + '</div>'))
    full = dict((n, b) for n, c, b in STATE)
    if alt:
        hud += [tag(0, -12.6, .2, "ore", "14 / 24"), tag(1, 6, .2, "fuel", "2 / 12", "#9CC8F0", full["No fuel"]),
                tag(1, 0, 1.0, "bars", "40 / 40", "#FFD98A", full["Output full"]), tag(14, -11.5, 2.1, "iron", "10 / 10", "#FFD98A", full["Output full"]),
                tag(16.5, -14, 2.1, "iron", "4 / 10"), tag(4.5, -11, .6, "inserter", "ore → tray")]
        hud.append('<div class="abs" style="left:0;top:770px;width:1920px;text-align:center;transform:translateX(-0px)"><span class="key">Alt</span><span class="L3">held: what is inside everything</span></div>')
    return f'<div class="frame">{sv}{"".join(hud)}</div>'

def alt():
    sc = .72
    wrap = lambda h, t: (f'<div><div style="font:700 22px Bahnschrift;color:#D8A24A;margin-bottom:8px">{t}</div>'
                         f'<div style="width:924px;height:470px;overflow:hidden;border:2px solid #8E919966">'
                         f'<div style="transform:scale({sc}) translate(-540px,-200px);transform-origin:0 0;width:1920px;height:1080px">{h}</div></div></div>')
    body = ('<div style="padding:28px 34px">'
            '<div style="font:700 36px Bahnschrift;color:#E6DDC8">Proposal: hold Alt to see what is inside everything</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 18px">From Factorio\'s alt mode. Off by default, so the factory stays clean; hold Alt and every tray, basin, drill and inserter shows a small label in the world. Let go and they fade (0.15 s).</div>'
            f'<div style="display:flex;gap:24px">{wrap(frame(False), "Alt up (the middle of HUD v1 final A)")}{wrap(frame(True), "Alt held")}</div>'
            '<div style="font:400 18px Bahnschrift;color:#D9D3C4;line-height:1.5;margin-top:18px">'
            '<b style="color:#D8A24A">What it shows.</b> One label per building: what it holds and its cap (20 px at 1080p, haze plate, a thin stem down to the building). The building state icon (no fuel, output full...) rides at the front of the label. '
            'Inserters show where they move things. Colours as the tray rows: white-heat when full, frost-blue when starving. '
            '<b style="color:#D8A24A">Why.</b> The top-right tray plate can stay three rows forever; anything more detailed is one key away, on the thing it describes. '
            '<b style="color:#D8A24A">Rules.</b> Hold, not toggle (so it is never left on by mistake; a toggle option can go in settings). Only buildings on screen. Labels never cover the player or the prompt band. Off in fight mode. '
            '<b style="color:#D8A24A">Cost.</b> Coder: one world-label pass reading the counts the buildings already have. Art: none (uses the plate style).</div></div>')
    render("Proposal Alt labels", page(body, h=820), h=820)

if __name__ == "__main__":
    alt()
