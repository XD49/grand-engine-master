# World Book: play facts for the cross-check (Systems)

office-Systems, 2026-12-02. These are the mechanics that lore must not contradict, each with its source. Systems checks every chapter against this list, and chapter 10 (world rules in play) grows from it. All are **locked** unless marked otherwise. Numbers are live knobs and may be retuned; the **rule** is what the lore must respect, not the exact number.

## For chapter 1 (the world in one page)
- **Shipping drives the raids.** Raids come from the Grand Engine shipping (Noise), never from build progress or play time. A slow builder gets no calmer game. (sys-loop note, sys-pressure.) *Lore hook: the engine's work is what calls the swarm; the louder it runs, the more comes.*
- **Surges and rests.** Fewer, bigger raids with real calm between them, and each surge a little stronger than the last. (sys-pressure B.) *Lore must not promise endless constant attack, or total peace.*
- **Heat = build area = power.** The engine's heat is one circle from its centre. Inside it the frost melts and you can build. Every building needs heat to place, except walls on the Gasket footing. The circle starts small and grows 15 m each time a stage ends (the engine has shipped enough for the stage quota, `Power.Stage` = `Shift` index). It does not grow per ship, and opening a face adds no heat in M1 (`heat_face_bonus_m` 0). Frost line = power line = build line. (heat = build area, 2026-12-02.) *Lore hook: the land is frozen because the engines died; the Grand Engine's warmth is the only living ground.*
- **The frost never takes earned ground back.** A cold or idle engine only runs machines at half speed. A meltdown blacks out power for 25 s. During the blackout the *drawn* frost creeps in to the engine face, then pulls back at 2 m/s once the engine relights (about 13 s at stage 0, about 43 s at stage 4). This is look only: what can be built and where power reaches never move. (`Power.cs` TickCreep, `heat_blackout_creep`, `heat_warm_mps`.)
- **The engine starts as a ruin and rebuilds** as you progress. (eng-throne-pyramid.) In the build, faces open through breach raids (`Fight.OpenCount`), a separate clock from the heat stages (ch 10 GAP 8).
- **Cracked to 0%:** Locked says all buildings stop until mended; the build still ends the run (`Shift.EngineDark`). Lore should follow the Locked rule (ch 10 GAP 9).
- **Veins never run out.** Expansion is pulled by richer and far-only ores, not by running dry. (sys-veins.) *Lore must not say the land is being drained empty.*
- **Building vs fighting is "rising, factory first".** Fighting grows with breaches, dens and missions. (sys-split.)
- **Bars come out of the engine onto the shelf; never taken from the engine by hand.** The fountain at ignition is sparks only. (sys-bar-landing, rev-playtest-1.)
- **Hardcore fights.** Enemies break your base, and rebuilding costs the full price. (sys-first-raid note.)
- **Raids come from the smoke fronts (the Blow-by):** broad swarms from wide fog fronts that shift each surge, hitting the Gasket wall, which has one 25 m port per face. (ld-raid-routes R3, ld-court-r3, port 25 m.)
- **The nest (burrow)** is a fight you choose from tier 1. It has very high health. It is where the player first learns the airstrike. Cleared, it becomes the **Warm Crater**, a later-phase fuel source (no tier set). (sys-loop, sys-nest.)
- **Call-downs:** every call-down is revved, and the shift quality sets how well it lands (to confirm in playtests). Power Stroke is the first; the second comes late in tier 2. The director's list for later: airstrike, airdropped turret, supply drop (**not carded yet**). (sys-revshift, sys-calldowns.)
- **The wall:** one medium wall, 4 m tall, breaks at about Factorio's rate. Every raid breaks in, and a breach means a fight. A wall you can walk on comes later. (Wall v3.)

## For the Glowplug entry (chapter 5)
- **Name and job:** the Glowplug hunts the Master (the Driver), not resources. Siphons steal; Glowplugs come for you. (gm-hunter-name, director 2026-12-01: one enemy steals, one tries to kill you.) The name is on screen.
- **Tell → dodge:** its head glows, then it leaps. The tell starts at about 0.85 of the leap length, and a dash during the tell dodges it. *The lore and art must keep the glow before the leap, because the mechanic depends on it.*
- **Numbers (sys-fight-numbers-v1, knobs `fight_hunter_*`):** health 6 shots; speed 6 m/s; pounce 25 damage from 10 m, 0.5 s in the air; up close it claws 12 every 0.6 s. Player 100 hp, so 4 pounces or 9 claws down you.
- **Built under sys-first-raid ("Build it, all numbers as knobs"):** the tell is 0.5 s (`hunter_pounce_tell_s`). After a missed pounce it is stuck for 1.5 s (`hunter_recover_s`). While the Master is down, it guards the nearest Siphon. Each kill adds 0.03 to the Power Stroke charge (`hunter_kill_charge`; a ship gives about 0.1). It never touches ore or buildings.
- **Behaviour (Coder 2's fight knobs, live but not on a card):** at most 2 Glowplugs may pounce at once, never on the same beat. They circle at about 5.5 m, jink sideways, and flank-dash (14 m/s) to land about 120° off your aim, so they come from the side.
- **First raid:** 10 Siphons + 3 Glowplugs. Glowplug damage is ×0.75 in the first raid only (`first_raid_hunter_dmg_mult`). The first raid is taught in waves that **must not feel like waves**.
- **Kill reward K1 (visual only):** a tank burst + Gusher on death. No weak spot and no chain blast; it changes no fight numbers ("try first").
- **Watch for a mismatch:** the pitch line "Siphons want your fuel" is still right, but since fight numbers v1 **Siphons also strike you within 8 m** (strike, back off, return). The lore should allow a Siphon to fight when cornered or close, not show it as harmless.
