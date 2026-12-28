# python mark4_draw.py <mark4b.pkl> <out.png> : which of the 40 worlds are thrown away, and what the generator would save by making the place. For a phone, 1080 px wide
from mark4_read import *
from PIL import Image,ImageDraw,ImageFont
F=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n); INK=(34,38,43); OK=(31,95,139); NO=(214,216,219)
ROWS=[('Sight, 4 minutes, 250 m, storm 1.5 km. Any ground for the mast',dict(side=None,rise=None,steep=None)),('And the mast stands on the slope as it lies. The rule now',{}),('And the generator may fill snow at the foot of the climb. My pick',dict(place='shape')),('And it may also straighten the wall there',dict(place='any'))]
H=190+len(ROWS)*128+70; im=Image.new('RGB',(1080,H),(246,246,244)); g=ImageDraw.Draw(im); g.text((30,18),'How many worlds have a good crash place',font=F(40,True),fill=INK); g.text((30,76),'40 worlds, seeds 1 to 40. One square is one world.',font=F(26),fill=INK)
g.rectangle((30,122,54,146),fill=OK); g.text((64,115),'Has a place',font=F(26),fill=INK); g.rectangle((230,122,254,146),fill=NO); g.text((264,115),'Thrown away',font=F(26),fill=INK); y=190
for i,(n,k) in enumerate(ROWS):
    b=lost(**k)
    if i==2: g.rectangle((14,y-12,1066,y+104),outline=INK,width=4)
    g.text((30,y-6),n,font=F(27,True),fill=INK)
    for j,s in enumerate(SE): g.rectangle((30+j*20,y+42,46+j*20,y+80),fill=NO if s in b else OK)
    g.text((846,y+38),f'{len(b)} of 40 thrown',font=F(27,True),fill=INK); y+=128
g.text((30,y+4),'Calculated on the real generator\'s land. Not the game. Nothing is built.',font=F(24),fill=INK); im.save(sys.argv[2])
