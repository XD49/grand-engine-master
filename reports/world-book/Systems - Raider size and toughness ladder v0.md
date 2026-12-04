# Raider size and toughness ladder v0 (Systems)
office-Systems, 2026-12-02. World Book job from the director: the raiders are too small. Keep the Glowplug's shape, make it bigger, and build a size + toughness ladder like Helldivers (small chaff → medium → heavy → giant, much bigger than a human).
**Everything here is PROPOSED.** Locked fight numbers (sys-fight-numbers-v1) stay as they are until the director picks.

---

## 1. What Helldivers 2 does (Terminid bugs)
These are from general knowledge of the game, not a data sheet. The sizes are rough, and the shape of the ladder matters more than the exact numbers.

| Rung | Examples | Size vs a human (~1.8 m) | Toughness | How many at once | What kills it |
|---|---|---|---|---|---|
| **Chaff** | Scavenger, Hunter, Warrior | Dog-sized to human-sized | Dies to a few rifle shots; unarmoured | Dozens; packs of 4–10 from every bug hole | Any primary weapon; grenades for packs |
| **Medium** | Hive Guard, Brood Commander, Stalker | Human-sized to about 1.5× | Several mags; some front armour or a tough head | A few per patrol or breach | Medium-pen weapons, focus fire, aim for the weak part |
| **Heavy** | Charger, Impaler | About 2–3× human height, a truck in length | Heavy front armour that **blocks light guns entirely**; weak rear or legs | 1–4 per breach, more at high difficulty | Anti-tank weapon, or dodge the charge and shoot the soft rear |
| **Giant** | Bile Titan | Many times human height (a building) | Huge health, armoured; weak belly/head | 1–3, high difficulty only | Anti-tank to the weak spot, or **stratagems** (orbital, 500 kg bomb) |

**The lessons that carry over:**
1. **Each rung has its own answer.** The rifle clears chaff, a heavy weapon or flanking handles heavies, and a call-down handles giants. The ladder is a weapons puzzle as much as a health bar.
2. **Armour is the gate, not hit points.** A heavy is "tough" because your light gun *does not work* on its front. You must flank it or bring the right tool. That reads far better than a sponge.
3. **Counts fall as size rises.** Chaff come by the dozen and giants come in ones. The swarm stays overwhelming while every heavy is an event.
4. **Size is the tell.** You read the threat from the silhouette at range, before any number shows.
5. **The big ones have readable moves.** A long wind-up, a charge you can sidestep, a weak spot you can see.

## 2. Where we are today (the build)
| Raider | Size in the build (grey box) | hp (shots) | Hit | Raid points | Answer today |
|---|---|---|---|---|---|
| Master (for scale) | ~1.8 m tall | 100 hp | n/a | n/a | n/a |
| Siphon | Low four-legged, ~0.8 m (Art's grey box: 1.3 m capsule + lantern) | 3 | 25 within 8 m | 1 | Gun |
| Glowplug | ~2 m long nose to tail, ~0.8 m tall | 6 | Pounce 25, claw 12 | 2 | Gun + dodge the pounce |
| Knocker | ~1.9 m tall, 1.5 m wide (`Gleaner.cs` "Hulk") | 12 | 35; charge 30 at 6 m/s | 6 | Gun (no armour) |

- **Gun:** 1 damage per shot, 10 shots/s, 30-shot mag, 1.8 s reload, full damage to 12 m, falling to 25% at 25 m. One mag = 30 damage.
- **Power Stroke (first call-down):** 4 / 8 / 14 / 8 damage (short / clean / perfect / over-rev) × up to 1.8 power, radius 3.5–6.5 m.
- **The problem the director sees:** the Knocker is barely taller than the Master, and nothing needs anything but the gun. There is no heavy and no giant rung.

## 3. Our ladder: two options
Both keep the Glowplug's shape and the three names. Option B adds a fourth rung.

### Option A: Bigger (three rungs, scaled up) ★ pick for M1
| Rung | Raider | Size | hp | Armour | Count per raid (mid game) | Answer weapon |
|---|---|---|---|---|---|---|
| Chaff | **Siphon** | 1.3 m tall (Art's capsule) | 3 | None | 10–30 | Gun (one burst each) |
| Medium | **Glowplug** | **~2.5 m long, 1.2 m at the shoulder** | 8 | None | 2–6 | Gun + a dash on the glow tell |
| Heavy | **Knocker** | **~4 m tall, 2.5 m wide** (a wall's height) | 30 | **Front plate: gun ×0.25 from the front**, full damage from the side or back | 0–2 (after the first nest) | Flank it while it charges past, or a Power Stroke (a perfect Stroke = 25 nearly kills it) |

### Option B: Much bigger (four rungs, adds a future giant)
Same Siphon, plus:

| Rung | Raider | Size | hp | Armour | Count | Answer weapon |
|---|---|---|---|---|---|---|
| Medium | **Glowplug** | **~3 m long, 1.5 m at the shoulder** | 10 | None | 2–6 | Gun + a dash |
| Heavy | **Knocker** | **~5 m tall, 3 m wide** (looks over the wall) | 40 | Front ×0.25 | 0–2 | Flank, or a Power Stroke |
| Giant (later) | **The Seizer** (GM 05b, PROPOSED): a walking engine block | **8–10 m tall, ~5 m wide** | 300 | Armoured all over (gun ×0.1); one glowing **weak spot** (×1.0) shown after it attacks | 1 per nest, from the **second nest on**; maybe one with a late peak raid | Call-downs (Power Stroke + the airstrike the nest teaches), the gun on the weak spot |

**The Seizer (GM 05b):** it **seizes** a building or belt in reach, and that machine stops (shown as a lock) until the Seizer is hit off or killed. It is slow and heard first (the nest's missing-beat engine). Its weak spot is the **firebox door** in its chest. Hit it there, or kill the Siphons feeding it, and it slows and goes cold.
**Herald Knocker (Systems call):** the **first nest keeps its lone herald Knocker**. It is a tier 1 fight where the airstrike is first learned, and a 300 hp giant at ~10 min would be too much. From the second nest on, the Seizer guards the nest and the herald Knocker becomes its **escort**. So the first nest teaches the heavy, and later nests add the giant.

**Why A for M1:** it gives the heavy rung (armour plus flanking) at once with only knob and model changes. The giant needs new moves, a weak-spot system, call-down tuning and a camera check. That is a feature, not a retune. B's giant fits naturally as **the nest's guard** later: the nest is already "very tough, where you first learn the airstrike" (Locked).

## 4. Fit check
| Constraint | A (Knocker 4 m) | B (Knocker 5 m, giant 8–10 m) |
|---|---|---|
| **Gasket port, 25 m** | Fits easily | Giant ~5 m wide fits; two giants side by side still fit |
| **Wall, 4 m tall** | Knocker eye level = wall top: it reads as "the one that breaks the wall". Good | Knocker looks over the wall; the giant towers over it. It must **break** walls, never step over (a walkable wall comes later; stepping over would void walls) |
| **Third-person camera** (3.8 m behind, 2.2 m aiming, 60° h-FOV ≈ 36° vertical) | At a 10 m fight range you see about 3 m above your eye line: a 4 m Knocker fits in frame | A 10 m giant at 10–15 m is cut off at the top. That's fine for awe (Helldivers does the same), but its tells must be **low** (feet, the weak spot at chest height) or the camera must pull back while it's near. Camera item for Coder |
| **The engine** (49 m wide court face; the 1.5× engine) | Raiders stay small against the god's machine | A 10 m giant is still well under the engine's height: the Grand Engine stays the biggest thing on the map |
| **Buildings** (belts, chests, machines ~1–3 m) | The Knocker smashing through belts reads well | Giants stomping machines read very well, but losses hurt more. Needs a damage check |
| **Pathing / separation** | Knocker radius ~1.3 m: check gaps between buildings | Giant radius ~2.5 m: it can't use narrow gaps, so it must smash through. That's on-theme |

## 5. What changes in the locked fight numbers (PROPOSED; a card is needed)
| Number | Locked v1 | A | B |
|---|---|---|---|
| Siphon hp | 3 | 3 (same) | 3 (same) |
| Glowplug hp | 6 | 8 | 10 |
| Glowplug pounce range | 10 m | 10 m (same) | 12 m (bigger body) |
| Knocker hp | 12 | 30 | 40 |
| Knocker front armour | none | gun ×0.25 from the front 90° | same |
| Knocker hit / charge | 35 / 30 at 6 m/s | same | 40 / 35 |
| Knocker raid points | 6 | 10 (it is worth more now) | 14 |
| Giant | n/a | n/a | hp 300, gun ×0.1 except the weak spot; 1 per nest or peak raid; its own card later |
| Power Stroke damage | 4 / 8 / 14 / 8 | same | ×2 against the giant only, or the airstrike is the answer (later card) |

New knobs a Coder would need: `fight_knocker_front_mult` (0.25), `fight_knocker_front_deg` (90), a body-scale knob per raider (`fight_*_scale`), and for B `fight_giant_*`. **Bot runs at home** check the time to kill and the downed rate before anything locks.

## 6. Open points
1. **Siphon size:** the build is a low four-legger (~0.8 m), Art's grey box is a 1.3 m capsule, and ch 5 GAP 1 proposes the tall hunch. The ladder assumes 1.3 m.
2. **The Knocker at 4 m changes its lore look** ("a block with a piston arm"). The bigger body suits "built round stolen pistons". GM to check ch 5.
3. **Weak spots** are new. Today there is no weak spot and no chain blast (Kill reward K1, visual only). The front-armour idea in A is not a weak spot, just a better side, so it doesn't break K1. B's giant would need a card.
4. **Sound:** a 4–5 m Knocker suits Sound's three-knock charge tell even better (C4 in ch 11).
