# Nest raids 1–5 (Systems, explore)
office-Systems, 2026-12-03, night sprint. **DECIDED (director 12-02, 18:53Z): card of-sys-nest-raids = "heat" (nests 1–5 plus the heat links).** Build list: `reports/Systems - Nest raids Coder list.md`. The Seizer parts follow the Seizer fight card, which is still open. Built on the build's nest rules, ladder v1 (decided), the Seizer fight draft and the heat carry-over draft (Option A).

---

## 1. What a "nest raid" is here
Each nest brings two fights:
- **The assault:** you go out and clear it. You fight its guards, the Siphons it sends while hit, and from nest 2 on, the Seizer.
- **The pressure while it stands:** raids from your shipping are bigger (×1.2 today, `nest_raid_mult`), and the fog front shifts toward the nest's side.

Raids still come from **shipping Noise** (Locked: never from build progress or play time). Nests don't replace that; they add to it.

**Timing (build, unchanged):** the first nest digs in 10 min after Automation (`nest_first_after_s` 600). The next comes 15 min after a nest is cleared (`nest_every_s` 900). Its spot (Systems pick, S8) is outside the Gasket, past ring 2, on the fog front's side.

## 2. Nests 1–5 at a glance
Raid points as today: Siphon 1, Glowplug 2, Knocker 14 (ladder v1).

| Nest | Roughly when | Nest hp | Guards at the nest | Sent while hit (every 10 s) | Seizer | Raids while it stands | Target assault length |
|---|---|---|---|---|---|---|---|
| **1** | Tier 1, ~10 min after Automation | 45 (today) | **1 herald Knocker** | 3 Siphons | none | ×1.2 | 60–90 s |
| **2** | ~15 min after nest 1 cleared | 60 | 1 Knocker (escort) | 3 Siphons + 1 Glowplug every 2nd wave | **Yes**, 200 hp, 2 feeders | ×1.25 | 2–3 min |
| **3** | +15 min | 75 | 1 Knocker + 2 Glowplugs | 4 Siphons + 1 Glowplug | 200 hp, 3 feeders | ×1.3 | 2–3 min |
| **4** | +15 min | 90 | 2 Knockers + 2 Glowplugs | 4 Siphons + 1 Glowplug | **250 hp**, 3 feeders | ×1.35 | 3 min |
| **5** | +15 min | 105 | 2 Knockers + 3 Glowplugs | 5 Siphons + 2 Glowplugs | **300 hp**, 4 feeders | ×1.4 | 3–4 min |

**The idea per step:**
- Nest 1 teaches the heavy (flank the Knocker) and the airstrike.
- Nest 2 introduces the Seizer.
- Nests 3–5 add more of the known pieces, so a nest stays a boss you prepare for, not a wall of hit points.

The gun's ×0.2 against the nest itself stays, so the nest is always a "bring a Stroke" target.

Knobs (range, default):
- `nest_hp_base` 30–60, 45; `nest_hp_per` 0–25, 15 (per nest number)
- `nest_guard_knockers` table, as above; `nest_guard_hunters` table, as above
- `nest_spawn` 3–6, 3, with `nest_spawn_per` 0–1, 0.5 extra per nest (rounded)
- `seizer_hp_by_nest` 200/200/250/300
- `seizer_feeders_by_nest` 2/3/3/4
- `nest_raid_mult_base` 1.1–1.3, 1.2; `nest_raid_mult_per` 0–0.1, 0.05
- `nest_count_max` 5 (in M1; after nest 5, nests repeat the nest 5 setup)

## 3. How nests scale with heat carry-over
Rules for heat and nests, keeping Locked intact (raids from shipping; the warm edge never moves):

| Rule | What it does | Why | Knobs |
|---|---|---|---|
| **The nest smells heat** | While your engine is **Hot** (heat above base + 10), a standing nest sends a small **stray** party toward the base: 2 Siphons per minute. At base or cold it sends none. | Running hot is good for the factory, but it calls the swarm. That's the risk side of heat carry-over. It never touches Noise, so shipping still drives the real raids | `nest_heat_strays_per_min` 0–4, 2; `nest_heat_margin` 5–20, 10 |
| **A meltdown is loud** | A meltdown adds Noise | Overheating on a back-to-back ignition calls the next raid closer: a second cost for the overheat | `meltdown_noise` 0–25, 15 |
| **The Seizer steals heat** | A marching Seizer that grips the engine drains it to cold and blocks ignition (Seizer draft §4) | The giant's threat is the one thing the player now cares about: their engine's heat | `seizer_engine_drain_s` 5–20, 10 |
| **The fire comes home** | Killing a Seizer refills the engine heat to Hot, like a ship (a ×1.5 lift on the carry-over curve), with no rev and no overheat risk | The reward ties the boss to the heat system: the stolen fire returns to the god | `seizer_kill_heat` 60–100, 90; `seizer_kill_lift` 1.2–2.0, 1.5 |

**What doesn't scale with heat:** nest timing, nest hp and the guard mix. Those follow the nest number only, so the player can always tell what's coming.

## 4. Rewards per nest (unchanged rules, for context)
- **Kills:** Glowplug kills charge the Power Stroke (`hunter_kill_charge` 0.03).
- **Clearing a nest:** raid points drop 20% for the next raids (`nest_clear_relief`), and the crater becomes the **Warm Crater** (fuel in a later phase).
- **The nest kill flash:** the casino-word line (ch 11 C2) must go. Show a plain line such as "Nest cleared. The ground goes quiet."

## 5. Bot checks (home)
Run 90 min (to reach nest 4), seeds 0–3. Measure the assault length per nest, downs per assault, buildings lost to the pressure raids, and strays sent while Hot.
**Pass:**
- each assault inside its target length ±50%;
- ≤ 1 down per assault from nest 2 on;
- strays while Hot ≤ 15% of all raider kills.
