---
name: engine-draft-1
description: "Director locked the lab engine (sound, rev feel, shift sounds, green zone) as Draft 1 on 2026-11-30; where it lives and what to compare future engine work against"
metadata:
  node_type: memory
  type: project
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-30T17:13:35.117Z
---

On 2026-11-30 the director locked Draft 1 ("this is enough for draft 1 now"). The baseline is their own lab save "1st DRAFT" (db lab/sound, id vmx3izo30). It replaced the earlier "Final 1st Draft" save (vmx3gvypx), which they deleted. The code is git tag `engine-draft-1-final` (lab v34, commit ab58fe0) plus the recorded shift sounds in studio-board/sfx/. Every value is in reports/Engine draft 1.md. The older tag `engine-draft-1` (lab v21) is the synth before the mix and shift-sound work.

In short: i6 engine, size 30 m, fast 0.7, explosion 0.1, car layer 1, rev crossfade 0.9, car takes over by 0.45, treble −6 dB, green zone 0.77–0.93. Shift sounds: recorded gear shifts that climb a semitone per combo; good plays the bell; perfect plays Powerful Reward with its pitch climbing per perfect in a row; a miss plays Confirmation Fail. Shipping, a stall or a miss resets the combo.

**Why:** later engine changes need a fixed baseline to A/B against and to roll back to.
**How to apply:** treat Draft 1 as the reference. Don't edit or delete that save; put changes in new versions. Moving these values into the Unity build is NOT approved yet ([[grand-engine-project]]). Hand-crank note: [[hand-crank-progression]].
