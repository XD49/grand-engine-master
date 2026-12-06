# Tech tree v01: Factorio's pattern, mapped to our machines (Lead)
Sun 6 Dec 2026. **PROPOSAL for the director. No department works from this yet.**
It follows `Lead - Direction v2.md` and the director's five answers (third-person Factorio with expeditions, two-lane belts, heat as power, Engine out of smelting, top-down build camera).

**Data behind it:** `reports/explore/research/Factorio base tech tree data.md`: all 196 technologies of Factorio's base game (version 2.0.77, no Space Age), taken from factorio-tech-tree.com and checked against the official game data and wiki. The names on the left of every table are Factorio's; the names on the right are **working names** for our own machines, not final (naming is a later job).

**How to read the "Change?" column:**
- **Keep** = part of the feeling; changing it breaks one of the five rules in Direction v2.
- **Free** = we can change it without harm.
- **Ours** = this is where our own game goes.
- **Drop** = not needed.

---

## 1. What the data says about pacing
Seven things the tree does, in numbers. These are the rules I will hold the tree to.

1. **The first three unlocks cost no science. They reward what you are already doing.** Make 10 copper plates and "Electronics" unlocks. Make 50 iron plates and "Steam power" unlocks. Craft 1 lab and the first science pack unlocks. This is your step 16: the pop-up comes while you are busy smelting.
2. **Then 12 technologies open at the same moment, all cheap.** Each costs 10 to 75 red packs and 5 to 15 seconds a pack. With one lab the research itself takes 2 to 8 minutes each (my sum from the costs), so a new unlock keeps arriving, and you pick the order. The whole red tier is 15 technologies for 525 packs.
3. **The cost jumps hard after the first tier, then keeps climbing.** Red 525 packs in total, green 5,685 (ten times more), blue 10,525, yellow 24,650. One lab would need 2.7 hours for red but 44 hours for green. So you must build more labs and more of everything: the tree itself forces "build more".
4. **Each science pack is made of things you must first learn to mass-produce.** Red = a copper plate and a gear. Green = an inserter and a belt (so you automate the logistics parts themselves). Grey = ammunition, a grenade and walls. Blue = engines, advanced circuits and sulfur (oil). Every pack costs about three times the raw metal of the one before.
5. **One smelter is slow on purpose.** A stone smelter makes one plate every 3.2 seconds. One belt lane carries 7.5 items a second, so one full lane feeds **24 smelters**. The numbers are built so that the answer is always a long row of the same machine.
6. **The hand tools come first and are worse.** The burner drill mines 0.25 a second and eats coal; the powered drill mines 0.5 and needs no refuelling. The burner inserter is slower than the powered one. You feel the upgrade.
7. **The fight branch is optional for the rocket, but the attacks make you want it.** Nothing on the way to the rocket needs grey science. In our game this branch becomes a main road (section 6).

---

## 2. Tier 0: by hand (minutes 0 to 10)
### What you start with
Factorio (from memory of its start script; the wiki confirms only the drill and furnace): 8 iron plates, 1 burner drill, 1 stone furnace, a pistol and 10 magazines.

### What you can make before any research (12 recipes, verified)
| Factorio | What it is for | Ours (working name) | Change? |
|---|---|---|---|
| Hand mining: ore, coal, stone, wood | The first annoyance | Hand mining with the pick: iron ore, copper ore, coal, stone | **Keep** two metals. Mixed feeds only exist because there are two. Wood: **Drop** (frozen world) |
| Stone furnace (5 stone) | First machine, built by hand from what you mined | Stone smelter | **Keep**, and it must be cheap enough to build twenty |
| Iron plate, copper plate, stone brick (smelter only) | You cannot smelt by hand, so you need the machine | Iron bar, copper bar, brick | **Keep** |
| Burner mining drill (3 gears + 3 plates + 1 furnace) | Ends hand mining; needs coal | Burner drill | **Keep**. Note the recipe eats a smelter: your step 11 |
| Burner inserter | Ends hand feeding | Burner arm | **Keep** |
| Transport belt, gear | Ends walking; first in-between part | Belt (two lanes), gear | **Keep** |
| Wooden and iron chest | Buffer | Chest | **Keep** |
| Magazine, light armour | First fight gear | Clip (we have "J = make a clip"), first armour | **Ours** |

### Your notes, as rules for this tier
- A machine's window always shows what can go in.
- The machine shows the icon of what it is making, in the world.
- A wrong placement gives a loud error and one line of text.
- Two drills facing each other feed each other coal (your step 11): keep this trick possible.

---

## 3. Tier 1: first power and first science (minutes 10 to 30)
### The three free unlocks
| Factorio | Trigger | Unlocks | Ours (working name) | Change? |
|---|---|---|---|---|
| Electronics | Make 10 copper plates | Copper cable, circuit, lab, powered inserter, small power pole | **Fine work:** copper wire, control plate, Lab, heat-fed Arm, Ground Shaft (our pole) | **Keep** the trigger and what it opens |
| Steam power | Make 50 iron plates | Pipe, underground pipe, water pump, boiler, steam engine | **Heat power:** Heat plant, Ground Shaft pieces (section 5) | **Keep** the trigger. The build itself is **Ours** |
| Automation science pack | Craft 1 lab | The red pack (1 copper plate + 1 gear, 5 s) | **First study pack:** 1 copper bar + 1 gear | **Keep** |

### The 15 red technologies
| Factorio | Cost (red packs) | Unlocks | Ours (working name) | Change? |
|---|---|---|---|---|
| Automation | 10 | Assembling machine 1, long inserter | Assembler, Long arm | **Keep.** The most important unlock in the game: it ends hand crafting |
| Logistics | 20 | Underground belt, splitter | Underground belt, Splitter | **Keep.** You have asked for the underground belt for two weeks; it lives here |
| Electric mining drill | 25 | Powered drill, twice as fast, no refuelling | Heat-fed drill (our Big drill) | **Keep** |
| Fast inserter | 30 | Faster inserter | Fast arm | **Keep** |
| Logistic science pack | 75 | The green pack (1 inserter + 1 belt) | Second study pack: 1 Arm + 1 belt | **Keep.** It is the gate to tier 2 |
| Steel processing | 50 | Steel (5 plates, 16 s), steel chest | Steel | **Keep.** Steel is the first slow, costly material |
| Gun turret | 10 | Turret | Turret | **Keep**, defence scales by count |
| Stone wall | 10 | Wall | Wall | **Keep** |
| Military | 10 | Submachine gun, shotgun | First real guns for third person | **Ours** |
| Heavy armour | 30 | Armour | Armour 2 | **Ours** |
| Bullet damage 1, Shooting speed 1 | 100 each | +10% | Same, small steps | **Free** |
| Repair pack | 25 | Repairs buildings | Wrench repair (we have the wrench) | **Free** |
| Radar | 20 | Reveals the map, shows enemies | Watch post: sees smoke reach and raids coming | **Ours** (it becomes the expedition scout) |
| Lamp | 10 | Light | Lamp | **Free**; keep only if night matters |

---

## 4. Tier 2 and beyond (outline only)
Full detail comes after you approve tiers 0 and 1.

| Tier | Factorio's main unlocks (from the data) | Ours | Change? |
|---|---|---|---|
| **2. Green** (46 technologies, 30 min to about 3 h for us) | Steel furnace (twice as fast), assembling machine 2, faster belts, bigger power poles, engine part, car, railway and signals, solar, piercing ammunition and grenades, gate, the grey pack, fluid tanks and pumps, oil pump | Same roles. First vehicle here. First expedition here | **Keep** the roles. Trains are approved but late. Circuit network and landfill: **Drop** |
| **3. Grey** (14) | Combat capsules and follower robots, flamethrower, land mines, rockets, energy shield, damage steps | **Our call-in capsules live here**: Factorio already has a "capsule" branch in exactly this place | **Ours** |
| **4. Blue** (54) | Oil products, plastic, advanced circuits, electric furnace, modules, tank, robots that build for you, better armour with equipment slots | A simpler fuel chain of our own (the locked fuels: pressed coal, pitch blend, crater fuel) | **Keep** the jump in complexity; the content is **Free** |
| **5. Purple and yellow** (51) | Speed towers, assembling machine 3, nuclear, artillery, the rocket silo | The end goal is ours | **Free** |

---

## 5. The heat check: does heat as power break anything?
**Answer: no, if four conditions hold. It does break if heat stays "one warm circle".**

What electricity does in Factorio (from the data), and what heat must do:

| Factorio fact | Why it matters | Heat must | Status |
|---|---|---|---|
| Power is an amount: each machine draws so many kW, each steam engine gives 900 kW | More factory = more power = more fuel = more drills | Be an **amount** (supply against demand), not only an area | **Change needed.** Today heat is only a radius |
| Boilers and engines are built in rows; 1 boiler feeds 2 engines | Power also scales by count | Come from **Heat plants you build**, as many as needed | **Change needed** |
| Too little power: every machine slows by the same share. Nothing switches off | A fair, visible warning you fix by building more | Too little heat: the whole yard slows by the same share | Close to what we have (the cold half-speed rule) |
| A small pole covers 5 x 5 tiles and reaches 7.5 tiles to the next | You lay distribution everywhere; it is a constant small job | **Ground Shafts with a small warm area**, laid by hand | **Change needed.** A 50 m circle removes this job completely |
| Burner machines need no network | Tier 0 works before power exists | Burner machines carry their own fire and are **warm by themselves** | Fits heat better than electricity |
| The boiler is the dirtiest building (30 smoke a minute; a drill 12, a smelter 2) | More power draws more attacks | Heat plants are the smokiest thing you own | Good for us: staying warm brings the enemy |
| A power shortage can feed itself (drills that mine the coal slow down too) | The classic disaster | Same risk; we already have the hand-mined jump start | Fine |

**What heat gives that electricity cannot:**
- Cold is a place, not only a number. A machine outside the warmth freezes, and so do you.
- The weather can raise the demand (cold snaps, storms). This is where the Engine can live (see `Lead - Engine at home options v01.md`).

**One thing to decide later:** Factorio's steam power also teaches pipes and water at minute 15, long before oil needs them. If our Heat plant needs no water, pipes arrive only at tier 4. My lean: the Ground Shaft is our pipe and our pole in one, and real fluids wait for the fuel tier.

---

## 6. The attack system, from the data
How Factorio does it:
- Working machines make smoke. Smoke spreads from map square to map square, and the ground soaks some up.
- A nest that smoke reaches soaks it up and **spends it to send attackers**: 4 smoke for a small one, 20 for a medium, 80 for a big one. Groups leave every 1 to 10 minutes.
- **No smoke reaching a nest = no attack.** There is no peace timer; the quiet start comes from a nest-free starting area.
- Attackers walk to what smokes. They hit whatever blocks the way, and turn on turrets and the player when near.
- The enemy grows stronger from three things: time (1.4% an hour), smoke made (the main one), and every nest you destroy (0.2% each).
- Nests also spread to new ground on their own, every 4 to 60 minutes.

For us:
| Factorio | Ours | Change? |
|---|---|---|
| Smoke drives attacks | Same; our raids stop running on a clock | **Keep.** This replaces the locked raid clock (first raid by minute 12) |
| Attackers go for what smokes | Every enemy attacks buildings (you locked this today) | Already agreed |
| Clearing nests yourself | The expedition, in third person | **Ours** |
| Killing nests makes the enemy stronger | Same: every expedition has a price | **Keep**, it is a good tension |
| Biters, spitters, worms by strength tier | Siphon, Kindler, Swarf, Knocker, the Founder | **Ours.** The Siphon stealing is our own twist on top |

---

## 7. What I could not verify
- Factorio's exact starting inventory (written from memory by the researcher; only the drill and furnace are confirmed).
- All 196 rows were taken from the tech tree site's data dump and spot-checked, not checked one by one against the wiki.
- Whether Factorio's newest version (2.1) changed the tree was not checked.
- The time targets in section 4 for our game are my estimates.

## 8. What I need from you
1. **Tiers 0 and 1 as mapped** (sections 2 and 3): right, or what to change?
2. **Two metals** (iron and copper) from the first minute: yes?
3. **Heat as an amount**, with Heat plants in count and small-area Ground Shafts as poles (section 5): yes?
4. **Raids driven by smoke** instead of the clock (section 6): yes?
5. On your yes I write tier 2 in full, then the numbers page (speeds, costs, ratios) for our scale.
