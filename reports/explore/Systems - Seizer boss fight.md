# The Seizer boss fight (Systems, explore)
office-Systems, 2026-12-03, night sprint. **Director: v2 "parts" DECIDED (12-03), on shape B. This v1 page is the base; v2 §3 and §7 override it. (Was: REVISE (12-03) → see `Systems - Seizer fight v2 (Bile Titan study).md`; v2 keeps everything here it doesn't change.** Built on ladder v1 (decided): the Seizer is 8–10 m tall, ~5 m wide, ~9 m long, with a high hump. It has 200 hp, takes ×0.1 everywhere except the violet firebox door (×1.0, `#A86CFF`, at chest height or lower), and guards each nest from the second one on, with the Knocker as its escort. GM's lore (05b) is that the Siphons feed it stolen fire, and it grabs what still turns and holds it still.

---

## 1. The fight in one line
A slow giant you can't outshoot from the front. You **starve it** (kill the Siphons feeding its firebox), **dodge its grab and stomp**, and **burn the violet door** with the gun and Power Strokes. If you leave it alone too long, it walks to your base and grips the engine.

## 2. Its moves
| Move | Tell (what you see/hear) | What it does | Counter | Knobs (range, default) |
|---|---|---|---|---|
| **Walk** | The missing-beat engine, heard ~40 m out | Slow; breaks what blocks it | Keep moving; it can't turn fast | `seizer_speed` 1–2.5, 1.5 m/s; `seizer_turn_dps` 30–90, 45°/s |
| **Stomp** | One leg lifts for 1.0 s, dust under the foot | 40 damage in a 3 m circle; knocks back | Step out of the circle | `seizer_stomp_dmg` 25–60, 40; `seizer_stomp_r` 2–4, 3 m; `seizer_stomp_tell_s` 0.6–1.5, 1.0; `seizer_stomp_every_s` 3–8, 4 |
| **Seize a building** | Arms swing out, hooks open | Grabs one building or belt within 4 m; it **stops** (lock icon) until the Seizer takes 20 damage or dies; after 8 s held, the building breaks | Hit it for 20 (firebox, or 200 on the plate) | `seizer_seize_m` 3–6, 4; `seizer_seize_break_dmg` 10–40, 20; `seizer_crush_s` 5–15, 8 |
| **Seize the Master** | Both arms rise and the firebox flares bright violet for 1.2 s | Grabs you if you stand within 4 m in front. Held up to its chest for up to 4 s: 12 damage/s and you can't move. **The firebox is right in front of you** | **Dodge** the grab (dash during the flare). Or, **once held, shoot the door**: you aim at it automatically, and 10 damage breaks the grip and stuns it 2 s. Or a Power Stroke on it frees you | `seizer_grab_tell_s` 0.8–1.6, 1.2; `seizer_grab_dps` 8–20, 12; `seizer_grab_max_s` 2–6, 4; `seizer_grab_break_dmg` 5–20, 10; `seizer_grab_cd_s` 8–20, 12 |
| **Call feeders** | A low horn from the firebox | The nest sends 2 Siphons to feed it (they climb to the door) | Shoot them on the climb | `seizer_feed_call_s` 15–40, 20; `seizer_feeders` 1–4, 2 |

**Why the grab helps the player:** being held is scary but it's also your best chance. You are point-blank at the weak spot, so a held player who keeps shooting always gets out. That keeps the grab from feeling like a cheap death: at 12/s for 4 s it does 48 at most, and the escape takes about 1 s of fire.

## 3. Phases
| Phase | When | What changes | The read |
|---|---|---|---|
| **0. Asleep** | Lying at the nest | It is the nest's heart: its sound is the nest's missing-beat engine | Lanterns on its hump |
| **1. Fed** | Wakes when you come within 25 m or hit the nest | Full speed; the firebox door only opens a crack (weak spot ×1.0 but small) | Siphons climbing it |
| **2. Cold** | Its feeders are dead (none at the door for 6 s) | Speed ×0.6, the door swings wide (weak spot ×1.5, bigger hit box), stomps slower | The violet dims, steam vents |
| **3. Last fire** | Below 30% hp | The door blows off (weak spot ×2, can't be fed again). It stomps every 2.5 s and tries to walk back to the nest | It burns open, loud and ragged |
| **Down** | 0 hp | Falls; the nest is cleared only when the nest is also down | The hump's lanterns go out |

Phase 1 ↔ 2 swings back and forth: new feeders re-feed it, and killing them cools it again. **The core loop is: kill feeders → burn the door while it's cold.**

Knobs: `seizer_wake_m` 15–40, 25; `seizer_cold_after_s` 3–10, 6; `seizer_cold_speed` 0.4–0.8, 0.6; `seizer_cold_weak_mult` 1.2–2, 1.5; `seizer_last_fire_at` 0.2–0.4, 0.3; `seizer_last_fire_weak_mult` 1.5–3, 2.

## 4. Walls, buildings and the engine
- **Walls and buildings in its way:** it breaks through, 10 damage per hit (a wall tile has 60, so 6 hits). It never steps over a wall.
- **If you leave it:** a woken Seizer that loses you for 30 s walks back to the nest and sleeps again. But if a nest with a Seizer stands for **10 min after the Seizer first woke**, the Seizer **marches on the base** along the raid front, with its Knocker escort.
- **When it reaches the engine, it grips the engine face.** The engine's heat drains to cold in 10 s, and **you can't ignite** while it holds on. It does **no integrity damage**, because integrity 0 (dark) is its own locked state and a boss shouldn't trigger a lock-out. Drive it off with 20 damage (like any seize) or kill it. This makes the heat carry-over the stake: the Seizer is the thing that steals your heat.
- **Buildings it seizes** during a march stop (lock icon) and break after 8 s held. So a marching Seizer is a real loss if ignored.

Knobs: `seizer_building_dmg` 5–20, 10; `seizer_lose_s` 15–60, 30; `seizer_march_after_min` 5–20, 10; `seizer_engine_drain_s` 5–20, 10.

## 5. The answer kit (what the player brings)
| Tool | vs the Seizer |
|---|---|
| Gun on the body | ×0.1: 1 per 10 shots. Useless, which is the lesson |
| Gun on the door (fed / cold / last fire) | ×1.0 / ×1.5 / ×2: about 7 / 5 / 3.5 mags for the whole 200 |
| Power Stroke | ×2 against it (perfect = ~50); frees a grabbed Master |
| Killing feeders | Turns it cold within 6 s |
| Dash | Dodges the grab during the flare; stomp tell is long enough to walk out |

**Target fight length:** 60–120 s for a player who starves it; 3 min+ for one who only shoots.

## 6. Bot checks (home)
Uses batch L3 in `reports/Systems - Raider ladder v1 Coder list.md`. Added measures: grabs landed vs dodged, grab escapes by door fire vs Stroke vs timeout, time spent cold, marches that reach the engine. **Pass:** ≤ 1 down per fight; ≥ 70% of grabs escaped before the 4 s timeout; no march reaches the engine in runs where the bot attacks the nest within 10 min.
