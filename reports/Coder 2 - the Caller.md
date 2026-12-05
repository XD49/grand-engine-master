# Coder 2 - the Caller (E3e, working name)

Coder 2, Sat 5 Dec 2026. Branch `coder2/caller`, cut from `coder2/turret-fire` (which has evo-ammo with 1 bar = 1 clip). **Not merged.** The sha is in the mail to the Lead. The rules are the spec's (`reports/explore/Systems - Fight specs E3 ammo turrets v01.md` §7). The grey box follows the LD's s0 (`reports/explore/LD - Caller and ranged raider s0 v01.md`).

## What it does
- **A new raider in the plain-data Raider sim:** `Raider.caller`, plus `CallerTick`. It has 12 hp, no plate, and walks at 3 m/s.
- **Walk:** it heads for its plant spot. When the player is within 10 m it circles round them and backs off, so it doesn't walk into you.
- **Plant spot:** on its bearing from the engine, it plants 12 m outside the outermost building. That means the engine's edge, or any building within 10 m of the line.
  - It's then pushed out until it's 2 m beyond every turret's range (turret range 18 + 2 = 20 m), so turrets don't solve it.
  - It re-picks the spot every second, so new walls and turrets count.
- **Call:** it plants for 6 s and can't move. It takes x1.5 damage while calling.
- **Killed before its call is done:** the next raid is x0.9 points.
- **Call done:**
  - the next raid is x1.25 points, capped at x1.5;
  - 12 Swarmlings come at once from its front;
  - it walks back out, and can call again after 30 s.
- **The raid hook (Fight.cs):**
  - `Fight.CallerNext` multiplies the next raid's points at the top of `StartRaid`, so it also feeds evolution A, and is then reset to 1.
  - A RAID note line says what happened.
- **Live raids: OFF.** `caller_in_raids` 0. With it set to 1, Callers come from raid `caller_from_raid` (2): 1 a raid, 2 after `caller_two_after_min` (60). Each costs `caller_points` (4) of the raid's Siphon points.
- **Telemetry:**
  - `caller_plant` (distance from the base, distance to the player)
  - `caller_call_done` (next mult, swarm)
  - `caller_killed` (time into the call, state, next mult)
  - `caller_raid_mult`

## Grey box and tell (Gleaner.cs view)
- **Body:** a thin upright body on 3 legs, with a flared horn (bell) on its back.
  - Walking: the horn lies back 35 deg.
  - Calling: the legs splay and the horn stands straight up.
- **The call tell:**
  - The bell rim and the chest core glow amber, brighter and faster-pulsing as the call goes on (x1 to x4 over the call).
  - An amber ring (r 1.6 m) lights on the ground.
  - A rising grey-box howl plays (170 to 520 Hz over 6 s, 3D, full to 15 m, heard to 60 m). It's made in code; **Sound should replace it.**

## Fight Gym F2
- **A "caller" row in the raider pen:** 1@25, 1@40, 3@40, and "next x1" (it resets the multiplier).
- **A status line:** the next raid's multiplier, plus each Caller's state (walking, or CALLING with the seconds left).

## Knobs (knobs.csv rows at the end)
`caller_hp` 12, `caller_speed` 3, `caller_keepaway_m` 10, `caller_plant_out_m` 12, `caller_turret_clear_m` 2, `caller_call_s` 6, `caller_call_dmg_mult` 1.5, `caller_kill_next_mult` 0.9, `caller_done_next_mult` 1.25, `caller_bonus_cap` 1.5, `caller_now_swarm` 12, `caller_recall_s` 30, `caller_in_raids` 0, `caller_from_raid` 2, `caller_two_after_min` 60, `caller_points` 4, `caller_glow` 3, `caller_howl_vol` 1.2.

## Checks (Play mode, editor)
| Check | Result |
|---|---|
| Spawned 45 m out | plant spot 35.5 m from the engine centre (engine edge 23.5 + 12); it planted there |
| Full call | it lasted 6.0 s, with the howl playing and the ring on; next raid x1.25; 12 Swarmlings came; it then walked back (6 m in 2 s) |
| Killed 3 s into the call | a 1-damage round does 1 while walking and 1.5 while calling; next raid x0.90; no Swarmlings |
| A turret 4 m inside the spot | the spot moved from 35.5 to 51.6 m, 20.1 m from the turret (needs 20) |
| Player standing 13 m out on its path | it came no closer than 10.0 m and still planted |
| Edit-mode tests | 49 passed, 1 skipped |
| Caller older than `caller_leave_s` | it walked home and left (Escape); no raider left behind |
| bot20, `ammo_endless=1` (Callers off) | golden: 12 ships, 0 flameouts, 0 meltdowns, raid held 13/13 |
| bot20, `ammo_endless=1 caller_in_raids=1` | 12 ships, 0 flameouts, 0 meltdowns, raid 1 held (12 of 13 killed, 1 got away, 2 ore). **No Caller spawned:** only 1 raid in 20 min, and they start at raid 2 |

## Not done / notes
- **Not in live raids** (as asked). The `caller_in_raids` path (spawn with the raid, points cost) has only had the bot run below.
- **The bot doesn't hunt Callers.** The spec's bot rule ("a Caller calling within 40 m becomes the top target") is BotPlayer, Coder 1's file. Until then the bot kills a Caller only by chance.
- **If the player stands on the plant spot, the Caller circles and never plants.** It doesn't pick another spot yet. We'd need a playtest to say if that's an exploit.
- **The howl is a code-made stand-in.** Art/VFX should make the glow louder; the LD says the Caller is only ~25 px tall at 25 m.
- **Leaving, so a live raid can end:** a Caller that has made `caller_calls_max` (2) calls, or is older than `caller_leave_s` (150) and isn't calling, walks back out and leaves.
- **No grown Callers** (the spec doesn't ask for them).

## Also on this branch: the turret rules (spec E3 §9)
- **Raiders treat a turret as solid** (`Gleaner.Solid`).
- **The Knocker goes for a turret first:** the nearest live turret within `knocker_turret_m` (40). It smashes it for `knocker_turret_dmg` (10, x the grown multiplier) every swing (1.4 s), so a 60 hp turret lasts about 8 s.
- **Both match Coder 1's Turret by type name (`"Turret"`).** They compile without Turret.cs and switch on once it lands. **Not tested yet:** there's no Turret to test against until then.
- New knob rows: `caller_calls_max` 2, `caller_leave_s` 150, `knocker_turret_m` 40, `knocker_turret_dmg` 10.
- **Not played by a human.**

## Files
`Raider.cs`, `Gleaner.cs`, `Fight.cs`, `FightGym.cs`, `TurretFire.cs` (turret spots for the plant rule), `knobs.csv` (rows at the end). No shared files.
