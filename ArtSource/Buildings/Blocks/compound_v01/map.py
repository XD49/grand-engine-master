# a quick flat map of one compound, for the eye: python -B map.py <seed> <out.png>
import sys; import compound as c; from PIL import Image, ImageDraw
W = c.make(int(sys.argv[1]))[0]; x0, y0, x1, y1 = W.P["box"]; x0, y0, x1, y1 = x0-20, y0-20, x1+20, y1+20; k = 5; im = Image.new("RGB", ((x1-x0)*k, (y1-y0)*k), (225, 228, 232)); d = ImageDraw.Draw(im); top = {}
for x, y, z in W.G: top[x, y] = max(top.get((x, y), -9), z)
for (x, y), z in top.items(): v = 200 if z < 0 else max(30, 170-z*9); d.rectangle(((x-x0)*k, (y1-y)*k, (x-x0+1)*k-1, (y1-y+1)*k-1), fill=(v, v, v) if z >= 0 else (170, 185, 200))
for (a, b), p in W.route.items():
    l = next(l for l in W.P["L"] if (l.A, l.B) == (a, b)); [d.ellipse(((q[0]-x0)*k, (y1-q[1])*k, (q[0]-x0+1)*k, (y1-q[1]+1)*k), fill=(200, 60, 20)) for q in (l.cell(*u) for u in p)]
for n, r in W.name.items(): d.text((((r[0]+r[2])/2-x0)*k-15, (y1-(r[1]+r[3])/2)*k), f"{n}", fill=(255, 210, 60), stroke_width=2, stroke_fill=(0, 0, 0))
for n, (q, h) in W.gate.items(): d.text(((q[0]-x0)*k-8, (y1-q[1])*k), n, fill=(0, 80, 255), stroke_width=2, stroke_fill=(255, 255, 255))
for s in W.sense: d.ellipse(((s[1]-x0-1)*k, (y1-s[2]-1)*k, (s[1]-x0+2)*k, (y1-s[2]+2)*k), fill=dict(lamp=(255, 140, 0), eye=(200, 0, 0), ear=(0, 140, 200))[s[0]])
im.save(sys.argv[2])
