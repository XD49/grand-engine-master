"""Seizer REVISE explore (director 12-03): four-legged, dragon-like, plus two crab-claw arms. 3 variants side by side,
each with the Master (1.8 m) for scale. 2D only (Pillow), no GPU.

Run: python tools/art2d/compose_seizer_dragon_explore_v01.py
Inputs: reports/art/codex/codex_seizer_dragon{1,2,3}_artpass_v01.png (Codex base + Art pass v02, shrink 2).
Output: reports/board/img/Art - Seizer dragon explore v01.png (exits if it exists: keep every version).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "reports", "art", "codex")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Seizer dragon explore v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG, VIOLET = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36), (168, 108, 255)

V = [
    ("1  Low crawler  (RECOMMENDED)", [
        "Wide splayed legs, low body, long neck, wedge head held low.",
        "Crab claws rise from behind the neck, open over the head",
        "  like a scorpion: the seize reads from far away.",
        "Firebox low in the chest, framed by the claws: clear target.",
        "Short climb: the low back puts the route close to the ground.",
        "Watch: drawn ~16 m long; build ~9 m (shorter tail and neck).",
    ]),
    ("2  High-shouldered brute", [
        "Tall front legs, back slopes down to the tail.",
        "Claws grow from the chest sides, held forward at head height.",
        "Firebox sits between the two steel couplings: very clear.",
        "Weak: the horned head reads as a bull, not a dragon.",
        "Steep climb: the route up the sloping back is long.",
        "Watch: drawn ~14 m long; build ~9 m.",
    ]),
    ("3  Long-backed drake", [
        "Level body on four pillar legs, long neck, head high.",
        "Claws hang folded under the chest, like a mantis.",
        "Firebox right above the folded claws: well framed.",
        "Weak: pillar legs and the tall neck read gentle (long-neck",
        "  grazer), and the claws are hidden from the side.",
        "Watch: drawn ~17 m long and ~11 m tall; build ~9 m.",
    ]),
]
TW, TH, PAD, TOP, LAB, NOTE_H = 768, 512, 16, 80, 34, 6 * 25 + 12
W = PAD + 3 * (TW + PAD)
H = TOP + LAB + TH + NOTE_H + 150
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((PAD, 14), "Seizer revise v01: a four-legged dragon with two extra crab-claw arms (3 variants, the Master 1.8 m for scale)", font=F(30, True), fill=AMBER)
d.text((PAD, 52), "Kept from the settled Seizer: 8-10 m tall, about 9 m long, violet firebox the brightest thing, a climbing route up the back to the firebox, the tail, steel couplings at the claw roots.",
       font=F(18), fill=SUB)
for i, (name, notes) in enumerate(V):
    x = PAD + i * (TW + PAD)
    d.text((x, TOP), name, font=F(24, True), fill=VIOLET if i == 0 else TXT)
    im = Image.open(os.path.join(ART, "codex_seizer_dragon%d_artpass_v01.png" % (i + 1))).convert("RGB").resize((TW, TH), Image.NEAREST)
    img.paste(im, (x, TOP + LAB))
    if i == 0:
        d.rectangle((x - 4, TOP + LAB - 4, x + TW + 3, TOP + LAB + TH + 3), outline=VIOLET, width=4)
    for j, line in enumerate(notes):
        d.text((x, TOP + LAB + TH + 12 + j * 25), line, font=F(18), fill=SUB if line.startswith("Watch") else TXT)
y = TOP + LAB + TH + NOTE_H + 14
d.text((PAD, y), "Recommendation: variant 1. It reads most as a dragon, the raised claws show the seize reach from any side, and the firebox and the climb sit low and clear.",
       font=F(20, True), fill=AMBER)
d.text((PAD, y + 32), "Could take from the others: 2's steel couplings framing the firebox door; 3's shorter, folded claw pose as the 'resting' pose.",
       font=F(18), fill=TXT)
d.text((PAD, y + 62), "Our look rules held: rust-red raider scrap and dark iron, no shiny brass, no stripes on the creature, no Frostpunk look. No wings, no fire breath.",
       font=F(18), fill=TXT)
d.text((PAD, H - 34), "Codex base + Art pass (v02, 1 texel = 2 px). Ideas only, PROPOSED: the shapes get built in Blender at the settled size, colours from our palette. No GPU used.",
       font=F(17), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
