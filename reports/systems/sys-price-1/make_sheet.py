import sys
SC=sys.argv[1]
src=open("../sys-food-2/make_sheet.py",encoding="utf-8").read(); exec(src[:src.index('T(40,26,"Food')].replace("H=3900","H=4600"))
def H1(t):
    global y; T(40,y,t,38,WARM,True); y+=56
def bl(items,c,z=28,x=40):
    global y
    for t in items: E(x+1,y+13,x+11,y+23,c); y=P(x+26,y,t,z,1010-x-26)+4
COL={'d':WARM,'g':COLD,'m':INK}
T(40,26,"What things cost at the bench",50,INK,True)
y=P(40,96,"The first prices. None of them has been played.",29,1000,DIM)+14
R(30,y,1050,y+296,TILE); T(56,y+12,"The weak points",32,RED,True); y+=62
bl(("Only the clothes and the sledge can be made in the game today.","The crash site has one powder. So he makes one magazine there.","Without a coat, clothes cost more than today: 6 cloth, not 3.","Killed machines drop \"cloth\" today. The fix is not merged yet."),RED,27,60)
y+=84; H1("The bench, as UI drew it")
u=Image.open("../../ui/ui-bench-1/1_the_bench.png").convert("RGB").crop((0,1735,1080,2345)); y=int(y); im.paste(u.resize((W*S,610*S),Image.LANCZOS),(0,y*S)); y+=630
H1("The prices")
x=40
for c,t in (('d',"Decided, to tune"),('g',"In the game today"),('m',"My pick")): R(x,y+4,x+26,y+30,COL[c],4); T(x+36,y,t,26,INK); x+=330
y+=54
for n,parts,get in (("Magazine",((1,"powder",'d'),(1,"metal",'d')),"45 rounds. The first thing he makes."),("Warm clothes, with a coat",((1,"coat",'d'),(3,"cloth",'m')),"+6 degrees. The coat alone is +3."),("Warm clothes, no coat",((6,"cloth",'m'),),"The same clothes. A coat counts as 3 cloth."),("Pickaxe",((4,"metal",'m'),(2,"sticks",'m'),(1,"part",'d')),"Opens stone and coal."),("Sledge",((4,"logs",'g'),(6,"reeds",'g')),"Carries 800. The pack carries 500.")):
    R(30,y,1050,y+136,TILE); T(56,y+24,n,31,INK,True); T(56,y+76,get,25,DIM); x=690-175*max(0,len(parts)-2)
    for k,m,c in parts:
        R(x,y+16,x+160,y+120,BG,8); R(x,y+16,x+8,y+120,COL[c],3); T(x+28,y+18,str(k),44,COL[c],True); T(x+28,y+76,m,26,INK); x+=175
    y+=148
y+=18; H1("The same for all of them")
bl(("One click, then 3 seconds. A second click stops it, and nothing is lost.","What is in the pack counts, and what lies within 5 m of the bench.","Wood laid in the fire never counts."),WARM)
y+=24; H1("Does the first day pay for it?")
for n,a,b in (("Metal",5,8),("Powder",1,1),("Cloth, with a coat",3,4),("Sticks",15,40),("Reeds",6,6)):
    T(40,y+4,n,27,INK,True); X=330; w_=480; R(X,y+6,X+w_,y+38,GREY,5); R(X,y+6,X+w_*a/b,y+38,WARM,5); T(X+w_+16,y+4,f"needs {a} of {b}",26,INK); y+=50
y=P(40,y+6,"Orange is the price of everything above, with the bench and the axe. Grey is what the first day holds.",26,1000,DIM)+4
y=P(40,y,"Powder and reeds have nothing to spare. Logs he cuts and carries one by one.",28,1000,INK,True)+24
H1("Why this price for the pickaxe")
y=P(40,y,"His first pack brings home about 8 metal. The pickaxe takes half. The rest is for ammo, if he finds powder. The part comes only from a machine, so he must win a fight before he can mine coal.",28,1000)+24
H1("To decide")
y=P(40,y,"Nothing. The pickaxe and its machine part are approved.",30,1000,INK,True)+2; y+=22
assert y<4600; im=im.crop((0,0,W*S,int(y)*S)).resize((W,int(y)),Image.LANCZOS); im.save("SYS-PRICE-1_sheet.png"); print(im.size)
n=-(-im.size[1]//1500); o=Image.new("RGB",(W*n,1500))
for i in range(n): o.paste(im.crop((0,i*1500,W,min(im.size[1],i*1500+1500))),(i*W,0))
o.save(SC+"/p.png")
