# LD-GIANT-3 pictures. LDGEN2_DATA=<folder> python open_draw.py <outdir> sky|map|light <seeds...>
import sys,os; _q=sys.argv; import open_count; from open_count import *; from PIL import Image,ImageDraw,ImageFont; from skyline import view; from scipy.sparse.csgraph import dijkstra
F=lambda s,b=False:ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',s); INK=(28,30,34); BG=(228,230,233); T4=[(226,231,238),(176,186,199),(112,126,146),(44,60,86)]; W=1080
def sky(d,fov,w,near=0,paint=None,tower=True):   # near = metres from the start straight toward the top
    H=d['H']; st,h0=d['st'],d['h0']
    if near:
        p=np.array(d['S']['peak'][:2]); u=p-np.array(st); st=tuple(np.array(st)+u/np.hypot(*u)*near); h0=float(H[int(st[1]/d['cell']),int(st[0]/d['cell'])])
    U=34 if near else 25
    v,_=view(H,d['cell'],(*st,h0+1.7),d['S']['peak'],fov=fov,W=w*2,up=U,down=4,paint=paint); v=v.resize((w,v.size[1]//2),Image.LANCZOS).convert('RGB'); a=np.asarray(v).astype(int); g=ImageDraw.Draw(v); x=w//2
    r=d['e']; top=float(H.max()); D=float(np.hypot(r['S']['peak'][0]-st[0],r['S']['peak'][1]-st[1])); ppd=w/fov; y=lambda h:(U-np.degrees(np.arctan2(h-h0-1.7,D)))*ppd
    if not tower: return v
    y0,y1=y(top),y(top+TOWER); g.line((x,y0+2,x,y1),fill=(24,26,30),width=max(2,w//270)); s=max(3,w//200); g.ellipse((x-s,y1-s,x+s,y1+s),fill=(250,250,245)); return v
def base(d,k,w,lit=None):
    H=d['up']; gz,gx=np.gradient(H,d['cell']); I=np.full((*H.shape,3),250.)
    for q in range(4): I[k==q+1]=T4[q]
    if lit is not None: I[d['L']&lit]=(244,240,226); I[d['L']&~lit]=(120,124,134)
    I*=np.where(d['L'],np.clip(1+.3*((gx-gz)*.6/np.sqrt(1+gx**2+gz**2)),.72,1.15),1)[...,None]; return Image.fromarray(np.clip(I,0,255).astype('u1')[::-1]).resize((w,w),Image.LANCZOS)
def way(d,i):   # the shortest walk from the start
    H,L,sl=d['H'],d['L'],d['sl']; foot=reach((sl<=42)&L,d['i']); ix,no,r,c,w=cross.edges(foot,H); D,P=dijkstra(coo_matrix((w,(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[d['i']],return_predecessors=True); j=no[tuple(i)]; q=[j]
    while P[q[-1]]>=0: q.append(P[q[-1]])
    return [divmod(int(ix[v]),d['n']) for v in q[::-1]]
def marks(g,d,x,y,w,f):
    n=d['n']; P=lambda i:(x+(i[1]+.5)/n*w,y+w-(i[0]+.5)/n*w); a=P(d['i']); p=d['S']['peak']; b=P((p[1]/d['cell'],p[0]/d['cell'])); s=11*w/1048+3
    if f: l=[P(i) for i in way(d,f['at'])]; g.line(l,fill=(250,250,250),width=int(4+6*w/1048),joint='curve'); g.line(l,fill=INK,width=int(2+3*w/1048),joint='curve'); q=l[-1]; g.ellipse((q[0]-s,q[1]-s,q[0]+s,q[1]+s),fill=(250,250,250),outline=INK,width=3)
    g.rectangle((a[0]-s,a[1]-s,a[0]+s,a[1]+s),fill=INK,outline=(255,255,255),width=2); g.polygon([(b[0],b[1]-s*1.4),(b[0]+s*1.2,b[1]+s),(b[0]-s*1.2,b[1]+s)],fill=(255,255,255),outline=INK)
def head(g,t,s): g.text((20,8),t,font=F(41,True),fill=INK); g.text((20,64),s,font=F(25),fill=INK); assert g.textlength(t,font=F(41,True))<W-30 and g.textlength(s,font=F(25))<W-30,(t,s)
if __name__=='__main__':
    out,kind,seeds=_q[1],_q[2],_q[3:]; sub='12 km land, by my tools. Not a picture from the game.'
    if kind=='sky':
        vs=[]
        for s in seeds: n,q,*m=s.split(':'); o,d,k,v=one3(n,int(q)); vs.append((sky(d,62,1080,int(m[0]) if m else 0),f"Now, 1 km nearer in a straight line. Seed {q}" if m else f"{'Now' if n=='n' else 'Before' if n=='b' else 'The version of this afternoon'}, from the start. Seed {q}. The top is {o['top_far']/1000:.1f} km away")); print(s,o['bowl'],o['light'])
        h=vs[0][0].size[1]; im=Image.new('RGB',(W,110+sum(a.size[1]+56 for a,_ in vs)),BG); g=ImageDraw.Draw(im); head(g,'The mountain from the start',sub)
        for i,(v,t) in enumerate(vs): y=108+sum(a.size[1]+56 for a,_ in vs[:i]); g.text((20,y),t,font=F(28,True),fill=INK); im.paste(v,(0,y+44))
    if kind=='pair':   # name:name seeds...: the same seed on two lands, side by side
        A,vs=seeds[0].split(':'),[]
        for s in seeds[1:]:
            for n in A: d=field(n,int(s)); o=dict(top=round(float(d['up'][d['L']].max())),top_far=round(float(np.hypot(d['S']['peak'][0]-d['st'][0],d['S']['peak'][1]-d['st'][1])))); vs.append((sky(d,62,1080).resize((530,round(530*505/1080)),Image.LANCZOS),s,np.degrees(np.arctan2(o['top'],o['top_far'])))); print(n,s,o['top'],o['top_far'],round(vs[-1][2],1))
        h=vs[0][0].size[1]; im=Image.new('RGB',(W,160+len(vs)//2*(h+52)),BG); g=ImageDraw.Draw(im); head(g,os.environ.get('HEAD_','The mountain from the start, last version and now') if len(seeds)>1 else '',sub); g.text((20,108),os.environ.get('COLA','Last version'),font=F(30,True),fill=INK); g.text((550,108),os.environ.get('COLB','Now'),font=F(30,True),fill=INK)
        for i,(v,s,a) in enumerate(vs): x=5+(i%2)*540; y=152+i//2*(h+52); g.text((x+15,y),f'Seed {s}. The top is {a:.0f}° up',font=F(26),fill=INK); im.paste(v,(x,y+40))
    if kind in('map','light'):
        o,d,k,v=one3('n',int(seeds[0])); w=1048; im=Image.new('RGB',(W,110+w+230),BG); g=ImageDraw.Draw(im); head(g,f'The open mountain, seed {seeds[0]}' if kind=='map' else f"What the tower's light sees, seed {seeds[0]}",sub); im.paste(base(d,k,w,v if kind=='light' else None),(16,110)); f=o['bowl'] if kind=='map' else None; marks(g,d,16,110,w,f); y=110+w+12
        t=lambda x,y,s,b=False:g.text((x,y),s,font=F(27,b),fill=INK)
        if kind=='map':
            for q in range(4): g.rectangle((20+q*170,y+6,56+q*170,y+36),fill=T4[q],outline=INK); t(66+q*170,y+2,f'Tier {q+1}')
            t(20,y+50,'Square: start. Triangle: the tower on the top.'); t(20,y+90,'Line: the shortest walk to the middle of the high pocket (white dot).'); t(20,y+130,f"It is {f['walk']/1000:.1f} km long and ends {f['up']} m above the start.",True); g.line((800,y+30,800+2000/d['cell']/d['n']*w,y+30),fill=INK,width=6); t(800,y+34,'2 km')
        else: g.rectangle((20,y+6,56,y+36),fill=(244,240,226),outline=INK); t(66,y+2,f"Sees the light: {o['light']} % of the land"); g.rectangle((20,y+50,56,y+80),fill=(120,124,134),outline=INK); t(66,y+46,'Does not see it'); t(20,y+94,'Square: start. Triangle: the tower on the top.'); t(20,y+134,f'The light is drawn {TOWER} m over the summit. That height is a guess.')
        print(kind,o)
    im.save(out); print(out,im.size)
