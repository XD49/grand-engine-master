from mock import *
from scene import P

def panel(k, noise, enemies, extra):
    sv = scene(full_tray=False, ghost=False, smoke_side="right", smoke_k=k, enemies=enemies)
    hud = engine_cluster(1340, 24, noise_k=noise, time="1:10")
    slots = [slot(1, "belt", 30, sel=True), slot(2, "ins", 8), slot(3, "chest", 2), slot(4, "drill", 3)] + [slot(i, locked=True) for i in (5, 6, 7, 8, 9, 0)]
    hud += '<div class="abs" style="left:0;top:956px;width:1920px;display:flex;justify-content:center;gap:8px">' + "".join(slots) + '</div>'
    hud += extra
    return (f'<div style="position:relative;width:614px;height:345px;overflow:hidden;border:2px solid #8E919966">'
            f'<div style="position:absolute;left:0;top:0;width:1920px;height:1080px;transform:scale(.3198);transform-origin:0 0">{sv}{hud}</div></div>')

def blowby():
    ring = '<div class="abs" style="left:1678px;top:14px;width:204px;height:204px;border-radius:50%;box-shadow:0 0 0 6px #A9988A,0 0 40px 10px #A9988A"></div>'
    p1 = panel(.18, 1.0, False, ring)
    edge = '<div class="abs" style="left:0;top:0;width:1920px;height:1080px;box-shadow:inset -120px 0 120px -40px #A9988Aaa"></div>'
    prompt = '<div class="abs" style="left:0;top:880px;width:1920px;text-align:center"><span class="key" style="font-size:30px;line-height:40px;min-width:46px">H</span><span class="L2" style="font-size:34px">Take up arms</span></div>'
    p2 = panel(.55, 1.0, False, edge + prompt)
    marks = ""
    from scene import ENEMIES
    for (ex, ey) in ENEMIES:
        x, y = P(ex, ey, 0)
        marks += f'<div class="abs" style="left:{x-13:.0f}px;top:{y-70:.0f}px;width:26px;height:26px;transform:rotate(45deg);background:#E8553C;border:3px solid #111"></div>'
    edge3 = '<div class="abs" style="left:0;top:0;width:1920px;height:1080px;box-shadow:inset -160px 0 140px -40px #C8402Caa"></div>'
    p3 = panel(.7, 1.0, True, edge3 + marks)
    cap = lambda t, s: f'<div style="width:614px"><div style="font:700 24px Bahnschrift;color:#D8A24A;margin:14px 0 6px">{t}</div><div style="font:400 19px Bahnschrift;color:#D9D3C4;line-height:1.35">{s}</div></div>'
    body = ('<div style="padding:30px 32px">'
            '<div style="font:700 34px Bahnschrift;color:#E6DDC8">The Blow-by warning: three beats, no text</div>'
            '<div style="font:400 20px Bahnschrift;color:#C9CBD1;margin:8px 0 22px">A smoke bank builds at one edge of the map. The screen edge on that side fills with smoke, the way the world does. Locked rule: no wave text, no banner.</div>'
            f'<div style="display:flex;gap:24px">{p1}{p2}{p3}</div>'
            '<div style="display:flex;gap:24px">'
            + cap("1. Far (about 40 s out)", "The Noise ring on the engine gauge is full and glows. A thin smoke haze starts on the side the bank comes from. Sound: a low wind (Sound owns it). The player can keep building.")
            + cap("2. Near (about 15 s)", "The haze thickens on that edge and the compass appears if you are in fight mode. One prompt: H, take up arms. Still no words about waves.")
            + cap("3. Here", "Raiders step out of the smoke near the court. Red diamonds over them, and red on the screen edge that side. Factory HUD fades when you press H (0.25 s).")
            + '</div></div>')
    render("Blow-by warning beats", page(body, h=620), h=620)

if __name__ == "__main__":
    blowby()
