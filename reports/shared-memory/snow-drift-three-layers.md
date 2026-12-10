---
name: snow-drift-three-layers
description: 12-10 director agreed: snow drift everywhere via three layers (born drifted, fine near player, slow coarse whole world), built with a look after each
metadata:
  type: project
---

Director played Survival_Snow on 2026-12-10 and passed it ("everything looks good"). He likes the drift a lot (hollow on the windward side, pile on the lee side = correct) and does not want bland snow away from the player.

Agreed plan, to go into the one-snow-grid merge brief (brief still needs his approval):
1. World is born already drifted (drift run once at generation with the prevailing wind).
2. Fine, fast drift only near the player (~100 m window); this also fixes the frame drop he noticed (whole-valley drift step = 37-57 ms).
3. Slow coarse whole-world drift in the background (~4 m cells, about one step per 10 s), so storms reshape far places.
He looks after each step; layer 3 is only bought if layer 1 alone is not enough.

Other notes from the same play: smooth the "feels like" number (few-second moving average, still responsive); try wind speed as a small display beside it; hide/reword the shelter % when calm; fire must burn a person standing in it (for the fire brief).

**Why:** he found the whole idea "so cool" but doubted it could be done; the Lead's estimate was 1-2 coder weeks with the coarse/fine join as the main risk. **How to apply:** build in that order with a checkpoint each; don't promise layer 3 quality before layer 1 is seen. Related: [[weather-system-approved]], [[foundation-terrain-decisions]], [[snow-approved]].

**12-10 late, approved:** snow look step goes into the one-snow-grid brief as its own step with a before/after: faked subsurface scattering (blue in shade and holes, glow on backlit edges, sparkle), done once on the final snow surface after the merge. Today's snow has none (plain lit surface).

**12-11 approved (PACKED-BASE):** director asked if born-drifted snow should show dirt; a third bare was too much. Born field gets a packed base under the loose snow (wind moves only loose), so scoured ground shows thin hard walkable snow; true bare only ~5-10% (sharp crests, steep rock). Coder 3, branch survival/packedbase. Lead's play idea he did not object to: scoured ridges = fast firm routes, lee drifts = slow traps.
