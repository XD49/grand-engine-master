# SYS-GEAR-1: the tab "Gear tier 1". A proposal: not in the game and not sent to it. build.py draws it; test.py counts it again
TAB="Gear tier 1"; WID=[40,13,22,9,9,9,10,10,11,9,9,17,11,11,74,46]
SUB="A proposal. Nothing here is in the game, and nothing is sent to it. Blue cells may be changed: the counts below follow."
HEAD=["What he makes at the bench","Track","Status","Cloth","Metal","Powder","Small machine's part","Charger's part","Aircraft gun part (high up)","Tier 1 core","Sticks","Other","How many, cheapest way","How many, dearest way","What it gives","Where the costly part comes from: height, distance"]
NONE=dict(cl=0,me=0,po=0,sm=0,ch=0,gu=0,co=0,st=0); K=list(NONE)
def I(key,name,track,status,cheap,dear,gives,where,other="",**c): return dict(key=key,name=name,track=track,status=status,cheap=cheap,dear=dear,gives=gives,where=where,other=other,cost={**NONE,**c})
ITEMS=[
I("bench","Bench (made by hand)","Both","In the game",1,1,"Everything below is made at it.","Thin dead trees at the crash. 12 sticks where the stick rules are on, as in the playground",other="4 thin dead wood"),
I("clothes","Warm clothes","Up","Decided","=1","=1","The first craft. By day low ground feels like 0, so the day is free.","Dead soldiers on low ground, near","the dead man's coat",cl="={clothes.cloth}"),
I("suit","Flight suit, mended","Up","Asked before, open",1,1,"Found on the dead pilot, not made. If it is found torn, 3 cloth mend it. If not, put 0 in Cloth.","Pilot at 25 to 45 m, 4 to 6 minutes from the crash","the torn suit",cl=3),
I("lining","Core lining, one piece (3 at most)","Up","New, mine",3,3,"One degree warmer each, under any clothes. No fuel. So every siege makes him warmer at once.","Core: a sleeper. No height rule, the first about 400 m from the crash. The heat track is paid by fights",cl=1,sm=1,co=1),
I("slot1","First slot on the rifle","Out","Slots decided, price mine",1,1,"The rifle can hold one machine's part. It does not raise its damage.","Gun part: a wreck at 80 to 110 m, 6 to 11 minutes from the crash. The gun track is paid by height",me=8,gu=1,co=1),
I("slot2","Second slot on the rifle","Out","Slots decided, price mine",0,1,"Two parts work together. That is where a build begins.","The same high wrecks",me=12,gu=2,co=2),
I("mod1","The small machine's part, fitted","Out","Parts decided, price mine",1,1,"One strong change with one drawback. Which one is not decided.","Any small machine, low ground, near",me=2,sm=4),
I("mod2","The charger's part, fitted","Out","Parts decided, price mine",0,1,"A second change to choose from.","The charger comes to the siege, about 400 m from the crash. If it stays in the first zone (asked before)",me=2,ch=1),
I("gun2","Second gun, plain","Out","Decided, price mine",0,1,"A second gun type. He may carry two.","The same high wrecks",me=16,gu=1),
I("flash","Flashbangs, four","Out","Decided",0,1,"Breaks the Watcher's lock and stuns machines for 2 s. The escape tool. He carries two at most, two stay at home.","Core: a sleeper. No height rule, the first about 400 m from the crash",co=1),
I("pick","Pickaxe","Home","Approved",0,1,"Opens stone and coal.","Any small machine, low ground, near",me="={craft.pick_metal}",sm="={craft.pick_part}",st="={craft.pick_stick}"),
I("sledge","Sledge","Home","In the game",0,1,"Carries logs and metal. It lowers the number of wreck trips, which this tab does not count.","Trees and a frozen pond, near",'={craft.sledge_log}&" logs, "&{craft.sledge_reeds}&" reeds"'),
I("mag","Magazine, 45 rounds","Out","Decided","","","Counted from the sieges: what he shoots, less the box at the sleeper and what the crash gave him.","Powder: wrecks and bags",me="={craft.mag_metal}",po="={craft.mag_powder}")]
IN=[("cores","Cores from one siege",1,"Decided: each sleeper holds one."),
("fail","Of ten sieges, this many bring no core home",0,"Not known. The director won his one raid. The test bot's tries had no ammo box, so they do not answer it."),
("sm","Small machines' parts from one siege","=ROUNDDOWN({check.raid_total}/MAX(1,{craft.small_one_in}),0)*{craft.small_count}","From the tab Crafting: every small machine of the raid is killed, and one in every so many leaves a part."),
("ch","Chargers' parts from one siege","={craft.charger_count}/MAX(1,{craft.charger_one_in})","From the tab Crafting. One charger comes in a siege today."),
("shot","Magazines he shoots in one siege",10,"My own count of one raid, 8 to 10. Not measured in a play."),
("box","Magazines in the box at the sleeper","={sleeper.box_magazines}","From the tab Finds."),
("had","Magazines from the crash","={rifle.start_spare}+{crash.ammo_cases}*{crash.case_magazines}","From the tabs Guns and Finds."),
("me","Metal he brings home from one wreck trip",17,"SYS-FINDS-1: a wreck holds 40, and he can carry about 17 of them."),
("po","Powder in one wreck",2,"SYS-FINDS-1."),
("gu","Aircraft gun parts in one high wreck",2,"Mine. The part itself is new."),
("cl0","Cloth at the crash",4,"As planned today. The Level Designer has asked for 1."),
("cl","Cloth on one frozen soldier","=({soldier.cloth_least}+{soldier.cloth_most})/2","The middle, from the tab Finds.")]
GEAR=[("The dead man's coat","={cold.coat_c}",0,"25 m"),("Warm clothes","={cold.clothes_c}",2,"50 m"),("Flight suit",9,4,"125 m"),("Suit + 1 piece","L1",4,"140 m"),("Suit + 2 pieces","L2",4,"160 m"),("Suit + 3 pieces","L3",4,"175 m")]
HEIGHTS=[25,50,95,125,150,200]
def draw(ws,put,A,HEAD_F,BLU,GRY,BOX,wc):      # returns the cells the tests read
    at={}; g=A(color="5A6670")
    def title(y,t,sub=None):
        put(ws,f"A{y}",t,font=A(size=12,bold=True))
        if sub: put(ws,f"D{y}",sub,font=g)
    def head(y,cells):
        for c,h in cells: put(ws,f"{c}{y}",h,HEAD_F,A(bold=True,color="FFFFFF"),True)
        ws.row_dimensions[y].height=42
    def blue(c,v): put(ws,c,v,BLU,A(bold=True)); ws[c].border=BOX
    ws.row_dimensions[4].height=56; put(ws,"A3","What he can make in tier 1",font=A(size=12,bold=True)); y0=5; n=len(ITEMS); ym=y0+n-1; R={}
    for i,x in enumerate(ITEMS):
        y=y0+i; R[x["key"]]=y; put(ws,f"A{y}",x["name"],font=A(bold=True)); put(ws,f"B{y}",x["track"]); put(ws,f"C{y}",x["status"],font=A(color="B4500F" if "mine" in x["status"] or "open" in x["status"] else "5A6670"),wrap=True)
        for c,k in zip("DEFGHIJK",K):
            v=x["cost"][k]
            if isinstance(v,str): put(ws,f"{c}{y}",v,GRY)
            else: blue(f"{c}{y}",v or None)
        put(ws,f"L{y}",x["other"],font=g,wrap=True)
        for c,v in (("M",x["cheap"]),("N",x["dear"])):
            if x["key"]!="mag": blue(f"{c}{y}",int(str(v).strip("=")))
        put(ws,f"O{y}",x["gives"],font=g,wrap=True); put(ws,f"P{y}",x["where"],font=g,wrap=True); ws.row_dimensions[y].height=29
    # inputs
    y=ym+2; title(y,"What one trip gives"); head(y+1,[("A","What"),("B","Number"),("C","")]); put(ws,f"D{y+1}","Where the number comes from",font=A(bold=True)); ws.row_dimensions[y+1].height=17; y+=2; V={}
    for k,w,v,note in IN:
        put(ws,f"A{y}",w); V[k]=f"$B${y}"; at[k]=f"B{y}"; put(ws,f"D{y}",note,font=g)
        if isinstance(v,str): put(ws,f"B{y}",v,GRY)
        else: blue(f"B{y}",v)
        y+=1
    # chain
    y+=1; title(y,"From the crash to the tier 1 boss: how many trips"); head(y+1,[("A","What"),("B","Cheapest way"),("C","Dearest way")]); ws.row_dimensions[y+1].height=17; put(ws,f"D{y+1}","How it is counted",font=A(bold=True)); y+=2; T={}
    lines=["co","sm","ch","gu","siege","high","mag","me","po","cloth","wreck","pilot","bodies","all"]
    for i,k in enumerate(lines): T[k]=y+i
    L=ym-1      # the magazines stand below the others: they are counted from the sieges
    for c,q in (("B","M"),("C","N")):
        s=lambda col:f"SUMPRODUCT(${col}${y0}:${col}${L},{q}${y0}:{q}${L})"
        f=dict(co="="+s("J"),sm="="+s("G"),ch="="+s("H"),gu="="+s("I"),
        siege=f"=MAX(ROUNDUP({c}{T['co']}/MAX(0.01,{V['cores']}*(1-{V['fail']}/10)),0),ROUNDUP({c}{T['sm']}/MAX(0.01,{V['sm']}),0),ROUNDUP({c}{T['ch']}/MAX(0.01,{V['ch']}),0))",
        high=f"=ROUNDUP({c}{T['gu']}/MAX(0.01,{V['gu']}),0)",
        mag=f"=MAX(0,{c}{T['siege']}*({V['shot']}-{V['box']})-{V['had']})",
        me="="+s("E")+f"+$E${ym}*{c}{T['mag']}",po="="+s("F")+f"+$F${ym}*{c}{T['mag']}",cloth="="+s("D"),
        wreck=f"=MAX(0,ROUNDUP(MAX(0,{c}{T['me']}-{{craft.crash_metal}})/MAX(0.01,{V['me']}),0)-{c}{T['high']},ROUNDUP({c}{T['po']}/MAX(0.01,{V['po']}),0)-{c}{T['high']})",
        pilot=f"=IF({q}${R['suit']}>0,1,0)",bodies=f"=ROUNDUP(MAX(0,{c}{T['cloth']}-{V['cl0']})/MAX(0.01,{V['cl']}),0)",
        all=f"={c}{T['siege']}+{c}{T['high']}+{c}{T['wreck']}+{c}{T['pilot']}")
        for k in lines:
            b=k in("siege","high","wreck","all"); put(ws,f"{c}{T[k]}",f[k],GRY if b else None,A(bold=b)).number_format="General" if k in("cloth","me","po","mag") else "0"
        put(ws,f"{q}{ym}",f"={c}{T['mag']}")
    W=dict(co=("Tier 1 cores needed","Price x how many, all rows."),sm=("Small machines' parts needed",""),ch=("Chargers' parts needed",""),gu=("Aircraft gun parts needed",""),siege=("SIEGES","The largest of three: for the cores, for the small parts, for the chargers' parts."),high=("TRIPS TO A HIGH WRECK","Gun parts / parts in one high wreck. Each also brings home one load of metal and its powder."),mag=("Magazines he must make","What he shoots, less the boxes and the crash."),me=("Metal needed",""),po=("Powder needed",""),cloth=("Cloth needed",""),wreck=("TRIPS TO A LOW WRECK","Metal or powder that the crashed plane and the high wrecks did not bring."),pilot=("Trip to the pilot","The suit goes home to the bench to be mended."),bodies=("Frozen soldiers to search","Cloth that the crash did not give. On the way, not a trip of its own."),all=("ALL TRIPS OUT","Sieges, wrecks and the pilot. The boss is not in it."))
    for k in lines: put(ws,f"A{T[k]}",W[k][0],font=A(bold=W[k][0].isupper())); put(ws,f"D{T[k]}",W[k][1],font=g)
    at.update({k+"_b":f"B{T[k]}" for k in lines}); at.update({k+"_c":f"C{T[k]}" for k in lines})
    # order
    y=T["all"]+2; title(y,"In what order, cheapest way"); head(y+1,[("A","Step"),("B","Cores spent so far"),("C","Sieges so far")]); put(ws,f"D{y+1}","Why now",font=A(bold=True)); ws.row_dimensions[y+1].height=30; y+=2
    lin=lambda k:f"MIN({k},M{R['lining']})*J{R['lining']}"; sl=f"M{R['slot1']}*J{R['slot1']}"
    steps=[("1. The crash: coat, rifle, first night","0","Nothing is made yet."),("2. Bench and warm clothes","0","The day on low ground is free."),("3. Up to the pilot, home, mend the suit","0","He can now reach the high wreck and come back."),
    ("4. Siege, first piece of lining",lin(1),"The first core is worn the same evening."),("5. High wreck, then siege, first slot and a part in it",f"{lin(1)}+{sl}","The rifle changes. The next sieges feel different."),("6. Siege, second piece",f"{lin(2)}+{sl}","About 160 m up and back on a calm day."),("7. Siege, third piece",f"{lin(3)}+{sl}","A whole calm day at the foot of tier 2."),("8. The boss of tier 1",f"B{T['co']}","The boss is outside this count.")]
    for i,(w,f,note) in enumerate(steps):
        put(ws,f"A{y}",w,wrap=True); put(ws,f"B{y}","="+f).number_format="0"; put(ws,f"C{y}",f"=B{T['siege']}" if i==7 else f"=ROUNDUP(B{y}/MAX(0.01,{V['cores']}*(1-{V['fail']}/10)),0)").number_format="0"; put(ws,f"D{y}",note,font=g); at[f"step{i+1}"]=f"C{y}"
        if i==4: ws.row_dimensions[y].height=29
        y+=1
    # cold
    y+=1; title(y,"How long he can stand still by day before his warmth is empty, minutes")
    put(ws,f"A{y+1}","Wind on low ground, m/s"); put(ws,f"B{y+1}","={world.wind_day_ms}",GRY); put(ws,f"D{y+1}","Type 2 over it for a windy day. Tier 2 begins about 95 m up and 1.5 km on foot. No fire, no food.",font=g); wind=f"$B${y+1}"
    put(ws,f"A{y+2}","One piece of lining gives, °C"); blue(f"B{y+2}",1); pc=f"$B${y+2}"; put(ws,f"D{y+2}","Mine. At 2 the full lining makes him +15.",font=g); y+=3; at["wind"]=wind.replace("$",""); at["piece"]=pc.replace("$","")
    head(y,[("A","The same place without clothes"),("B",None),("C",None)]+[(c,None) for c in "DEFGHI"]); yh=y; hs="DEFGHI"
    for c,h in zip(hs,HEIGHTS): blue(f"{c}{y}",h); ws[f"{c}{y}"].number_format='0" m"'
    ws.row_dimensions[y].height=17; ya,yv,yc=y+1,y+2,y+3
    for r,w in ((ya,"Air, °C"),(yv,"Wind there, m/s"),(yc,"Air with the wind on bare skin, °C")): put(ws,f"A{r}",w)
    for c in hs:
        put(ws,f"{c}{ya}",f"={{check.day_air_c}}-0.06*{c}${yh}").number_format="0.0"; put(ws,f"{c}{yv}",f"={wind}*MIN(2,1+0.0033*{c}${yh})+MIN(1.5,0.05*MAX(0,{c}${yh}-20))").number_format="0.0"; put(ws,f"{c}{yc}",f"={wc(f'{c}{ya}',f'{c}{yv}')}").number_format="0.0"
    n=len(GEAR); yf=yc+1; ym2=yf+n+1; suit=yf+3
    for y,t in ((yf,"How it feels in his clothes, °C"),(ym2,"Minutes until his warmth is empty")): head(y,[("A",t),("B","Warmer by, °C"),("C","Keeps out wind up to, m/s")]+[(c,f"={c}${yh}") for c in hs]+([("J","Up and back")] if y==ym2 else [])); [setattr(ws[f"{c}{y}"],"number_format",'0" m"') for c in hs]
    put(ws,f"K{ym2}","Up and back = the highest place he can walk to, stay one minute, and walk home warm. Calm day, slope 1 in 4.",font=g); put(ws,f"K{ym2+1}","My own sums, NOT approved and NOT live: they do not follow the blue cells.",font=A(color="B4500F"))
    for i,(w,d,k,far) in enumerate(GEAR):
        y=yf+1+i; z=ym2+1+i; put(ws,f"A{y}",w); put(ws,f"A{z}",w)
        if i<2: put(ws,f"B{y}",d,GRY)
        elif i==2: blue(f"B{y}",d)
        else: put(ws,f"B{y}",f"=$B${suit}+{d[1]}*{pc}",GRY)
        if i<3: blue(f"C{y}",k)
        else: put(ws,f"C{y}",f"=$C${suit}",GRY)
        put(ws,f"B{z}",f"=B{y}"); put(ws,f"C{z}",f"=C{y}"); at[f"gear{i}"]=f"B{y}"
        for c in hs:
            put(ws,f"{c}{y}",f"={c}${ya}+({c}${yc}-{c}${ya})*MIN(1,MAX(0,{c}${yv}-$C{y}))+$B{y}").number_format="0.0"
            put(ws,f"{c}{z}",f"=IF({c}{y}>=0,\"all day\",IF(100/({{cold.rate}}*-{c}{y})/60>={{world.day_min}},\"all day\",100/({{cold.rate}}*-{c}{y})/60))",al="right").number_format="0.0"; at[f"cold{i}{c}"]=f"{c}{z}"
        put(ws,f"J{z}",far,font=A(color="B4500F"),al="right")
    return at
