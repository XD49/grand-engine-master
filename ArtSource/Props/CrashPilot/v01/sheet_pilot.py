# python sheet_pilot.py <render folder> <fit folder> <report folder>
import sys; from PIL import Image, ImageDraw, ImageFont
P, F, O = sys.argv[1:]; f = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 24); W, H = 800, 450
def sheet(rows, name, w=W, h=H):
    o = Image.new("RGB", (w*max(map(len, rows)), (h+38)*len(rows)), (28, 28, 30)); d = ImageDraw.Draw(o)
    for j, r in enumerate(rows):
        for i, (p, t, *c) in enumerate(r):
            a = Image.open(p).convert("RGB"); a = a.crop(c[0]) if c else a; o.paste(a.resize((w, h), Image.LANCZOS), (i*w, j*(h+38)+38)); d.text((i*w+10, j*(h+38)+6), t, font=f, fill=(225, 225, 225))
    o.save(f"{O}/{name}.jpg", quality=88)
n = {"Sit": "A sits", "Seat": "B in his seat"}
for k in n: sheet([[(f"{P}/{k}_1_close.png", f"{n[k]}: with the suit. Blender, not the game"), (f"{P}/{k}_1_close2.png", "the same, from the side"), (f"{P}/{k}_0_close.png", "after the suit is taken")]], "look_"+k.lower())
sheet([[(f"{P}/Sit_20L.png", "A, 20 m, day fog, whole picture (Blender)"), (f"{P}/Sit_20L.png", "A, the middle third, made 3x bigger", (640, 360, 1280, 720))], [(f"{P}/Seat_20R.png", "B, 20 m, day fog, whole picture (Blender)"), (f"{P}/Seat_20R.png", "B, the middle third, made 3x bigger", (640, 360, 1280, 720))]], "fog_20m")
sheet([[(f"{P}/{k}_nmast.png", f"{n[k]}: only the mast lamp, brighter than real"), (f"{P}/{k}_nclose.png", "a small lamp held 2 m from him"), (f"{P}/{k}_n20.png", "the same small lamp, from 20 m, 3x bigger", (640, 360, 1280, 720))] for k in n], "night")
T = [("tpose_1", "T pose"), ("idle_1", "idle"), ("aim_1", "aiming"), ("run_1", "run"), ("crouch_1", "crouch walk"), ("sprint_1", "sprint")]
sheet([[(f"{F}/idle_0_{a}.png", "bare body")]+[(f"{F}/{q}_{a}.png", t) for q, t in T] for a in (25, 180, 300)], "suit", 340, 405)
