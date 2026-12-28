# python sheet_hulls.py <renders> <out.png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:]; f = lambda s: ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', s); w = 790; W = 2*w+30; im = Image.new('RGB', (W, 5000), (24, 26, 29)); d = ImageDraw.Draw(im)
d.text((14, 14), 'ART-CRASH-FIX: the three crash hulls now face outward', font=f(36), fill=(240,)*3); y = 72; d.text((14, y), 'Cons first', font=f(26), fill=(230, 190, 130)); y += 38
for c in ['Not seen in Unity. These are Blender (Eevee) with back faces hidden, as Unity hides them.', 'It is still the grey box. Only the direction of the faces changed: no part moved.', 'You will see things you did not see before: the hull floor, the thick torn edge and the outer skin.', 'The 16 snow banks beside the trail had the same fault. I turned them too, so they will look fuller.']: d.text((14, y), '-  '+c, font=f(22), fill=(205, 208, 214)); y += 31
for h, t in (('Mid', 'Middle hull'), ('Nose', 'Nose hull'), ('Tail', 'Tail hull')):
    for v, n in (('', 'from outside'), ('_mouth', 'through the torn mouth')):
        y += 8; d.text((14, y), f'{t}, {n}', font=f(26), fill=(230, 190, 130)); d.text((w+20, y), 'After', font=f(24), fill=(170, 200, 170)); d.text((w-80, y), 'Before', font=f(24), fill=(210, 160, 150)); y += 40
        for j, k in enumerate(('before', 'after')): q = Image.open(f'{R}/{h}{v}_{k}.png').convert('RGB'); q = q.crop((100, 60, 1100, 640) if v else (180, 100, 1180, 680)) if v else q.crop((180, 120, 1180, 700)); q = q.resize((w, round(w*q.height/q.width)), 1); im.paste(q, (10+j*(w+10), y))
        y += q.height+2
im.crop((0, 0, W, y+10)).save(O)
