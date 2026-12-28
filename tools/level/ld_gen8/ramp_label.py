# LD-MAP8-1 still, part 3: before over after, labelled. python ramp_label.py <B.png> <A.png> <out.png>
import sys; from PIL import Image,ImageDraw,ImageFont
F=lambda n:ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf',n); I=(28,30,34); H=640; S=Image.new('RGB',(1080,2*H+2*56),(228,230,232)); d=ImageDraw.Draw(S)
def lab(x,y,t,to=None):
    w=d.textlength(t,font=F(26))
    if to: d.line((x+w/2,y+20,*to),fill=I,width=3)
    d.rectangle((x,y,x+w+16,y+40),fill=(250,250,250),outline=I); d.text((x+8,y+1),t,font=F(26),fill=I)
for k,(f,t) in enumerate(((sys.argv[1],'Before: the pass ends in a 33 m drop, 35 degrees'),(sys.argv[2],'After: a fan of rubble under the snow, 7 to 9 degrees to drive'))):
    y=k*(H+56); d.text((14,y+8),t,font=F(31),fill=I); S.paste(Image.open(f).convert('RGB').crop((0,330,1080,330+H)),(0,y+56))
o=56-330; a=H+56+o
lab(430,400+o,'The pass',(352,474+o)); lab(420,850+o,'Person, 1.8 m',(262,828+o)); lab(560,400+a,'The pass',(352,464+a)); lab(30,760+a,'Person with a sled',(282,625+a)); lab(760,420+a,'Old stream bed',(700,668+a))

t='Blender mock-up, not the game'; w=d.textlength(t,font=F(26)); d.rectangle((1080-w-30,2*H+2*56-54,1066,2*H+2*56-14),fill=(250,250,250),outline=I); d.text((1080-w-22,2*H+2*56-53),t,font=F(26),fill=I)
S.save(sys.argv[3]); print(S.size)
