# LD-LOOK-1: a place of tier 1 as he sees it from 300 m, 1.7 m up, on a clear day and in the game's own day fog. python tier1_look_draw.py <spots of tier1_look.py> <near folder> <outdir> <seed> <code> [number] [turn, degrees]
import sys,json,pickle; _a=sys.argv; sys.argv=['x','a','b']; import open_draw; from open_draw import *; from skyline import view; from biomes12 import field; from tier1_forms import face,A16
R=300; NAMES={15:'Rock Wall',16:'Cliff Top',19:'River Fork',17:'The Cut',18:'Still Lake'}
def dayfog(x,h):   # the game's own day fog, first8.fog: a low layer. x = distance, h = height over the crash
    v=np.interp(x,[0,30,90,135,180],[0,.1,.5,.9,.98]); k=np.clip(1-(np.asarray(h,float)+10)/110,0,1); v=v*(.35+.65*k*k*(3-2*k)); return 1-(1-v)*(1-np.clip((x-180)/640,0,1))
def scene(d,z,x,az,fov=62,W=1048,up=20,down=14):   # az = the compass angle from her to his eye
    H=d['H']; c=d['cell']; at=lambda X,Z:float(map_coordinates(H,[[Z/c-.5],[X/c-.5]],order=1)[0]); X,Z=(x+.5)*c,(z+.5)*c; ex,ez=X+R*np.cos(az),Z+R*np.sin(az); eh=at(ex,ez)+1.7; h=at(X,Z); zz,xx=np.indices(H.shape)
    riv=(d['A']>=150e4)&d['L']&(d['icethick']<=.4); ice=d['icethick']>.4; paint=[(ice,(150,172,190)),(riv,(38,46,56))]; o=[]; ppd=W/fov; mid=np.degrees(np.arctan2(h+15-eh,R)); up,down=up+mid*.5,down-mid*.5
    for f in(None,lambda q,y:dayfog(q,y-d['h0'])):
        v,_=view(H,c,(ex,ez,eh),(X,Z),fov=fov,W=W*2,up=up,down=down,paint=paint,fog=f); v=v.resize((W,v.size[1]//2),Image.LANCZOS).convert('RGB'); g=ImageDraw.Draw(v); y=lambda e:(up-np.degrees(np.arctan2(e-eh,R)))*ppd; s=1-(float(dayfog(R,h+15-d['h0'])) if f else 0); col=tuple(int(24*s+206*(1-s)) for _ in range(3)); g.line((W/2,y(h),W/2,y(h+30)),fill=col,width=6); o.append(v)
    q=np.linspace(0,1,60)[1:-1]; free=all(at(ex+(X-ex)*u,ez+(Z-ez)*u)<=eh+(h+2-eh)*u for u in q); return o[0],o[1],dict(eye_over_her=round(eh-h,1),her_foot_in_sight=bool(free),her_over_crash=round(h-d['h0']),fog_at_her=round(float(dayfog(R,h+15-d['h0']))*100))
def turn(d,b,z,x):   # where he stands: before the open side of a wall, below a cliff, downstream of a fork, along a cut
    c=d['cell']
    if b in(15,16): v,a=d.setdefault(f'_f{b}',None) or d.update({f'_f{b}':face(d,b==16)}) or d[f'_f{b}']; n=a[z-2:z+3,x-2:x+3].ravel()[v[z-2:z+3,x-2:x+3].argmax()]; return A16[n]+(np.pi if b==15 else 0)
    if b==19: q=np.argwhere(d['A'][z-25:z+26,x-25:x+26]>=150e4)-25; q=q[d['A'][q[:,0]+z,q[:,1]+x].argmax()]; return np.arctan2(*q)
    H=d['up']; w=[]
    for a in A16: p=[H[int(z+r/c*np.sin(a)),int(x+r/c*np.cos(a))]-H[z,x] for r in(150,250)]; w.append(abs(p[0])+abs(p[1]))
    return A16[int(np.argmin(w))]
if __name__=='__main__':
    s=int(_a[4]); b=int(_a[5]); d=field('n',s); FACT={}
    # python tier1_look_draw.py <spots> <near> <outdir> <seed> <code> <z> <x> [turn]: one picture, clear above and fog below. Code 0: the sheet of five, z x of codes 17 18 15 16 19 from <outdir>/sheet.json
    def one(b,z,x,tn=0): az=turn(d,b,z,x)+np.radians(tn); return scene(d,z,x,az)
    if b:
        z,x=int(_a[6]),int(_a[7]); A,B,m=one(b,z,x,float(_a[8]) if len(_a)>8 else 0); h=A.size[1]; im=Image.new('RGB',(W,112+2*(h+54)+60),BG); g=ImageDraw.Draw(im); head(g,f'{NAMES[b]}, seed {s}, from 300 m','12 km land, my tools, his eye height. Not from the game.'); y=112
        for ti,v in(('A clear day',A),("The game's own day fog",B)): g.text((20,y),ti,font=F(29,True),fill=INK); im.paste(v,(16,y+44)); y+=54+h
        g.text((20,y+4),f"The post is 30 m tall. She would stand there, {np.hypot(z-d['i'][0],x-d['i'][1])*d['cell']/1000:.1f} km from home.",font=F(27),fill=INK); im.save(f'{_a[3]}/look_{s}_{b}_{z}_{x}.png'); print(b,z,x,m)
    else:
        P=json.load(open(f'{_a[3]}/sheet.json')); w=516; o=[]
        for b_,z,x,tn in P: A,B,m=one(b_,z,x,tn); print(b_,m); h=A.size[1]; cy=h//2; k=min(280,cy); o.append((NAMES[b_],*[v.crop((0,cy-k,1048,cy+k)).resize((w,round(w*2*k/1048)),Image.LANCZOS) for v in(A,B)]))
        im=Image.new('RGB',(W,150+len(o)*324),BG); g=ImageDraw.Draw(im); head(g,'Five places from 300 m, seed 1','12 km land, my tools, his eye height. Not from the game.'); g.text((20,106),'A clear day',font=F(27,True),fill=INK); g.text((548,106),"The game's own day fog",font=F(27,True),fill=INK); y=146
        for n_,A,B in o: im.paste(A,(16,y+38)); im.paste(B,(548,y+38)); g.text((20,y),n_+(' (today)' if n_ in('The Cut','Still Lake') else ' (new)'),font=F(27,True),fill=INK); y+=324
        im.save(f'{_a[3]}/five.png')
