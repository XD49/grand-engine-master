# CRAFT-1: the tab "Crafting". The first four recipes, their things, and the part each machine leaves. Not in the game and not sent to it.
# build.py draws it, craft_export.py writes ../craft-1/*.csv from the counted workbook, test.py checks both
TAB="Crafting"; WID=[15,30,13,13,13,13,16,13,40,30,84]
SUB="A proposal. Nothing here is in the game, and nothing is sent to it. Blue cells may be changed. Every number is a stand-in until the director says otherwise."
S="stand-in"; IG="stand-in, in the game"; AG="amount agreed 25 Dec, in the game"
RH=["Recipe","What he makes","Way","Place on the bench","How many come out","Seconds","It needs","How many","Taken from","Status of the amount","Note"]
# recipe, name, way, place, out, seconds, needs, amount, from, status, note, key for other tabs
REC=[
("clothes","Warm clothes","coat",1,1,3,"coat",1,"worn, pack, ground or chest within 5 m",AG,"The way with the dead man's coat. Only the amounts are agreed. The 3 s and the 5 m are stand-ins, and today it is made at once.",None),
("clothes","Warm clothes","coat",1,1,3,"cloth","={clothes.cloth}","pack, ground or chest within 5 m",AG,"Change it on the tab Finds. It is the same number.",None),
("clothes","Warm clothes","no_coat",1,1,3,"cloth","={clothes.cloth_no_coat}","pack, ground or chest within 5 m",AG,"The way without the coat. Change it on the tab Finds.",None),
("magazine","Magazine, 45 rounds","one",2,1,3,"powder",1,"pack, ground or chest within 5 m",S,"The recipe is decided: powder and metal. The amounts are to tune.","mag_powder"),
("magazine","Magazine, 45 rounds","one",2,1,3,"metal",1,"pack, ground or chest within 5 m",S,"","mag_metal"),
("pickaxe","Pickaxe","one",3,1,3,"metal",4,"pack, ground or chest within 5 m",S,"","pick_metal"),
("pickaxe","Pickaxe","one",3,1,3,"stick",2,"pack, ground or chest within 5 m",S,"","pick_stick"),
("pickaxe","Pickaxe","one",3,1,3,"part_small",1,"pack, ground or chest within 5 m",S,"That it needs a machine's part is decided. How many is not.","pick_part"),
("sledge","Sledge","one",4,1,3,"log",4,"on the ground within 5 m",IG,"Logs go in no pack and no chest. They lie by the bench. The game has 4.5 m today.","sledge_log"),
("sledge","Sledge","one",4,1,3,"reeds",6,"pack, ground or chest within 5 m",IG,"The game takes them only from the pack today.","sledge_reeds")]
IH=["Item","What it is","Kind","Weight","How many in one place","In the game today","Its name in the game today","Needed for all four, once","Where it comes from","Status of the numbers","Note"]
ITEMS=[
("cloth","Cloth","material",1,50,"yes","scrap","Frozen soldiers, the crash",IG,"The game calls cloth 'scrap'. That is not the machines' scrap."),
("coat","Dead man's coat","worn",5,1,"yes","coat","A dead crewman at the crash",IG,"No weight while he wears it."),
("metal","Metal","material",20,20,"no","","Wrecks",S,"The game knows its weight. No place in the crash world gives it."),
("powder","Powder tin","material",0.5,50,"yes","powder","Ammo cases at the crash, wrecks",IG,"He can take it today, but nothing uses it."),
("part_small","Leg spike","part",1,50,"no","","Small machines only",S,"The name is Systems' pick. It is the point of the pickaxe."),
("part_charger","Shell plate","part",1,50,"no","","Chargers only",S,"The name is Systems' pick. None of the four recipes uses it."),
("stick","Stick","material",2,50,"yes","stick","Trees, dead wood",IG,""),
("log","Log","by the bench","",0,"yes","","Trees",IG,"Not a pack item. Dragged, or carried on the sledge."),
("reeds","Reed heads","material",0.5,50,"yes","reeds","Still water and rivers",IG,"I have not checked that any grow in the crash world."),
("clothes","Warm clothes","worn",10,1,"yes","clothes","The bench",IG,"Put on at once. No weight while he wears them."),
("magazine","Magazine, 45 rounds","ammo",1,6,"yes","magazine","The bench, ammo cases",IG,"The game's weight list calls it rifle_mag. The pack calls it magazine. One name is needed."),
("pickaxe","Pickaxe","tool",8,1,"no","","The bench",S,"Opens stone and coal. Neither can be mined in the crash world yet."),
("sledge","Sledge","by the bench","",0,"yes","","The bench",IG,"Not a pack item. It stands beside the bench.")]
DH=["Machine","What it is","Its part","Parts in one body","One body in every","The first one always","The part lies until","From one whole raid","How he gets it","Status of the numbers","Note"]
DROPS=[
("small","Small machine","part_small",1,20,"yes","hauler comes","=ROUNDDOWN({check.raid_total}/MAX(1,{craft.small_one_in}),0)*{craft.small_count}","Walks over it",S,"Counted, not by chance: the first, then one in every so many. 4 if he killed the first patrol before, 5 if not.","small"),
("charger","Charger","part_charger",1,1,"yes","hauler comes","={craft.charger_count}/MAX(1,{craft.charger_one_in})","Walks over it",S,"One charger comes in a raid today.","charger")]
# the bench and the chest: name, what it is, unit, number, status, note
BEN=[
("craft.near_m","A material this near the bench counts, loose or in a chest","m",5,S,"He agreed to 5 m to start with, on 26 December. The game has 4.5 m today, and only for logs."),
("craft.in_chests","What lies in a chest that near counts too","","yes","decided","Decided on 26 December. No chest exists in the game yet."),
("craft.chest_places","Places in one chest","places",24,S,"From SYS-CARRY-1. No weight limit, because it stands still. The director has not seen it."),
("craft.chest_sticks","Sticks in one chest","sticks",10,S,"From SYS-CARRY-1. The director has not seen it.")]
def draw(ws,put,A,HEAD_F,BLU,GRY,BOX,REF):
    g=A(color="5A6670"); at={}
    def cell(c,v,blue=False,**k):
        if v=="" : return
        if isinstance(v,str) and v.startswith("="): put(ws,c,v,GRY,A(bold=True))
        elif blue: put(ws,c,v,BLU,A(bold=True)); ws[c].border=BOX
        else: put(ws,c,v,**k)
    def table(y,title,heads,rows,blues):
        put(ws,f"A{y}",title,font=A(size=12,bold=True))
        for i,h in enumerate(heads): put(ws,f"{chr(65+i)}{y+1}",h,HEAD_F,A(bold=True,color="FFFFFF"),True)
        ws.row_dimensions[y+1].height=42
        for r,row in enumerate(rows):
            for i,v in enumerate(row): L=chr(65+i); cell(f"{L}{y+2+r}",v,L in blues and not isinstance(v,str),font=g if i in(0,8,10) else A(color="B4500F") if i==9 and v==S else None)
        return y+2
    nr=len(REC); r0=table(3,"1. The first four recipes, one row for each thing a recipe needs",RH,[x[:11] for x in REC],"EFH"); at["rec"]=r0
    for i,x in enumerate(REC):
        if x[11]: REF["craft."+x[11]]=f"'{TAB}'!$H${r0+i}"
        for L,j in (("E",4),("F",5)):       # one recipe, one number: the later rows follow the first
            f=next(k for k,z in enumerate(REC) if z[0]==x[0])
            if f<i: put(ws,f"{L}{r0+i}",f"={L}{r0+f}",GRY,A(bold=True)); ws[f"{L}{r0+i}"].border=BOX
    rng=lambda c:f"${c}${r0}:${c}${r0+nr-1}"; yi=r0+nr+1; i0=yi+2
    rows=[x[:7]+(f'=SUMIFS({rng("H")},{rng("G")},A{i0+i},{rng("C")},"<>no_coat")',)+x[7:] for i,x in enumerate(ITEMS)]
    table(yi,"2. The things in those recipes. Weight and places are for the pack: 40 places, slow above 500",IH,rows,"DE"); at["item"]=i0
    yd=i0+len(ITEMS)+1; d0=table(yd,"3. The part each machine leaves. Each kind of machine has its own part, and only that kind has it",DH,[x[:11] for x in DROPS],"DE"); at["drop"]=d0
    for i,x in enumerate(DROPS): REF[f"craft.{x[11]}_count"]=f"'{TAB}'!$D${d0+i}"; REF[f"craft.{x[11]}_one_in"]=f"'{TAB}'!$E${d0+i}"
    y=d0+len(DROPS)+1; at["metal"]=f"D{y}"; REF["craft.crash_metal"]=f"'{TAB}'!$D${y}"
    put(ws,f"A{y}","Metal lying in the crashed plane"); cell(f"D{y}",8,True); put(ws,f"J{y}",S,font=A(color="B4500F")); put(ws,f"K{y}","New, Systems' pick. Enough for the pickaxe and four magazines. Today the crash gives none.",font=g); y+=1
    for t in [f'="All four need "&H{i0+2}&" metal. That weighs "&H{i0+2}*D{i0+2}&" of the 500 he carries without slowing."',"The big machine leaves a thing he can wear or use, not only a part. It is left out here, because its own page has it (SYS-BRUTE-1).",
        "Decided on 26 December: a killed machine does not vanish, its body is the loot, and a hauler collects only at night. The loot lies until night. Systems' stand-in: the hauler goes only to the biggest place, with 20 bodies or more. Loot elsewhere lies on."]: put(ws,f"A{y}",t,font=g); y+=1
    y+=1; put(ws,f"A{y}","4. What the bench can reach",font=A(size=12,bold=True)); at["ben"]=y+2
    for c,h in zip("ABCDJK",("Name","What it is","Unit","Number","Status of the number","Note")): put(ws,f"{c}{y+1}",h,HEAD_F,A(bold=True,color="FFFFFF"),True)
    for i,x in enumerate(BEN):
        for c,v in zip("ABCDJK",x): cell(f"{c}{y+2+i}",v,c=="D" and not isinstance(v,str),font=g if c=="K" else A(color="B4500F") if v==S else None)
    return at
