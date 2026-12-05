# Coder 1 - C5 view switch spike: dolly zoom (Sat 5 Dec)
Branch `coder1/c5-dolly-spike` from main 41108734 (worktree GE-c5). Spike: not merged.

## What it does
- Knob `cam_dolly` 1 (on by default on this branch); 0 = today's switch. **F6 flips it in play** so you can compare on the spot.
- Third → iso (B): the lens narrows from 60° to `cam_dolly_fov` (9°) while the camera pulls back (~127 m at the default zoom) so the frame stays the same, and it turns to the iso angle. The last `cam_dolly_flat` (20%) of the move blends that narrow perspective into the ortho iso view. Iso → third is the same path backwards.
- Time: `cam_dolly_s` 1.1 s (today's is 0.6 s). The lens moves in log(tan) space, so the zoom looks even.
- Code: one function in `IsoCamera.cs` (`DollyView`), used instead of `FightView` when on. Fight.cs is untouched (it keeps its own 0.6 s `Fight.Blend`).

## Pictures (scripted, 8 frames over 1.4 s)
- `reports/playtest/2026-12-05_c5_to_iso_dolly_vs_today.png`: today pops to a wide 60° lens the moment it leaves iso; the dolly stays flat and iso-like, then settles with no pop.
- `reports/playtest/2026-12-05_c5_to_third_dolly_vs_today.png`: going back, the dolly holds the iso look for the first half, then swings in fast.
- `reports/playtest/2026-12-05_c5_lens_9deg_3deg_iso.png`: 9° lens (top), 3° lens (middle, the world is gone), iso (bottom).

## Limits (shadows / fog)
1. **Far clip:** at 3° the camera is 382 m out, past the 300 m far clip, so everything disappears (middle picture). 9° (127 m) is safe; ~5° (~230 m) is the narrowest before the clip.
2. **Shadows:** URP shadow distance is 50 m. At 9° the camera is 127 m away, so shadows look lighter in the narrow part of the move than in iso. It only lasts ~0.3 s and reads as a soft flash, not a pop.
3. **Fog:** the scene has no fog today, so nothing breaks. With distance fog later, the far camera would fog everything out mid-move; fog would have to follow the frame centre, not the camera.
4. **Leftover perspective:** at 9° the picture is close to iso but not equal (tall blocks look a bit bigger). The 20% blend hides this; a narrower lens would need less blend but hits limit 1.
5. **Feel:** the second half of iso → third is quick (most of the lens change happens late). `cam_dolly_s` or an ease change can fix it after the director's try.

Not tested: aiming during the switch, the REV glide starting mid-switch, co-op (it's view-only, per player).
