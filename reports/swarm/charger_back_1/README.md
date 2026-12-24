# CHARGER-BACK-1: the charger's weak point at its back

A test switch. It is off at the start of every Play. Branch `coder4/charger-back-1`, from `survival/sleeper-1`. Nothing is merged.

## Weak points

1. **From the front, the warning before the charge is almost gone by day.** The glowing vent was that warning. With the vent at the back he sees a grey box crouch, a faint orange tint on the snow, and hears the whine (stills 1a and 1b). At night the light on the snow still shows (6b). I left that light in front on purpose.
2. **Nothing on the grey box says "shoot the back" until its back is towards him.** Then the glow is clear (3, 5). From the front there is no hint at all. I made no art.
3. **With the plain switch the glow lies for a moment.** The vent still glows as the charge goes past him, but it is shut, and shots there do 8 %. Today's front vent does the same, but there he does not see it.
4. **With the plain switch a dodge in the open does not open the back.** The vent is shut in the charge and in the 2.2 s stop after it, as today. His shot comes later, when it starts the next wind-up while still turning round.
5. **So I added a third setting that was not asked for.** The back also stays open, and glows, through the charge and the stop. It makes the charger very easy after one dodge: dead in about 1 s.
6. **Standing and shooting the front should kill the player, not the charger.** The bot needed 125 hits and was run down 5 or 6 times, 45 health each. Its health was held full. A player with 100 health dies at the third hit.
7. **Close to it, a late dive does not save him. Seen with the setting as built; the charge is the same in all three.** A hit throws him to about 5.5 m, and the next charge starts from there. A dive begun when that charge starts is too late, so he is hit again. In the trace this went on 15 times in a row. He is free for about 2.8 s between hits, so he could walk away; the bot does not. Not changed here.
8. **His breath is not tested.** The bot's stamina was filled at the start and before every dive. With the plain switch he needs 2 to 4 dodges.
9. **Only bots have played it,** alone on flat ground, with one charger and no swarm. No play in the sleeper world. A raid may give him no room to dodge.

## What the front takes with the switch on

- **8 % of a shot, always.** A rifle round does 0.8 instead of 10. It has 100 health, so 125 rounds.
- That is what the body takes today. The old spot on the brow is now plain body.
- The open back takes what the open front took: 20 a round, so 5 rounds.
- No number is changed: health, speed, charge, times and damage are as they were.

## How to play it

1. Unity menu: Survival > Swarm > Open Survival_Swarm. Press Play, then 4 for the rifle.
2. **F12** turns the test keys on. A line on the left shows the setting.
3. **\ (backslash)** steps: front (as built), back, back and open longer. It also changes chargers that already stand there.
4. **Page Up** puts a charger 35 m ahead.

Before F12 these keys do nothing. It should work in the sleeper world too, but that was not tried. The coming HUD has its own F12; the same press turns both on.

## Times, from the bot's first round to its death

| The bot | Front (as built) | Back | Back, open longer |
|---|---|---|---|
| Stands, fires at the front all the time | 7.6, 7.7 s | 27.8, 28.1 s | 27.7, 28.0 s |
| Stands, fires at the front only in the wind-up | 1.4, 6.2 s | 27.5, 30.8 s | 22.8, 27.9 s |
| Dodges in the open, fires at the back | 45.3 to 51.7 s (4 runs) | 11.0, 16.2, 18.0, 23.0 s | 0.4, 0.6, 0.7, 1.4 s |
| Dodges, and it crashes into a rock | 51.1 s; one run not dead in 90 s | 0.4, 0.4 s | 0.4, 0.5 s |

- With the plain switch the bot needed 2 to 4 charges in the open. With the third setting it needed one.
- In the row "only in the wind-up" one shot of the third setting did reach the back from the front bot, while the charger was turning.
- **The two dodge rows are not how the charger as built is played.** This bot shoots only at the back, in all three settings, and as built the weak point is in front. The fair pair is: as built, from the front, 1.4 to 7.7 s; with the plain switch, at the back after dodges, 11 to 23 s.
- **The run that was not dead** is the close loop of weak point 7. Both such runs of the void log look the same (45 rounds, 12 and 13 hits), but they were not traced. I ran the same case 16 times more to trace it: 15 ended, one did not. His body was not stuck and the gun was loaded. He was never behind it, so he never fired. An earlier version of this page said he stopped reloading; that was wrong.
- The times count from his first round. From the first wind-up the plain switch takes 15.7 to 27.7 s in the open, the third setting 5.2 to 6.1 s.

## It moves as before

| | Front | Back | Back, open longer |
|---|---|---|---|
| Wind-up | 2.41 s | 2.43 s | 2.41 s |
| Charge | 34.1 m in 2.86 s | 34.1 m in 2.82 s | 34.1 m in 2.86 s |
| Turned in the charge | 0 | 0 | 0 |

## Stills

All are from the bot run. Health and warmth were held full, magazines were endless, and stamina was filled before every dive (the black line on the pictures leaves the stamina out). The night ones have the clock set to 18:40, dusk.

| | |
|---|---|
| 1a. As built, the wind-up, his view ![](1a_front_wind_up.jpg) | 1b. Back, the same moment ![](1b_back_wind_up.jpg) |
| 2. Back, from the side (front is left) ![](2_back_wind_up_side.jpg) | 3. Back, the charge has gone past; it glows but is shut ![](3_back_gone_past.jpg) |
| 4a. Back, the stop after the charge: shut and dark ![](4a_back_stop_after.jpg) | 4b. Open longer, the same moment: open ![](4b_longer_stop_after.jpg) |
| 5. Back, stunned by a rock ![](5_back_stunned.jpg) | 6a. As built, by night ![](6a_front_night.jpg) |
| 6b. Back, by night ![](6b_back_night.jpg) | 6c. Back, by night, from behind ![](6c_back_night_behind.jpg) |

## Proof

- `gate_run2.txt`: the run quoted here. All checks ok, no exception. The test wall row was taken away for it.
- `gate_run1_void.txt`: the first run, not used. The bot's place moved between runs, next to trees, and the night part failed.
- `gate_trace_close_loop.txt`: 12 runs of the case that did not end; the last one is the loop, line by line. The other 4 of the 16 were an earlier run, all ended.
- Based on sleeper-1 at `eb6c80a9f`. It has moved on since, with the new HUD. Nothing was run on the two together.
- To run it: `SWARM_GATE_ONLY=B`, method `SwarmGate.LifeGate`, windowed.
- Not run again: the older charger checks (D1 to D4, M5).
