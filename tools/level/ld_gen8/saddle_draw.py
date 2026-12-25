# LD-GIANT-5: one seed, saddles at three heights. python saddle_draw.py <out.png> <seeds...>   lands n (half), k and l (lower)
import sys; _a=sys.argv; import open_draw; from open_draw import *; from crown_gap import crest,sides
out,seeds=_a[1],_a[2:]; vs=[]
for s in seeds:
    for n in('n','k','l'):
        d=field(n,int(s)); g=sides(*crest(n,int(s))); f=min((g[q]['low']-g[q]['wall'])/(g['top']-g[q]['wall']) for q in('left','right')); v=sky(d,62,1080); w,h=v.size; vs.append((v.crop((190,0,890,int(h*.62))).resize((354,round(h*.62*354/700)),Image.LANCZOS),f"Seed {s}: {round(f*100)} %")); print(vs[-1][1],flush=True)
h=vs[0][0].size[1]; im=Image.new('RGB',(W,168+len(seeds)*(h+50)),BG); g=ImageDraw.Draw(im); head(g,'How deep may the saddle beside the crown be?','12 km land, by my tools. Not a picture from the game.')
for i,t in enumerate(('A: before','B: built now','C: lowest')): g.text((14+i*359,112),t,font=F(30,True),fill=INK)
for i,(v,t) in enumerate(vs): x=3+i%3*359; y=158+i//3*(h+50); g.text((x+11,y),t,font=F(26),fill=INK); im.paste(v,(x,y+38))
im.save(out)
