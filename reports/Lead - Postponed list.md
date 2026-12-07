# Postponed list (Lead, Tue 8 Dec 2026)
One place for everything put off during the Milestone 1 play rounds. Source: the session log and the jobs page. Nothing here is in work. PF-7 (running) is not on this list.

## A. Features the director asked for, not built yet
1. Ore look from the Ore Patch Lab: cluster patches on all four sides, every ore on each side, centres 40-75 m (PF-6 part C).
2. Nest much further out (220 m to start, maybe 300+), first raid at the same minute (PF-6 part C).
3. Test stages 0, 1, 3 (stage 2, Lab placed, is in PF-7).
4. Mouse wheel passes between third person and the build view, with a little resistance (Google Maps to Street View).
5. The gun as a hotbar item, no separate fight mode; jump, maybe double-jump roll dodge.
6. Recipe needs as icons, not words; fire icon instead of the no-electricity icon (UI seat).
7. Heat shown as a mode of the M world map; the CRT world map itself.
8. Tap as a big machine (about 4x2) on fixed places round the Engine; Shafts only from a Tap; pump and pipe.
9. Fight redesign: the two Siphon waves are bland; faster build-and-fight loop, more military feel. Talk first.
10. Navigation as gameplay: radar compass, craft a map and a compass.
11. Mood: beyond the fog must be really scary (Elden Ring tone, cold industrial CRT nightmare).
12. Far belt items as a sprite in the build view (the flat square stays for now).

## B. Open questions for the director
1. Two notes that arrived cut off (7 Dec): "it should spawn at around 50 - 90m and ..." and "Seeing from the test ... The ...".
2. Clips: restore 6 clips x 45 rounds, or keep 10 x 10?
3. Gear by hand stays 0.5 s (Factorio) unless he says otherwise.
4. A name for the fuel-free burner arm.
5. Forecourt wall (off now): decide later.
6. Lab costs about 35% more coal per machine than Factorio's: keep?
7. Smelter coal at twice Factorio's rate (Lead call): keep after play?

## C. Known bugs and gaps, deferred
1. Old test bot (BotPlayer), StressMap and HordeStress use old layouts: the bot stalls, the big-factory speed numbers are not valid.
2. No tests on view input paths, nor on PF-6 items 6, 8, 9, 10, 12; fill-to-cap only tested on the Fitter.
3. Not tested by hand: hold-right remove timings, place-to-turn, right-click cancel in the craft queue, hotbar drop, loose-item pick-up.
4. Ground plane edge shows at full zoom-out (`ground_half_m` 150); far-draw cost.
5. HeatView rebuild cost at 5,000 Shafts; ore/heat draw cost per frame.
6. Klink sound hook may go silent after a restart without domain reload; other static caches may go stale the same way as the craft tiles.
7. TurretTests leaves 2 turrets in stock.
8. Craft queue panel hidden while the engine runs or in a fight.
9. Raiders against 2x2 and 3x3 buildings: untested by hand.
10. Assembler.SetRecipe gives items to Engineer.I, not the commanding player (co-op); no reach check.
11. Dead code: RecipeBook, Hud.Book.

## D. Coder jobs waiting from the roadmap
C1-6 new bot; DEL-2 (approved deletion, after C1-6); scale job 2 (view pass, HUD cost, whole-line rebuild); Milestone 2 page; Studio status tab update.
