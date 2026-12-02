# World Book 10: World rules in play
**Lead:** Systems. **Cross-check:** GM. Draft v0, 2026-12-02 (office-Systems).

**What this chapter is for:** each rule of the world shows up as something the player does, sees and feels. This chapter ties each rule to its mechanic, so lore, art, sound and UI never promise something the game doesn't do, and the game never does something the lore can't explain.

**How to read it** (same as chapter 1):
- **Locked** = a row in `reports/Studio - Locked.md` or a decided board card, cited by date and card.
- **Built** = live in the game today under a decided card, with its knob. Numbers are knobs and may be retuned in playtests. **The rule is what the lore must respect, not the exact number.**
- **PROPOSED** = new; it goes to the director on a card and counts for nothing until then.
- **GAP** = missing or contradicting; written down, never fixed silently.

The words in "What the player sees" are engine words only. Code names (knobs) are for the team and never shown.

---

## 1. Heat is life: warm ground = build ground = power
**Locked:** 12-02 (director) heat = build area; frost-edge (12-02); ld-buildline A; art-frozen-ground.

| Rule | How it works | Felt in play |
|---|---|---|
| One warm circle | The engine's heat is a circle from its centre. Inside it the frost is gone, you can build, and power reaches. **Frost line = power line = build line.** | You can see where you may build by looking at the ground. No separate grid overlay is needed. |
| It grows with the engine | The radius is 50 m at stage 0 and grows 15 m per stage (50 / 65 / 80 / 95 / 110). A **stage** ends when the engine has shipped enough (the stage's quota, `Shift.cs`), so the heat jumps outward at each stage end, not on every ship. | Each stage you complete pushes the frost back. The newly warmed ground is a reward you can walk onto: new ore, room for the next belt line. |
| Faces open one by one | Only the open faces' quarters are warm; sealed quarters stop at a straight diagonal. The south face opens first, at the first ignition. A newly opened face's warmth **rolls out at 2 m/s** (`heat_warm_mps`). | You watch the frost pull back across a new quarter after you open it: a visible "the engine is waking" beat. |
| Everything needs heat except the wall | Every building needs heat to place, belts and chests too. **The one exception: walls on the Gasket footing** are always buildable. Walls need no power; future turrets will need heat. | You can always reseal the Gasket, even far out in the cold. Everything else ties your factory to the engine's warmth. |
| Frozen ore | Ore in sealed quarters sits under frost crust until that face opens (`frozen_slots`), then thaws. | The ore is visible but locked: it's a promise of the next face. |
| Soft edge | The frost edge is a soft gradient, with its mid tone on the build line (4 m of fade each side). | The line reads as natural ground, not a UI border. |

**Lore link (ch 1):** the God Engines' heat once warmed the land; the Grand Engine's warmth is the only living ground left. *"Each time the engine wakes a step further, the frost pulls back."* (A step = a stage of shipping. The visual rebuild by sides is a separate clock, see GAP 8.)

## 2. Earned ground is never lost
**Built** (`Power.cs`; Systems' radial heat doc):
- **A cold engine** (no burn for 20 s at tier 0, 10 s from tier 1) runs every machine at **half speed**. The frost does not come back.
- **A meltdown** blacks out power for **25 s**. During the blackout the drawn frost creeps in from the edge up to the engine face, then pulls back at 2 m/s once the engine relights (about 13 s at stage 0, about 43 s at stage 4). **This is look only:** what you can build and where power reaches never move.
- **Felt:** a meltdown is frightening and visible, the cold rushing in like the Great Burnout in small, but it never takes your progress. A slow player is never pushed back. (GM closed ch 1 GAP 6 with this, 12-02.)

## 3. The engine's work is loud: shipping calls the swarm
**Locked:** 12-01 sys-loop (director's note: "raid rate must be driven by engine shipping, not by building progression or play time"), sys-pressure B.

| Rule | How it works (built, Tension director) | Felt in play |
|---|---|---|
| Ships make Noise | Each ship adds Noise: about 7 for an average ship, at most 30 for a huge one (`noise_per_ship`, `noise_ship_cap`). A raid comes at 100. With no ships, Noise still creeps up 2 per minute (`noise_floor_per_min`). | The more you run the engine, the sooner they come. A big ship is a big reward **and** a loud one. |
| Not time, not building | Building, mining and waiting add no Noise beyond the slow floor. | A slow builder gets no calmer game, and a fast one isn't punished for building. Raids follow your engine, not your clock. |
| A real calm after each raid | For 120 s after a raid, Noise is frozen and no strays come (`relax_s`). | After a hard fight you get time to repair and rebuild. |
| The tell, then the raid | A raid gives a 5–7 s tell (8 s with a Knocker). **The tell waits up to 20 s for a running burn to ship** (`tell_burn_wait_s`). | A raid never cuts into a rev. You finish the ship, then you turn and fight. |
| The first raid is early and sure | The first raid comes by minute 12 even if Noise is low (`first_raid_by_min`, first-10 trial value). | Every new player meets the swarm in their first session. |

**Lore link:** *"Its noise draws what lives in the smoke"* (ch 1 §2). **Player word: Noise** (Locked, gm-names-v2-1). On screen it is a ring only; the word lives in the codex (UI ruling, HUD v1).

## 4. Surges and rests: the swarm grows
**Locked:** 12-01 sys-pressure B: "surge and rest. But each surge is slowly adding more intensity (adjust in play test)". sys-split: rising, factory first.
- **How it works:** fewer, bigger raids with a real calm between them. Each raid in a play session is a little bigger than the last (`surge_ramp`), up to a cap.
- **Amount: open.** Two variants go to the PC1 bot runs: 3% per raid up to +25% (live), or 5% up to +50% (Build A retune 3). The director picks from the logs.
- **Felt:** "always a little overwhelmed, never too much or too little" (director, sys-loop). Long stretches of pure factory time, broken by sharp fights that get harder as your factory grows.
- **Player words:** the hidden tension director is never shown. On screen, a raid is a raid; UI sets the words for the pause between (ch 9). "Surge" is a design word only (see GAP 4).

## 5. The swarm comes out of the smoke and breaks in
**Locked:** 12-02 ld-raid-routes R3 smoke fronts; ld-court-r3 port B; port 25 m (12-02); ld-gasket-far reading 1 (wall 49 m from the face); art-blowby-look A (rolling dark bank); Wall v3 (sys-wall-v2 note).

| Rule | How it works | Felt in play |
|---|---|---|
| Fronts, not spawn points | Raids come as broad swarms out of wide fog fronts that shift each surge. Big raids come on **2 fronts, split 60/40, at least 90° apart**, so one wall face can't cover both. | You can't build one choke point and forget it. The director: "it will be the hardest and I like it." |
| The Gasket | One square wall around the engine, 49 m out from every face, with **one 25 m port per face**. | The port is your gate for belts and for the swarm. |
| Walls are weak on purpose | One medium wall, 4 m tall, that breaks at about Factorio's rate (`wall_hp` 60: a lone Siphon takes about 60 s per tile, a pack of 8 about 8 s). **Every raid breaks in.** A wall you can walk on comes later. | A breach always means a fight, at the hole. Walls buy you time and pick the place; they never win alone. |

**Lore link:** the Cold Smoke is the God Engines' last breath; the fronts are the Blow-by (GM names). The raid tell in the world (no birds) is GM's combined proposal in ch 1 §8 item 7.

## 6. Enemies take, hunt and break
**Locked:** 12-01 director note (two enemy kinds: one steals, one tries to kill you); sys-first-raid (build it; waves must not feel like waves; enemies break your base; **rebuilding costs the full price**; combat is hardcore); 12-02 sys-fight-numbers-v1; gm-hunter-name.

| Enemy | What it wants | How it fights (Locked numbers) | Felt in play |
|---|---|---|---|
| **Siphon** | Your fuel and ore: spills first, then chests with items, then drills with a buffer. It steals from the bar shelf too. | 3 hp; a strike of 25 within 8 m (wind-up, hit, back off, come again); 5 m/s. | The thief you must chase down. It is not harmless: get close and it fights. |
| **Glowplug** | **You.** It never touches ore or buildings. | 6 hp; head glows 0.5 s, then a 25-damage leap from up to 10 m; claws 12 every 0.6 s up close; 6 m/s; up to 2 pounce at once, never on the same beat. Stuck 1.5 s after a miss. While you're down, it guards the nearest Siphon. | The glow is the warning; a dash in the glow dodges. Shoot it while it's stuck. |
| **Knocker** | Your buildings and walls. | 12 hp; a hit of 35; a charge of 30 at 6 m/s. | The brute that opens the wall and breaks your factory. |

- **The first raid:** 10 Siphons + 3 Glowplugs (Glowplug damage ×0.75 in this raid only). It's taught in groups that must feel like something natural happening, never "wave 2".
- **You are fragile:** 100 hp with regen; 3–4 hits put you down. Fights happen at 5–15 m (gun cap 25 m).
- **Losses are real:** buildings broken in a raid cost the full price to rebuild.

## 7. The factory arms the fight
**Locked:** 12-01 sys-rules-fight (the factory is your armoury), sys-revshift (every call-down is revved; shift quality sets how well it lands, to confirm in playtests), sys-calldowns A (second call-down late tier 2), sys-nest (the nest is where you first learn the airstrike).

| Rule | How it works | Felt in play |
|---|---|---|
| The Power Stroke charges from ships | About 10 average ships fill one stored Power Stroke. You can hold 2, with at least 15 s between them. One big ship fills at most 2 ships' worth (`stroke_*`). Each Glowplug kill adds a little (`hunter_kill_charge` 0.03; a ship gives about 0.1). | Running the engine well is how you get your strongest strike. The build half pays the fight half. |
| Revved call-downs | A call-down is fired through a rev, and how well you shift sets how well it lands. | The engine skill you learn in the factory is the same skill you use in a fight. |
| More call-downs later | The second call-down arrives late in tier 2. The director's list: airstrike, airdropped turret, supply drop. | Late game: you use them all the time against huge enemies. **Not carded yet (GAP 2).** |
| A good ship lifts the factory | After a ship, every machine runs faster, by up to the ship's multiplier, easing back to normal over 40 s (`Power.OnShip`). | A strong ship is felt across the whole base, not only as bars. |

## 8. Shipping: the rite you perform
**Locked:** 12-02 rev-playtest-1, sys-bar-landing, C3 (F only at the Pulpit), no pause after a shift (A), gm-rev-camera-v2, bar pile (director yes via the Office Lead, 12-02; spec `Systems - Bar pile on the shelf (Coder spec).md`, not built yet); built: `ship_beam_delay_s` 1.6.
- **You do the rite with your hands:** feed below at the hoppers, climb to the Pulpit, rev at the lever, shift in the window, pull to ship. You can't walk during a rev.
- **No pause after a shift:** the gas works again at once; the heat eases up over 0.6 s in the background, so shifts chain.
- **The ship:** the camera glides to the beam shot; the beam fires 1.6 s after the ship. Then the bars come out of the engine through three openings onto the shelf. **Bars are never taken out of the engine by hand.** They pile on the shelf (up to 14 shown per zone; past that they only count) until you, an inserter or a Siphon takes them.
- **The engine can rev again while bars wait on the shelf,** so the rite and the logistics don't block each other.

## 9. Pushing vs stopping: the sin was not stopping
**Locked:** 12-01 sys-rules-economy (honest odds, fair risk); ch 1 truth 4 (DRAFT moral thread).
- **How it works:** each push past the safe gear raises the reward and the chance of a meltdown. The danger is shown honestly on the gauge (the red zone, art-leverbox-v02). A meltdown costs the burn, blacks out power for 25 s, and returns a share as salvage and repair.
- **Felt:** a good ship at the right gear is the virtue; greed is answered by a small echo of the Great Burnout. The player always sees the risk before taking it.
- **Words:** push, redline, meltdown, ship. Never luck or betting words (code-casino-words).

## 10. The land rewards going out
**Locked:** 12-01 sys-veins (veins never run out), ld-map-rings L2 (three rings: close and safe, middle, far, rich and dangerous); ld-buildline (ore moved further from the wall).
- **How it works:** veins never run dry. The world pulls you outward with richer and far-only ores, and danger grows with distance.
- **Felt:** you expand because the far ore is better, not because home is empty. The land is frozen, not drained.
- **Lore must not say** the land is being emptied (see ch 1: "while they ran, the ground gave ore"; the ore is still there, frozen).

## 11. The nest and the Warm Crater
**Locked:** 12-01 sys-loop (a burrow you choose to fight from tier 1), sys-nest (Warm Crater).
- **The nest** is a fight you choose. It has very high health. Guns hurt it, but it is where you **first learn the airstrike** (the Power Stroke).
- **The Warm Crater:** cleared, the crater becomes a new resource, likely a new fuel beyond coal, **unlocked in a later phase** (no tier set). You come back to your first nest after many upgrades. The director's pick text: a heat tap makes your engine run hotter, so ships grow, **and so do the raids**.
- **Felt:** the place of your first big fight becomes a source of power later, and taking more power always calls more swarm (rule 3).

---

## 12. PROPOSED (new, for a card)
- **None new in this draft.** The chapter writes down Locked and Built rules only. The raid world tell is GM's proposal (ch 1 §8 item 7); Systems agrees, with lanterns showing in the fog as it comes.

## 13. GAPS
1. **Carry cap:** the Master has no carry limit today (a bot held 1045 ore). This matters for how far-out ore feels (rule 10) and for Siphon theft. Raise it after the director's first-10 play.
2. **Call-downs past the Power Stroke** (airstrike variants, airdropped turret, supply drop) are on no card. Their unlock, cost and "made in the factory as shells" rule are only in `Systems - Call-downs and crater fuel.md`.
3. **Numbers waiting on bot runs:** surge amount (rule 4), R3 losses and `front_holes_max` (rule 5), first-raid difficulty (rule 6, `fight_siphon_aggro_m` 8 → 5 if too hard). The PC1 plans wait at home.
4. **Words: CLOSED (2026-12-02).** Ch 1 no longer lists wave/lull. UI ruling: no raid words on screen, a raid ends with "Quiet again", "surge" is only the hand-mining burst.
5. **The Knocker: answered from the build.** It has no wall-first or building-first list: it heads for the nearest open engine face and smashes whatever blocks its way, walls and buildings alike (5 damage per hit vs a Siphon's 1). Hit it and it charges the Master for 3 s at 6 m/s; there is no tell before the charge today (Sound proposes 3 knocks over ~0.6 s; needs a knob). It comes with the first nest: one herald Knocker guards it, then a Knocker in every 2nd raid from +10 min and every raid from +30 min (`Director.cs`).
6. **The Warm Crater fuel's phase** is not set. Ch 4 and ch 5 should say "a later phase" until it is.
7. **A good ship's 40 s factory lift** (rule 7; GM lore idea: "the god's warmth runs down the belts", usable as a Sound/UI tell) is built, but no card names it for the player. UI and Sound may want a tell for it.
8. **Two clocks: heat stages vs faces.** The heat **radius** grows per stage (enough shipped). The heat only lights the **quarters of open faces** (south first; ld-buildline A, `Power.cs` field shape 2). A face opens on its own clock: each tier complete earns a **pry bar**, and the Master uses it at a sealed side ("Hold E: Pry open"), which starts a breach fight (`Fight.OpenCount`). Opening a face lights its quarter (its front rolls out at 2 m/s) but adds no radius in M1 (`heat_face_bonus_m` 0). So the warm area grows two ways, and GM's ch 3 rebuild-by-sides follows the pry-bar clock, not the shipping clock. Not 1:1; Systems to bring options.
9. **Cracked to 0% vs the build:** Locked (eng-objectives D) says all buildings stop until the Master mends it. In the build, Integrity 0 ends the run (`Shift.EngineDark`, an old v7 rule). Feeding parts already mends Integrity at each ship (`Ore.Mend`). The Locked rule isn't built yet. **Update 2026-12-02:** now Locked as coder-integrity-0: the engine goes dark, all buildings stop, and the Master mends it by hand-feeding parts + a ship. A jump start for a player with no parts is queued for Systems.
10. **Heat swells after a good ship.** In the build, the heat radius grows by 6% per gear step above ×1 while the after-ship lift lasts (`Power.HeatR` × `BurnReach` 0.06 × Level−1), then eases back over 40 s. So the edge breathes out and back after each ship, which rubs against "heat never shrinks". Options for later: drop the swell, or only swell the look, never the build line. Systems item, waits.
