# FOUNDRY-RULES-1: the two maps. python rules_draw.py <bio> <foundry> <places> <rails> <out folder> <seed> <second seed for the rail>
import sys,json; _r=sys.argv; sys.argv=['x',_r[1],_r[2],'.','none']; from foundry_draw import *; from density_count import field,Foot; from eight import way
PL,RA,OUT_=_r[3:6]; S1,S2=int(_r[6]),int(_r[7]); SP='14 6 2 2'; NM={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; NO={b:i+1 for i,b in enumerate(NM)}; GR={.06:(96,150,110),.1:(70,120,160),.15:(214,170,70),.25:(190,50,40)}
def T(g,x,y,t,z_=27,b=False): g.text((x,y),t,font=F(z_,b),fill=INK); assert x+g.textlength(t,font=F(z_,b))<=W-6,t
def land(s,w):
    z,f,o,J=load(s); m=img(base(z,f,False),(0,N,0,N),w*2); P=lambda i:((i[1]+.5)/N*w*2,w*2-(i[0]+.5)/N*w*2); return m,ImageDraw.Draw(m),P,o,J,json.load(open(f'{PL}/f{s}.json'))['35'][SP]['pick']
def mark(h,p,col,r,sq=False,t=None,z_=34): x,y=p; (h.rectangle if sq else h.ellipse)((x-r,y-r,x+r,y+r),fill=col,outline=(255,255,255),width=4); t and h.text((x,y),t,font=F(z_,True),fill=(255,255,255),anchor='mm')
def ends(h,P,o,J): mark(h,P(J['start']),(40,110,190),22,True); mark(h,P(o['gate']),INK,22,True,'M',30)
def places():
    w=1040; im=Image.new('RGB',(W,1800),BG); g=ImageDraw.Draw(im); T(g,20,10,f'The 24 daughters by the rules, seed {S1}',42,True); T(g,20,66,'12 km study land from my tools. Not the game. Darker grey: a harder tier.'); m,h,P,o,J,pk=land(S1,w); d=field('n',S1); fo=Foot(d); t=lambda x:float(d['t'][tuple(fo.cells[fo.node(x[1:3])])]); K=[]
    for b in(17,27,37,47): x=min((x for x in pk if x[0]==b),key=t); K.append(t(x)); l=[P(i) for i in way(d,tuple(int(v) for v in fo.cells[fo.node(x[1:3])]))[::3]]; h.line(l,fill=(250,250,250),width=15,joint='curve'); h.line(l,fill=(28,30,34),width=8,joint='curve')
    ends(h,P,o,J); [mark(h,P(x[1:3]),DARK,27,bool(x[4]),str(NO[x[0]])) for x in pk]; im.paste(m.resize((w,w),Image.LANCZOS),(20,112)); y=1166
    for i,b in enumerate(NM): x0,y0=20+(i%2)*520,y+(i//2)*42; g.ellipse((x0,y0+4,x0+30,y0+34),fill=DARK); g.text((x0+15,y0+19),str(NO[b]),font=F(21,True),fill=(255,255,255),anchor='mm'); n=[x for x in pk if x[0]==b]; T(g,x0+42,y0,f'{NM[b]}: {len(n)}')
    y+=182; g.ellipse((20,y+4,50,y+34),fill=DARK); T(g,62,y,'Walled compound'); g.rectangle((540,y+4,570,y+34),fill=DARK); T(g,582,y,'Fortress on steep ground'); y+=42; g.rectangle((20,y+4,50,y+34),fill=(40,110,190)); T(g,62,y,'Home'); g.rectangle((540,y+4,570,y+34),fill=INK); g.text((555,y+19),'M',font=F(21,True),fill=(255,255,255),anchor='mm'); T(g,582,y,"The mother's gate"); y+=56
    g.line((20,y+20,60,y+20),fill=INK,width=6); T(g,76,y,'The way out, on foot from home:'); y+=40; T(g,76,y,', '.join(f'{NM[b]} {v/1000:.1f} km' for b,v in zip((17,27,37,47),K))); im.crop((0,0,W,y+56)).save(f'{OUT_}/places_map.png'); print(S1,[round(v) for v in K])
def rail():
    w=1040; im=Image.new('RGB',(W,2700),BG); g=ImageDraw.Draw(im); T(g,20,10,'The rail from the mother to her daughters',42,True); T(g,20,66,'12 km study land from my tools. Not the game.'); y=116
    for s in(S1,S2):
        m,h,P,o,J,pk=land(s,w); R=json.load(open(f'{RA}/r{s}.json')); q=sorted((v for v in R.values() if v['line']),key=lambda v:v['climb']); n={}; none=[]
        for v in q: l=[P(i) for i in v['line']]; h.line(l,fill=(250,250,250),width=16,joint='curve')
        for v in q: h.line([P(i) for i in v['line']],fill=GR[v['climb']],width=9,joint='curve')
        for x in pk: k=n.get(x[0],0); n[x[0]]=k+1; v=R[str(x[0]*100+k)]; mark(h,P(x[1:3]),DARK if v['line'] else (250,250,250),20,bool(x[4])); none+=[] if v['line'] else [x]
        for x in none: u=P(x[1:3]); h.ellipse((u[0]-40,u[1]-40,u[0]+40,u[1]+40),outline=INK,width=7)
        ends(h,P,o,J); T(g,20,y,f'Seed {s}: '+('every daughter has rail' if not none else f"{len(none)} daughter{'s' if len(none)>1 else ''} without rail (white, black ring)"),32,True); im.paste(m.resize((w,w),Image.LANCZOS),(20,y+50)); y+=1110
        print(s,{c:sum(v['climb']==c for v in q) for c in GR},len(none))
    T(g,20,y,'Steepest part of the whole line to that daughter:',29,True); y+=44
    for i,(c,t) in enumerate(((.06,'up to 6 %, a plain train'),(.1,'up to 10 %'),(.15,'up to 15 %'),(.25,'up to 25 %, cable or toothed'))): x0=20+(i%2)*500; y0=y+(i//2)*42; g.line((x0,y0+20,x0+44,y0+20),fill=GR[c],width=9); T(g,x0+58,y0,t)
    y+=92; T(g,20,y,'Where lines share a track, the steeper colour is on top.'); im.crop((0,0,W,y+50)).save(f'{OUT_}/rail_map.png')
places(); rail()
