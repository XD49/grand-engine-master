# Starter gun spec v01 (PROPOSED)
Systems, Sat 5 Dec. Brief: the Lead, 14:26. The director tried the Swarmlings in the Fight Gym.
- **The director's words:** with a swarm, the fun is spam shooting, dodging and shooting again; the fun comes from the chaos. At least 30 rounds per mag.
- **The rule:** hard stays, but the pressure comes from **the enemies** (count, speed, behaviour), not from ammo starvation.
- **Already DECIDED:** `clip_rounds` 45 · `start_clips` 6 (replaces fight §15's 5) · 1 iron bar = 1 clip.
- **Marks:** ★ = my pick. "Starter gun" is a working name; the GM names it.
- **What it replaces:** the fight spec v01 §5.1 **pistol** (6/s, mag 10). The starter is now an automatic, and the clip *is* the mag.

## 1. The reference: Helldivers 2, AR-23 Liberator
| Stat | Liberator (source) | Lead's memory |
|---|---|---|
| Mag | **45** rounds | ~45 ✔ |
| Fire rate | **640 RPM** = 10.7/s (English wiki). The Chinese wiki's variant table gives 660 for today's version | ~640 ✔ |
| Damage | **60** per shot (patched up from 55; the wiki changelog) | 60-80 |
| Spare mags | **6 at the start, 8 max** | 6-8 ✔ |
| Reload | **~3 s** (Chinese wiki). The English page has full and partial reload clips but no number | ~2 s ✗ (slower) |
| Feel | the balanced all-rounder: low recoil, a medium spread | — |

**Sources:** [helldivers.wiki.gg AR-23 Liberator](https://helldivers.wiki.gg/AR-23_Liberator), [helldivers.wiki.gg (zh) AR-23](https://helldivers.wiki.gg/zh/wiki/AR-23_Liberator), [Game8](https://game8.co/games/Helldivers-2/archives/446046), [Gamerguides](https://www.gamerguides.com/helldivers-2/guide/gear-builds-and-loadouts) (shows the older 55 damage). The damage (60 vs 55) and the rate (640 vs 660) differ between sources. The in-game armory is the final word.

**How it maps to us:** our health is counted in shots (`fight_gun_dmg` 1), so I copy the Liberator's *shape* (mag, rate, spares, reload rhythm), not its raw damage.

## 2. The numbers
| Stat | Today | **v01** ★ | Knob | Why |
|---|---|---|---|---|
| Mag | 10 (pistol) | **45** (DECIDED) | `clip_rounds` | Liberator. 4.5 s of trigger per mag |
| Fire rate | 10/s (`fight_fire_rate`; the pistol plan was 6) | **10/s** (600 RPM), full auto | `fight_fire_rate` | Liberator 10.7, rounded down |
| Damage per shot | 1 | **1** (health in shots) | `fight_gun_dmg` | — |
| Falloff | full to 12 m, 0.25 at 25 m | **kept** | `fight_falloff_from_m`, `fight_falloff_floor`, `fight_range_max` | Gives "1-2 hits" on a Swarmling by distance (§3) |
| Start | 10 clips | **6 clips = 270 rounds** (one loaded) | `start_clips` | DECIDED. Liberator 6 |
| **Tactical reload** (rounds left) | 1.8 s | **1.5 s** ★ | `fight_reload_s` | The director: "maybe a faster reload". It's faster than the Liberator because the chaos is the point |
| **Empty reload** | same | **2.2 s** ★ | `fight_reload_empty_s` (new) | Running dry costs you; topping up between pulses is the skill |
| A reload never wastes rounds | yes | **kept** (the remainder goes back as a part clip) | — | Fight spec §5.2 |
| **Hip spread** | 2° half-cone | **2.5°** ★ | `fight_spread_deg` | The spray reads as spray. Fine against packs, poor against a lone Glowplug at range |
| **Aimed spread** | — | **0.8°** | `fight_spread_ads_deg` (new) | Aim to snipe the big ones |
| **Bloom** | — | **+0.08° per shot, to +2° max; recovers 6°/s** | `fight_bloom_deg`, `fight_bloom_max_deg`, `fight_bloom_recover_dps` (new) | Long holds get wild; short bursts stay tight. Short bursts of 3-6 are what the skill rewards |
| Recoil climb | 0.5°/shot (hip), ×0.5 aimed | **0.3°/shot hip, ×0.5 aimed** ★ | `fight_recoil_deg`, `fight_recoil_ads_mult` | 45 × 0.5 = a 22° climb per mag is too much for spam. 0.3 → 13°, which you drag down by hand |
| Recoil sideways | 0.15° | **0.15° kept** | `fight_recoil_yaw_deg` | — |
| **Aim zoom** (right mouse) | — | **FOV ×0.75** (e.g. 60 → 45), in over **0.15 s**, move speed **×0.6** | `fight_ads_fov_mult`, `fight_ads_in_s`, `fight_ads_move_mult` (new) | A light zoom like Helldivers' third-person aim, not a scope. The move penalty keeps "dodge then shoot" as two separate actions |
| Sprint-to-fire delay | — | **0.15 s** | `fight_sprint_fire_s` (new) | Dodge → shoot isn't instant. That's a small hard edge |

## 3. Time to kill (health in shots, from fight spec E3 + §15)
| Target | hp | Shots | At 10/s | Feel |
|---|---|---|---|---|
| **Swarmling** | 1 | **1** under 12 m, **2** at ~16-20 m, 3-4 near 25 m (falloff) | 0.1-0.2 s | "Everything you hit pops." 1-2 hits, as the brief asks |
| Siphon | 4 | 4 | 0.4 s | a short burst |
| Grown Siphon | 8 | 8 | 0.8 s | a full burst |
| Glowplug | 10 | 10 | 1.0 s | a burst + aim |
| Grown Glowplug | 20 | 20 | 2.0 s | half a mag |
| Caller | 12 | 12 | 1.2 s | — |
| Ranged raider | 15 | 15 | 1.5 s | — |
| Knocker | 40 (front ×0.25) | 40 side-on / 160 head-on | 4 s side / 16 s front | flank it; head-on costs 3.5 mags |

- **A pack of 20 Swarmlings** at ~55% hits (hip spray into a moving pack) ≈ **36 rounds ≈ 0.8 of a mag**. **One pack ≈ one mag.** That's the "spray → dodge → reload → spray" rhythm.
- **Hard Rounds** (×1.5, fight §10) still matter: a grown Siphon goes back to 6 shots, and Swarmlings die in 1 hit out to ~18 m.

## 4. Iron budget and raid pressure with 45-round clips
- **Ammo is now cheap:** 1 bar = 45 rounds (was 10).

| Raid | Hits needed | Rounds at ~55-60% | Clips | Iron bars | Share of iron by then |
|---|---|---|---|---|---|
| Raid 1 (12 min) at §15 (24 Siphons + 5 Glowplugs + 16 Swarmlings) | 162 | ~280 | ~6 | **~0** (you start with 6) | **0%** |
| Raid 1 with my ★ pressure change below (40 Swarmlings) | 186 | ~330 | ~7.5 | ~2 | ~3% |
| A mid raid (~1 h, ~200 Swarmlings + grown) | ~900 | ~1,600 | ~36 | ~36 | ~5% of an hour's iron at 2-3 slots |

- **So iron stops being a pressure.** That's the director's call: ammo is a light craft chore, not starvation.
- The fight spec §5.2 target (ammo = 15-30% of iron) is **retired**. The new target: **ammo < 10% of iron.**
- **Hard edge kept:** you start raid 1 with ~270 rounds against ~330 needed. So you still **craft or scrounge one or two clips mid-fight**, and the empty reload (2.2 s) is where a pack catches you.
- **The pressure moves to the enemies** (★, for the director; the knobs are Coder 2's):
  - **Raid 1 Swarmlings 16 → 40** (2 packs of 20): `first_raid_swarm` 40.
  - **The swarm share of points 0.2 → 0.35** from raid 2: `swarm_share` 0.35.
  - **Alive cap 60 → 120:** `swarm_max_alive` 120. ⚠ Check against the swarm spike's frame budget (300 at 60 fps target).
  - **Behaviour:** see the Swarmling behaviour paper. Flanking + the lunge are the big pressure adds.
- **Turret ⚠:** a turret holds `turret_clips_max` 10 clips = **450 rounds** now (was 100), which is ~110 s of fire, so it would almost never run dry. ★ Set `turret_clips_max` **3** (135 rounds, ~34 s of fire) so loading turrets stays a raid task.
- **Down drops half your clips** (fight §15) stays. With 45-round clips that's still a real loss mid-raid.

## 5. Knob list for Coder 2
- **Changed:** `clip_rounds` 45, `start_clips` 6, `fight_fire_rate` 10, `fight_reload_s` 1.5 (tactical), `fight_spread_deg` 2.5, `fight_recoil_deg` 0.3, `turret_clips_max` 3.
- **New:** `fight_reload_empty_s` 2.2, `fight_spread_ads_deg` 0.8, `fight_bloom_deg` 0.08, `fight_bloom_max_deg` 2, `fight_bloom_recover_dps` 6, `fight_ads_fov_mult` 0.75, `fight_ads_in_s` 0.15, `fight_ads_move_mult` 0.6, `fight_sprint_fire_s` 0.15.
- **Pressure (for the director):** `first_raid_swarm` 40, `swarm_share` 0.35, `swarm_max_alive` 120.
- **Kept:** `fight_gun_dmg` 1, the falloff knobs, `fight_range_max` 25, `fight_recoil_ads_mult` 0.5, `fight_recoil_yaw_deg` 0.15, `clip_iron_bars` 1.
- **The pistol (§5.1, 6/s mag 10) is dropped.** The Repeater upgrade (fight §10) needs a new job: ★ it becomes the **heavy rifle** (20 rounds, 5/s, damage 2) for the big raiders. A later spec.

**Bot check (M1-F):**
- raid 1: 0.5-1 downs (fight §15 target) **with ammo never at 0 for over 5 s**;
- reloads per raid ≥ 6;
- the empty-reload share 20-40% (if it's lower, the empty reload is too soft).
- Telemetry: `reload` gains `empty` (bool).

## World rules check
- **Co-op:** fire, reload, aim and craft are `Cmd`s. Clips are per player, and the turret's clips belong to the turret. Pass.
- **Rule 2 (Strain per player):** unchanged. Pass.
- **Rule 5:** the freeze holds raiders, so it holds the guns' targets. Pass.
- **Player words:** "starter gun", "clip" and "heavy rifle" are working names for the GM. No casino words. Pass.
- **Rules 1, 3, 4, 6:** n/a.
