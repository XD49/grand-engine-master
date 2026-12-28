# LD-SIZE-1 pictures. LDGEN2_DATA=<folder with a_1, b_1, c_1> python sizes_draw.py <outdir>
import sys; _d=sys.argv; import sizes; from sizes import *; from PIL import Image,ImageDraw,ImageFont; from skyline import view
OUT=_d[1]; INK=(28,30,34); BG=(228,230,233); T4=[(226,231,238),(176,186,199),(112,126,146),(44,60,86)]; F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s); PX=52
def mapim(d,k):
    c=d['cell']; H=d['up']; gz,gx=np.gradient(H,c); I=np.full((*H.shape,3),250.)
    for v in range(4): I[k==v+1]=T4[v]
    I*=np.where(d['L'],np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.72,1.15),1)[...,None]; L=d['L']; zz,xx=np.nonzero(L); n=d['n']; w=int(n*c/1000*PX); return Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS)
def main():
    D=[one(n) for n in 'abc']; W=1080; ims=[mapim(d,k) for _,d,k in D]; y1=150; y2=y1+int(12*PX)+60; im=Image.new('RGB',(W,y2+16*PX+150),BG); g=ImageDraw.Draw(im)
    def t(x,y,s,z=25,b=False): g.text((x,y),s,font=F(z,b),fill=INK); assert x+g.textlength(s,font=F(z,b))<=W-8,s
    t(20,10,'One land at three sizes, seed 1',44,True); t(20,68,'All three maps have the same scale. Darker is a higher tier.'); t(20,102,'Maps from my tools, not pictures from the game.')
    for q,(o,d,k),x,y,name in zip(ims,D,(16,440,16),(y1+4*PX,y1,y2),('8 km','12 km','16 km')):
        im.paste(q,(x,y)); w=q.size[0]; s=w/(d['n']*d['cell']); p=lambda X,Z:(x+X*s,y+w-Z*s); a,b=p(*d['st']); g.rectangle((a-8,b-8,a+8,b+8),fill=INK,outline=(255,255,255),width=2); a2,b2=p(*d['S']['peak']); g.polygon([(a2,b2-12),(a2+12,b2+9),(a2-12,b2+9)],fill=(255,255,255),outline=INK)
        g.rectangle((x+4,y+4,x+16+g.textlength(name,font=F(32,True)),y+48),fill=(250,250,250),outline=INK); t(x+10,y+3,name,32,True)
    x=16+16*PX+14; y=y2
    for v in range(4): g.rectangle((x,y,x+34,y+26),fill=T4[v],outline=INK); t(x+44,y-4,f'Tier {v+1}',26); y+=42
    g.rectangle((x+8,y+4,x+24,y+20),fill=INK); t(x+44,y-4,'Start',26); y+=42; g.polygon([(x+16,y),(x+28,y+21),(x+4,y+21)],fill=(255,255,255),outline=INK); t(x+44,y-4,'Top',26); y+=60
    r=.3*PX; g.ellipse((x+17-r,y,x+17+r,y+2*r),fill=(190,150,96),outline=INK,width=2); t(x+44,y-6,'A common',26); t(x+44,y+26,'Valheim',26); t(x+44,y+58,'biome,',26); t(x+44,y+90,'600 m',26); y+=150
    g.line((x,y,x+2*PX,y),fill=INK,width=7); t(x,y+8,'2 km',26,True); yb=y2+16*PX+14; t(20,yb,'Near the start only the mix of low and high ground is alike.',26,True); t(20,yb+38,'The hills and valleys there are other ones on each land.',25); t(20,yb+72,'The square is the start, the triangle is the top of the mountain.',25)
    im.save(OUT+'/three_sizes.png'); print(im.size)
    # the mountain from the start
    vs=[]
    for (o,d,k),name in zip(D,('8 km','12 km','16 km')):
        H=d['H']; v,_=view(H,d['cell'],(*d['st'],d['h0']+1.7),d['S']['peak'],fov=62,W=2160,up=19,down=4); an=np.degrees(np.arctan2(o['top'],o['top_far'])); vs.append((v.resize((1080,int(v.size[1]/2)),Image.LANCZOS),f"{name}: the top is {o['top_far']/1000:.1f} km away, "+("a near hill hides it. One start rule is off" if name=='16 km' else f"{an:.0f}° up"))); print(name,an)
    H=130+sum(v.size[1]+58 for v,_ in vs); im=Image.new('RGB',(W,H),BG); g=ImageDraw.Draw(im); t(20,10,'The mountain from the start, seed 1',44,True); t(20,70,'Drawn from the heights by my tools. Not a picture from the game.'); y=120
    for v,s in vs: t(20,y+4,s,28,True); im.paste(v,(0,y+46)); y+=v.size[1]+58
    im.save(OUT+'/three_skylines.png'); print(im.size)
main()
