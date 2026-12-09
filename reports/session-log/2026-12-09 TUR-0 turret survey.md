# TUR-0: what turret code survives, and what TUR-1 costs (Coder 1, Wed 9 Dec)

Report only; no game code was changed. Read on trunk 2d6c3a57.

## 1. What survives

| Code | What it does | Runs in ring 1? | Reuse |
|---|---|---|---|
| `Turret.cs` (161 lines): the 2x2 building, plus `TurretView` | Holds rounds, yaw, target. Clips: `turret_clips_max` 3 x `clip_rounds` 10. `TakeHeldClips` takes from `Fight.Clips`. `Cmds.FeedTurret`. An inserter can feed it (CanTake/Take). The view loads `PH_Turret_s0_v01` and turns `TUR_Pivot`; a grey cube if the model is missing. | **Dead in practice.** Nothing gates it off: Sim ticks every building and save/load knows it (Ring1Save.cs:130). But its recipe needs copper bars and the `turret` tech, and ring 1 has no copper. | **Keep.** Most of TUR-1 is already here. |
| `TurretFire.cs` (107 lines) | Pick: a raider biting a building first, then the nearest raider. Turns at `turret_turn_dps` 180, fires inside `turret_aim_deg` 6 at `turret_rate` 4/s, `turret_acc` 0.9, `turret_dmg` 1, `turret_range_m` 18. Tracers and sound. `turret_needs_heat` switch (L34, default 0). | Same: never placed. | **Keep.** It needs an arc limit and the right shooter passed in (see d). |
| Hold E feed: Engineer.cs:386, 409, 459-462 | Nearest turret within 2.2 m; one clip per beat goes from the pockets (`Fight.Clips`) into the turret. | Would work today. | **Reuse as is.** No Engineer.cs edit. |
| Ghost direction arrow (Builder.cs:45-48) and R rotate | Shows which way the building faces. | Live. | This is the 120° arc's centre. |
| `Ruin.Break` plus the hold-E rebuild (Ring1Hold.cs:100-125, `ring1_repair_share` 0.5) | Any lost building becomes a ruin; hold E rebuilds it for scrap. | Live. | Reuse. Its price counts distinct ingredient **types**, not amounts, so a turret would rebuild for 2 scrap. TUR-1 needs a real half price. |
| Knocker v2 turret code (KnockerV2.cs:155-175, 275), Raider.cs Knocker/Caller/Ranged turret logic (L270-323, 963, 1074-1080), FightGym.cs | Old enemies that react to turrets. | **Dead** (Gym or old loop only). | Leave it. |
| TurretTests.cs, DefenceTests.cs | Old-loop tests. | Not ring 1. | Pattern only. |

Two more facts:
- In ring 1 every building has 8 hp (`Sides.BreakHp`, `ring1_break_s`, via Grid.cs:126). `turret_hp` 400 is ignored there.
- A turret hit today passes **no shooter**. `TurretFire` calls `tr.Hit(dmg, dir, false)`, and Raider.cs:1104 then gives `by = null`. On top of that, `Ring1Enemy.TakeHit` turns a raider only on a **mobile** shooter (`by.Mobile`). So today a raider would never turn on a turret.

## 2. TUR-1: hours per item (all behind `ring1_turret_on`, shipped 0)

| Item | Work | Files | Hours |
|---|---|---|---|
| a. Build it, 120° arc | Ring 1 recipe row (`turret_r1`, unlock `ring1`). Arc centre = the placed direction (R rotates it, the ghost arrow shows it). `TurretFire.Pick` skips raiders outside ±`ring1_turret_arc_deg`/2, and the yaw is clamped to the arc. Draw the arc on the ghost and faintly on the turret. Own hp knob (`ring1_turret_hp`), set on the building, not in Grid.cs. | recipes.csv, TurretFire.cs, Turret.cs, Builder.cs (ghost arc only), knobs | 3-5 |
| b. Hand clips, 3 max, empty sign | Already works (FeedTurret, clips max 3). New: an empty sign over the turret (an icon, no text) and a quiet click instead of a shot. | Turret.cs (view), knobs | 1-2 |
| c. Warm area only | `Heat.WarmAt(pos)` in `Turret.Tick`. Cold = frozen: no turning, no fire, a frost tint and its own sign. The old `turret_needs_heat` is not enough; it reads a different heat. | Turret.cs, TurretFire.cs | 1 |
| d. Aggro | `TurretFire` hits ring 1 raiders through `Sides.Hit(..., by: turret)`. `Ring1Enemy.TakeHit` lets a building shooter set the grudge (turret only, behind the switch). `ring1_enemy_commit_s` holds it. The pack turns too (`ring1_enemy_pack_m`), like for the player. | TurretFire.cs, Ring1Enemy.cs | 2-3 |
| e. Price and unlock | Unlocks after raid 2 (`Fight.Raids >= 2`, survived or died). Shown in the build list from then on. Prices below. | Ring1Make.cs, Unlocks or a small Ring1 hook, recipes.csv | 1-2 |
| f. Wreck at half price | The ruin exists. Add a quantity-based price for the turret: `ring1_turret_rebuild_share` 0.5 of its bars **and** scrap, paid on the hold-E rebuild. | Ring1Hold.cs | 1-2 |
| g. Raid cap 3 while a turret stands | `Ring1Visits.SizeAt`: cap = `ring1_visit_grow_max_turret` 3 if any turret stands, else `ring1_visit_grow_max` 2. | Ring1Visits.cs | 0.5 |
| h. Make it hard: bot proof | Bot: build, place, load 3 clips, step back. Raid 3 with and without a turret, 5 runs each, 4x time. Tune hp, rate, damage and price. | AgentScripts (bot), knobs | 4-6 |
| Tests | Arc, empty, cold, aggro switch, cap, half-price rebuild, all-off = today | one new test file | 2 |
| **Total** | | | **15-24 h**, about 2 working days. h is the wide part. |

**Coder 3 overlap:**
- **Engineer.cs, IsoCamera.cs, Fight.cs, Sack.cs: TUR-1 needs none of them.** The hold-E feed, `Fight.Clips` and the camera are used as they are.
- **Grid.cs: no edit.** The turret's hp is set on the building, not through `Grid.MaxHp`.
- Indirect only: a turret sits on the ground like every building. If TERR-1's ground function (`ring1_ground_on`) moves building heights, the turret view follows like the others. Placing it on uneven ground is TERR-1's rule, not mine.
- Builder.cs (ghost arc) and Ring1Enemy.cs (the aggro line) are in no one else's list as far as I know. Tell me if TERR-1 touches Builder.

## 3. Model

- **There is no PS2-style, forged-steel turret.** The only one is `Assets/_Game/Art/Layout/PH_Turret_s0_v01.fbx`: Layout's grey box from `tools/blender/make_ld_turret_s0.py`. It has the right nodes (`TUR_Pivot`, `TUR_Muzzle`, `TUR_AmmoIn`) and the code already turns it.
- Its muzzle needs a fix in code (Turret.cs:138-153).
- Stand-in: use it as is, a grey stage-0 mechanic model, for Thursday. Art can replace it later at the same node names.
- Icons exist (`ICON_hotbar_Turret_v01.png`). Sounds: `gun_shot_0[1-4].wav`.

## 4. Proposed prices (frank: dry run 7 can't price the bars)

**What dry run 7 showed:**
- The bot made **0 bars**: it never got bars out of the smelter (a bot gap).
- Bars by raid 2-3 therefore come from the rates, not from the run:
  - hand mining 3 s per ore, sack 10;
  - the iron field is ~75 m out, about 35 s there and back plus 30 s mining;
  - smelting is 1 ore → 1 bar at 4 s.
- So one iron trip is about 10 bars every ~1.3 min of a player's time. A player who splits time with coal has roughly 30-60 bars of income by raid 2 (min 18).
- It competes with clips (4 bars each), the field burner (2 bars + 5 scrap) and drills.

**Scrap (from the run and the knobs):**
- Pile: 30.
- Minus the smelter: 6.
- Minus a field burner, if built: 5.
- Plus kills: 2 each, so about 6 by raid 3.
- About **19-30 scrap** at raid 3.

**Proposal:**

| | Bars | Scrap |
|---|---|---|
| Turret | **24 iron bars** (6 clips' worth, about 2.5 iron trips) | **12 scrap** (more than a third of what you hold; the scarce part) |
| Rebuild the wreck | 12 bars | 6 scrap |

- Unlocks after raid 2. Buying it means skipping about 6 clips, or the drill, for one raid interval: "exactly one around raid 2-3".
- Knobs: `ring1_turret_bars` 24, `ring1_turret_scrap` 12, `ring1_turret_rebuild_share` 0.5.
- h's bot runs set the final numbers. If the bot affords it before raid 2 ends, raise the bars, not the scrap.

**Risks:**
- Today's `turret_dmg` 1 at 4 rounds/s against 7-hit raiders kills one in about 2 s inside 18 m. With 30 rounds loaded, that is about 4 kills per full load before misses. That is likely **too strong** for h ("raid 3 holds with 0-1 deaths, turret lost 1 in 5"). Expect to lower the rate or the damage, or to rely on the 8-hp building plus aggro.
- If the director's weak-point rule lands first, the turret's damage must go through the same zones, or it ignores the plating. Decide that before TUR-1 starts.
