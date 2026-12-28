# RAID-TABLES-1: the tabs "Attention" and "The dead". Not in the game and not sent to it. build.py draws them, test.py checks them
S="stand-in"; D="decided"; G="in the game"; M="counted"; O="OPEN"
WID=[22,60,13,18,13,104]; HEAD=["Name","What it is","Number","Unit","Status","Note"]
ATT="Attention"; DEAD="The dead"; AT={}
SUB={ATT:"One hidden number, 0 to 100. The code calls it wanted. It sets the level on the tab Raid curve. Not in the game yet. Every stand-in is Systems' own number, and you may change it.",
DEAD:"What happens to killed machines, and who comes for them. Not in the game yet. Every stand-in is Systems' own number, and you may change it."}
# key, what, value, unit, status, note
T={ATT:[
("1. What raises it: only what moves him forward",[
 ("att.explore","Walking in the open, away from home",2,"each minute",S,"Unseen at first. In trees or behind rock it stands still."),
 ("att.shoot","A shot, while no raid runs",0.5,"each shot",S,"Shots in a raid do not count, so defending himself in a raid costs nothing."),
 ("att.push","Going into a farther ring for the first time",10,"once for a ring",S,"Pushing on. Going back there later adds nothing."),
 ("att.siege1","Sleeper siege, tier 1: while the core thaws",20,"each minute",S,"From the moment he is found. With the light it is 44 a minute. That gives nearly the raid he found fun."),
 ("att.siege2","Sleeper siege, tier 2: while the core thaws",10,"each minute",S,"It starts high, so it climbs more slowly."),
 ("att.seen","Standing in the Watcher's light","=0.4*60","each minute",G,"0.4 each second, in the game today. Only after it has found him."),
 ("att.lock","The light finds him again after he got out of it",10,"each time",G,"In the game today.")]),
("2. What never raises it",[
 (None,"Staying, camping or sleeping at home","never","",D,"Decided on 25 December."),
 (None,"A fire, crafting or building at home","never","",S,"Systems' reading of the same rule. The scout who finds an open camp fire and brings a raid (24 December) stands until the director answers."),
 (None,"A running factory at home","","",O,"It is progress, but it is also home. Leave it empty until the director decides.")]),
("3. What lowers it",[
 ("att.rock","Behind rock, a wall or a roof",2,"each second",D,"Decided on 24 December, and in the game today. Only after he is found. Before that it stands still."),
 ("att.trees","In trees or a blizzard",1,"each second",D,"Decided on 24 December, and in the game today. Only after he is found. Before that it stands still."),
 ("att.home","At home, while no raid runs",5,"each minute",S,"So home is the place to become quiet again."),
 ("att.floor","This near a thawing core it never falls under the number the siege began at",100,"m",S,"Only while a fire heats the core. It changes the approved 30 and 60 seconds of hiding there, so it is a question for the director."),
 (None,"He escapes, or he dies","to 0","",G,"")]),
("4. When the Watcher starts to look for him",[
 ("att.look","At this much attention the light comes looking","={level1}","of 100",S,"The same number as level 1 on the tab Raid curve. Machines come only once it has found him.")]),
("5. What follows from it",[
 ("m1","Minutes of walking in the open until the light comes looking","={att.look}/MAX(0.01,{att.explore})","minutes",M,"The day has 20 minutes."),
 ("m2","Shots until the light comes looking, if he does nothing else","={att.look}/MAX(0.01,{att.shoot})","shots",M,"A magazine holds 45."),
 ("m3","One whole night at home takes away","={att.home}*{world.night_min}","of 100",M,""),
 ("m4","Hidden behind rock, he is free from level 1 after","={level1}/{att.rock}","seconds",M,"Short. The director agreed to 30 seconds when every raid started at 60."),
 ("m5","... from level 3 after","={level3}/{att.rock}","seconds",M,"The 30 seconds he agreed to."),
 ("m6","... from the very top after","=100/{att.rock}","seconds",M,"")])],
DEAD:[
("1. The bodies",[
 (None,"A killed machine does not vanish. Its body is the loot","yes","",D,"Decided on 26 December. Today a body sinks away after 8 seconds."),
 (None,"The loot lies until","night","",D,"Decided on 26 December, when the hauler takes it. What the hauler does not visit lies on: Systems' stand-in, below. Whether scavengers may take some by day is still asked."),
 ("dead.most","Bodies the game can show in one picture, at most",800,"bodies",S,"In small machines, about, measured on a noisy PC (CORPSE-COUNT-1). About 400 with models as heavy as the final ones may be. The code today draws 384. More may lie out of his sight."),
 (None,"Over that, far bodies are drawn cheaply first, and no body goes","yes","",S,"Bodies stay (decided). See SYS-BODIES-1.")]),
("2. The hauler: a colossus that collects the bodies",[
 (None,"It comes only at night, and collecting never makes a raid stronger","yes","",D,"Decided on 26 December. Losing the loot is the only cost."),
 ("dead.hauler_after","It comes this long after dark",2,"minutes",S,"A short last chance to run out for the loot."),
 ("dead.hauler_least","It goes only to a place with at least this many bodies",20,"bodies",S,"So a small fight does not call a colossus, and it stays rare to see."),
 ("dead.hauler_rate","Bodies it takes",20,"each minute",S,""),
 ("dead.hauler_places","Places it visits in one night, the biggest first",1,"places",S,"What it does not reach lies there the next day.")]),
("3. Scavengers: robots that come to loot. He must fight them",[
 (None,"They come for the loot, and they also roam the world","yes","",D,"Decided on 26 December."),
 ("dead.scav_after","They come this long after a fight ends",3,"minutes",S,"Time to take the best things first."),
 ("dead.scav_n","How many come",2,"robots",S,"Small ones, my pick. More would be a second raid."),
 ("dead.scav_s","One of them strips a body in",30,"seconds",S,"It takes the part, if the body has one."),
 ("dead.scav_hp","Health of one, in small machines",2,"times",S,"Two small ones, so 4 body hits today. It runs away with what it has when it is hit."),
 (None,"Killed, it drops everything it took","yes","",S,"So he can win the loot back."),
 ("dead.scav_roam","Pairs of them that roam by day, near him",1,"pairs",S,"They strip bodies. They never empty a wreck on his land. They bite only when he comes near.")]),
("4. A taken daughter foundry",[
 (None,"Fewer patrols near it and fewer attacks at night, its loot, maybe an outpost","yes","",D,"Decided on 26 December, like a nest in Factorio."),
 ("dead.d_radius","Her patrols walk this far around her",800,"m",S,"The Level Designer's working figure is the same. It reaches home on 6 of 50 study lands."),
 ("dead.d_patrols","Once she is taken, her own patrols fall to",0,"times",S,"Hers stop. Patrols of the others stay, so the land stays dangerous."),
 ("dead.d_night","... and the night attacks she sends fall to",0,"times",S,"The other daughters still send theirs. How many is on the page SYS-DAUGHTER-1."),
 (None,"It stays so for the whole game","yes","",S,"The machines do not take it back.")]),
("5. What follows from it",[
 ("m1","Bodies in one whole raid of today","={check.raid_total}","bodies",M,"If he kills all of them."),
 ("m2","... of them with a machine's part","=ROUNDDOWN({check.raid_total}/MAX(1,{craft.small_one_in}),0)*{craft.small_count}","parts",M,"From the tab Crafting. The charger's part is not in it."),
 ("m3","The scavengers strip that field in","={check.raid_total}*{dead.scav_s}/60/MAX(1,{dead.scav_n})","minutes",M,"About one day. So he can take the best and fight for the rest."),
 ("m4","The hauler clears it in","={check.raid_total}/MAX(1,{dead.hauler_rate})","minutes",M,"Long enough to see it and to hide from it."),
 ("m5","Health of one scavenger","={swarm.health}*{dead.scav_hp}","health",M,"")])]}
def draw(name,ws,put,A,BLU,GRY,BOX,REF):
    y=3; at={}; q=f"'{name}'!$C$"
    for t,(title,rows) in enumerate(T[name]):
        put(ws,f"A{y}",title,font=A(size=12,bold=True)); y+=1 if t else 2
        for k,what,v,unit,st,note in rows:
            if k:
                at[k]=f"C{y}"
                if k[0]!="m": put(ws,f"A{y}",k,font=A(color="5A6670",size=9)); REF[k]=q+str(y)
            put(ws,f"B{y}",what); f=isinstance(v,str) and v.startswith("=")
            c=put(ws,f"C{y}",v if v!="" else None,GRY if f else BLU if st in(S,D,G) and not isinstance(v,str) else None,A(bold=True)); 
            if v!="" and not isinstance(v,str): ws[f"C{y}"].border=BOX
            ws[f"C{y}"].number_format="0.##" if v==0.5 else "General"
            put(ws,f"D{y}",unit or None,font=A(color="5A6670")); put(ws,f"E{y}",st,font=A(color="B4500F") if st in(S,O) else None); put(ws,f"F{y}",note or None,font=A(color="5A6670")); y+=1
        y+=1
    return at
