# python sheet.py <old renders> <new renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
A, B, O = sys.argv[1:4]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 12000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
t("ART-ROCK-1b: no more white band at the foot", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Not in Unity yet.", "Snow is still painted on. It does not follow the game's own snow.", "The corner snow on the back of A is thin and straight, like a line.", "Sinking a rock hides the lowest part of this snow. See the end of the page.", "The foot is darker now, so the rocks look a little less snowed in."): t("-  "+s, 36)
y += 14
for n in ("A", "C", "B", "D", "E", "Low_A", "Low_B"):
    t(f"{n.replace('_', ' ')}:  old left, new right", 44)
    for v in ("front", "back"):
        for i, (D, g) in enumerate(((A, "old"), (B, "new"))): p = Image.open(f"{D}/{n}_{v}_day.png").convert("RGB").crop((0, 80, 1200, 780)).resize((714, 416), Image.LANCZOS); S.paste(p, (i*726, y)); d.text((i*726+14, y+8), f"{g}, "+("windward side" if v == "front" else "lee side"), (40, 42, 46), f(28))
        y += 428
t("New snow, rocks A to E sunk 0.4 m, the deepest case", 44)
for i, n in enumerate("ABCDE"): p = Image.open(f"{B}/{n}_sunk_day.png").convert("RGB").crop((0, 80, 1200, 780)).resize((714, 416), Image.LANCZOS); S.paste(p, (i % 2*726, y)); d.text((i % 2*726+14, y+8), n, (40, 42, 46), f(28)); y += 428*(i % 2 or i == 4)
S.crop((0, 0, W, y)).save(O); print(W, y)
