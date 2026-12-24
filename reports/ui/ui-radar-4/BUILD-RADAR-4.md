# BUILD-RADAR-4: the full map, build page

UI Designer, 25 Dec 2026. For the coder. The director locked it: "Yes, build from this". Radar G over the whole screen, heat 1, upgrades by range. Why: [UI-RADAR-4](UI-RADAR-4.md).

![To build, night](8_to_build_night.png)
![To build, day](9_to_build_day.png)

## Gaps first
- **Nothing here was tried in Unity.** Code facts are read from `origin/survival/hud-sleeper-1`, not played. Nobody has seen the map move.
- **The map hides the world.** The three fairness rules below are part of the job, not extras.
- **Nothing tells his fire from another fire.** One idea is at the end. Do not build it before it is approved.
- **My old numbers for his fire were wrong.** See "The fire". The fire is now a little larger than in the picture he approved.
- **The game does not remember three things the map needs:** where he has walked, which sleepers he has found, and which radar he has. They must be added and saved.
- **The height lines are drawn everywhere in the pictures.** The older rule stands: ground he has not walked stays dark. So at the start he sees fewer lines than here.
- Lines marked **(mine)** are gaps I filled. The director did not see them.

## Opening and closing

| He does | What happens |
|---|---|
| **M** | The map comes up over the whole screen in 0.25 s **(mine)**. He hears the metal knock. He stands still. The game goes on |
| **M again** | It drops in 0.25 s, with the knock |
| **A key to walk, jump, aim, shoot or reload** | It drops in 0.25 s. If the key is still down, he then does it. No key is ever dead |
| **Esc, Tab, or an item key** | It drops too **(mine)** |
| **Mouse** | Does nothing. The view stays where it was **(mine)** |
| **He is hit** | It is knocked away at once, no 0.25 s. A louder knock |
| **M while he climbs, falls or lies down** | Refused. `LoopSound.Refused` plays. No words **(mine)** |

**The three fairness rules**
1. **The world stays loud.** Turn nothing down and muffle nothing while the map is up.
2. **It drops fast:** 0.25 s, by M or by any key that acts.
3. **A hit knocks it out of his hands.**

For the code:
- Set the walker's `Move` to zero. **Do not switch `WalkerInput` off:** its `OnDisable` frees the mouse.
- A hit is `LoopGun.Hp` going down. Cold also takes health. Cold must not knock the map away.
- M alone is free in play. Alt + M is taken by a test key.
- Hide the rest of the HUD while the map is up. Only the two bars at the bottom left stay, where they are.
- The knock sound does not exist yet. That is for Sound.

## Sizes, on a 1080 px high screen

| Part | Size |
|---|---|
| Middle of the glass | 960, 540 |
| Glass | Round, radius 504 px |
| Metal ring | Art's map ring, 1219 px square, on the middle. It goes a little over the top and bottom edge |
| Round it | Art's frosted plate, very dark: 17% by day, 9% at night. It covers the whole screen, also on wide screens |
| **One dot** | **7 x 7 px, 1 px of it is the dark gap. 144 x 144 dots. The same at every upgrade** |
| Letters | N 42 px, distance to a machine 30, to the sleeper 26, rings 25. B612 Bold is a stand-in |

The dots carry the ground, the rings, the heat and the faults. The arm, the machines, the sleeper, his own mark and the letters lie on top, sharp.

## The three radars

| | Reach | One dot is | Rings with a number | Dead side |
|---|---|---|---|---|
| Early | 80 m | 1.1 m | 20, 40, 60 | Yes, south-west |
| Middle | 120 m | 1.7 m | 30, 60, 90 | No |
| Late | 160 m | 2.2 m | 40, 80, 120 | No |

![Three radars](5_three_steps.png)

The faults and the noise stay on all three. The fires in this older picture still have the old size.

**The dead side** hides ground, rings and heat. It never hides machines, the sleeper or him.

## What is drawn, and from what

| What he sees | Look | From |
|---|---|---|
| **He** | Ice blue arrow in the middle, 18 px. **North is up.** It turns with him | Walker yaw |
| **Arm** | Thin line, 2.6 px, one turn in 4 s. It keeps turning while the map is down, so the glass is never empty when it opens **(mine)** | Clock |
| **Height lines** | One dim line for each step of height. As many as in the picture, no more | Ground height, only ground he has walked. Walked = within 25 m of his path **(mine)** |
| **Small machine** | Red round dot. Radius 12 px, then 9, then 7.5 as the arm moves on | `SwarmRig.Pos`, where `IsAlive` |
| **Big machine** | The same, 18, 15, 13 px | `SwarmBreaker.All`, not `Dead` |
| **Close machines** | Dots nearer than about 16 px between their edges run into one shape | |
| **Nearest machine** | Red corners and metres | The nearest one the arm has met |
| **Sleeper he has found** | Hollow six-sided sign, ash, radius 17 px, and metres | `SwarmSleeper.All`. Found = he saw it within 30 m **(mine)**. Gone when its core is taken **(mine)** |
| **Warm ground** | Amber dots | See "The fire" |
| **Warmth farther away** | Amber at the rim, about 7 dots deep, side only | Fires from the edge of the reach to twice the reach **(mine)** |
| **The Watcher holds him** | White boxes close on his mark, every 1.6 s | `GazeRig.State == Locked` |

- **A machine is where the arm last met it,** and stays there until the arm comes round. So it jumps every 4 s.
- **Its size:** the first when the arm passed less than 60 degrees ago, the second to 170, the third after that. It never goes out while it is in reach.
- **Never on the map:** the Watcher or the side it looks from, a count of machines, a fire icon, a sleeper he has not found.

## Colours

| What | RGB |
|---|---|
| Glass | 9, 14, 18 |
| Arm, letters, N | Ice: 176, 212, 230 |
| Rings / fine lines | 104, 134, 150 / 52, 72, 84 |
| Machine, just passed | 226, 84, 66. Never near white: white is only the Watcher's |
| Machine, then | 250, 96, 76, then 215, 82, 65 |
| Sleeper | 200, 148, 136 |
| Warm ground, from least to most | 150, 92, 30 / 206, 126, 34 / 244, 176, 52 / 255, 226, 130 |
| Watcher's boxes | 255, 255, 255 |

At night the glass is drawn at 88%.

## Faults
- 5 slips on the early radar, 3 on the others: a band 8 to 44 px high moves up to 34 px sideways. New ones 6 times a second.
- One noisy band, 3 dots high, across the upper part.
- **Faults move only the dots.** They never move a machine, the sleeper, him or a number.

## The fire

**The rule: a dot is amber only if his warmth would go up when he stands there.** Nothing is drawn larger than it is.

![True size](6_his_fire_true_size.png)

I said that his fire warms 2.7 m at night, and drew it 5.8 m. Both came from an older fire rule. The crash world uses a newer one: the warm ground ends where the fire's light ends. By that rule, for the 12 kW fire in my pictures:

| | Really warms, and is drawn | The approved picture |
|---|---|---|
| Night, wind 6 m/s, partly sheltered | about 9 m across | 5.8 m |
| The same, no shelter | 7.7 m | |
| Day | 9.9 m | |
| On the 160 m radar at night | about 9 m: 4 to 5 dots | 11.6 m |

So it no longer needs a smallest size. He finds it because it is big enough by itself.

**A fire that burns but does not warm him has no amber.** Out in the worst wind that is a fire of 1 or 3 kW. The map then tells the truth: go and feed it.

For the code:
- For each fire in the wood fire's `Groups`, not `Held`, look only at dots inside `WarmEdgeM(g)`. That is about 60 to 130 dots a fire on the early radar.
- For such a dot: `SnowRig.ReadingAt(ground).FeltC + SnowRig.ClothesC`, minus his wet part, as `SnowRig.Read` does. Over 0 = amber. It is the same number as in the ring on the HUD.
- Colour: 0 degrees is the first amber, 22 and more is the last.
- Work out a dot only when the arm passes it. `ReadingAt` sends rays for the wind, so all dots in one frame would be slow.
- **Watch out:** asking for the heat somewhere else also changes `WoodFireRig.WindKeepNow`. The test pages read it.
- **Check:** fires far from him are put to sleep with their ground, and are then not in `Groups`. The rim and the late radar need them.

## Idea, not approved: which fire is his?

![Which fire is his](7_which_fire_is_his.png)

**A faint line of dots runs from him to his own fire.** No icon. It uses the dots of the radar itself, every second one, in his own ice blue.

- **It costs little:** 6 or 7 dots here. It is brighter than the glass and weaker than every mark.
- **It also points home** when the fire is out or too weak to show amber. It then ends in the dark.
- **His fire** = the one he last lit or put wood on. The game does not remember that yet.
- Farther away than the reach, the line runs to the rim.

**Against it:**
- He asked for less on the map, and this is one more thing.
- It leads him home. That takes away some of getting lost.
- When the arm lies over it, he does not see it for a moment.
- It says nothing about whose the other fires are.

My pick: build the map without it, let him play, and add it only if he walks to the wrong fire.

## What a check must show
1. M up and down in 0.25 s. W held while it drops: he walks right after.
2. A bite with the map up: it is gone in the same frame. Cold damage: it stays.
3. The sound level with the map up is the same as without.
4. Walk to the edge of the amber by day and by night. The number in the ring crosses 0 there, within one dot (1.1 m).
5. A machine never gets white, and no fault moves it.
6. A raid with 40 machines, and a blizzard. I have drawn neither.

## Real or mine
- **The game's rule, worked out by me and not by the game:** how wide the fires warm. Flat ground, clothes on (+6), Systems' air and wind.
- **Mine:** all places, the fires' size (12 and 40 kW), and which ground is sheltered.
- **Art's:** the ring and the plate.
- Contrast on the finished pictures, day / night: he 14.8 / 11.9, his home 12.8 / 14.8, the sleeper 10.5 / 8.4, the weakest machine 6.6 / 6.2. The line in the idea: 6.9 / 5.6.

Pictures by `tools/ui-mockups/ui_radar_5.py`.
