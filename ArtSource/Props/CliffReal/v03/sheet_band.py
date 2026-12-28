# python sheet_band.py <folder with the stills> <out.jpg>
import sys, os; from PIL import Image, ImageDraw, ImageFont
S, O = sys.argv[1:3]; H = os.path.dirname(os.path.abspath(__file__)); F = ImageFont.truetype("arial.ttf", 22); old = Image.open(H+"/../../../../reports/art/art-cliff-real-2/sheet.jpg").crop((960, 540, 1920, 1080))
L = [("wide", "Wide view, day fog"), ("wide_clear", "The same on a clear day"), (old, "BEFORE: the picture he answered, clear"), ("far300_clear", "NOW: the same place, clear"), ("marked_valley", "The two paths, marked with orange dots"), ("marked_above", "The same paths from above"), ("walk05", "Walking up path 1, half way, day fog"), ("walk02", "Path 1, lower down"), ("far150_clear", "100 to 135 m, clear"), ("near50_clear", "About 50 m, clear"), ("sameCorner", "The repeat: one of the eight shapes, painted orange"), ("walk16", "Path 2, new rocks with a level foot. The near one still narrows")]
s = Image.new("RGB", (1920, 540*6+44)); d = ImageDraw.Draw(s); d.text((8, 9), "ART-CLIFF-REAL-3.  Every picture on this sheet is from Blender, not the game. This land is not in the game yet.", (255, 255, 255), F)
for i, (n, t) in enumerate(L):
    p = (i%2*960, i//2*540+44); s.paste((n if not isinstance(n, str) else Image.open(f"{S}/{n}.png")).convert("RGB").resize((960, 540)), p); d.rectangle((*p, p[0]+d.textlength(t, F)+14, p[1]+32), fill=(18, 18, 18)); d.text((p[0]+7, p[1]+4), t, (255, 255, 255), F)
s.save(O, quality=88)
