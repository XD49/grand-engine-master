# the card's picture: the tab Enemies before (Excel print of the old build) and now (pdf export of the real Google Sheet)
#   python -B make_picture.py <folder with pylib, pa/tab_7.pdf, pa/tab_13.pdf, g.pdf>
import sys; S=sys.argv[1]; sys.path.insert(0,S+"/pylib"); import pymupdf; from PIL import Image,ImageDraw,ImageFont
f=lambda z,bold=True:ImageFont.truetype("arialbd.ttf" if bold else "arial.ttf",z); INK=(30,38,45); RED=(200,60,40); GRN=(40,130,80); GR=(80,90,98); W=1980
def crop(pdf,page,first,last,right,rings=()):      # from the row holding `first` to the row holding `last`, left edge to the word `right`
    p=pymupdf.open(f"{S}/{pdf}")[page]; a=p.search_for(first)[0]; ys=[r for r in p.search_for(last) if r.y0>=a.y0-1]; b=ys[0]; x1=p.search_for(right)[0].x0-2; x0=a.x0-2; q=pymupdf.Rect(x0,a.y0-.9,x1,b.y1+.4); z=1880/q.width
    m=p.get_pixmap(matrix=pymupdf.Matrix(z,z),clip=q); im=Image.frombytes("RGB",(m.width,m.height),m.samples); d=ImageDraw.Draw(im)
    for t in rings:
        for r in p.search_for(t):
            if q.contains(r): d.rounded_rectangle([3,(r.y0-q.y0)*z-5,im.width-4,(r.y1-q.y0)*z+5],8,outline=RED,width=4)
    return im
parts=[("t","The balance sheet: each number now stands once",INK,54),("s","No number of the game was changed. 'Now' is printed from your Google Sheet, 'before' from its spare copy.",GR,32),
("t","Before: the tab Enemies had the same machine twice",RED,40),("i",crop("pa/tab_7.pdf",0,"swarm.health","patrol.bite_every_s","Lowest",("patrol.health","patrol.bite")))
,("t","Before: the tab Homes had 168 rows for 102 numbers",RED,40),("i",crop("pa/tab_13.pdf",0,"world.day_min","world.night_min","File and line")),
("t","Now: one health and one bite time, in the raid and on patrol",GRN,40),("i",crop("g.pdf",6,"swarm.health","swarm.bite_wind_s","Lowest")),
("t","Now: on patrol only the bite is its own number",GRN,40),("i",crop("g.pdf",8,"patrol.bite","patrol.after_axe_s","Lowest")),
("t","Now: 66 old copies are in a grey tab at the end. You never need it.",GRN,40),("i",crop("g.pdf",15,"world.day_min","world.start_hour","File and line"))]
im=Image.new("RGB",(W,4000),"white"); d=ImageDraw.Draw(im); y=40
for q in parts:
    if q[0]=="i": im.paste(q[1],(50,y)); d.rectangle([48,y-2,52+q[1].width,y+q[1].height+2],outline=(190,198,204),width=2); y+=q[1].height+45
    else: d.text((50,y),q[1],q[2],f(q[3],q[0]=="t")); y+=q[3]+(28 if q[0]=="s" else 18)
im.crop((0,0,W,y)).save("SYS-SHEET-1_picture.png"); print(y)
