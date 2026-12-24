# python sheet_wreck.py <stills folder> <report folder> <pilot report folder>
import sys; from PIL import Image, ImageDraw, ImageFont; I, O, P = sys.argv[1:4]; F = ImageFont.truetype("arial.ttf", 22)
def sheet(out, L, c=2, w=960, h=540):
    o = Image.new("RGB", (c*w, -(-len(L)//c)*h)); d = ImageDraw.Draw(o)
    for i, (n, t) in enumerate(L): x, y = i % c*w, i//c*h; o.paste(Image.open(f"{I}/{n}.png").convert("RGB").resize((w, h), Image.LANCZOS), (x, y)); d.rectangle((x, y, x+14+d.textlength(t, F), y+32), fill=(20, 20, 20)); d.text((x+7, y+4), t, (235, 235, 235), F)
    o.save(out, quality=90)
B = "Blender, not the game"
sheet(O+"/close.jpg", [("N_close", "N, the nose: open mouth. "+B), ("T_close", "T, the tail: snow in the door"), ("N_close2", "N, from the other side"), ("T_door", "T, the door dug free, fire lit"), ("N_back", "N, from behind"), ("T_back", "T, from behind")])
sheet(O+"/inside.jpg", [("N_in", "N, from the mouth. Flame is a stand-in. "+B), ("T_in", "T, from the bed's end")])
sheet(O+"/fog.jpg", [("N_fog60", "N, 60 m, day fog. The man is at 48 m. "+B), ("T_fog60", "T, 60 m, day fog"), ("N_fog25", "N, 25 m, day fog"), ("T_fog25", "T, 25 m, day fog")])
sheet(O+"/night.jpg", [("N_night60", "N, 60 m, night, lamp on, fire lit. "+B), ("T_night60", "T, 60 m, night, lamp on, fire lit"), ("N_night25", "N, 25 m, night"), ("T_night25", "T, 25 m, night")])
sheet(P+"/light.jpg", [("light_near_0", "Night, without the light. "+B), ("light_near_1", "With the small red light"), ("light_20_0", "20 m, without"), ("light_20_1", "20 m, with"), ("light_40_0", "40 m, without"), ("light_40_1", "40 m, with")])
sheet(P+"/edge.jpg", [("e1", "Just up, in the dip. Day fog. "+B), ("e3", "7 m further up the dip")])
