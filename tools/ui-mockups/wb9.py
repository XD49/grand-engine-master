import mock
from mock import *

# World Book chapter 9 (on-screen voice) pictures. Uses the approved fonts from fonts/ (OFL).
mock.OUT = os.path.normpath(os.path.join(HERE, "..", "..", "reports", "world-book", "img"))
os.makedirs(mock.OUT, exist_ok=True)

FONTS = """<style>
@font-face{font-family:BC;src:url('../../fonts/BarlowCondensed/BarlowCondensed-Regular.ttf');font-weight:400}
@font-face{font-family:BC;src:url('../../fonts/BarlowCondensed/BarlowCondensed-SemiBold.ttf');font-weight:600}
@font-face{font-family:BC;src:url('../../fonts/BarlowCondensed/BarlowCondensed-Bold.ttf');font-weight:700}
@font-face{font-family:BSD;src:url('../../fonts/BigShouldersDisplay/BigShouldersDisplay[wght].ttf');font-weight:100 900}
body{font-family:BC,Bahnschrift,sans-serif}
.h1{font:700 40px BC;color:#E6DDC8}.sub{font:400 21px BC;color:#C9CBD1;margin-top:4px}
.h2{font:700 27px BC;color:#D8A24A;letter-spacing:.5px;margin:0 0 10px}
.note{font:400 18px BC;color:#D9D3C4;line-height:1.35}
.plateH{background:#3A3F46e6;border:2px solid #8E919955;border-radius:6px}
.cap{display:inline-block;padding:0 8px;margin-right:10px;border:2px solid #D8A24A;border-radius:5px;background:#2A2723cc;color:#FFD98A;font:700 22px BC;line-height:28px}
</style>"""

BR, BONE, ST, HI, LO, WH, EM, BL, COLD = "#D8A24A", "#E6DDC8", "#6B6E78", "#8E9199", "#4C4F57", "#FFD98A", "#FF7A26", "#73B3FF", "#9CC8F0"
S = f'stroke="{BR}" stroke-width="4" fill="none" stroke-linecap="round" stroke-linejoin="round"'

# Ancient marks (GM Lexicon glyphs, drawn in the lever box line style)
GLYPH = {
 "Turn-Eye (rev dial)": f'<path d="M10 46 A22 22 0 0 1 54 46" {S}/>' + "".join(
     f'<path d="M{32+22*math.cos(math.radians(a)):.1f} {46-22*math.sin(math.radians(a)):.1f} L{32+16*math.cos(math.radians(a)):.1f} {46-16*math.sin(math.radians(a)):.1f}" {S}/>' for a in range(180, -1, -30))
     + f'<path d="M32 46 L44 30" {S}/><circle cx="32" cy="46" r="3" fill="{BR}"/>',
 "the Verse (1-3-4-2)": "".join(f'<circle cx="{14+12*i}" cy="{52-9*k}" r="3.5" fill="{BR}"/>' for i, n in enumerate([1, 3, 4, 2]) for k in range(n)),
 "Offering Tally": f'<circle cx="32" cy="32" r="22" {S}/><path d="M32 18 V46 M18 32 H46" {S} stroke-width="6"/>',
 "the Reckoner (ratio)": f'<circle cx="24" cy="38" r="12" {S}/><circle cx="42" cy="22" r="9" {S}/><circle cx="24" cy="38" r="3" fill="{BR}"/><circle cx="42" cy="22" r="2.5" fill="{BR}"/>',
 "Thirst Glass (fuel)": f'<circle cx="32" cy="14" r="5" fill="{BR}"/><path d="M10 30 H22 L32 50 L42 30 H54" {S}/>',
 "the Throw (four-stroke)": f'<rect x="12" y="12" width="40" height="40" rx="2" {S}/><path d="M32 12 V52 M12 32 H52" {S}/><rect x="34" y="34" width="16" height="16" fill="{BR}"/>',
}

def gsvg(body, size=64, col=BR):
    return f'<svg width="{size}" height="{size}" viewBox="0 0 64 64">{body.replace(BR, col)}</svg>'

def stencil(word, w=None):
    return (f'<div style="display:inline-block;position:relative;padding:8px 18px;background:{LO};border:2px solid {HI}88;border-radius:3px;{"width:%dpx;" % w if w else ""}">'
            f'<div style="position:absolute;left:5px;top:5px;width:5px;height:5px;border-radius:3px;background:{HI}"></div>'
            f'<div style="position:absolute;right:5px;top:5px;width:5px;height:5px;border-radius:3px;background:{HI}"></div>'
            f'<span style="font:600 24px BC;letter-spacing:4px;color:{BONE}">{word}</span></div>')

def sheet_voice():
    anc = "".join(f'<div style="text-align:center;width:150px"><div style="width:96px;height:96px;margin:0 auto;background:#2C2A26;border:2px solid {BR}66;border-radius:8px;display:flex;align-items:center;justify-content:center">{gsvg(b, 76)}</div>'
                  f'<div style="font:600 16px BC;color:{BONE};margin-top:6px">{n}</div></div>' for n, b in GLYPH.items())
    mst = "".join(f'<div style="margin:0 14px 14px 0;display:inline-block">{stencil(w)}</div>' for w in ["FUEL", "ORE", "BARS", "TRAY 2", "SHELF"])
    ladder = [
        ("L0 moment", f'<span style="font:900 96px BSD;letter-spacing:3px;color:{WH};text-shadow:0 4px 0 #7A2E0E,0 0 24px {EM}">SEAL CRACKS</span>', "Big Shoulders Display Black. CAPS, at most 2 words, 0.9 s. Only for things that happen to the world."),
        ("L1 objective", f'<span style="color:{BR};font-size:22px;margin-right:12px">&#9670;</span><span style="font:600 32px BC;color:{BONE}">Get to the east seal</span>', "Barlow 600. Sentence case. An order the Master gives himself: verb first."),
        ("L2 number", f'<span style="font:700 42px BC;color:{BONE};font-variant-numeric:tabular-nums">0:42</span><span style="font:400 20px BC;color:#E6DDC8cc;margin-left:10px">until cold</span>', "Barlow 700, fixed-width digits. A number always says what it counts."),
        ("L2b prompt", f'<span class="cap">Hold E</span><span style="font:600 28px BC;color:{BONE}">Pry open the east seal</span>', "Key cap + verb + thing. One prompt at a time, in the fixed band."),
        ("L3 label", f'<span style="font:600 17px BC;letter-spacing:3px;color:#E6DDC8aa">RESEARCHING</span> <span style="font:600 20px BC;color:{BONE}">Inserters</span> <span style="font:700 20px BC;color:{BONE}">62%</span>', "Barlow 600. Caps labels are stencils on steel; names keep their case."),
        ("L4 hint", f'<span style="font:400 21px BC;color:#C9CBD1">Glowplugs hunt you. When a head glows, dash aside.</span>', "Barlow 400. Two plain sentences at most, shown only after trouble."),
    ]
    rows = "".join(f'<div style="display:flex;align-items:center;gap:24px;padding:10px 0;border-bottom:1px solid #8E919933">'
                   f'<div style="width:130px;font:700 18px BC;color:{BR}">{lv}</div><div style="width:900px">{demo}</div><div class="note" style="width:620px">{why}</div></div>' for lv, demo, why in ladder)
    never = ["wave 2/3", "lull", "jackpot", "spin", "odds 1 in 300 (live)", "payout", "score", "cards", "RAID! 10 Siphons", "!!!"]
    chips = "".join(f'<span style="display:inline-block;margin:0 10px 10px 0;padding:4px 12px;border:2px solid {HI}66;border-radius:14px;font:600 19px BC;color:#C9CBD1;text-decoration:line-through">{w}</span>' for w in never)
    body = (f'{FONTS}<div style="padding:30px 44px">'
            '<div class="h1">Chapter 9: two hands write on this world</div>'
            '<div class="sub">The Ancients marked in timing script and never wrote letters (Locked: lever box glyphs v04). The Master labels in plain stencilled words on bolted steel. The HUD is the Master\'s hand; its dials copy the Ancients\' instruments.</div>'
            '<div style="display:flex;gap:60px;margin-top:26px">'
            f'<div style="width:960px"><div class="h2">The Ancients\' hand: brass, circles, ticks and dots. No letters.</div><div style="display:flex;gap:4px">{anc}</div>'
            '<div class="note" style="margin-top:10px">Where: the Grand Engine, the lever box, ruins, carvings. On screen only as dial ticks, the 1-3-4-2 row and codex marks.</div></div>'
            f'<div style="width:760px"><div class="h2">The Master\'s hand: bolted steel, stencilled plain words.</div><div>{mst}</div>'
            '<div class="note" style="margin-top:4px">Where: everything the player builds, the HUD plates, Alt labels, world labels he would paint himself. Never script, never brass glyphs.</div></div></div>'
            '<div class="h2" style="margin-top:30px">The voice ladder: what you read first, second, third (fonts approved 2026-12-02)</div>'
            f'{rows}'
            '<div class="h2" style="margin-top:26px">Never on screen</div>'
            f'<div>{chips}</div></div>')
    render("Ch9 - Two hands and the voice ladder", page(body, h=960), h=960)

def gauge(ticks=False, rim=HI, brass=False):
    cx = cy = 100; r = 74
    g = f'<svg width="200" height="200"><circle cx="{cx}" cy="{cy}" r="{r+18}" fill="#3A3F46e6" stroke="{BR if brass else rim}{"" if brass else "77"}" stroke-width="{4 if brass else 2}"/>'
    g += f'<path d="{arc(cx, cy, r, -135, 135)}" stroke="{LO}" stroke-width="12" fill="none"/><path d="{arc(cx, cy, r, -135, 30)}" stroke="{BR}" stroke-width="12" fill="none"/>'
    if ticks:
        g += "".join(f'<line x1="{cx + (r+10)*math.sin(math.radians(a)):.1f}" y1="{cy - (r+10)*math.cos(math.radians(a)):.1f}" x2="{cx + (r+16)*math.sin(math.radians(a)):.1f}" y2="{cy - (r+16)*math.cos(math.radians(a)):.1f}" stroke="{BR}" stroke-width="{3 if a % 90 == 0 else 2}"/>' for a in range(0, 360, 22) if True)
    g += f'</svg><div style="position:absolute;left:0;top:70px;width:200px;text-align:center;font:700 40px BC;color:{BONE}">0:42</div><div style="position:absolute;left:0;top:118px;width:200px;text-align:center;font:400 17px BC;color:#E6DDC8cc">until cold</div>'
    return f'<div style="position:relative;width:200px;height:200px">{g}</div>'

def trayplate(style):
    rows = [("fuel", "FUEL", "Thirst Glass (fuel)", 0.62, BR, "14 / 24"), ("ore", "ORE", "the Reckoner (ratio)", 0.4, BR, "10 / 24"), ("bars", "BARS", "Offering Tally", None, BR, "38")]
    out = ""
    for low, caps, gl, k, col, val in rows:
        if style == "plain":
            lab = f'<span style="font:500 19px BC;color:#E6DDC8cc;width:70px;display:inline-block">{low}</span>'
        elif style == "stencil":
            lab = f'<span style="font:600 16px BC;letter-spacing:3px;color:#E6DDC8aa;width:70px;display:inline-block">{caps}</span>'
        else:
            lab = f'<span style="width:70px;display:inline-block;vertical-align:middle">{gsvg(GLYPH[gl if low != "ore" else "the Throw (four-stroke)"], 30)}</span>'
        bar = (f'<span style="display:inline-block;width:140px;height:12px;background:{LO};vertical-align:middle;margin-right:12px"><span style="display:block;height:12px;width:{int(140*k)}px;background:{col}"></span></span>'
               if k is not None else '<span style="display:inline-block;width:152px"></span>')
        out += f'<div style="padding:5px 0">{lab}{bar}<span style="font:700 21px BC;color:{BONE}">{val}</span></div>'
    if style == "brass":
        frame = f'border:3px solid {BR};border-radius:2px;background:#3A3F46e6;box-shadow:inset 0 0 0 4px #2C2A26,inset 0 0 0 6px {BR}66'
    else:
        frame = f'border:2px solid {HI}55;border-radius:6px;background:#3A3F46e6'
    rivets = "".join(f'<div style="position:absolute;{v}:6px;{h}:6px;width:6px;height:6px;border-radius:3px;background:{HI}"></div>' for v in ("top",) for h in ("left", "right")) if style == "stencil" else ""
    return f'<div style="position:relative;width:330px;padding:12px 16px;{frame}">{rivets}{out}</div>'

def panel(style, label, rec, note):
    obj = {"plain": f'<span style="color:{BR};margin-right:10px">&#9670;</span>Wake the next stage',
           "stencil": f'<span style="margin-right:10px;vertical-align:-6px">{gsvg(GLYPH["the Throw (four-stroke)"], 26)}</span>Wake the next stage',
           "brass": f'<span style="margin-right:10px;vertical-align:-6px">{gsvg(GLYPH["the Verse (1-3-4-2)"], 30)}</span>Wake the next stage'}[style]
    return (f'<div style="width:580px"><div class="h2">{label}{" <span style=&quot;color:#FFD98A&quot;>(my pick)</span>" if rec else ""}</div>'
            '<div style="position:relative;width:580px;height:470px;border-radius:8px;overflow:hidden;background:linear-gradient(#6F6A5E,#5E5A50 60%,#4E4B44);box-shadow:inset 0 0 0 2px #8E919944">'
            f'<div style="position:absolute;left:22px;top:20px;font:600 27px BC;color:{BONE};text-shadow:0 2px 3px #000c">{obj}</div>'
            f'<div style="position:absolute;left:18px;top:96px">{trayplate(style)}</div>'
            f'<div style="position:absolute;right:16px;top:84px">{gauge(ticks=(style != "plain"), brass=(style == "brass"))}</div>'
            f'<div style="position:absolute;left:0;right:0;bottom:30px;text-align:center"><span class="cap">E</span><span style="font:600 26px BC;color:{BONE};text-shadow:0 1px 3px #000">Pour 18 ore into the tray</span></div></div>'
            f'<div class="note" style="margin-top:10px">{note}</div></div>')

def sheet_skins():
    body = (f'{FONTS}<div style="padding:30px 44px">'
            '<div class="h1">Chapter 9, PROPOSED: how the HUD belongs to the world</div>'
            '<div class="sub">Layout, sizes, colours and the hotbar stay as locked (HUD v1 A, flat steel slots). Only the hand on the plates changes. Shown: the objective, the tray plate, the engine gauge, the prompt.</div>'
            '<div style="display:flex;gap:40px;margin-top:24px">'
            + panel("plain", "H1. Plain steel (as built today)", False, "Quietest. Nothing on screen says this world; it could be any factory game.")
            + panel("stencil", "H2. The Master's stencils", True, "Caps stencil labels and two rivets on the big plates (never the hotbar). The gauge gets the Ancients' 16-tick ring, because a dial is their instrument copied. The objective mark becomes the four-stroke glyph. Same read speed as H1.")
            + panel("brass", "H3. Ancient brass", False, "Brass frames and glyphs in place of words. Strong mood, but it mixes the two hands (chapter 1, truth 3) and new players must learn the glyphs before they can read the tray rows.")
            + '</div></div>')
    render("Ch9 - HUD hand options", page(body, h=760), h=760)

if __name__ == "__main__":
    sheet_voice()
    sheet_skins()
    for n in ("Ch9 - Two hands and the voice ladder", "Ch9 - HUD hand options"):
        p = os.path.join(HERE, n + ".html")
        if os.path.exists(p):
            os.remove(p)
