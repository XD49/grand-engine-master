# the picture for SNOW_Inside: 256 x 128 = 4 x 2 m = 64 pixels a metre. u = metres into the hull / 4, v = (x + 1) / 2. Alpha is a hard cut at 0.5.
import numpy as np, os; from PIL import Image; from scipy.ndimage import gaussian_filter as G, zoom
W, H = 256, 128; R = np.random.default_rng(7); n = lambda sy, sx: (lambda a: (a-a.mean())/a.std())(G(R.normal(size=(H, W)), (sy, sx)))
v, u = np.mgrid[0:H, 0:W]; y = (u+.5)/64; x = (H-1-v+.5)/64-1; r = y/3.6; s = np.clip(r*2.2, 0, 1); w = .42+.5*s*s*(3-2*s); a = (x-.5*np.maximum(r, 0)**1.5+.12)/w
streak, fine, blot = n(1.1, 9), n(.7, .9), n(5, 11); lane = n(2.2, 26)
d = 1.25-1.0*np.abs(a-.1)**1.8-1.15*np.clip(r, 0, 2)**1.5; cov = d+.08+.16*streak+.10*fine+.17*lane*np.clip(r*2, 0, 1); al = (cov > .42) & (np.abs(a) < .97) & (r < .985)
thick = np.clip((cov-.42)/.75, 0, 1); dirt = np.clip(.20+.15*blot+.12*streak+.45*(1-thick), 0, 1)[..., None]
snow, soot = np.array([178, 181, 184.]), np.array([98, 92, 84.]); c = snow*(1-dirt)+soot*dirt; c *= (1+.045*fine+.05*lane)[..., None]
g = R.random((H, W)); grit = (g > .965)[..., None]; c = np.where(grit, c*(.38+.25*R.random((H, W, 1))), c); rust = (g < .008)[..., None]; c = np.where(rust, [92, 62, 44], c)
print("mean of the snow part", c[al].mean(0).round()); Image.fromarray(np.dstack([np.clip(c, 0, 255), al*255]).astype("uint8")).save(os.path.dirname(os.path.abspath(__file__))+"/SnowInside_256.png")
