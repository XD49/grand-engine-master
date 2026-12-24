# SND-FORM-1: one sound, one clip, one picture

**Version 2, after the Checker's notes.** The director chose this form on 24 Dec. No new sound was made. The sound in every clip is the same as in version 1.

**Changed:** the lines of `raid_02`, `raid_03`, `raid_04` and the two burning clips. Four more stand-ins are marked. The test's own text is cropped out. Every game still says that it is a test still, and where the HUD shows signs his world does not have, the clip says that too.

**First card:** `raid_01` to `raid_07`, 7 sounds as 11 clips. The Lead put it on the board as snd-raid-2. States and vehicles wait for his answer.

**57 sounds as 76 clips,** 3 to 8 s each. 19 sounds have an OLD and a NEW clip, always as two files.
Each clip shows the moment, the name of the sound and one line: "You hear this when ...". A white line shows where in the sound he is.

**See all of them:** open `D:\Game Dev\Dopamine Factory\reports\sound\snd-form-1\clips\index.html` on the home PC. Old and new stand side by side.
**First one to look at:** `raid_03_the_core_beats_early__OLD.mp4`, then `__NEW`. If he does not understand this pair, the form is still wrong.

![All 57 pictures](overview.jpg)

## Weak points first

1. **Nobody has listened to the clips.** I checked length, level, format and one frame of each.
2. **76 clips are far too many for him at once.** One card at a time.
3. **They are stills, not footage.** I found no recent game footage of these moments. A still does not show him why the sound comes at that second.
4. **18 sounds have no picture of their moment.** They carry a stand-in, and the clip says so. See the list below.
5. **15 sounds show a Blender picture of Art's, not the game.** The clip says so too.
6. **The loudness is not the game's.** I raised each sound so it can be heard on a phone. Old and new of one sound were raised by the same amount, so that difference is true.
7. **There is no wind, fire or fighting around them.** Many are harder to hear in the game.
8. **Six sounds are longer than 8 s and are cut with a fade:** the two old beats, the old "You got away", "The machines leave", and the stops of the crawler and the truck. The old ones run on for 9 to 18 s in the game.
9. **"A new wave comes" is the same sound twice.** Only the distance differs. The old clip is almost silent, and that was the fault. I left out the first 3 s, where hardly anything is heard.
10. **"Old" for the body sounds means my first set,** the one he said sounds like different people. The game has never played it.
11. **Five body sounds did not change** between the two sets: wet, dry, oil gone, out of the wind, back in the wind. They have one clip.
12. **The burning sound says more than the game does.** I made it for clothes that catch fire, and for snow that puts them out. In the game the sign only means that he stands too close to a fire. The line on the clip is now true, but the sound may be too strong for it. Listen for that before `state_01` goes on a card.
13. **`raid_09` and `raid_15` still share one picture.** Only the name and the line tell them apart.
14. **The clips are on this PC only.** They are kept out of git, so nobody sees them on another machine.

## My pick

**Let him judge sound in the game when he can.** A sound is only right or wrong at its moment. A card can only ask "do you understand it". The states are the weakest on a card: 27 clips of breath and cloth without a moment.

## What it takes to hear them in the game

I read the code only. I ran nothing in Unity. 56 of the 57 sounds are new to the game. "Your fire burns well" is in it already.

| | Sounds | What a coder must do |
|---|---|---|
| **Sleeper world, small job** | **24** | see A, B and C |
| Vehicle test scene | 19 | nothing new, see D |
| Must wait for a rule or a model | 13 | see E |

**A. The raid, 11 sounds, 14 files.** On `survival/sleeper-1`, nearly all in `SwarmSleeper.cs`. Core beats early and late, ice off, core in hand, wave and "you got away" replace a sound that already plays there. The two melting loops and the prying are new lines. The two machine answers need a small change in `SwarmLife.cs`. The wiring is in SND-RAID-1 and SND-RUN-1.

**B. The body, 12 sounds, 20 files.** Burnt by a fire, frostbite, wet, too heavy, warmed, sheltered, each on and off. `HudBody.cs` on `survival/hud-sleeper-1` already decides when each sign comes and goes. The sound can play at the same point. **That branch must be merged into the sleeper world first.**

**C. Calm air, 1 sound, 1 file.** It takes the place of `wind_light_loop`.

**D. Vehicles, 19 sounds.** Coder 4 has wired them on `coder4/veh-1`, scene `Survival_VehiclePlay`. Their report says the sound test passed on the second try. The first try was red, and the cause is not proven. The director could hear them there today. There are no vehicles in the sleeper world.

**E. These must wait:**

| Sounds | Wait for |
|---|---|
| 3 ice steps | Art's four ice models in the game. Without them he hears ice fall and sees nothing |
| The machines leave | the Watcher's raid. It is switched off by default, and only then do machines walk away |
| Your fire is dying | a count of the minutes until the last flame |
| Wind blows, snow blows past | the wind that grows with height |
| 2 coat sounds | that wind, and the rule for what clothes keep out |
| Oil on and off | oil on his clothes. The game has none |
| Eaten, meal wears off | food in the sleeper world. It is only in the playground |

**I would order A first, alone.** It is one job, almost in one file, in the loop he already found fun. He then hears 11 sounds at their real moments in one raid. B follows when the HUD is merged.

**One switch would help him:** a key in the test panel for old and new raid sounds. Then he hears the difference in the same raid. It must not be an Alt key.

## Moments with no picture

| Moment | What stands in |
|---|---|
| Prying the core out | he stands in front of it |
| The machines leave | they still stand there |
| You got away | a man alone in the fog, the core cannot be seen |
| A machine answers, far | the same picture, no machine in sight |
| The fire burns you, and stops | a man by a fire who is not hurt, and a man in the snow |
| Back in the wind | the wreck he came out of |
| The wind blows | a slope |
| Your clothes get wet | on the lake, still dry |
| Oil on your clothes, the oil is gone | a man in the snow |
| Your pack is light enough again | the pack is still too heavy |
| The meal wears off | the meal still works |
| Hauling sled: starts, runs, stops | the small sled |
| Coat lifts, coat flaps | cloth on a pole |

"All the ice comes off" shows the moment before, in Blender.
Every body clip also shows the state's own sign from UI-SIGNS-1, struck through when the state ends.

## All clips

Folder: `D:\Game Dev\Dopamine Factory\reports\sound\snd-form-1\clips\`. Each is an `.mp4`, with the bare sound as `.wav` beside it. The board plays video from `studio-board/board2/vid/`, which git also ignores. I put nothing there.

### The raid (snd-raid-1, with the ice steps and the run, which are not on the board yet)

| Name | You hear this when | Picture | Clip |
|---|---|---|---|
| Ice melts, slowly | your fire has just begun to thaw the sleeping machine | Blender picture, not the game | `raid_01_ice_melts_slowly` |
| Ice melts, fast | a quarter of the ice is gone. It goes on until the end | Blender picture, not the game | `raid_02_ice_melts_fast` |
| The core beats, early | the core in the ice calls the machines, in the first half of the thaw | Test still with the new HUD, which is not in your world yet | `raid_03_the_core_beats_early` OLD and NEW |
| The core beats, late | the core calls the machines, in the last half of the thaw | Test still. The HUD and the words on the fire are not in your world yet | `raid_04_the_core_beats_late` OLD and NEW |
| All the ice comes off | the core is free and the blast throws the machines back | Blender picture, not the game: the moment before | `raid_05_all_the_ice_comes_off` OLD and NEW |
| Prying the core out | you hold the key and pull at the core | Stand-in picture: he does not pull yet. The HUD and the words are not in your world yet | `raid_06_prying_the_core_out` |
| The core is in your hands | the core comes out | Test still from the game | `raid_07_the_core_is_in_your_hands` OLD and NEW |
| A new wave comes | more machines come out of the fog | Test still from the game. Old and new are the same sound. Old is placed 42 m away, new 20 m | `raid_08_a_new_wave_comes` OLD and NEW |
| You got away | you have run 150 m with the core and they have lost you | Stand-in picture: you cannot see the core on him | `raid_09_you_got_away` OLD and NEW |
| The machines leave | they give up and walk off | Stand-in picture: they still stand here | `raid_10_the_machines_leave` |
| First ice falls | a quarter of the ice is gone | Blender picture, not the game | `raid_11_first_ice_falls` |
| More ice falls | half of the ice is gone | Blender picture, not the game | `raid_12_more_ice_falls` |
| Last big piece falls | three quarters of the ice is gone | Blender picture, not the game | `raid_13_last_big_piece_falls` |
| A machine answers, near | you carry the core, it beats, and a machine within 40 m hears it | Test still from the game | `raid_14_a_machine_answers_near` OLD and NEW |
| A machine answers, far | you carry the core, it beats, and a machine far off in the fog hears it | Stand-in picture: the machine cannot be seen | `raid_15_a_machine_answers_far` |

### What happens to his body (snd-state-2)

| Name | You hear this when | Picture | Clip |
|---|---|---|---|
| The fire burns you | you stand too close to a fire and lose health | Stand-in picture: he is not hurt here. The HUD is not in your world yet | `state_01a_the_fire_burns_you` OLD and NEW |
| The fire stops burning you | you have stepped away from the fire | Stand-in picture: a man away from any fire | `state_01b_the_fire_stops_burning_you` OLD and NEW |
| The cold starts to hurt | your warmth is empty and you lose health | Test still. The HUD is not in your world yet. Night, picture made brighter | `state_02a_the_cold_starts_to_hurt` OLD and NEW |
| The cold stops hurting | your warmth comes back | Test still. The HUD and the words on the fire are not in your world yet | `state_02b_the_cold_stops_hurting` OLD and NEW |
| Your clothes get wet | you have been in water | Stand-in picture: on the lake, still dry | `state_03a_your_clothes_get_wet` |
| Your clothes are dry | the fire has dried you | Test still. The HUD and the words on the fire are not in your world yet | `state_03b_your_clothes_are_dry` |
| Oil on your clothes | you stand in oil. A flame would now set you on fire | Stand-in picture: no picture with oil exists | `state_04a_oil_on_your_clothes` OLD and NEW |
| The oil is gone | the oil has worn off, after 90 seconds | Stand-in picture: no picture with oil exists | `state_04b_the_oil_is_gone` |
| Your pack is too heavy | you pick up more than you can carry | Playground, not the real world | `state_05a_your_pack_is_too_heavy` OLD and NEW |
| Your pack is light enough again | you put something down | Stand-in picture: the pack is still too heavy here | `state_05b_your_pack_is_light_enough_again` OLD and NEW |
| The fire warms you | you step close to a fire | Test still. The HUD and the words on the fire are not in your world yet | `state_06a_the_fire_warms_you` OLD and NEW |
| The fire no longer warms you | you walk away or the fire dies | Test still from the game | `state_06b_the_fire_no_longer_warms_you` OLD and NEW |
| Out of the wind | you step behind or into something that stops the wind | Test still from the game | `state_07a_out_of_the_wind` |
| Back in the wind | you step out again | Stand-in picture: the wreck he came out of | `state_07b_back_in_the_wind` |
| You have eaten | you finish a meal | Playground, not the real world | `state_08a_you_have_eaten` OLD and NEW |
| The meal wears off | the strength from your meal ends | Stand-in picture: the meal still works here | `state_08b_the_meal_wears_off` OLD and NEW |

### Vehicles (snd-veh-1)

| Name | You hear this when | Picture | Clip |
|---|---|---|---|
| Small sled: starts | you start the engine | Blender picture, not the game | `veh_11_small_sled_starts` |
| Small sled: stands and runs | the engine runs but you do not drive | Blender picture, not the game | `veh_12_small_sled_stands_and_runs` |
| Small sled: pulls hard | you drive uphill or in deep snow | Grey test place, not the real world | `veh_13_small_sled_pulls_hard` |
| Small sled: stops | you turn the engine off | Blender picture, not the game | `veh_14_small_sled_stops` |
| Hauling sled: starts | you start the engine | Stand-in picture: the small sled in Blender | `veh_21_hauling_sled_starts` |
| Hauling sled: stands and runs | the engine runs but you do not drive | Stand-in picture: the small sled in Blender | `veh_22_hauling_sled_stands_and_runs` |
| Hauling sled: pulls hard | you drive uphill or in deep snow | Grey test place, not the real world | `veh_23_hauling_sled_pulls_hard` |
| Hauling sled: stops | you turn the engine off | Stand-in picture: the small sled in Blender | `veh_24_hauling_sled_stops` |
| Crawler: starts | you start the engine | Blender picture, not the game | `veh_31_crawler_starts` |
| Crawler: stands and runs | the engine runs but you do not drive | Blender picture, not the game | `veh_32_crawler_stands_and_runs` |
| Crawler: pulls hard | you drive uphill or in deep snow | Grey test place, not the real world | `veh_33_crawler_pulls_hard` |
| Crawler: stops | you turn the engine off | Blender picture, not the game | `veh_34_crawler_stops` |
| Truck: starts | you start the engine | Blender picture, not the game | `veh_41_truck_starts` |
| Truck: stands and runs | the engine runs but you do not drive | Blender picture, not the game | `veh_42_truck_stands_and_runs` |
| Truck: pulls hard | you drive uphill or in deep snow | Grey test place, not the real world | `veh_43_truck_pulls_hard` |
| Truck: stops | you turn the engine off | Blender picture, not the game | `veh_44_truck_stops` |
| Sledge on hard snow | you pull a sledge over firm snow | Grey test place, not the real world | `veh_51_sledge_on_hard_snow` |
| Sledge in loose snow | you pull a sledge through soft snow | Grey test place, not the real world | `veh_52_sledge_in_loose_snow` |
| Tracks | a sled or the crawler moves | Grey test place, not the real world | `veh_53_tracks` |

### Fire (not on the board yet)

| Name | You hear this when | Picture | Clip |
|---|---|---|---|
| Your fire burns well | your fire has enough wood | Test still. The HUD and the words on the fire are not in your world yet. The sound the game has today | `fire_01_your_fire_burns_well` |
| Your fire is dying | your fire will soon be out | Test still from the game | `fire_02_your_fire_is_dying` |

### Wind and coat (not on the board yet)

| Name | You hear this when | Picture | Clip |
|---|---|---|---|
| Calm air | you are low down on a normal day | Test still from the game | `wind_01_calm_air` OLD and NEW |
| The wind blows | you are high up | Stand-in picture: a slope, you cannot see the wind | `wind_02_the_wind_blows` |
| Snow blows past | you are high up, in strong wind | Test still. The HUD is not in your world yet | `wind_03_snow_blows_past` |
| Your coat lifts now and then | the wind can almost get through your clothes | Stand-in picture: cloth on a pole, not his coat | `wind_04_your_coat_lifts_now_and_then` |
| Your coat flaps without rest | the wind gets through your clothes. Turn back or warm up | Stand-in picture: cloth on a pole, not his coat | `wind_05_your_coat_flaps_without_rest` |

Left out: the extra versions of the same sound (`_02`, `_03`). He should judge one of each.

## Checked and not checked

- All 76: between 3 and 8 s, 1280 x 720, H.264 and AAC, no clipping. 11 MB together.
- I looked at one frame of every clip in a sheet.
- Not checked: how any of them sounds, how they play on the board or on his phone, and everything about Unity beyond reading the code.
