# Coder 3: facts for the tighter field (Lead's four questions, 12-22)

Read from the code and the three-seed measures. No rule or value changed. Sums use walking 1.7 m/s, running 2.9 m/s, shivering at warmth 45 from a full bar (55 points).

## Correction first
I told you no fire sound exists. That was wrong. Camp/LoopSfx.cs (SFX-1, Coder 4's) already plays two fire loops, see section 4.

## 1. The clock
- Confirmed: the night is 10 real minutes for 12 game hours = 50 s of play per game hour. The day is 20 minutes = 100 s per game hour.
- Set in `DayClockSettings` (One/DayClock.cs): `dayMin` 20, `nightMin` 10. The values sit in One/Settings/OneDaySettings.asset (FireScene/Settings/NightDaySettings.asset holds the same numbers for the Night scene).
- The Loop and the crash site share it: one clock on the OneRig, one asset. A longer crash night changes the Loop's night too, unless the crash start gets its own clock asset or a night-length value of its own (a small hook outside my folder).

What reads the clock length:
| Reads the clock (stretches with a longer night) | Runs on real seconds (does not stretch) |
|---|---|
| Light: dusk, dark, dawn | Cold: warmth per second = 0.104 x felt |
| Air temperature: falls along the night to the coldest at the end | Wood burning (burn speed x3 real life, wood lasts x its multiplier) |
| Snowfall and drift (game hours) | Blizzard start: 3 real minutes after the night begins for him, then 32 s of rising wind |
| Deadfall (branches dropping) | Stamina, walking, drying |
| My fire lay: "out at 22:00" is turned into play seconds by the night's length, then into piece thickness | The Watcher (real seconds) |

At 150 s per game hour (night 30 min) or 250 s (night 50 min):
- Cold per metre walked does not change. The distance numbers I sent stay true.
- He has 3 or 5 times more cold seconds to live through. Wood needed for the night rises by the same factor: CW-12's hull night used about 8 thin pieces in 10 minutes; expect 24 or 40.
- The blizzard still comes 3.5 real minutes after waking. On the clock that reads 21:24 (150 s) or 20:50 (250 s), not midnight. To keep it at midnight `duskCalmMin` must grow to 10 or 16.7 min (a value in the Night settings, shared).
- The evening air falls 3 or 5 times slower, so the first real minutes are milder than today.
- My lay picks thicker pieces by itself. "Out at 22:00" = 100 s today, 300 s or 500 s then: today 1.2 cm sticks, then roughly 2 to 3 cm. "Around midnight" = 10 or 17 min of flames: split-log size.
- The log fires that "never die" today (10 min night) do die in a 30 or 50 min night. Not measured; a split log flames about 19 min by the rule's own note before the wood-lasts multiplier.
- Dawn comes 20 or 40 real minutes later. The Loop's night also grows if the asset is shared.
- Nothing I read would crash or break. The things to re-measure are the fire lay, the blizzard time and the hull night's wood count.

## 2. A cold that bites away from a fire
Loss per second needed, walking 1.7 m/s (running 2.9 needs 1.7 times more):
| Field (shivering starts one way) | Loss per s walking | Felt needed | Against today's 1.65 |
|---|---|---|---|
| 15 m | 6.2 | about -60 | x3.8 |
| 25 m | 3.7 | about -36 | x2.3 |
| 35 to 40 m | 2.3 to 2.7 | -22 to -26 | x1.4 to x1.6 |
Today: evening felt -15 to -17 (calm, wind 0.5), blizzard -28 to -34.

The refill: a fire refills at 0.104 x the felt beside it. Today +17 at 1.3 m in the evening = +1.75/s = 45 to 100 in 31 s. Under 20 s needs +2.75/s = felt +26.5 beside the fire.

Each way, with what exists:
- Site wind (existing rule, wind chill). At air -15: wind 6 m/s feels -24.5 (loss 2.55/s, shivering at 37 m). Wind 12 feels -28, wind 20 feels -30.5. So wind gives the 35-40 m field and stops near 30 m; it cannot reach 25 or 15 m. Cost: from 5 m/s the wind strips an open fire. Measured: in the blizzard no open fire refills him (36 kW at 1.3 m: -1.2/s). Only a fire in a wreck piece's lee works; the hull place held him in CW-12. Values: `duskWindMs` and `duskCalmMin` in the Night settings (shared). A wind for the crash site only needs a small hook.
- Wet clothes from the crash (existing rule, ICE-WET-1). Fully wet feels 15 colder: evening -30, loss 3.1/s, shivering at 30 m. Setting it at waking is one value from my folder, no new rule. But it is one time only: beside a fire he is dry in about 20 s, then the field is 60 m again. While wet the fire refills him slower. It teaches "dry at the fire" once; it does not size the field.
- Lower start warmth (a value at waking, no new rule). Waking at 60 leaves 15 points: shivering at 16 m walking. One time only: after the first refill the field is 60 m again.
- Stronger fire refill (values: fuel load, where he stands). It does not make the cold bite. It is what gets the refill under 20 s. A bigger fire also burns longer and shows farther. Not measured: the felt at 1.0 m and beside a 36 kW fire; I can add it to the probe.
- What I see: the cold's own number, `zeroK` 0.104 (Fire/Cold.cs, in the Night and Loop settings assets). It scales the loss and the refill together. x2.3 gives the 25 m field (3.7/s away) and a 14 s refill (+4/s) with no other change. x3.8 gives the 15 m field and an 8 s refill. Costs: it is shared with the Loop (a crash-only number needs a small hook in the cold body, not my folder), and the blizzard gets the same factor: at x2.3 the open blizzard empties a full bar in 14 s, at x3.8 in 8 s.

Frank summary:
- 35 to 40 m: reachable with values only (wind 6 from dusk), if every fire sits in a wreck's lee.
- 25 m: weather values do not reach it. `zeroK` x2.3 does, alone.
- 15 m: only `zeroK` x3.8, and the night wind then kills in seconds. Wet and low start warmth give a 15 to 30 m first hop once, not a field.

## 3. Running
What exists:
- Stamina. `runDrainPerS` is 1.667 in the settings asset (the code note says the director asked for 6.666 = a 15 s run; the asset holds 1.667 = a 60 s run). Refill 2/s moving, 5/s resting, x2 near a fire, 2 s delay. Empty: no run until back at 30. Warmth under 50 lowers the bar's top, to 60% at warmth 0.
- Deep snow and slopes slow him and cost stamina by the metre. Carried weight over 10 kg costs 0.09 per kg per metre.
- The cold rule reads only the felt number. Running adds no cold and no heat.
- Wind chill reads the world's wind only, not his own speed.
- Wet exists only from water.

What each would do:
| | 17 m hop | 40 m hop |
|---|---|---|
| Today, run: time / stamina / warmth | 5.9 s / 10 / 9 | 13.8 s / 23 / 21 |
| Today, walk: time / warmth | 10 s / 16 | 23.5 s / 37 |
| Run drain 6.666 (a value): stamina | 39 | 92: one hop, then walking until it refills |
| Wind chill from his own speed (new rule), run / walk warmth | 13 / 20 | 31 / 47 |
| Sweat from running (new rule, on the wet rule) | not sized: needs a wetting rate | same |
- The stamina value alone makes the 40 m hop a one-shot sprint and leaves the 17 m hop nearly free. It is a shared Move value (the Loop too).
- Speed wind chill makes both ways colder but running still wins, because it halves the time.
- Nothing existing makes running cost warmth.

## 4. Fire sound
- It exists. Camp/LoopSfx.cs (SFX-1, Coder 4's; the CampRig adds it in Survival_Loop) plays `fire_small_loop` and `fire_big_loop` through Core/Sfx.cs. Volume follows the kW of the nearest burning fire: small loop up to 3 kW, crossfading to the big loop from 6 to 20 kW. Silent under 0.3 kW. `wood_catch_fire` plays when a piece catches. Placeholder recordings in Camp/Resources/Sfx.
- Limits: one fire only, the nearest. No ember sound: a glowing fire is silent. No dying sound. Loudness does not carry far by design of the placeholder (not measured).
- Not checked: that it is heard at the crash start. I have not listened; the probe runs without sound. If the crash start runs under the CampRig it is there.
- Owner: Coder 4 (Camp/LoopSfx), Sound for the recordings.
- One crackle per fire tied to flame power: a loop source per fire instead of one for the nearest, about 20 lines in LoopSfx, no new recording. An ember tick and a "going out" hiss need two new recordings from Sound.
