# MOB-LOOK-6b v08b: sole outline PNG + ground pressure from sole_v08b.json. usage: python sole_png8b.py <dir> [mass_kg]
import sys, json, math
from PIL import Image, ImageDraw, ImageFont
D = sys.argv[1]; MASS = float(sys.argv[2]) if len(sys.argv) > 2 else 60.0
J = json.load(open(D + "/sole_v08b.json")); P = [p["pts_mm"] for p in J["contact_polys"]]
def area(pts): return abs(sum(pts[i][0] * pts[(i + 1) % len(pts)][1] - pts[(i + 1) % len(pts)][0] * pts[i][1] for i in range(len(pts)))) / 2
A = sum(area(p) for p in P) / 1e6; xs = [x for p in P for x, _ in p]; ys = [y for p in P for _, y in p]
W, L = max(xs) - min(xs), max(ys) - min(ys); F = MASS * 9.81
kpa1, kpa2 = F / A / 1000, F / (2 * A) / 1000
S, M = 2.2, 60; im = Image.new("RGB", (int(W * S) + 2 * M + 260, int(L * S) + 2 * M), (236, 236, 232)); d = ImageDraw.Draw(im)
try: fn = ImageFont.truetype("arial.ttf", 18)
except Exception: fn = ImageFont.load_default()
tx = lambda x, y: (M + (x - min(xs)) * S, M + (y - min(ys)) * S)
for p in P: d.polygon([tx(x, y) for x, y in p], fill=(150, 152, 156), outline=(30, 30, 30))
ox, oy = tx(0, 0); d.ellipse((ox - 6, oy - 6, ox + 6, oy + 6), outline=(200, 60, 20), width=3)
d.text((M, 15), "front (robot faces this way)", fill=(0, 0, 0), font=fn)
c = M + W * S + 30; t = [f"Left sole, from below", f"{W:.0f} x {L:.0f} mm", f"area {A * 1e4:.0f} cm2", f"mass {MASS:.0f} kg (assumed)",
    f"{kpa2:.1f} kPa on two feet", f"{kpa1:.1f} kPa on one foot", "", "orange ring = ankle axis", "human boot ~ 16-20 kPa", "snowshoe ~ 3-5 kPa"]
for i, s in enumerate(t): d.text((c, M + i * 26), s, fill=(0, 0, 0), font=fn)
im.save(D + "/sole_outline.png"); json.dump({"area_m2": round(A, 5), "width_mm": round(W), "length_mm": round(L), "mass_kg": MASS, "kpa_two_feet": round(kpa2, 1), "kpa_one_foot": round(kpa1, 1)}, open(D + "/pressure_v08b.json", "w"), indent=1)
print("PRESSURE", round(W), round(L), round(A * 1e4), "cm2", round(kpa2, 1), round(kpa1, 1))
