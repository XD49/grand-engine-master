from PIL import Image, ImageDraw, ImageFont
S=2; c=40*S; K=0.866
img=Image.new("RGB",(680*S,570*S),"#FFFFFF"); d=ImageDraw.Draw(img)
try:
    fb=ImageFont.truetype("arialbd.ttf",15*S); fs=ImageFont.truetype("arial.ttf",13*S)
except: fb=fs=ImageFont.load_default()
def scene(left,top,nx,ny,walls,label,sub,person=None):
    left*=S; top*=S; ox=left+ny*c*K; oy=top+1.9*c
    P=lambda x,y,z:(ox+(x-y)*c*K, oy+(x+y)*c*0.5-z*c)
    def poly(pts,fill,st): d.polygon([P(*p) for p in pts],fill=fill,outline=st)
    for i in range(nx):
        for j in range(ny): poly([(i,j,0),(i+1,j,0),(i+1,j+1,0),(i,j+1,0)],"#EDF1F4","#AEBAC3")
    has=set(walls); bs=[]; a,b,h=0.3125,0.6875,0.875
    for (i,j) in walls:
        E,W,So,N=(i+1,j) in has,(i-1,j) in has,(i,j+1) in has,(i,j-1) in has
        if E and W and not N and not So: bs.append((i,j+a,0,i+1,j+b,h,'w')); continue
        if N and So and not E and not W: bs.append((i+a,j,0,i+b,j+1,h,'w')); continue
        bs.append((i+.25,j+.25,0,i+.75,j+.75,1,'w'))
        if E: bs.append((i+.75,j+a,0,i+1,j+b,h,'w'))
        if W: bs.append((i,j+a,0,i+.25,j+b,h,'w'))
        if So: bs.append((i+a,j+.75,0,i+b,j+1,h,'w'))
        if N: bs.append((i+a,j,0,i+b,j+.25,h,'w'))
    if person: bs.append((person[0]+.28,person[1]+.35,0,person[0]+.72,person[1]+.65,1.8,'p'))
    bs.sort(key=lambda o:o[0]+o[3]+o[1]+o[4])
    for x0,y0,z0,x1,y1,z1,t in bs:
        w=t=='w'; st="#4A3622" if w else "#3A3F47"
        poly([(x1,y0,z0),(x1,y1,z0),(x1,y1,z1),(x1,y0,z1)],"#8C6A42" if w else "#6B7280",st)
        poly([(x0,y1,z0),(x1,y1,z0),(x1,y1,z1),(x0,y1,z1)],"#6E5233" if w else "#4B5563",st)
        poly([(x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)],"#B8915F" if w else "#9CA3AF",st)
    cx=left+(nx+ny)*c*K/2; by=oy+(nx+ny)*c*0.5+10*S
    d.text((cx,by),label,font=fb,fill="#222",anchor="mt"); d.text((cx,by+20*S),sub,font=fs,fill="#555",anchor="mt")
scene(50,10,3,3,[(1,1)],"One piece alone","A single pole, half a cell wide")
scene(340,10,5,3,[(i,1) for i in range(5)],"Straight run","Middle poles vanish, solid wood wall")
scene(40,285,4,4,[(0,1),(1,1),(2,1),(2,2),(2,3)],"Corner","The corner keeps its pole")
scene(350,285,4,4,[(0,0),(1,0),(2,0),(3,0),(0,1),(0,2),(0,3),(1,3),(2,3),(3,3),(3,1)],"Pen with a gap","Person 1.8 m, wall 1 m",(1,1))
img.save("fence_minecraft_wall_wood_v1.png")
