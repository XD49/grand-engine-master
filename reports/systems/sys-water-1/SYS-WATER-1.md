# SYS-WATER-1: swimming, and water that carries things

For Coder 4. Paper only: nothing here has been run in Unity. The game is read at `3c907c0f7`. File paths start at `GrandEngine/Assets/_Survival/`.
The director decided the rules on 26 Dec. **Every number is a stand-in and the director's to set.** Where a rule is mine and not the director's, it says so.

![Depths, times and the ways out](sys-water-1.png)

## Questions for the director

Nothing waits for these. The coder builds my pick, and each can be turned around later.

1. **Does a core sink or float?** My pick: it floats low, glowing, and the current takes it. The player can chase it along the bank. If it sinks in a lake it is lost, because the player cannot dive. Against it: a heavy core that floats looks wrong.
2. **Do rapids knock the player down from the knee, or only past the waist?** The plan of 23 Dec said rapids slide the player. The rule of 26 Dec says past the waist. My pick: only past the waist, the newer one.
3. **Does a small machine still die in water?** 23 Dec said water kills it. 26 Dec said the current carries it away. My pick: both. It goes dark, then its body floats off.
4. **Fully wet from the first step, or from the knee?** My pick: from the knee. Else one wet boot is as cold as a swim. Either way, wading today's 0.6 m river makes him 15 degrees colder. Now it is 7.5.
5. **May the player shoot while wading?** Only swimming was decided. My pick: yes, up to the chest.
6. **Does a pack over its limit make swimming cost double?** My pick: yes, as it does for climbing.
7. **Should the big rivers get stretches deep enough to sweep the player away?** I have not counted how many are deep enough already. My pick: yes, seen from the bank by dark smooth water.
8. **Do metal, stone and guns sink?** You agreed that the current moves all loot. My pick: they sink, and a current rolls them slowly along the bed. In a deep lake they are then lost.
9. **What do raid machines do when the player swims away?** My pick: they do not enter. They follow along the shore and wait where the player can come out. Water is then a short way out, not a safe place: the cold gives 40 to 100 s.

**One thing to know:** on 23 Dec it was agreed that falling in does not kill him. That was for water to the waist. In deep water, drowning and cold can now kill.

## Weak points first

1. **In a river 0.6 m deep the current will hardly be felt.** The river is made 0.6 m deep where 8 km² of land drains into it. There it drags the player at about 0.2 m/s. It is waist deep only where 22 km² drains into it, and chest deep at 38 km². The land is 64 km². I did not count how many rivers are that deep.
2. **The code has no flow speed.** It has the slope and the line of each river. The speed below is my sum from the slope.
3. **At night any swim is close to death.** From full warmth the player is dead in about 40 s, in any clothes. That is the game's own cold, not a new number.
4. **From a full bar, stamina ends a swim only in made clothes by day.** In every other case the cold kills first. That is what the director asked for, but the stamina glass will feel idle. After a run or a climb it matters by day.
5. **Ice does not break in the crash world yet.** That rule lives only in the ice playground. Until it is joined, the player reaches deep water only from the shore.
6. **Open water cannot be told from ice at 50 m or more** (WATER-LOOK-1). So he can walk into deep water unwarned.

## Build order (the Lead's, 26 Dec)

- **Step A, before the first play:** deeper than the chest he floats and swims at the surface. He never walks under water. The camera never goes under. The core and the rifle stay as they are.
- **Step B, after it:** stamina, going under, full wet at once, the current, carried things, the ice edge and the numbers.
- From this page, step A needs only `water.swim_from`, `water.stand_from` and `water.swim_ms`. **Everything else here is step B.**
- One warning for step A: he must also get ashore. Today the steep bed refuses his step (see "What he does at each depth").

## The rules table


**Depths**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.knee` | Knee: below this no push and no full soak | **0.28** of his height | DECIDED rule, stand-in number, director's | 0.5 m |
| `water.waist` | Waist: slowest wading. Past it a current can take him off his feet | **0.55** of his height | DECIDED rule, stand-in number, director's | 0.99 m |
| `water.swim_from` | Chest: deeper than this he swims | **0.72** of his height | DECIDED rule, stand-in number, director's | 1.3 m |
| `water.stand_from` | Swimming, he stands up again when it is shallower than | **0.67** of his height | STAND-IN, director's | 1.21 m. Under the chest on purpose, so he does not flicker between the two |

**Speed**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.wade_free` | No slowing in water shallower than | **0.15** m | STAND-IN, the game's code | Kept |
| `water.wade_x` | Wading at the waist and deeper: share of his walk | **0.35** share | STAND-IN, the game's code | Share kept. The depth where it is reached moves from 0.8 m to 0.99 m, his waist |
| `water.swim_ms` | Swimming | **0.8** m/s | STAND-IN, director's | One speed. No fast swim in the first version |

**Stamina**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.swim_stamina` | Swimming costs, each second, moving or not | **1** stamina | DECIDED rule, stand-in number, director's | 100 s from a full bar. Nothing comes back while he swims |
| `water.swim_heavy_x` | The same with the pack over its limit | **2** times | STAND-IN, director's | As climbing costs double, which is decided. The limit is not in the crash world yet |
| `water.under_health` | Stamina empty: he goes under and loses each second | **12.5** health | DECIDED rule, stand-in number, director's | 8 s from full health |
| `water.under_ms` | Under, he still moves toward the way he pushes at | **0.4** m/s | STAND-IN, director's | About 3 m in those 8 s. A last chance, not a rescue |

**Wet and cold**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.wet_from` | In water deeper than this he is fully wet at once | **0.28** of his height | STAND-IN, director's | At once is decided. From the knee is mine. Below it the game's own rule stays: wet by depth |
| `water.wet_chill` | Soaked: feels colder by | **15** °C | STAND-IN, the game's code | Kept. This is wet.chill_c on the States list, not a second number |

**The current**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.flow_k` | Flow in m/s = this times the root of the river's slope | **14**  | STAND-IN, director's | Slope 0.01 gives 1.4 m/s |
| `water.flow_min` | ... at least | **0.3** m/s | STAND-IN, director's | A river always moves |
| `water.flow_max` | ... at most | **3** m/s | STAND-IN, director's | Rapids |
| `water.flow_edge` | At the river's edge the flow is this share of mid-stream | **0.3** share | DECIDED rule, stand-in number, director's | Smooth curve between |
| `water.mouth_m` | Past a river mouth the flow dies out over | **12** m | STAND-IN, director's | Still water has no flow |
| `water.push_waist` | Share of the flow that moves him at the waist | **0.5** share | DECIDED rule, stand-in number, director's | 0 at the knee, 1 when he swims, a straight line between |
| `water.sweep_ms` | Past the waist, a flow this fast takes him off his feet | **1** m/s | DECIDED rule, stand-in number, director's | Slower water only drags |
| `water.sweep_s` | ... after this long | **1** s | STAND-IN, director's | He staggers first, so he can step back |

**Carried things and bodies**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.let_go_s` | At the chest with a log or a core he stops. Pushing on this long lets it go | **0.7** s | DECIDED rule, stand-in number, director's | So he never loses it by one step too many |
| `water.log_flow` | A log floats at this share of the flow | **0.9** share | DECIDED rule, stand-in number, director's | It floats where the water is deeper than half its thickness |
| `water.body_flow` | Dead bodies and dead small machines | **0.7** share | DECIDED rule, stand-in number, director's | They float low, where it is deeper than 0.4 m |
| `water.loot_flow` | Loot that floats | **0.9** share | DECIDED rule, stand-in number, director's | Wood, reeds, cloth, clothes, crates |
| `water.heavy_flow` | Heavy loot rolls along the bed at this share of the flow | **0.2** share | DECIDED rule, stand-in number, director's | Metal, stone, guns, magazines, tins. That it sinks is mine. In still water it stays where it fell |
| `water.small_dies_m` | A small machine in water deeper than this goes dark | **0.3** m | STAND-IN, director's | Dies: decided 23 Dec. The depth is mine |
| `water.big_x` | A breaker in water: share of its speed | **0.35** share | STAND-IN, the game's code | Kept. The current does not move it |

**Getting out**

| Name | What it is | Number | Status | Note |
|---|---|---|---|---|
| `water.out_reach_m` | A bank or an ice edge he can climb is this near | **1.6** m | STAND-IN, the game's code | From the ice playground. The ice must carry his weight |
| `water.out_high_m` | ... and no higher over the water than | **0.6** m | STAND-IN, director's | Higher: he must swim along it |
| `water.out_hold_s` | He pushes toward it this long and climbs | **0.35** s | STAND-IN, the game's code | From the ice playground. No key to find |
| `water.out_safe_s` | Ice he has just climbed onto does not crack for | **2** s | STAND-IN, director's | Else he falls in again at once |

### What he does at each depth

| | Up to the knee | Knee to waist | Waist to chest | Deeper than the chest |
|---|---|---|---|---|
| Moves | Walks, slower the deeper | Walks, slower the deeper | Walks at the slowest | Swims |
| Runs, jumps, dodges | No run past 0.15 m, as today. Jump and dodge as today | No | No | No |
| Wet | By depth, as today | Fully, at once | Fully, at once | Fully, at once |
| Current | Nothing | Drags him a little | Can take him off his feet | Carries him |
| Rifle | Yes | Yes (question 5) | Yes (question 5) | On his back. A reload is dropped, no round is lost |
| Stamina | As on land | As on land | As on land, but none comes back | Falls all the time |
| Log or core | Carries it | Carries it | Carries it, stops at the chest | Lets it go |

- Mine, not decided: no jump or dodge from the knee, and no stamina back past the waist. The run is refused already today.
- **Snow must not slow him in open water.** Today it does: at 0.72 m the snow on the lake bed counts too, and he makes 0.18 m/s (Office, retest 5). In water only the water slows him.
- **The bed's slope must not stop him in water deeper than the knee.** Today a bank of 32 to 36 degrees under the water holds him fast.
- Swept off his feet, he is in the swimming state in any depth over the knee. He stands up again below the knee, or where the flow is slower than 1 m/s and he can stand.
- When he is swept or falls through ice, he lets go of a log or a core at once.
- Falling into water deeper than the waist does no fall damage. My rule.
- Raid machines treat the water as a wall and go round it. What they do today when no way leads to him, I did not check (question 9).

### Going under

1. The stamina is empty. His head goes under.
2. He loses 12.5 health a second. The cold's own loss goes on beside it.
3. He can still move slowly the way he pushes, and climb out.
4. He is up again as soon as he can stand or has climbed out. Then stamina comes back as on land.
5. He never goes under the ice. The ice edge is a wall for him. Decided: out for now.

### How long he lasts, swimming from full warmth and health

| When | Wearing | Warmth empty | Dead, full stamina | He swims in that time | Dead, half stamina |
|---|---|---|---|---|---|
| Midday | The suit he starts in | 46 s | 76 s | 61 m | 55 s |
| Midday | Dead man's coat | 54 s | 89 s | 71 m | 57 s |
| Midday | Made clothes | 64 s | 101 s | 81 m | 58 s |
| Midnight | The suit he starts in | 22 s | 37 s | 30 m | 37 s |
| Midnight | Dead man's coat | 24 s | 40 s | 32 m | 40 s |
| Midnight | Made clothes | 26 s | 43 s | 35 m | 43 s |

Midnight is shorter here than on SYS-ICE-2 (made clothes: 26 s and 43 s, there 34 s and 1.0 min). That page left the wind out. This one has the night wind, as the game does.

### How hard the current pushes, mid-stream

| Depth | Where on him | Slope 0.002 | Slope 0.01 | Slope 0.02 | Slope 0.05 | His own speed there |
|---|---|---|---|---|---|---|
| *The flow itself* | | 0.6 m/s | 1.4 m/s | 2.0 m/s | 3.0 m/s | |
| 0.5 m | Knee | 0.0 m/s | 0.0 m/s | 0.0 m/s | 0.0 m/s | 1.9 m/s |
| 0.6 m | The river of today | 0.1 m/s | 0.1 m/s | 0.2 m/s | 0.3 m/s | 1.7 m/s |
| 0.8 m | Thigh | 0.2 m/s | 0.4 m/s | 0.6 m/s | 0.9 m/s | 1.3 m/s |
| 1.0 m | Waist | 0.3 m/s | 0.7 m/s | 1.0 m/s | 1.5 m/s | 0.9 m/s |
| 1.2 m | Ribs | 0.5 m/s | 1.2 m/s | 1.7 m/s | 2.5 m/s | 0.9 m/s |
| 1.3 m | Chest, he swims | 0.6 m/s | 1.4 m/s | 2.0 m/s | 3.0 m/s | 0.8 m/s |

- The push is added to his own speed, down the river. It is not a force to fight, so he can always walk across and land further down.
- Rivers stay open where the slope is 0.02 or more. Slower stretches are mostly under ice.

### What the water does to each thing

| Thing | In still water | In a current |
|---|---|---|
| Log, stick, any wood | Floats. Gets wet, will not catch fire until dry | Floats off. Stops on the bank, on a rock, at the ice edge, or where it is too shallow |
| Core | Floats low and glows. It keeps calling machines (question 1) | Floats off like a log |
| Dead soldier, dead small machine | Floats low | Carried, slower than a log. What it holds stays with it |
| Wood, reeds, cloth, clothes, crates | Floats | Carried |
| Metal, stone, guns, magazines, tins | Sinks where it falls (question 8) | Sinks and rolls slowly along the bed. Taken by hand where he can stand |
| Small machine, alive | Will not walk in. Pushed in or through the ice: goes dark | Goes dark, then carried |
| Breaker | Wades, slow, as today | Not moved |
| Fire | Goes out | Goes out |
| What is in his pack | Stays in the pack, dry. The core is the one exception: the game keeps it in the pack, but he cannot swim with it | Stays in the pack |

- One rule for all: each body has a depth where it floats and a share of the flow. No special case for the player.
- A floating thing saves where it is. In co-op the host moves it.

## Getting out

All of this is step B.

One rule for a bank and for an ice edge: he pushes toward it for 0.35 s and climbs out. There is no key to find. The idea is from the ice playground (`Loop/IcePlay/IceField.cs:326`).

**That code does not work for a swimmer as it stands.** It runs only while his feet are on the ground (`pl.Grounded`, `:329`). It also refuses a rise over 1.3 m from his feet (`:335`). For a swimmer, measure from the water's surface.

| Where | What happens |
|---|---|
| A gentle bank | He swims until he can stand, then wades out |
| A steep bed under the water | The slope does not stop him while the water is deeper than the knee |
| A bank up to 0.6 m over the water | He pushes at it and climbs out |
| A higher bank | He cannot get out there. He swims along it, and the current helps him on |
| An ice edge that can carry his weight | He pushes at it and climbs out over the edge |
| Thinner ice | It breaks off under his arms. He pushes on and gets nearer to thick ice |

- **The climb out must never be refused for lack of stamina.** The playground refuses it today (`IceField.cs:336`). Here that would drown him at the edge. It costs nothing.
- **"Can carry him" goes by weight, not by 5 cm.** With an empty pack he needs 4.8 cm, with a full one 7.2 cm (SYS-ENV-1). Ice of 5 cm holds only 88 kg. The planned pond edge of 6 cm holds 126 kg, so with a full pack he must break his way in to thicker ice.
- The ice he has just climbed onto does not crack for 2 s. After that it cracks as usual.
- He can climb out while he is under, if he is at the edge.
- Still open: a lake with high banks all round. I did not look for one on the land.

## What is seen and heard

The names are plain descriptions, not files. Sound and Coder 5 make them. Stamina shows in the glass by his hands (the director's option B), as on the ground. Nothing new goes on the screen.

| What happens | Seen | Heard |
|---|---|---|
| He steps in | Rings on the water, splash at the legs | A splash for each step, heavier when deeper |
| Fully wet | The wet sign lights, clothes turn dark | A sharp gasp, once for each time he goes in |
| The current starts to drag | Water piles up on his upstream side, he leans into it | The rush of water grows with the flow |
| Waist deep in fast water | He staggers for a second | A strained breath, stones rolling under his feet |
| Swept off his feet | He falls in, the rifle goes on his back | A heavy splash, the rush all round |
| He swims | His arms move, a wake, the stamina glass empties | Strokes and short breaths |
| Stamina under the white mark (30) | The glass shows it as it does on land, his head dips | Coughing |
| He goes under | His head is under. The camera stays above, the picture darkens from the edges. The life bar falls | All sound goes dull. His heart |
| He comes up | The picture clears, water runs off him | A loud breath |
| At the chest with a log or a core | He stops and lifts it. Then it slips from him | A groan, then a splash |
| A log floats off | It turns and drifts | Wood knocking on stones and ice |
| A core floats off | Its glow moves on the water, and it pulses as before | The same pulse, duller |
| Something sinks | Bubbles | A deep plop |
| A small machine falls in | Its light goes out, steam, then it drifts | A hiss |
| The ice breaks under him | Cracks first, then black water | The crack as in the playground, a splash, the gasp |
| He climbs out | Hands on the edge, he pulls himself up, water runs off him | Ice creaks, water drips |

- He is not told in words that he can climb out. The arms reach for the edge when it is near enough. That is the sign.
- Deep fast water must look different from shallow water: dark and smooth, with streaks along the flow. Without that the sweep is unfair.

## Where this clashes with older rules

| Older rule | Now | What I did |
|---|---|---|
| "Falling in does not kill him, he climbs out soaked" (23 Dec) | Deep water can kill | The newer rule. It still holds where he can stand. The director has not been told that it ends in deep water |
| Rapids slide him, other water does not (23 Dec) | A drag past the knee, off his feet past the waist | The newer rule. Question 2 |
| Water kills the small machines (23 Dec) | The current carries them away | Both. Question 3 |
| Wet grows with depth over 2 s, full at 1.2 m (`Core/ValleySettings.cs:63`) | Fully wet at once | At once from the knee. Question 4. If yes, the river (-7.5) and hole (-11) lines of SYS-STATE-1 both become -15 |
| Slowest wading at 0.8 m (`:60`) | Slower down to the waist | The depth moves to 0.99 m. He is a little faster in between |
| My ice page asked for no lake over 1.2 m (SYS-ICE-2) | Lakes may be deep | My question there is dead |
| The core lies in the pack | He cannot swim with it | It leaves the pack at the chest |
| Machines treat open water as a wall (`Swarm/SwarmRig.cs:112`) | The current carries them | They still never walk in. Only a push or broken ice puts them there |
| Climbing out costs stamina and can be refused (ice playground) | Empty stamina drowns him | Free, never refused |
| The current moves all loot (26 Dec) | Metal sinks | It sinks, and a current rolls it slowly. Question 8 |
| Oil on him is not washed off by water (24 Dec) | He is under water | Kept |
| Wet makes him 15 °C colder | "Strong cold" | Kept at 15. By day a swim empties his warmth in 46 to 64 s |

## For the coder: where things are

- Depth under him: `Core/GroundData.cs:140`. Wading and wet: `Core/Walker.cs:158` and `:159`.
- Snow and water multiply here: `Move/MoveBody.cs:106`. The step up is refused at `:115`.
- River slope and half width: `Terrain/ValleyMap.cs:963` and `:952`, by the river's line point. The line's own direction is private in `ValleyMapNet.cs`. You need one new call: flow direction and speed at a place.
- A river's depth grows with the land that drains into it: `Terrain/ValleyMapNet.cs:159`, from 0.6 m at 8 km².
- Small machines that fall in go dark: `Loop/IcePlay/IceField.cs:311`. A breaker wades: `Swarm/SwarmBreaker.cs:26`.
- Build step A first, as the Lead ordered. See "Build order".

The [balance sheet](https://docs.google.com/spreadsheets/d/1iL-MVWK9eMLzx71ly6Z1ksvslRIl-EoKffEMy6at3Kg/edit#gid=777007) has these rows on its tab "Water". The game does not read them yet.

## What I did not check

- Nothing was run. The times come from the cold sums, with no snow, no healing and no fire.
- How many rivers on seed 1 are waist or chest deep.
- Whether 14 times the root of the slope looks right beside the water that is drawn.
- Whether any way he must take leads through water over his head. That is the Office's lake run, still owed.


