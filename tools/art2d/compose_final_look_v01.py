"""Final-look sheet compose v01 (GPU job c). Office Art Director, 2026-12-02. Pillow only, no GPU.
One sheet per creature: the ComfyUI paint-over (the "final product" frame, reference only) beside the Eevee game-camera render,
then the Eevee hero base, depth, the other seed, sizes, swatches and what still breaks.
Run: python tools/art2d/compose_final_look_v01.py <creature>   (texts live in SHEETS below)
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
WHO = sys.argv[1].lower()
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE, RED, GREEN = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255), (255, 110, 90), (120, 220, 130)

SHEETS = {
 "glowplug": dict(
    folder="Glowplug", ver="v02", pick=11, other=23,
    title="Glowplug: final look v01 (option A size, includes the s1 sheet job)",
    size="Option A: 2.5 m long, 1.2 m at the shoulder. The Master: 1.8 m. Model: Glowplug s1 v02 scaled x1.39 (same shapes).",
    swatches=[("#6A2E28", "body"), ("#8A4A3A", "plates"), ("#4E5A6E", "legs, blued"), ("#A39784", "rods"), ("#FF7040", "tell"), ("#FFD98A", "white heat"), ("#F2B226", "yours")],
    good=["Reads at the game camera: a long rust body, a hot nose, four thin legs. The tell glow is the brightest thing on screen.",
          "Next to the Master it is a big animal, not a bug: chest height, twice his length.",
          "The paint-over keeps our shapes: the fins, the blued legs, the plug tip, the yellow band and visor on the Master."],
    breaks=["The jet of flame in the paint-over is the AI's, not ours. The tell is a glow at the tip, with no jet (ch 5).",
            "At dusk the Master's grey steel goes red-brown in the Eevee base; the yellow visor and band still carry him.",
            "The steel wall goes near black at dusk (under the #404040 floor). A wall light or a lighter steel is needed in game."],
    s1="The s1 sheet (job b) is this sheet plus the existing `Art - Glowplug s1 v02.png` (side view on a 1 m grid, states, swatches)."),
 "siphon": dict(
    folder="Siphon", ver="v02", pick=11, other=23,
    title="Siphon: final look v01 (option A size)",
    size="Option A: 1.3 m body (the lantern on its stalk reaches ~1.5 m). The Master: 1.8 m. New s1 build: hunched body, sack, hose snout, two piston legs.",
    swatches=[("#6A2E28", "body"), ("#8A4A3A", "plates"), ("#6E5A44", "sack"), ("#4A4646", "hose"), ("#4E5A6E", "legs"), ("#FFB04A", "lantern (PROPOSED)"), ("#B8452E", "eyes")],
    good=["Three of them, because the Siphon is the swarm: the lanterns tell you how many before the bodies do.",
          "Chest-high on the Master; the hose snout and the sack say 'thief', not 'fighter'.",
          "The lantern is amber, not tell orange, so a pounce tell is never lost in a lantern string (PROPOSED card)."],
    breaks=["Lantern amber #FFB04A is still PROPOSED: it changes the locked art-colours card.",
            "The body is under the #404040 value floor at dusk (GAP 7-1); the lantern carries it, but a day shot is weak.",
            "Two thin legs read as a bird at the iso camera; a third tail leg or a wider stance may be needed (to test in game).",
            "Paint-over drift: the sacks went yellow (yellow = yours, never on a raider) and the lanterns went white, not amber. The Eevee render holds the true colours."]),
 "knocker": dict(
    folder="Knocker", ver="v03", pick=11, other=23,
    title="Knocker: final look v01 (option A size, armoured front)",
    size="Option A: 4 m tall, 2.5 m wide (as tall as the wall top), armoured front you must flank. The Master: 1.8 m. New s1 build.",
    swatches=[("#7A3A2E", "body"), ("#5A3A34", "armour"), ("#8A6A5A", "rivets"), ("#4E5A6E", "legs, ram"), ("#A39784", "ram rod"), ("#FF3B2E", "danger slit"), ("#6E5A44", "sack")],
    good=["A walking block, more than twice the Master's height: you see at once that you go round it, not through it.",
          "The armour plate is darker and riveted: the front says 'no'; the sides and the sack say 'here'.",
          "The red slit is the only danger red in the game (Locked: Knocker only)."],
    breaks=["The ram sits on one side only, so the Knocker has a 'safe' side; Systems must say if that is wanted.",
            "At 4 m the iso camera (35 deg) shows mostly its top; the spikes and the slit must stay big to read from above.",
            "The armour #5A3A34 is under the #404040 value floor too (GAP 7-1).",
            "Paint-over drift: the slit went green in seed 11 and vanished in seed 23; the AI also lost the Master. The slit is danger red #FF3B2E (Eevee render)."]),
 "nest": dict(
    folder="Nest", ver="v03", pick=11, other=23,
    title="Raider nest: final look v01 (option A sizes)",
    size="A crater ~16 m across: rubble rim, patched tents on scrap poles, one stolen fire, 7 lanterns on poles, 4 Siphons, the herald Knocker at the way in. The Master (far left) for scale.",
    swatches=[("#5A4C44", "rim"), ("#6E5A4C", "tents"), ("#8A7A62", "patches"), ("#FF7A2E", "stolen fire"), ("#FFB04A", "lanterns"), ("#FF3B2E", "Knocker slit"), ("#6E665C", "damp floor")],
    good=["At night you find it by its ring of amber lanterns and the one big fire: warm light that is not yours.",
          "The herald Knocker stands at the gap in the rim, so the way in is the fight.",
          "Tents and poles are scrap: the same rust and blued steel as the creatures, no Ancient shapes."],
    breaks=["The fire is the same orange as an engine mouth; a nest fire may need to be smaller and lower so it never reads as ours.",
            "The rim is boxes at this stage; the s1 nest needs real heaps of scrap.",
            "The nest sits on thawed ground; Systems must say if a nest melts the frost (heat source) or not.",
            "Paint-over drift: the small Siphons became people in coats, and the rim became a wooden fence. Small creatures must be big in frame (7b GAP 2); use the Eevee render for them."]),
}
# option B picked by the director (2026-12-02): new sheets as v02 entries; v01 sheets are kept
import copy
g2 = copy.deepcopy(SHEETS["glowplug"]); g2.update(sheet="v02", title="Glowplug: final look v02 (option B picked: 3 m long, not re-rendered yet)",
    size="Option B (picked): ~3 m long, 1.5 m at the shoulder = x1.2 of these v01 renders (2.5 m). A quick rescale comes later. The Master: 1.8 m.")
g2["breaks"] = g2["breaks"] + ["Size: these renders are option A (2.5 m). Option B is 3 m long: the body grows x1.2 and its nose sits at the Master's chest."]
SHEETS["glowplug_b"] = g2
SHEETS["knocker_b"] = dict(
    folder="Knocker", ver="v04", pick=23, other=11, sheet="v02",
    title="Knocker: final look v02 (option B: 5 m tall, 3 m wide)",
    size="Option B (picked): 5 m tall, 3 m wide, taller than the 4 m wall; armoured front you must flank. The Master: 1.8 m. Same s1 build as v01, scaled x1.2 wide, x1.25 tall.",
    swatches=SHEETS["knocker"]["swatches"],
    good=["Nearly three times the Master: from the front you see only plate and rivets, so you go round it.",
          "Its top clears the wall: in a raid you see it coming over your defences.",
          "No flame jet and no fire: its only light is the red slit."],
    breaks=["Paint-over drift: seed 23 (picked) lost the red slit; seed 11 painted it yellow and blue (yellow = yours, never on a raider). The Eevee render holds the true colours.",
            "The ram is still on one side only, so it has a safe side; Systems must say if that is wanted.",
            "At 5 m the third-person camera cuts its top off up close; its warning (the slit, the ram) must sit low enough to stay in frame.",
            "The armour #5A3A34 is under the #404040 value floor (card of-art-colour-fixes-body)."])
SHEETS["seizer"] = dict(
    folder="Seizer", ver="v05", pick=11, other=23,
    title="Seizer (giant): final look v01 (option B: ~9.5 m tall)",
    size="~9.5 m tall to its stacks, 5 m wide, 9 m long: a long body with a high hump of cylinder heads, never a cube. Pushing through a gap between two 3 m machines. The Master: 1.8 m. New stage 0 build.",
    swatches=[("#7A3A2E", "body"), ("#5A3A34", "armour, heads"), ("#4E5A6E", "legs, arms"), ("#A86CFF", "firebox (PROPOSED)"), ("#3E3A40", "firebox frame"), ("#6E5A44", "sacks"), ("#FFB04A", "riders' lanterns")],
    good=["The firebox door is at chest height and below, and it is the brightest thing on the body: the weak spot is where you can see and shoot it.",
          "Violet is the only free hue: it never mixes up with the tell orange, the Knocker red or the lanterns.",
          "Next to the Master's 3 m machines it fills the gap between them: it reads as 'it will push through'."],
    breaks=["The two hooked arms cover the firebox from the side; they must hang lower or wider so the weak spot is never hidden.",
            "From straight ahead the long body reads as a cube (v04 hero, kept); the game camera must see it from the side or above.",
            "Paint-over drift: the bars on the firebox door went, and the Master became a man in a hat. The Siphons riding the hump are too small to read.",
            "Violet #A86CFF is PROPOSED; it needs a line on the colour card if it stays."])
g3 = copy.deepcopy(SHEETS["glowplug"]); g3.update(ver="v06", pick=23, other=11, sheet="v03",
    title="Glowplug: final look v03 (option B: 3 m long, re-rendered)",
    size="Option B (picked): 3 m long, 1.5 m at the shoulder (s1 v02 model x1.67). The Master: 1.8 m beside it.")
g3["good"] = ["At 3 m its nose is at the Master's hip and its back at his chest: a real animal, not a bug.",
              "Seed 23 (picked) keeps the tell as a glow at the tip, with no jet.",
              "The fins, the four blued legs and the plug tip all survive the paint-over."]
g3["breaks"] = ["Paint-over drift: seed 23 turned the Master's grey steel to rust and his visor to an orange lamp; seed 11 drew a yellow jet from the tip again. The Eevee render holds the true colours.",
                "The steel wall goes near black at dusk (under the #404040 floor).",
                "Done before the Lead's 'no GPU tonight' reached Art; the last GPU run ended 16:49 UTC."]
del g3["s1"]
SHEETS["glowplug_b3"] = g3
k3 = copy.deepcopy(SHEETS["knocker_b"]); k3.update(pv="v02", pick=11, other=23, sheet="v03",
    title="Knocker: final look v03 (option B: 5 m; Systems' answers in)")
k3["good"] = ["Nearly three times the Master: from the front you see only plate and rivets.",
              "The one-sided ram is wanted (Systems): it reads 'go round to the other side'. The front plate guards the front 90 degrees (x0.25 damage); the sides and the back are weak.",
              "Next pass (Systems, optional): a thicker plate look on the ram side, the bare back showing on the open side."]
k3["breaks"] = ["Slit colour: a second paint-over at denoise 0.6 with 'pure red' in the prompt still came out pale cream. The AI cannot hold it, so the slit's true colour is the Eevee render (danger red #FF3B2E). A hand paint-over fixes it.",
                "At 5 m the third-person camera cuts its top off up close; its warnings (the slit, the ram) must sit low enough to stay in frame.",
                "The armour #5A3A34 is under the #404040 value floor (card of-art-colour-fixes-body)."]
SHEETS["knocker_b3"] = k3
KEY = sys.argv[2].lower() if len(sys.argv) > 2 else WHO
S = SHEETS[KEY]
D = os.path.join(ROOT, "ArtSource", "Creatures", S["folder"], "final_" + S["ver"])
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - %s final look %s.png" % (S["folder"], S.get("sheet", "v01")))
if os.path.exists(OUT): sys.exit("exists, bump the version")
f = lambda kind: os.path.join(D, "FL_%s_%s_%s.png" % (WHO, kind, S["ver"]))
paint = lambda s: os.path.join(D, "paint", "FL_%s_paint_%s_s%d.png" % (WHO, S.get("pv", "v01"), s))

W, H = 2000, 1560
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
d.text((24, 14), S["title"], font=F(32, True), fill=ORANGE)
d.text((24, 56), S["size"], font=F(16), fill=WHITE)
d.text((24, 80), "Reference only: the paint-over is ComfyUI over our Eevee render (RealVisXL + depth ControlNet 0.6/0.7, denoise 0.78). Shapes come from the Blender model, never from the AI.", font=F(14), fill=GREY)

def put(path, box, label, sub=None, col=ORANGE):
    x, y, w, h = box
    d.rectangle((x, y, x + w, y + h), fill=(20, 20, 22))
    if os.path.exists(path):
        im = Image.open(path).convert("RGB"); im.thumbnail((w, h), Image.LANCZOS)
        img.paste(im, (x + (w - im.size[0]) // 2, y + (h - im.size[1]) // 2))
    else:
        d.text((x + 10, y + 10), "missing: " + os.path.basename(path), font=F(14), fill=RED)
    d.text((x, y + h + 6), label, font=F(18, True), fill=col)
    if sub: d.text((x, y + h + 30), sub, font=F(13), fill=GREY)

put(paint(S["pick"]), (24, 112, 1120, 640), "1  Final product frame (paint-over, seed %d, picked)" % S["pick"], os.path.relpath(paint(S["pick"]), ROOT).replace("\\", "/"))
put(f("iso"), (1166, 112, 810, 540), "2  Game camera (iso 35/45, ortho), Eevee + RT, day", os.path.relpath(f("iso"), ROOT).replace("\\", "/"))
# swatches under the iso shot
sx, sy = 1166, 700
d.text((sx, sy), "Palette on this model", font=F(16, True), fill=ORANGE)
for i, (hx, nm) in enumerate(S["swatches"]):
    x = sx + (i % 4) * 202; y = sy + 26 + (i // 4) * 40
    d.rectangle((x, y, x + 30, y + 30), fill=hx, outline=(90, 90, 90)); d.text((x + 38, y + 1), hx, font=F(13, True), fill=WHITE); d.text((x + 38, y + 16), nm, font=F(12), fill=GREY)

Y2 = 820
tw, th = 470, 269
put(f("hero"), (24, Y2, tw, th), "3  Eevee hero base, dusk", "the paint-over's start image")
put(f("hero_depth"), (24 + tw + 16, Y2, tw, th), "4  Depth (white = near)", "locks the shapes in ComfyUI")
put(paint(S["other"]), (24 + 2 * (tw + 16), Y2, tw, th), "5  Other seed (%d), not picked" % S["other"], "kept, never deleted")
NX = 24 + 3 * (tw + 16)
d.text((NX, Y2), "Files", font=F(16, True), fill=ORANGE)
files = ["FL_%s_scene_%s.blend" % (WHO, S["ver"]), "script: tools/blender/", "  make_final_look_v01.py (VER %s)" % S["ver"], "paint: tools/comfy/", "  comfy_sdxl_cn_v03.py + .json", "sheet: tools/art2d/", "  compose_final_look_v01.py"]
for i, t in enumerate(files): d.text((NX, Y2 + 26 + i * 20), t, font=F(13), fill=WHITE)

Y3 = Y2 + th + 64
d.text((24, Y3), "What works", font=F(20, True), fill=GREEN)
for i, t in enumerate(S["good"]): d.text((24, Y3 + 32 + i * 26), "- " + t, font=F(15), fill=WHITE)
Y4 = Y3 + 32 + 3 * 26 + 18
d.text((24, Y4), "What still breaks (goes back to the model or the light, never to more AI rolls)", font=F(20, True), fill=RED)
for i, t in enumerate(S["breaks"]): d.text((24, Y4 + 32 + i * 26), "- " + t, font=F(15), fill=WHITE)
end = Y4 + 32 + len(S["breaks"]) * 26 + 10
if S.get("s1"):
    d.text((24, end + 6), S["s1"], font=F(15, True), fill=BLUE); end += 34
img = img.crop((0, 0, W, end + 16)); img.save(OUT); print("wrote", OUT, img.size)
