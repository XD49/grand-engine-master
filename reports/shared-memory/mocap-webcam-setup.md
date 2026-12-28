---
name: mocap-webcam-setup
description: 12-19 director wants a multi-webcam setup on the desktop PC to capture his own motion as animation reference/data; Lead's proposed kit
metadata:
  type: project
---

Director, 19 Dec 2026: wants several webcams on the desktop PC to capture himself doing the game's motions (swings, hauling) so Art animates from them. He owns no camera yet and will buy; also an external drive to offload the footage ("MV folder", Lead reads it as the video folder: confirm).

Lead's proposal (given, awaiting his buy/OK): FreeMoCap (free, open source, multi-webcam, Charuco-board calibration, Blender output). Docs: 2 cameras minimum, 3 recommended, cameras straight into the PC's USB ports (no hubs), 40-60 degrees apart as seen from the subject. Rokoko Vision dropped webcam + dual-camera capture in v3.0 (single uploaded video only), so it is only the quick one-video fallback. Kit: 4 identical 1080p/60 fps webcams (wide ~80-90 deg), 4 stands, active USB extension cables, a PCIe USB card if ports run short, printed Charuco board on stiff board, external SSD 1-2 TB. Capture gives data for Art to retarget + clean; the same videos are the by-eye reference.

**How to apply:** when he has the kit, write the setup + calibration steps and a first test (one axe swing); Art's retarget job comes after. See [[character-motion-heavy-loaded]], [[modular-character-equipment]].

**19 Dec later:** director BOUGHT 2 webcams (for the main PC). He wants a desktop recorder app: move list (agreed with Lead), sound-cue timing with 4-beat count-in and loops, one press then hands-free (voice "turn 90"), side-by-side review, keep+retry / delete / approve; asked about building FreeMoCap in. Lead position given: timing from game numbers (punch 0.47 s, axe 0.33 s), sync by the app's own clock, several loops per take, remote key, stage 1 record+review, stage 2 2D overlay + FreeMoCap "process" button (needs both cameras same take + Charuco calibration); build in its own session, not Coder 2/4. iPhone 14 Pro Max = optional third view / 240 fps reference. Fire ruling same day: start fire stays weak, sticks first; whole tree on the dying fire not catching is correct (do not strengthen).
