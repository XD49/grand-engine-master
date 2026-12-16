# PLAY-1 step 2 plan (not built; for the Lead's go)

## Real-world numbers to tune against (he has never seen snow)
These are from standard sources, quoted from memory; I didn't check them on the web.
- **Tobler's hiking function:** v = 6·exp(−3.5·|tan θ + 0.05|) km/h.
  - Flat: 5.0 km/h (1.4 m/s). 10°: 2.7 km/h. 20°: 1.4 km/h. 30°: 0.7 km/h (0.19 m/s along the ground, about 5.6 m/min of height).
  - The game today at 30° is 0.68 m/s and 20 m/min: about 3.5 times faster than Tobler at 30°. The game is close to Tobler at 10°.
- **Naismith's rule:** 5 km/h plus 1 hour per 600 m of ascent, which means about 10 m/min of height is sustainable for hours.
  - Fit hikers: 600–1000 m/h (10–17 m/min).
  - Vertical-kilometre racers: 25–33 m/min, for 30–40 minutes only.
- **Snow:**
  - Kicking steps in soft snow goes to about 40–45°. Wading knee-deep snow is about 1/3–1/2 of the flat walking speed, with roughly double the effort per metre.
  - Hard snow without crampons gets dangerous from about 25–30°: a slip slides like ice.
- **Snowshoes:** good to about 20–25° (30° with heel lifts) in soft snow. They cut sinking in deep snow to about 1/3. They are poor on hard snow or ice traverses.
- **Crampons:**
  - Hard snow and ice: walking flat-footed up to 35–45°; front-pointing with an axe is 45–90°.
  - On ice they turn a slip into near-certain grip. Bare boots on ice have friction about 0.05–0.1, so they slide from about 5–10°; that matches today's 9° ice rule.
- **Scree** rests at 32–38°: going up it you lose about half of every step.
- **Hands on the ground** (scrambling, YDS class 2–3) covers about 35–50° (rock). Climbing rate there is 100–300 m/h of height (2–5 m/min).
- **Rock climbing** is beyond 60° (class 4–5): a few m/min, and needs holds or gear.

## Proposed changes
All of them are data and modifiers on the table; the walker's code stays as it is.
1. **Hands on steep ground (42–60°)**
   - A "hands" state between scramble and refused: slow (2–5 m/min of height), stamina drain per metre of height, no carrying in the hands (bag only).
   - It needs `drainPerMetre` > 0 for the steep band only, so ordinary walking stays free (as the director set).
   - Cost: about 1 day, which includes new table columns and a readout state.
2. **Stumbling** (only from running downhill or exhaustion, as agreed)
   - A chance per second, from downhill steepness × speed over walking speed, plus a fixed chance while exhausted. A stumble means a 1 s stop and a short slide on slopes over the slide angle.
   - Deterministic in the batch: seeded.
   - Cost: about 0.5 day.
3. **Gear as swappable modifiers**
   - A `MoveGear` asset, a list of modifiers applied on top of the slope, ground and stamina numbers:
     - refuse angle +X;
     - slide angle per ground kind +X (spikes: ice 9° → 25°; crampons: hard snow and ice to about 45°);
     - sink share in loose snow (snowshoes ×0.35);
     - speed share;
     - drain per metre.
   - The playground gets a gear picker and makes one table per gear set. The land tuner reads the table for the gear the player is expected to have in that zone.
   - Cost: about 1–1.5 days.
4. **Short rock climbing above 60°**
   - Rock faces only, up to about 10 m (one move set: grab, step up, top out), with a stamina cost per metre and a fall when stamina runs out.
   - It needs a "climbable face" fact on the land. The grid ground can't hold a vertical face, so it needs boxes or meshes, which means Coder 4.
   - Cost: 2–3 days. I suggest leaving it until 1–3 are tuned.
5. **The fixes from step 1** that the director should rule on first:
   - Does packed snow slide at 39°?
   - Should walking stamina cost anything?
   - Are the 30° speeds 3.5× Tobler on purpose?
   - Show the painted numbers (TMP sign), about 1 hour.

**Total for 1–3 plus the fixes: about 3 days. Rock climbing: 2–3 days more.**
