import sys
o=[]; TX="#b9c5cc"; PO="#e0a35c"; FO="#8b98a2"; HI="#4d463f"; ST="#5f6b74"; GO="#8fd694"; BAD="#ff8d7a"; MID="#ffd27a"; K=3.95
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c=TX,z=16.5,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
TE=[(-3,20,0,12),(21,40,15,12),(41,63,32,14),(64,103,62,16)]; hill=lambda y:-20+(y+3)*.7
def panel(i,t,mode,rows):
    x=20+i*468; R(x,70,456,836,"#1d2429","#33404a",'rx="8"'); T(x+16,102,t,"#fff",20,b=600); X=lambda y:x+16+(y+3)*K; Y=lambda z:490-(z+20)*K+20
    o.append(f'<polygon points="{X(-3)},{Y(hill(-3))} {X(104)},{Y(hill(104))} {X(104)},{Y(-22)} {X(-3)},{Y(-22)}" fill="{HI}"/>')
    for a,b,z,h in TE:
        D=b-a+1; n=-(-D//7) if mode=="A" else 1; gap=z-1-hill(b)
        for s in range(n):
            p,q=a+s*D//n,a+(s+1)*D//n; f=min(z,hill(q-1)+1+gap) if n>1 else z
            R(X(p),Y(f+h),(q-p)*K,h*K,ST,"#262d32",'opacity="1"'); R(X(p),Y(f),(q-p)*K,K,"#a9b5bd")
            ys=range(p,q,5) if n==1 else (p,q-2)
            for y in ys:
                g=hill(y+1); top=f-1; w=2.2*K
                if mode=="C": m=max(g,top-4) if top-4-g>2 else top; R(X(y),Y(m),w,(m-g+.8)*K,FO); R(X(y),Y(top),w,(top-m)*K,PO)
                else: R(X(y),Y(top),w,(top-g+.8)*K,PO)
            if mode=="B":
                for y in list(ys)[:-1]:
                    zz=f-5
                    while zz>hill(y+6)+1: R(X(y)+2.2*K,Y(zz),2.8*K,K*.9,MID); zz-=4
    yy=560
    for a,b,c in rows: T(x+16,yy,a,TX,15.5); T(x+16,yy+23,b,c,17.5,b=600); yy+=57
panel(0,"As Art drew it: posts",0,[("Blocks that carry it","28,457 posts",TX),("Longest post","34 m",BAD),("Can the swarm reach the posts?","all 264 piers",BAD),("One pier breaks","usually 5 blocks fall, at worst 125",MID),("Triangles","201,930",TX),("What it costs the design","nothing",GO)])
panel(1,"A. Lower terraces, 7 m deep","A",[("Blocks that carry it","about 13,200 posts, 4,080 wall blocks",GO),("Longest post","12 m",MID),("Can the swarm reach the posts?","yes, all, and they are shorter",BAD),("One pier breaks","not counted",TX),("Triangles","not counted",TX),("What it costs the design","every station on 3 to 6 levels",BAD)])
panel(2,"B. Ties, every 4 m","B",[("Blocks that carry it","28,457 posts and 4,052 beams",TX),("Longest post","4 m to the next tie",GO),("Can the swarm reach the posts?","all 264 piers",BAD),("One pier breaks","at worst 129, the beams fall too",BAD),("Triangles","more, not counted",MID),("What it costs the design","a forest of beams under it",MID)])
panel(3,"C. Foundation blocks, posts on top","C",[("Blocks that carry it","22,162 foundation, 4,813 posts",GO),("Longest post","4 m",GO),("Can the swarm reach the posts?","no, with a reach of 2 m",GO),("If a pier top is shot away","usually nothing falls, at worst 104",MID),("Triangles","under 126,150",GO),("What it costs the design","the block comes before its time",MID)])
H=f'<html><body style="margin:0;background:#12171b"><svg width="1900" height="926" font-family="Segoe UI,Arial" xmlns="http://www.w3.org/2000/svg"><text x="20" y="44" fill="#fff" font-size="27" font-weight="600">SYS-FORTRESS-1: what carries a fortress on 35 degrees</text><text x="1880" y="44" fill="{TX}" font-size="16.5" text-anchor="end">Side view, sketch. Counted on the fortress of ART-COMPOUND-1. C uses thinner, closer piers.</text>'
open(sys.argv[1],"w",encoding="utf8").write(H+"".join(o)+"</svg></body></html>")
