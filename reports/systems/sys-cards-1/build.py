"""Builds SYS-CARDS-1.md and cards.html from one list, and checks that every page and picture exists.
Run: python -B build.py"""
import os, html, sys
H=os.path.dirname(os.path.abspath(__file__)); R=os.path.normpath(os.path.join(H,'..','..'))
S='systems/'
PAGE={ # short name: (page, its picture)
'CRAFT-1':(S+'craft-1/CRAFT-1.md',S+'craft-1/CRAFT-1_sheet.png'),
'ATTENTION-1':(S+'raid-tables-1/ATTENTION-1.md',S+'raid-tables-1/ATTENTION-1_picture.png'),
'RAID-CURVE-2':(S+'raid-tables-1/RAID-CURVE-2.md',S+'raid-tables-1/RAID-CURVE-2_picture.png'),
'THE-DEAD-1':(S+'raid-tables-1/THE-DEAD-1.md',S+'raid-tables-1/THE-DEAD-1_picture.png'),
'SYS-GEAR-1':(S+'sys-gear-1/SYS-GEAR-1.md',S+'sys-gear-1/SYS-GEAR-1_sheet.png'),
'SYS-DAUGHTER-1':(S+'sys-daughter-1/SYS-DAUGHTER-1.md',S+'sys-daughter-1/SYS-DAUGHTER-1_picture.png'),
'SYS-DAUGHTER-2':(S+'sys-daughter-2/SYS-DAUGHTER-2.md',S+'sys-daughter-2/SYS-DAUGHTER-2_flow.png'),
'SYS-LANDMARKS-1':(S+'sys-landmarks-1/SYS-LANDMARKS-1.md',S+'sys-landmarks-1/SYS-LANDMARKS-1_sheet.png'),
'SYS-FORTRESS-1':(S+'sys-fortress-1/SYS-FORTRESS-1.md',S+'sys-fortress-1/SYS-FORTRESS-1_sheet.png'),
'SYS-SMOKE-1':(S+'sys-smoke-1/SYS-SMOKE-1.md',S+'sys-smoke-1/SYS-SMOKE-1_rooms.png'),
'SYS-POSTS-1':(S+'sys-posts-1/SYS-POSTS-1.md',S+'sys-posts-1/SYS-POSTS-1_posts.png'),
'SYS-TOWER-1':(S+'sys-tower-1/SYS-TOWER-1.md',S+'sys-tower-1/SYS-TOWER-1_sheet.png'),
'SYS-WATER-1':(S+'sys-water-1/SYS-WATER-1.md',S+'sys-water-1/sys-water-1.png'),
'SYS-TUMBLE-1':(S+'sys-tumble-1/SYS-TUMBLE-1.md',S+'sys-tumble-1/SYS-TUMBLE-1_sheet.png'),
'SYS-FOOD-2':(S+'sys-food-2/SYS-FOOD-2.md',S+'sys-food-2/SYS-FOOD-2_sheet.png'),
'SYS-DEMAND-1':(S+'sys-demand-1/SYS-DEMAND-1.md',S+'sys-demand-1/SYS-DEMAND-1_sheet.png'),
'SYS-CARRY-1':(S+'sys-carry-1/SYS-CARRY-1.md',S+'sys-carry-1/SYS-CARRY-1_sheet.png'),
'SYS-CLIMB-1':(S+'sys-climb-1/SYS-CLIMB-1.md',S+'sys-climb-1/SYS-CLIMB-1_sheet.png'),
'SYS-CLOTHES-CRAFT-1':(S+'sys-clothes-craft-1/SYS-CLOTHES-CRAFT-1.md',S+'sys-clothes-craft-1/SYS-CLOTHES-CRAFT-1_sheet.png'),
'SYS-SMALL-FINDS-1':(S+'sys-small-finds-1/SYS-SMALL-FINDS-1.md',S+'sys-small-finds-1/SYS-SMALL-FINDS-1_sheet.png'),
'SYS-FINDS-2':(S+'sys-finds-2/SYS-FINDS-2.md',S+'sys-finds-2/SYS-FINDS-2_sheet.png'),
'SYS-WATCH-1':(S+'sys-watch-1/SYS-WATCH-1.md',S+'sys-watch-1/SYS-WATCH-1_sheet.png'),
'SYS-COST-1':(S+'sys-cost-1/SYS-COST-1.md',S+'sys-cost-1/SYS-COST-1_sheet.png'),
'VEHICLE-QUESTIONS-1':(S+'sys-vehicle-1/VEHICLE-QUESTIONS-1.md',S+'sys-vehicle-1/VEHICLE-QUESTIONS-1_sheet.png'),
'SYS-SHEET-PLAN-1':(S+'sys-sheet-plan-1/SYS-SHEET-PLAN-1.md',None),
'LD-DENSITY-1':('level/ld-density-1/README.md','level/ld-density-1/layers_maps.png'),
'FOUNDRY-RULES-1':('level/foundry-rules-1/README.md','level/foundry-rules-1/order_mended.png'),
'ROOF-1':(None,None),
}
A='art/art-compound-1/'; T='art/art-scout-1/'
# group: (letter, name, when, picture for the sheet, [ (question, pick + weak side, what changes for him, page, own picture or None) ])
G=[
('A','The three that hold up the most work','First',S+'sys-fortress-1/SYS-FORTRESS-1_sheet.png',[
 ('May the machines build with a foundation block now, and he can make it later?','Yes. Against it: he sees a block that he cannot make yet.','He meets fortresses on steep ground that do not stand on 34 m posts.','SYS-FORTRESS-1',None),
 ('Can a foundation block be broken?','No, not by the swarm. He may take his own away. Against it: he cannot bring a fortress down from below.','What stands on blocks is safe from biting.','SYS-FORTRESS-1',A+'fortress_from_below.jpg'),
 ('Does the one shared rail lie on the ground, or does it hang?','On the ground, with a toothed track where it is steep. Against it: a hanging line climbs cliffs, and you chose a hanging monorail on 24 December.','He drives a train on the machines\' own track, not a cabin above it.','SYS-DAUGHTER-2','level/foundry-rules-1/rail_map.png'),
 ('What makes a daughter fall?','Her boss falls. While he fights the boss in its hall, the raid sends no new machines. Then it goes on. Against it: it touches your rule that a raid never ends. Other ways: the raid keeps coming during the boss, or she falls without a boss.','He fights the boss and the machines that followed him in, not an endless wave as well.','SYS-DAUGHTER-1',None),
]),
('B','Running daughters: the raid and the boss','Second',S+'sys-daughter-1/SYS-DAUGHTER-1_picture.png',[
 ('Has only a running daughter a boss?','Yes. Then about 12 of the 24 have one. Against it: on 26 December every one of the 24 held a boss.','Half as many boss fights. A crippled one ends more quietly.','SYS-LANDMARKS-1',None),
 ('May her halls fail to hide him while she runs?','Yes. Against it: elsewhere 30 s behind rock ends a raid, as you approved.','He must get out of her walls to escape.','SYS-DAUGHTER-1',None),
 ('Does her raid stop when she falls?','No. He must still escape. But from then on her halls hide him. Against it: winning does not end the fight.','After the boss he hides inside, or he runs.','SYS-DAUGHTER-1',None),
 ('Does her raid start at level 4 of 5?','Yes, to start with. Against it: his ammo runs out in minutes.','It is the hardest start he knows until then.','SYS-DAUGHTER-1',S+'raid-tables-1/RAID-CURVE-2_picture.png'),
 ('If he stops her stations before he goes in, does the raid start lower?','Yes. It is read once, when he crosses the wall. What he stops later only closes the sides that machines come from. Against it: waiting outside for days becomes the cheap way, and it softens your rule that the big raid starts at once.','Cutting her rail or power first pays.','SYS-LANDMARKS-1',None),
 ('May a blind wall hide where he is for the first moments?','Yes. The raid still starts at once. Against it: a little softer than "right away".','If he blinds the wall first, the machines search before they run at him.','SYS-DAUGHTER-2',None),
 ('Is the boss in a closed room under the melt house, and is her heart unbreakable?','Yes to both. The heart goes out when the boss falls. Against it: every daughter has the same last room.','He always knows that the way leads down.','SYS-DAUGHTER-2',A+'eye_boss_room_seed12.jpg'),
]),
('C','Daughters: what is in them','Later',A+'layout_seed12.jpg',[
 ('Is this what each type makes?','Yes: The Cut legs, Still Lake plate, Great Step rounds, Lone Hill barrels, Closed Bowl frames, Wind Gap cable, White Table eyes, Long Spur cores. Against it: legs are a poor first prize.','Each type gives him a different part.','SYS-DAUGHTER-2',None),
 ('Do the frozen machines in her yard have no core?','Right, none. A few cores lie in the waking house. Against it: you liked the idea that these rows are the sleepers.','One yard does not give him dozens of cores.','SYS-DAUGHTER-2',None),
 ('Three openings in the wall?','Yes: main gate, rail gate, low flap. Against it: less of a fortress. The approved picture has one gate.','He chooses his way in.','SYS-DAUGHTER-2',None),
 ('No guns on her wall?','Right, none. Guns belong to the mother. Against it: the wall only sees him, it does not hurt.','He can walk up to her without being shot from the wall.','SYS-DAUGHTER-2',None),
 ('May he ride in on her train?','Yes. The raid starts at the wall all the same. Against it: he skips the wall.','A second way in, by surprise.','SYS-DAUGHTER-2',A+'eye_loading_seed12.jpg'),
 ('Can he run her stations himself one day?','Yes, but later. Against it: at first an outpost is only walls and a rail station.','A taken daughter stays cold in the first version.','SYS-DAUGHTER-2',None),
 ('May a sleeper stand inside a dead daughter?','Yes, one at most. Against it: machines in a running yard have no core, and this one has.','Some dead daughters hold a siege.','SYS-LANDMARKS-1',A+'eye_dead.jpg'),
]),
('D','What stays won, and his nights at home','Second',S+'raid-tables-1/THE-DEAD-1_picture.png',[
 ('Does a taken daughter stay taken?','Yes, for the whole game. Against it: that land gets quiet.','What he wins, he keeps.','THE-DEAD-1',None),
 ('Does a nest that he empties stay empty?','Yes. Another one starts elsewhere. Against it: with time there are fewer near home.','The same for scavenger nests.','SYS-LANDMARKS-1',None),
 ('Do machines leave his outposts alone while he is away?','Yes. Against it: an outpost never needs him.','He is never called back to defend one.','SYS-DAUGHTER-1',None),
 ('May about 3 machines walk to where he sleeps, about once a night, whatever he did by day?','Yes, and only when he is there. Against it: you said that camping at home never raises attention. This raises none, but it still brings machines.','Home is never quite safe at night. If no, a taken daughter brings him no quieter nights at home.','SYS-DAUGHTER-1',None),
]),
('E','The dead and their loot','Second',S+'raid-tables-1/THE-DEAD-1_picture.png',[
 ('May scavengers carry loot off by day?','Yes. Against it: you said that loot lies until night, and the same day that scavenger robots could try to loot too. With my numbers they take 52 of 84 bodies by dark if he lets them.','He must loot soon, or fight them for it.','THE-DEAD-1',None),
 ('Is loot safe for at least 5 minutes, also at dusk?','Yes. Against it: after a late fight the hauler misses bodies that night.','He always has time to pick up the best.','SYS-DAUGHTER-1',None),
 ('May scavengers take things he dropped outside his home?','Yes. He gets them back when he kills them. Against it: he can lose a load he only put down.','He does not leave good things lying about.','SYS-DAUGHTER-1',None),
 ('Can he not fight the night hauler?','Right, not in tier 1. Against it: he can only watch it take his loot.','He hides and lets it pass.','THE-DEAD-1',None),
 ('Do the hauler and the machines\' own scavengers live in running daughters, and go home before dawn?','Yes. Against it: 1.5 km or more from every running daughter, no hauler comes.','He can follow them to find her.','SYS-DAUGHTER-2',None),
 ('Does the loot of a small night fight, under 20 bodies, lie on?','Yes. Against it: more bodies lie about.','A small win is never taken from him at night.','CRAFT-1',S+'raid-tables-1/THE-DEAD-1_picture.png'),
]),
('F','What brings a raid','Second',S+'raid-tables-1/ATTENTION-1_picture.png',[
 ('Can a scout that finds his home fire still bring a raid?','No. Two of your rules clash. On 24 December: a scout may. On 25 December: camping at home never raises attention. I follow the newer one. Against it: home gets safer.','Raids start only from what he does outside.','ATTENTION-1',None),
 ('Must he get 100 m away from a thawing core before hiding ends the raid?','Yes, while its fire burns. Against it: it changes your 30 and 60 seconds near a core.','He cannot pause a siege from behind the next wall.','ATTENTION-1',None),
 ('Is shooting free while a raid runs?','Yes. Against it: "a lot of shooting" is on your own list of what raises attention. This narrows it to shooting while no raid runs.','He is never punished for defending himself.','ATTENTION-1',None),
 ('Does exploring only make the light come looking, and bring no machines before it finds him?','Yes. Against it: he can cross open land unpunished if he dodges the light.','He always gets one chance to hide.','ATTENTION-1',None),
 ('Does each new lock of the Watcher\'s light add 10 to the wanted number?','Yes, to try. Against it: one mistake while he hides costs him 5 to 10 s more.','He cannot sprint and rest in the open until he is free.','SYS-WATCH-1',None),
 ('May a level 1 raid be escaped in 10 seconds?','Yes. Against it: the first raids can feel too small.','A small raid, a short escape.','RAID-CURVE-2',None),
]),
('G','How many places, and what the other ones give','Second','level/ld-density-1/layers_maps.png',[
 ('Are 12 running, 6 crippled and 6 dead daughters right to start with?','Yes. These are the Lead\'s numbers. Against it: nobody has played them.','Half of the daughters are full fights.','LD-DENSITY-1','systems/sys-landmarks-1/SYS-LANDMARKS-1_sheet.png'),
 ('Are 10 natural landmarks, 8 scavenger nests and 6 rebel bases right to start with?','Yes. Also the Lead\'s numbers. Against it: on 12 lands only 8 or 9 natural ones find a good place.','There is something to find between the daughters.','LD-DENSITY-1',None),
 ('36 old wrecks, or 12?','36. This is the Level Designer\'s pick, and I follow it. Against it: the longest climbs stay just as empty.','The longest empty stretch of a middle walk is 10 minutes, not 14, on a clear day.','LD-DENSITY-1','level/ld-density-1/walk_before_after.png'),
 ('You decided that he meets bosses in order of distance. How strict is that: must both daughter types of a tier be nearer than any type of the next tier?','Yes, strict. It is built so on the study lands. Still Lake now lies 2.0 km from home, not 2.9, and comes before tier 2 on all 49. Against it: 147 daughters of 1,176 stand on weaker ground, not 123. The softer way: only the first type of a tier must come before the next tier.','He never meets a harder boss first because it is nearer.','FOUNDRY-RULES-1',None),
 ('Does only cast steel give metal, and concrete stones?','Yes, 1 metal for 10 seconds with the pickaxe. Against it: a huge wall that gives only stones may look odd.','He picks what to take apart.','SYS-LANDMARKS-1',None),
 ('Do raid machines and nest machines fight each other?','Yes, but later. It costs the most code. Against it: until then they walk past each other.','One day he can lead a raid into a nest.','SYS-LANDMARKS-1',None),
 ('Does he learn a recipe by carrying a mould home to the bench?','Yes. It needs no words. Against it: it weighs 100, all the way.','A dead daughter is worth a trip.','SYS-LANDMARKS-1',A+'state_dead.jpg'),
 ('Are his binoculars found in a rebel base?','Yes. Against it: he may find the first base late.','A reason to visit the first one.','SYS-LANDMARKS-1',None),
]),
('H','The scout tower','Second',T+'6_lamp_on_arm.jpg',[
 ('Is its light orange, or white?','Orange, so that white always means the Watcher. Against it: you liked white best for a spotlight. You also said that a coloured light looks off there, and that you would not understand what it means.','He knows by the colour who is looking.','SYS-TOWER-1',T+'6_lamp_on_arm.jpg'),
 ('Does he go up by an open stair, or only with climbing gear?','The stair. Against it: gear would make the tower a prize for later.','He can go up from the first day.','SYS-TOWER-1',T+'5_kit_sheet_v02.jpg'),
 ('May he bring it down by cutting its foot?','Yes. Against it: then he needs to go up only for the map piece.','A second way to deal with it.','SYS-TOWER-1',None),
 ('Does a tower that he took stay his?','A lone one yes. One on a running daughter only until dawn. Against it: lone ones are never a danger again.','He clears the wild for good, but not her walls.','SYS-TOWER-1',None),
 ('May a tower start a raid by itself?','No. It sends a patrol and adds up to 20 attention. Against it: a careless player pays little. And an open camp in its sight raises attention too, while you said that camping never does.','Being seen is a warning, not a disaster.','SYS-TOWER-1',None),
 ('Up to 10 lone towers and 8 on daughters?','Yes. Against it: counted on the study lands only.','He meets about one on each walk to a running daughter.','SYS-TOWER-1',T+'2_lone_in_fog.jpg'),
]),
('I','Posts and roofs','Second',S+'sys-posts-1/SYS-POSTS-1_posts.png',[
 ('Is a post driven in by itself when he places it?','Yes, with heavy blows that he sees and hears. Against it: no digging work.','Building stays quick.','SYS-POSTS-1',None),
 ('What does a post hold that is not in the ground?','On rock it holds fully if it has a stone foot. Without one it holds only 1 piece out. Against it: today it holds 3 pieces on any ground, as you decided on 20 December. The strict way: it holds nothing.','He needs stones to build high on rock.','SYS-POSTS-1',None),
 ('May a lone post over 4 m get weaker?','Yes, only weaker, never refused. Against it: it narrows your rule of 20 December.','On a steep slope he ties posts or builds steps.','SYS-POSTS-1',None),
 ('May the swarm go under a raised floor and bite the posts?','Yes, to try. Against it: a house on a slope is weaker than one on flat ground.','He must guard what is below his floor.','SYS-POSTS-1',None),
 ('May the wind still blow snow in under a roof from the side?','Yes. This is Coder 2\'s stand-in, and I follow it. Against it: how much snow lands in the wreck is not measured.','A roof alone is not a house. Walls still matter.','ROOF-1',S+'sys-smoke-1/SYS-SMOKE-1_rooms.png'),
 ('Do bare sticks count as a roof, with gaps up to 35 cm closed?','Yes. Also Coder 2\'s stand-in. Against it: snow does not fall through a gap that he can see.','A lean-to of sticks keeps the snow off.','ROOF-1',S+'sys-cost-1/SYS-COST-1_sheet.png'),
]),
('J','Smoke indoors','Later',S+'sys-smoke-1/SYS-SMOKE-1_rooms.png',[
 ('Is smoke a layer under the roof, not rolling balls as in Valheim?','Yes, a layer. Against it: you said "just like valheim".','The same for him: smoke fills from the top, and he needs a hole.','SYS-SMOKE-1',None),
 ('May smoke hurt him?','Yes, slowly, after 10 s of coughing. Against it: a first hut can hurt him.','He leaves the room or opens it.','SYS-SMOKE-1',None),
 ('Does a fire without air sink to embers?','Yes, but it never dies. Against it: a closed hut can get cold at night.','He finds embers, not a dead fire.','SYS-SMOKE-1',None),
 ('Is a door piece made together with smoke?','Yes. Against it: one more piece to build first.','He can shut the room and still let smoke out above.','SYS-SMOKE-1',None),
 ('Does a shut room also hold the fire\'s warmth?','Yes, as a second step. Against it: more to balance.','A real house gets warmer than a lean-to.','SYS-SMOKE-1',None),
 ('Two logs in the wreck\'s back room can get smoky. Leave it so?','Yes. Thin wood stays clean. Against it: smoke may surprise him on the first night.','A gentle first lesson.','SYS-SMOKE-1',None),
 ('Do the machines\' houses follow the same rule?','Later, not in the first version. Against it: two rules for a while.','Nothing at first.','SYS-SMOKE-1',None),
]),
('K','Crafting prices and chests','Second',S+'craft-1/CRAFT-1_sheet.png',[
 ('Are these six prices right to start with?','Yes. Bench: 4 thin dead wood. Chest: 10 sticks, 24 places, no weight limit. Sledge: 4 logs and 6 reeds. Crashed plane: 8 metal. Charger: 1 shell plate. Against it: your rule of 18 December is "bench costs sticks", and thin dead wood is not sticks. The game takes thin dead wood today. None of the six is played.','He can make a bench at once and a chest right after it.','CRAFT-1',None),
 ('Does a chest behind a wall count for the bench?','Yes, within 5 m. Against it: it looks a little like magic.','He may put chests in another room.','CRAFT-1',S+'craft-1/CRAFT-1_chest.png'),
 ('May building take from chests too?','Yes, within 5 m of the piece he sets. Against it: he may use up what he saved.','He does not carry wood from the chest to the wall.','CRAFT-1',S+'craft-1/CRAFT-1_chest.png'),
 ('When raiders break a chest, does it spill?','Yes, nothing is lost. Against it: a raid on his home costs less.','He picks it all up again.','CRAFT-1',S+'craft-1/CRAFT-1_chest.png'),
 ('In co-op, does every chest belong to everyone?','Yes. Against it: a friend can use up his metal.','One shared store.','CRAFT-1',S+'craft-1/CRAFT-1_chest.png'),
]),
('L','Gear in tier 1','Second',S+'sys-gear-1/SYS-GEAR-1_sheet.png',[
 ('May a core become a warm lining that needs no fuel, one piece for each siege?','Yes. Against it: it bends your rule that heat gear needs cores from far enemies. In tier 1 a near core would do.','Every siege makes him warmer the same evening.','SYS-GEAR-1',None),
 ('How many sieges for the cheapest full set?','4. Against it: more means more of the main loop, but also more repeats.','About four sieges before he is ready for the boss.','SYS-GEAR-1',S+'sys-gear-1/SYS-GEAR-1_tab.png'),
 ('How high does tier 1 gear carry him?','Short day trips up to 175 m when it is calm, 140 m when it is windy. Against it: he sees tier 2 early.','He sees what comes next, but cannot live there.','SYS-GEAR-1',None),
 ('Do rifle slots need an aircraft gun part from high wrecks?','Yes. Against it: he needs warm gear before better guns.','Going up makes his rifle better.','SYS-GEAR-1',S+'sys-gear-1/SYS-GEAR-1_tab.png'),
 ('May he fight the boss without the full gear?','Yes, but it is very hard. Against it: a lucky player skips the gear.','No locked door.','SYS-GEAR-1',None),
]),
('M','Water','Later',S+'sys-water-1/sys-water-1.png',[
 ('Does a core float?','Yes, low and glowing. The current takes it. Against it: a heavy core that floats looks wrong.','He can chase it along the bank.','SYS-WATER-1',None),
 ('Is he fully wet from the first step, or from the knee?','From the knee. Against it: you said "fully wet at once". I am not sure that you meant one boot.','A shallow stream is not as cold as a swim.','SYS-WATER-1',None),
 ('May he shoot while he wades?','Yes, up to the chest. Against it: a river protects him less if he cannot shoot.','Only swimming takes his gun away.','SYS-WATER-1',None),
 ('Does a pack over its limit make swimming cost double?','Yes, as in climbing. Against it: a loaded man may drown before he understands why.','He drops things before he swims.','SYS-WATER-1',None),
 ('Do the big rivers get stretches deep enough to sweep him away?','Yes, shown by dark smooth water. Against it: today most rivers are too shallow, so the land must change.','Some crossings are a real risk.','SYS-WATER-1',None),
 ('Do metal, stone and guns sink?','Yes. A river rolls them slowly along. In a deep lake they are lost. Against it: one slip can cost his rifle.','He thinks twice before deep water.','SYS-WATER-1',None),
 ('Do raid machines wait on the shore when he swims?','Yes. They follow along the bank. Against it: water is a short way out of a raid.','The cold gives him 40 to 100 s to find another bank.','SYS-WATER-1',None),
]),
('N','The tumble','Second',S+'sys-tumble-1/SYS-TUMBLE-1_sheet.png',[
 ('How much does a tumble down a slope hurt?','The same as a fall: 6 m takes half his health, 11 m kills. Against it: on a gentle slope that may feel too hard. The other way: 6 m takes 25 to 35. This also counts when he pushes himself off a slope and tumbles.','Today a tumble costs him nothing.','SYS-TUMBLE-1',None),
]),
('O','After he has played or driven','Not now',S+'sys-vehicle-1/VEHICLE-QUESTIONS-1_sheet.png',[
 ('May he refill an injector at the bench with fluid from a dead breaker?','Yes. Against it: he runs out less often.','A won raid pays back one injector.','SYS-FOOD-2',None),
 ('20 s to heat a meal, 3 s to eat it?','Yes, to try. The tin heats by itself. Against it: it may feel like waiting.','He works while it heats, and cannot eat in a fight.','SYS-FOOD-2',None),
 ('Are frozen berries the first food that comes back?','Yes, from day two. Against it: tins matter less.','He never runs out completely.','SYS-FOOD-2',None),
 ('Is oil the fuel after coal?','Yes. Against it: he meets oil as a weapon first.','One thing, two uses.','SYS-DEMAND-1',None),
 ('Does coal fall short far away, and not at home?','Yes. Against it: home gets easy.','The need pushes him outward.','SYS-DEMAND-1',None),
 ('Does the first turret wait until he can mine coal?','Yes. Against it: he defends by hand for longer.','His first turret works well.','SYS-DEMAND-1',None),
 ('Is a crate the next thing to haul with?','Yes. Against it: one more thing to build.','The sledge can bring coal home.','SYS-CARRY-1',None),
 ('Do machines that cannot reach him leave?','Yes. Against it: you liked fighting from high ground.','A cliff top wins time, not the fight.','SYS-CLIMB-1',None),
 ('Is the pilot\'s suit torn, so that he must mend it?','Yes. Against it: it changes the first trip up that you approved. That was two days, and this makes it three.','He made his own way up.','SYS-CLOTHES-CRAFT-1',None),
 ('May a rock or a pond hold nothing?','Yes. Against it: he may look in vain.','Bags and crates always hold something.','SYS-SMALL-FINDS-1',None),
 ('Do stairs cost 3 sticks, as in the game now?','Yes. Against it: dearer than a floor.','Nothing changes.','SYS-COST-1',None),
 ('Does a cold engine need time to start?','Yes, 25 s cold and 5 s warm. Against it: it may be only waiting.','He starts it before the raid comes.','VEHICLE-QUESTIONS-1',None),
 ('Two seats on the sled, four in the crawler?','Yes. Against it: the second seat may have nothing to do.','Friends ride along.','VEHICLE-QUESTIONS-1',None),
 ('Does each module take something from him?','Yes. Rack, plating and gun mount weigh. Heater and light make him easier to notice. Against it: he may only read it, not feel it.','No module is free.','VEHICLE-QUESTIONS-1',None),
 ('1 to 4 free places on a vehicle, by rarity?','Yes. Against it: everything may fit.','He must choose.','VEHICLE-QUESTIONS-1',None),
 ('Is there a truck on wheels?','Not yet. Against it: it is the fastest on packed snow.','Sledge, sled, crawler and the rail are enough at first.','VEHICLE-QUESTIONS-1',None),
 ('Does a skill level limit which vehicle he may drive?','No. Against it: guns have such a limit, by your own rule.','A new player can drive a friend\'s crawler.','VEHICLE-QUESTIONS-1',None),
 ('Do turrets start with my numbers?','Yes: sight 14 m, 3 magazines, a log lasts 2 min 30 s, coal 10 min. Against it: none is played.','On logs a turret works at half speed.','VEHICLE-QUESTIONS-1',None),
 ('Do small machines on tier 1 keep health 20, not 40?','Yes. It is the raid he played and liked. Against it: your table of 19 December starts at 40.','Nothing changes.','SYS-SHEET-PLAN-1',S+'sys-brute-1/SYS-BRUTE-1_sheet.png'),
 ('Does the bundle in the small wreck hold four thick logs, not eight thin pieces?','Yes. Against it: it changes the eight thin pieces that you approved.','He feeds the fire once in the night and can sleep. With thin pieces he feeds it about every 75 seconds.','SYS-FINDS-2',None),
 ('Should a 25 m climb by hand cost 25 of his 100 stamina, not 13?','Yes. Against it: it makes every steep hill dearer, not only cliffs. The Lead holds this one.','Tired, he must rest on the way.','SYS-CLIMB-1',None),
 ('Does a running factory at home raise attention?','Leave it open until there is a factory. Against it: a rule is missing until then.','Nothing yet.','ATTENTION-1',None),
]),
]
bad=[]
def chk(p):
    if p and not os.path.exists(os.path.join(R,p)): bad.append(p)
for p,q in PAGE.values(): chk(p); chk(q)
def lk(p,t): return '[%s](../../%s)'%(t,p)
n=0; rows={}; out=[]; seen_no_pic=[]
for L,name,when,gp,items in G:
    chk(gp)
    b='## %s. %s\n\n*Ask: %s. %d question%s.* Say "yes to %s" to take all my picks.\n\n'%(L,name,when.lower(),len(items),'' if len(items)==1 else 's',L)
    b+='![%s](../../%s)\n\n'%(name,gp)
    b+='| No. | Question | My pick | What changes for him | Picture | Page |\n|---|---|---|---|---|---|\n'
    for i,(q,p,c,pg,pic) in enumerate(items,1):
        n+=1; chk(pic)
        page,dp=PAGE[pg]; pic=pic or dp
        if not pic: seen_no_pic.append(q)
        pl=lk(page,pg) if page else '%s, only on branch `survival/roof-1`'%pg
        b+='| %s%d | **%s** | %s | %s | %s | %s |\n'%(L,i,q,p,c,lk(pic,'see') if pic else 'none',pl)
    out.append(b)
body=open(os.path.join(H,'text.md'),encoding='utf8').read()
cnt=lambda w:sum(len(g[4]) for g in G if g[2]==w)
tab='| Group | Questions | Ask |\n|---|---|---|\n'+''.join('| **%s.** %s | %d | %s |\n'%(g[0],g[1],len(g[4]),g[2]) for g in G)
body=body.replace('{N}',str(n)).replace('{NOW}',str(n-cnt('Not now'))).replace('{LATER}',str(cnt('Not now'))).replace('{G}',str(len(G))).replace('{TAB}',tab).replace('{ITEMS}','\n'.join(out))
for w in ('First','Second','Later'): body=body.replace('{%s}'%w,str(cnt(w)))
open(os.path.join(H,'SYS-CARDS-1.md'),'w',encoding='utf8',newline='\n').write(body)
# sheet
col={'First':'#ff9a3c','Second':'#e8e2d6','Later':'#9fb0bd','Not now':'#6f7d88'}
cards=''
for L,name,when,gp,items in G:
    cards+='<div class=c style="border-color:%s"><div class=i style="background-image:url(\'../../%s\')"></div><h2 style="color:%s"><b>%s</b> %s</h2><p>%d question%s<span>Ask: %s</span></p></div>'%(col[when],gp,col[when],L,html.escape(name),len(items),'' if len(items)==1 else 's',when.lower())
open(os.path.join(H,'cards.html'),'w',encoding='utf8').write('''<meta charset=utf8><style>body{margin:0;background:#12161a;color:#e8e2d6;font-family:Segoe UI,Arial;width:1800px;padding:36px;box-sizing:border-box}h1{font-size:44px;margin:0 0 6px}.s{font-size:24px;color:#b9c4cc;margin:0 0 26px}.g{display:grid;grid-template-columns:repeat(5,1fr);gap:20px}.c{background:#1b2127;border:3px solid;border-radius:8px;overflow:hidden}.i{height:190px;background-size:cover;background-position:top center;background-color:#000}h2{font-size:25px;font-weight:600;margin:14px 16px 4px;min-height:68px;line-height:1.25}h2 b{font-size:34px;margin-right:6px}p{margin:0 16px 16px;font-size:21px;display:flex;justify-content:space-between}span{color:#b9c4cc}</style><h1>%d questions in %d groups</h1><p class=s style="display:block;margin-left:0">Orange first: it holds up the most work. Say "yes to B" to take all picks of a group. Group O waits until he has played.</p><div class=g>%s</div>'''%(n,len(G),cards))
print('questions',n,{w:cnt(w) for w in col},'missing',bad,'no picture',seen_no_pic)
sys.exit(bool(bad or seen_no_pic))
