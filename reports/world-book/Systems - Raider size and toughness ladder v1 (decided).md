# Raider size and toughness ladder v1 (decided)
office-Systems, 2026-12-02. **Decided:** the director picked **B, much bigger** on card of-sys-raider-size (16:36Z). That means the much-bigger ladder, plus the Seizer giant at nests from the second nest on. This page replaces v0 as the rule. v0 keeps the study and the options.
Numbers are **starting knobs**: the rule is locked, the exact values are checked by bot runs at home (see the Coder list: `reports/Systems - Raider ladder v1 Coder list.md`).

---

## 1. The ladder
Master = 1.8 m for scale. Health is counted in gun shots (1 damage per shot, 10 shots/s, 30-shot mag).

| Rung | Raider | Size | Health | Armour | Hits | How many | The answer |
|---|---|---|---|---|---|---|---|
| Small | **Siphon** | 1.3 m tall (tall hunch, lantern on a stalk) | 3 | None | 25 within 8 m (unchanged) | Most of every raid | The gun |
| Medium | **Glowplug** | ~3 m long, 1.5 m at the shoulder (same shape, bigger) | 10 | None | Pounce 25 from **12 m**, claw 12 (unchanged) | A share of every raid (`hunter_share` 0.25) | The gun + a dash on the glow tell |
| Heavy | **Knocker** | ~5 m tall, 3 m wide: looks over the 4 m wall | 40 | **Front plate:** the gun does ×0.25 in its front 90°; full damage from the side and back | Hit **40**, charge **35** at 6 m/s | Herald at the first nest; then every 2nd raid, then every raid (unchanged timing) | Flank it (dodge the charge, shoot its back), or a Power Stroke |
| Giant | **the Seizer** | 8–10 m tall, ~5 m wide, ~9 m long, a long body with a high hump, never a cube (Art chart v01) | 200 | ×0.1 everywhere except the **firebox door** (×1.0, violet `#A86CFF`, chest height or lower) | Stomp 40 in 3 m; **seizes** a building | **One per nest, from the second nest on**; not in normal raids | The firebox with the gun, call-downs (Power Stroke ×2 against it), kill its feeders |

## 2. The nests
- **First nest** (tier 1, ~10 min after Automation): guarded by **one herald Knocker**, as today. This is where you meet the heavy and first learn the airstrike. No Seizer: a giant this early would be too much.
- **Second nest on:** the **Seizer** lies at the nest as its heart (GM 05b), with **the Knocker as its escort**. The Seizer wakes when the Master comes within range or hits the nest.
- The nest's own numbers are unchanged (hp 45, gun ×0.2, sends 3 Siphons every 10 s while hit, the next nest 15 min after a kill). A nest counts as cleared when **both** the nest and its Seizer are down.

## 3. The Seizer's moves (starting values)
| Move | What it does | Starting knob |
|---|---|---|
| **Walk** | Slow, heard long before seen (the missing-beat engine) | 1.5 m/s |
| **Seize** | Grabs one building or belt within 4 m. That machine stops (a lock icon, no number) until the Seizer takes 20 damage (hit off) or dies. One at a time. | reach 4 m, break 20 dmg |
| **Stomp** | Raises a leg for a 1.0 s wind-up (the tell is low and readable), then hits 40 in a 3 m circle | every 4 s at most |
| **Fed / cold** | While 2 or more Siphons stand at its firebox, it is fed (full speed). Kill them and it goes **cold**: speed ×0.6 and firebox damage ×1.5 until fed again | feeders 2, cold ×0.6 / ×1.5 |
| **Smash through** | Too long to turn in building gaps: it breaks through what blocks it, like the Knocker | building damage 10 per hit |

**Arms and the firebox (Art final look v01 note, 2026-12-02):** the hooked arms hang **wider**, not lower, so the firebox door shows from the side as well as the front. The arms' reach should match the seize reach (~4 m from the body), so the player reads the grab range from the arms. The stomp uses the legs and is not affected. Lower arms would cover the door from the front at chest height, so not lower.

**Time to kill (target):** with the gun on the firebox at full strength, about 7 mags (~30 s of hits). Cold, about 5 mags. A perfect Power Stroke does ×2 against it (~50), so a good fight is 60–120 s.

## 4. Fit (checked in v0)
- The 25 m Gasket gates take every rung, a Seizer included.
- The 4 m wall: the Knocker looks over it, the Seizer towers over it; both **break** walls, never step over.
- Third-person camera: a 10 m Seizer is cut off at the top up close. So its tells (stomp leg, firebox) are low, and the camera pulls back while it is near (Coder item).
- The Grand Engine stays the biggest thing on the map.

## 5. What changes from the locked fight numbers (sys-fight-numbers-v1)
| Number | v1 | Ladder v1 |
|---|---|---|
| Siphon health | 3 | 3 |
| Glowplug health | 6 | **10** |
| Glowplug pounce length | 10 m | **12 m** |
| Knocker health | 12 | **40** |
| Knocker front | none | **gun ×0.25 in its front 90°** |
| Knocker hit / charge | 35 / 30 | **40 / 35** |
| Knocker raid points | 6 | **14** |
| Seizer | n/a | **new**: health 200, armour ×0.1 except the firebox |
| Power Stroke | 4 / 8 / 14 / 8 | same, **×2 against the Seizer** |
| Everything else (gun, player 100 hp, Siphon numbers, Glowplug tells and claw) | n/a | unchanged |

## 6. Still open
- **Siphon look:** the ladder takes the tall hunch at 1.3 m (ch 5 GAP 1). Art to confirm.
- **First-raid Glowplugs:** at 10 hp they take longer. Keep `first_raid_hunter_dmg_mult` 0.75 and let the bot runs say whether the first raid needs 2 Glowplugs instead of 3.
- **A Seizer in late peak raids:** not now; revisit after the bot runs.
- **The nest name** (ch 6 ask 1) must not clash with "the Seizer".
