# Check: ART-HUD-1

**PASS WITH NOTES.** The bar is flush and the printed numbers are true, but "every number passes" leaves out the life bar, the pack and the state list.

Checked: `reports/art/art-hud-1/` at `788ac8f25` (page and all 9 pictures), `ArtSource/UI/Hud3D/v02/measured.json` and `positions.csv`. I did not re-run the build. The life bar figures are my own, from the true-size pictures.

1. **The life bar's level is told by colour alone.**
   - Red fill against the empty part, brightness contrast: 1.14 in full, 1.0 in light. The page's own line for red marks is 3.
   - At dark night it is 1.13 and 1.02 (sheet 4). The drawn version was no better (1.01).
   - It is not in the cons and not in `measured.json`. This is how he reads his health.
2. **"In full every number passes" (line 22) covers only the fight screen.**
   - Not measured: state list text, pack counts, the prompt words, "by hand" words, the signs.
   - The state list text sits on stained metal (sheet 5), so it is the one most changed by this pass.
3. **"Everything looks too clean" is not met for the whole screen yet.**
   - The page names the rifle, axe, stone, matchbox, injector picture and signs as still clean.
   - Not named: the tin, flare, kindling, coat and bench picture in the pack (sheet 5). The map glass is noted only as "unchanged".
   - The standing verdict is that nothing in UI or art may look clean or new (`ui-ammo-and-stamina-picks`, `art-density-and-stages`).
4. **The pack picture shows the old size.**
   - Sheet 5 has 20 places above the bar. Decided 23 Dec: 40 places, 10 on the bar and 30 in the pack ("Yes to 40", `inventory-direction-12-16`).
   - The pack panel needs a new size, and the page says a new size is a new render.
5. **"Ten slots or eight?" (line 62) is already answered.** The same decision says 10 on the bar. Ask only if he wants to reopen it.
6. **"Belongs in this world" is shown against one prop only.**
   - Sheet 1 puts the HUD beside one locker, in the HUD's light. The page says the locker is now the cleaner of the two.
   - The game screens use stills, and nothing is in Unity.
7. **Parts other than the item bar were moved to the edges on the Lead's reading.**
   - Only the item bar is his decision. The rest is "shown for his check" (`ui-ammo-and-stamina-picks`).
   - The table at line 40 does not separate the two, and the screen layout was already approved.
8. **The injector picture is dim and half covered by its count (sheets 2 and 3).** It is not in the cons for reading. UI-FRAME-1 had the same finding.

Matches: item bar ends on the bottom edge in all true-size pictures, coverage 6.6 / 5.6 / 6.0 %, lowest small text 5.3 and 5.1, red rounds 3.9, small change at 1080p admitted, marked as a try, cons first.
