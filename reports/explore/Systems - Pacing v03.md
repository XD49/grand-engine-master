# Pacing v03: big far nests that hold a Deadblock (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED, for the revised card of-sys-pacing-v02.** The v02 set is kept and still holds except where this page changes it:
- `Systems - First hour pacing sheet v02.md`
- `Systems - Hours 2-3 pacing sheet v02.md`
- `Systems - Nest raids 1-5 v02.md`
- `Systems - Bot run brief P1+P2 v02.md`

**The director's note (12-03, on v02):** "I think deadblock can be at the nest. But very far away. So we don't encounter them in the nest at early or mid. So it must be like a big big nest to have deadblock there."
**The name:** the Seizer is now **the Deadblock** (director 12-03). All new text and knobs use it.

## 1. What stays from v02
- **No Deadblock at any early or mid nest.** Nests 1–9+ near the base are Knockers and Glowplugs only. Nest 2 is the Knocker pair.
- Side 1 runs to ~3 h. The minute lines in the v02 sheets are unchanged.
- **The Deadblock arc is unchanged:**
  - meeting 1 is on side 2's expedition raid, in the Wilds, unwinnable;
  - the tools come at T6, and the hunt is meant for side 3;
  - side 4 base raids and the Vigil (Seizer arc numbers §5–6, base death A+B).
  - The big nests below are **where Deadblocks live**.

## 2. The big nests: the Deadblock Sumps (name: GM)
**How many, and where:**
- **Four, one out along each face's direction**, in the **Deep ring at 2.0–2.5 km** from the engine (the Deep runs 1.5–3 km).
- Each sits in a 64 m zone placed by the world seed, ≥ 300 m from any Deep seam's centre (they never sit on top of one).
- **Side:** each belongs to its face's direction (south, west, north, east). So which one you meet first follows your open order.

**When a player can first reach one:**
- **On foot or by tractor: not in practice.** From the last warm spot at the Wilds edge (~1.5 km), a big nest is 500–1,000 m of Deep frost. That's 100–200 s each way at a run, on top of a 10+ min fight, so the frost timer runs out even with 4 bricks and a Stoker's coat.
- **By train: from T10 (heavy trains, side 4, ~13 h).** You lay a Deep line and put a warm halt within ~150 m.
- **A very skilled player** can reach one at **T8 (first trains, side 3, ~9 h)** by pushing a light line plus a warm halt out to 2 km. It's possible but rough: no heavy train, so no armoured cover on the line. That's the Helldivers early hard kill, with no gate.
- **Seen long before:** from the Wilds edge on side 2, the big nest's glow and a Deadblock's silhouette sit on the horizon. The beats get louder as you near it. That's the "very far away" promise made visible (a look for Art and Sound via the Office Lead).

**What makes it a "big big nest":**

| | A normal nest (1–9) | **A big nest** |
|---|---|---|
| Size | One Sump, ~8 m across | **~60 m across, three rings:** an outer scrap wall with **3 vents**, a guard yard, and a **core pit** where the Deadblock sleeps |
| Nest hp | 45–165 | **3 vents × 200, then the core at 900** (the core can't be hit until 2 vents are broken) |
| Guards | ≤ 4 Knockers + 5 Glowplugs | **6 Knockers + 8 Glowplugs** in the yard, plus **1 Deadblock** in the pit |
| Sent while hit (every 10 s) | 3–5 Siphons + ≤ 2 Glowplugs | **2 Siphons + 1 Glowplug per standing vent** (so breaking vents cuts the flow) |
| The Deadblock | none | **Wakes when the first vent breaks, or if you come within 40 m of the pit.** Full fight as Seizer arc §4 (plates ×0.1 until opened, the kit needed, ~4–6 min). **Leashed to 80 m** around the pit: step back past the wall and it returns to the pit (the leash) |
| Assault length | 1–3 min | **~12–18 min** at the site, plus the ride |
| Pressure | — | Counts as a **Pressure 5** raid for finds and for the **away roll** on the base (brief 11 A1, below) |
| Co-op (1–4) | — | Guards ×(1 + 0.5 per extra player); the core and the Deadblock ×(1 + 0.6 per extra player) |

**Order of play:** break vents (thins the flow) → the Deadblock wakes → open its plates with the kit → kill or drive it off (the leash lets you reset) → break the core.
- **Kill the Deadblock before the core:** if the core goes first, the Deadblock goes berserk (×1.3 speed) until it dies.

**What clearing one pays:**

| Reward | Amount |
|---|---|
| Finds | **3–5 Relics**, 8–12 Fittings, 30 Salvage (a Pressure 5 haul ×2), plus the Deadblock's drops still on it (caps as §4 of the Seizer arc) |
| **A great Warm Crater** | A lasting warm spot, **R 30 m** (a normal crater is ~R 10), out in the Deep. It's a free halt or outpost site with no frost: the best Deep base for that face |
| **Fewer Deadblocks from that side** | **Wandering Deadblocks no longer respawn** in that face's Wilds. In side 4, the 1 in 4 Deadblock base raids drop by a quarter for each big nest cleared (0 when all 4 are cleared) |
| **The heart seam** | A third Deep seam (**25,000**, the richest) sits 300–400 m from the nest. While the nest stands, any outpost on it is seized within 60 s. Clearing opens it |
| One top gear piece | Per big nest, the first time only |

- **Optional, not required:** a face can reach load on its two normal Deep seams (Factory and raid numbers §4). Clearing the big nest is the faster, richer road, the "optimise or gamble" choice again.
- **The Vigil and the final turn's Deadblocks still come** (drawn by the rite, from past the barrier), so the finale keeps its climax even with all 4 cleared.
- **No regrowth:** a cleared big nest stays cleared. The post-game far gods bring their own.

## 3. What this forces (the other changes)
| # | What | Change |
|---|---|---|
| F1 | Where Wilds Deadblocks come from | Each is a **sim token on a zone route** (brief 11 A2, end of page) looping between its big nest and the Wilds of its side. **Killed in the Wilds, it respawns** from its big nest after `deadblock_respawn_s` **2400 s** while that nest stands. That's also the farm for hunt drops in side 3 |
| F2 | Meeting 1 (side 2 expedition) | Unchanged. It's the wandering Deadblock of that side, far from its nest |
| F3 | Deep seams (Factory and raid numbers §4) | +1 heart seam per face (25k) near the big nest, so 3 Deep seams per face, not 2. The ~32k per face load need is unchanged, so the heart seam is a bonus, not a gate |
| F4 | Side 4 base raid Deadblocks (Seizer arc §5) | 1 in 4 × (big nests standing / 4) |
| F5 | Hours 1–3 (v02 sheets) | No change except the rename (`seizer_*` → `deadblock_*`) |
| F6 | Structure v02 hours | A big nest is optional side 4 play (~15–25 min each). Hours stay ~18 h; completionists add ~1–1.5 h |

## 4. Knob list for the Coder (v02 → v03)
**Renamed** (the Seizer becomes the Deadblock):
- `seizer_on_nest` → `deadblock_on_nest` (0 at normal nests)
- `seizer_chill_r` / `seizer_chill_mult` → `deadblock_chill_r` 25 / `deadblock_chill_mult` 2
- `seizer_grab_tell_s` → `deadblock_grab_tell_s` 1.2
- `seizer_pile_s` → `deadblock_pile_s` 600
- `seizer_plate_mult` → `deadblock_plate_mult` 0.1
- `seizer_vigil_at_s` → `deadblock_vigil_at_s` 120
- `seizer_seize_r` → `deadblock_seize_r` 15
- `seizer_push_odds` → `deadblock_push_odds` 0.5 / 1.0
- `seizer_engine_drain_s` → `deadblock_engine_drain_s` (side 4 only)

**New:**
- `bignest_count` 4
- `bignest_dist_m` 2000–2500
- `bignest_seam_clear_m` 300
- `bignest_vents` 3, `bignest_vent_hp` 200, `bignest_core_hp` 900, `bignest_core_needs_vents` 2
- `bignest_guard_knockers` 6, `bignest_guard_hunters` 8
- `bignest_spawn_per_vent` 2 Siphons + 1 Glowplug every 10 s
- `bignest_wake_r` 40, `deadblock_leash_m` 80, `deadblock_berserk_mult` 1.3
- `bignest_pressure` 5
- `bignest_relics` 3–5, `bignest_fittings` 8–12, `bignest_salvage` 30
- `bignest_crater_r` 30
- `heart_seam_size` 25000, `heart_seam_dist_m` 300–400, `heart_seam_seize_s` 60
- `deadblock_respawn_s` 2400
- `deadblock_baseraid_per_bignest` 0.25 (× the 1 in 4 odds)
- `coop_guard_per_player` 0.5, `coop_boss_hp_per_player` 0.6

**Removed:** none beyond v02's list (`seizer_hp_by_nest`, `seizer_feeders_by_nest`, `nest_repeat_seizer_step`).
**Unchanged from v02:** every nest, pacing and pry knob (`nest2_clear_*`, `pry_on_tier_done`, `breach_min`, `ring_grow_on_tier`, `nest_every_late_s`, `breach_quiet_s`, `breach_needs_no_nest`, `p1_raids_from_tier`, the GROW knobs).

## 5. Bot pass lines
- **P1 and P2 (v02 brief, with the renamed knobs):** **0 Deadblock spawns in 0–180 min**, near the base or at any normal nest. The other lines are as v02.
- **New, P4 (later, needs the world map and trains; PC1):**
  - BN1: no Deadblock is seen within 1.5 km of the engine before side 2.
  - BN2: no big nest is reachable on foot from the last warm spot (the frost down comes first) in 4 of 4 seeds.
  - BN3: a full-kit, heavy-train player clears one big nest in 12–18 min on site, with ≤ 2 downs.
  - BN4: a face reaches load without clearing its big nest (bot check L2 still passes).
  - BN5: in side 4, Deadblock base raid share = 25% × the big nests standing / 4 (±5%).

## 6. Questions for the card
1. **Big nests as above** (4, at 2.0–2.5 km, one per face, train from T10, optional, pays Relics, a great Warm Crater, fewer Deadblocks, and the heart seam)? **Systems pick: yes.** The alternative is **one** big nest only, past the barrier, as a post-game boss.
2. **Pick P (still open from v02):** short **Outskirts raids at Pressure 1 from T3** (~105 min, ~6 min each, 2 hot bricks) to fill hour 3? **Systems pick: yes.** Without it, minutes 120–165 have only nest repeats and stage gifts.

## World-rules fix 12-04 (brief 11 A1): base raids while no player is near
- **Rule 4:** with no player near the base, no raiders walk in. A raid that comes due while **no player is within `raid_real_r` 150 m of the engine** is settled as a **sim roll** (once per raid, never per tick):
  - attack = the raid's points (with every multiplier: nests, Pressure, ×1.6) × `away_raid_scale` 1.0;
  - defence = wall tiles on that side × `away_wall_def` 0.5 + turrets × `away_turret_def` 4;
  - **lost = clamp((attack − defence) / `away_pts_per_building` 12, 0, `away_lost_max` 6)** buildings, wrecked from the outside in (walls first, then the nearest machines); plus stolen ore = (attack − defence) × `away_ore_per_pt` 3 from the nearest chests;
  - **a report on return** (the first time a player comes within 150 m): "While you were out: raid of N, lost X, ore taken Y", with the wrecks shown as rubble to rebuild.
- **A player comes within 150 m while a raid is due or running:** the points not yet rolled spawn as a real wave at the fronts (the normal rules).
- No change near a player. Co-op: any one player within 150 m makes the raid real.

## World-rules fix 12-04 (brief 11 A2): the wandering Deadblock is a sim token
Same fix as GM's Deadblock arc (the Office Lead passes GM the same rule).
- **Rule 4:** each side's Wilds Deadblock is a **token**: a record holding its zone, its route (a fixed loop of 64 m zones from its big nest through its side's Wilds), its hp and its state. It moves one zone every `deadblock_zone_s` 40 s along the route. No GameObject, no collider.
- **Real only near a player:** when the token's zone is a player's zone or next to it, the real Deadblock spawns at the zone edge facing the player, with the token's hp. When no player is in or next to its zone for `deadblock_despawn_s` 20 s, it folds back into the token (hp kept) and carries on along the route.
- **The far silhouette** (side 2 horizon, big nest glow) is a **view-only impostor** placed at the token's zone, with no sim of its own. It is hidden when the real one is spawned.
- **Respawn** (`deadblock_respawn_s` 2400) is a timer on the big nest record, not a walking body. Meeting 1 (F2) is unchanged: the side 2 expedition walks into the token's zone.
- Co-op: the real Deadblock targets the nearest player (rule 6).
