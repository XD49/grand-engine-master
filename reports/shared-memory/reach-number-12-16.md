---
name: reach-number-12-16
description: 12-16 director: each tier's new material sits far by distance AND height; wants one "reach" number (distance + cold) that gates tiers; Lead proposal = warmth cost of the round trip, reach map in the tuner (awaiting his yes)
metadata:
  type: project
---

Director 12-16 (answer to "one height step higher per tier?"): YES, but with two variables, distance and height. Each tier's material must feel challenging, not too much. Some things sit close and visible but not reachable yet (giant tree); some sit high and need the heat-gear unlock. He wants ONE number that joins distance and cold = the player's reach; every tier depends on it. Early on, walking there is so cold you must turn back.

Lead proposal (NOT yet approved): reach cost = warmth spent on the cheapest round trip from the fire = sum of (time on each stretch x cold drain there). Time comes from distance, slope band, snow, stamina rests. Drain comes from feels-like below zero ([[cold-zero-rule]]), air gets colder with height, gear adds degrees. Cost vs warmth tank: under ~70% easy, 70-100% tense, over 100% = turn back. Height counts twice (slower + colder). Second fires reset the tank = stepping stones. Tool gates (giant tree) are a separate lock, not in the number. Tool: reach bands per gear tier drawn on the land tuner map ([[going-up-is-the-objective]]).

**Why:** tier placement must be computed from the land, not guessed.
**How to apply:** place each tier's material by its reach band; do not order the reach map from Coder 4 before the director's yes.

**Director's correction, same day (supersedes the one-number proposal):** two layers, not one number.
- COLD = hard limit, like depth in Subnautica; heat gear raises it. It can be played around a little (rewards smart players).
- DISTANCE within the cold = the soft variable: shoes, preparation, weather choice.
- Cold is the only timer while walking.
- Tier bands are NOT part of world generation; applied after the world gen is finished, as a placement layer.
- A band is only a cap: no higher-tier thing inside a lower band; lower-tier things may sit in higher bands.
- Bands exist to fine-tune where unlock items sit (e.g. dead robot with a heat core: never at the start, must feel like exploration).
Lead's read (told to him): cold band = Subnautica depth, warmth tank = oxygen; unlock item for band N+1 must be reachable with band N gear (far end of band N or a short dip); world gen only needs a per-seed check that every band has ground. Reach map NOT ordered.

**Lead's code check, same day (told to him, awaiting his yes):** director wants the band idea laid onto the EXISTING cold mechanic, no mechanic change; height = standard, a few special cold places; start applying on the current map (starter area needs no big mountain).
- Code today (survival/oneworld, _Survival/Snow/Felt.cs + Fire/Cold.cs): air = floor air - coolPerM x height above the start ground (0.25 deg C per m in OneSnowSettings), wind +25% per 10 m up, real wind-chill formula; zero rule drain = 0.104 x felt per s. So height cold already exists, but as a smooth slope, no line; and with no gear everything outside drains (116 s at home by day).
- Proposal: gear = plus degrees on the felt number (the old undecided "clothes move the balance point" idea; carriedHeatC exists only in the pre-zero path). Then felt + gear = 0 is a height line: below it no drain, above it the timer shortens fast. Each gear tier lifts the line. Hand-computed, calm day: no gear 116 s home / 62 s at +20 m / 42 s at +40 m; +8 deg gear: free at home / 128 s at +20 / 65 s at +40; +16 deg: free to +20 / 143 s at +40 / 46 s at +80. Bands are only ~20 m tall per 8 deg at today's 0.25 per m: tune coolPerM and degrees per tier.
- Cons told: clothes make the day fire less needed in the lowland (night still drains); not verified that the Terrain1b walk scene runs cold with these settings; numbers by hand, not measured.
- Next (not ordered): cold lines per gear tier drawn on the tuner map = display on finished land, not generation.

**AGREED 12-16:** heat gear = plus degrees on the feels-like number (director: "I agree").
**Limits proposal (Lead, awaiting his yes):** measured on the tuner, seed 1, no giant, heights above the start spot (942,2192; start is at -11 m): highest +618 m; share of the map: 0-130 m ~30%, 130-270 ~40%, 270-400 ~22%, 400-530 ~7%, above 530 under 1%. Within 500 m of the start 90% of land is under +65 m. Today's cooling (0.25 deg C per m, wind +25% per 10 m) was tuned for the small old scene and gives about -160 deg C at the top: must be retuned. Proposal: design from the top down: coldest calm-day feels-like -60 at the top of the world, top = giant summit about 900 m above home, so about 6 deg C per 100 m (felt, wind included), +8 deg C per gear tier = bands about 130 m tall (tier 1 line at home, tier 6 line about +670 m), summit = timed push even with best gear (~70 s bar). Night about 10 deg C colder = lines drop about one band. Giants are needed because the map has almost no ground above +530 m (tiers 5-6). One seed only; wind growth with height needs a cap.

**12-16 late, director on the steps:** agrees with steps in degrees, but UNEQUAL: the first tier adds only a few degrees and opens a smaller area, so three steps do not open 90% of the map; aim at more equal AREA per step. He also wants higher tiers to meet STEEPER mountains, so other gear (climbing) is needed as well as heat. Lead's points told: gear degrees are one fixed list for every seed, so the generator must keep the height spread similar across seeds; rough equal-fifths on seed 1 no giants = about +5 / +10 / +14 / +20 / +37 C (interpolated, not measured); steepness gate must always leave one walkable route per step (page flood fill can prove it); use the giants' rock bands as the climbing gates. Page "Equal areas" button ordered from Coder 4 (after the land-moved push). Climbing as a mechanic goes to the playground ([[two-tracks-playground-and-worldgen]]).

**12-16 night: director wants EIGHT heat tiers on the map.** Ordered from Coder 4 with the Equal-areas item: default list Tier 1-8, degrees from equal areas, caps 50 (tiers 1-4) / 60 (5-8), all editable. Lead's caution told: without giants the land is only ~37 C tall, so eight bands are ~75 m each and the soft line blurs them; with the 1100 m giant (~66 C) eight fit. How the eight map onto the item ladder T0-T6 + three machine pieces is NOT settled.
