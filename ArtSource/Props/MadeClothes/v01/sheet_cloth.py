# ART-CLOTH-1: the numbers and the one sheet.      python sheet_cloth.py <scratch folder with d/ w/ f/> <out folder>
import sys, json, numpy as np; from PIL import Image, ImageDraw, ImageFont
S, O = sys.argv[1:3]; im = lambda p: Image.open(f"{S}/{p}.png").convert("RGB"); A = lambda p: np.asarray(im(p)).astype(float); N = {}
warm = lambda a: (a[..., 0]-a[..., 2])                                # everything else in the fog is grey or blue: red minus blue is the cloth's own mark
for ps in ("Slumped", "Side"):
    for d in (10, 30):
        z = A(f"d/{ps}_-_{d}")
        for k in "0ABC": a = A(f"d/{ps}_{k}_{d}"); m = (warm(a) > 12) & (abs(a-z).sum(2) > 18); ys, xs = np.nonzero(m); N[f"{ps} {k} {d} m"] = dict(pixels=int(m.sum()), warmth=round(float(warm(a)[m].mean()), 1) if m.any() else 0, high=int(np.ptp(ys))+1 if m.any() else 0)
for ps in ("Slumped", "Side"):                                          # after the search: the roll and its teal light
    for d in (10, 30): z = A(f"d/{ps}_-_{d}"); a = A(f"d/{ps}_D_{d}"); c = abs(a-z).sum(2) > 18; N[f"{ps} after the search {d} m"] = dict(ochre_pixels=int((c & (warm(a) > 12)).sum()), teal_pixels=int((c & (warm(a) < -14)).sum()))
for k in range(4): a = A(f"f/fog_idle_{k}"); m = (warm(a) > 12); m[:270] = 0; N[f"behind him, {k}"] = dict(ochre_pixels=int(m.sum()))
lum = lambda a: a @ np.array([.2126, .7152, .0722])
for q in ("night", "lamp"):                                             # at night: how many pixels change at all, and how warm they are
    for d in ((10, 30) if q == "night" else (4, 10)):
        z = A(f"d/{q}_-_{d}")
        for k in "0ABC": a = A(f"d/{q}_{k}_{d}"); m = (abs(a-z).sum(2) > 18) & (warm(a) > 12); N[f"{q} {k} {d} m"] = dict(ochre_pixels=int(m.sum()), any_change=int((abs(a-z).sum(2) > 18).sum()))
json.dump(N, open(O+"/numbers.json", "w"), indent=1); [print(k, v) for k, v in N.items()]
F = lambda s, b=0: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); W = 2400; Z = Image.new("RGB", (W, 6900), (38, 40, 43)); D = ImageDraw.Draw(Z)
T = lambda x, y, s, z=24, b=0, c=(226, 226, 222): D.text((x, y), s, font=F(z, b), fill=c)
def pic(p, box, x, y, w, h, rs=1): a = im(p); a = a.crop(box) if box else a; Z.paste(a.resize((w, h), rs), (x, y))
T(30, 22, "ART-CLOTH-1   the cloth on the dead, and the clothes made from it", 42, 1); T(30, 76, "Blender, not the game. Game camera and day fog, copied by value. Distances are from the player; the camera stands 1.85 m farther back.", 24)
y = 128; T(30, y, "(a) What tells him to search a body.  Left to right: near  |  10 m  |  30 m, the same man sitting  |  10 m  |  30 m, the man on his side", 28, 1); y += 48; h = 330
for k, t in (("0", "NOW: the ochre box in the game"), ("A", "A  Blanket pulled over him"), ("B", "B  Blanket tied to a strut beside him"), ("C", "C  Strips on neck, arm and shin")):
    T(30, y, t, 26, 1); y += 36; pic(f"d/Slumped_{k}_close", (500, 110, 1400, 926), 30, y, 364, h)
    x = 404
    for ps in ("Slumped", "Side"):
        pic(f"d/{ps}_{k}_10", (710, 370, 1190, 700), x, y, 480, h); x += 490; pic(f"d/{ps}_{k}_30", (820, 330, 1060, 495), x, y, 480, h, 0); x += 500
    y += h+14
T(30, y, "10 m = the real pixels of a 1920 picture.   30 m = the same, enlarged two times so that it can be judged here.", 22, 0, (190, 190, 186)); y += 50
T(30, y, "(b) The made clothes (coat + 3 cloth), front and back with the pack", 28, 1); y += 46
for i, t in enumerate(("BEFORE: only the coat", "1  Bound", "2  Mantle", "3  Blanket")): T(30+i*590, y, t, 26, 1)
y += 38
for a in (20, 160):
    for i in range(4): pic(f"w/idle_{i}_{a}", (60, 130, 500, 720), 30+i*590, y, 580, 778)
    y += 788
Z = Z.crop((0, 0, W, y+2950)); D = ImageDraw.Draw(Z); T(30, y+4, "From the game's own camera, a body with blanket A 10 m ahead", 26, 1); y += 44
for i in range(4): pic(f"f/fog_idle_{i}", (530, 380, 1130, 1080), 30+i*590, y, 580, 677)
y += 700
T(30, y, "After the search (my proposal): the body lies bare, the cloth lies beside him with the approved low teal light. Near, 10 m enlarged 2.4 times, near, 10 m enlarged 2.4 times", 26, 1); y += 40; x = 30
for ps in ("Slumped", "Side"):
    pic(f"d/{ps}_D_close", (500, 110, 1400, 926), x, y, 580, 526); x += 590; pic(f"d/{ps}_D_10", (790, 390, 1030, 608), x, y, 580, 526, 0); x += 590
y += 540; T(30, y, "The same at 30 m, enlarged 2.4 times: before and after, sitting; before and after, on his side", 26, 1); y += 40; x = 30
for ps in ("Slumped", "Side"):
    for k in "AD": pic(f"d/{ps}_{k}_30", (820, 330, 1060, 495), x, y, 580, 399, 0); x += 590
y += 413; T(30, y, "My own Blender night, not the game's. A small warm lamp at the player, 4 m from the body: now, A, B, C (the lamp is a stand-in)", 26, 1); y += 40
for i, k in enumerate("0ABC"): pic(f"d/lamp_{k}_4", (560, 280, 1360, 880), 30+i*590, y, 580, 435)
y += 445; T(30, y, "The same Blender night, 10 m, no lamp: now, A, B, C", 26, 1); y += 40
for i, k in enumerate("0ABC"): pic(f"d/night_{k}_10", (710, 370, 1190, 700), 30+i*590, y, 580, 399)
y += 409; Z = Z.crop((0, 0, W, y+10)); Z.save(O+"/sheet.jpg", quality=90); print(Z.size)
R = Image.new("RGB", (6*400, 572)); [R.paste(im(f"w/run_{k}_{a}").resize((400, 572)), ((i*3+j)*400, 0)) for i, a in enumerate((20, 160)) for j, k in enumerate((1, 2, 3))]; R.save(O+"/run.jpg", quality=88)
