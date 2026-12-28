# Estimate of a new colour picture in the game's own light, without Unity.  python relight_unity.py <coder's stills> <out folder> [folder with 128/]
# The coder's "now" stills show the wall in ONE flat brown (sRGB .55 .42 .26, not metal), so brightness / brown = the light on each pixel. New picture x that light = the new wall.
# Day only: by the fire, bumps and shine matter too much. Matched on average to the coder's own dry plate; its bumps and exact shine are not in it.
import sys, os, numpy as np
from PIL import Image
from wall_maps import *
ST, O = sys.argv[1:3]; NEW = sys.argv[3] if len(sys.argv) > 3 else HERE; os.makedirs(O, exist_ok=True); BROWN = lin(np.array((.55, .42, .26))); W, H = 1280, 720; f = H/2/np.tan(np.radians(35)); ld = lambda n: lin(np.asarray(Image.open(f"{ST}/{n}.jpg").convert("RGB"), float)/255)
X, Y = np.meshgrid(np.arange(W)+.5-W/2, H/2-np.arange(H)-.5); a = np.arctan2(-.73, 3.0); dz = np.cos(a)*f-np.sin(a)*Y; dy = np.sin(a)*f+np.cos(a)*Y
def hit(z): k = z/dz; return X*k, 1.73+dy*k                            # where each pixel's ray meets an upright plane z metres ahead
day = ld("day_3m_now"); mask = day[..., 0] > 1.7*day[..., 2]; px, py = hit(2.9375); wx, wy = hit(3.0); on = (abs(px) > 2.75) & (abs(px) < 3.26) & (py < 2.02); 
def wall(state, rule):
    c, m, _, _ = plate(NEW, state, wx, wy, rule); c = c*(1-m[..., None]); q, m2, _, _ = post(NEW, state, np.where(px > 0, px-3, px+3), py, 0); q = q*(1-m2[..., None])
    return np.where(on[..., None], q, c)
import io, subprocess                                                    # the plate the stills were taken with, from that commit: the working copy has been replaced by newer pictures since
GIT = ["git", "-C", "D:/Game Dev/GE-raidfix"]; run = lambda *c, i=None: subprocess.run(GIT+list(c), input=i, capture_output=True, check=True).stdout
t = lambda n: np.asarray(Image.open(io.BytesIO(run("lfs", "smudge", i=run("show", "c4c982b62:GrandEngine/Assets/_Survival/Loop/Grid/MatTrial/"+n)))).convert("RGBA"), float)/255
old = lin(take(t("Plate_Dry_colour.png")[..., :3], wx/1.6, wy/1.6))*(1-take(t("Plate_Dry_mask.png")[..., :3], wx/1.6, wy/1.6)[..., :1]); part = np.zeros((H, W), bool); part[220:480, 420:980] = True
def rel(light, alb, x=1.):                                             # light from the green channel (brown paint tells little about blue); the small rest, shine and tint, comes from the coder's real dry plate
    n = ld(light+"_3m_now"); k = (n/BROWN)[..., 1:2]; rest = ld(light+"_3m_dry")[part].mean(0)-(k*old)[part].mean(0); return np.where(mask[..., None], (k*alb+rest)*x, n)
def out(n, a): Image.fromarray((srgb(a)*255+.5).astype("uint8")).save(f"{O}/{n}.png")
if __name__ == "__main__":
    mid = lambda a: [round(float(v)) for v in srgb(a[220:480, 420:980].mean((0, 1)))*255]
    for l in ("day", "blizzard"): print("check", l, "coder's dry plate, estimate", mid(rel(l, old)), "real", mid(ld(l+"_3m_dry")))
    for s in ("Dry", "Frosted"):
        for l in ("day", "blizzard"):
            r = rel(l, wall(s, 1)); out(f"{s}_{l}", r); print(s, l, "wall", mid(r))
    for k in (2, 3):
        for s in ("Dry", "Frosted"): r = rel("day", wall(s, 1), k); print("day, light on the wall x", k, s, mid(r)); out(f"{s}_day_x{k}", r)
