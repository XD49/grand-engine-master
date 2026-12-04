# Sound: check against home brief 10 (world-scale rules), 2026-12-04

## What I understand (5 lines)
1. **Rules 1-3, sounds come from the sim:** a sound is the view of a sim event (a ship, a steal, a kill, a jam, a heat level), played only near a listener. Nothing makes sound by being polled every frame, and there are no per-item sounds outside the instanced view.
2. **Rule 3, idle is silent:** a sleeping machine plays nothing. Factory sound is a few loops per group of machines near the player, not one emitter per building.
3. **Rule 4, far away:** nothing is heard from far away except as a rule result, for example a raid report cue. A real 3D enemy sound exists only inside a player's active zone, so every audible range must fit inside that zone.
4. **Rule 6, co-op:** every mix decision is made on each player's own machine:
   - ducking, the fight duck, the wind dip, the low-health muffle and the down/death fade;
   - the raid-warning side (relative to that listener);
   - the rev game and shift cue, which only the player at the lever hears.
5. **Rules 7-10:** levels are judged from third-person eye height. Iso build mode uses the same mix. Long distances mean the travel sounds (tractor, rail) are needed early. No dense content in the far rings, so the rings need **ambient beds, not one-off placed sounds**.

## Sound designs that break a rule, and fixes (all keep the feel)
| Design (status) | Rule | Fix |
|---|---|---|
| "In a fight the factory drops 8 dB" (Locked duck) and "To arms" | 6 | **Keep the number. Make it per player:** each client ducks its own factory bus when *that* player is in fight mode. No global fight state. |
| Raid warning (DECIDED): flat 3D on the raid side, plus the game's WindDip | 4, 6 | Each client plays it locally from the sim's raid event, panned to the side **relative to that player**, and dips only its own wind. A raid on a **far outpost** gets no warning sound: it gets a short report cue on that player's HUD (a screen sound, -14). Needs a new UI cue later. |
| Engine voice, rev game, shift cue (Locked -4 dB) | 6 | The lever player hears the full voice plus the shift cues. Other players hear the engine as a 3D world sound driven by the sim's revs and heat, with **no shift cues**. |
| Meltdown / seized face: "factory loops cut out one by one" (Loop list, Seizer arc on hold) | 1, 3 | Drive it from the **zone's** state (one loop per machine group), not from each building. Play it only if a player is in range. |
| Knocker steps heard to 60 m; Seizer far beats to ~120 m (on hold) | 4 | Clamp every audible range to the active-zone radius (Systems/Coder to name it). The Seizer "tease" (far beats when nest 2 falls) is a scripted local sound per player, so it is fine. |
| Nest sound from outside (DECIDED clip) | 4 | Play it only when the nest's zone is active near a player. A nest far away is silent and stays a rule (pressure). |
| Down/death "all sound falls away" | 6 | Per player only. The other players' mix is unchanged. |

**Nothing found that is per item or per building every tick.** Shift and belt clinks are already pooled view-only (Coder 1's DrillView), and steals and kills fire on events.

**Needs the director: none.** The Locked numbers stay the same; only *who hears it* changes. The one new piece is the far-raid report cue (UI plus Sound), which is new, so it is PROPOSED.
