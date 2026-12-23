# the one small texture for all kindling pieces: 64 x 64, four strips of 16 px.  python make_tex.py
# strip 0 twig bark, 1 birch-like bark outside, 2 bark inside, 3 fresh shaving;  u runs along the piece
import random, os; from PIL import Image
random.seed(5); im = Image.new("RGB", (64, 64)); c = lambda v: max(0, min(255, int(v)))
BASE = [(96, 74, 56), (92, 86, 82), (150, 98, 60), (206, 174, 126)]
for s, (r, g, b) in enumerate(BASE):
    row = [random.uniform(.86, 1.12) for _ in range(16)]
    for y in range(16):
        for x in range(64):
            k = row[y]*random.uniform(.94, 1.06)
            if s == 0 and (x*7+y*3) % 23 == 0: k *= .62
            if s == 1 and (x//5*13+y*5) % 11 < 2: k *= .5
            if s == 3: k *= 1-.18*(y in (0, 15))
            im.putpixel((x, 63-(s*16+y)), (c(r*k), c(g*k), c(b*k)))
im.save(os.path.dirname(os.path.abspath(__file__))+"/Kindling_64.png")
