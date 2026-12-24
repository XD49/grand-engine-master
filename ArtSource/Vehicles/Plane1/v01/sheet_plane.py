# python sheet_plane.py <stills> <out folder>     the four sheets of ART-PLANE-1
import sys, os, textwrap; from PIL import Image, ImageDraw, ImageFont
I, O = sys.argv[1:3]; os.makedirs(O, exist_ok=True); F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); BG, FG, DIM, AMB = (22, 24, 27), (232, 232, 228), (165, 170, 176), (240, 176, 84)
im = lambda n: Image.open(f"{I}/{n}.png").convert("RGB")
def crop(a, w, h): r = max(w/a.width, h/a.height); a = a.resize((round(a.width*r), round(a.height*r)), Image.LANCZOS); x, y = (a.width-w)//2, (a.height-h)//2; return a.crop((x, y, x+w, y+h))
def tag(d, x, y, t, s=22): f = F(s, True); b = d.textbbox((x, y), t, font=f); d.rectangle((b[0]-8, b[1]-6, b[2]+8, b[3]+6), fill=(12, 13, 15)); d.text((x, y), t, font=f, fill=FG)
def dim(d, a, b, t):
    d.line((*a, *b), fill=AMB, width=3); v = a[0] == b[0]; [d.line((p[0]-9*v, p[1]-9*(not v), p[0]+9*v, p[1]+9*(not v)), fill=AMB, width=3) for p in (a, b)]; f = F(24, True); m = ((a[0]+b[0])//2, (a[1]+b[1])//2); w = d.textlength(t, font=f); d.rectangle((m[0]-w/2-6, m[1]-16, m[0]+w/2+6, m[1]+16), fill=(12, 13, 15)); d.text((m[0]-w/2, m[1]-14), t, font=f, fill=AMB)
def block(d, x, y, w, head, lines, s=25):
    d.text((x, y), head, font=F(s+2, True), fill=AMB); y += s+12; f = F(s)
    for l in lines:
        cur = ""
        for q in l.split()+[None]:
            if q is None or d.textlength((cur+" "+q).strip(), font=f) > w: d.text((x, y), cur, font=f, fill=FG); y += s+7; cur = q or ""
            else: cur = (cur+" "+q).strip()
        y += 4
    return y+10
D = dict(
 A=("A   THE HAULER", "36.6 m long, 44 m across the wings, 11.3 m high on its skis", (36.6, 44.2, 11.3, 38.8, 2.2),
    ["Cons", "It is the plainest of the three: at first sight an old cargo plane.", "Little in its outline says machines, war or the future.", "It is the biggest, so its wrecks take the most room."],
    ["What it carried", "Crates, tools and fuel for a raid. Crew of 9: two pilots, one on the radio, six in the hold, and he is one of the six."],
    ["How it breaks", "Nose with the flight deck, hold with the wing stub, tail with the fin. Both outer wings, two engines, their blades and the skis come off on their own. The pilot's seat is torn out through the nose."],
    ["What it says about the rebels", "They fly what they can keep alive: every plate on it has been changed at least once."]),
 B=("B   THE CRANE", "27 m long, 34 m across the wings, 10.5 m high on its skis", (27.1, 34.2, 10.5, 28.3, 1.2),
    ["Cons", "The crash field would have to be built again: its three big hulls do not exist here.", "He starts in a box or a small cab, so the first shelter is much smaller.", "The seven dead crew of today do not fit a crew of four.", "Tall and thin on its legs; it may look like a toy far off."],
    ["What it carried", "One steel box, hung under the wing and dropped where it is needed. Crew of 4: two pilots, one on the winch, and he rides in the box."],
    ["How it breaks", "The box falls whole (a small wreck to sleep in). The cab with its seats, two open tail girders (they would be the masts he sees standing in the snow), the double tail, wings and engines."],
    ["What it says about the rebels", "They own nothing for long: they drop the load and run."]),
 C=("C   THE BARGE", "25 m long, 15.7 m across the engines, 8.8 m high on its skids", (25.0, 15.7, 8.8, 25.4, .4),
    ["Cons", "It looks most like ships in other games, and it looks like an army's, not a rebel's.", "It has no wings and no propellers, so the torn wing, the blades and the wheels would all have to go.", "Everything in the crash field and all signs are made again."],
    ["What it carried", "Fighters, straight down into a yard. Crew of 8: two pilots, six in the hold, and he is one of the six."],
    ["How it breaks", "Nose, hold and tail, four engine blocks that fall like boulders, two fins."],
    ["What it says about the rebels", "They stole this from the machines' own makers and cut a cockpit into it."]))
W = 2400
for k, (T, S, (L, SP, HI, L0, pr), *txt) in D.items():
    s = Image.new("RGB", (W, 1960), BG); d = ImageDraw.Draw(s); d.text((30, 20), T, font=F(46, True), fill=FG); d.text((520, 33), S, font=F(32), fill=DIM); y = 90
    s.paste(crop(im(k+"_three"), 1390, 782), (0, y)); s.paste(crop(im(k+"_apart"), 1000, 782), (1400, y)); tag(d, 20, y+18, "Three-quarter view, a man for scale"); tag(d, 1420, y+18, "Where it comes apart"); y += 792
    a = crop(im(k+"_side"), 1390, 550); s.paste(a, (0, y)); q = 550/21; x1 = 695+(L0/2-{'A': .6, 'B': 0, 'C': .4}[k])*q; x0 = x1-L*q; g = y+275+(HI/2-.4+1)*q; dim(d, (x0, y+528), (x1, y+528), f"{L:g} m"); dim(d, (x1+60, g-HI*q), (x1+60, g), f"{HI:g} m"); tag(d, 20, y+18, "Side view"); mx = 695+(-L0/2-1.6)*q; d.text((mx-26, g-2.35*q-6), "man", font=F(20, True), fill=AMB)
    t = im(k+"_top").rotate(180); t = t.crop((960-880, 0, 960+880, 1760)); t = t.resize((1000, 1000), Image.LANCZOS); t = t.crop((0, 30, 1000, 970)); s.paste(t, (1400, y)); q = 1000/48; dim(d, (1400+930, int(y+470-SP/2*q)), (1400+930, int(y+470+SP/2*q)), f"{SP:g} m"); tag(d, 1420, y+18, "Top view")
    y2 = y+575; block(d, 30, y2, 640, txt[0][0], txt[0][1:], 24); e = block(d, 720, y2, 650, txt[1][0], txt[1][1:], 24); 
    e = max(e, y2); block(d, 720, e, 650, txt[3][0], txt[3][1:], 24); d.rectangle((1400, y+944, W, 1960), fill=BG); block(d, 30, 1795, 1340, txt[2][0], txt[2][1:], 24)
    d.text((30, 1926), "Concept block-out drawn in Blender, not the game and not a finished model.", font=F(20), fill=DIM); s.save(f"{O}/plane_{k}.jpg", quality=90)
# the pick, and what happens to today's pieces
s = Image.new("RGB", (W, 2700), BG); d = ImageDraw.Draw(s); d.text((30, 20), "MY PICK: A, THE HAULER.  What happens to today's wrecks", font=F(44, True), fill=FG); y = 90
s.paste(crop(im("map_field"), 1390, 832), (0, y)); tag(d, 20, y+18, "New aircraft above, today's grey crash field put back in one line below. Same scale."); s.paste(crop(im("map_door"), 1000, 832), (1400, y)); tag(d, 1420, y+18, "Today's seat and supply crate at the new door"); y += 842
s.paste(crop(im("map_tail"), 1390, 622), (0, y)); tag(d, 20, y+18, "Left: today's small wreck. Right: the tail it should be"); s.paste(crop(im("map_wing"), 1000, 622), (1400, y)); tag(d, 1420, y+18, "Left: today's torn wing. Right: the new wing's end"); y += 645
G, Y, RD = (120, 200, 130), AMB, (225, 110, 95)
for n, v, c, t in (
  ("Small wreck", "CHANGE MOST", RD, "Its hull is 3.8 x 3.2 m; the real tail is 4.4 x 4.2 m. Remake it with a bigger hull, a longer taper, a door 1.3 x 2 m in the side and a fin 1.3 to 1.4 m taller. This aircraft has only one tail, so it would be a sister ship's: OPEN, the director's choice."),
  ("Crash field hulls", "KEEP", G, "Nose 10.6 m, hold 15 m and tail 11 m are used as they lie. The nose gets the chin eye and radio hump, and loses one of its two seats. The fin gets its slope."),
  ("Wing in the crash field", "SMALL CHANGE", Y, "The 14 m piece is right. The stub on the hold grows from 3.6 to 4.4 m deep and gets its two struts."),
  ("Engine, blades, wheels", "SMALL CHANGE", Y, "The blades and wheels are right. The engine body gets shorter and thinner: 8.0 to 6.4 m long, 2.0 to 1.75 m wide. The wheels stay but now stand in skis, so add one torn ski."),
  ("Torn wing sign", "KEEP", G, "It is as deep as the last few metres of this wing. Only the square end cap is missing."),
  ("Pilot's seat", "KEEP", G, "It is the left one of two seats on the flight deck, so that seat must go from today's nose. Its place in the snow is not touched."),
  ("Supply crate, chute", "KEEP", G, "The crate goes through the 1.3 m door, so it can be thrown out by hand."),
  ("Mast beside the pilot", "OPEN: STORY", Y, "It is no part of this aircraft, and at 17.7 m it is longer than the hold. My idea, not decided: a rebel radio mast, flown in as two halves. (In B it would be the tail girder.)")):
    d.text((30, y), n, font=F(27, True), fill=FG); d.text((420, y), v, font=F(27, True), fill=c); e = block_y = y
    f = F(26); cur = ""; yy = y
    for q in t.split()+[None]:
        if q is None or d.textlength(cur+" "+q, font=f) > 1640: d.text((700, yy), cur.strip(), font=f, fill=FG); yy += 34; cur = q or ""
        else: cur += " "+q
    y = yy+26; d.line((30, y-14, W-30, y-14), fill=(55, 58, 63), width=2)
d.text((30, y+4), "Concept block-out drawn in Blender, not the game and not a finished model.", font=F(20), fill=DIM); s = s.crop((0, 0, W, y+44)); s.save(f"{O}/plane_pick.jpg", quality=90)
