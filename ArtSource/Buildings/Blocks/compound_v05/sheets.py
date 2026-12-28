# the pages' sheets: python -B sheets.py <in> <out>. For each station: the row from outside, B and C from inside under it
import sys; from PIL import Image
S, O = sys.argv[1:]
for n in "BREAK POWER CAST MAKE STORE WAKE COLD WATCH".split():
    a = Image.open(f"{S}/{n}ALL_row_day.png").convert("RGB"); w, h = a.size; b = [Image.open(f"{S}/{n}{v}_in_day.png").convert("RGB").resize((w//2-4, int((w//2-4)*9/16))) for v in "BC"]; i = Image.new("RGB", (w, h+8+b[0].height)); i.paste(a, (0, 0)); [i.paste(q, (k*(w//2+4), h+8)) for k, q in enumerate(b)]; i.save(f"{O}/variants_{n.lower()}.jpg", quality=88)
