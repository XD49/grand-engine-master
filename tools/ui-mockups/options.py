from mock import *

def wire(kind):
    o = '<div style="position:relative;width:580px;height:326px;background:#58534E;border:2px solid #8E919966;overflow:hidden">'
    o += '<div style="position:absolute;left:-60px;top:-140px;width:420px;height:420px;background:#7A7D86;transform:rotate(30deg)"></div>'
    def b(x, y, w, h, c="#E6DDC8", t=""):
        return f'<div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;background:{c}33;border:2px solid {c};font:600 13px Bahnschrift;color:{c};padding:2px 4px">{t}</div>'
    if kind == "A":
        o += b(14, 14, 220, 22, "#E6DDC8", "objective")
        o += b(400, 12, 120, 54, "#D8A24A", "trays + goal") + b(524, 10, 46, 46, "#D8A24A", "")
        o += b(170, 270, 240, 36, "#E6DDC8", "hotbar") + b(205, 244, 170, 18, "#FFD98A", "prompt")
        o += b(14, 276, 90, 34, "#B9B3A6", "carry")
    elif kind == "B":
        o += b(0, 262, 580, 64, "#D8A24A", "objective | engine + trays | hotbar | carry, power: one band")
        o += b(205, 236, 170, 18, "#FFD98A", "prompt")
    else:
        o += b(14, 14, 220, 22, "#E6DDC8", "objective")
        o += b(170, 270, 240, 36, "#E6DDC8", "hotbar")
        o += b(120, 90, 160, 70, "#FF7A26", "engine face shows it all (dials, tray piles)")
    o += '</div>'
    return o

def options():
    cards = [("A. Four corners", "(recommended)", "Objective top left, engine gauge + trays top right, hotbar and one prompt at the bottom. The middle stays clear. Like Factorio, but a third of the text.", wire("A")),
             ("B. One bottom band", "", "Everything in one strip along the bottom, like a car dashboard. Tidy, but your eyes leave the factory to read it, and it fights the hotbar for room.", wire("B")),
             ("C. On the engine only", "", "No flat engine panel: the dials and tray piles on the engine face carry it all. Most beautiful, but you can't read it when you walk away from the engine.", wire("C"))]
    body = '<div style="padding:30px 34px"><div style="font:700 34px Bahnschrift;color:#E6DDC8;margin-bottom:6px">HUD v1: where does the build-mode HUD live?</div>'
    body += '<div style="font:400 20px Bahnschrift;color:#C9CBD1;margin-bottom:20px">All three keep the same content (6 pieces) and send the rest to debug mode (F12). Only the place changes.</div><div style="display:flex;gap:26px">'
    for t, r, d, w in cards:
        bd = "#D8A24A" if r else "#8E919955"
        body += (f'<div style="width:600px;padding:10px;border:3px solid {bd};border-radius:8px;background:#2A2D33">{w}'
                 f'<div style="font:700 26px Bahnschrift;color:{"#D8A24A" if r else "#E6DDC8"};margin:12px 4px 4px">{t} <span style="font-size:18px">{r}</span></div>'
                 f'<div style="font:400 19px Bahnschrift;color:#D9D3C4;line-height:1.4;margin:0 4px">{d}</div></div>')
    body += '</div></div>'
    render("HUD v1 layout options", page(body, h=625), h=625)

if __name__ == "__main__":
    options()
