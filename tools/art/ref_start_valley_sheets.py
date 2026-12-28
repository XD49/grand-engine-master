# REF-2: renders the 54 picks of start_valley_v01 as 9 offline JPG contact sheets (one per section) for phone reading.
# Usage (repo root): python -I -X utf8 tools/art/ref_start_valley_sheets.py
import io, os, sys, time, textwrap, urllib.request, importlib.util
from PIL import Image, ImageDraw, ImageFont
spec = importlib.util.spec_from_file_location("pg", "tools/art/ref_start_valley_page.py")
src = open("tools/art/ref_start_valley_page.py", encoding="utf-8").read().split("out = [")[0]
g = {}; exec(src, g)  # S, P, picks only (no page write)
S, P, picks = g["S"], g["P"], g["picks"]
OUT = "ArtSource/Board/Reference/start_valley_v01_sheets"; os.makedirs(OUT, exist_ok=True)
UA = {"User-Agent": "RefBoardBuilder/1.0 (reference board; contact via project)"}
W, COLS, PAD, TW, TH = 1600, 3, 16, 512, 360
fT = ImageFont.truetype("arialbd.ttf", 34); fS = ImageFont.truetype("arial.ttf", 20); fC = ImageFont.truetype("arial.ttf", 19); fK = ImageFont.truetype("arial.ttf", 14)
def fetch(u):
    for k in range(4):
        try: return urllib.request.urlopen(urllib.request.Request(u, headers=UA), timeout=40).read()
        except Exception: time.sleep(8 + 8 * k)
    raise RuntimeError(u)
for n, (k, title, say, caps) in enumerate(S, 1):
    sayl = textwrap.wrap(say, 120); head = 70 + 26 * len(sayl) + 10
    cells = []
    for ref, cap in zip(picks[k], caps):
        p, sec, j = ref.split("."); c = P[p][sec][int(j)]
        im = Image.open(io.BytesIO(fetch(c["thumb"].replace("/960px-", "/960px-")))).convert("RGB")
        r = max(TW / im.width, TH / im.height); im = im.resize((round(im.width * r), round(im.height * r)), Image.LANCZOS)
        x0, y0 = (im.width - TW) // 2, (im.height - TH) // 2; im = im.crop((x0, y0, x0 + TW, y0 + TH))
        cl = textwrap.wrap(cap, 46); cred = f"{(c['artist'] or 'unknown')[:40]}, {c['lic']}, Wikimedia Commons"
        cells.append((im, cl, cred)); time.sleep(0.4)
    rowh = [TH + 14 + 24 * max(len(cells[i][1]) for i in range(r0, min(r0 + COLS, len(cells)))) + 26 for r0 in range(0, len(cells), COLS)]
    H = head + sum(rowh) + PAD * (len(rowh) + 1)
    s = Image.new("RGB", (W, H), (29, 31, 34)); d = ImageDraw.Draw(s)
    d.text((PAD, 16), f"{n}. {title}", fill=(240, 240, 240), font=fT)
    for i, l in enumerate(sayl): d.text((PAD, 66 + 26 * i), l, fill=(185, 190, 198), font=fS)
    y = head + PAD
    for ri, r0 in enumerate(range(0, len(cells), COLS)):
        for ci, (im, cl, cred) in enumerate(cells[r0:r0 + COLS]):
            x = PAD + ci * (TW + 16); s.paste(im, (x, y))
            for li, l in enumerate(cl): d.text((x, y + TH + 8 + 24 * li), l, fill=(228, 230, 233), font=fC)
            d.text((x, y + TH + 10 + 24 * len(cl)), cred, fill=(130, 136, 144), font=fK)
        y += rowh[ri] + PAD
    s.save(f"{OUT}/{n:02d}_{k}.jpg", quality=86); print(n, k, flush=True)
