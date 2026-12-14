"""LAND-RULES-2 (Level Designer, 2026-12-15).

Part A: the list of what a winter burned taiga river valley holds (table + icons).
Part B: 7 sub-biomes and their rules.
Part C: a 1 km top-down map, one seed + a small second seed, sub-biomes following the land.

Sketch generator only (numpy + rules), not the game's code.
Out: reports/design/land-rules/land_rules_v02.html + PNGs.
Run: python tools/level/ld_land_rules_v02.py
"""
import base64, io, math, os, subprocess
import numpy as np
from PIL import Image

import ld_land_rules_v01 as v1
from ld_land_rules_v01 import text, esc, Labels, contour_paths, INK, MID, FAINT, PAPER, FIRE, FIRE_D, WATER, WATER_D, FONT
from ld_land_rules_v02_data import SUBS, ROWS, RULES, BEAT_NOTE

OUT = v1.OUT
CHROME = v1.CHROME
DARK = "#3f474d"
ICE = "#dde7ee"

# sub-biome tints (washed out)
TINT = {
    "R": (214, 225, 233), "W": (226, 233, 236), "B": (224, 224, 218), "S": (178, 188, 182),
    "O": (252, 252, 250), "V": (205, 209, 212), "G": (196, 204, 210),
}
ORDER = ["R", "W", "B", "S", "O", "V", "G"]


def hexc(c):
    return "#%02x%02x%02x" % c


# =============================================================================
# icons (drawn in a ~26 px box centred on x, y)
# =============================================================================
def icon(kind, x, y, s=1.0):
    def P(d, **kw):
        a = " ".join(f'{k.replace("_", "-")}="{v}"' for k, v in kw.items())
        return f'<path d="{d}" {a}/>'
    g = []
    k = s
    if kind == "river":
        g.append(P(f"M{x-12*k},{y+8*k} C{x-4*k},{y-10*k} {x+4*k},{y+10*k} {x+12*k},{y-8*k}", fill="none", stroke=WATER_D, stroke_width=5 * k))
        g.append(P(f"M{x-12*k},{y+8*k} C{x-4*k},{y-10*k} {x+4*k},{y+10*k} {x+12*k},{y-8*k}", fill="none", stroke=ICE, stroke_width=2.5 * k))
    elif kind == "lead":
        g.append(f'<rect x="{x-12*k}" y="{y-7*k}" width="{24*k}" height="{14*k}" fill="{ICE}" stroke="{WATER_D}"/>')
        g.append(f'<ellipse cx="{x}" cy="{y}" rx="{8*k}" ry="{3.5*k}" fill="#4f6675"/>')
        g.append(P(f"M{x-3*k},{y-5*k} q2,-4 0,-7 M{x+3*k},{y-5*k} q2,-4 0,-7", fill="none", stroke="#9aa4ab", stroke_width=1.2))
    elif kind == "shelf":
        g.append(f'<rect x="{x-12*k}" y="{y-3*k}" width="{24*k}" height="{8*k}" fill="#4f6675"/>')
        g.append(P(f"M{x-12*k},{y-3*k} l4,-4 l5,3 l5,-4 l5,3 l5,-3 v{-3*k} h{-24*k} z", fill=ICE, stroke=WATER_D))
    elif kind == "gravel":
        g.append(f'<ellipse cx="{x}" cy="{y}" rx="{12*k}" ry="{6*k}" fill="#eceeef" stroke="#9aa4ab"/>')
        for dx, dy in ((-5, 1), (0, -2), (4, 2), (7, -1), (-2, 3)):
            g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{1.3*k}" fill="#6f767b"/>')
    elif kind == "cutbank":
        g.append(P(f"M{x-12*k},{y-6*k} Q{x},{y+2*k} {x+12*k},{y-6*k}", fill="none", stroke="#5f686f", stroke_width=4 * k))
        g.append(P(f"M{x-12*k},{y+2*k} Q{x},{y+10*k} {x+12*k},{y+2*k}", fill="none", stroke=WATER_D, stroke_width=2 * k))
    elif kind == "logjam":
        for a in (-25, 10, 40, -60):
            r = math.radians(a)
            g.append(f'<line x1="{x-11*k*math.cos(r)}" y1="{y-11*k*math.sin(r)}" x2="{x+11*k*math.cos(r)}" y2="{y+11*k*math.sin(r)}" stroke="{DARK}" stroke-width="{2.6*k}" stroke-linecap="round"/>')
        g.append(f'<circle cx="{x+10*k}" cy="{y-4*k}" r="{3*k}" fill="{DARK}"/>')
    elif kind == "drift":
        for i in range(4):
            g.append(f'<line x1="{x-11*k+i*6*k}" y1="{y+4*k}" x2="{x-6*k+i*6*k}" y2="{y-4*k}" stroke="#7b8287" stroke-width="{1.6*k}" stroke-linecap="round"/>')
    elif kind == "pond":
        g.append(f'<ellipse cx="{x}" cy="{y}" rx="{12*k}" ry="{7.5*k}" fill="{WATER}" stroke="{WATER_D}" stroke-width="1.5"/>')
    elif kind == "oxbow":
        g.append(P(f"M{x-11*k},{y+5*k} A{11*k},{9*k} 0 0 1 {x+11*k},{y+5*k}", fill="none", stroke=WATER_D, stroke_width=6 * k))
        g.append(P(f"M{x-11*k},{y+5*k} A{11*k},{9*k} 0 0 1 {x+11*k},{y+5*k}", fill="none", stroke=WATER, stroke_width=3.5 * k))
    elif kind == "dam":
        g.append(f'<rect x="{x-12*k}" y="{y-9*k}" width="{24*k}" height="{9*k}" fill="{WATER}"/>')
        g.append(f'<line x1="{x-12*k}" y1="{y}" x2="{x+12*k}" y2="{y}" stroke="{DARK}" stroke-width="{3.5*k}"/>')
        g.append(f'<line x1="{x-3*k}" y1="{y-8*k}" x2="{x-3*k}" y2="{y-1*k}" stroke="{DARK}" stroke-width="1.2"/><line x1="{x+5*k}" y1="{y-9*k}" x2="{x+5*k}" y2="{y-2*k}" stroke="{DARK}" stroke-width="1.2"/>')
    elif kind == "lodge":
        g.append(f'<ellipse cx="{x}" cy="{y+4*k}" rx="{12*k}" ry="{4*k}" fill="{WATER}"/>')
        g.append(P(f"M{x-8*k},{y+4*k} Q{x},{y-10*k} {x+8*k},{y+4*k} z", fill="#eef0f1", stroke=DARK, stroke_width=1.4))
    elif kind == "spring":
        g.append(f'<circle cx="{x}" cy="{y+3*k}" r="{6*k}" fill="#3d5260" stroke="#7b8f74" stroke-width="{2*k}"/>')
        g.append(P(f"M{x-3*k},{y-4*k} q3,-4 0,-8 M{x+3*k},{y-4*k} q3,-4 0,-8", fill="none", stroke="#9aa4ab", stroke_width=1.3))
    elif kind == "aufeis":
        for i, c in enumerate(("#b9cdd9", "#cfdde6", "#e3ecf1")):
            g.append(f'<ellipse cx="{x}" cy="{y+i*2*k}" rx="{(12-i*3)*k}" ry="{(7-i*2)*k}" fill="{c}" stroke="#8aa3b3" stroke-width="0.8"/>')
    elif kind == "mound":
        g.append(f'<circle cx="{x}" cy="{y}" r="{9*k}" fill="#e6e8e9" stroke="#6f767b" stroke-width="1.4"/>')
        g.append(P(f"M{x-5*k},{y-2*k} l4,2 l3,-3 l4,3", fill="none", stroke="#6f767b", stroke_width=1.2))
    elif kind == "bogpool":
        for dx, dy, r in ((-6, -2, 4), (4, 3, 3.5), (7, -5, 2.5)):
            g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{r*k}" fill="{WATER}" stroke="{WATER_D}" stroke-width="0.8"/>')
    elif kind == "tussock":
        for dx in (-8, 0, 8):
            for dy in (-4, 4):
                g.append(f'<circle cx="{x+dx*k+(dy>0)*4*k}" cy="{y+dy*k}" r="{2.4*k}" fill="#ffffff" stroke="#8a939a" stroke-width="1"/>')
    elif kind == "erratic":
        g.append(P(f"M{x-10*k},{y+7*k} L{x-8*k},{y-4*k} L{x-1*k},{y-9*k} L{x+9*k},{y-5*k} L{x+11*k},{y+7*k} Z", fill="#8b949b", stroke=DARK, stroke_width=1.5))
        g.append(P(f"M{x-8*k},{y-4*k} L{x-1*k},{y-9*k} L{x+9*k},{y-5*k} L{x+1*k},{y-3*k} Z", fill="#ffffff"))
    elif kind == "scree":
        for dx, dy, r in ((-8, 5, 2.4), (-3, 1, 2), (2, 5, 2.6), (6, -1, 2), (0, -5, 1.8), (9, 5, 2), (-6, -2, 1.6)):
            g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{r*k}" fill="#8b949b" stroke="{DARK}" stroke-width="0.6"/>')
    elif kind == "cliff":
        g.append(f'<rect x="{x-12*k}" y="{y-3*k}" width="{24*k}" height="{7*k}" fill="#6f767b"/>')
        for i in range(5):
            g.append(f'<line x1="{x-11*k+i*5*k}" y1="{y-3*k}" x2="{x-9*k+i*5*k}" y2="{y-9*k}" stroke="{DARK}" stroke-width="1.4"/>')
    elif kind == "ravine":
        g.append(P(f"M{x-11*k},{y-10*k} L{x-2*k},{y+9*k} M{x+11*k},{y-10*k} L{x+2*k},{y+9*k}", fill="none", stroke=DARK, stroke_width=2))
        g.append(P(f"M{x},{y-10*k} L{x},{y+9*k}", fill="none", stroke=WATER_D, stroke_width=2))
    elif kind == "fall":
        g.append(f'<rect x="{x-11*k}" y="{y-10*k}" width="{22*k}" height="{5*k}" fill="#6f767b"/>')
        for dx in (-6, -2, 2, 6):
            g.append(f'<line x1="{x+dx*k}" y1="{y-5*k}" x2="{x+dx*k}" y2="{y+(7-abs(dx)*0.6)*k}" stroke="#7fa3bc" stroke-width="{2.4*k}" stroke-linecap="round"/>')
    elif kind == "hanging":
        g.append(P(f"M{x-12*k},{y+9*k} L{x-12*k},{y-3*k} L{x-3*k},{y-3*k} L{x-3*k},{y-10*k} L{x+12*k},{y-10*k} L{x+12*k},{y+9*k}", fill="#a9b1b7", stroke=DARK, stroke_width=1.3))
        g.append(f'<line x1="{x-5*k}" y1="{y-3*k}" x2="{x-5*k}" y2="{y+9*k}" stroke="#7fa3bc" stroke-width="2"/>')
    elif kind == "snag":
        for dx, h in ((-6, 18), (0, 22), (6, 15)):
            g.append(f'<line x1="{x+dx*k}" y1="{y+10*k}" x2="{x+dx*k+1}" y2="{y+(10-h)*k}" stroke="{DARK}" stroke-width="{1.6*k}"/>')
    elif kind == "tangle":
        for a in (-20, 15, 160, 70):
            r = math.radians(a)
            g.append(f'<line x1="{x-11*k*math.cos(r)}" y1="{y-11*k*math.sin(r)}" x2="{x+11*k*math.cos(r)}" y2="{y+11*k*math.sin(r)}" stroke="{DARK}" stroke-width="{1.8*k}"/>')
    elif kind == "stumps":
        for dx, dy in ((-7, 3), (0, -3), (7, 4), (2, 7), (-4, -7)):
            g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{2.2*k}" fill="#2b3136"/>')
    elif kind in ("island", "bigtree"):
        rr = 10 if kind == "island" else 12
        if kind == "island":
            for dx, dy in ((-5, -3), (4, -4), (0, 4), (-6, 5), (6, 4)):
                g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{4*k}" fill="#5f6b63" stroke="#3a443e" stroke-width="0.8"/>')
        else:
            g.append(P(f"M{x},{y-12*k} L{x+9*k},{y+8*k} L{x-9*k},{y+8*k} Z", fill="#5f6b63", stroke="#3a443e", stroke_width=1.2))
            g.append(f'<rect x="{x-1.5*k}" y="{y+8*k}" width="{3*k}" height="{4*k}" fill="{DARK}"/>')
    elif kind == "well":
        g.append(f'<circle cx="{x}" cy="{y}" r="{10*k}" fill="#d9dee1" stroke="#8a939a"/>')
        g.append(f'<circle cx="{x}" cy="{y}" r="{3*k}" fill="#5f6b63"/>')
    elif kind == "willow":
        for dx in (-8, -3, 2, 7):
            g.append(P(f"M{x+dx*k},{y+8*k} l-2,-10 M{x+dx*k},{y+8*k} l2,-12 M{x+dx*k},{y+8*k} l4,-8", fill="none", stroke="#6f767b", stroke_width=1))
    elif kind == "birch":
        for dx in (-6, 0, 6):
            g.append(f'<rect x="{x+dx*k-1.6*k}" y="{y-10*k}" width="{3.2*k}" height="{20*k}" fill="#f2f2ee" stroke="#6f767b" stroke-width="0.8"/>')
            g.append(f'<line x1="{x+dx*k-1.6*k}" y1="{y-2*k}" x2="{x+dx*k+0.5*k}" y2="{y-2*k}" stroke="{DARK}" stroke-width="1.2"/>')
    elif kind == "bogpine":
        for dx, lean in ((-6, -3), (5, 3)):
            g.append(f'<line x1="{x+dx*k}" y1="{y+9*k}" x2="{x+(dx+lean)*k}" y2="{y-6*k}" stroke="{DARK}" stroke-width="1.4"/>')
            g.append(f'<circle cx="{x+(dx+lean)*k}" cy="{y-6*k}" r="{3*k}" fill="#6f7a72"/>')
    elif kind == "ghost":
        g.append(P(f"M{x-6*k},{y+10*k} Q{x-9*k},{y} {x-3*k},{y-6*k} Q{x},{y-12*k} {x+3*k},{y-6*k} Q{x+9*k},{y} {x+6*k},{y+10*k} Z", fill="#ffffff", stroke="#8a939a", stroke_width=1.3))
    elif kind == "krumm":
        g.append(P(f"M{x-12*k},{y+6*k} Q{x-4*k},{y-4*k} {x+12*k},{y-2*k} L{x+12*k},{y+6*k} Z", fill="#6f7a72", stroke="#3a443e", stroke_width=1))
    elif kind == "fungus":
        g.append(f'<rect x="{x-3*k}" y="{y-12*k}" width="{6*k}" height="{24*k}" fill="#f2f2ee" stroke="#6f767b" stroke-width="0.8"/>')
        g.append(P(f"M{x+3*k},{y-2*k} q8,0 6,5 h-6 z", fill="#7b8287", stroke=DARK, stroke_width=0.8))
    elif kind == "berry":
        for dx, dy in ((-5, 0), (0, -3), (4, 1), (1, 4), (-2, 5), (6, -4)):
            g.append(f'<circle cx="{x+dx*k}" cy="{y+dy*k}" r="{2*k}" fill="#a0525a"/>')
    elif kind == "chewed":
        g.append(P(f"M{x-4*k},{y+10*k} L{x-4*k},{y+2*k} L{x},{y-2*k} L{x+4*k},{y+2*k} L{x+4*k},{y+10*k} Z", fill="#8b7b6b", stroke=DARK, stroke_width=1))
        g.append(P(f"M{x-4*k},{y-10*k} L{x-4*k},{y-6*k} L{x},{y-3*k} L{x+4*k},{y-6*k} L{x+4*k},{y-10*k} Z", fill="#8b7b6b", stroke=DARK, stroke_width=1))
    elif kind in ("wolf", "fox"):
        n = 5
        for i in range(n):
            px = x - 11 * k + i * 5.5 * k
            py = y + (2 if i % 2 else -2) * k * (1.4 if kind == "wolf" else 0.4)
            rr = 2.0 if kind == "wolf" else 1.3
            g.append(f'<circle cx="{px}" cy="{py}" r="{rr*k}" fill="{DARK}"/>')
    elif kind == "moose":
        g.append(f'<ellipse cx="{x}" cy="{y}" rx="{10*k}" ry="{6*k}" fill="#d9dee1" stroke="#8a939a"/>')
        g.append(P(f"M{x-4*k},{y-1*k} l3,3 M{x+2*k},{y-2*k} l3,3", fill="none", stroke=DARK, stroke_width=1.2))
    elif kind == "midden":
        g.append(f'<ellipse cx="{x}" cy="{y+3*k}" rx="{10*k}" ry="{5*k}" fill="#6b5f55"/>')
        g.append(f'<rect x="{x-2*k}" y="{y-10*k}" width="{4*k}" height="{11*k}" fill="{DARK}"/>')
    elif kind == "raven":
        g.append(P(f"M{x-10*k},{y-2*k} q5,-6 10,0 q5,-6 10,0", fill="none", stroke="#1f2428", stroke_width=2))
        g.append(f'<line x1="{x-6*k}" y1="{y+7*k}" x2="{x+6*k}" y2="{y+5*k}" stroke="#c9c4bb" stroke-width="2"/>')
    elif kind == "cairn":
        for i, (w, yy) in enumerate(((10, 7), (8, 2), (6, -3), (3.5, -8))):
            g.append(f'<ellipse cx="{x}" cy="{y+yy*k}" rx="{w*k}" ry="{2.8*k}" fill="#8b949b" stroke="{DARK}" stroke-width="0.8"/>')
    elif kind == "axe":
        for dx in (-6, 5):
            g.append(f'<rect x="{x+dx*k-3*k}" y="{y-2*k}" width="{6*k}" height="{8*k}" fill="#a39888" stroke="{DARK}" stroke-width="0.8"/>')
            g.append(f'<ellipse cx="{x+dx*k}" cy="{y-2*k}" rx="{3*k}" ry="{1.4*k}" fill="#d8cfc0" stroke="{DARK}" stroke-width="0.6"/>')
    elif kind == "hut":
        g.append(P(f"M{x-11*k},{y+8*k} L{x-11*k},{y-2*k} L{x+1*k},{y-9*k} L{x+11*k},{y+2*k} L{x+11*k},{y+8*k} Z", fill="#8b7b6b", stroke=DARK, stroke_width=1.4))
        g.append(P(f"M{x-12*k},{y-1*k} L{x+1*k},{y-10*k} L{x+12*k},{y+1*k}", fill="none", stroke="#ffffff", stroke_width=2.5))
        g.append(f'<rect x="{x+5*k}" y="{y-11*k}" width="{2.4*k}" height="{7*k}" fill="#5a4a3e"/>')
    elif kind == "snowdrift":
        g.append(P(f"M{x-12*k},{y+6*k} Q{x-4*k},{y-8*k} {x+12*k},{y+6*k}", fill="#ffffff", stroke="#8a939a", stroke_width=1.4))
    elif kind == "scour":
        g.append(f'<rect x="{x-12*k}" y="{y-7*k}" width="{24*k}" height="{14*k}" fill="#b5c9d6"/>')
        for i in range(3):
            g.append(f'<line x1="{x-9*k+i*7*k}" y1="{y+4*k}" x2="{x-4*k+i*7*k}" y2="{y-4*k}" stroke="#ffffff" stroke-width="1.4"/>')
    elif kind == "cornice":
        g.append(P(f"M{x-12*k},{y+8*k} L{x-12*k},{y-2*k} L{x+6*k},{y-2*k} Q{x+13*k},{y-1*k} {x+8*k},{y+4*k} L{x+4*k},{y+1*k} L{x+4*k},{y+8*k} Z", fill="#ffffff", stroke="#6f767b", stroke_width=1.3))
    elif kind == "ridges":
        for i in range(3):
            g.append(P(f"M{x-11*k},{y-5*k+i*5*k} q5,-3 11,0 t11,0", fill="none", stroke="#8a939a", stroke_width=1.2))
    elif kind == "avalanche":
        g.append(f'<rect x="{x-12*k}" y="{y-11*k}" width="{24*k}" height="{22*k}" fill="#a9b1b7"/>')
        g.append(P(f"M{x-4*k},{y-11*k} L{x+4*k},{y-11*k} L{x+7*k},{y+6*k} L{x-7*k},{y+6*k} Z", fill="#ffffff"))
        g.append(f'<ellipse cx="{x}" cy="{y+8*k}" rx="{9*k}" ry="{3*k}" fill="#e6e8e9" stroke="#8a939a"/>')
    elif kind == "icefog":
        for i in range(3):
            g.append(f'<line x1="{x-12*k}" y1="{y-5*k+i*5*k}" x2="{x+12*k}" y2="{y-5*k+i*5*k}" stroke="#b9c1c6" stroke-width="{3*k}" stroke-linecap="round"/>')
    elif kind == "fire":
        g.append(f'<circle cx="{x}" cy="{y}" r="{8*k}" fill="{FIRE}" stroke="{FIRE_D}" stroke-width="2"/>')
    return "".join(g)


# =============================================================================
# Part C: the 1 km map
# =============================================================================
N = 250
SIZE = 1000.0
CELL = SIZE / N


def spectral(rng, beta, fmin=0.0, fmax=0.5, n=N):
    w = rng.normal(size=(n, n))
    fx = np.fft.fftfreq(n)[None, :]; fy = np.fft.fftfreq(n)[:, None]
    f = np.hypot(fx, fy); f[0, 0] = 1
    amp = f ** (-beta / 2) * ((f >= fmin) & (f <= fmax)); amp[0, 0] = 0
    o = np.real(np.fft.ifft2(np.fft.fft2(w) * amp))
    return o / o.std()


def noise1d(rng, n, scale):
    pts = rng.normal(size=n // scale + 3)
    xs = np.arange(n) / scale
    i = xs.astype(int); f = xs - i; f = f * f * (3 - 2 * f)
    return pts[i] * (1 - f) + pts[i + 1] * f


def poly_dist(X, Y, pts):
    """Distance from every cell to a polyline (pts sampled densely)."""
    d = np.full(X.shape, 1e9)
    for p in pts[::2]:
        d = np.minimum(d, np.hypot(X - p[0], Y - p[1]))
    return d


def gen_valley(seed):
    rng = np.random.default_rng(seed)
    xs = (np.arange(N) + 0.5) * CELL - SIZE / 2
    X, Y = np.meshgrid(xs, xs)                    # row 0 = south
    th = rng.uniform(0, math.pi)                  # valley axis
    ca, sa = math.cos(th), math.sin(th)
    # spawn pond: a little off the centre
    pond_u = rng.uniform(-90, -40); pond_v = rng.uniform(-50, 50)
    U = (X * ca + Y * sa) - pond_u                # along the valley, 0 at the pond
    V = (-X * sa + Y * ca) - pond_v               # across
    ui = np.clip(((U + 700) / 1400 * 300).astype(int), 0, 299)
    wf_line = 250 + 55 * noise1d(rng, 300, 40)
    Wf = wf_line[ui]
    side = np.where(V > 0, rng.uniform(0.9, 1.3), rng.uniform(0.55, 0.8))   # one wall steeper
    hf = 0.011 * np.maximum(U, 0) + 0.005 * np.maximum(-U, 0)
    t = np.maximum(np.abs(V) - Wf, 0)
    wall = side * (0.10 * t + 0.0016 * t ** 2)
    hills = spectral(rng, 3.4, fmin=0.01, fmax=0.12)
    rough = spectral(rng, 2.6, fmin=0.03, fmax=0.25)
    H = hf + wall * (1 + 0.15 * rough) + 1.3 * hills * (1 + t / 60)
    # river: from the upper end down to the pond, meandering inside the floor
    uu = np.linspace(900, 0, 600)
    env = np.clip(uu / 60, 0, 1)
    vr = (0.40 * np.interp(uu, np.linspace(-700, 700, 300), wf_line)) * np.sin(uu / 75 + rng.uniform(0, 6)) * env \
        + 18 * np.sin(uu / 31 + rng.uniform(0, 6)) * env
    river = np.stack([uu, vr], 1)
    to_xy = lambda u, v: np.stack([(u + pond_u) * ca - (v + pond_v) * sa, (u + pond_u) * sa + (v + pond_v) * ca], -1)
    river_xy = to_xy(river[:, 0], river[:, 1])
    d_river = poly_dist(X, Y, river_xy)
    # pond (the lowest point)
    prx, pry = rng.uniform(26, 34), rng.uniform(16, 22); prot = rng.uniform(0, math.pi)
    pc = to_xy(np.array(0.0), np.array(0.0))
    du, dv = X - pc[0], Y - pc[1]
    pe = ((du * math.cos(prot) + dv * math.sin(prot)) / prx) ** 2 + ((-du * math.sin(prot) + dv * math.cos(prot)) / pry) ** 2
    pond = pe <= 1
    # oxbows: cut-off loops outside two of the bends
    bends = [i for i in range(10, len(vr) - 10) if abs(vr[i]) > abs(vr[i - 1]) and abs(vr[i]) >= abs(vr[i + 1]) and uu[i] > 120]
    oxb = np.zeros(X.shape, bool); oxbows = []
    for i in rng.permutation(bends)[:2]:
        u0, v0 = uu[i], vr[i] + np.sign(vr[i]) * 34
        c = to_xy(np.array(u0), np.array(v0))
        r = np.hypot(X - c[0], Y - c[1])
        ring = (np.abs(r - 26) < 5)
        # keep the outer half (away from the river)
        cin = to_xy(np.array(u0), np.array(vr[i]))
        far = np.hypot(X - cin[0], Y - cin[1]) > 34
        m = ring & far & (d_river > 14)
        oxb |= m; oxbows.append((float(c[0]), float(c[1])))
    # side creeks: from the walls down to the river (ravines on the wall)
    creeks = []
    for k in range(3):
        for _t in range(40):
            u0 = rng.uniform(60, 520) if k < 2 else rng.uniform(-300, -60)
            sgn = rng.choice([-1, 1])
            if all(abs(u0 - c["u0"]) > 150 for c in creeks):
                break
        wfi = float(np.interp(u0, np.linspace(-700, 700, 300), wf_line))
        vtop = sgn * (wfi + 230)
        vend = float(np.interp(u0, uu[::-1], vr[::-1])) if u0 > 0 else 0.0
        vs = np.linspace(vtop, vend if u0 > 0 else sgn * 30, 120)
        us = u0 + np.cumsum(rng.normal(0, 1.6, 120)) - np.linspace(0, 60, 120)
        pts = to_xy(us, vs)
        creeks.append(dict(u0=u0, sgn=sgn, xy=pts, wfi=wfi, us=us, vs=vs))
    d_creek = np.full(X.shape, 1e9)
    for c in creeks:
        d_creek = np.minimum(d_creek, poly_dist(X, Y, c["xy"]))
    # carve: river, creeks (ravines on the wall), pond, oxbows
    H = np.where(d_river < 30, np.minimum(H, hf - 1.5 + 0.06 * np.maximum(d_river - 6, 0) ** 1.3), H)
    rav = np.clip(1 - d_creek / 22, 0, 1) * np.clip(t / 40, 0, 1)
    H = H - rav * (6 + 0.08 * t)
    H = np.where(pond, -2.5, H)
    H = np.where(oxb, np.minimum(H, hf - 0.8), H)
    # beaver pond: where the first wall creek meets the floor
    bc = creeks[0]
    j = int(np.argmin(np.abs(np.abs(bc["vs"]) - (bc["wfi"] + 5))))
    bp = bc["xy"][j]
    beaver = (np.hypot(X - bp[0], Y - bp[1]) < 16) & (d_creek < 18)
    H = np.where(beaver, np.minimum(H, H[np.unravel_index(np.argmin(np.where(beaver, H, 1e9)), H.shape)]), H)
    water = pond | oxb | beaver
    # ---- sub-biomes
    gy, gx = np.gradient(H, CELL)
    slope = np.degrees(np.arctan(np.hypot(gx, gy)))
    above = H - hf
    d_water = np.full(X.shape, 1e9)
    for m in (pond, oxb, beaver):
        if m.any():
            ys_, xs_ = np.nonzero(m)
            for a, b in zip(xs_[::3], ys_[::3]):
                d_water = np.minimum(d_water, np.hypot(X - xs[a], Y - xs[b]))
    wet = spectral(rng, 3.6, fmax=0.05)
    sub = np.full(X.shape, "B", dtype="<U1")
    spawn_xy = pc + np.array([math.cos(prot + 1.9), math.sin(prot + 1.9)]) * (max(prx, pry) + 12)
    d_spawn = np.hypot(X - spawn_xy[0], Y - spawn_xy[1])
    # spruce islands: wet ground near water, ravine mouths, sheltered blobs
    isl = spectral(rng, 3.8, fmax=0.06)
    shelter = isl + 0.9 * np.clip(1 - d_water / 80, 0, 1) + 1.1 * np.clip(1 - d_creek / 60, 0, 1) * (t < 40)
    # guarantee the first island 40-70 m out, away from the pond
    away = spawn_xy - pc; away = away / np.linalg.norm(away)
    ang = math.atan2(away[1], away[0]) + rng.uniform(-0.9, 0.9)
    first = spawn_xy + 58 * np.array([math.cos(ang), math.sin(ang)])
    shelter += 2.4 * np.exp(-(np.hypot(X - first[0], Y - first[1]) / 26) ** 2)
    S_mask = (shelter > np.quantile(shelter, 0.74)) & (d_spawn > 36) & (slope < 22)
    O_mask = (slope < 5) & (d_river > 50) & (wet > 0.0) & (d_water > 40) & (np.abs(V) < Wf - 20)
    sub[O_mask] = "O"
    sub[S_mask] = "S"
    sub[(d_water < 55) & (above < 1.5) & (slope < 3)] = "W"
    sub[(slope > 15) | (above > 25)] = "V"
    sub[(d_creek < 16) & (t > 8)] = "G"
    sub[d_river < 13] = "R"
    sub[water] = "W"
    return dict(seed=seed, X=X, Y=Y, H=H, hf=hf, U=U, V=V, Wf=Wf, t=t, slope=slope, sub=sub, water=water, pond=pond,
                river_xy=river_xy, river_uv=river, creeks=creeks, d_river=d_river, d_creek=d_creek, d_water=d_water,
                d_spawn=d_spawn, spawn=spawn_xy, pc=pc, prx=prx, pry=pry, prot=prot, first=first, oxbows=oxbows,
                beaver=bp, to_xy=to_xy, ca=ca, sa=sa, th=th, xs=xs, rng=rng)


def cell(g, x, y):
    j = int(np.clip((x + SIZE / 2) / CELL, 0, N - 1)); i = int(np.clip((y + SIZE / 2) / CELL, 0, N - 1))
    return i, j


def sub_at(g, x, y):
    return g["sub"][cell(g, x, y)]


def poisson(rng, n_try, mind, ok, box=SIZE / 2 - 6, existing=None):
    pts = [] if existing is None else list(existing)
    out = []
    for _ in range(n_try):
        p = rng.uniform(-box, box, 2)
        if not ok(p):
            continue
        if pts and np.min(np.hypot(*(np.array(pts) - p).T)) < mind:
            continue
        pts.append(p); out.append(p)
    return out


def place_things(g):
    rng = np.random.default_rng(g["seed"] + 7)
    T = {}
    sub = lambda p: sub_at(g, *p)
    dsp = lambda p: float(np.hypot(*(p - g["spawn"])))
    # trees (drawn sparser than real: real snags stand 6-10 m apart)
    T["snag"] = poisson(rng, 9000, 11, lambda p: sub(p) == "B" and dsp(p) > 6 and not g["water"][cell(g, *p)])
    T["spruce"] = poisson(rng, 9000, 7.5, lambda p: sub(p) == "S")
    T["bogpine"] = poisson(rng, 3000, 26, lambda p: sub(p) == "O")
    T["ghost"] = poisson(rng, 3000, 30, lambda p: sub(p) == "V" and g["slope"][cell(g, *p)] < 30 and (g["H"][cell(g, *p)] - g["hf"][cell(g, *p)]) > 40)
    T["willow"] = poisson(rng, 4000, 16, lambda p: sub(p) in "WR" and 4 < g["d_water"][cell(g, *p)] < 22 or (sub(p) == "R" and 8 < g["d_river"][cell(g, *p)] < 13 and rng.random() < 0.25))
    # big old spruce: 1-3 per island (pick spruce far from island edge)
    big = []
    for p in T["spruce"]:
        i, j = cell(g, *p)
        w = g["sub"][max(i - 2, 0):i + 3, max(j - 2, 0):j + 3]
        if (w == "S").all() and all(np.hypot(*(p - q)) > 75 for q in big):
            big.append(p)
    T["bigtree"] = big
    # landmarks by rule
    ru = g["river_uv"]; to_xy = g["to_xy"]
    vr = ru[:, 1]; uu = ru[:, 0]
    bends = [i for i in range(8, len(vr) - 8) if abs(vr[i] - vr[i - 6]) > 0 and np.sign(vr[i] - vr[i - 6]) != np.sign(vr[i + 6] - vr[i]) and uu[i] > 40]
    bends2 = []
    for i in bends:
        if all(abs(uu[i] - uu[b]) > 60 for b in bends2):
            bends2.append(i)
    T["gravel"], T["cutbank"] = [], []
    for i in bends2:
        cv = np.sign(vr[i] - (vr[i - 8] + vr[i + 8]) / 2)
        T["gravel"].append(to_xy(np.array(uu[i]), np.array(vr[i] - cv * 13)))
        seg = to_xy(uu[i - 7:i + 8], vr[i - 7:i + 8] + cv * 9)
        T["cutbank"].append(seg)
    curv = [abs(vr[i] - (vr[i - 8] + vr[i + 8]) / 2) for i in bends2]
    T["logjam"] = [to_xy(np.array(uu[bends2[i]]), np.array(vr[bends2[i]])) for i in np.argsort(curv)[::-1][:2]]
    # open leads: straight fast stretches (low curvature) on the river
    straight = [i for i in range(20, len(vr) - 20) if abs(vr[i] - (vr[i - 10] + vr[i + 10]) / 2) < 1.5 and 60 < uu[i] < 620]
    leads = []
    for i in straight:
        if all(abs(uu[i] - uu[j]) > 140 for j in leads):
            leads.append(i)
    T["lead"] = [to_xy(np.array(uu[i]), np.array(vr[i])) for i in leads[:4]]
    T["driftwood"] = [to_xy(np.array(uu[i]), np.array(vr[i] + 8)) for i in leads[:2]]
    T["dam"] = [g["beaver"]]
    T["lodge"] = [g["beaver"] + np.array([6, 6])]
    # ravine things: waterfall at the steepest wall step, spring + overflow ice at a mouth
    T["fall"], T["spring"], T["aufeis"] = [], [], []
    for k, c in enumerate(g["creeks"]):
        hs = np.array([g["H"][cell(g, *p)] for p in c["xy"]])
        sl = np.abs(np.diff(hs))
        T["fall"].append(c["xy"][int(np.argmax(sl[:80]))])
        mouth = int(np.argmin(np.abs(np.abs(c["vs"]) - c["wfi"])))
        if k == 1:
            T["spring"].append(c["xy"][max(mouth - 6, 0)] + np.array([10, 0]))
        if k == 2:
            T["aufeis"].append(c["xy"][min(mouth + 4, len(c["xy"]) - 1)])
    # bog: frost mound, bog pools, erratic; burned: tangles, stump field; birch at B/S edges
    T["mound"] = poisson(rng, 2000, 150, lambda p: sub(p) == "O")[:2]
    T["bogpool"] = poisson(rng, 2000, 70, lambda p: sub(p) == "O")[:5]
    T["erratic"] = poisson(rng, 3000, 260, lambda p: sub(p) in "OB" and dsp(p) > 60)[:3]
    T["tangle"] = poisson(rng, 3000, 70, lambda p: sub(p) == "B" and dsp(p) > 15)
    T["stumps"] = poisson(rng, 3000, 250, lambda p: sub(p) == "B" and dsp(p) > 80)[:2]
    def edge_BS(p):
        i, j = cell(g, *p)
        w = g["sub"][max(i - 3, 0):i + 4, max(j - 3, 0):j + 4]
        return g["sub"][i, j] == "B" and (w == "S").any()
    T["birch"] = poisson(rng, 6000, 120, edge_BS)[:5]
    T["berry"] = poisson(rng, 6000, 160, edge_BS)[:3]
    # wall: scree fans at the foot under steep ground, cliff bands, cornice, avalanche, cairn
    def foot(p):
        i, j = cell(g, *p)
        return g["sub"][i, j] == "V" and 6 < g["t"][i, j] < 30 and g["slope"][max(i - 6, 0):i + 7, max(j - 6, 0):j + 7].max() > 30
    T["scree"] = poisson(rng, 6000, 170, foot)[:4]
    T["cairn"] = poisson(rng, 4000, 400, lambda p: sub(p) == "V" and 15 < g["H"][cell(g, *p)] - g["hf"][cell(g, *p)] < 45 and g["slope"][cell(g, *p)] < 12)[:1]
    def aval(p):
        i, j = cell(g, *p)
        return g["slope"][i, j] > 28 and g["t"][i, j] > 70 and g["d_creek"][i, j] > 60
    T["avalanche"] = poisson(rng, 4000, 500, aval)[:1]
    # hut: one, at an island edge near water, plus old axe-cut stumps
    def hut_ok(p):
        i, j = cell(g, *p)
        w = g["sub"][max(i - 3, 0):i + 4, max(j - 3, 0):j + 4]
        return g["sub"][i, j] == "S" and (w != "S").any() and g["d_water"][i, j] < 90 and dsp(p) > 120
    hut = poisson(rng, 8000, 9999, hut_ok)[:1]
    if not hut:
        hut = poisson(rng, 8000, 9999, lambda p: sub(p) == "S" and dsp(p) > 120 and g["d_river"][cell(g, *p)] < 80)[:1]
    T["hut"] = hut
    T["axe"] = [h + np.array([16, -10]) for h in hut]
    # animals
    T["midden"] = [b + np.array([5, -5]) for b in big[:2]]
    T["moose"] = poisson(rng, 3000, 400, lambda p: sub(p) == "W" and not g["water"][cell(g, *p)] and dsp(p) > 60)[:1]
    T["raven"] = poisson(rng, 3000, 400, lambda p: sub(p) in "RO" and dsp(p) > 150)[:1]
    # wolf trail along the river edge; fox track across the bog
    rx_ = g["river_xy"][40:320:5]
    nrm = np.gradient(rx_, axis=0); nrm = np.stack([-nrm[:, 1], nrm[:, 0]], 1); nrm /= np.linalg.norm(nrm, axis=1)[:, None] + 1e-9
    T["wolf"] = rx_ + 14 * nrm
    ob = [p for p in T["bogpine"]]
    T["fox"] = np.array(ob[:6]) if len(ob) >= 3 else np.zeros((0, 2))
    return T


def map_png(g, n_px):
    """Tinted sub-biomes x hillshade; north at the top."""
    H = g["H"]
    gy, gx = np.gradient(H, CELL)
    az, alt = math.radians(315), math.radians(40)
    sl = np.arctan(np.hypot(gx, gy)); asp = np.arctan2(gy, -gx)
    hs = np.clip(np.sin(alt) * np.cos(sl) + np.cos(alt) * np.sin(sl) * np.cos(az - asp), 0, 1)
    rgb = np.zeros(H.shape + (3,))
    for k, c in TINT.items():
        rgb[g["sub"] == k] = c
    rgb[g["water"]] = (196, 211, 222)
    shade = 0.72 + 0.34 * hs
    rgb = rgb * shade[..., None]
    rgb[np.degrees(sl) > 35] *= 0.8
    im = Image.fromarray(np.clip(rgb[::-1], 0, 255).astype(np.uint8)).resize((n_px, n_px), Image.BICUBIC)
    buf = io.BytesIO(); im.save(buf, "PNG")
    return base64.b64encode(buf.getvalue()).decode()


NUM = {}   # icon kind -> list row number


def build_num():
    for i, r in enumerate(ROWS, 1):
        NUM.setdefault(r[8], i)


def draw_map(g, T, ox, oy, M, full=True):
    k = M / SIZE
    tx = lambda x, y: (ox + M / 2 + x * k, oy + M / 2 - y * k)
    s = []
    s.append(f'<image x="{ox}" y="{oy}" width="{M}" height="{M}" href="data:image/png;base64,{map_png(g, M)}"/>')
    s.append(f'<clipPath id="mc{g["seed"]}"><rect x="{ox}" y="{oy}" width="{M}" height="{M}"/></clipPath><g clip-path="url(#mc{g["seed"]})">')
    for lev, pts in contour_paths(g["X"], g["Y"], g["H"], np.arange(10, 400, 10), tx):
        s.append(f'<polyline points="{pts}" fill="none" stroke="#4b545b" stroke-opacity="{0.45 if lev % 50 == 0 else 0.22}" stroke-width="{1.1 if lev % 50 == 0 else 0.7}"/>')
    L = Labels()
    # water lines: creeks and river
    for c in g["creeks"]:
        pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in c["xy"])
        s.append(f'<polyline points="{pts}" fill="none" stroke="{WATER_D}" stroke-width="{max(1.2, 3 * k)}" stroke-linecap="round"/>')
    pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in g["river_xy"])
    s.append(f'<polyline points="{pts}" fill="none" stroke="{WATER_D}" stroke-width="{18 * k + 2:.1f}" stroke-linecap="round" stroke-linejoin="round"/>')
    s.append(f'<polyline points="{pts}" fill="none" stroke="{ICE}" stroke-width="{15 * k:.1f}" stroke-linecap="round" stroke-linejoin="round"/>')
    for p in g["river_xy"][::8]:
        L.block_pt(*tx(*p), 9 * k + 2)
    # trees
    for p in T["snag"]:
        x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.1, 1.6 * k)}" fill="{DARK}"/>')
    for p in T["spruce"]:
        x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.6, 3.2 * k):.1f}" fill="#56625a"/>')
    for p in T["bogpine"]:
        x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.4, 2.2 * k):.1f}" fill="#7a857d"/>')
    for p in T["ghost"]:
        x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.4, 2.4 * k):.1f}" fill="#ffffff" stroke="#8a939a" stroke-width="0.8"/>')
    for p in T["willow"]:
        x, y = tx(*p)
        s.append(f'<path d="M{x-3},{y+2} l1.5,-4 l1.5,4 l1.5,-4 l1.5,4" fill="none" stroke="#5f686f" stroke-width="1"/>')
    for p in T["tangle"]:
        x, y = tx(*p)
        s.append(f'<path d="M{x-4},{y-3} L{x+4},{y+3} M{x-4},{y+3} L{x+4},{y-3} M{x-5},{y} L{x+5},{y}" stroke="{DARK}" stroke-width="1.3"/>')
    # the spawn pond, drawn on top of the river end
    px_, py_ = tx(*g["pc"])
    s.append(f'<ellipse cx="{px_:.1f}" cy="{py_:.1f}" rx="{g["prx"] * k:.1f}" ry="{g["pry"] * k:.1f}" transform="rotate({-math.degrees(g["prot"]):.1f} {px_:.1f} {py_:.1f})" fill="{WATER}" stroke="{WATER_D}" stroke-width="2"/>')
    L.block_pt(px_, py_, max(g["prx"], g["pry"]) * k)
    # cut banks
    for seg in T["cutbank"]:
        pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in seg)
        s.append(f'<polyline points="{pts}" fill="none" stroke="#5f686f" stroke-width="{max(2.0, 3.5 * k):.1f}"/>')
    # wolf + fox lines
    if full:
        pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in T["wolf"])
        s.append(f'<polyline points="{pts}" fill="none" stroke="{DARK}" stroke-width="1.4" stroke-dasharray="1 5" stroke-linecap="round"/>')
    s.append("</g>")
    # landmark icons with list numbers
    sc = 0.85 if full else 0.6
    lm = []
    for kind in ("gravel", "lead", "logjam", "driftwood", "dam", "lodge", "spring", "aufeis", "mound", "bogpool", "erratic", "scree",
                 "fall", "stumps", "bigtree", "birch", "berry", "midden", "moose", "raven", "cairn", "axe", "hut", "avalanche"):
        for p in T.get(kind, []):
            p = np.asarray(p).reshape(-1)[:2]
            if np.max(np.abs(p)) > SIZE / 2 - 8:
                continue
            ikind = {"driftwood": "drift"}.get(kind, kind)
            lm.append((ikind, p))
    if not full:
        lm = [z for z in lm if z[0] in ("logjam", "dam", "hut", "erratic", "fall", "bigtree", "lead", "spring")]
    for ikind, p in lm:
        x, y = tx(*p)
        s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{14 * sc:.1f}" fill="#ffffff" fill-opacity="0.85" stroke="#8a939a" stroke-width="0.8"/>')
        s.append(icon(ikind, x, y, sc * 0.9))
        L.block_pt(x, y, 14 * sc + 1)
    # spawn
    sx, sy = tx(*g["spawn"])
    s.append(icon("fire", sx, sy, 1.0 if full else 0.8))
    L.block_pt(sx, sy, 10)
    bounds = (ox + 4, oy + 4, ox + M - 4, oy + M - 4)
    lab = []
    if full:
        lab.append(L.place(sx, sy, "spawn + fire, by the big pond", 16, bounds, fill=FIRE_D, weight="700",
                           cands=[(14, -12), (14, 24), (-262, -12), (-262, 24), (-120, -26), (-120, 38)]))
        fx, fy = tx(*g["first"])
        d1 = float(np.hypot(*(g["first"] - g["spawn"])))
        lab.append(L.place(fx, fy, f"first spruce island, big trees ~{d1:.0f} m", 15, bounds, weight="700",
                           cands=[(24, 5), (-340, 5), (-160, -30), (-160, 40)]))
        seen = set()
        for ikind, p in lm:
            x, y = tx(*p)
            n = NUM.get(ikind)
            nm = next(r[1] for r in ROWS if r[8] == ikind)
            if ikind not in seen:
                t_ = L.place(x, y, f"{n} {nm.lower()}", 15, bounds, must=False,
                             cands=[(16, 5), (-16 - L.size(f'{n} {nm.lower()}', 15)[0], 5), (-L.size(f'{n} {nm.lower()}', 15)[0] / 2, -18), (-L.size(f'{n} {nm.lower()}', 15)[0] / 2, 30)])
                if t_:
                    seen.add(ikind); lab.append(t_); continue
            t_ = L.place(x, y, f"{n}", 15, bounds, must=False, cands=[(13, -9), (-24, -9), (13, 18), (-24, 18)], weight="700")
            if t_:
                lab.append(t_)
        # sub-biome names: one each at a strong spot
        for code in ORDER:
            m = g["sub"] == code
            if m.sum() < 40:
                continue
            ys_, xs_ = np.nonzero(m)
            order = np.random.default_rng(3).permutation(len(xs_))
            for q in order[:300]:
                i, j = ys_[q], xs_[q]
                w = g["sub"][max(i - 6, 0):i + 7, max(j - 6, 0):j + 7]
                if (w != code).mean() > 0.1:
                    continue
                x, y = tx(g["xs"][j], g["xs"][i])
                nm = SUBS[code].upper() if code != "R" else "RIVER AND ICE EDGE"
                t_ = L.place(x, y, nm, 15, bounds, must=False, weight="700", fill="#1f2428",
                             cands=[(-L.size(nm, 15)[0] / 2, 5), (-L.size(nm, 15)[0] / 2, -14), (-L.size(nm, 15)[0] / 2, 24)])
                if t_:
                    lab.append(t_); break
        lab.append(L.place(sx, sy, "thin dead trees round the spawn", 15, bounds, fill=MID, must=False,
                           cands=[(14, 44), (-260, 44), (14, -38), (-260, -38)]) or "")
    s.extend([z for z in lab if z])
    # wind arrow + north + scale
    if full:
        wx, wy = ox + M - 70, oy + 40
        ca, sa = g["ca"], g["sa"]
        dx, dy = -ca * 26, sa * 26          # wind blows down-valley (toward the pond end)
        s.append(f'<rect x="{wx - 50}" y="{wy - 30}" width="104" height="70" fill="{PAPER}" fill-opacity="0.9" rx="4"/>')
        s.append(f'<line x1="{wx - dx:.1f}" y1="{wy - dy:.1f}" x2="{wx + dx:.1f}" y2="{wy + dy:.1f}" stroke="{INK}" stroke-width="3" marker-end="url(#arr)"/>')
        s.append(text(wx, wy + 32, "wind (guess)", 15, anchor="middle", halo=False))
        bx, by = ox + 16, oy + M - 18
        s.append(f'<rect x="{bx - 8}" y="{by - 22}" width="{100 * k + 190:.0f}" height="34" fill="{PAPER}" fill-opacity="0.9" rx="3"/>')
        s.append(f'<path d="M{bx},{by} L{bx + 100 * k:.1f},{by}" stroke="{INK}" stroke-width="3"/>')
        s.append(text(bx + 100 * k + 8, by + 5, "100 m = 86 s walk", 15, halo=False))
    s.append(f'<rect x="{ox}" y="{oy}" width="{M}" height="{M}" fill="none" stroke="#9aa4ab"/>')
    return "\n".join(s)


def stats(g):
    tot = g["sub"].size
    return {c: 100.0 * (g["sub"] == c).sum() / tot for c in ORDER}


def picture_map():
    build_num()
    seeds = (3, 17)
    g = gen_valley(seeds[0]); T = place_things(g)
    g2 = gen_valley(seeds[1]); T2 = place_things(g2)
    M, ox, oy = 960, 24, 100
    SW = 440; sx, sy = ox + M + 36, oy + 30
    W = sx + SW + 24
    Hh = oy + M + 40
    s = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {Hh}" width="{W}" height="{Hh}" {FONT}>',
         '<defs><marker id="arr" markerWidth="8" markerHeight="8" refX="6" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 Z" fill="#2b3136"/></marker></defs>',
         f'<rect width="{W}" height="{Hh}" fill="#e9ecee"/>',
         text(ox, 34, "Part C: the start valley, 1 km across, sub-biomes placed by their rules (seed 1)", 22, weight="700", halo=False),
         text(ox, 60, "River traced down the low line into the big pond at the spawn. Numbers = rows of the list. Height lines every 10 m. North up.", 16, fill=MID, halo=False),
         text(ox, 82, "Sketch generator, not the game's code. Trees drawn sparser than real (real burned trunks stand 6-10 m apart).", 16, fill=MID, halo=False)]
    s.append(draw_map(g, T, ox, oy, M, True))
    # right column: seed 2 + legend
    s.append(text(sx, sy - 10, "Seed 2 (small): same rules, other valley", 18, weight="700", halo=False))
    s.append(draw_map(g2, T2, sx, sy, SW, False))
    ly = sy + SW + 44
    s.append(text(sx, ly, "Sub-biomes", 18, weight="700", halo=False))
    st = stats(g)
    for i, c in enumerate(ORDER):
        y = ly + 26 + i * 27
        s.append(f'<rect x="{sx}" y="{y - 12}" width="30" height="18" fill="{hexc(TINT[c])}" stroke="#8a939a"/>')
        s.append(text(sx + 40, y + 2, f"{SUBS[c]}  ({st[c]:.0f} % of seed 1)", 15, halo=False))
    y = ly + 26 + 7 * 27 + 10
    s.append(text(sx, y, "Marks", 18, weight="700", halo=False))
    marks = [
        (f'<circle cx="{sx + 15}" cy="@y" r="2" fill="{DARK}"/><circle cx="{sx + 24}" cy="@y" r="2" fill="{DARK}"/>', "burned standing dead (23)"),
        (f'<circle cx="{sx + 15}" cy="@y" r="3.2" fill="#56625a"/><circle cx="{sx + 24}" cy="@y" r="3.2" fill="#56625a"/>', "live spruce (26)"),
        (f'<circle cx="{sx + 15}" cy="@y" r="2.6" fill="#7a857d"/>', "stunted bog pine (31)"),
        (f'<circle cx="{sx + 15}" cy="@y" r="2.6" fill="#ffffff" stroke="#8a939a"/>', "rime-ghost spruce (32)"),
        (f'<path d="M{sx + 9},@y2 l1.5,-4 l1.5,4 l1.5,-4 l1.5,4 l1.5,-4 l1.5,4" fill="none" stroke="#5f686f"/>', "willow (29)"),
        (f'<line x1="{sx + 4}" y1="@y" x2="{sx + 30}" y2="@y" stroke="#5f686f" stroke-width="3.5"/>', "cut bank (5)"),
        (f'<line x1="{sx + 4}" y1="@y" x2="{sx + 30}" y2="@y" stroke="{DARK}" stroke-width="1.4" stroke-dasharray="1 5" stroke-linecap="round"/>', "wolf trail along the river (37)"),
        (f'<path d="M{sx + 11},@y2 m0,-5 l8,6 m-8,0 l8,-6 m-9,3 h10" stroke="{DARK}" stroke-width="1.3"/>', "fallen-log tangle (24)"),
    ]
    for i, (sym, lb) in enumerate(marks):
        yy = y + 26 + i * 25
        s.append(sym.replace("@y2", str(yy + 2)).replace("@y", str(yy)))
        s.append(text(sx + 40, yy + 5, lb, 15, halo=False))
    s.append("</svg>")
    print("seed", seeds[0], {c: round(v) for c, v in st.items()}, "first island", round(float(np.hypot(*(g['first'] - g['spawn'])))))
    print("things:", {k_: len(v) for k_, v in T.items() if not isinstance(v, np.ndarray)})
    return "\n".join(s), W, Hh


# =============================================================================
# page
# =============================================================================
def list_html():
    rows = []
    grp = None
    for i, (gname, name, looks, subs, common, size, reads, src, ic) in enumerate(ROWS, 1):
        if gname != grp:
            rows.append(f'<tr class="grp"><td colspan="8">{esc(gname)}</td></tr>')
            grp = gname
        isvg = f'<svg viewBox="0 0 34 30" width="34" height="30" style="border:none">{icon(ic, 17, 15, 1.0)}</svg>'
        subtxt = "all" if subs == "all" else ", ".join(f'<span title="{SUBS[c]}">{c}</span>' for c in subs.split())
        srct = {"study": "from the study", "add": "my addition", "guess": "my guess"}[src]
        rows.append(f'<tr><td class="n">{i}</td><td>{isvg}</td><td><b>{esc(name)}</b><br><span class="lk">{esc(looks)}</span></td>'
                    f'<td>{subtxt}</td><td>{esc(common)}</td><td>{esc(size)}</td><td>{esc(reads)}</td><td class="src {src}">{srct}</td></tr>')
    return "\n".join(rows)


def rules_html():
    out = []
    for c in ORDER:
        lis = "".join(f"<li>{esc(l)}</li>" for l in RULES[c])
        out.append(f'<div class="card"><h3><span class="sw" style="background:{hexc(TINT[c])}"></span>{c}: {esc(SUBS[c])}</h3><ul>{lis}</ul></div>')
    return "\n".join(out)


HEAD = """<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8"><title>Land rules v02</title>
<style>
body { margin:0; background:#e9ecee; color:#2b3136; font-family:"Segoe UI", Arial, sans-serif; }
.wrap { max-width:1500px; margin:0 auto; padding:18px 14px 40px; }
h1 { font-size:24px; margin:0 0 4px; } h2 { font-size:20px; margin:30px 0 8px; } h3 { font-size:17px; margin:0 0 6px; }
.sub { font-size:16px; color:#5a646c; margin:0 0 10px; }
table { border-collapse:collapse; width:100%; font-size:15px; background:#f4f6f7; }
th, td { text-align:left; padding:4px 7px; border-bottom:1px solid #d3d9dd; vertical-align:middle; }
th { background:#dde2e6; position:sticky; top:0; }
tr.grp td { background:#cfd6db; font-weight:700; font-size:16px; }
td.n { color:#5a646c; width:26px; } .lk { color:#4a535a; }
td.src { white-space:nowrap; font-size:14px; } td.src.add { color:#2f4d63; } td.src.guess { color:#8a4308; }
.cards { display:grid; grid-template-columns:repeat(auto-fill,minmax(440px,1fr)); gap:12px; }
.card { background:#f4f6f7; border:1px solid #c3cad0; border-radius:6px; padding:10px 14px; }
.card li { font-size:15px; margin-bottom:4px; } .card ul { margin:0; padding-left:18px; }
.sw { display:inline-block; width:18px; height:14px; border:1px solid #8a939a; margin-right:8px; vertical-align:-1px; }
.note { background:#f4f6f7; border-left:4px solid #9aa4ab; padding:8px 12px; font-size:15px; }
svg.map { width:100%; height:auto; border:1px solid #c3cad0; border-radius:6px; display:block; }
</style></head><body><div class="wrap">
<h1>Land rules v02: the start valley as a real biome</h1>
<p class="sub">Level Designer, Tue 15 Dec 2026, job LAND-RULES-2. A winter burned northern river valley: what it holds (A), its sub-biomes and their rules (B), and a 1 km map made by those rules (C). The beat is left out on purpose (one note at the end). Made by <code>tools/level/ld_land_rules_v02.py</code>, a sketch generator, not game code.</p>
"""


def write_page(svg_map, Wm, Hm):
    h = HEAD
    h += "<h2>Part A: what the valley holds</h2>"
    h += ('<p class="sub">Sub-biome letters: ' + "; ".join(f"<b>{c}</b> {esc(SUBS[c])}" for c in ORDER) +
          '. "Reads from" = how far away you can make it out in the 38 m starter fog: dark tall things read at the fog edge, white low things only up close. '
          'Rows marked "from the study" are on the REF-2 photo board; "my addition" is real-world knowledge; people traces are my guess.</p>')
    h += ('<table><tr><th>#</th><th></th><th>Thing, and what it looks like in snow</th><th>Sub-biome</th><th>How common</th><th>Size</th>'
          '<th>Reads from (38 m fog)</th><th>Source</th></tr>' + list_html() + "</table>")
    n_study = sum(r[7] == "study" for r in ROWS); n_add = sum(r[7] == "add" for r in ROWS); n_g = sum(r[7] == "guess" for r in ROWS)
    h += f'<p class="sub">{len(ROWS)} rows: {n_study} from the study, {n_add} my additions, {n_g} people traces (my guess).</p>'
    h += "<h2>Part B: seven sub-biomes and their rules</h2>" + f'<div class="cards">{rules_html()}</div>'
    h += ('<p class="sub" style="margin-top:10px">Priority where rules overlap: water, then river edge, ravine, valley side, wet flats, spruce island, open bog, and burned forest last (the default). '
          'Wind direction and every distance are start values, my guesses unless the row says "from the study".</p>')
    h += "<h2>Part C: the map</h2>" + svg_map.replace("<svg ", '<svg class="map" ', 1).replace(f'width="{Wm}" height="{Hm}"', "", 1)
    h += f'<h2>Later: the beat</h2><p class="note">{esc(BEAT_NOTE)}</p>'
    h += "</div></body></html>"
    with open(os.path.join(OUT, "land_rules_v02.html"), "w", encoding="utf-8") as f:
        f.write(h)


def shoot(html_path, png_path, W, H):
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", f"--window-size={W},{H}",
                    f"--screenshot={png_path}", "file:///" + html_path.replace("\\", "/")], check=True,
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=180)


def main():
    os.makedirs(OUT, exist_ok=True)
    svg, W, H = picture_map()
    sp = os.path.join(OUT, "land_rules_v02_map.svg")
    with open(sp, "w", encoding="utf-8") as f:
        f.write(svg)
    v1.render_png(sp, os.path.join(OUT, "land_rules_v02_map.png"), W, H)
    os.remove(sp)
    write_page(svg, W, H)
    print("wrote land_rules_v02.html + land_rules_v02_map.png")


if __name__ == "__main__":
    main()
