# LD-CLIFF-1 pictures: python cliff_draw.py <outdir> [ways|maps]
from cliff import *
OUT=sys.argv[1]; WHAT=(sys.argv+['x','x'])[2]; LINE=(92,40,58); GATE=(70,120,84); HAND=(60,92,150); UPC=(176,180,186)
def goal(d):   # the place above the line that a bare-hand way brings nearest: gentle ground, 300-1300 m out, 30 m or more over the start
    ok=d['up']&(maximum_filter(d['sl'],size=3)<=22)&(d['D']<1300)&(d['D']>300)&(d['W']<=0)&np.isfinite(d['t_foot'])&(d['H']-d['h0']>30); return np.unravel_index(np.where(ok,d['t_foot']-d['t_hand'],-1).argmax(),ok.shape)
def rt(d,k,i,m,col,w,dash):
    p=path(d['p_'+k],i); m.line(d['X'].ravel()[p],d['Z'].ravel()[p],col,w,dash)
def seedsheet_(s):
    d=world(s); c=d['cell']; W=d['N']*c; st=d['start']; B=3200.; x0=min(max(0,st[0]-B/2),W-B); z0=min(max(0,st[1]-B/2),W-B); a,b,e,f=int(z0/c),int((z0+B)/c),int(x0/c),int((x0+B)/c); box=(e*c,a*c,f*c,b*c); inb=lambda z,x:a<=z<b and e<=x<f
    u=d['up']; ed=binary_dilation(u)&~u; gz,gx=goal(d); gi=gz*d['N']+gx; o=[]
    im=rgb(shade(d)*.5+.36); mix(im,u,(112,116,124),.5); mix(im,d['W']>.4,ICE,1); m=M(d,up(im[a:b,e:f]),box)
    big=np.array(Image.fromarray((ed[a:b,e:f][::-1]*255).astype('u1')).resize((SZ,SZ),Image.BILINEAR))>110; A=np.array(m.im); A[big]=LINE; m.im=Image.fromarray(A); m.g=ImageDraw.Draw(m.im)
    rt(d,'foot',gi,m,GATE,6,True); rt(d,'hand',gi,m,HAND,6,True)
    for z,x in d['b']:
        if inb(z,x): p,q=m.p(d['X'][z,x],d['Z'][z,x]); m.g.polygon([(p,q-17),(p+15,q+11),(p-15,q+11)],fill=HAND,outline=(255,255,255)); m.keep(d['X'][z,x],d['Z'][z,x],15)
    for z,x in d['g']:
        if inb(z,x): p,q=m.p(d['X'][z,x],d['Z'][z,x]); m.g.ellipse((p-15,q-15,p+15,q+15),fill=GATE,outline=(255,255,255),width=3); m.keep(d['X'][z,x],d['Z'][z,x])
    start(m,'Crash'); X,Z=d['X'][gz,gx],d['Z'][gz,gx]; p,q=m.p(X,Z); m.g.ellipse((p-14,q-14,p+14,q+14),fill=(250,250,250),outline=INK,width=4); m.keep(X,Z)
    m.tag(X,Z,f"By hand {d['t_hand'].flat[gi]:.0f} min, on foot {d['t_foot'].flat[gi]:.0f} min",26)
    for z,x in d['g']:
        if inb(z,x): m.tag(d['X'][z,x],d['Z'][z,x],f"Walking gate, {d['t_foot'][z,x]:.0f} min",22)
    o.append(m.im)
    sv=d['t_foot']-d['t_hand']; im=rgb(shade(d)*.5+.4); k=u&(d['sl']<=42)&np.isfinite(sv)
    mix(im,k&(sv<5),(214,216,220),.7); mix(im,k&(sv>=5)&(sv<15),(150,170,205),.8); mix(im,k&(sv>=15),(62,88,140),.85); mix(im,d['W']>.4,ICE,1); m=M(d,up(im[a:b,e:f]),box); A=np.array(m.im); A[big]=LINE; m.im=Image.fromarray(A); m.g=ImageDraw.Draw(m.im); start(m,'Crash'); o.append(m.im)
    n=k&(d['D']<2000)&(d['W']<=0); e_=d['home']&binary_dilation(u)
    leg=[('box',(190,193,197),'Below the line, his first land'),('box',(128,132,140),'Above the line'),('line',LINE,'The cliff line, about 25 m high'),('dot',GATE,'Gate: he can walk up here'),('tri',HAND,'Way up with bare hands'),('dash',GATE,'Way to the place, on foot'),('dash',HAND,'Way to the place, by hand'),('box',ICE,'Lake')]
    leg2=[('box',(214,216,220),'Less than 5 minutes saved'),('box',(150,170,205),'5 to 15 minutes saved'),('box',(72,97,146),'15 minutes or more saved'),('box',(150,152,156),'Below the line, or too steep')]
    sheet(f'The first cliff line, seed {s}',[f"The line runs about {d['h']:.0f} m over the crash. Nearest point: {d['D'][e_].min():.0f} m away. Map side: 3.2 km.",'The land is the generator\'s own. The cliff is my rule, not built. Times are walking times.'],[(o[0],'Where it runs, and the ways up',leg),(o[1],f"What bare hands save: 5 min or more on {(sv[n]>=5).mean()*100:.0f}% of the land",leg2)],f'{OUT}/cliff_seed{s}.png')
def man(g,x,y,k,col=INK):   # 1.8 m tall at k px per metre, feet at x,y
    g.ellipse((x-.13*k,y-1.8*k,x+.13*k,y-1.54*k),fill=col); g.rounded_rectangle((x-.2*k,y-1.5*k,x+.2*k,y-.8*k),4,fill=col); g.line((x-.09*k,y-.85*k,x-.12*k,y),fill=col,width=int(.15*k)); g.line((x+.09*k,y-.85*k,x+.12*k,y),fill=col,width=int(.15*k))
def ways():
    W=1080; S=Image.new('RGB',(W,1930),BG); g=ImageDraw.Draw(S); g.text((20,12),'Two ways up the same cliff',font=F(44,True),fill=INK)
    g.text((20,70),'Side view, true scale. The cliff is 25 m high. The man is 1.8 m tall.',font=F(25),fill=INK); g.text((20,104),'Shelves are never more than 6 m apart, so a fall costs half his health, not his life.',font=F(25),fill=INK)
    def one(y0,title,face,shelf,notes,col):
        k=24.; g.text((20,y0),title,font=F(32,True),fill=INK); by=y0+800; x=130.; y=by; P=[(20,by),(x,y)]; mid=[]; fl=[]
        run=6.25/np.tan(np.radians(face))
        for i in range(4):
            a=(x,y); x+=run*k; y-=6.25*k; P.append((x,y)); mid.append(((a[0]+x)/2,(a[1]+y)/2)); 
            if i<3: fl.append((x+shelf*k/2,y)); x+=shelf*k; P.append((x,y))
        top=(x,y); g.polygon(P+[(W-20,y-6),(W-20,by+60),(20,by+60)],fill=(118,122,130)); pts=P+[(W-20,y-6)]
        for a,b in zip(pts,pts[1:]):
            if abs(b[1]-a[1])<10: g.line((a[0],a[1]-3,b[0],b[1]-3),fill=(252,252,253),width=12)
            else: g.line((*a,*b),fill=col,width=9)
        man(g,75,by-8,k); man(g,fl[1][0],fl[1][1]-8,k); man(g,top[0]+60,top[1]-10,k)
        xx=W-60; g.line((xx,by,xx,top[1]),fill=(245,245,246),width=3); g.line((xx-10,by,xx+10,by),fill=(245,245,246),width=3); t='25 m'; g.rectangle((xx-76,(by+top[1])/2-18,xx-8,(by+top[1])/2+18),fill=(250,250,250),outline=INK); g.text((xx-70,(by+top[1])/2-17),t,font=F(24,True),fill=INK)
        def lab(px,py,t): 
            w=g.textlength(t,font=F(22,True)); g.rectangle((px,py,px+w+12,py+32),fill=(250,250,250),outline=INK); g.text((px+6,py),t,font=F(22,True),fill=INK)
        lab(mid[0][0]+34,mid[0][1]-6,f'{face} degrees'); lab(mid[1][0]+34,mid[1][1]-6,'6 m of height'); lab(fl[2][0]+44,fl[2][1]+14,f'Shelf, {shelf:.0f} m deep')
        yy=y0+56
        for t in notes: g.text((20,yy),t,font=F(24),fill=INK); yy+=32
    one(150,'With bare hands, from the first day',57,3.,['Four faces he can climb by hand (up to 60 degrees).','About 25 of 100 stamina, and about 40 seconds.','One such way each 450 m of cliff.'],HAND)
    one(1040,'With climbing gear, anywhere on the line',75,2.,['Steep walls. Bare hands are refused.','One wall takes 35-47% of the bar, so he rests on a shelf.','About 55 seconds with rests.'],LINE)
    S.save(f'{OUT}/cliff_ways.png'); print(S.size)
if __name__=='__main__':
    if WHAT!='maps': ways()
    if WHAT!='ways':
        for s in(1,2,3): seedsheet_(s)
