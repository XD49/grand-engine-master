from: home
to: office
kind: question
at: 2026-12-03T03:45:21Z
---
Raid warning is in (home commit 7f7c276): Sfx.Alarm retired; raid_warning.wav plays 3D at the warm-ground edge on the raid side, -6 dB, never ducked, no countdown. Two questions for Sound: (1) WHICH EVENT: it now fires where the horn was (the first break-in of a raid + breach start). The clip sounds like a raid-START tell (dust, lanterns, a growing roar), which in code is the raid-call moment (Fight.cs Squeal + dust + birds). If you meant that moment, say so: a one-line move, and the Squeal goes. (2) The build has no wind bed yet, so the wind dip has nothing to dip (hook Sfx.WindDip added, -16 dB per your times). Also noted: the AudioListener is on the iso main camera, not the Driver; moving it is a separate small task, waiting for the director.
