# SYS-SHEET-1: builds the workbook (sheet_v1.xlsx) and homes.csv from data.py. Then recalc.ps1 (Excel) and export.py make numbers.csv
import sys,os,re,csv; sys.dont_write_bytecode=True; HERE=os.path.dirname(os.path.abspath(__file__)); os.chdir(HERE); sys.path[:0]=[HERE]+[p for p in [os.environ.get("PYLIB","")] if p]
import data as D, check_drift as K, raid_plan as RP, gear_plan as GP, craft_plan as CP, att_plan as ATP
from openpyxl import Workbook
from openpyxl.styles import Font,PatternFill,Alignment,Border,Side
from openpyxl.formatting.rule import FormulaRule
from openpyxl.worksheet.datavalidation import DataValidation
F=lambda c:PatternFill("solid",fgColor=c); YEL,BLU,HEAD,SUB,GRY,RED=F("FFF2B3"),F("CFE2F3"),F("2B3640"),F("DDE3E7"),F("EEEEEE"),F("F4B6B0")
A=lambda **k:Font(name="Arial",size=k.pop("size",10),**k); line=Side(style="thin",color="D0D5D9"); BOX=Border(bottom=line)
wb=Workbook(); wb.remove(wb.active); REF={}; PEND=[]; EXPORT=[]
def put(ws,at,v,fill=None,font=None,wrap=False,al=None):
    c=ws[at]; c.font=font or A(); c.alignment=Alignment(vertical="center",wrap_text=wrap,horizontal=al)
    if fill: c.fill=fill
    if isinstance(v,str) and "{" in v and v.startswith("="): PEND.append((c,v))
    else: c.value=v
    return c
def tab(name,head,widths,cols,sub):
    ws=wb.create_sheet(name); ws.sheet_view.showGridLines=False
    put(ws,"A1",name,font=A(size=15,bold=True)); put(ws,"A2",sub,font=A(color="5A6670"))
    for i,(h,w) in enumerate(zip(cols,widths)): L=chr(65+i); ws.column_dimensions[L].width=w; put(ws,f"{L}4",h,HEAD,A(bold=True,color="FFFFFF"),True)
    ws.row_dimensions[4].height=30; ws.freeze_panes="A5" if head is None else head; return ws
COLS=["Name in the game","What it is","In the game today","Planned, not in the game","Unit","Lowest","Highest","Status","Note","Where it lives in the game"]; WID=[25,54,13,16,12,9,9,9,64,42]
SUBT={"World":"Day, night and weather","Cold":"How warmth and health go down and come back","Fire":"How long wood lasts and how far it warms","Guns":"The rifle and the axe","Finds":"What lies at the crash, at a sleeper and on the frozen soldiers","Enemies":"The small machine, the charger and the approved big one","Raid":"What comes, when and how many","Patrol":"The few machines that come before any raid. Only their bite is their own number","Sleeper":"The thaw and the core"}
TABS=list(SUBT); ST={}
def status(ws,r,first="C"): put(ws,f"H{r}",f'=IF(NOT(ISNUMBER({first}{r})),"EMPTY",IF(OR({first}{r}<F{r},{first}{r}>G{r}),"OUT","OK"))',al="center")
start=wb.create_sheet("Start here")
last={}
for t in TABS:
    ws=tab(t,"C5",WID,COLS,SUBT[t]+". Yellow cells are yours to change."); y=5
    for x in [x for x in D.R if x["tab"]==t and x["name"] not in D.ASIDE]+[x for x in D.R if x["tab"]==t and x["name"] in D.ASIDE]:
        n=x["name"]
        if n in D.ASIDE and "aside" not in REF: y+=1; put(ws,f"A{y}","Not used in this play",font=A(size=12,bold=True)); y+=1; REF["aside"]=""
        put(ws,f"A{y}",n or "",font=A(color="5A6670",size=9)); put(ws,f"B{y}",x["what"],wrap=True)
        if n: put(ws,f"C{y}",x["today"],YEL,A(bold=True)); REF[n]=f"'{t}'!$C${y}"; EXPORT.append((n,f"'{t}'",y,x["unit"]))
        else: put(ws,f"C{y}","not there",font=A(color="8A949C"))
        if x["new"] is not None: put(ws,f"D{y}",x["new"],BLU,A(bold=True)).number_format="0.000" if isinstance(x["new"],str) else "General"; ST[x["what"]]=f"'{t}'!$D${y}"
        for c,v in zip("EFG",[x["unit"],x["lo"],x["hi"]]): put(ws,f"{c}{y}",v,font=A(color="5A6670"))
        status(ws,y,"C" if n else "D"); put(ws,f"I{y}",x["note"],font=A(color="5A6670"),wrap=True)
        used=[h for h in x["homes"] if h[2]]
        if used: v,l=K.find(used[0][0],used[0][1],D.COMMIT); put(ws,f"J{y}",f"{used[0][0].split('/')[-1]}, line {l}",font=A(color="5A6670",size=9))
        if len(x["note"])>68 or len(x["what"])>56: ws.row_dimensions[y].height=27
        y+=1
    last[t]=y+1
EXPORT.sort(key=lambda e:[x["name"] for x in D.R].index(e[0]))      # the order of the file does not follow the tabs
for a,b,s in D.PAIRS:      # both rows go red
    (t,ya),(_,yb)=[re.match(r"'(.+)'!\$C\$(\d+)",REF[n]).groups() for n in (a,b)]
    for y,o in ((ya,yb),(yb,ya)): put(wb[t],f"H{y}",f'=IF(NOT(ISNUMBER(C{y})),"EMPTY",IF(OR(C{y}<F{y},C{y}>G{y},AND(ISNUMBER(C{o}),C{ya}>{"=" if s else ""}C{yb})),"OUT","OK"))',al="center")
q=lambda k:ST[[s for s in ST if k in s][0]]
REF.update({"big.x":q("Big one (approved)"),"big.eye":q("an eye hit counts"),"big.every":q("one machine in every"),"big.gear":q("carries gear"),"big.bite":q("Big one: bite"),"night.patrols":q("Patrols at night"),"pack.slot":q("one pack slot")})
def section(t,title,cols):
    ws=wb[t]; y=last[t]; put(ws,f"A{y}",title,font=A(size=12,bold=True)); y+=1
    for i,h in enumerate(cols): put(ws,f"{chr(65+i)}{y}",h,SUB,A(bold=True),True)
    last[t]=y+1; return ws
RC=["Check name","Result","With today's numbers","With the planned numbers","Unit","Lowest","Highest","Status","How it is counted"]
def res(t,name,what,f,unit,lo=None,hi=None,how="",appr=None,fmt="0.0#",key=None):
    ws=wb[t]; y=last[t]; put(ws,f"A{y}",name or "",font=A(color="5A6670",size=9)); put(ws,f"B{y}",what,wrap=True); put(ws,f"C{y}",f).number_format=fmt
    if appr: put(ws,f"D{y}",appr,BLU).number_format=fmt
    put(ws,f"E{y}",unit,font=A(color="5A6670"))
    if lo is not None: put(ws,f"F{y}",lo,YEL); put(ws,f"G{y}",hi,YEL); status(ws,y)
    put(ws,f"I{y}",how,font=A(color="5A6670"),wrap=True); 
    if len(how)>68: ws.row_dimensions[y].height=27
    REF[name or key]=f"'{t}'!$C${y}"; last[t]=y+1
def wc(T,v): return f"IF(OR(({v})*3.6<4.8,({T})>10),({T}),13.12+0.6215*({T})-11.37*(({v})*3.6)^0.16+0.3965*({T})*(({v})*3.6)^0.16)"
empty=lambda f,x="1":f"IF(({f})<0,100/({{cold.rate}}*-({f})*{x}),0)"
# World
section("World","What follows from it",RC)
res("World",None,"One hour on the clock by day","={world.day_min}*60/12","seconds",10,600,"The day is 12 hours, 07:00 to 19:00.",key="w1")
res("World",None,"One hour on the clock at night","={world.night_min}*60/12","seconds",10,600,"The night is 12 hours, 19:00 to 07:00.",key="w2")
res("World","check.day_air_c","Air by day on flat ground","={world.day_air_c}+{world.cold_shift_c}","°C",-40,10,"Air by day + cold shift. 100 m up it is 6 degrees colder.")
res("World","check.night_air_c","Air at the coldest hour on flat ground","={world.dawn_air_c}+{world.cold_shift_c}","°C",-60,0,"Air at the coldest hour + cold shift.")
res("World",None,"The coldest hour is","=19+12*(1-MIN(MAX({world.turn_min}*60,1),{world.day_min}*60,{world.night_min}*60)/({world.night_min}*60))-24","clock hour",0,7,"When the light starts to come back. 4.6 is 04:36.",key="w3")
# Cold
section("Cold","What follows from it",RC)
DW="{world.wind_day_ms}"; NW="{world.wind_night_ms}"; HN=f"{NW}*(1-{{cold.wall_stops}})"
res("Cold","check.day_felt_c","Day, flat ground, no clothes: feels",f"={wc('{check.day_air_c}',DW)}","°C",-30,5,"Wind chill of the air. Under 4.8 km/h the wind does not count.")
res("Cold","check.day_empty_s","By day, no clothes: a full bar of warmth lasts",f"={empty('{check.day_felt_c}')}","seconds",0,3600,"100 / (rate x felt cold). 0 = it never empties.")
res("Cold",None,"By day, in the coat: a full bar of warmth lasts",f"={empty('{check.day_felt_c}+{cold.coat_c}')}","seconds",0,3600,"The same with the coat. 0 = it never empties.",key="c1")
res("Cold","check.night_felt_c","Coldest hour, flat ground, no clothes: feels",f"={wc('{check.night_air_c}',NW)}","°C",-90,0,"The night wind, nothing to stop it.")
res("Cold","check.night_empty_s","Coldest hour, no clothes: a full bar of warmth lasts",f"={empty('{check.night_felt_c}')}","seconds",5,600,"100 / (rate x felt cold).")
res("Cold","check.night_death_s","Coldest hour, no clothes: dead from full after",f"={empty('{check.night_felt_c}')}+{empty('{check.night_felt_c}','{cold.health_drain_x}')}","seconds",10,1200,"The bar, then 100 health at the faster rate.")
res("Cold","check.night_hull_felt_c","Coldest hour behind full walls, made clothes, no fire: feels",f"={wc('{check.night_air_c}',HN)}+{{cold.clothes_c}}","°C",-60,10,"The walls stop their share of the wind. No fire heat is counted.")
ws=wb["Cold"]; y=last["Cold"]+1; put(ws,f"A{y}","The night, hour by hour (flat ground, no fire). C: air. D: wind. E to H: feels with nothing, with the coat, with the clothes, and the seconds a full bar lasts with nothing",font=A(bold=True)); y+=1
for c,h in zip("BCDEFGH",["Clock","Air, °C","Wind, m/s","Nothing, °C","Coat, °C","Clothes, °C","Lasts, s"]): put(ws,f"{c}{y}",h,SUB,A(bold=True),True)
TU="MIN(MAX({world.turn_min}*60,1),{world.day_min}*60,{world.night_min}*60)"; NI="{world.night_min}*60"
for i in range(13):
    y+=1; tn=f"({i}/12*{NI})"; x=f"MAX(0,({tn}-({NI}-{TU}))/{TU})"; put(ws,f"I{y}",f"={x}^2*(3-2*{x})",font=A(color="FFFFFF",size=8)); put(ws,f"B{y}",f"{(19+i)%24:02d}:00",al="right")
    put(ws,f"C{y}",f"=(({{world.dusk_air_c}}+({{world.dawn_air_c}}-{{world.dusk_air_c}})*(1-(1-MIN(1,{tn}/MAX(1,{NI}-{TU})))^{{night.arc_pow}}))*(1-I{y})+{{world.day_air_c}}*I{y})+{{world.cold_shift_c}}")
    put(ws,f"D{y}",f"=IF(I{y}>=0.5,{DW},{{world.wind_dusk_ms}}+({NW}-{{world.wind_dusk_ms}})*MAX(0,MIN(1,({tn}+{TU}/2-{{world.dusk_calm_min}}*60)/{{night.wind_rise_s}})))")
    put(ws,f"E{y}",f"={wc(f'C{y}',f'D{y}')}"); put(ws,f"F{y}",f"=E{y}+{{cold.coat_c}}"); put(ws,f"G{y}",f"=E{y}+{{cold.clothes_c}}"); put(ws,f"H{y}",f"={empty(f'E{y}')}")
    for c in "CDEFG": ws[f"{c}{y}"].number_format="0.0"
    ws[f"H{y}"].number_format="0"
# Fire
section("Fire","How long a piece flames, minutes",RC)
def fl(cm,w): return f"{{fire.life_s}}*{cm}^{{fire.life_pow}}*(1-SQRT({{fire.ember_share}}))/{{fire.burn_speed}}*{{fire.wood_lasts_x}}/(1+{{fire.wind_eats}}*MIN({w},12))/(1+{{wood.wind_feed}}*MIN(({w})/8,1))/60"
AP="*{log.approved}/{check.log_flame_still_min}"
res("Fire","check.log_flame_still_min","Split log, still air",f"={fl('{wood.log_cm}','0')}","minutes",0.5,120,"One piece in a steady fire. A cold or wet piece takes longer to catch. The approved 7 is the director's.",appr=7)
REF["log.approved"]=REF["check.log_flame_still_min"].replace("$C$","$D$")
for w,k in [("Kindling","kindling"),("Stick","stick"),("Round","round")]:
    f=fl("{wood.%s_cm}"%k,"0"); res("Fire",None,f"{w}, still air",f"={f}","minutes",0.01,600,"The approved column shortens all wood by the same share. That is my reading, to be checked." if k=="kindling" else "",appr=f"={f}{AP}",key="f"+k)
f=fl("{wood.log_cm}","0"); res("Fire","check.log_flame_hull_min","Split log behind full walls, night wind",f"={f}","minutes",0.5,120,"Full walls let no wind reach the wood. The crash hull is not quite that: it lets 3% in, so a log there lasts about 54.",appr=f"={f}{AP}")
f=fl("{wood.log_cm}",NW); res("Fire",None,"Split log in the open, night wind",f"={f}","minutes",0.2,120,"In a big fire. In a small one the wind feeds it less: up to 23 minutes today.",appr=f"={f}{AP}",key="fo")
res("Fire",None,"Split logs flaming end to end for one night, behind full walls","={world.night_min}/{check.log_flame_hull_min}","logs",0.05,30,"One log at a time. A bigger fire uses more.",appr="={world.night_min}/{check.log_flame_hull_min}*{check.log_flame_still_min}/{log.approved}",key="fn")
res("Fire","check.warm_edge_10kw_m","Warm circle of a 10 kW fire","={fire.warm_edge_m}+{fire.warm_edge_per_kw}*SQRT(10)","m",0.5,20,"How warm it feels inside the circle is not in this version.")
# Guns, Enemies
section("Guns","What follows from it",RC)
hit=lambda h,d:f"ROUNDUP({h}/{d}-0.000001,0)"
res("Guns","check.rounds_start","Rounds with the rifle: it is full, plus its spares","={rifle.magazine}*(1+{rifle.start_spare})","rounds",1,5000,"")
res("Guns","check.rounds_crash","... and with every case at the crash","={check.rounds_start}+{rifle.magazine}*MAX(0,MIN({crash.ammo_cases}*{crash.case_magazines},{rifle.most_spare}-{rifle.start_spare}))","rounds",1,5000,"The most he can carry today cuts it off.")
res("Guns",None,"A magazine is empty after","={rifle.magazine}/{rifle.rounds_per_s}","seconds",0.5,60,"",key="g1")
res("Guns",None,"Damage a second while he fires","={rifle.damage}*{rifle.rounds_per_s}","health",5,2000,"Every round hits the body.",key="g2")
section("Enemies","What follows from it",RC)
res("Enemies","check.hits_small","Body hits to kill a small machine","="+hit("{swarm.health}","{rifle.damage}"),"hits",1,6,"Health / damage, rounded up. The same on patrol. An eye hit always kills it.",fmt="0")
res("Enemies",None,"Axe hits to kill a small machine","="+hit("{swarm.health}","{axe.damage}"),"hits",1,6,"",fmt="0",key="e1")
res("Enemies",None,"Bites that kill him from full health","=ROUNDUP(100/MAX({swarm.bite},0.01),0)","bites",2,50,"",fmt="0",key="e2")
res("Enemies","check.walk_ms","He walks","={player.walk}*{player.walk_x}","m/s",0.5,6,"")
res("Enemies","check.run_ms","He runs","={player.run}*{player.walk_x}","m/s",1,12,"")
res("Enemies","check.swarm_fast_ms","The fastest small machine","={check.walk_ms}*{swarm.speed_high}","m/s",0.5,12,"It takes its speed from his walk. Change his walk and it changes too.")
res("Enemies",None,"Small machines, slowest over fastest","={swarm.speed_low}/{swarm.speed_high}","",0.1,1,"Over 1 means the two shares are the wrong way round.",key="e3")
res("Enemies","check.charger_hits_open","Rounds to kill the charger, weak spot open","="+hit("{charger.health}","{rifle.damage}"),"hits",1,200,"",fmt="0")
res("Enemies",None,"Rounds to kill the charger through the shell","="+hit("{charger.health}","({rifle.damage}*MAX({charger.shell_share},0.0001))"),"hits",1,5000,"",fmt="0",key="e4")
NA='="not there"'
res("Enemies",None,"Big one: health",NA,"health",how="Small machine x 3, so it follows the small one.",appr="={swarm.health}*{big.x}",key="b1")
res("Enemies",None,"Big one: body hits to kill",NA,"hits",how="",appr="="+hit("{swarm.health}*{big.x}","{rifle.damage}"),fmt="0",key="b2")
res("Enemies",None,"Big one: eye hits to kill",NA,"hits",how="",appr="="+hit("{swarm.health}*{big.x}","({rifle.damage}*{big.eye})"),fmt="0",key="b3")
# Raid waves
ws=section("Raid","The waves",["Name in the game","Wave","Comes at","Of them big ones (approved)","Unit","Machines","So far","Status","How it is counted"]); y0=last["Raid"]
for i,(a,n) in enumerate(D.WAVE):
    y=y0+i; put(ws,f"A{y}",f"raid.wave{i+1}",font=A(color="5A6670",size=9)); put(ws,f"B{y}",f"Wave {i+1}"); put(ws,f"C{y}",a,YEL,A(bold=True)); put(ws,f"E{y}","seconds",font=A(color="5A6670")); put(ws,f"F{y}",n,YEL,A(bold=True)); put(ws,f"G{y}",f"=SUM(F${y0}:F{y})")
    put(ws,f"D{y}",f"=INT(G{y}/{{big.every}})-INT((G{y}-F{y})/{{big.every}})",BLU); prev=f"C{y}<=C{y-1}" if i else f"C{y}<0"
    put(ws,f"H{y}",f'=IF(OR(NOT(ISNUMBER(C{y})),NOT(ISNUMBER(F{y}))),"EMPTY",IF(OR(C{y}>1800,F{y}<0,F{y}>60,{prev}),"OUT","OK"))',al="center")
    put(ws,f"I{y}","Every 6th machine of the whole raid is a big one, in place of a small one. OUT when a wave comes before the one above it." if i==0 else "",font=A(color="5A6670"),wrap=True)
    REF[f"raid.wave{i+1}_at_s"]=f"'Raid'!$C${y}"; REF[f"raid.wave{i+1}_machines"]=f"'Raid'!$F${y}"
ws.row_dimensions[y0].height=27; last["Raid"]=y0+10; w0,w1=y0,y0+8
section("Raid","What follows from it",RC)
res("Raid","check.raid_total","Small machines in the whole raid",f"='Raid'!$G${w1}","machines",1,400,"Fewer come if the most alive at once is reached.",fmt="0")
res("Raid","check.raid_last_s","The last wave comes at",f"='Raid'!$C${w1}","seconds",10,3600,"")
res("Raid",None,"Rounds to kill them all, every round on the body","={check.raid_total}*{check.hits_small}","rounds",1,9999,"The charger is not in it. No round misses.",appr=f"=SUM('Raid'!$F${w0}:$F${w1})*{{check.hits_small}}+SUM('Raid'!$D${w0}:$D${w1})*("+hit("{swarm.health}*{big.x}","{rifle.damage}")+"-{check.hits_small})",fmt="0",key="r1")
res("Raid",None,"... as a share of all rounds at the crash","={r1}/{check.rounds_crash}","share",0,2,"Over 1 means he cannot kill them all with the rifle from the crash alone.",key="r2")
res("Raid",None,"Big ones in the whole raid",NA,"machines",how="",appr=f"=SUM('Raid'!$D${w0}:$D${w1})",fmt="0",key="r3")
res("Raid",None,"... that carry gear",NA,"machines",how="One in every four, counted.",appr=f"=INT(SUM('Raid'!$D${w0}:$D${w1})/{{big.gear}})",fmt="0",key="r4")
section("Sleeper","What follows from it",RC)
res("Sleeper","check.thaw_25c_s","Thaw at a heat of 25 °C","=IF({sleeper.heat_none_c}>=25,0,{sleeper.thaw_s}/MIN(1,(25-{sleeper.heat_none_c})/({sleeper.heat_full_c}-{sleeper.heat_none_c})))","seconds",5,7200,"Half way between no thaw and full thaw it takes twice as long.")
res("Sleeper",None,"Full thaw heat over no thaw heat","={sleeper.heat_full_c}-{sleeper.heat_none_c}","°C",1,150,"Must be over 0.",key="s1")
res("Sleeper",None,"Machines that have come when a full-heat thaw ends",f"=SUMIF('Raid'!$C${w0}:$C${w1},\"<=\"&{{sleeper.thaw_s}},'Raid'!$F${w0}:$F${w1})","machines",0,400,"If the raid clock starts together with the thaw.",fmt="0",key="s2")
# Finds: grades
ws=wb["Finds"]; y=last["Finds"]; put(ws,f"A{y}","Drop grades (approved, not in the game)",font=A(size=12,bold=True)); y+=1
for c,h in zip("ABCDEFG",["Grade","How it looks","Colour","How often","","",""]): put(ws,f"{c}{y}",h,SUB,A(bold=True))
for g,l,c in [("Normal","white","F2F2F2"),("Rare","blue","4C8DF0"),("Special","yellow or gold","FFD640"),("Unique","orange or red","FF5C28")]:
    y+=1; put(ws,f"A{y}",g,font=A(bold=True)); put(ws,f"B{y}",l); put(ws,f"C{y}","",F(c)); put(ws,f"D{y}","not decided",font=A(color="8A949C"))
y+=1; put(ws,f"A{y}","How often each grade drops, and what each grade adds, has no number yet. So there is nothing to change here.",font=A(color="5A6670"))
# Tiers
ws=tab("Tiers","C5",[40,14]+[10]*8+[60],["What","Grows by","Tier 1","Tier 2","Tier 3","Tier 4","Tier 5","Tier 6","Tier 7","Tier 8","Note"],"Only tier 1 is in the game. Tiers 2 to 8 are a first try and go nowhere yet. Blue cells may be changed to try things.")
def trow(y,w,g,fs,note,fmt="0",blue=False):
    put(ws,f"A{y}",w,wrap=True); 
    if g is not None: put(ws,f"B{y}",g,BLU,A(bold=True))
    for i in range(8): put(ws,f"{chr(67+i)}{y}",fs(i,chr(67+i)),(BLU if blue else GRY) if i or blue else None).number_format=fmt
    put(ws,f"K{y}",note,font=A(color="5A6670"),wrap=True); ws.row_dimensions[y].height=27 if len(note)>60 else 15
trow(5,"Health of a small machine, tier by tier",1.3,lambda i,L:"={swarm.health}*$B$5^%d"%i,"Agreed on 19 December as a first try, for six tiers. 7 and 8 are my stretch of it.")
trow(6,"Its bite, tier by tier",1.2,lambda i,L:"={swarm.bite}*$B$6^%d"%i,"Agreed on 19 December as a first try.")
trow(7,"Better guns he has when he arrives","",lambda i,L:[0,0,1,1,2,2,3,3][i],"How many gun steps he is up by then.",blue=True)
trow(8,"Better guns once he has the tier's own","",lambda i,L:[0,1,1,2,2,3,3,3][i],"",blue=True)
trow(9,"Damage of one round, arriving",1.7,lambda i,L:"={rifle.damage}*$B$9^%s7"%L,"Each gun step is x1.7.")
trow(10,"Damage of one round, the tier's own gun",None,lambda i,L:"={rifle.damage}*$B$9^%s8"%L,"")
trow(11,"Body hits to kill, arriving",None,lambda i,L:f"=ROUNDUP({L}5/{L}9-0.000001,0)","Machine health and gun damage nearly cancel, so the tiers feel flat. That is a later talk.")
trow(12,"Body hits to kill, the tier's own gun",None,lambda i,L:f"=ROUNDUP({L}5/{L}10-0.000001,0)","")
trow(13,"Health of a big one, tier by tier",None,lambda i,L:f"={L}5*{{big.x}}","Approved, not in the game, not even on tier 1.")
trow(14,"Bites that kill him, tier by tier",None,lambda i,L:f"=ROUNDUP(100/MAX({L}6,0.01),0)","Without armour.")
for i in range(13): 
    if ws[f"C13"]: pass
ws["C13"].fill=GRY; ws["B7"].fill=ws["B8"].fill=PatternFill()
# Raid curve: empty tables, the director's to fill. No status, no export
ws=tab(RP.TAB,"C5",RP.WID,RP.T[0][1],RP.SUB); put(ws,"A3",RP.T[0][0],font=A(size=12,bold=True))
for y,k,v in RP.rows():
    if k=="title": put(ws,f"A{y}",v[0],font=A(size=12,bold=True)); continue
    for i,x in enumerate(v):
        c=f"{chr(65+i)}{y}"
        if k=="head": put(ws,c,x or None,HEAD,A(bold=True,color="FFFFFF"),True)
        elif i in(2,3,4,5) and (x is None or (v[0],i) in RP.DECIDED):
            z=RP.STAND.get((v[0],i),x); lk=isinstance(z,str); put(ws,c,z,GRY if lk else BLU,A(bold=True,color="B4500F" if z is not None and not lk and (v[0],i) not in RP.DECIDED else "000000")); ws[c].border=BOX
        elif x: put(ws,c,x,font=A(color="5A6670",size=9 if i==0 else 10) if i!=1 else None,wrap=True)
    ws.row_dimensions[y].height=42 if k=="head" else 27 if len(str(v[-1]))>84 else 17
# Gear, tier 1: a proposal with live counts. No status, no export
ws=tab(GP.TAB,"B5",GP.WID,GP.HEAD,GP.SUB); GP.AT=GP.draw(ws,put,A,HEAD,BLU,GRY,BOX,wc)
# Crafting: the first four recipes. No status, no export to the game
ws=tab(CP.TAB,"C5",CP.WID,CP.RH,CP.SUB); CP.AT=CP.draw(ws,put,A,HEAD,BLU,GRY,BOX,REF)
# Attention, and the dead: stand-ins. No status, no export
for i in (1,3): REF[f"level{i}"]=f"'{RP.TAB}'!$C${4+i}"
for t in (ATP.ATT,ATP.DEAD): ws=tab(t,"C5",ATP.WID,ATP.HEAD,ATP.SUB[t]); ATP.AT[t]=ATP.draw(t,ws,put,A,BLU,GRY,BOX,REF)
# To game
ws=wb.create_sheet("To game"); order=["name","value","unit","lowest","highest"]
for i,(h,w) in enumerate(zip(order,[30,16,14,12,12])): ws.column_dimensions[chr(65+i)].width=w; put(ws,f"{chr(65+i)}1",h,font=A(bold=True))
# &"" : as text, or Google exports the shown, rounded number
put(ws,"A2","sheet.date"); put(ws,"B2",'=TEXT(TODAY(),"yyyy-mm-dd")'); ws.freeze_panes="A2"; y=3
for n,t,r,u in EXPORT:
    put(ws,f"A{y}",n); put(ws,f"B{y}",f'=IF(ISNUMBER({t}!$C${r}),IF({t}!$H${r}="OUT","WRONG",{t}!$C${r}&""),"MISSING")'); put(ws,f"C{y}",u); put(ws,f"D{y}",f'={t}!$F${r}&""'); put(ws,f"E{y}",f'={t}!$G${r}&""'); y+=1
for i in range(9):
    for suf,L,u,hi in [("at_s","C","seconds",1800),("machines","F","machines",60)]:
        r=w0+i; put(ws,f"A{y}",f"raid.wave{i+1}_{suf}"); put(ws,f"B{y}",f"=IF(ISNUMBER('Raid'!${L}${r}),IF('Raid'!$H${r}=\"OUT\",\"WRONG\",'Raid'!${L}${r}&\"\"),\"MISSING\")"); put(ws,f"C{y}",u); put(ws,f"D{y}",0); put(ws,f"E{y}",hi); y+=1
nnum=y-3; CH=[n for n in REF if n.startswith("check.")]
UN={}
for ws2 in [wb[t] for t in TABS]:
    for row in ws2.iter_rows(min_col=1,max_col=5):
        if isinstance(row[0].value,str) and row[0].value.startswith("check."): UN[row[0].value]=row[4].value
for n in CH:
    put(ws,f"A{y}",n); put(ws,f"B{y}",'=ROUND({%s},3)&""'%n); put(ws,f"C{y}",UN[n]); put(ws,f"D{y}",f'=ROUND(B{y}-MAX(0.01,ABS(B{y})*0.01),3)&""'); put(ws,f"E{y}",f'=ROUND(B{y}+MAX(0.01,ABS(B{y})*0.01),3)&""'); y+=1
ytg=y-1
# Check
ws=tab("Check","A5",[30,62,14,14,14,14],["Name","What it proves","The sheet says","The game says","Unit","Same?"],"The game works these out with its own rules and prints them. If one differs, a rule in the game has changed and the sheet is wrong.")
y=5
for n in CH:
    put(ws,f"A{y}",n,font=A(color="5A6670",size=9)); t,r=re.match(r"'(.+)'!\$C\$(\d+)",REF[n]).groups(); put(ws,f"B{y}",f"={t}!$B${r}",wrap=True); put(ws,f"C{y}","={%s}"%n).number_format="0.###"; put(ws,f"D{y}",None,YEL); put(ws,f"E{y}",UN[n])
    put(ws,f"F{y}",f'=IF(D{y}="","not printed yet",IF(ABS(C{y}-D{y})<=MAX(0.01,ABS(C{y})*0.01),"same","DIFFERS"))'); y+=1
yc=y-1; y+=1; put(ws,f"A{y}","Fixed numbers inside the formulas. They are not exported. If one changes in the game, the drift check says so.",font=A(bold=True))
for n,w,u,v,h in D.CONST: y+=1; put(ws,f"A{y}",n,font=A(color="5A6670",size=9)); put(ws,f"B{y}",w); put(ws,f"C{y}",v,GRY); put(ws,f"E{y}",u); REF[n]=f"'Check'!$C${y}"
ws.conditional_formatting.add(f"F5:F{yc}",FormulaRule(formula=['$F5="DIFFERS"'],fill=RED))
# Old copies: only the places that do NOT count. homes.csv keeps them all, for the coder
ws=tab("Old copies","A5",[27,62,15,15,62,66],["Name in the game","What it is","The game uses","This copy has","What the copy is","File and line"],f"You never need this tab. The game's files still hold these old copies of some numbers. The game does not use them. Read at {D.COMMIT}.")
W={x["name"]:x for x in D.R}; y=5; rows=[]; several=ncopy=0
for name,today,homes in K.allrows():
    if not name or name.startswith(("night.","wood.")): continue
    vals=set()
    for f,p,used,why in homes:
        v,l=K.find(f,p,D.COMMIT); assert v is not None,(name,f); vals.add(v); full=f[1:] if f[0]=="/" else f; rows.append([name,today,v,"yes" if used else "no",why,f"{full}:{l}"])
        if used: continue
        put(ws,f"A{y}",name,font=A(color="5A6670",size=9)); put(ws,f"B{y}",W[name]["what"],wrap=True); put(ws,f"C{y}",today); put(ws,f"D{y}",v,font=A(bold=v!=today)); put(ws,f"E{y}",why); put(ws,f"F{y}",f"{full}, line {l}",font=A(color="5A6670",size=9)); y+=1; ncopy+=1
    several+=len(vals)>1
ws.conditional_formatting.add("A6:C200",FormulaRule(formula=['AND($A6<>"",$A6=$A5)'],font=Font(color="FFFFFF")))      # a name shows once, its other copies under it
csv.writer(open("homes.csv","w",newline="",encoding="utf-8")).writerows([["name","sheet","found","used","why","where"]]+rows)
# Start here
ws=start; ws.sheet_view.showGridLines=False; ws.column_dimensions["A"].width=24; ws.column_dimensions["B"].width=118
put(ws,"A1","Balance sheet, version 1",font=A(size=16,bold=True)); put(ws,"A2","The numbers of the game in one place, as they are in the sleeper play of 25 December 2026",font=A(color="5A6670")); y=4
def P(a,b,fill=None,bold=False):
    global y; put(ws,f"A{y}",a,fill,A(bold=True)); put(ws,f"B{y}",b,font=A(bold=bold),wrap=True); ws.row_dimensions[y].height=28 if len(b)>125 else 17; y+=1
P("Not joined to the game yet","Changing a cell here does not change the game yet. A coder must first build the loader.",RED,True); y+=1
P("Yellow","Yours to change. It holds the number that is in the game today.",YEL); P("Blue","Planned, not in the game, and not sent to it. The note says whether it is approved or only a stand-in.",BLU); P("White","A formula. Do not type over it."); P("Red","Outside its lowest or highest, or in the wrong order. The game takes no file while one of its numbers is red.",RED); y+=1
P("Try this","Go to Enemies. Change the health of the small machine from 20 to 30. Further down, the hits to kill go from 2 to 3. Then put 20 back."); y+=1
def L(t,d): P(t,d+"."); ws[f"A{y-1}"].hyperlink=f"#'{t}'!A1"; ws[f"A{y-1}"].font=A(bold=True,color="1F5FA8",underline="single")
P("Your tabs","Each number of the game stands here once.",SUB,True)
for t,d in SUBT.items(): L(t,d)
L(RP.TAB,"The one raid curve: how much comes by level, what comes by place, and where each action starts. Stand-ins, not in the game yet"); L(GP.TAB,"What he makes in tier 1, what it costs, and how many sieges and wreck trips that takes. A proposal, not in the game"); L(CP.TAB,"The first four recipes, the things they need, and the part each machine leaves. Not in the game yet"); L(ATP.ATT,"What raises and lowers the attention he draws. Stand-ins, not in the game yet"); L(ATP.DEAD,"The bodies, the hauler, the scavengers, and what a taken daughter foundry changes. Stand-ins, not in the game yet"); y+=1; P("Not for tuning","Grey tabs at the end. They show the same names again, for the coders. You never need to change anything there.",SUB,True)
for t,d in [("Tiers","How tiers 2 to 8 would grow. Not in the game"),("To game","The list the game will read. Only formulas. File, Download, CSV"),("Check","Results to compare with what the game works out itself"),("Old copies","Old copies of numbers in the game's files. The game does not use them")]: L(t,d)
y+=1
P("Out of range now",'=IF(SUMPRODUCT(--('+")+(".join(f"COUNTIF('{t}'!$H$5:$H$120,\"OUT\")+COUNTIF('{t}'!$H$5:$H$120,\"EMPTY\")>0" for t in TABS)+'))=0,"Nothing","See the red cells on: "&'+"&".join(f"IF(COUNTIF('{t}'!$H$5:$H$120,\"OUT\")+COUNTIF('{t}'!$H$5:$H$120,\"EMPTY\")>0,\"{t} \",\"\")" for t in TABS)+")"); y+=1
P("Not in version 1","Walking and climbing, the Watcher, the look, the sound, walls and building, food, vehicles, crafting beyond the proposals on the tabs Gear tier 1 and Crafting."); P("","How warm a fire feels at each distance, how fire spreads, and how many of his shots miss."); P("","How often each drop grade comes, and what it adds. No number exists yet.")
for t in TABS:
    w=wb[t]; w.conditional_formatting.add("H5:H120",FormulaRule(formula=['OR($H5="OUT",$H5="EMPTY")'],fill=RED,font=Font(bold=True))); w.conditional_formatting.add("C5:C120",FormulaRule(formula=['OR($H5="OUT",$H5="EMPTY")'],fill=RED))
start.conditional_formatting.add("B5:B60",FormulaRule(formula=['LEFT($B5,7)="See the"'],fill=RED))
for c,v in PEND: c.value=re.sub(r"\{([\w.]+)\}",lambda m:REF[m[1]],v)
wb[RP.TAB].sheet_properties.tabColor=wb[GP.TAB].sheet_properties.tabColor=wb[CP.TAB].sheet_properties.tabColor=wb[ATP.ATT].sheet_properties.tabColor=wb[ATP.DEAD].sheet_properties.tabColor="6FA8DC"
for t in ("Tiers","To game","Check","Old copies"): wb[t].sheet_properties.tabColor="9AA3A9"
for w in wb: w.page_setup.orientation="landscape"; w.page_setup.fitToWidth=1; w.page_setup.fitToHeight=0; w.sheet_properties.pageSetUpPr.fitToPage=True
wb.save("sheet_v1.xlsx"); print("numbers to the game",nnum,"| check results",len(CH),"| homes",len(rows),"of them copies",ncopy,"| numbers with homes that differ",several,"| rows in To game",ytg)
