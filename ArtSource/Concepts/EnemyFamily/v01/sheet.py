"""Contact sheet to compare tries: python sheet.py <root> <out.jpg> <cols> <name> ..."""
import sys, os, glob; from PIL import Image, ImageDraw
R, O, n = sys.argv[1], sys.argv[2], int(sys.argv[3]); P = [p for a in sys.argv[4:] for p in sorted(glob.glob(f"{R}/{a}_[0-9]/out.png"))]; W = 1980//n; I = []
for p in P: i = Image.open(p).convert("RGB"); i = i.resize((W, round(i.height*W/i.width)), Image.LANCZOS); ImageDraw.Draw(i).text((6, 4), os.path.basename(os.path.dirname(p)), (255, 60, 60)); I.append(i)
rows = [I[k:k+n] for k in range(0, len(I), n)]; H = sum(max(i.height for i in r)+4 for r in rows); c = Image.new("RGB", (n*W, H)); y = 0
for r in rows:
    for k, i in enumerate(r): c.paste(i, (k*W, y))
    y += max(i.height for i in r)+4
c.save(O, quality=90); print(O, c.size, len(P))
