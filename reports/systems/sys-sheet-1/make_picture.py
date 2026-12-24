# the card's picture: the Enemies tab today, and what the sheet answers when one cell is changed. Crops of the real workbook, printed by Excel
import sys; S=sys.argv[1]; sys.path.insert(0,S+"/pylib"); import pymupdf; from PIL import Image,ImageDraw,ImageFont
def page(d):
    p=pymupdf.open(f"{S}/{d}/tab_7.pdf")[0]; m=p.get_pixmap(dpi=330); return Image.frombytes("RGB",(m.width,m.height),m.samples)
k=330/150; a,b=page("pa"),page("pb"); cut=lambda im,x0,y0,x1,y1:im.crop(tuple(int(v*k) for v in(x0,y0,x1,y1)))
f=lambda z,bold=True:ImageFont.truetype("arialbd.ttf" if bold else "arial.ttf",z); W=1980; H=2430; im=Image.new("RGB",(W,H),(255,255,255)); d=ImageDraw.Draw(im); INK=(30,38,45); RED=(200,60,40)
d.text((50,40),"The balance sheet, version 1: the tab Enemies",INK,f(54)); d.text((50,112),"Yellow is yours to change. Blue is planned, not in the game. White is counted by the sheet.",(80,90,98),f(32,False))
full=cut(a,112,192,910,838); s=(W-100)/full.width; full=full.resize((W-100,int(full.height*s)),Image.LANCZOS); im.paste(full,(50,180)); y=180+full.height+40
def box(x0,y0,x1,y1):  # page coordinates of the 150 dpi print -> ring on the big crop
    g=lambda x,y_:(50+(x-112)*k*s,180+(y_-192)*k*s); d.rounded_rectangle([*g(x0,y0),*g(x1,y1)],10,outline=RED,width=6)
box(546,223,621,237.5); box(546,651.8,621,665.8)
d.line([(50,y),(W-50,y)],(190,198,204),3); y+=30; d.text((50,y),"Try it: one cell, 20 to 30",INK,f(46)); y+=80
for t,p,c in [("Today",a,INK),("You type 30",b,RED)]:
    d.text((50,y+34),t,c,f(36)); x=330
    for y0 in (223.5,652.4):
        c1=cut(p,250,y0,622,y0+13); q=2.1*330/150/k; c1=c1.resize((int(c1.width*.98),int(c1.height*1.0)*1),Image.LANCZOS) if 0 else c1; w=780; c1=c1.resize((w,int(c1.height*w/c1.width)),Image.LANCZOS); im.paste(c1,(x,y+38)); d.rectangle([x,y+36,x+w,y+40+c1.height],outline=(190,198,204),width=2); x+=w+40
    y+=100
y+=20; y+=0; d.text((50,y),"Not joined to the game yet: a coder must first build the loader. Until then it only shows what would follow.",RED,f(34)); im.crop((0,0,W,y+80)).save("SYS-SHEET-1_picture.png"); print(y+80)
