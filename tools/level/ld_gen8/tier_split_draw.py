# LD-TIER-SPLIT-1: the map of one split. python tier_split_draw.py <bio> <foundry> <splits> <rails> <out.png> <seed> "14 6 2 2"
import sys,json; _q=sys.argv; sys.argv=['x',_q[1],_q[2],'.','none']; from foundry_draw import *
s=int(_q[6]); sp=_q[7]; z,f,o,J=load(s); R=json.load(open(f'{_q[4]}/r{s}.json'))[sp]; w=1048; top=110; im=Image.new('RGB',(W,2300),BG); g=ImageDraw.Draw(im); n=[int(v) for v in sp.split()]; head(g,f'{sum(n)} daughters, {" / ".join(map(str,n))}, seed {s}',SUB+' One idea.'); P=lambda i:(16+(i[1]+.5)/N*w,top+w-(i[0]+.5)/N*w)
m=Image.new('RGB',(W,top+w),BG); m.paste(img(base(z,f,False),(0,N,0,N),w),(16,top)); h=ImageDraw.Draw(m); lines(h,P,dict(rail={b:dict(line=v) for b,v in R['line'].items()},mast={}),.8); reach=800*w/(N*C)
NM={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; TN={}; cnt={}
for b,a in R['at'].items(): x,y=P(a); h.ellipse((x-reach,y-reach,x+reach,y+reach),outline=(170,120,104),width=2)
for b,a in sorted(R['at'].items(),key=lambda v:int(v[0])):
    t=[17,18,27,28,37,38,47,48].index(int(b)%100)+1; cnt[t]=cnt.get(t,0)+1; first=int(b)<100; dot(h,P(a),str(t),19,DARK if first else (236,226,206),(255,255,255) if first else INK,size=26)
gate(h,P,o,17); home(h,P,J,11); im.paste(m.crop((16,top,16+w,top+w)),(16,top)); y=top+w+20
L=[(('box',(40,110,190)),'Home'),(('sq','M',INK,(255,255,255)),"The mother's gate"),(('dot','1',DARK,(255,255,255)),'One of the first eight'),(('dot','1',(236,226,206),INK),'One of the 16 more'),(('line',(94,70,52)),'Rail'),(('ring',),'How far patrols go, 800 m *')]
for i,(q,t) in enumerate(L): key(g,20,y+i*40,q,t)
for t in range(1,9): b=[17,18,27,28,37,38,47,48][t-1]; key(g,480,y+(t-1)*40,('dot',str(t),DARK,(255,255,255)),f'{NM[b]}, tier {b//10}: {cnt[t]}')
y+=8*40+10
for i,t in enumerate(['* My own guess, not decided. The rail is as my tool lays it.','Greys are the four tiers, darker is harder. Purple is the summit.','The boss is in one of each type. The others are repeat raids.'][:2]): text(g,20,y+i*34,t)
im=im.crop((0,0,W,y+34*2+14)); im.save(_q[5]); print(im.size,cnt)
