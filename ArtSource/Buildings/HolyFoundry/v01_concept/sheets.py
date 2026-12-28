# Puts the six pages together: python sheets.py renders_folder out_folder
import sys, json; from PIL import Image, ImageDraw, ImageFont; from post import post
S, R = sys.argv[1]+"/", sys.argv[2]+"/"; F = lambda n, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), n); INK, SUB, BG = (28, 31, 36), (84, 90, 98), (226, 228, 231)
def sheet(title, sub, rows, out, w=1920):                              # rows: (picture, label or None)
    ims = [(i.resize((w, round(i.height*w/i.width)), Image.LANCZOS) if i.width != w else i, l) for i, l in rows]; H = 104+sum(i.height+(50 if l else 0)+10 for i, l in ims); c = Image.new("RGB", (w, H), BG); d = ImageDraw.Draw(c); d.text((28, 14), title, INK, F(38, True)); d.text((28, 62), sub, SUB, F(22)); y = 104
    for i, l in ims:
        if l: d.text((28, y+8), l[0], INK, F(26, True)); d.text((40+d.textlength(l[0], F(26, True)), y+12), l[1], SUB, F(22)); y += 50
        c.paste(i, (0, y)); y += i.height+10
    c.save(R+out, quality=88); print(out, c.size)
T = {"comb": ("A. The Comb.", "Pipes stepped up the whole face, longest in the middle, like an organ."), "hoop": ("B. The Hoop.", "One hoop, 520 m across, stands in the saddle against the sky."), "root": ("C. The Root.", "A wall closes the foot; five mains climb out of it to the light.")}
for n, t in (("", "by day, in fog"), ("_n", "by night")): sheet(f"1. The foundry on the mountain, {t}", "Concept, Blender. Seen from the valley floor, 2 to 3 km from the works. The mountain and the summit light are the same in all three.", [(post(f"{S}1_{k}{n}.png", 3, .45, .8), T[k]) for k in T], f"1_silhouettes_{'night' if n else 'day'}.jpg")
for n, o, t, s, sn in (("2", "2_gate", "2. The gate at the foot, from the dead front", "Concept, Blender. The gate is 74 m high. The dead lie thickest on one line about 40 m short of it.", .5), ("3", "3_dead_front", "3. The dead front", "Concept, Blender. Each group lies where something stopped it: the cold, the wire, the one gap, a burned walker.", .5), ("4", "4_active_base", "4. An active base", "Concept, Blender. Night. The works run and the finished bodies stand in ranks.", .7), ("5", "5_dormant_base", "5. The same base, dormant", "Concept, Blender. Day. The same pieces in the same places, frozen and dark.", .7)): sheet(t, s, [(post(f"{S}{n}.png", int(n), sn), None)], o+".jpg")
N = dict(gate="Gate", stack="Stack", crane="Crane arm", pylon="Pylon", furnace="Furnace", wall="Wall", bridge="Overhead rail", shrine="Shrine niche", cables="Cable run", pipe="Main pipe", lamp="Lamp", mule="Carrier", strider="Walker"); k = 1; rows = []
for t in "ab":
    i = post(f"{S}6{t}.png", 6, .12, .8); h = round(i.height*1920/i.width); i = i.resize((1920, h), Image.LANCZOS); c = Image.new("RGB", (1920, h+74), BG); c.paste(i, (0, 0)); d = ImageDraw.Draw(c)
    for n, x, y, (a, b, z), f in json.load(open(f"{S}6{t}.json")): hu = n in ("mule", "strider"); l = N[n] if hu else f"{k}  {N[n]}"; k += not hu; d.text((x*1920, h+8), l, INK, F(23, True), anchor="ma"); d.text((x*1920, h+38), f"{z:.0f} m high" if z > 9.5 else f"{z:.1f} m high", SUB, F(19), anchor="ma")
    rows.append((c, ("The great pieces.", "A dead soldier sits by the gate and by the furnace for size.") if t == "a" else ("The small pieces.", "The last two are the humans' machines, not the faith's.")))
sheet("6. The kit: eleven pieces that build a post, a base or the great site", "Concept, Blender. Blocks with borrowed game textures, not models for the game.", rows, "6_kit.jpg")
