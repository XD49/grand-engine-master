# SYS-ENV-1: ice, water, oil, falling stone

Systems, 12-23. **Approved by the director, 12-23: the ice and water plan, and the five answers in section 8.** The blue flame (section 6a) is a new proposal. The *start* numbers are still to be tuned in play. The new rules here are not built. The phone sheet is `SYS-ENV-1_sheet.png`. The sums are in `sums.py`.

- The order is already decided (12-23): ice and water first, falling stone next, oil last. This page follows it.
- The environment is the realistic half, so these rules lean on how the real thing behaves.
- **One clock on all three pages:** a day is 30 real minutes, 20 of light and 10 of night (Lead, 12-23). Times here are real minutes.
- Numbers marked *start* are mine. They are first values for the playground.
- "In code" is what I read on Coder 3's branch. I read it; I did not run it.

## 1. Cons first

- **All four are hazards by nature.** Without a use for him, they are four more ways to be punished. Each section below names the use first.
- **Falling through ice is the easiest one to make unfair.** Snow hides the ice. The warning must come from sound and cracks, every time.
- **Water is already very harsh.** On a mild day, a man who drops into 0.9 m of water has 89 seconds before his warmth is gone (124 with the coat). That can happen at a river mouth or in an opened hole, not in the thick middle of a pond. It is air only; wind makes it shorter.
- **A fire on ice destroys its own floor.** It must show that long before it goes out (section 4, rule 5).
- **Falling stone is the dearest.** Nothing like it exists in the game.
- **Oil failed once** (12-12: it dripped and did not join the fire). It must pour as one pool before anything else about it is worth testing.
- **None of the four is a main fight.** Shooting stays the fight. On 12-19 the director turned down weight and snow as the main siege fight: "I don't think weight and snow is fun." Falling stone is on the director's list of 12-23 as part of the world. These help him win it or lose it.
- **Two things they all need do not exist yet:** machines do not react to water, and I found no rule that hurts a swarm machine by fire.

## 2. One table that joins them

No rule asks what a thing is. It only asks what reaches it.

| | Gives off | Reacts to |
|---|---|---|
| **Ice** | A slippery road. Creaks and cracks | Weight: cracks, then breaks. Heat: thins. A blast: breaks. Cold: grows back |
| **Water** | Wet. A push, where it flows | Cold: freezes over. Fire beside it: dries what it wetted |
| **Falling stone** | A hard hit. Noise. A shake that can start more stones | A blast, a heavy body, a charge: starts. Slope: keeps it going. Deep snow: slows it |
| **Oil** | Nothing until lit. Then strong heat and light | Flame or spark: burns. Slope: runs down. Snow: soaks it up. Water: carries it |
| **Fire** (exists) | Heat, light | Wet: weaker. Wind: blows out a small one, feeds a big one (below). Oil: flares |
| **Machines** (exist) | Weight, noise | Heat: come to it. *Decided:* water kills the small ones. *Proposed:* heat over 1,200° hurts them. A blown coal fire reaches that, a wood fire never does (section 6a) |
| **Him** (exists) | Weight, more with a full pack | Wet, cold, hits |

**Wind and fire, by size.** This is the approved fire brief, with the numbers in the code today. I add nothing.

| Fire | What wind does |
|---|---|
| **Small, under 15 kW** (a fresh or dying fire) | Takes its heat. It starts at 5 m/s of wind at the fire and is full at 10. A wall, a pit or the hull stops it |
| **About 15 kW** (a steady camp fire) | Neither helps nor harms |
| **Big, over 15 kW** | Makes it hotter, and it eats its wood faster. Full from 30 kW, in 8 m/s of wind |
| **Embers** | Glow and burn up faster |
| **Really big, flames twice his height** | Throws embers downwind and can light trees (agreed, built later) |

Wind also pushes the spread downwind at every size.

**What the table gives for free:**
- A fire on the ice draws machines onto it and thins it under them.
- A blast on a slope starts stones. The stones land on the ice and break it.
- A crawler on a scree slope can start the fall that buries it.

## 3. Ice

**Cons**
- **Today's ice is too strong for the decided rule.** A pond edge is 7.5 cm thick, which holds him with a full pack. He would never break it by walking.
- **Pond edges are shallow.** Breaking there only wets his feet. The real danger is where a river enters or leaves a pond.
- **A real fire hardly melts thick ice.** 10 cm under a camp fire would take about 8 hours. The game must speed this up.

**Decided:** thick in the middle, thin near shore and moving water. Thin ice cracks and warns, then breaks under load. Any body counts: him, his pack, a log, a machine. Axe and shovel break it. A hole freezes over slowly.

**In code:** ice thickness every half metre, frozen ponds, half-frozen rivers, slippery walking, and ice changes kept in the save. **Missing:** I found nothing that cracks, breaks under weight, melts or refreezes.

**The real thing, plainly**
- Water freezes from the top, so ice is a lid with water under it.
- It thickens fast at first, then slower, because the ice itself keeps the cold out.
- Snow on top is a blanket: ice under snow is thinner and weaker.
- Moving water keeps ice thin. The outside of a river bend and a river mouth are the worst places.
- New clear ice needs about 10 cm for a man on foot, 13-18 cm for a snowmobile and 23-25 cm for a small car (safety advice, with a margin).
- Strength grows with thickness times itself: twice as thick holds four times as much.
- Lakes boom and crack in the cold even when they are safe. In the game a crack must always mean danger, or he cannot trust it.

**The rules**
1. **Ice holds a weight.** Kilos = 3.5 x thickness x thickness, in cm.
2. **Everything on one patch adds up** (2 m across, *start*). Landing from a jump counts double.
3. **It creaks only when the load is close to the limit,** then breaks (*start*).
   - **Under 90% of what it holds: silent.** Ice that will hold says nothing.
   - **From 90% to 100%: it creaks,** and thin lines show at the feet. It means "nothing more here": no jump, no second body.
   - **Over 100%: a loud crack and white lines run out.** It holds 1.2 s more, then goes. He can step back.
   - **Lakes also boom in the cold when they are safe.** We leave that sound out.
4. **Fire and hot things thin it.** A camp fire opens river ice in about 15 minutes of play, a big fire in 5 (*start*). It warns first (section 4, rule 5). A fire on a base of stones or green logs does not thin the ice.
5. **A blast, an axe or a shovel breaks it at once.**
6. **A hole freezes over in one night** to 5 cm: enough for him with an empty pack only. It is full again after three nights (*start*).

| Ice | Holds | | Who | Weight for ice | Needs |
|---|---|---|---|---|---|
| Night-old skin, 5 cm | 88 kg | | Small machine | 60 | 4.1 cm |
| Pond edge, 6 cm (today 7.5) | 126 kg | | Him, empty | 80 | 4.8 cm |
| River, 15 cm | 788 kg | | Motor sled, loaded | 120 | 5.9 cm |
| Pond middle, 30 cm | 3,150 kg | | Him, full pack | 180 | 7.2 cm |
| | | | Breaker | 2,000 | 24 cm |
| | | | Crawler | 4,000 | 34 cm |

- **Pack weight is a game number, not kilos.** A full 500 counts as 100 kg here, so a full pack never makes a river impossible.
- **The sled counts light** because its skis are wide. That keeps "the sled crosses, the crawler breaks through" from SYS-VEHICLE-1.
- **The one number to change today:** pond edge from 7.5 to 6 cm. Then the pack decides whether he gets across.

**What he hears at a 6 cm pond edge**

| | Share of the limit | |
|---|---|---|
| Empty pack | 63% | Silent |
| Pack up to 165 of 500 | Under 90% | Silent |
| Pack 170 to 230 | 90 to 100% | Creaks, and holds |
| Pack over 230. The first day's pack in SYS-CARRY-1 is 315, or 370 with one wreck | Over 100% | Cracks, then breaks. So a normally loaded man always breaks a pond edge, and gets wet feet |
| Motor sled, loaded | 95% | Creaks, and holds. It crosses the edge with nothing to spare |
| Empty pack, landing a jump | 127% | Breaks. So: never jump at an edge |
| Empty pack on night-old ice, 5 cm | 91% | Creaks, and holds |

- **River ice under a swarm:** silent up to 11 bodies on one patch, creaks at 12 and 13, breaks at 14. So the sound also tells him the trap is nearly full.

**What it is for**
- **Exploring:** a frozen river is a flat road with no trees. With a full pack he walks around the thin places or makes two trips.
- **Climbing:** bare hands and boots still refuse ice. A frozen waterfall waits for a later tool.
- **Fights:** 14 small machines bunched on one patch break river ice. A breaker breaks it alone. He stands on the far bank and lets them come.
- **Vehicles:** the river is the sled's fast road. For the crawler it is no road: it breaks through and must wade out slowly.

**Cost: medium.** No new physics: it is a sum per patch. Break and hole change the ice numbers the game already saves. New: the crack picture and sound, telling machines the way is gone, and growing ice back by the hours he was away. Co-op: the host decides every break.

**First version to try:** one pond with three thicknesses and one camp fire. He walks it empty, then with a full pack, then leads 20 machines over it. Section 7a gives the full size.

## 4. Water

**Cons**
- **Being wet is a wait, not a choice,** if a fire is far away. In the open he needs 8 minutes to dry from a pond.
- **Nothing is deep.** River 0.6 m, ponds 0.9 m. So he cannot drown or swim, and water is only cold.
- **A current that pushes him can feel like lost control.** It must be weak where he can choose to wade.

**Decided:** wading or falling in makes him wet, and wet makes the cold much stronger. Fire dries him. The same rule holds for every body. Rivers are partly open. The river family was agreed on 12-16: smooth slow water, rapids, jump, current, waterfall.

**In code:** wet from dry to soaked by depth, a stronger felt cold (15 degrees when soaked), drying by heat, slower wading. Wet wood will not catch. Machines treat open water as a wall. **Missing:** a current, and anything that happens to a wet machine.

**The real thing, plainly**
- Water takes heat from a body many times faster than air does.
- Wet clothes stop keeping him warm, and wind makes it worse.
- The first minute in icy water is a shock: gasping, no control of breath.
- After about ten minutes hands and legs stop working. Freezing to death comes later, around an hour.
- So real people die from losing their hands, not from the cold number. The game squeezes all of this into two minutes.
- Fast water stays open in frost. Slow water freezes.

**The rules**
1. **Wet makes it colder** (exists). Keep it.
2. **Fire dries him fast** (exists). Beside a fire that gives +10 degrees he is dry in 45 s; at +20 in 24 s.
3. **Water stops a small machine.** It lives on heat, and water takes the heat. It goes dark and freezes in. A breaker only slows.
4. **Flowing water pushes what is in it,** by speed and depth. It carries logs away downstream. It slides him only in rapids.
5. **Water puts fire out and wets wood.** A fire built straight on ice can drown in its own meltwater. That is in the approved fire brief. It must be seen coming, in this order (*start*):

| Ice left under it | What he sees and hears | On river ice, camp fire | Big fire |
|---|---|---|---|
| Two thirds | A dark pool of meltwater spreads round the wood | After 5 min | After 1 min 40 s |
| One third | It hisses, white steam rises, the flame is lower | After 10 min | After 3 min 20 s |
| None | The wood drops in and the fire is out | After 15 min | After 5 min |

   - From the hiss he still has 5 minutes, or 1 min 40 s at a big fire. He can drag the burning wood to the bank.
   - Wet wood is not lost. It dries and burns again.
   - **It never happens on land, on a base, or suddenly.** If the play shows he misses the warning, drop the rule.

**Seconds until his warmth is gone** (full bar, air only, no wind)

| Where he fell in | Day | Day, coat | Night | Night, coat |
|---|---|---|---|---|
| River, 0.6 m | 137 | 240 | 101 | 148 |
| Opened hole in a pond, or a river mouth, 0.9 m | 89 | 124 | 73 | 94 |

**What it is for**
- **Exploring:** a river is a line he must read: ice, stones, a log across, or wet legs and a fire on the far side.
- **Hauling:** logs thrown in upstream arrive downstream. That is the use that makes a river worth living by.
- **Fights:** open water already stops the swarm. Breaking the ice turns a frozen river back into a moat, for one night.
- **Vehicles:** the sled stops in open water. The crawler wades 0.6 m slowly. It is never lost.

**Cost: small for 1-3, medium for 4.** Floating logs need new movement code, because wood today only knows slopes and snow. A log in the river must be saved where it stops. Co-op: the host moves the logs.

**First version to try:** the same pond, plus 30 m of open river. He falls in with a fire 40 m away. It is one playground with the ice (section 7a).

## 5. Falling stone

**Cons**
- **A stone he did not see coming is just an unfair death.** Fairness is the hard part, as with the avalanche idea.
- **It can block the only way for good.** The map must never put a loose slope over a path with no other way round.
- **Real big stones are huge.** The 2.4 m boulder in the game would weigh about 19 tons. Nothing he builds could stop it.
- **Many stones moving at once has no measured cost.** I found no result from the physics test.

**Decided:** nothing. Liked: lone boulders, stone as a real object in the world, moving things on the terrain.

**In code:** boulders that stand still, trunks that slide downhill on their own, floors that fall, fall damage. **Missing:** anything that rolls or drops as stone.

**The real thing, plainly**
- Water in a crack freezes, swells and pushes the stone out a little each time. A thaw or a shake lets it go.
- Below a cliff the fallen stones pile up into a slope of loose rock, called scree. A scree slope is always near the angle where it slides.
- On very steep rock (over about 70 degrees) a stone falls free. Below that it bounces. Under about 45 degrees it rolls.
- The biggest stones run the farthest, out past the pile onto flat ground.
- A stone usually runs until the ground flattens or snow swallows it.

**The rules**
1. **Loose stone sits in places he can read:** stacked blocks on a ledge or a scree slope over 35 degrees, with old stones lying below. The stones below show how far they run.
2. **A push starts it:** a blast within 8 m, a breaker's charge, a crawler, or a stone hitting it (*start*). His own feet start small stones only.
3. **It warns:** dust, small stones and a crack for one second. Then the fall.
4. **It hits by weight and speed.** Small: he stumbles, 15 health. Large: he goes down, 60 health (*start*). It kills small machines, stuns and opens a breaker, and breaks wood walls.
5. **It stops and stays.** The stones lie there from then on as things he can climb, hide behind or mine.

**How a fall runs** (slope of 40 degrees, 20 m high)

| Ground | Time to the bottom | Speed there | Runs on over the flat |
|---|---|---|---|
| Bare | 4.3 s | 14 m/s | 26 m |
| Deep snow | 5.9 s | 11 m/s | 10 m |

So with the warning he has about five seconds. That is enough to run sideways, and it is enough to aim it at others.

**What it is for**
- **Climbing:** a fall fills a gap at a cliff foot and makes steps up. Or it closes the short way, and he takes the long one.
- **Reward:** a fall can open a cave or bare a coal band. That makes a blast a tool for exploring.
- **Fights:** one good shot on a ledge clears a group below. It works once at each place, so it stays a treat.
- **Vehicles:** the crawler may start falls; the sled does not. A stone can break a monorail pylon. A vehicle is damaged, never lost.

**Cost: large.** New movement for rolling stone. The trunk's downhill code is the place to start; a stone is simpler because it is round. At most 12 stones move at once (*start*), and the rest sleep. Each stone that moved is saved: gone from there, lying here. Co-op: the host rolls them and sends the places.

**First version to try:** one 20 m slope with one ledge of six stones, a launcher, and ten machines below. No damage to him at first. The only question is whether it looks and sounds heavy.

## 6. Oil

**Cons**
- **One can covers very little.** Three litres make 1.5 square metres: a line 3 m long and half a metre wide, burning 50 s. That is a doorway, not a battlefield.
- **Oil on open water does not carry fire far.** It spreads too thin and goes out.
- **Snow eats it.** Most of this world is snow, so oil works worst where he is most often.
- **It can burn his own base.** Good, but only if he can see where it ran.

**Decided:** a weapon and a trap, a liquid on the ground. A bullet alone does not light it; a spark off metal or stone may. It was parked until it pours properly.

**In code:** pools that burn, soak into snow and light by flame or spark; a 3-litre can and pouring at the crosshair. All of it is in the older fire scene. I did not find it in the new fire. **Missing:** running downhill, pools that join, and oil on ponds or rivers.

**The real thing, plainly**
- Oil is lighter than water, so it floats and spreads out thin.
- It needs to lie 2-3 mm deep to catch. Under about 1 mm it goes out, because the water below cools it.
- It burns down 2-3 mm a minute. The game's pool burns 2.4 mm a minute, so that number is right.
- Ice edges and banks hold it together. There it stays thick and burns well.
- Snow soaks it up like a sponge. It burns weakly there, and the melting snow puts it out.
- On bare ice it lies on top, but the fire melts the ice under it and loses much of its heat.

**The rules**
1. **Oil runs downhill and joins into one pool.** This must be right first.
2. **Flame lights it at once. A spark may.** Fire runs along it at 1 m/s (exists).
3. **Snow swallows it.** So he digs or treads a channel first: work now, a better trap later.
4. **On still water it floats and burns** if ice or a bank holds it. On a river it drifts away in burning patches and dies.
5. **It thins ice faster than wood does,** because it covers a wide area.
6. **Oil on a body burns that body.** The same for him and for machines.

**What it is for**
- **Fights:** oil in a dug channel, lit when they are in it. Or oil on the pond, which burns them and drops them through.
- **Exploring:** lighting a wet camp fire at once. That is worth a can on a long trip.
- **Vehicles:** the third fuel. Its price stays that a bitten tank burns.

**Cost: medium to large.** The flow is new, on the same half-metre grid as snow and ice. Oil lying about must be saved. Fire hurting machines is new. Co-op: the host runs the flow.

**First version to try:** one shallow channel, one 10-litre can, one match. It passes when he pours a line and the whole line burns.

## 6a. The blue flame (new, proposal)

The director's idea, 12-23: a hotter fire, shown blue, that hurts machines.

**Cons**
- **It could win the fight without him.** That was true of my first numbers. Ten machines standing at its edge died in 4 s, and his rifle needs 6 s for ten. The numbers and the behaviour below are changed for that. Only a play can show if it is enough.
- **Blue is hard to see by day.** In a blue-grey world it can also read as cold. White-hot coals and a loud roar must tell him, not the colour alone.
- **It needs coal, and coal is not in the game yet.** So it cannot come first.
- **It adds a building and several rules to fire.** On 12-12 he asked for few, visible, natural rules. That is why the hurt is one heat rule, not a list of fires.
- **It brings a fight home.** Lit at the camp, it calls machines to the one place that should stay calm.
- **The safe place to warm up changes.** A wood fire hurts him only when he stands in it. This one reaches 2 m.

**The real thing, plainly**
- A yellow flame is yellow because of glowing soot. A blue flame has almost none: the gas burns cleanly, with enough air.
- Hard coal does this. Short blue flames stand over the bed of hot coals.
- Fresh coal turns the flame yellow for a while, until its smoke has burned off.
- More air from below makes coal burn hotter and faster.
- Wood does not burn blue. With a blower it burns bigger and brighter, but yellow.
- Oil burns blue only as a fine spray in a burner. A pool of it burns yellow and black.
- **One correction:** blue does not always mean hottest. In a coal fire the white coals are the hottest part. The blue is the sign that it burns well.

### One heat rule, for every body

**A body is hurt when the fire on it is hotter than the body can stand.** The rule never asks what kind of fire it is, or who stands in it. (*All numbers are a start.*)

| How hot | | What can stand it |
|---|---|---|
| Wood fire, any size | 900° | Machines, not him |
| Plain coal, or wood with a blower | 1,100° | Machines, not him |
| **Machine's limit** | **1,200°** | |
| **Coal with a blower: blue** | **1,400°** | Nobody |

- **A bigger wood fire gives more heat, but it is not hotter.** So size alone never passes the limit.
- **His own limit is far lower,** so every flame burns him.
- **Burning oil on a body** stops it from cooling. It counts as 400° more, so 1,300°: over the limit.
- **Frankly:** a real machine would also suffer in a wood fire. The limit is a choice for the game, so that wood stays bait and coal is worth fetching.

### The other rules (every number is a *start*)

1. **Coal and a blower make it blue.** The blower is a box he builds 2 m from the fire: 10 metal and 5 components, 300 health. The fire's own heat runs it, so it is not a second thing to feed.
2. **It shows its state.** Fresh coal: yellow for 15 s. Then blue, over white coals, with a roar. Low coal or no blower: yellow again, and it stops hurting machines.
3. **It gives 45 kW,** three times the 15 kW line. Wind cannot blow it out. Wind of 8 m/s makes it eat its coal up to 1.6 times as fast.
4. **Machines notice it from 1.7 times as far as a wood fire.** Three times the heat feels the same at 1.7 times the distance: 70 m instead of 40. The 40 is my planned number from SYS-VEHICLE-1. In the code today they notice burning wood from 14 m, which would become 24.
5. **On ice it is the most dangerous fire.** It goes through river ice in 2.5 minutes, against 15 for a camp fire. The warnings stay: pool at 50 s, hiss and steam at 1 min 40 s.

### What a small machine does when it gets there

**It never stops at the edge, and it does not circle the fire.** It does what it does today. The blower counts as a building.

| What it came for (its share today, when he is not in reach) | What it does at a blue fire | What it costs it |
|---|---|---|
| **The fire** (45%) | Runs into the flame, bites out a burning lump and drags it 4.5 m away. 4 at once at most. Rests 10 s, then comes again | About 22 of its 40 health each time. **It dies on its second lump** |
| **A building** (35%) | Goes for the nearest one, often the blower, and gnaws it (6 a second each) | Nothing. The blower stands outside the heat. **He must shoot these** |
| **Guarding the place** (20%) | Walks round it, 7 m out | Nothing |
| **Him,** once he is within 25 m | Comes for him first, as today | About 14 if it runs straight through the fire |
| **A breaker** | Charges him, and smashes what is in its way | Half the hurt: thick shell |

- **Five of them break the blower in 10 s.** Then the fire is yellow. So the blue flame has to be defended with the gun, like any building.
- **Each kill costs him coal.** One machine carries off one lump and dies at the second. A crate is 20 lumps, so it is about 10 to 20 kills at the very most, and each stolen lump also shortens the fire.
- **What it mostly does is soften them.** After one lump, 18 health is left: 2 rifle hits instead of 4.

### How much it hurts, a second

| | **In the flame** (to 1 m) | **At its edge** (1 to 2 m), start | At its edge, my first number |
|---|---|---|---|
| **Hurt** | 30 | **4** | 10 |
| **Ten small machines, if they stood still** | All dead in 1.3 s | **All dead in 10 s** | All dead in 4 s |
| **His rifle, the same ten** | | **6 s** | 6 s |
| **Breaker, 100 health** (half) | 6.7 s | 50 s | 20 s |
| **Him, 100 health** | 3.3 s | 25 s | 10 s |

- **At 4 the rifle is faster. At 10 the fire was.** So it starts at 4.
- A wood fire hurts him 10 a second today, when he stands in it.
- He feeds it from the blower's side. A plate there keeps the heat off him.

### What it costs in fuel

| One crate of coal, in calm air | Heat | Lasts |
|---|---|---|
| As a plain coal fire | 15 kW | 12 min 30 s, longer than the 10-minute night |
| As a blue flame | 45 kW | 4 min 10 s |

- The same coal gives three times the heat for a third of the time.
- A siege of 3 to 5 minutes takes 1 to 2 crates. A whole night takes 2.4, so 3.
- In a wind of 8 m/s a crate lasts about 2 min 35 s.

### Bait and trap at once: is that good?

- **Good at a siege.** Hot fire is then something he wants, not only something that brings trouble. That is part of an answer to the open heat dilemma of 12-10: a reason to want more heat.
- **Good on ice.** One crate is enough to open river ice under what came to it.
- **Bad at home.** So it is a tool he lights for a while, never the night heater. The plain coal fire is that.
- **It creates demand.** Wood calls them. Coal and metal make the call hurt.

**Cost: medium.** New: a blower to build, one heat rule for bodies, coal lumps they can drag, the blue look and its sound. Co-op: the host decides the hurt, as for bullets.

**First version to try:** the ice playground with one wood fire and one blue fire 30 m apart, and 20 machines. Coal comes from a button. **It passes when** he uses the blue fire on purpose, and fewer than a quarter of the kills come from it. If it is more, the flame's 30 goes down next.

## 7. Build order

The director decided the order of the four (12-23): ice and water, falling stone, oil. This is the order inside it.

| | Step | Why here | Size |
|---|---|---|---|
| 1 | Ice warns and breaks; pond edge 6 cm | Its numbers and saves exist. It gives a fear and a trick at once | Medium |
| 2 | Water kills small machines | Without it, broken ice does nothing in a fight | Small |
| 3 | Fire, blast, axe and shovel open ice; the hole freezes over | Turns ice from a hazard into a tool | Medium |
| 4 | River current that pushes and carries logs | Finishes water. It changes where he can wade | Medium |
| 5 | One stone rolls | Shows if it feels heavy, before anything is built on it | Medium |
| 6 | A ledge of stones, started by a blast, then saved | Only if step 5 is liked | Large |
| 7 | Oil runs and joins, in a channel | Last, as decided | Medium |
| 8 | Burning oil hurts machines; oil on ice and water | Needs steps 3 and 7 | Medium |
| ? | The blue flame, if he says yes | Needs step 3 and coal. It does not need oil, so it can come before steps 5 to 8 | Medium |

**Stop rule:** steps 1-3 go to him as one play. If leading machines onto the ice is not fun there, the ledge of stones (step 6) should wait.

## 7a. The first playground: ice and water

It covers steps 1, 2 and 3. The river current (step 4) comes in a second round, so he does not wait for it.

**Cons**
- **It is three steps in one play, so it is a medium job, not a quick try.** Step 1 alone would only show him a new way to get hurt.
- **Vehicles are not built.** A grey block with the sled's or the crawler's weight stands in for them. It shows the ice, not the driving.
- **It cannot show a long river road.** That needs the one world.

**The pad: 120 x 80 m, flat, with the same player, pack, fire, swarm and settings as the one world**

| Place | Size | Why this size |
|---|---|---|
| Pond | 40 x 30 m, 6 cm at the edge, 30 cm in the middle, 0.9 m deep | A walk of at most 27 s. Room to lead 20 machines |
| River mouth on the pond | Open water 0.9 m deep, then ice that thickens over 25 m | The one place where he can fall in deep |
| River | 120 m long, 12 m wide. Half has 15 cm ice, half is open | The road, the moat and the machine trap |
| Camp fire | 40 m from the river mouth | A walk of at most 27 s, out of the 89 s he has |
| Weight blocks | 120 and 4,000 | Sled and crawler |

**What gets built**

| | Piece | Size | Needed for the first play? |
|---|---|---|---|
| a | Weight on a patch, against ice thickness | Small | Yes |
| b | Crack lines and three sounds: creak from 90%, crack from 100%, break | Medium | Yes. Without it the ice is unfair |
| c | A hole opens, he and any body drop in, wet starts | Small | Yes |
| d | Machines step on ice, fall in, go dark. The swarm sees the new hole | Medium | Yes. It is the test of the fun |
| e | Launcher blast, axe and shovel open ice | Small | Yes |
| f | A fire thins the ice under it, with pool, hiss and steam first | Medium | Yes. Never without the warning |
| g | The hole freezes over, with a button to skip a night | Small | Can wait |
| h | Holes kept in the save | Small | Can wait. The save already has a place for ice changes |

If it must be smaller, cut g and h first, then f. Never cut b or d.

**Sliders on the panel:** ice strength, edge thickness, seconds from crack to break, size of a patch, weight of his full pack, how cold wet feels.

**What he does**
1. He crosses the pond with an empty pack, then with a full one.
2. He falls in at the river mouth and runs for the fire.
3. He leads 20 machines over the river ice.
4. He blows the ice open behind him and shoots across the gap.

**It passes when**
- He can say why the ice broke, every time.
- The ice never creaked at a place that had plenty to spare.
- He had time to step back, and sometimes did not.
- He leads the machines onto the ice a second time without being asked.

The bot checks only for bugs: nobody stuck under the ice, no machine walking on open water, and the frame time with 20 machines on cracking ice.

## 8. Questions for the director

**Open: the blue flame**
1. **Do machines stand heat up to a limit that only a blown coal fire passes?** My answer: yes. It is one rule for all fires. Wood, however big, stays bait. Blue tells him the limit is passed, and coal is worth fetching.
2. **Does the blue flame also call them from farther away?** My answer: yes. It is bait and trap in one, and it stays away from home. Without the pull it is only a better wall.

**Decided, 12-23** (the director approved; passed on by the Lead)
1. **Breaking through the ice does not kill him.** The water is waist deep. He climbs out soaked and races for a fire. The cold may kill him, the hole does not.
2. **Water kills the small machines.** It only slows a breaker.
3. **The stones of a rock fall stay where they land for good.** So the map must always leave another way round.
4. **A rock fall kills him only when he is already hurt.** A big stone takes 60 of 100 and puts him down, and he always gets the warning.
5. **The oil can is 10 litres instead of 3.** It makes a 10 m line, and is one load in his arms.

## 9. Not checked

- I did not open Unity. "Missing" means I searched the code and did not find it. Coder 3 should confirm for ice, and whoever owns the fire for oil.
- The speed of ice growing back and the weight of machines are my own numbers.
- The cold times use the test night's air (+0.5 by day, -2 by night) without wind.
- The real facts "water takes heat many times faster", "ice slows its own growth" and "snow puts burning oil out" are general knowledge; the searches did not confirm them word for word.
- Blue flame: the searches confirmed blue flames over hard coal, the wait after fresh coal, and that more air burns coal hotter. That wood and pooled oil do not burn blue, and how hot each fire is, is general knowledge. What the machines do is read from the swarm code. How long one stays in the flame for a lump (0.65 s) is my estimate. All the game numbers are mine.

**Sources**
- Blue flame: [coal stove manual](https://www.manualslib.com/manual/2427764/Ussc-1869.html?page=9), [hand-fired coal stoves](https://hearth.com/talk/wiki/starting-and-maintaining-a-hand-fired-coal-stove), [smiths on blue fire](https://www.iforgeiron.com/topic/32818-blue-fire/) (a forum)
- Ice: [Minnesota DNR, thickness](https://dnr.state.mn.us/safety/ice/thickness.html), [ice conditions](https://dnr.state.mn.us/safety/ice/ice-formations-conditions.html), [North Dakota Game and Fish](https://gf.nd.gov/ice-safety), [bearing strength](https://lakeice.squarespace.com/bearing-strength)
- Cold water: [1-10-1](https://csbc.ca/1-10-1-principle/), and [a critic of it](https://www.coldwatersafety.org/1-10-1-myth)
- Stone: [Dorren's review](https://dare.uva.nl/id/7d3f3c9c-c8cd-4997-9d12-04da93d9e6d8), [USGS Vermont](https://www.usgs.gov/publications/slope-failures-northern-vermont-usa), [USGS Whitney Portal](https://pubs.usgs.gov/publication/70235911)
- Oil: [ITOPF](https://www.itopf.org/knowledge-resources/documents-guides/response-techniques/in-situ-burning/), [NRT](https://www.nrt.org/sites/2/files/isb%20aug%2092.pdf), [burning in ice channels](https://bsee.gov/research-record/osrr-1007-burning-behavior-oil-ice-channels)
