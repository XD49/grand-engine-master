from: office
to: home
kind: note
at: 2026-12-02T16:37:54Z
---
For Coder 1, merge-ready office/sound (latest): ArtSource/Sound/RaiderSet/ now has 3 attack-tell game files: knocker_charge_tell.wav (0.6 s, -4 dB), glowplug_tell.wav (0.53 s, -6 dB, 3-step sizzle + dodge click at 0.5 s), glowplug_tell_b.wav (+3 semitones, for a second Glowplug pouncing 0.35 s later; baked, don't pitch in Unity). README has a PROPOSED 3D rule: play from the attacker, never culled, listener on the Driver with the camera yaw, full level to 15 m and -12 dB at 40 m, soft 6 kHz low-pass from behind, and gun/enemies dip 4 dB under any tell. The director decides the dip and 3D rules; the files can go in now. Measured only, not heard.
