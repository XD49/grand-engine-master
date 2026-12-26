# FOUNDRY-RULES-1: the order of the bosses on a land where it breaks and on one where it holds. python order_draw.py <bio> <foundry> <places before> <spread before> <places after> <spread after> <out folder> <seed that broke> <seed that held>
import sys,json; _o=sys.argv; sys.argv=['x',_o[1],_o[2],'.','none']
from foundry_draw import *
NM={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; TC={1:(98,128,112),2:(86,112,150),3:(128,92,140),4:(60,60,66)}; RED=(176,40,40)
def T(g,x,y,t,z_=27,b=False,c=None): g.text((x,y),t,font=F(z_,b),fill=c or INK); assert x+g.textlength(t,font=F(z_,b))<=W-6,t
def one(g,im,y,s,PL,SP_,title):
    w=1040; z,f,o,J=load(s); m=img(base(z,f,False),(0,N,0,N),w*2); h=ImageDraw.Draw(m); P=lambda i:((i[1]+.5)/N*w*2,w*2-(i[0]+.5)/N*w*2)
    A=[x for x in json.load(open(f'{SP_}/s{s}.json'))['before']['all'] if x['layer']=='daughter']; M=[min((x for x in A if x['kind']==b),key=lambda x:x['walk']) for b in NM]; M.sort(key=lambda x:x['walk'])
    late=lambda x:any(v['tier']<x['tier'] and v['walk']>=x['walk'] for v in M)
    for x in A: p=P(x['at']); h.ellipse((p[0]-13,p[1]-13,p[0]+13,p[1]+13),fill=(150,150,152),outline=(255,255,255),width=3)
    p=P(J['start']); h.rectangle((p[0]-24,p[1]-24,p[0]+24,p[1]+24),fill=(40,110,190),outline=(255,255,255),width=4)
    for x in M:
        p=P(x['at']); r=36
        if late(x): h.ellipse((p[0]-52,p[1]-52,p[0]+52,p[1]+52),outline=RED,width=10)
        h.ellipse((p[0]-r,p[1]-r,p[0]+r,p[1]+r),fill=TC[x['tier']],outline=(255,255,255),width=4); h.text(p,str(x['tier']),font=F(46,True),fill=(255,255,255),anchor='mm')
    T(g,20,y,title,32,True); im.paste(m.resize((w,w),Image.LANCZOS),(20,y+48)); y+=1104
    for i,x in enumerate(M): x0=20+(i%2)*520; y0=y+(i//2)*42; g.ellipse((x0,y0+3,x0+32,y0+35),fill=TC[x['tier']]); g.text((x0+16,y0+19),str(x['tier']),font=F(23,True),fill=(255,255,255),anchor='mm'); T(g,x0+44,y0,f"{i+1}.  {NM[x['kind']]}  {x['walk']/1000:.1f} km",27,late(x),RED if late(x) else None)
    print(s,[(x['tier'],round(x['walk'])) for x in M]); return y+186
B,H_=int(_o[8]),int(_o[9])
for nm,L in(('order_map',((B,_o[3],_o[4],f'Seed {B}, before: the order breaks'),(H_,_o[5],_o[6],f'Seed {H_}: the order holds'))),('order_mended',((B,_o[5],_o[6],f'Seed {B}, placed again: the order holds'),))):
    im=Image.new('RGB',(W,2960),BG); g=ImageDraw.Draw(im); T(g,20,10,'Which boss does he reach first?',42,True); T(g,20,66,'12 km study land from my tools. Not the game.'); y=112
    T(g,20,y,'The number is the tier. The list is the order on foot from home.'); y+=42; T(g,20,y,'Blue: home. Small grey dots: the other daughters.'); y+=42
    if nm=='order_map': T(g,20,y,'Red: a harder tier that comes too early.',27,True,RED); y+=50
    for a in L: y=one(g,im,y,*a)
    im.crop((0,0,W,y)).save(f'{_o[7]}/{nm}.png')
