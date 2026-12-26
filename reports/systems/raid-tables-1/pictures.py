# Draws the three pictures of RAID-TABLES-1 as html pages; Edge turns them into png. python pictures.py <folder>
import sys,os; from sums import *
CSS="""<meta charset=utf-8><style>body{margin:0;width:1800px;background:#14191d;color:#dfe5e8;font:20px Arial;padding:36px;box-sizing:border-box}
h1{font-size:36px;margin:0}h2{font-size:25px;margin:30px 0 12px;color:#fff}.g{color:#9fadb5}.o{color:#f0a35a}.r{display:flex;gap:12px}
.c{background:#222b31;padding:16px;flex:1;border-top:5px solid #56707f}.c b{color:#fff;font-size:22px}.c.n{border-color:#d9772b}.t{font-size:18px;margin-top:8px}
table{border-collapse:collapse;width:100%;font:19px Arial}td,th{padding:8px 10px;text-align:left;border-bottom:1px solid #323e46}th{color:#9fadb5;font-weight:normal}text{font:18px Arial;fill:#9fadb5}</style>"""
class Plot:
    def __init__(s,w,h,x1,y1,xt,yt,xl,yl):
        s.w,s.h,s.x1,s.y1=w,h,x1,y1; s.o=[]; s.L,s.T,s.R,s.B=70,24,250,50
        for v in yt: s.o.append(f'<line x1={s.L} x2={w-s.R} y1={s.Y(v)} y2={s.Y(v)} stroke=#2c373e /><text x={s.L-10} y={s.Y(v)+6} text-anchor=end>{v}</text>')
        for v in xt: s.o.append(f'<text x={s.X(v)} y={h-s.B+26} text-anchor=middle>{v}</text>')
        s.o.append(f'<text x={w-s.R+34} y={h-s.B+26}>{xl}</text><text x={s.L} y=14>{yl}</text>')
    def X(s,v): return round(s.L+v/s.x1*(s.w-s.L-s.R),1)
    def Y(s,v): return round(s.h-s.B-v/s.y1*(s.h-s.T-s.B),1)
    def line(s,p,c,lab="",dy=0,dash=""):
        s.o.append(f'<polyline fill=none stroke={c} stroke-width=3 stroke-dasharray="{dash}" points="{" ".join(f"{s.X(a)},{s.Y(b)}" for a,b in p)}"/>')
        if lab: s.o.append(f'<text x={s.X(p[-1][0])+12} y={s.Y(p[-1][1])+6+dy} style="fill:{c}">{lab}</text>')
    def text(s,x,y,t,c="#dfe5e8",a="start"): s.o.append(f'<text x={s.X(x)} y={s.Y(y)} text-anchor={a} style="fill:{c}">{t}</text>')
    def svg(s): return f'<svg width={s.w} height={s.h}>'+"".join(s.o)+"</svg>"
def cum(w,end): return [(t,tot(w,t)) for t in range(end+1)]
def page_a():
    p=Plot(1728,430,150,240,range(0,151,30),range(0,241,40),"seconds","Machines sent so far")
    p.line(cum([(x,n,0) for x,n in TODAY],150),"#c3cdd3","today: 84, then none",0)
    p.line(cum(raid(20,24,150),150),"#5aa0d0","exploring, found")
    p.line(cum(raid(20,44,150),150),"#e0893a","siege, tier 1")
    p.line(cum(raid(60,34,150),150),"#e2665c","siege, tier 2")
    rows="".join(f"<tr><td>Level {i+1}<td class=o>{f}<td class=o>{SIZE[i]}<td class=o>{WAIT[i]} s<td>{round(SIZE[i]*60/WAIT[i])}<td>{f/2:g} s behind rock, {f} s in trees" for i,f in enumerate(FROM))
    return f"""{CSS}<h1>One raid curve: how much comes</h1><div class=g style="margin-top:8px">Counted, not played. Orange = Systems' stand-ins. The light sees him the whole time. He kills fast enough that the most alive at once never holds a wave back.</div>
<h2>The first {150} seconds of a raid</h2>{p.svg()}
<h2>The level sets how much comes</h2><table><tr><th>Level<th>From this much attention<th>Machines in a wave<th>Between waves<th>Machines a minute<th>To escape he hides{rows}</table>
<h2>Where each action starts</h2><div class=r><div class=c><b>Exploring</b><div class=t>Level 1. Decided.</div></div><div class="c n"><b>Siege, tier 1</b><div class="t o">Level 1</div></div><div class="c n"><b>Siege, tier 2</b><div class="t o">Level 3</div><div class="t g">The director's example was 3.</div></div><div class="c n"><b>Entering a running daughter foundry</b><div class="t o">Level 4</div><div class="t g">A big raid right away is decided.</div></div><div class=c><b>Bosses</b><div class=t>Not on the curve. Decided.</div></div></div>
<h2>The place sets what comes</h2><div class=r><div class=c><b>Ring 1, from the start</b><div class=t>Small machines, a big one after every five, and <span class=o>the charger with every 8th wave</span></div></div><div class=c><b>Ring 2, from <span class=o>1,500 m</span></b><div class=t>The same, and <span class=o>the charger with every 4th wave</span></div></div><div class=c><b>Farther out</b><div class=t>Empty. No other machine exists yet.</div></div></div>"""
def day():
    a=0; out=[(0,0)]; dt=1/60; t=0
    def go(end,rate):
        nonlocal a,t
        while t<end-1e-9: t+=dt; a=max(0,min(100,a+rate*dt)); out.append((t,a))
    go(2,-5); go(7,2); a+=10; out.append((t,a)); go(9.33,0); go(11,44); go(12,-120); go(16,2); go(20,-5); return out
def page_b():
    p=Plot(1728,430,20,110,range(0,21,2),range(0,101,20),"minutes of one day","Attention, 0 to 100"); d=day()
    for i,f in enumerate(FROM): p.line([(0,f),(20,f)],"#7d8d97",f"level {i+1} from {f}",0,"5 6")
    p.line(d,"#e0893a")
    for x,y,t,an in((1,5,"home","middle"),(4.4,12,"walks in the open","middle"),(6.8,25,"enters a new ring: +10","end"),(8.1,12,"in trees: stands still","middle"),(9.8,66,"the core thaws, and the light is on him","end"),(11.9,66,"hides behind rock: free","start"),(14,12,"walks home","middle"),(18.6,5,"home again","middle")): p.text(x,y,t,a=an)
    return f"""{CSS}<h1>Attention: only going forward raises it</h1><div class=g style="margin-top:8px">Counted, not played. Orange = Systems' stand-ins.</div>
<h2>One day with one sleeper. He is found about 20 seconds into the thaw</h2>{p.svg()}
<h2>What moves the number</h2><div class=r>
<div class="c n"><b>Raises it</b><table><tr><td>Walking in the open<td class=o>+2 a minute<tr><td>A shot, while no raid runs<td class=o>+0.5<tr><td>Into a new ring, once<td class=o>+10<tr><td>Core thaws, tier 1<td class=o>+20 a minute<tr><td>Core thaws, tier 2<td class=o>+10 a minute<tr><td>In the Watcher's light<td>+24 a minute, in the game<tr><td>The light finds him again<td>+10, in the game</table></div>
<div class=c><b>Never raises it</b><table><tr><td>Staying, camping, sleeping at home<td>decided<tr><td>Fire, crafting, building at home<td class=o>Systems' reading<tr><td>Shots during a raid<td class=o>Systems' pick<tr><td>A running factory at home<td class=o>OPEN</table></div>
<div class=c><b>Lowers it</b><table><tr><td>Behind rock, a wall or a roof<td>&minus;2 a second, decided<tr><td>In trees or a blizzard<td>&minus;1 a second, decided<tr><td>At home, no raid<td class=o>&minus;5 a minute<tr><td>He escapes, or he dies<td>to 0, in the game</table><div class="t o">Within 100 m of a core that a fire is thawing, it does not fall under the number the siege began at. This changes the approved hiding times there.</div><div class=t>Hiding lowers it only after he is found. Before that it stands still.</div></div></div>
<h2>What follows</h2><div class=r><div class=c><b>10 minutes</b><div class=t>of walking in the open, and the light comes looking</div></div><div class=c><b>40 shots</b><div class=t>do the same</div></div><div class=c><b>One night at home</b><div class=t>takes away 50</div></div></div>"""
def page_c():
    X=lambda m:60+m*52.0; H=330
    def bar(y,a,b,c,t,s=""): return f'<rect x={X(a)} y={y} width={X(b)-X(a)} height=54 fill={c} /><text x={X(a)+12} y={y+24} style="fill:#fff">{t}</text><text x={X(a)+12} y={y+45} style="fill:#dfe5e8;font-size:16px">{s}</text>'
    g="".join(f'<text x={X(m)} y=318 text-anchor=middle>{m}</text>' for m in range(0,33,4))
    svg=f'<svg width=1800 height={H}><rect x={X(20)} y=0 width={X(32)-X(20)} height=290 fill=#0c1013 /><text x={X(20)+12} y=24>DARK</text><text x={X(0)} y=24>DAY</text>'+bar(40,2,4,"#8a3f38","Raid","84 bodies")+bar(40,4,22,"#46606e","The bodies lie there","4 of them hold a machine's part. The charger's part comes on top")+bar(120,7,20,"#a8612a","2 scavengers strip them, one body in 30 s each","52 bodies by dark, if he does not fight them")+bar(200,22,23.6,"#6b5a86","Hauler","")+f'<text x={X(23.6)+12} y=232>takes the rest in under 2 minutes</text>'+g+f'<text x={X(30)} y=318 text-anchor=middle>minutes</text></svg>'
    return f"""{CSS}<h1>The dead: the bodies are the loot</h1><div class=g style="margin-top:8px">Counted, not played. Orange = Systems' stand-ins. That the loot lies until night is not confirmed by the director.</div>
<h2>One day after a raid in the morning, as long as today's</h2>{svg}
<h2>Who comes for the loot</h2><div class=r>
<div class=c><b>The player</b><div class=t>He walks over a part and has it.</div><div class="t g">A raid ends only when he escapes. So he picks up during the raid, or he comes back.</div></div>
<div class="c n"><b>Scavengers</b><div class=t>Robots that come to loot. He must fight them. Decided.</div><div class="t o">Small, 2 of them, 3 minutes after the fight. As tough as two small machines each. Killed, they drop what they took.</div><div class="t o">One pair also roams by day.</div></div>
<div class="c n"><b>The hauler</b><div class=t>A colossus, only at night. It never makes a raid stronger. Decided.</div><div class="t o">2 minutes after dark, to the one biggest place, and only if 20 bodies or more lie there. It takes 20 a minute.</div></div></div>
<h2>A taken daughter foundry</h2><div class=r><div class=c><b>Decided</b><div class=t>Fewer patrols near it, fewer attacks at night, its loot, and maybe an outpost.</div></div><div class="c n"><b>How much</b><div class="t o">Her own patrols, 800 m around her, and the night attacks she sends stop for the whole game.</div></div><div class=c><b>What stays</b><div class=t>The other daughters go on, so the land stays dangerous.</div></div></div>"""
for n,f in(("curve",page_a),("attention",page_b),("dead",page_c)): open(os.path.join(sys.argv[1],n+".html"),"w",encoding="utf-8").write(f())
