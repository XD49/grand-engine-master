# python mark3_draw.py <mark3.pkl> <dump folder> <out.png> : which of the 40 seeds are thrown away, rule by rule
from mark3_read import *
from PIL import Image,ImageDraw,ImageFont
F=lambda n,b=False:ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),n); INK=(34,38,43); OK=(31,95,139); NO=(214,216,219)
I={**OFF,'ice':'path'}; R=[('LD-MARK-2 rule: mast within 4 minutes and in sight',dict(OFF,all=1e9)),('And at most 45 minutes in all to the Watcher',OFF),('And no lake ice on the first walk',I),('And level ground for the mast, cut at most 6 m deep. My pick',{**PICK}),('The same, but the land stays as it lies',dict(pair=None)),('And two spots pass, 20 m apart. The whole order',{})]
W=1080; H=190+len(R)*128+70; im=Image.new('RGB',(W,H),(246,246,244)); g=ImageDraw.Draw(im); g.text((30,18),'How many worlds have a good crash place',font=F(40,True),fill=INK); g.text((30,76),'40 worlds, seeds 1 to 40. Each row adds one limit to the row above it.',font=F(24),fill=INK)
g.rectangle((30,122,54,146),fill=OK); g.text((64,117),'Has a place',font=F(24),fill=INK); g.rectangle((230,122,254,146),fill=NO); g.text((264,117),'Thrown away, the next seed is tried',font=F(24),fill=INK); y=190
for n,k in R:
    b=lost(**k); mine='My pick' in n
    if mine: g.rectangle((14,y-12,W-14,y+104),outline=INK,width=4)
    g.text((30,y-4),n,font=F(25,True),fill=INK)
    for i,s in enumerate(SE):
        x=30+i*20; g.rectangle((x,y+42,x+16,y+80),fill=NO if s in b else OK)
    g.text((848,y+38),f'{len(b)} of 40 thrown',font=F(27,True),fill=INK); y+=128
g.text((30,y+4),'Calculated on the real generator\'s land. Not the game. Nothing is built.',font=F(22),fill=INK); im.save(sys.argv[3])
