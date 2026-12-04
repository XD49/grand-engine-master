# The director's playtest 4 Dec: the plan (home Lead, FOR APPROVAL, nothing changed yet)

**Played:** 8b4fcab, the recode + third person, on PC1. 14 min; log `reports/playtest/2026-12-04_22-39_director_play.jsonl` (coder2/review 7392c89).
**Code facts:** read at 8b4fcab, with file:line references. Effort is in coder-days (rough; the AI coders have been faster).

## 0. "The game closed itself after the first raid"
**Not a bug.** Coder 2 sent a "stop Play" command while waiting on its editor check. It thought the editor had started Play by itself, but it was the director playing. The log shows a normal stop, with no crash and no error. Fixed in the process: once an editor is handed to the director, no chat sends it any commands.

## A. Engine needle, heat and the first start
**Today:**
- On F, the needle jumps to the idle rpm (750, `idle_rpm` knob) even when cold, because the start is clamped up to base heat (`EngineView.cs:134-139`).
- With no revving, heat does NOT fall during a burn, so the needle sits flat until the fuel runs out (`EngineCore.cs:786-803`).
- The heat-to-rpm curve already exists (`HeatRpm`: 0 → 750 at base heat → 1400 hot), but it only drives the pistons AFTER a run.
- The hand-crank start is designed and locked (`Design - hand crank.md`, Jump start A) but **not built**.

**What the director wants:** the needle and pistons start where the heat is. With no rev, they slowly fall as the engine cools and stop at heat 0. A cold first start begins at 0. 700 is the standard idle; hotter goes higher on the existing curve.

| Option | What | Effort |
|---|---|---|
| **A1 (pick)** | On F, the rev = `HeatRpm(heat)` with no clamp. Burning with no Q makes the heat cool slowly (new knob `burn_idle_cool`), so the needle and pistons follow down. At heat 0 the engine stalls (fuel kept). `idle_rpm` 750 → **700**. The gauge also shows the fall after a run. | ~1 day |
| **A2 (next)** | The cold first start = the **hand crank** (already designed: rhythm taps build momentum, it can stall, a starter upgrade later). Old-car-hard. Tuned in the Lab, then a Gym bench, then the game (the feel workflow). | ~2-3 days + tuning with you |

**Note:** the old Playtest 2 note said "never start from 0, base ~700-800". A1 + A2 replace it: cold = 0, the crank brings it to idle, and a warm engine starts at its heat.

## B. Research
**Today (from the log):**
- The director queued "inserters" (= **Better inserters**) at 2:15. It "started" at 6:13, but **no Lab was ever placed**, so it never finished.
- Better inserters doesn't unlock the Inserter anyway: it only makes inserters faster (`Progress.cs:86`). In the tutorial, the Inserter unlocks after you place 20 belts (`Tutorial.cs:197`). The director placed ~18.
- The "Locked: research Better inserters" message points at the wrong thing (`Progress.cs:184-188`). Two bugs.

| Item | What | Effort |
|---|---|---|
| **B1 (bug fix)** | The locked message tells the real way ("place 20 belts" / "needs research X"). Research can't start without a Lab, and it says "build a Lab". Same fix for Belt and Drill. | ~0.5 day |
| **B2 (design)** | A **research currency like Factorio's science packs**. Today each tech costs its own mix of bars/gears/circuits, paid up front, which means reading many ore counts. That's a chore. | Systems spec first |

**B2 options:**
- **(a) Tier keys (pick).** One crafted "key" per tier, e.g. tier 0 = 1 iron bar + 1 copper bar in an Assembler. Labs eat keys while researching, and each tech says "30 tier-0 keys". It's Factorio's red/green packs. The names are already in the Lexicon (Plug / Cam / Crown).
- **(b)** Systems' existing "doses" spec: keep the mixed parts, but eat them slowly while researching. Less of a change, still the chore.
- **(c)** One currency for all research (embers). Simplest, but no Factorio logistics puzzle.

## C. Hotbar, inventory and camera (discussed with the director 4 Dec; replaces C1/C2/C3)
**Today:** building is locked to the Build (iso) view (`Builder.cs:57`). The code switches between a Fight mode and a Build mode. The move between the views is a 60° lens the whole way and then snaps to iso (`IsoCamera.cs:61-79`), so it "pops".

**The director's direction:** like Minecraft + Factorio. **What you hold is what the mouse does.** The camera is a view, not a mode. Only third person and iso (no first person).

**C4: the held item is the action**
- **Hotbar:** one row of 10 at the bottom. The wheel or 1-0 picks the slot. The gun is a hotbar item like any building or tool.
- **Inventory (director, 4 Dec): ONE tab, like Factorio, no category tabs.** One grid of slots holds everything: ore, bars, parts, buildings, the gun, ammo. Each slot holds one item type up to its stack size. Drag items onto the hotbar.
  - **Factorio for reference:** the main inventory is **80 slots** (10 x 8). The Toolbelt research adds +10, and armour/equipment adds more. Stack sizes are per item: ore 50, plates 100, belts 100, inserters/machines 50. Its quickbar slots are shortcuts to inventory items, not extra storage (the same for our hotbar).
  - **Our start (Lead proposal, Systems tunes):** **40 slots** (4 x 10). Our factory is ~4x shorter, so a smaller bag still holds a full early build; one later research adds +10 ("bigger pack"). Stacks: ore 50, bars 100, belts 100, other buildings 50, gears/parts 100.
- **C6: remove the ore stack on the player's back (director, 4 Dec).** Today picked-up ore shows as coloured cubes piled on the back, but only the first 18 are drawn (`Engineer.cs:443-462`), so it misleads about how much you carry. Remove it. Ore goes into the inventory as counted stacks, and the HUD shows the real numbers. Small (~0.5 day; part of C4). Open for Systems: the down/spill rule now drops ore from the inventory instead of the back pile.

| You hold | Left click | Right click | Other |
|---|---|---|---|
| A building (Belt, Drill...) | place it (ghost under the crosshair / cursor) | hold over a building = remove it (Factorio style) | R rotate; middle click = pick up the type under the cursor (Factorio "pipette") |
| The gun | shoot | aim | reload |
| Empty hand / a tool | mine ore, pick up | hold over a building = remove it | E use/open |

- **In iso (Factorio style):** the same rules, aimed at the mouse cursor. You can shoot in iso too (aim at the cursor), so players choose their view.
- **Iso has 2 rows:**
  - **top row:** the same scrollable hotbar as in third person
  - **second row:** a clickable building palette, so you click any building and place it straight away. This makes iso the easy building view on purpose.
- **Order of work:** UI mockup card first (hotbar 1 row, iso 2 rows, inventory tabs), then code.
- **Effort:** ~4-6 coder days. Coder 1 does the hotbar, building and inventory; Coder 2 does the gun as an item, plus shooting in iso. This removes the Fight/Build mode split.

**C5: smooth view switch (the director's focal-length idea = a dolly zoom)**
- While the camera glides from third person to iso, the lens narrows and the camera pulls back to keep the framing, so the picture flattens into iso and the switch can't be seen. The reverse happens going back.
- **Limit to check on the Gym bench:** a ~2° lens means ~700 m away, and shadows and fog break there. The plan is to narrow to ~8-10° (~150 m), then blend the last bit of perspective straight into iso.
- **Effort:** ~0.5-1 day + a look with the director.

## D. Choose which ore goes onto the tray
**Today:** an ore filter exists (Iron/Copper/Aurite toggles in the engine window), but:
- you can only open it by clicking the engine in Build view
- it only stops inserters and belts, not ore you drop by hand

| Option | What | Effort |
|---|---|---|
| **D1 (pick)** | E on the engine/tray in third person opens the engine window. The filter also applies to hand drops, so with mixed ore in your pack, only the allowed ore goes in. | ~1 day |
| D2 | A filter per tray (each tray picks its ore). More Factorio, more UI. | +1-2 days, later if needed |

## E. The fight
**Today:**
- Siphons only fight the player within 8 m (the locked fight-numbers spec). Being shot does NOT change their target (`Gleaner.cs:618-631`). The gun reaches 25 m, so you shoot and they ignore you: "playing catch".
- Glowplugs always hunt you. A Knocker charges you when hit.
- The first raid: 10 Siphons + 3 Glowplugs.
- Raider ladder B (tougher raiders) is built, but OFF.

| Option | What | Effort |
|---|---|---|
| **E1 (pick)** | **Shot = they turn on you.** Any raider you hit drops its ore run and attacks the shooter for ~6 s; its group mates within 10 m join. | ~0.5 day |
| **E2 (pick)** | Close = attack. Every raider within **12 m** goes for you (8 m today). | knob |

### E3: harder, Factorio/Helldivers-hard (director, 4 Dec: harder and tougher, but NOT earlier; the first raid stays at ~12 min)
**Why it's easy today (knobs.csv at 8b4fcab):**
1. **Little total health.** A Siphon dies in 3 shots, a Glowplug in 6. The gun fires 10/s with a 30 mag. The whole first raid (10 Siphons + 3 Glowplugs) = **48 shots = under 5 s of trigger, less than 2 mags.**
2. **It trickles in.** The first raid comes in 6 groups spread over 60-150 s, so you only ever face 2-3 at once. Nothing overwhelms.
3. **A mercy system.** When you're under pressure ("Strain"), the next wave WAITS (`wave_hold_strain` 80), and if it stays high the last wave SHRINKS by 30%. The game backs off exactly when it should hurt.
4. **First-raid softeners.** Glowplug damage x0.75 in the first raid, and Siphon aggro only 5 m.
5. **They ignore you.** Siphons go for ore, not you (fixed by E1/E2).

**What makes Factorio and Helldivers hard (research):**
- **Factorio:**
  - Biters come as ONE group at once, and they come for your factory, so you must answer.
  - They evolve (small → medium → big; health 15 → 75 → 375) and gain resistances, so your old gun stops working and you must upgrade.
  - Spitters attack from range.
  - No mercy system.
- **Helldivers 2:**
  - Any bug can call a **breach** that keeps spawning bugs until it closes itself, so a slow fight grows. Kill the caller fast or get flooded.
  - Pressure comes from every side.
  - Heavy units need a specific answer, so you have to move.

**Options (all keep the first raid at ~12 min):**
| # | What | Change | Effort |
|---|---|---|---|
| **E3a (pick)** | **Arrive together** | First raid in 2 big groups (not 6), spread 20-40 s (not 60-150). Waves 3, gap 14 s kept | knobs |
| **E3b (pick)** | **No mercy** | Turn off wave hold + wave shrink (keep Strain only for music/sound later). Remove the first-raid softeners | knobs |
| **E3c (pick)** | **More, faster, tougher** | First raid ~24 Siphons + 5 Glowplugs (~130 shots ≈ 4-5 mags); Siphon health 3 → 4, speed 5 → 6 m/s (you sprint 6.75: you can just outrun them, not forever) | knobs + Systems tune |
| **E3d (pick)** | **Evolution = ladder B ON** | Raiders grow tougher raid by raid (Factorio evolution); later raids need the next gun/ammo upgrade | built, switch on + tune |
| **E3e (pick)** | **Call for help (Helldivers breach)** | A Siphon that is shot but not killed within ~3 s shrieks (a clear tell + sound); a new group comes to that spot. Kill fast, or it grows | ~1 day (Coder 2) |
| E3f | Ranged raider (like a spitter) | A new raider that hits from range, so you can't stand still | new content: M1 OUT today, a director call |
| E3g | Ammo from the factory | Bullets are crafted (as in Factorio), so a bad factory = a weak fight | design (Systems), later |

**The target for the first raid (Systems tunes, then we test on the Gym bench and with you):** playing well, you end it at ~40-60% health; careless, you go down. It takes 4-5 mags. At its peak 10+ raiders are on screen.

## Order (my proposal)
1. **Recode part 1 into main.** It needs your yes. None of these notes is a recode bug.
2. **Quick fixes now:** B1 (the research message and the Lab check) + E1/E2 (fight back). ~1 day. These are bugs and feel, and they are cheap.
3. **Recode part 2** (the co-op items; you asked for the recode first) **+ cut omens and gifts** (your call on 12-04, option b). This makes part 2 smaller: the pause rule goes, and only Restart stays. Systems retunes the stages, then one new bot baseline.
4. **M1, in this order:** E3a-e (fight: harder, not earlier), C4 + C5 + C6 (hotbar, one-tab inventory, view switch, no back pile; after the UI mockup), A1 → A2 (engine start + crank), D1 (the tray filter), B2 (research keys, after the Systems spec).

## What I need from you
1. A **yes** (or changes) to the picks: A1+A2, B1+B2(a), C4+C5+C6, D1, E1+E2 + E3a-e.
2. The **order**: as above, or your notes before recode part 2?
3. Your recode sign-off: a **yes** puts part 1 into main.
