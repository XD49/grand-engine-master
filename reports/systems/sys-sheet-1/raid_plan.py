# SYS-SHEET-RAID-1: the tab "Raid curve", filled with Systems' stand-ins by RAID-TABLES-1. Not in the game and not sent to it. build.py draws it; test.py checks it
TAB="Raid curve"; WID=[20,34,19,19,19,24,84]
SUB="Not in the game yet, and nothing here is sent to it. Orange numbers are Systems' stand-ins, and you may change them. A raid ends only when he escapes or dies."
DECIDED={("raise.explore",2),("raid.ring1",4),("raid.ring2",4)}      # the numbers the director has already given or agreed to
STAND={}      # (name, column): Systems' stand-ins
for i,r in enumerate([(20,3,20,10),(40,5,17,18),(60,9,13,26),(75,12,10,34),(90,15,8,40)],1): STAND.update({(f"raid.level{i}",c+2):v for c,v in enumerate(r)})
for n,r in (("raid.ring1",(0,1,5,8)),("raid.ring2",(1500,1,5,4))): STAND.update({(n,c+2):v for c,v in enumerate(r)})
STAND.update({("raise.siege1",2):1,("raise.siege2",2):3,("raise.daughter",2):4,("raise.explore",3):"={att.explore}",("raise.shoot",3):"={att.shoot}",("raise.siege1",3):"={att.siege1}",("raise.siege2",3):"={att.siege2}"})
T=[("How much comes: by level",["Name in the game","Level","From this much attention (0 to 100)","Machines in one wave","Seconds between waves","Most alive at once","Note"],
 [[f"raid.level{i}",f"Level {i}",None,None,None,None,n] for i,n in enumerate(["One table for the whole game. More attention means a higher level, and less a lower one. The number is also his way out: from 20 he hides 10 seconds, from 60 it is 30.","No last wave: waves keep coming at the level he is on.","How many levels is not decided. Fill as many rows as you want and leave the rest empty.","Systems' choice, not decided: the level follows the attention number, 'wanted' in the code.","Systems' choice, not decided: the level also sets the most alive at once. 40 is the most in the game today.","The number for level 1 must be above 0, because at 0 he is free.","",""],1)]),
("What comes: by distance from the start",["Name in the game","Distance ring","Starts this far from the start, m","Small machine comes (1 yes, 0 no)","Small machines for each big one (0 = none)","The charger comes with every ... wave (0 = never)","Note"],
 [[f"raid.ring{i}",f"Ring {i}"+(", nearest" if i==1 else ""),None,None,None,None,n] for i,n in enumerate(["How many rings is not decided. Fill as many rows as you want and leave the rest empty.","The start at 1,500 m is the step the land study used. The charger comes twice as often. The big one is agreed: one after every five small ones. In the tab Enemies that is one machine in every 6.","A new machine gets its own column here once it exists. Rings 3 and more stay empty until then.","Systems' choice, not decided: the place where the raid was called decides the ring, for the whole raid.","",""],1)]),
("Where each action starts, and what raises it",["Name in the game","Action","Starts at level","Adds this much attention","For each","What raises it further","Note"],
 [["raise.explore","Exploring: walking in the open",1,None,"minute","Staying in the open","Decided: starts at 1 and climbs the normal curve."],
  ["raise.shoot","Shooting a lot",None,None,"shot","More shots","On the director's list of what raises it."],
  ["raise.siege1","Sleeper siege, tier 1",None,None,"minute","Staying while the core thaws","A longer thaw climbs higher on the same curve."],
  ["raise.siege2","Sleeper siege, tier 2",None,None,"minute","The same","The director's example: a later siege can start right at 3. Systems put it on tier 2."],
  ["raise.siege3","Sleeper siege, tier 3",None,None,"minute","The same","Systems' choice, not decided: actions add per minute or per shot, and a start level never lowers his attention. The amounts are on the tab Attention."],["raise.daughter","Entering a running daughter foundry",None,"nothing","","Only the light raises it","Decided on 26 December: a big raid starts right away. That this is level 4 is Systems' choice. Why: the page SYS-DAUGHTER-1."],
  ["raise.factory","OPEN: a running factory at home",None,None,"minute","Not decided","OPEN: it is progress, but it is also home. Leave it empty until the director decides."],
  [None,"Staying or camping at home","never","never","","Nothing","Decided: home does not raise it. So there is no number to fill in."]]),
("Bosses: outside the curve, made by hand",["Name in the game","Boss","Which machine","Its own biome","Page of the fight","","Note"],
 [[None,f"Tier {i} boss",None,None,None,"",n] for i,n in enumerate(["Only a placeholder. The raid curve does not run a boss fight, and the game reads nothing here.","Bosses are met in order of distance from the start, tier 1 nearest.","Four rows, after the four biome tiers decided on 25 December. The tab Tiers still shows the older eight.",""],1)])]
def rows():      # (row, kind, cells): title, head or row
    y=4
    for k,(t,h,R) in enumerate(T):
        if k: yield y,"title",[t]; y+=1
        yield y,"head",h; y+=1
        for r in R: yield y,"row",r; y+=1
        y+=1
