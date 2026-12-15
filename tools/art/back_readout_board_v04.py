# BACK-1 v04 sheet: E (v03) vs F = E + faint lit rim and top tick, normal and bad, night, blizzard, 1:1 pixels of a 1080p screen.
# Run (repo root): python -I -X utf8 tools/art/back_readout_board_v04.py
import importlib.util, random
from PIL import Image, ImageDraw, ImageFont
spec = importlib.util.spec_from_file_location("b3", "tools/art/back_readout_board_v03.py")
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); blizzard = g["blizzard"]; random.seed(11)
D = "ArtSource/Board/Cold/back_readout_v04"; fT = ImageFont.truetype("arialbd.ttf", 34); fS = ImageFont.truetype("arial.ttf", 21); fK = ImageFont.truetype("arial.ttf", 18)
SRC = {"E": "ArtSource/Board/Cold/back_readout_v03/renders/E", "F": D + "/renders/F"}
cells = [("E", "game_night", "E (v03), normal"), ("F", "game_night", "F = E + lit rim, normal"),
         ("E", "game_bad_night", "E (v03), BAD"), ("F", "game_bad_night", "F = E + lit rim, BAD")]
PAD, CWD, CH = 30, 400, 500
sheet = Image.new("RGB", (PAD * 2 + 4 * CWD + 3 * 20, 200 + CH + 120), (24, 26, 30)); d = ImageDraw.Draw(sheet)
d.text((PAD, 22), "BACK-1 v04: option E with a faint lit rim + top tick (F)", fill=(240, 240, 240), font=fT)
d.text((PAD, 72), "Night, blizzard painted on, 1:1 pixels of a 1080p screen, game follow camera.  Normal: life 70 % + food, warmth 45 %, stamina 30 %.  BAD: life 20 %, warmth 5 %, stamina 0.", fill=(170, 176, 186), font=fK)
d.text((PAD, 100), "Rim and tick are neutral grey light (no colour); the tick marks the top = full, so a short stub reads as 'little of a lot'.", fill=(170, 176, 186), font=fK)
x = PAD
for key, nm, lb in cells:
    im = Image.open(f"{SRC[key]}_{nm}.png").convert("RGB").resize((1920, 1080), Image.LANCZOS).crop((560, 520, 960, 1020))
    im = blizzard(im); sheet.paste(im, (x, 150)); im.save(f"{D}/{key}_{nm}_1to1.jpg", quality=90)
    d.rectangle([x, 150, x + 10 + 10 * len(lb), 176], fill=(0, 0, 0)); d.text((x + 5, 153), lb, fill=(220, 220, 220), font=fK); x += CWD + 20
d.text((PAD, 150 + CH + 16), "F: the empty length of both glasses now shows; at BAD the stubs sit at the bottom of two visible frames.", fill=(222, 224, 228), font=fS)
d.text((PAD, 150 + CH + 50), "Con: the rim adds two more faint lines to the back; if it is too bright it becomes the HUD meter A looked like.", fill=(150, 156, 166), font=fS)
sheet.save(f"{D}/back_readout_v04.png"); sheet.save(f"{D}/back_readout_v04.jpg", quality=88)
open("ArtSource/Board/Cold/back_readout_v04.html", "w", encoding="utf-8", newline="\n").write(
 "<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>BACK-1 v04</title>"
 "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}img{max-width:100%}.c{color:#9aa0aa}</style>"
 "<h1>BACK-1 v04: E with a faint lit rim + top tick (F)</h1><p class=c>Night, blizzard, 1:1 pixels of a 1080p screen. Left to right: E normal, F normal, E bad, F bad.</p>"
 "<img src='back_readout_v04/back_readout_v04.jpg'>")
print("ok")
