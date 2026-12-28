# SYS-WATER-1: every number once. key, what it is, number, unit, status, note
H=1.8                       # his height, ValleySettings.cs
KNEE,WAIST,CHEST,STAND=.28,.55,.72,.67
SLOW=.35                    # the game's wade share, kept
WALK=2.6; SWIM=.8; DRAIN=1.0; UNDER=12.5; UNDERMS=.4; CHILL=15.
PWAIST=.5; EDGE=.3; FK=14.; FMIN=.3; FMAX=3.
SWEEPMS=1.0; SWEEPS=1.0; LETGO=.7
m=lambda s:round(s*H,2)
def flow(slope): return min(FMAX,max(FMIN,FK*slope**.5))
def mid(d): return 1-(1-EDGE)*min(1,d)**2                      # d = 0 at mid-stream, 1 at the water's edge
def push(depth):                                              # share of the flow added to his own speed
    s=depth/H
    if s<=KNEE: return 0.
    if s<=WAIST: return PWAIST*(s-KNEE)/(WAIST-KNEE)
    if s<CHEST: return PWAIST+(1-PWAIST)*(s-WAIST)/(CHEST-WAIST)
    return 1.
def wade(depth):
    s=min(1,max(0,(depth-.15)/(WAIST*H-.15))); return 1-(1-SLOW)*s
S,G,D="STAND-IN, director's","STAND-IN, the game's code","DECIDED rule, stand-in number, director's"
R=[
("Depths",None),
("water.knee","Knee: below this no push and no full soak",KNEE,"of his height",D,f"{m(KNEE)} m"),
("water.waist","Waist: slowest wading. Past it a current can take him off his feet",WAIST,"of his height",D,f"{m(WAIST)} m"),
("water.swim_from","Chest: deeper than this he swims",CHEST,"of his height",D,f"{m(CHEST)} m"),
("water.stand_from","Swimming, he stands up again when it is shallower than",STAND,"of his height",S,f"{m(STAND)} m. Under the chest on purpose, so he does not flicker between the two"),
("Speed",None),
("water.wade_free","No slowing in water shallower than",.15,"m",G,"Kept"),
("water.wade_x","Wading at the waist and deeper: share of his walk",SLOW,"share",G,f"Share kept. The depth where it is reached moves from 0.8 m to {m(WAIST)} m, his waist"),
("water.swim_ms","Swimming",SWIM,"m/s",S,"One speed. No fast swim in the first version"),
("Stamina",None),
("water.swim_stamina","Swimming costs, each second, moving or not",DRAIN,"stamina",D,"100 s from a full bar. Nothing comes back while he swims"),
("water.swim_heavy_x","The same with the pack over its limit",2,"times",S,"As climbing costs double, which is decided. The limit is not in the crash world yet"),
("water.under_health","Stamina empty: he goes under and loses each second",UNDER,"health",D,"8 s from full health"),
("water.under_ms","Under, he still moves toward the way he pushes at",UNDERMS,"m/s",S,"About 3 m in those 8 s. A last chance, not a rescue"),
("Wet and cold",None),
("water.wet_from","In water deeper than this he is fully wet at once",KNEE,"of his height",S,"At once is decided. From the knee is mine. Below it the game's own rule stays: wet by depth"),
("water.wet_chill","Soaked: feels colder by",CHILL,"\u00b0C",G,"Kept. This is wet.chill_c on the States list, not a second number"),
("The current",None),
("water.flow_k","Flow in m/s = this times the root of the river's slope",FK,"",S,"Slope 0.01 gives 1.4 m/s"),
("water.flow_min","... at least",FMIN,"m/s",S,"A river always moves"),
("water.flow_max","... at most",FMAX,"m/s",S,"Rapids"),
("water.flow_edge","At the river's edge the flow is this share of mid-stream",EDGE,"share",D,"Smooth curve between"),
("water.mouth_m","Past a river mouth the flow dies out over",12,"m",S,"Still water has no flow"),
("water.push_waist","Share of the flow that moves him at the waist",PWAIST,"share",D,"0 at the knee, 1 when he swims, a straight line between"),
("water.sweep_ms","Past the waist, a flow this fast takes him off his feet",SWEEPMS,"m/s",D,"Slower water only drags"),
("water.sweep_s","... after this long",SWEEPS,"s",S,"He staggers first, so he can step back"),
("Carried things and bodies",None),
("water.let_go_s","At the chest with a log or a core he stops. Pushing on this long lets it go",LETGO,"s",D,"So he never loses it by one step too many"),
("water.log_flow","A log floats at this share of the flow",.9,"share",D,"It floats where the water is deeper than half its thickness"),
("water.body_flow","Dead bodies and dead small machines",.7,"share",D,"They float low, where it is deeper than 0.4 m"),
("water.loot_flow","Loot that floats",.9,"share",D,"Wood, reeds, cloth, clothes, crates"),
("water.heavy_flow","Heavy loot rolls along the bed at this share of the flow",.2,"share",D,"Metal, stone, guns, magazines, tins. That it sinks is mine. In still water it stays where it fell"),
("water.small_dies_m","A small machine in water deeper than this goes dark",.3,"m",S,"Dies: decided 23 Dec. The depth is mine"),
("water.big_x","A breaker in water: share of its speed",.35,"share",G,"Kept. The current does not move it"),
("Getting out",None),
("water.out_reach_m","A bank or an ice edge he can climb is this near",1.6,"m",G,"From the ice playground. The ice must carry his weight"),
("water.out_high_m","... and no higher over the water than",.6,"m",S,"Higher: he must swim along it"),
("water.out_hold_s","He pushes toward it this long and climbs",.35,"s",G,"From the ice playground. No key to find"),
("water.out_safe_s","Ice he has just climbed onto does not crack for",2,"s",S,"Else he falls in again at once"),
]
