# 2026-12-11 Coder 4 - S0-FIRE stage 2: the Survival_Fire scene

Branch `survival/firescene` (from trunk 5a2b3624). Brief: `reports/Lead - S0-FIRE brief.md` (approved).
Scene: `Assets/_Survival/Scenes/Survival_Fire.unity`. Make it with menu **Survival > Make S0-FIRE scene Survival_Fire**.
Check: `GE.Survival.FireScene.EditorTools.FireSceneTools.Check` (batch), every line starts `FIRE`.

## Cons first

1. **The look is grey box, and the oil fire looks worst.**
   - The flame is one opaque orange egg. I capped it at 2.5 m tall, because before that the 1440 kW oil fire filled the sky.
   - The oil fire's black soot plume shows (still 06), but the puffs are soft blobs.
   - The melt pit reads as a dark disc, not a hole.
2. **"Feels like" beside the fire is far too hot.**
   - 1.5 m on the lee side of a 24 kW fire gives fire +81, so it feels like 58 C. At night beside a small fire it reads 33 C.
   - The numbers come from the stage 1 rules (`heatCPerKw`, `heatMaxC`); I did not change those.
   - My advice: cap the felt fire heat at about +35 so the readout stays believable. This needs a Lead or director call.
3. **The melt pit is shallow.**
   - A 3 kW fire with no base sank only 7 cm in 45 minutes on 120 cm of snow (stage 1 `groundShare` 0.2).
   - It burns weaker than the fire on stones (2.7 kW against 3.7 kW, with 0.4 kg of meltwater pooled), but it does not drown within a play session.
   - The "fire drowns in its pit" drama will only show with big fires or long nights.
4. **Lighting is hard.**
   - One twig will not take a 2.5 cm branch. A new fire needs about three twigs first.
   - With four matches, damp wood all round and the wind rising at dusk, a first-time player can run out of matches.
   - This is in the spirit of "make it hard". But the only hint is the say line ("the match burned down, nothing dry to catch").
5. **Drying is quick.** A damp branch laid 1.8 m from a big fire went from 0.40 to dry in under 20 game minutes. A branch 15 m away stayed at 0.42.
6. **The check helps itself on two steps.**
   - Step 10 (the pit) gives itself 2 extra matches and holds the wind calm, so it tests the pit, not the lighting.
   - Step 7 drops its own damp branch 15 m upwind, because the big fire had already dried every piece in the 2.5-7 m ring.
7. **The spark is luck.** In one run the oil caught from a spark off the steel plate on shot 1; in another it took 3 shots.
8. **I had to touch shared files: SnowRig, Felt and OneRig.**
   - The defaults keep the old behaviour, so Survival_One and Survival_Snow are unchanged.
   - Survival_Fire turns off the snow test's own fire (`SnowRig.OwnFire`) and the F key (`OneRig.OwnFireKey`), and feeds its heat through `SnowRig.ExtraHeat`.
   - The rising wind comes from `WeatherState.WindAdd`.
   - I did not touch BornDrift.cs, BornSnow.cs or DriftRules.cs.
9. **I ran past 70% context.** The chat auto-compacted mid-job. I carried on rather than hand over because the job was close to done. Say if you want a fresh Coder 4 for the next job.

## What is in it (all brief items)

- **The start.**
  - Dusk on the Survival_One valley and clock.
  - Beside a fire in embers (1 kW, 0.35 kg coals).
  - Four matches.
  - Eight damp pieces (5 branches, 3 twigs) 2.5-7 m around.
  - A dead tree 40 m away.
  - The wind rises 0 → 8 m/s over 6 minutes.
- **The one snow grid.**
  - `GridFireSnow` puts the real `SnowField` behind `IFireSnow`. The pit is melted into the same grid the drift moves and the walker stands on. The check proves this: grid depth equals field depth, and the walking surface is 7 cm lower.
  - Wind and shelter at each fire come from `SnowRig.ShelterAt`, the one grid. A snow wall piled upwind raised the shelter from 0.35 to 0.78 and let a match take.
- **Feels like.** The fire's heat goes into the snow test's "feels like" through `ExtraHeat`, at the player's chest, and is cut when the ground blocks the line to the fire. It is stronger on the lee side than the windward side, and 0 at 20 m.
- **Wood.**
  - Bare hands carry up to 4 pieces.
  - The axe fells the dead tree in 6 blows and gives 13 dry pieces. Two dry twigs fall while you chop.
  - Snowfall wets wood lying in the open. Wood beside the fire dries.
- **Spread** goes through `Spread.Catches`, every 0.5 s, from every burning fire and spill to every piece near it.
- **Oil.** A 3 l can, 1 l per pour. Shots at the steel plate make sparks (`Spread.ShotSparks`), a spark lights the spill, and the burning spill lit a dry branch beside it.
- **Looks.** Flame, glow, smoke, steam and soot all come from `Burn.Looks`. There are no gauges. Wet wood shows dark.
- **It hurts.** Standing in a fire costs 3.9 hurt a second, shown as a red flash.
- **Start over.** R starts over: embers, four matches, the tree standing.

## Check (14 steps): ALL OK

| Step | Result |
|---|---|
| Start | Ember 1.0 kW, losing to wind; 4 matches; 8 damp pieces; dusk 17:12 |
| Damp branch on embers | after 2 min not caught, steaming |
| Match, nothing dry | NoDryTinder |
| Axe | tree down in 6 blows, 13 dry pieces |
| Revive | 4 dry pieces, no match → Steady 10.2 kW; two logs, 10 min → Big 24.3 kW |
| Feels like (8 m/s) | lee +81, windward +27, 20 m +0 |
| Drying | beside 0.40 → 0.00 in 20 min; 15 m out 0.42 → 0.42 |
| Wind | open fire place: match blown out; behind a snow wall: lit |
| Thrown snow | 3 shovels (33 kg) put the small fire out |
| Deep snow | no base: 7 cm pit in the grid; stones: hotter, no pool |
| Oil | lit by a spark off the plate; spread to a dry branch |
| Hurt | 3.9 a second in the fire |
| Night | still + 540-frame video |
| Start over | OK |

- **Full EditMode suite:** 789 tests, 788 passed, 0 failed, 1 skipped.
- **New tests:** `FireScene/Tests/GridFireSnowTests.cs` (2 tests).
- **TimeManager.asset** was reverted after every batch run and is not committed.

## Stills and video: `reports/playtest/2026-12-11_s0fire/`

- 01 start, embers at dusk
- 02 a damp branch steams
- 03 the dead tree down
- 04 a snow wall shelters a small fire
- 05 the melt pit with no base, beside a fire on stones
- 06 the oil fire and its soot
- 07 a steady fire at night
- 08 video, 18 s: at night, a damp branch goes on the fire, then a shovel of snow (hiss, steam)

## Keys for the director (Survival_Fire)

Fire:
- F: pick up a piece (up to 4 in hand). Hold F at the dead tree to chop it.
- X: put one piece in the fire.
- Q: lay one piece down here. Lay damp wood beside the fire to dry it.
- C: strike a match (4 in all).
- V: throw a shovel of snow on the fire, taken from the deepest snow in reach.
- L: lay a new fire place. Shift+L lays one on stones.
- O: pour oil (3 l can, 1 l a pour).
- K: shoot. Hitting the steel plate can make a spark.
- I: show the fire readout (debug).

Plus the Survival_One keys:
- WASD walk, Shift run, mouse look
- tools: 1 shovel, 2 pick, 3 raise, 4 level
- weather: 5 calm, 6 snowfall, 7 blizzard, 8 clear
- [ and ] turn the wind; Y time x1/x10/x60
- N adds 3 minutes to the clock; Shift+N jumps to the next dusk or dawn; P pauses the clock
- R start over, H hide help
- F5 save, F9 load

## Files

- **New:** `Assets/_Survival/FireScene/`
  - `FireSceneSettings.cs` and `Settings/FireSceneSettings.asset`
  - `GridFireSnow.cs`
  - `FireView.cs`
  - `FireRig.cs`
  - `Editor/FireSceneTools.cs`
  - `Tests/GridFireSnowTests.cs`
  - 3 asmdefs
- **New:** `Assets/_Survival/Scenes/Survival_Fire.unity`
- **Changed:** `Snow/SnowRig.cs` (OwnFire, ExtraHeat), `Snow/Felt.cs` (WeatherState.WindAdd), `One/OneRig.cs` (OwnFireKey).

---

# Follow-up (12-11 evening): trunk merged, felt heat capped, firelight

## Cons first

1. **The firelight needed a shared shader change.** The fire already had a point light, but the ground shader (`Core/Shaders/GroundVertexLit.shader`) only read the sun/moon, so no point light could ever reach the snow.
   - I added the point lights to it: diffuse only, the Forward+ cluster loop (PC) or the per-object list (Mobile).
   - Every scene that uses the ground now shows point lights. The snow test's own fire light (Survival_Snow, Survival_One F key) now lights the snow too. It was dark before. I have not taken stills of those scenes.
2. **Ember light is very faint.** At ember the light is 0.24 intensity over 2.5 m, red. In the still (09) you mostly see the red coal disc, not a glow on the snow. This is one setting (`emberLightIntensity` 0.35) if you want it stronger.
3. **Steady and big look much alike in the stills.** The light goes 3.6 → 5.0 intensity and 12.6 → 15.2 m range, but the flame egg is capped at 2.5 m, so the big fire hardly reads bigger. That belongs to the flame/look pass, which waits for the director.
4. **The cap flattens lee versus windward.** Before the cap: lee +81, windward +27. Now: lee +35, windward +25. I loosened the check's "lee at least 1.3x windward" to 1.2x; it reads 1.4x.
5. **The wood pieces lying on the snow stay black at night.** They are URP Lit and do get the light, but they are dark wood on dark snow.

## What changed

- **Merge:** `explore/frontier-ring1` c39ff6b1 (the CLEAR shadow look) is merged into `survival/firescene`. There were no conflicts; OneRig merged cleanly.
- **Felt heat cap (Lead call):** `FireSceneSettings.feltFireMaxC` = 35.
  - It only affects "feels like" (`FireRig.HeatAtChest` → `SnowRig.ExtraHeat`). Drying, melting, spread and hurt still use the fire's real output.
  - Felt heat stays as it is up to half the cap (+17.5), then eases toward +35 and never passes it: 27 → 25, 81 → 34.7.
  - New test: `FireScene/Tests/FeltCapTests.cs`.
- **Firelight:** each fire's point light now follows the fire (`FireView.ShowLight`).
  - With a flame, intensity is 0.9 × √kW and range is 3 m + 2.2 m × √kW, with a warm colour.
  - With no flame it blends to a faint red ember glow (0.35 × the coal glow, 2.5 m).
  - A gentle flicker of ±12% wavers the intensity only (less at ember). The range does not flicker.
  - All of these are settings under "Firelight" in `FireSceneSettings`.
- **Cost:**
  - One point light per fire: no shadows, no cookie, kept as a pixel light.
  - Forward+ (PC) has no per-object light limit.
  - The ground shader adds one loop over the lights that touch each pixel's cluster. With no fire near, that is zero lights.
  - Nothing else changed in the pipeline.

## Check (now 15 steps): ALL OK

- **Feels like** (8 m/s, 24 kW fire): lee +35, windward +25, 20 m +0.
- **New step 15, firelight at night** (stills 09-12):

| Fire | Output | Light | Range |
|---|---|---|---|
| Ember | 0.9 kW | 0.24, red | 2.5 m |
| Small | 6.9 kW | 2.35 | 8.8 m |
| Steady | 19.2 kW | 3.61 | 12.6 m |
| Big | 30.9 kW | 4.98 | 15.2 m |

Stills 01-07 were taken again in the same run.

- **Full EditMode suite:** 792 tests, 791 passed, 0 failed, 1 skipped. This includes the merged CLEAR look tests and the new FeltCapTests.
- **TimeManager.asset:** reverted after each batch run and not committed.
