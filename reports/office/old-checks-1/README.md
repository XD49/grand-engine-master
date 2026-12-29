# OLD-CHECKS-1: the old checks that are not in the gate

Home's order of 28 Dec (mail 20261228-210422). Nothing was mended: no game code and no check changed. Home rules on each line.

Where the results come from:
- The Office gate's survey of 29 Dec (`reports/gate/logs/3ef998a2c*` in GE-gate-office), run in batch with `-nographics`. Since then the trunk has gained only the switched-off merges, and none of them touches the land, home, input or start code.
- Three checks the logs could not settle were rerun alone on today's trunk, 84e7a3935, under the lock. They failed exactly as before.

## List A: needs a window (crashes in `GfxDevice::DrawSharedGeometryJobs` without graphics)

The home desktop runs these in a window.

1. SleeperWorldGate
2. TrailWorldGate
3. PlateGate
4. AxeWorldGate
5. PlaygroundWorldGate (before the crash, a real-keys walk was also 27.9 m off)
6. PlaygroundCarryGate
7. OneSceneTools.Check
8. CwProbe `-cw31` (beam in clear line: one check failed before the crash)
9. CwProbe `-cw31 -cw39`
10. CwProbe `-cw31 -cw36` restart (16 failed before the crash)
11. CwProbe `-cwIce`
12. CwProbe `-cwSwim`
13. Added: the craft probe's 12 stills (`-cw31 -cw38 -cwCraft`). The gate now skips them ("STILL SKIPPED, no graphics"), so how the bench, the scrap, the plates and the list look is unproven.

## List B: red without that crash

Each line gives my best reading and what failed.

| check | what failed | best reading |
|---|---|---|
| **LoopHomeGate seed 5** (read first) | flat circle height range **5.528 m** (measured to 3 decimals on 29 Dec; the log rounds it to 5.5), against the page rule of 5. The check fails above 5.5, so seed 5 is just over. The other 7 seeds are 2.990 to 5.011 m (seed 8 is 5.011). | **real fault (small):** the home pick has no flat-circle rule of its own, so one seed lands over the page's limit. **HOME'S RULING (29 Dec): 5.5 m is allowed for now.** The check and the home pick stay as they are, so the homegate check still reads red on seed 5 (5.528 m). The check reads heights only; no graphics are involved. |
| **FireStatusGate** (read first) | kindling not lit in 6 tries | **no graphics:** he never got to the pile. Every real-keys walk ended 30.6 to 31.7 m off ("not there after 90 s"), so the match was never struck at the twigs. Its own header says WINDOWED. This says nothing about fire. |
| AnimCheck.Check | ANIM CHECK FAILED, about 65,000 RenderTexture errors | **no graphics:** it draws to render textures. It also rewrites AnimSettings.asset, so run it with care. |
| cw40 clothes, run 1 | DEAD: "the machines tore you down" while searching for cloth; 2 failed | **old check:** the bot's cloth route was written for the 24 Dec world and walks into the machines |
| cw40 clothes, run 2 | the same: DEAD while searching for cloth | **old check**, as run 1 |
| cw40 clothes, run 3 | FAULT: 0 axe cuts in 165 s, 0 of 4 bench pieces; also "the cloth is on the standing tree" failed | **old check:** the bot's axe route fails. CwProbe movement itself works (cw37 and cw34 pass). |
| cw41 + cw19 sheet load | 158 of 159 numbers read back: `climb.steep_walk_x` is still waiting. The "good file" line fails because of that one. | **old check:** that number is read only when he walks a steep slope, which this run never does. The 21 results agree with the sheet. |
| cwCoreF hold gate | 9 RED: the core prompt is not drawn, and the F hold takes nothing, with the claim on and with it off | **no graphics:** F never reaches the game in batch. The craft probe shows the same: "key seen False". |
| cwFallSave | 1 failed: "the world did not come up" after the load. Same on the 84e7a3935 rerun (421 s). | **real fault, likely:** loading a save made during the fall never brings the world back. It could also be the check's forced kill; a windowed run settles which. |
| cwFirstBlack | 1 failed: Alt+R in the first start's black "took the black over" in 0.06 s while the world was loading. Same on the rerun (821 s). | **old check, likely:** the key lands before the first black is up ("the first black up: False"), so it tests the wrong moment |
| cwNoHull | 2 failed: with no standing spot in the hull (forced), the first black never lifts in 400 s. Same on the rerun (420 s). | **real fault:** no fallback when the hull has no standing spot, so the start never becomes ready |

Not counted as checks: ItemsTools.Proof (pictures), and warmth-rays / cw32, which is green in the gate.
