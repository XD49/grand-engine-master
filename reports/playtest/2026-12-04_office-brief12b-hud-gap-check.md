# Office brief 12b step 10: HUD v1 gap check (Coder, 2026-12-04)

Against `reports/UI Designer - HUD v1 build spec (for the Coder).md` (sections 10-11) and `UI Designer - UI audit and HUD v1.md`. HudV1 and RevGauge read under the third-person default. View-only: no sim, timing or save change (world rules 1, 2).

## Built (DECIDED or Locked, was missing)
| Spec | What changed | Where |
|---|---|---|
| 10C accent #F2B226 (DECIDED) | `CBrass` 0xD8A24A -> 0xF2B226. Every HUD use of CBrass (objective tick, tray bars, heat arc, seal bar, hotbar pick, charges, carry near-cap) takes it. | HudV1.cs:11 |
| 10D second pry bar (DECIDED) | One hint-slot line, once: "A second pry bar. The north seal will give." Shown when `Fight.Tier2Done`, not in a fight (`Fight.On`), not in a rev (`RevGauge.Shown`), not under a Shift card. The gold "TIER 2 COMPLETE" banner is removed (the spec adds nothing new to the HUD). The log note and telemetry stay. | HudV1.cs (after the seal warning), Fight.cs tier-2 block |
| 10D seal prompt (DECIDED) | "Hold E: Pry open the {side} seal" -> "Hold E  Pry open the {side} seal" (the spec's two-space key-cap form). The going-down hint check follows the new text. | Engineer.cs:312, HudV1.cs:48 |
| 10A cold ghost (Locked, director) | Past the frost line the build ghost is dim steel grey with hatching: steel_hi #8E9199 at 33% alpha, 45 deg stripes 6 on / 8 off in steel_lo #4C4F57, transparent, no glow. It was cold blue #9CC8F0. Gasket-footing walls pass Check, so they keep the normal ghost. | Builder.cs HatchMat |
| 10B words (decided "both") | F12 debug line "sides open" -> "faces open". | HudV1.cs:316 |

## Not built: listed
- **10A dashed outline (4 px, steel_lo).** It is a screen-space line; the ghost is a 3D box. It needs an outline pass or a line mesh. It is part of the Locked look, so it is listed as a gap, not dropped.
- **10A frost block in bone instead of danger red** (the `b.Status` row): PROPOSED. Today the cold line draws in CCold blue with the frost icon (the ui-too-cold lock), HudV1:282-296. No change.
- **"Too cold to build" bone label:** PROPOSED. No change.
- **10D "show when usable vs when earned":** open with Systems (the R2 hold). Today the line shows when earned, and at the seal the prompt still shows the cooldown timer ("The seal can be pried again in Ns"). If Systems picks "when earned", the prompt should read "The seal won't give yet." with no timer: one line in Engineer.cs:312.
- **10C fleeing Siphon marker colour (HudFight.cs:87-88):** PROPOSED. No change.
- **11A step 7 reword, 11B cold line once per save:** PROPOSED until the director's card answers. No change.
- **BotPlayer's log line "sides open"** is bot output, not on screen. Left as is so log readers don't break.

## Build mode (iso) and the third-person default
- **Third person:** the RevGauge shows only while the engine runs, not in a fight or the test-maps menu (RevGauge.cs:33). The hotbar slides out while the engine runs or in a fight (HudV1 `hotbarK`). The 10D hint obeys the same rule.
- **Build view (iso):** the hotbar shows. New in step 6: hotkeys 1-0 in Third jump to Build with that ghost (Q3). Esc clears the ghost in Build (Q4; right-click stays "remove building"). The tutorial line is "B or 1-0: build view" (Q5).
- **To check in play mode** (after 12:00 +07, in the closing checks): a cold-tile ghost picture in Build, and the HUD in Third with the engine running.
