# Lays the 128 px pictures over the coder's 7 x 2 trial wall in metres, the way the game should map them.  Used by relight_unity.py and render_gamewall.py.
# Wall: between the posts 5.5 m wide, 1.875 m high. Posts: 0.5 x 0.5 x 2.0 m, middles at x = -3 and +3.
import os, numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); PX = 80; TILE = 1.6
def lin(a): return np.where(a <= .04045, a/12.92, ((a+.055)/1.055)**2.4)
def srgb(a): a = np.clip(a, 0, 1); return np.where(a <= .0031308, a*12.92, 1.055*a**(1/2.4)-.055)
def tex(folder, name): return np.asarray(Image.open(f"{folder}/128/{name}.png").convert("RGB"), float)/255
def take(t, u, v):                                                     # smooth sampling, repeats; v goes up
    n = t.shape[0]; x = np.asarray(u)*n-.5; y = (1-np.asarray(v))*n-.5; x0 = np.floor(x).astype(int); y0 = np.floor(y).astype(int); fx = (x-x0)[..., None]; fy = (y-y0)[..., None]; g = lambda a, b: t[b % n, a % n]
    return (g(x0, y0)*(1-fx)+g(x0+1, y0)*fx)*(1-fy)+(g(x0, y0+1)*(1-fx)+g(x0+1, y0+1)*fx)*fy
def plate(folder, state, x, y, rule):                                  # x, y in metres on the wall; returns colour (linear), metal, rough, normal
    n = "IndustrialPlate_"+state; u, v = x/TILE, y/TILE; c = lin(take(tex(folder, n+"_colour"), u, v)); m, r = (take(tex(folder, f"{n}_{k}"), u, v)[..., 0] for k in ("metal", "rough")); nm = take(tex(folder, n+"_normal"), u, v)
    if rule:
        w = take(tex(folder, "IndustrialWall_macro"), x/7.3, y/7.3); c = c*(.78+.44*w[..., :1]); r = np.clip(r+.30*w[..., 1]-.15, 0, 1)
        if state == "Frosted": l = take(tex(folder, n+"_snowledge"), u, v)[..., 0]; s = np.clip((w[..., 2]+.35*l-.82)*9, 0, 1)*l; c = c*(1-s[..., None])+np.array((.56, .60, .66))*s[..., None]; m = m*(1-s); r = r*(1-s)+.95*s
    return c, m, r, nm
def post(folder, state, x, y, face):                                   # x from the middle of the post face, face = 0, 1 or 2
    n = "IndustrialPost_"+state; u, v = (.2667+.5333*face+x)/TILE, y/TILE; c = lin(take(tex(folder, n+"_colour"), u, v)); m, r = (take(tex(folder, f"{n}_{k}"), u, v)[..., 0] for k in ("metal", "rough")); return c, m, r, take(tex(folder, n+"_normal"), u, v)
