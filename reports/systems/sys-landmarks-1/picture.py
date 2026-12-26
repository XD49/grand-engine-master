import sys,random
o=[]; SN="#cfd9de"; ST="#4b555d"; DK="#2f373d"; WA="#ff9d4a"; CO="#bfe6ff"; GO="#8fd694"; BAD="#ff8d7a"; MID="#ffd27a"; TX="#b9c5cc"; SH="#7d6a5a"
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c=TX,z=17,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
def G(p,f,s="none"): o.append('<polygon points="'+" ".join(f"{x:.1f},{y:.1f}" for x,y in p)+f'" fill="{f}" stroke="{s}"/>')
def L(x,y,a,b,c,w=2,d=""): o.append(f'<line x1="{x}" y1="{y}" x2="{a}" y2="{b}" stroke="{c}" stroke-width="{w}" stroke-dasharray="{d}"/>')
def C(x,y,r,f,e=""): o.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{f}" {e}/>')
def smoke(x,y,n,c): [C(x+i*9+(i%2)*5,y-i*17,9+i*3.2,c,f'opacity="{.6-.055*i:.2f}"') for i in range(n)]
def man(x,g): C(x,g-29,4,"#fff"); R(x-4,g-25,8,14,"#fff"); R(x-4,g-11,3,11,"#fff"); R(x+1,g-11,3,11,"#fff")
def dead(x,g): C(x,g-4,4,"#8b98a0"); R(x+4,g-8,18,7,"#8b98a0")
def bot(x,g,c="#20262b"): G([(x-13,g-6),(x-8,g-15),(x+9,g-15),(x+14,g-6)],c); [L(x+d,g-6,x+d*1.5,g,c,2) for d in (-9,-3,4,10)]; C(x+9,g-11,2.4,WA)
Wd,Hh=915,392
def card(i,t,sub):
    x=25+(i%2)*(Wd+20); y=78+(i//2)*(Hh+14); R(x,y,Wd,Hh,"#1d2429","#33404a",'rx="8"'); R(x+14,y+46,560,250,"#27323a"); T(x+18,y+32,t,"#fff",22,b=600); T(x+590,y+66,"What makes two differ","#fff",17,b=600)
    return x+14,y+46
def facts(x,y,f): [ (T(x,y+278+24*i,a,c,17,b=600), T(x+104,y+278+24*i,b_,"#dfe6ea",17)) for i,(a,b_,c) in enumerate(f)]
def diff(x,y,q):
    k=0
    for h,ls in q:
        T(x+576,y+50+k*22,h,MID,16.5,b=600); k+=1
        for l in ls: T(x+576,y+50+k*22,l); k+=1
        k+=.35
def halls(x,y,g,lit,snow):
    for a,w,h in((40,90,70),(150,120,110),(290,80,60),(390,110,80)): R(x+a,g-h,w,h,ST); R(x+a,g-h-7,w,7,SN if snow else "#5d6870"); [R(x+a+12+j*24,g-h+22,9,14,WA if (a in lit) else DK) for j in range(int(w//26))]
# 1 crippled
x,y=card(0,"1. Crippled daughter: half her lamps are dark",0); g=y+218; R(x,g,560,32,SN); halls(x,y,g,(390,),0); smoke(x+455,g-92,5,"#a9b3b9"); R(x+200,g-190,16,80,ST)
R(x+8,g-44,236,44,"#3a444b"); R(x+300,g-44,252,44,"#3a444b"); G([(x+244,g-44),(x+256,g-20),(x+250,g),(x+244,g)],"#3a444b"); G([(x+300,g-44),(x+290,g-26),(x+296,g),(x+300,g)],"#3a444b")
for i,a in enumerate((30,95,160,225,320,385,450,515)): C(x+a,g-52,5,WA if i>4 else "#111"); 
for a in (385,450,515): G([(x+a,g-50),(x+a-34,g+30),(x+a+34,g+30)],"rgba(255,157,74,.25)")
man(x+262,g+18); dead(x+190,g+22); dead(x+226,g+27); T(x+14,y+24,"dark stretch: his way in",GO,15.5); T(x+546,y+24,"still works: she sees him",BAD,15.5,"end")
diff(x,y,[("Starved: no rail",["Wall is whole, yard is empty,","she burns the trees around her.","Only one land in three has any."]),("Struck by the rebels",["A breach, dead rebels in it,","a burnt melt house. Only some","have a rebel base above them."])])
facts(x,y,[("He does","finds the dark side, puts out the last fire, gets away",GO),("It gives","20 metal, 4 crates of her part, 1 core or none, her recipe",MID),("Danger","a raid from level 2 or 3, not 4",BAD)])
# 2 dead
x,y=card(1,"2. Dead daughter: no smoke, no lamp",0); g=y+218; R(x,g,560,32,SN); halls(x,y,g,(),1); R(x+200,g-190,16,80,ST); G([(x+290,g-67),(x+330,g-40),(x+370,g-67)],"#27323a"); [G([(x+a,g),(x+a+w/2,g-h),(x+a+w,g)],SN) for a,w,h in((20,80,16),(250,70,22),(480,80,20))]
R(x+196,g-36,26,36,"#9fd4ec","#d8f2ff"); C(x+186,g-5,8,WA); C(x+186,g-8,4,"#ffe39a"); man(x+168,g); T(x+209,g-196,"a fire opens the iced door",GO,15.5,"middle"); bot(x+330,g+2,"#7fa6b8"); T(x+330,g-90,"sleeper",CO,15.5,"middle"); bot(x+525,g+20)
diff(x,y,[("What she made",["Only types of tiers 1 and 2."]),("Shut down, or beaten",["Tidy and closed, or breached","with the dead of both sides."]),("What stands on her",["A nest, a sleeper, both,","or nothing."])])
facts(x,y,[("He does","explores to the deepest room, sleeps out of the wind",GO),("It gives","her recipe without a fight, 2 crates, little metal",MID),("Danger","cold, dark, floors that fall. No raid by crossing",BAD)])
# 3 nest
x,y=card(2,"3. Scavenger nest: every trail leads to it",0); g=y+218; R(x,g,560,32,SN); G([(x+300,g),(x+350,g-130),(x+430,g-160),(x+520,g-90),(x+560,g)],"#55616a")
random.seed(4); [G([(a,g),(a+random.uniform(5,14),g-h),(a+w,g-h+random.uniform(-9,9)),(a+w+8,g)],random.choice(["#6b5b4d","#59636a","#77838b","#4c4640"]),"#262c31") for a,w,h in((x+225,70,46),(x+262,60,74),(x+318,64,58),(x+365,50,34))]; G([(x+288,g),(x+298,g-26),(x+322,g-26),(x+332,g)],"#1a0f0a"); C(x+310,g-7,10,"#e0522c"); smoke(x+318,g-84,4,"#a9b3b9")
for a,b in((40,230),(20,215)): L(x+a,g+18 if a==40 else g+8,x+b,g+6,"#93a4ae",3,"4 7")
bot(x+120,g+14); G([(x+82,g+6),(x+104,g+2),(x+106,g+12),(x+84,g+14)],WA); bot(x+185,g+8); bot(x+250,g+22); G([(x+20,g+4),(x+60,g-28),(x+92,g-20),(x+74,g+4)],"#8a959c"); T(x+16,y+24,"scrap near by feeds it",TX,15.5); T(x+540,y+24,"off the grid: it cannot call",GO,15.5,"end")
diff(x,y,[("What it lives on",["Aircraft wreck: gun parts.","Dead daughter: her crates.","Battlefield: rebel guns."]),("How old it is",["One pair, then one more every","3 days, up to four pairs."])])
facts(x,y,[("He does","follows one home. Fights, steals, or lets them freeze",GO),("It gives","what they carried off, his lost loot too, 1 rolled piece",MID),("Danger","only those who live there. A fight he can finish",BAD)])
# 4 rebel
x,y=card(3,"4. Old rebel base: it looks down on something",0); g=y+230; G([(x,y+118),(x+200,y+112),(x+250,y+150),(x+330,g),(x,g)],"#55616a"); G([(x,y+118),(x+200,y+112),(x+212,y+122),(x,y+130)],SN); R(x,g,560,20,SN)
R(x+70,y+62,104,54,SH); [L(x+70+i*17,y+62,x+70+i*17,y+116,"#5a4b3f",2) for i in range(7)]; G([(x+62,y+62),(x+122,y+48),(x+182,y+62)],SN); R(x+150,y+76,24,14,"#121619"); C(x+140,y+100,6,WA); L(x+174,y+83,x+430,g-40,CO,2,"7 6"); dead(x+88,y+114); man(x+126,y+116); G([(x+150,y+76),(x+176,y+82),(x+176,y+88),(x+150,y+86)],CO)
for a,w,h in((395,40,34),(440,56,60),(500,40,30)): R(x+a,g-h,w,h,ST); [R(x+a+7+j*15,g-h+9,6,8,WA) for j in range(int(w//18))]
smoke(x+470,g-66,4,"#a9b3b9"); T(x+300,y+24,"no map, no note: the opening points",TX,15.5)
diff(x,y,[("What it looks down on",["Running daughter: a telescope.","Struck daughter: the way in.","A rail line: charges, vehicle part."]),("How they died",["High: round a dead fire.","Near patrols: shot at the door."])])
facts(x,y,[("He does","looks before he goes in, sleeps, takes what they left",GO),("It gives","clothes and a gun with rolls, food, powder, a human recipe",MID),("Danger","wind, and one patrol if his fire is seen from below",BAD)])
# strip
y=78+2*(Hh+14)+4; T(25,y+26,"The one raid curve: how much comes when he crosses a daughter's wall","#fff",20,b=600); T(25,y+54,"Start level = 1 + what still works: watch house, waking house, heart. The number is machines that came after 3 minutes, by the wave table.")
for i,(n,l,v,c) in enumerate([("Dead","no raid",0,GO),("Crippled, starved","level 2",55,MID),("Crippled, struck","level 3",126,"#ffb070"),("Running","level 4",228,BAD)]):
    X=25+i*468; T(X,y+88,f"{n}: {l}","#fff",17.5,b=600); R(X,y+100,430,20,"#27323a"); R(X,y+100,430*v/228,20,c); T(X+max(8,430*v/228-8),y+116,v,"#111" if v else TX,16,"end" if v else "start",600)
H=f'<html><body style="margin:0;background:#12171b"><svg width="1900" height="1034" font-family="Segoe UI,Arial" xmlns="http://www.w3.org/2000/svg"><text x="25" y="42" fill="#fff" font-size="27" font-weight="600">SYS-LANDMARKS-1: four places, each best for one thing</text><text x="1875" y="42" fill="{TX}" font-size="16.5" text-anchor="end">Proposal on paper. Sketches are not art. All numbers are Systems stand-ins.</text>'
open(sys.argv[1],"w",encoding="utf8").write(H+"".join(o)+"</svg></body></html>")
