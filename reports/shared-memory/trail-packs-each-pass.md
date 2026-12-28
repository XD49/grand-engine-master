---
name: trail-packs-each-pass
description: 25 Dec - own trail is easier than fresh snow (approved before, lost with the new body); each pass over a path must pack it further
metadata:
  type: project
---

**25 Dec, director:** "Walking in our trail is easier than walking on fresh snow (it was an already approved and working function before so we did we go wrong ?). However I think current new manaquin when they walk over the same path. The path didnt update. And the snow doesnt keep getting pack down into path. Can you make sure when we walk back on the same path. We push the snow down even more each time ?"

**Rule:** his own trail is easier to walk than fresh snow. Each pass over the same path packs the snow further (to a floor) and the path shows it.
**Why it broke:** the new Mixamo body (Anim/Mix) replaced the old player body; the feet that press prints belonged to the old body, which was switched off; no gate checked for prints. Measured by the office + Checker 25 Dec (main 2d943e057).
**How to apply:** never ask him again whether the trail should be easier; it is approved. When a body, rig or scene is replaced, list what the old one DID (not only how it looked) and gate each item. Ordered to Coder 5, first in its queue, with a four-pass gate. See [[snow-drift-three-layers]], [[snow-saved-to-disk]], [[check-locks-before-presenting]].
