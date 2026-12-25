# Glow round the hot parts, falling snow, a little grain. python post.py in.png out.jpg seed snow(0-1) [glow]
import sys, numpy as np
from PIL import Image, ImageFilter, ImageDraw
def post(src, seed=1, snow=.5, glow=1., wind=.35):
    a = np.asarray(Image.open(src).convert("RGB")).astype(float)/255; H, W = a.shape[:2]; hot = np.clip(a-.45, 0, 1)*np.clip((a[..., :1]-a[..., 2:])*2.2-.35, 0, 1); im = Image.fromarray((np.clip(hot*1.6, 0, 1)*255).astype("uint8"))
    for r, k in ((H/140, .7), (H/40, .75), (H/11, .9)): a = 1-(1-a)*(1-np.clip(np.asarray(im.filter(ImageFilter.GaussianBlur(r))).astype(float)/255*k*glow, 0, 1))
    q = np.random.default_rng(seed)
    for n, s, al in ((int(900*snow), 1.0, .30), (int(240*snow), 1.9, .30), (int(38*snow), 4.2, .20)):
        l = Image.new("L", (W, H)); d = ImageDraw.Draw(l)
        for x, y, u in q.uniform(0, 1, (n, 3)): k = s*(.6+.8*u)*H/900; d.line((x*W, y*H, x*W+k*2.2*wind*4, y*H+k*1.6), fill=int(255*(.4+.6*u)), width=max(1, int(k)))
        m = np.asarray(l.filter(ImageFilter.GaussianBlur(s*.55))).astype(float)[..., None]/255*al; a = a*(1-m)+m*np.array((.86, .89, .93))
    a += q.normal(0, .011, a.shape[:2])[..., None]; return Image.fromarray((np.clip(a, 0, 1)*255).astype("uint8"))
if __name__ == "__main__": post(sys.argv[1], int(sys.argv[3]), float(sys.argv[4]), float(sys.argv[5]) if len(sys.argv) > 5 else 1.).save(sys.argv[2], quality=90)
