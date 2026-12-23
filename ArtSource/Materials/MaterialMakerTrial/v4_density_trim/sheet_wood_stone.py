# python sheet_wood_stone.py <render_trim renders> <out folder>      one page per tier for the ART-MM-3 order: wall, own column, corner, top edge
import sys
from PIL import Image,ImageDraw,ImageFont
R,O=sys.argv[1:3];f=lambda s:ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf',s);w=790;W=2*w+30
C=dict(Wood=('ART-MM-3, wood wall: 64 px per metre, log column, top rail and braces',
 ['Not in Unity yet. All pictures are Blender.',
  'The sticks are painted on a flat wall. Only the rail, braces, ropes and log are real shapes.',
  'The top rail is almost straight, so from far away the wall still has a level top.',
  'Trim costs triangles: one straight metre, 2 m high, adds 152.',
  'Trim for broken or leaning walls is not made. Hide it on those stages.']),
 Stone=('ART-MM-3, mined-stone wall: 64 px per metre, block column, cap stones',
 ['Not in Unity yet. All pictures are Blender.',
  'The joints are painted. Only the caps, belt course, base and corner blocks are real shapes.',
  'In thick fog at 10 m, dry stone and dry steel look nearly the same colour. The outline tells them apart.',
  'Stone has no slanted brace. Its top edge is a row of cap stones instead.',
  'Trim costs triangles: one straight metre, 2 m high, adds 96.']))
rows=[('Before: the game\'s wall shape with the first texture (80 px), cut off at the top','before_front'),('Now, straight wall','after_front'),('Now, its own column at the end','after_end'),('Now, corner','corner'),('Now, with snow','snow_front')]
for i,(k,(t,cs)) in enumerate(C.items()):
    im=Image.new('RGB',(W,5000),(24,26,29));d=ImageDraw.Draw(im);d.text((14,14),t,font=f(34),fill=(240,240,240));y=70;d.text((14,y),'Cons first',font=f(26),fill=(230,190,130));y+=38
    for c in cs:d.text((14,y),'-  '+c,font=f(22),fill=(205,208,214));y+=31
    for h,n in rows:
        y+=10;d.text((14,y),h,font=f(26),fill=(230,190,130));y+=40
        for j,l in enumerate(('day','night')):
            q=Image.open(f'{R}/{k}_{n}_{l}.png').convert('RGB');q=q.resize((w,round(q.height*w/q.width)),1);im.paste(q,(10+j*(w+10),y))
        y+=q.height+4
    im.crop((0,0,W,y+10)).save(f'{O}/ART-MM-3_{i+5}_{k}_Wall_Complete.png');print(k,y)
