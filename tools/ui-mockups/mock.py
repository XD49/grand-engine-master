import math, sys, subprocess, os
from scene import scene

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "reports", "board", "img"))

def arc(cx, cy, r, a0, a1):
    # angles in degrees, 0 = up, clockwise
    def pt(a):
        t = math.radians(a)
        return cx + r * math.sin(t), cy - r * math.cos(t)
    x0, y0 = pt(a0); x1, y1 = pt(a1)
    large = 1 if (a1 - a0) % 360 > 180 else 0
    return f"M{x0:.1f},{y0:.1f} A{r},{r} 0 {large} 1 {x1:.1f},{y1:.1f}"

ICONS = {
 "belt": '<path d="M8 30 L36 30 M12 22 l8 8 -8 8 M24 22 l8 8 -8 8" stroke="#E6DDC8" stroke-width="4" fill="none"/>',
 "ins": '<path d="M10 40 h24 M22 40 V22 L34 12" stroke="#D8A24A" stroke-width="5" fill="none"/><circle cx="34" cy="12" r="4" fill="#E6DDC8"/>',
 "chest": '<rect x="9" y="16" width="26" height="22" fill="#A39784" stroke="#E6DDC8" stroke-width="2"/><path d="M9 24 h26" stroke="#E6DDC8" stroke-width="2"/>',
 "drill": '<rect x="10" y="10" width="24" height="16" fill="#8E9199"/><path d="M16 26 L22 40 L28 26 Z" fill="#E6DDC8"/>',
 "wall": '<path d="M8 16 h28 v20 h-28 z M8 26 h28 M18 16 v10 M26 26 v10" stroke="#E6DDC8" stroke-width="3" fill="#6B6E78"/>',
 "lab": '<circle cx="22" cy="24" r="11" fill="none" stroke="#73B3FF" stroke-width="4"/><circle cx="22" cy="24" r="3" fill="#E6DDC8"/>',
}

def slot(n, icon=None, count="", sel=False, locked=False, glow=False):
    bd = "#D8A24A" if sel else "#8E919966"
    bg = "#2A2D33ee" if not locked else "#24262Bcc"
    sh = "box-shadow:0 0 18px #FFD98A,inset 0 0 12px #FFD98A88;" if glow else ""
    inner = f'<svg width="44" height="48" style="position:absolute;left:12px;top:8px">{ICONS[icon]}</svg>' if icon else ""
    cnt = f'<div style="position:absolute;right:6px;bottom:2px;font:700 18px Bahnschrift;color:#E6DDC8;text-shadow:0 1px 2px #000">{count}</div>' if count != "" else ""
    return (f'<div style="position:relative;width:68px;height:68px;border:{3 if sel else 2}px solid {bd};border-radius:6px;background:{bg};{sh}'
            f'{"transform:translateY(-6px);" if sel else ""}">'
            f'<div style="position:absolute;left:5px;top:1px;font:600 13px Bahnschrift;color:#8E9199">{n}</div>{inner}{cnt}</div>')

def page(body, h=1330, css="hud.css"):
    return f'<!doctype html><html><head><meta charset="utf-8"><link rel="stylesheet" href="{css}"></head><body style="height:{h}px">{body}</body></html>'

def render(name, html, w=1920, h=1330):
    p = os.path.join(HERE, name + ".html")
    open(p, "w", encoding="utf-8").write(html)
    out = os.path.join(OUT, f"UI Designer - {name}.png")
    exe = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
    if os.path.exists(out):
        os.remove(out)
    import time
    for _ in range(3):  # headless Edge can return before the PNG is on disk: wait for it, then retry
        subprocess.run([exe, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1",
                        f"--window-size={w},{h}", f"--screenshot={out}", "file:///" + p.replace("\\", "/")],
                       stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=60)
        for _ in range(40):
            if os.path.exists(out):
                break
            time.sleep(0.25)
        if os.path.exists(out):
            time.sleep(0.5)  # let the write finish
            break
    print("wrote", out, os.path.exists(out))

def engine_cluster(x, y, fuel_k=0.62, time="0:42", sub="until cold", noise_k=0.35, trays=((2, 12), (14, 24), (40, 40)), stage=(1240, 2000), compact=False, heat=False):
    cx, cy, r = 92, 92, 70
    ring = arc(cx, cy, r, -135, -135 + 270 * fuel_k)
    col = "#FF7A26" if heat else "#D8A24A"
    noise = arc(cx, cy, r + 13, -135, -135 + 270 * noise_k)
    g = (f'<svg width="184" height="184" style="position:absolute;left:0;top:0">'
         f'<circle cx="{cx}" cy="{cy}" r="{r+20}" fill="#2E3238e6" stroke="#8E919955" stroke-width="2"/>'
         f'<path d="{arc(cx, cy, r, -135, 135)}" stroke="#4C4F57" stroke-width="12" fill="none"/>'
         f'<path d="{ring}" stroke="{col}" stroke-width="12" fill="none" stroke-linecap="butt"/>'
         f'<path d="{arc(cx, cy, r+13, -135, 135)}" stroke="#4C4F5788" stroke-width="5" fill="none" stroke-dasharray="6 4"/>'
         f'<path d="{noise}" stroke="#A9988A" stroke-width="5" fill="none" stroke-dasharray="6 4"/>'
         + "".join(f'<circle cx="{cx + (r-20)*math.sin(math.radians(a)):.0f}" cy="{cy - (r-20)*math.cos(math.radians(a)):.0f}" r="2.5" fill="#A39784"/>' for a in range(-135, 136, 27))
         + f'</svg><div style="position:absolute;left:0;top:62px;width:184px;text-align:center" class="L2">{time}</div>'
         f'<div style="position:absolute;left:0;top:104px;width:184px;text-align:center;font-size:16px;color:#E6DDC8aa">{sub}</div>')
    names = ["fuel", "ore", "bars"]
    cols = ["#26262B", "#8A9098", "#E0B070"]
    tr = ""
    for i, (a, b) in enumerate(trays):
        k = a / b
        warn = (i == 2 and k >= 1) or (i == 0 and k < .25)
        bc = "#D8A24A" if warn and i == 2 else "#9CC8F0" if warn else "#8E919988"
        tr += (f'<div style="display:flex;align-items:center;gap:10px;margin-bottom:9px">'
               f'<div style="width:20px;height:20px;background:{cols[i]};border:2px solid #E6DDC8aa;transform:rotate(45deg)"></div>'
               f'<div style="width:58px;font-size:18px;color:#E6DDC8cc">{names[i]}</div>'
               f'<div style="width:150px;height:12px;background:#1E2024;border:1px solid {bc}"><div style="width:{min(k,1)*100:.0f}%;height:100%;background:{bc if warn else "#B9B3A6"}"></div></div>'
               f'<div style="width:70px;text-align:right;font:700 20px Bahnschrift;color:{"#FFD98A" if warn and i==2 else "#E6DDC8"}">{"FULL" if i==2 and k>=1 else f"{a}/{b}"}</div></div>')
    st = (f'<div style="margin-top:6px" class="lab">Wake the next stage</div>'
          f'<div style="display:flex;align-items:baseline;gap:8px"><span class="L2" style="font-size:30px">{stage[0]:,}</span><span style="font-size:18px;color:#E6DDC8aa">/ {stage[1]:,} bars</span></div>'
          f'<div style="width:310px;height:10px;background:#1E2024;border:1px solid #D8A24A88"><div style="width:{stage[0]/stage[1]*100:.0f}%;height:100%;background:#D8A24A"></div></div>')
    return (f'<div class="abs" style="left:{x}px;top:{y}px;width:540px;height:190px">'
            f'<div class="abs" style="left:348px;top:0;width:184px;height:184px">{g}</div>'
            f'<div class="abs plate" style="left:0;top:14px;width:338px;padding:12px 14px">{tr}{st}</div></div>')
