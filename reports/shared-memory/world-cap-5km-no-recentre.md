---
name: world-cap-5km-no-recentre
description: 12-14 approved: world capped at about 5 km, fixed world coordinates, no re-centring on window shifts; fine window + pages stay
metadata:
  type: project
---

Mon 14 Dec 2026, late: the director asked "moving zero create a lot of problem right?? or should we just stick to 5km then?" and then approved: "I agree cap the world at 5km".

- The world is capped at about 5 km. World coordinates are fixed; nothing is moved back toward zero when the fine window shifts.
- The fine window (512 m, 0.5 m cells) and 32 m pages with freezing stay; a full 5 km grid would be about 2.4 GB of snow data.
- Built as ONE-WORLD-1 step 1b by Coder 4 (2-3 days, all gates rerun): window becomes a ring buffer, about 20 shift hooks deleted.

**Why:** re-centring caused the track offset, fire warmth offset, carried-log jump, save anchor maths and part of the shift hitch; every new system would have needed its own hook.
**How to apply:** new systems use plain world positions and never need shift code; do not plan anything beyond about 5 km. Fits [[valheim-world-size]]. One world now lands about Fri-Sat 18-19 Dec, not Wed-Thu. See [[terrain-direction-12-14]].
