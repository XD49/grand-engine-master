# Iso build-mode scene for the UI Designer mockups (flat grey-box look, Style Guide palette).
import math, random

TW, TH, TZ = 64, 32, 30
ENEMIES = [(18, -4), (19, -1), (17, -7), (20, -5), (21, -2), (16, -2)]

def P(x, y, z=0, ox=960, oy=560, c=(6, 2)):
    return (ox + (x - y - c[0]) * TW / 2, oy + (x + y - c[1]) * TH / 2 - z * TZ)

def poly(pts, fill, stroke=None, sw=1, op=1.0, extra=""):
    s = " ".join(f"{a:.1f},{b:.1f}" for a, b in pts)
    st = f' stroke="{stroke}" stroke-width="{sw}"' if stroke else ""
    return f'<polygon points="{s}" fill="{fill}"{st} opacity="{op}" {extra}/>'

def box(x0, x1, y0, y1, z0, z1, top, sx, sy, stroke="#00000040"):
    o = []
    o.append(poly([P(x1, y0, z0), P(x1, y1, z0), P(x1, y1, z1), P(x1, y0, z1)], sx, stroke))
    o.append(poly([P(x0, y1, z0), P(x1, y1, z0), P(x1, y1, z1), P(x0, y1, z1)], sy, stroke))
    o.append(poly([P(x0, y0, z1), P(x1, y0, z1), P(x1, y1, z1), P(x0, y1, z1)], top, stroke))
    return "".join(o)

def quad(x0, x1, y0, y1, z, fill, stroke=None, op=1.0):
    return poly([P(x0, y0, z), P(x1, y0, z), P(x1, y1, z), P(x0, y1, z)], fill, stroke, 1, op)

def scene(full_tray=True, ghost=True, burn=False, smoke_side=None, smoke_k=0.0, enemies=False):
    random.seed(4)
    o = ['<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080" viewBox="0 0 1920 1080">',
         '<defs><radialGradient id="glow" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#FFD98A" stop-opacity=".9"/>'
         '<stop offset=".4" stop-color="#FF7A26" stop-opacity=".5"/><stop offset="1" stop-color="#FF7A26" stop-opacity="0"/></radialGradient>'
         '<linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#48556E"/><stop offset="1" stop-color="#6A6670"/></linearGradient></defs>',
         '<rect width="1920" height="1080" fill="#58534E"/>']
    # ground grid
    for gx in range(-30, 40):
        for gy in range(-34, 34):
            if (gx + gy) % 2 == 0:
                o.append(quad(gx, gx + 1, gy, gy + 1, 0, "#5D5852"))
    # ore patches, flush with the ground
    def patch(cx, cy, r, col, col2):
        for i in range(70):
            a = random.random() * 6.283; d = r * math.sqrt(random.random())
            x, y = cx + math.cos(a) * d, cy + math.sin(a) * d
            o.append(quad(x, x + .45, y, y + .45, 0, random.choice([col, col2])))
    patch(15, -13, 3.2, "#8A9098", "#6F757D")   # iron
    patch(14, 9, 2.8, "#3E3E44", "#4A4A50")     # coal
    # engine steps (the court side of one face), face at x = 0
    o.append(box(-40, -14, -30, 30, 0, 9, "#7A7D86", "#6B6E78", "#5A5D66"))
    o.append(box(-14, -6, -30, 30, 0, 5.5, "#858892", "#6B6E78", "#5A5D66"))
    o.append(box(-6, 0, -30, 30, 0, 2.6, "#8E9199", "#6B6E78", "#5A5D66"))
    # firing-order marks along the step-1 face
    for yy in range(-28, 30, 4):
        for k, dz in enumerate([0.8, 1.4]):
            a = P(0, yy + 0.5, dz)
            o.append(f'<circle cx="{a[0]:.0f}" cy="{a[1]:.0f}" r="3" fill="#A39784" opacity=".7"/>')
    # intake mouths (dark carved) above each basin
    for y0 in (-12, 5):
        o.append(poly([P(0, y0, .3), P(0, y0 + 2, .3), P(0, y0 + 2, 1.6), P(0, y0, 1.6)], "#2F2A27"))
        c = P(0, y0 + 1, 1.0)
        o.append(f'<ellipse cx="{c[0]:.0f}" cy="{c[1]:.0f}" rx="40" ry="26" fill="url(#glow)" opacity="{.95 if burn else .45}"/>')
    # bay over the output: dark opening with the casting wheel glow
    o.append(poly([P(0, -1.5, .9), P(0, 1.5, .9), P(0, 1.5, 2.4), P(0, -1.5, 2.4)], "#2A2624"))
    c = P(0, 0, 1.6)
    o.append(f'<ellipse cx="{c[0]:.0f}" cy="{c[1]:.0f}" rx="70" ry="44" fill="url(#glow)" opacity="{1 if burn else .55}"/>')
    # the Pulpit: platform on top of step 1 (with rail and a brass dial)
    o.append(box(-3, 0.6, -1.6, 1.6, 2.6, 2.9, "#A39784", "#7E7466", "#6E6558"))
    for yy in (-1.6, 1.6):
        o.append(poly([P(0.6, yy, 2.9), P(0.6, yy, 3.6)], "none", "#D8A24A", 3))
    o.append(poly([P(0.6, -1.6, 3.6), P(0.6, 1.6, 3.6)], "none", "#D8A24A", 3))
    d = P(-0.6, 0, 3.6)
    o.append(f'<circle cx="{d[0]:.0f}" cy="{d[1]:.0f}" r="14" fill="#E6DDC8" stroke="#D8A24A" stroke-width="4"/>')
    o.append(f'<line x1="{d[0]:.0f}" y1="{d[1]:.0f}" x2="{d[0]+9:.0f}" y2="{d[1]-8:.0f}" stroke="#B0301E" stroke-width="3"/>')
    # stair at y -8..-7
    for i in range(5, -1, -1):
        z = 2.6 * (6 - i) / 6
        o.append(box(0, 0.5 + i * .5, -8, -7, 0, z, "#8E9199", "#6B6E78", "#5A5D66"))
    # intake basins (sunk): ore at y -12..-10, fuel at y 5..7, x 0..2
    def basin(y0, col, n):
        o.append(quad(0, 2, y0, y0 + 2, 0, "#3A3531", "#8E9199"))
        o.append(quad(.2, 1.8, y0 + .2, y0 + 1.8, 0, "#2C2825"))
        for i in range(n):
            x = .3 + random.random() * 1.3; y = y0 + .3 + random.random() * 1.3
            o.append(quad(x, x + .3, y, y + .3, 0.02, col))
    basin(-12, "#8A9098", 16)
    basin(5, "#26262B", 5)
    # output tray (raised brass plate) 2x3 under the Pulpit
    o.append(box(0, 2, -1.5, 1.5, 0, .55, "#C79A4E", "#9C7A40", "#86693A"))
    nb = 26 if full_tray else 9
    k = 0
    for i in range(6):
        for j in range(5):
            if k >= nb: break
            x = .15 + i * .3; y = -1.35 + j * .55
            o.append(box(x, x + .24, y, y + .45, .55, .7 + (.12 if k > 20 else 0), "#E0B070", "#B88B48", "#A07A3E"))
            k += 1
    # belts: ore patch -> inserter -> ore basin
    for xx in range(3, 13):
        o.append(quad(xx, xx + 1, -11.5, -10.5, 0.02, "#45474D", "#30323A"))
        a, b = P(xx + .7, -11, .03), P(xx + .3, -11, .03)
        o.append(f'<path d="M{b[0]:.0f},{b[1]-6:.0f} L{a[0]:.0f},{a[1]:.0f} L{b[0]:.0f},{b[1]+6:.0f}" stroke="#A39784" stroke-width="2" fill="none" opacity=".6"/>')
        if xx % 2: o.append(box(xx + .3, xx + .6, -11.2, -10.9, .03, .25, "#8A9098", "#6F757D", "#5F656D"))
    o.append(box(2, 3, -11.5, -10.5, 0, .5, "#D8A24A", "#A27A38", "#8A6A30"))  # inserter base
    # drills on the iron patch
    for (dx, dy) in [(13, -12.5), (15.5, -15)]:
        o.append(box(dx, dx + 2, dy, dy + 2, 0, 1.3, "#8E9199", "#6B6E78", "#5A5D66"))
        o.append(box(dx + .7, dx + 1.3, dy + .7, dy + 1.3, 1.3, 2.0, "#A39784", "#7E7466", "#6E6558"))
    # ghost belt being placed (from coal patch toward the fuel basin)
    if ghost:
        for xx in range(4, 12):
            o.append(quad(xx, xx + 1, 5.5, 6.5, 0.03, "#7FD3FF", "#BFEFFF", .35))
        o.append(quad(11, 12, 5.5, 6.5, 0.03, "#7FD3FF", "#FFFFFF", .6))
    # player
    p = P(7, -3, 0)
    o.append(f'<ellipse cx="{p[0]:.0f}" cy="{p[1]:.0f}" rx="16" ry="8" fill="#00000055"/>')
    o.append(f'<rect x="{p[0]-9:.0f}" y="{p[1]-46:.0f}" width="18" height="44" rx="8" fill="#D8A24A"/>')
    o.append(f'<circle cx="{p[0]:.0f}" cy="{p[1]-52:.0f}" r="8" fill="#E6DDC8"/>')
    if enemies:
        for (ex, ey) in ENEMIES:
            q = P(ex, ey, 0)
            o.append(f'<ellipse cx="{q[0]:.0f}" cy="{q[1]-10:.0f}" rx="16" ry="11" fill="#6A2E28"/>')
            o.append(f'<circle cx="{q[0]+6:.0f}" cy="{q[1]-14:.0f}" r="2.5" fill="#F2F0E6"/>')
    # Blow-by: smoke bank creeping in from one screen edge (no text)
    if smoke_side and smoke_k > 0:
        w = int(260 + 520 * smoke_k)
        o.append('<defs><linearGradient id="smk" x1="1" y1="0" x2="0" y2="0">'
                 f'<stop offset="0" stop-color="#7C6E62" stop-opacity="{.55+.35*smoke_k:.2f}"/>'
                 '<stop offset="1" stop-color="#7C6E62" stop-opacity="0"/></linearGradient>'
                 '<filter id="blur"><feGaussianBlur stdDeviation="28"/></filter></defs>')
        o.append(f'<rect x="{1920-w}" y="0" width="{w}" height="1080" fill="url(#smk)"/>')
        random.seed(9)
        for i in range(int(10 + 18 * smoke_k)):
            cx = 1920 - random.random() * w * .8; cy = random.random() * 1080
            o.append(f'<circle cx="{cx:.0f}" cy="{cy:.0f}" r="{60+random.random()*90:.0f}" fill="#8A7C70" opacity="{.18+.22*smoke_k:.2f}" filter="url(#blur)"/>')
    o.append('</svg>')
    return "".join(o)

if __name__ == "__main__":
    open("scene_test.svg", "w").write(scene())
