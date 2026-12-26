# LD-GIANT-5: the pure rule and the line that follows the land. LDGEN2_DATA=<lands> python tierline_draw.py <biome cache> <out.png> <two seeds>
import sys; _t=sys.argv; sys.argv=[_t[0],_t[1],'.']; from biomes12 import *; from PIL import Image,ImageDraw,ImageFont
INK=(28,30,34); BG=(228,230,233); F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s); G=[(236,238,240),(200,205,212),(160,166,176),(112,118,130)]; W=1080; w=1048
im=Image.new('RGB',(W,120+2*(w//2+52)*1+0),BG); hh=640; im=Image.new('RGB',(W,190+2*(hh+54)),BG); g=ImageDraw.Draw(im); g.text((20,8),'The tier borders now follow the land',font=F(42,True),fill=INK); g.text((20,66),'New 12 km land, by my tools. Not a picture from the game.',font=F(25),fill=INK)
g.line((22,122,82,122),fill=(188,60,60),width=7); g.text((94,103),'Before: the pure rule',font=F(27),fill=INK); g.line((500,122,560,122),fill=INK,width=7); g.text((572,103),'Now',font=F(27),fill=INK); g.rectangle((700,109,726,135),fill=INK,outline=(255,255,255),width=3); g.text((738,103),'Start',font=F(27),fill=INK)
for n,s in enumerate(_t[3:5]):
    d=field('n',int(s)); B=np.load(f'{_t[1]}/b{s}.npz')['B']; L=d['L']; k=np.where(L,1,0); up,t=d['up'],d['t']
    for T,(q,h) in enumerate(((1500,95),(3000,191),(4500,286)),2): k[L&(t>=q)&(up>=h)]=T
    N=B//10; P=d['S']['peak']; i=d['i']; cz,cx=int((i[0]+P[1]/d['cell'])/2),int((i[1]+P[0]/d['cell'])/2); half=330; hz=int(half*hh/w); z0,x0=max(0,min(d['n']-2*hz,cz-hz)),max(0,min(d['n']-2*half,cx-half)); sl=np.s_[z0:z0+2*hz,x0:x0+2*half]
    gz,gx=np.gradient(uniform_filter(d['H'],2),d['cell']); I=np.full((*B.shape,3),250.); 
    for T in(1,2,3,4): I[N==T]=G[T-1]
    I[N==5]=(122,74,132)
    I*=np.where(L,np.clip(1+.45*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.68,1.16),1)[...,None]; v=Image.fromarray(np.clip(I,0,255).astype('u1')[sl][::-1]).resize((w,hh),Image.LANCZOS); y=150+n*(hh+54); g.text((20,y),f'Seed {s}',font=F(30,True),fill=INK); q=ImageDraw.Draw(v); import contourpy
    for K,c,wd in((k,(188,60,60),4),(N,INK,5)):
        for T in(2,3,4):
            for l in contourpy.contour_generator(z=(K>=T)[sl].astype(float)).lines(.5):
                if len(l)>24: q.line([(float((x+.5)/(2*half)*w),float(hh-(z+.5)/(2*hz)*hh)) for x,z in l],fill=c,width=wd,joint='curve')
    X,Y=(i[1]-x0)/(2*half)*w,hh-(i[0]-z0)/(2*hz)*hh; q.rectangle((X-12,Y-12,X+12,Y+12),fill=INK,outline=(255,255,255),width=3); im.paste(v,(16,y+44))
im.save(_t[2]); print(im.size)
