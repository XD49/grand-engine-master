# Sound: Loop sound list (Milestone 1, task #4)

Scope: only the moments in the first playable loop (build, feed the engine, raid, defend in third person, repair, upgrade, reward). Everything else stays in `Sound - sound list v0.md`. Music is paused. All sounds are **synth** (ours, no licence work) unless marked dl. No sounds are made yet; this list says what to make and in what order.

Words used: **Priority** P1 = the loop is not readable or fun without it, P2 = clearly improves feel, P3 = polish. **Length** is the one-shot length, or "loop". **Today** = what plays now.
Names follow `Studio - Locked.md` (renamed 2026-12-02): Siphon (steals ore), Glowplug (hunts the Driver), Knocker, Driver, Noise (raid meter), Power Stroke (the call-down; "strike" now means only the drill roll), Pry bar, the Blow-by (smoke-front raids), Crude. Casino rule: no coins, chime runs, jingles or cheers (see card snd-bells).

## 1. Raid (the alarm and the approach)
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Raid tell (5 to 8 s before it lands, SD-008) | Engine note flattens half a tone, low horn felt more than heard, plus the Blow-by: a low rolling smoke-front roar from the side it will hit (R3, rolling bank) | 5 to 8 s, rises | P1 | none |
| Raid lands / raid start | One heavy hit and the horn cuts; the swarm bed starts | 1.2 s | P1 | none |
| Raid over (all dead) | Swarm bed fades, horn gone, engine note returns to normal, one low exhale | 2 s | P2 | none |
| Breach start / waves (3 waves) | A short horn per wave, each one a little higher | 1 s each | P2 | none |
| Switch to third person (H) | Factory sounds drop to a muffled bed, boots and breath come in | 0.5 s fade | P1 | none |
| Switch back to build mode | Reverse of the above | 0.5 s | P2 | none |

## 2. The Driver's gun and Power Strokes
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Gun shot (10 shots/s, sys-fight-numbers-v1) | Short mechanical clack plus bang, dry, no laser; 4 variants and random pitch of plus or minus 3% so a stream does not machine-gun-repeat | 0.12 s | P1 | none |
| Gun no-ammo / cannot shoot | Dull click | 0.1 s | P3 | none |
| Tracer / bullet whip | Tiny whistle past the camera | 0.1 s | P3 | none |
| Rev for a call-down (rev-and-shift, locked) | Uses the engine voice itself; the shift clunk and its quality stack set the Power Stroke | per shift | P1 | exists (shift sounds, to be re-made without bells) |
| Power Stroke in flight | Jet shriek overhead, low and rising | 2 s | P1 | none |
| Power Stroke impact | Deep explosion with a debris tail; small, medium, large by shift quality | 1.5 to 3 s | P1 | none |
| Power Stroke ready (stored up to 3) | Soft ratchet tick as a charge loads, no bell | 0.2 s | P2 | none |

## 3. Hits and damage
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Bullet hits a Siphon | Wet-metal splat, short, 4 variants | 0.15 s | P1 | none |
| Siphon dies | Slightly bigger splat plus hiss; plays clearly even in a crowd, rate-limited so 20 deaths in a second do not turn to noise | 0.3 s | P1 | none |
| Glowplug pounce tell (0.5 s crouch and glow) | Rising glow-plug whine and a hiss, sharp enough to hear in a swarm; the cue to sidestep | 0.5 s | P1 | none |
| Glowplug leap / misses and is stuck (1.5 s) | Short lunge whoosh; on a miss a scrape and a sputter while it is stuck | 0.3 / 1.5 s | P1 | none |
| Glowplug hit / dies | Hot-metal tick-splat; dies with a fizzle as its glow goes out | 0.15 / 0.4 s | P1 | none |
| Knocker hit (armoured spot) | Heavy clang; weak spot hit is a duller crunch (tells the player where to aim, SD-007) | 0.25 s | P1 | none |
| Knocker dies | Long groan, collapsing metal, low thump | 1.2 s | P1 | none |
| Siphon bites the engine (0.5% integrity) | Metal crack on the engine body, plus a short rise of the engine's clatter | 0.3 s | P1 | none |
| Driver takes damage | Dull body thud, filter dips for 0.3 s | 0.3 s | P1 | none |
| Driver down / spill (death is a rescue mission, SD-009) | Everything muffles, a long low tone, heartbeat of the engine | 2 s | P2 | none |
| Building damaged / destroyed | Crunch; destroyed adds a short debris tail | 0.4 / 1 s | P2 | none |

## 4. Enemies (must be readable by ear: HD2 lesson)
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Siphon swarm bed | Chitter and scrape that grows with count and moves toward the side; the thing the player hears before seeing | loop, follows count | P1 | none |
| Siphon close | Individual scuttle and hiss within 8 m | loop | P2 | none |
| Knocker arrival | A footstep thud you feel; a low groan so a Knocker is never silent | 1 s, then every step | P1 | none |
| Pack on a loot pile (they hunt piles, SD-009) | Rummage and scrape at the pile | loop | P3 | none |

## 5. Engine under load (the tending half, always on)
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Engine idle and revs | Draft 1 engine voice; stays the lead in the mix | loop | P1 | exists |
| Engine strain in a raid | Engine voice gets rougher as integrity falls (more clatter, a missed pulse now and then, a little flutter) | follows integrity | P1 | none |
| Engine hurt warning (integrity low) | A flat metal clank, not a siren, every 4 s while low | 0.4 s | P2 | none |
| Stall in a raid | Revs fall, one last cough, cooling ticks | 2 s | P1 | placeholder (v0 plan) |
| Green zone ticks / shift clunk | As Draft 1 (relay ticks, gear sound); gear files to be replaced (licence) | 0.2 s | P1 | exists, licence unknown |
| Meltdown | Pitch collapse, metal shriek, flat bang, power hum drops, cooling ticks | 3 s | P1 | none |
| Blackout (25 s, after meltdown) | Factory loops cut one by one; silence under the engine's last ticks; power returns with a rising hum | 1 s in and out | P2 | none |

## 6. Building and repair
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Build ghost snaps to grid | Tiny soft tick | 0.05 s | P2 | none |
| Place building | Heavy clunk, 3 pitch variants by building size | 0.35 s | P1 | none |
| Place belt (drag) | Quick light taps, one per tile, rate-limited | 0.05 s | P2 | none |
| Remove building | Short rip and drop | 0.3 s | P2 | none |
| Invalid placement | Dull flat buzz | 0.15 s | P2 | none |
| Repair (hold) | Hammer taps and a welding hiss; engine integrity rises with a faint rising pitch | loop | P1 | none |
| Repair done | One firm hammer hit | 0.3 s | P2 | none |
| Upgrade applied / tech unlocked | Deep struck-steel gong, then the engine swells for a second | 1.5 s | P1 | none |
| Open and close window | Short slide | 0.15 s | P3 | none |
| UI click / hover | Dry relay tick | 0.05 s | P3 | none |

## 7. Factory background (heard all session)
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Machine hum in power field | Hum pitched from the engine rpm, so the base breathes with the engine | loop | P2 | none |
| Belts | Low rattle, rises with belt speed, max 4 voices with distance fade | loop | P2 | none |
| Drill | Steady chug, pitch by tier | loop | P2 | none |
| Smelting queue bar out | Hiss and clank per bar | 0.3 s | P3 | none |

## 8. Rewards (no bells)
| Moment | What it is | Length | Priority | Today |
|---|---|---|---|---|
| Good shift | Engine bang plus short steel clang | 0.5 s | P1 | bell + bang (licence unknown) |
| Perfect shift, streak tiers | Bigger bang, whine swell, a layer added per tier (crackle, flame, roar) | 1 s | P1 | recorded stinger (licence unknown) |
| Ship / beam | Held breath, heavy release, bass tail; sized by gears | 2 to 4 s | P1 | none |
| Raid loot drop appears | Short dull clank of metal landing | 0.3 s | P2 | none |
| Loot pickup | Soft clink, pitch by item | 0.15 s | P3 | none |
| Missed shift | Dead thud, grinding teeth | 0.4 s | P1 | recorded fail (licence unknown) |

## 9. Build order for the first placeholder pass (task #9, build B)
1. Gun shot, hit and death splats, Knocker groan and hit (the fight must read by ear).
2. Raid tell, swarm bed and raid-over, third-person switch.
3. Engine strain, bite crack, stall, meltdown.
4. Place building, repair loop, upgrade gong.
5. Power Stroke in flight and impact.
6. Good shift, perfect shift and miss re-made without bells (after the snd-bells answer).
The factory background (section 7) and all P3 items wait until the loop is playable.

## 10. Mix notes for the loop
- Director (2026-12-01): the engine sits low and is always present; ignition is the one loud engine moment; going cold must be heard at once (hum stops or sags, cough, cooling ticks). Reference 0 dB = ignition; idle about -18, running about -14, gun and enemies about -8, Power Strokes and meltdown up to +2 (short). See the Rule card.
- Fight mode ducks Factory sounds by 8 dB and raises Combat.
- Max voices for hits and splats is 8, with the oldest dropped, so a swarm cannot clip the mix.
- Every repeating sound has at least 3 variants and random pitch of plus or minus 3%.
- Everything lives in the mixer groups proposed in the research report, section 6. Setup waits for the Lead's go.

## 11. Open items
- Which moments Systems wants in the first playable loop page (Loop v1) may add or remove rows; I'll update once `Systems - Loop v1.md` exists.
- Names updated to the locked list on 2026-12-02 (Siphon, Glowplug, Knocker, Driver, Power Stroke, Blow-by).
