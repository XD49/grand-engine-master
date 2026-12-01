from mock import *

PW, PH = 432, 243
C = {"copy": "#3E9B4F", "change": "#D08A1E", "drop": "#8E9199", "later": "#73B3FF"}

def box(x, y, w, h, t, col="#8E9199", fill="#3A3F46", round_=False, dash=False):
    r = "50%" if round_ else "4px"
    b = f"2px {'dashed' if dash else 'solid'} {col}"
    return (f'<div class="abs" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;border:{b};border-radius:{r};background:{fill}cc;'
            f'font:600 11px Bahnschrift;color:#E6DDC8;display:flex;align-items:center;justify-content:center;text-align:center;line-height:1.1">{t}</div>')

def panel(title, sub, items, notes):
    inner = "".join(box(*it) if len(it) >= 5 else "" for it in items)
    chips = "".join(f'<div style="margin:5px 0;font:400 16px Bahnschrift;color:#D9D3C4;line-height:1.25"><span style="display:inline-block;width:64px;padding:1px 0;margin-right:8px;text-align:center;border-radius:3px;font:700 12px Bahnschrift;letter-spacing:1px;color:#111;background:{C[v]}">{v.upper()}</span>{t}</div>' for v, t in notes)
    return (f'<div style="width:{PW}px"><div style="font:700 24px Bahnschrift;color:#D8A24A">{title}</div><div style="font:400 15px Bahnschrift;color:#C9CBD1;margin-bottom:8px">{sub}</div>'
            f'<div style="position:relative;width:{PW}px;height:{PH}px;background:linear-gradient(#5A5650,#3F3C39);border:2px solid #8E919966;border-radius:4px;overflow:hidden">{inner}</div>'
            f'<div style="margin-top:10px">{chips}</div></div>')

def sheet():
    fac = panel("Factory builder", "Factorio pattern (layout sketch)", [
        (150, 206, 132, 26, "quickbar 1-0"), (288, 206, 40, 26, "short-cuts"), (346, 8, 78, 78, "minimap"),
        (8, 8, 120, 18, "research bar"), (346, 92, 78, 60, "hover info"), (362, 160, 62, 18, "alerts"),
        (60, 110, 34, 34, "&#9888;", "#E8553C", "#3A3F46"), (190, 90, 76, 22, "alt labels", "#73B3FF", "#3A3F46", False, True)],
        [("copy", "quickbar bottom centre (done)"), ("copy", "status icons on the building"), ("change", "alt mode as a hold key"),
         ("copy", "hover info as L4 tooltips"), ("later", "alerts + minimap, big map"), ("drop", "stats on screen (window only)")])
    hd = panel("Swarm shooter", "Helldivers 2 pattern (layout sketch)", [
        (150, 6, 132, 16, "compass"), (8, 30, 130, 18, "objective"), (8, 64, 96, 80, "call list while key held", "#D8A24A", "#3A3F46", False, True),
        (8, 210, 120, 24, "health"), (310, 206, 114, 28, "ammo + grenades"), (208, 113, 16, 16, "+"), (260, 70, 18, 18, "&#9670;", "#E8553C")],
        [("copy", "nearly empty fight screen (done)"), ("copy", "input shown only while held"), ("change", "bottom right: Power Stroke only"),
         ("copy", "world markers (spiked)"), ("copy", "compass only in a Blow-by"), ("drop", "teammate status, pings")])
    ps2 = panel("PS2 era", "Jak / Ratchet / SotC / GT patterns (sketch)", [
        (8, 8, 90, 26, "health shows when hit", "#8E9199", "#3A3F46", False, True), (324, 8, 100, 26, "counter rolls + fades", "#8E9199", "#3A3F46", False, True),
        (330, 150, 86, 86, "big tach + shift light", "#D8A24A", "#3A3F46", True), (196, 160, 40, 40, "grip ring", "#E6DDC8", "#3A3F46", True, True)],
        [("copy", "hide what didn't change"), ("copy", "counters roll up and pop"), ("copy", "one meter, only when it matters"),
         ("copy", "round tach for the burn"), ("copy", "chunky text + shadow, 16 px floor"), ("copy", "diegetic gauges (Pulpit dial)")])
    ours = panel("Grand Engine Master", "HUD v1 final A (locked)", [
        (8, 8, 170, 18, "objective (+ research)", "#D8A24A"), (250, 10, 110, 50, "trays + stage"), (366, 6, 60, 60, "gauge", "#D8A24A", "#3A3F46", True),
        (146, 186, 140, 12, "prompt band", "#D8A24A", "#3A3F46", False, True), (146, 214, 140, 22, "hotbar, 8 px from edge"), (8, 206, 84, 30, "carry / power"),
        (336, 214, 88, 22, "craft queue", "#8E9199", "#3A3F46", False, True), (90, 110, 60, 20, "FULL decal", "#FFD98A", "#3A3F46")],
        [("copy", "4 corners, middle stays clear"), ("change", "next: faded icon in empty slots"), ("change", "next: Alt hold = world labels"),
         ("change", "next: carry auto-hides"), ("change", "next: Q-held mini dial in fights"), ("drop", "odds, waves, kill feed: never")])
    body = ('<div style="padding:30px 34px">'
            '<div style="font:700 36px Bahnschrift;color:#E6DDC8">HUD research: what we take from Factorio, Helldivers 2 and the PS2 era</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 22px">Layout sketches only (wireframes of where things sit, not any game\'s art). Full tables in the report.</div>'
            f'<div style="display:flex;gap:30px">{fac}{hd}{ps2}{ours}</div></div>')
    render("HUD research sheet", page(body, h=620), h=620)

if __name__ == "__main__":
    sheet()
