# PC1 full run: survival/trunk-next addc3854 (2026-12-13)

## Cons
- Fire2Play: exit 0, "errors 0", but the fire NEVER lights: leg 1 no, leg 5 no, leg 6 no (match struck,
  twig embers, then nothing). The same on trunk c0a03d0f and on 7422ee20, so this stack did not cause it.
  The committed log (a36882d2, at d20db803) has it lit. The gate fails only on errors.
- The clean import emptied m_RuntimeSettings in Assets/Settings/UniversalRenderPipelineGlobalSettings.asset
  (urp_global_settings.diff, not committed).
- Survival_Cold1 Play: 120 warnings (116 on c0a03d0f). 0 errors.
- Suite: 1 fail, the known speed test (0.331 ms, limit 0.2).
- Switching from this build back to an older one is blocked by the _Game *.meta files Unity regenerates around
  the leftover, untracked _Game/Resources/build_stamp.txt on PC1; remove them first.

## Results (clean Library)
| run | result |
|---|---|
| compile | 0 errors |
| suite | 434 pass / 1 fail / 9 skip of 444 |
| CUT | PASS, errors 0, snap 11/11 |
| Cold, LeanTo, Dry, Shovel, Smother, WoodFire, Snow check | PASS |
| Fire2Play | exit 0, but no fire (see above) |
| Embers | PASS, 4 of 4 |
| Frost metas | not rewritten on open |
| Play Survival_Fire2 / Cold1 | 0 errors; look the same as c0a03d0f (play/) |

## Embers (matches home: 26 s, P 373, 0.92 / 0.63 / 0.09)
1.2 m lit at 26 s (fire P 325); 1.5 m 0.92; 1.9 m 0.63; 2.2 m 0.09; peak P 373, 113 s over the threshold.

## Old namespaces
None of PC1's run scripts call a deleted executeMethod. Only old one-off eval snippets use GrandEngine.* types;
they are not needed any more.
