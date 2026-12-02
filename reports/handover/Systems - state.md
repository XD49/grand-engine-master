# Systems: running state

**Owner:** office-Systems (office PC, since 2026-12-02). **Last update:** 2026-12-02, second stretch (beat check, bot plan, bar-drop check).
Either PC can pick Systems up from this file. Older history: `reports/handover/Systems - handover to office.md` and `reports/session-log/Systems - handover.md`.

## How Systems works on the office PC
- Worktree `D:\Game Dev\Grand Engine Master\wt-systems` (branch `office-systems`). **From 2026-12-02 (brief 5) only a Lead commits:** Systems leaves files uncommitted there; the Office Lead commits and pushes them as `office/systems`. Pull night (`git pull --rebase --autostash origin night/engine-draft1-unity`) before reading.
- Report to the Office Lead only. Bot runs happen on PC1 at home: Systems writes the bot plan, the Office Lead relays it.
- Not on this PC: Blender, ComfyUI, GPU work, anything in `GrandEngine/Assets` (knobs.csv rows only when a Lead says so).

## Open tasks

| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| fight (track 3) | Fight numbers from the Helldivers research | **Locked** (sys-fight-numbers-v1). `fight_*` knobs in knobs.csv. **Bot plan written** (`reports/Systems - Bot plan R3 fight surge.md`, batches 1–3), sent to the Office Lead for PC1. Waiting on logs. | `reports/Systems - Fight numbers from Helldivers research.md`; chart `ArtSource/Board/Fight/fight_ttk.png` | Bot pass shows about 1 down per 4 raids and a survivable first raid (10 Siphons + 3 hunters). Too hard: `fight_siphon_aggro_m` 8 → 5 first. Retune written up. |
| bar drop | Bar drop from 3 face mouths + VFX-only fountain | **Build checked (code read): pass.** **Bar pile: director yes (2026-12-02).** Coder spec written: `reports/Systems - Bar pile on the shelf (Coder spec).md` (the pile is drawn from the counts, 14 slots per zone, extras hide, Alt shows the true count). With the Office Lead for Coder 1. Next: check it on the build. **Bar openings settled with GM (Art's gap): 3 openings at −3/0/+3 as built, the centre at the Casting Wheel notch; Art keeps the v13 ±3 holes and adds the centre.** | `reports/Systems - Bar shoot-out landing options.md`; PC1 folder `reports/playtest/greybox-v08-bardrop-2026-12-02` | Each bar drops from its zone's mouth onto its own zone; sparks die in the air. |
| GM ask | "~1.6 s ship-to-beam beat" for the REV view | **Done:** keep `ship_beam_delay_s` 1.6 (range 1.4–2.0). Reported to the Office Lead. | `reports/Systems - Ship-to-beam beat.md` | Done. Watch: about 3.7 s of camera after each ship + the no-walk rule. |
| #3 / R3 | R3 smoke fronts verdict | **Waiting on PC1 logs.** The a03e855 set was cut off. All six passes are rerun in batch 1 of the bot plan. | `reports/Systems - R3 smoke fronts numbers.md`; `reports/playtest/PC1_report_2026-12-02.md` | Undefended runs wreck 3–10 buildings, defended hold, raids at the planned rate. `front_holes_max` 3 is a csv change only. |
| first-10 | First-10 retune list | First-tech costs in (4ea8bb0). Rest waits on the director's play. | "First-10 retune list" in `reports/session-log/Systems - handover.md` | After the director plays: apply the list; raise the carry-cap question (no cap; the bot held 1045 ore). |
| B (locked) | Growing surges | Two variants in bot plan batch 2: S1 live 0.03/0.25, S2 Retune 3's 0.05/0.5. The director picks from the logs (Office Lead, 2026-12-02). | `reports/Systems - Build A retune 3.md` | Strain bands hold; late tier 1 ≈ 1 down per 4 raids. |
| #34 | Wall v3 (`wall_hp` 60) | Built. Checked in bot plan runs 1b, 1e, 2a–2d; the camera fade goes on the director's play. | `reports/Systems - Wall v3.md` | Raiders break in as planned; camera fade works. |
| #10 | Bot test plans R11–R13 (slow builder, fast builder, never ships; 60 min each) | Next, after R3 is clean. | `reports/Systems - Bot test plans R11-R13.md`, `reports/Systems - decision log.md` | Runs asked for through the Lead; logs read. |

Work-list rows #20, #30 and #42 are closed (Home Lead, fbfbb21). #36 first raid fight: card up.

## Numbers and decisions not yet in a report
- **Surge ramp:** knobs.csv has 0.03 / 0.25 (live); Build A retune 3 says 0.05 / 0.5. Both are in the bot plan; nothing is locked.
- **Regen:** live values `regen_delay` 4 / `regen_rate` 8 (knobs.csv). The 7 / 4 in Fight.cs:17–18 are unused fallbacks.
- **Fight model behind the chart:** time to kill = (hp / (damage × hit chance) − 1) / rate. Hit chance = (half-width / (range × tan(spread)))², capped at 1. Half-widths: Siphon 0.35, hunter 0.40, Knocker 0.60 m. Damage 1 up to 12 m, then linear to 0.25 at 25 m.
- **Bar drop timing:** a forge tick is `GameState.BarTime` 1.0 s ÷ burn speed; late burns ≈ 14 bars/s (≈ 5 per mouth). Keep the 40 on-screen cap.
- **Helldivers research gaps (unverified):** enemy speeds in m/s, melee swing rates, the Trooper's range. Our speeds stay at today's values.
- **Rev playtest lock (rev-playtest-1):** bars only from the P2 shelf, never by hand; no walking during a rev. Check the bar-drop spec still fits.

## Same-page check (brief 5)
- Read the hub (`reports/handover/Studio hub - all board decisions.md`) and brief 5. Sent the Office Lead the locked/open summary on 2026-12-02; waiting for the check.
- **Fixed by the Office Lead (same-page check passed):** the Warm Crater fuel unlocks "in a later phase" (no tier set). What is locked for **late tier 2 is the second call-down after Power Stroke** (sys-calldowns A). The nest is where you first learn the airstrike.
- Director's notes to keep in mind: waves must not feel like waves; enemies break the base and rebuilding costs the same (hardcore); the nest is where the airstrike is first learned; call-downs are airstrike, airdropped turret and supply drop (no card yet); K1 kill reward is "try first".
- **World Book approved (2026-12-02, plan in `reports/world-book/00 - Plan (approved with changes).md`).** Systems cross-checks every chapter so the lore never contradicts the mechanics; rule 9 is lifted for the book (notes go direct to GM `local_5fa89177-4b61-4cae-a703-a59670819970`, with a copy to the Office Lead; notes to Art and other departments go through the Office Lead). Systems owns ch 10 (world rules in play), written after the samples.
- Play-facts list written: `reports/world-book/Systems - play facts for cross-check.md` (uncommitted). Sent to GM. **Samples cross-checked 2026-12-02** (GM `wt-gm/reports/world-book/01 …` and `05a …`). Notes sent to GM with a copy to the Office Lead: orbit 5.5 m and 2 pounce tokens; kill charge 0.03 is live (not a gap); frost grows per stage, not per ship; first raid is 10 Siphons + 3 Glowplugs; death spark is visual only; birds out, with lanterns showing in the fog as my suggestion. Ch1 GAP 6 (frost after a stall) answered and closed: earned ground is never lost, and the meltdown creep is look only; no card. GM applied all fixes. Next: ch 10, after the samples pass.
- Home departments are paused: the bar pile spec and the PC1 bot plan wait at home.

## World Book (director 2026-12-02 ~16:00Z: the book is the main job; PC1 plans and build work wait)
- **Ch 10 draft v0 written:** `reports/world-book/10 - World rules in play.md` (11 rules: Locked/Built basis, how each is felt, lore link; 7 GAPS; no new PROPOSED). Uncommitted. Now 9 GAPS: GAP 8 two clocks (heat per shipping stage vs faces opened by breach raids, `heat_face_bonus_m` 0; needs a Systems options card later), GAP 9 cracked to 0% ends the run in code (`Shift.EngineDark`) vs Locked "buildings stop until mended" (Coder item, waits). Next: GM cross-check, then fold in notes; cross-check GM's ch 2–6 as they come.
- **Correction made (2026-12-02):** heat grows 15 m per *shipping stage* (stage quota met; `Power.Stage` = `Shift` index), not per rebuild or per face. Fixed in ch 10 rule 1 and the play-facts file; GM told to fix the ch 1 line.
- **Ch 2 + ch 3 cross-checked** (GM's office/gm 4f444df and ch 3 on disk): notes sent to GM, cc Office Lead. No hard clashes. Main points: no Burnout craters in M1 (keep distinct from Warm Crater); "world cooling" must not mean land refreezes; bars come out one per forge tick after the ship; Siphons steal from the shelf too; GAP 4 = two clocks; GAP 5 = mend built, 0% ends the run in code.
- **Ch 4–6 cross-checked** (office/gm a04f21b); notes sent to GM, cc Office Lead. Ch 10 v0 pushed by the Office Lead as 145ed2c; later edits (GAPs 8–10) uncommitted.
  - GAP 8 corrected: heat lights open faces' quarters; faces open by pry bar (one per tier complete) + breach fight. Radius by shipping stage.
  - GAP 10 new: `Power.HeatR` swells 6% per gear step above x1 for the 40 s after-ship lift, then eases back (breathing edge vs "never shrinks").
  - My answers to GM (Systems picks, not locked): no night frost; M1 = Home only, points of interest later except the nest; first nest outside the Gasket past ring 2 on the front side (code still uses the old 120 m ground, Nest.cs Make: Coder item); Knocker comes with the first nest (herald guard; every 2nd raid from +10 min, every raid from +30 min); Sound's 3-knock charge tell ok in principle, needs a knob.
- GM applied all ch 1–3 fixes. GM's ch 10 notes folded in: GAP 4 closed, Noise = ring on screen, Knocker answered (smashes anything en route to the nearest open face; charge on hit 3 s at 6 m/s, no charge tell; comes with the first nest).
- Sound (via Office Lead relay): Knocker charge tell 3 knocks ~0.6 s = yes, PROPOSED, needs a knob `fight_knocker_charge_tell_s` (home build work); bar tick base 1/s (+15%/gear step, fire, research), about 1–3/s, so the 6/s sound cap rarely triggers.
- GM applied ch 4–6 notes. Open Systems items now live in GM's ch 11 §2 (S1–S10) and Coder items in §5 (C1–C6). Told GM: S10's 14.3/s is the shelf pick-up capacity, not the drop rate (drops ~1–3/s); C2 has a twin in Nest.cs:167 ("NEST DESTROYED BOUNTY ... x3!"); my pick is a flat reward with no odds text (director call).
- **Raider size and toughness ladder v0** written (director's World Book job via Office Lead): `reports/world-book/Systems - Raider size and toughness ladder v0.md`, uncommitted, all PROPOSED. Pick A for M1: Siphon 1.3 m hp 3; Glowplug ~2.5 m long hp 8; Knocker ~4 m tall hp 30, front gun x0.25, points 10. B adds a giant nest guard 8–10 m, hp 300, weak spot (later card). Heights sent to the Office Lead for Art. Waits on the director's pick; then a card + bot runs at home.
- Board card written: `reports/board/of-sys-raider-size.json` (id of-sys-raider-size, options a / b / keep, recommended a), uncommitted; the Office Lead adds Art's size chart. B's giant = GM's Seizer (05b); first nest keeps the herald Knocker, Seizer from the 2nd nest with the Knocker as escort.
- **Raider ladder DECIDED: B** (director, of-sys-raider-size, 16:36Z). Ladder v1: `reports/world-book/Systems - Raider size and toughness ladder v1 (decided).md`. Coder list + bot plan L1–L3: `reports/Systems - Raider ladder v1 Coder list.md`. Both uncommitted. Siphon 1.3 m/3; Glowplug ~3 m/10, pounce 12 m; Knocker ~5 m/40, front x0.25, hit 40/charge 35, points 14; Seizer 8–10 m, hp 200, x0.1 except the firebox, from the 2nd nest with the Knocker as escort. My own starting values (not on the card): Seizer hp 200, Stroke x2, stomp 40, seize break 20, cold x0.6/x1.5.
- **QUEUED (do not start until the Office Lead says so; after the World Book):** jump-start proposal. Locked row coder-integrity-0: at Integrity 0 the engine goes dark, all buildings stop, and the Master mends it by hand-feeding parts + a ship. Problem: a player with no gears/parts can get stuck. Write options with a pick (e.g. a hand-crank jump start, a parts floor or salvage source, a slow self-mend), then send to the Office Lead.
- **Next:** fold in any further GM/Sound replies; wait for ch 7–9/11 if Systems is asked.

## Next step
- The bot plan goes to PC1 after Coder 1's plans 4+5 land (Office Lead, 2026-12-02). The branch is with the Home Lead for merging.
- Bar pile spec sent (uncommitted, for the Office Lead to commit).
Wait for the PC1 logs from the bot plan, then give the R3 verdict, the fight retune and the surge pick. Then R11–R13. Possible meanwhile: the lasting shelf pile, if the director says yes.
