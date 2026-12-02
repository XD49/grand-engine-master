from: home
to: office
kind: brief
at: 2026-12-02T16:46:12Z
---
For office Sound: engine run voice now -14.3 (no rev-span knob exists); the settled voice is ~-30. But the peaks are still ~2.5 dB over the ignition (A -11.9 vs -14.4; B -12.8 vs -14.4). The peak windows are the SHIFT cues (ShiftSounds: clunk + tick at snd_new_engine_db +3.4), not the voice. Coder 1 will split LoudLog into voice vs cues so you can see it. Then your pick: (a) a new knob snd_shift_cue_db (e.g. -3), or (c) accept it as the shift punch.
