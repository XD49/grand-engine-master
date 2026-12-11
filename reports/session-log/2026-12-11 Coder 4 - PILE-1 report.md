# PILE-1: wood on a fire stacks into a pile (Coder 4, 11-12 Dec 2026)

## 12 Dec: FLAME-4 (survival/flame-4 from 682cfed6)

Stills: `teepee/sbs_flame4.png`.
- Top row: reference, calm, 3 m/s side, 8 m/s side.
- Bottom row: 8 m/s along, 70° down, oil trail, oil flare.

### Cons first

1. **8 m/s side-on:** the body now stays low and whole (no tearing) over the lee half of the pile, and only the side tongues stream off it.
   - The windward half of the teepee shows bare wood.
   - I think that is right for a real fire in strong wind, but it is not a flame wrapping the whole pile.
2. **Calm:** the body is now a full wall at the foot (as wide as the pile, sized from the pile radius and no longer the lit radius). It hides more of the wood low down.
3. **70° down:** 7 smaller cards of uneven length, each turning at its own pace and flickering out and back. There is no visible symmetry now; it reads as a clump of flames.
4. **Oil trail:** one cheap flame per patch (2 cards, no licks, no crown, wood every 4th frame). Patches still count in the light budget: the 8 nearest fires or patches have lights.
5. **Burning trunk:** still waiting for Coder 3's segment.
6. **A FLAME-3 bug found and fixed here:** a comment had swallowed the body's width line, so since FLAME-3 the body had been as wide as the lit radius only (0.5 m). That is why it went thin in calm.
7. **The suite once failed a timing test** (WorldDriftTests, a 4.6 ms editor hiccup). On rerun it passed 9/9.

### Done

- Wind: body k0 h x (1 − 0.45 lean), bent ~22°, untorn; the tongues are h x (1 + 0.25 lean), bent ~62°, leaving from the lee half.
- The shader keeps the full width to 20% of the height, then tapers.
- `PoolRadius > 0` makes a view always cheap.
- **PC1 menu (in Play):**
  - GE > Survival > Fire > Crowd 25 - far fires cheap (defaults)
  - GE > Survival > Fire > Crowd 25 - all full, 25 lights
  - GE > Survival > Fire > Crowd 25 - remove

  It makes 24 copies of the first fire with wood, in a 5x5 grid 5 m apart, 4 m in front of the camera (FireCrowd.cs, Editor/FireCrowdMenu.cs).

### Checks

- Suite 940/945 passed (4 skipped), 1 timing fail that passed on rerun.
- Fire check passed.

---



Stills in `teepee/`:
- `sbs_flame_dusk.png` / `_day.png`: colour, foot, tongues and 70° down, against both references.
- `sbs_flame3.png`: wind at 0/3/8 m/s from the side and along the wind, 70° down, the oil flare, the oil trail, and the dug pit.

The crowd stills are in `pile_after/crowd_*`.

### Cons first

1. **8 m/s from the side:** the flame is now a torn, streaked tongue lying downwind, not a ball. But it sits mostly *beside* the wood: little flame is left over the teepee itself.
2. **Along the wind at 8 m/s** the flame is lower, but narrow rather than wider.
3. **70° down:** three low cards lie in the pile like a star (tips out and up 35°, slowly turning, faded in only from steep views). It has a shape now, but a stiff three-point one.
4. **Oil flare on a fire:** a tall sooty flare over the pile (no longer a wide wall of cards). The smoke needs a few seconds to build, so the still shows little of it.
5. **Oil trail on snow:** a row of small low flames. Each patch is its own fire view, so a long trail costs like many fires (the cheap path helps; see 8). The trail patches use the pool's radius only if the rig passes it: **Coder 3, one line in FireRig's spill loop before `sp.V.Show`: `sp.V.PoolRadius = r;`** (r = SpillShowR). Without it the old kW spread is used.
6. **A burning trunk: not built.** The flame along the part in the fire needs the trunk's segment in the fire from TrunkRig (two end points + the kW). I can add `FireView.ShowAlong(a, b, kw)` once Coder 3 says what the trunk rig can hand over.
7. **The dug pit already gets its shelter.**
   - The shelter rays (SnowRig.Rays over the real surface height) see the pit walls.
   - Test `A_fire_in_a_dug_pit_is_sheltered_by_its_walls`: 0.55 m snow, pit dug 1/1.5/3 m across, shelter 0.59/0.59/0.58, so 8 m/s open becomes 3.3 m/s at the fire. Laid on the snow in the open: 0.
   - **No Burn.cs change.**
   - A fire that *melted* its pit gets both: the rays see the melted walls, and Burn.WindAt adds the SinkM pit term on top (1−(1−rays)(1−pit)). That may count the same pit twice. It is Coder 3's rule; I did not change it.
8. **Cost** (CPU, FireView.Show, 25 fires of 30 pieces, 5 m apart):
   - all full: 3.38 ms a frame (worst 4.61), 25 lights;
   - cheap path past the nearest 4, no light past the nearest 8: 1.27 ms (worst 3.10), 8 lights.
   - The cheap path places the far fires' wood every 4th frame, uses 2 cards, and has no licks or crown.
   - GPU is not measured. The steps for PC1 are in `reports/session-log/2026-12-12 Coder 4 - FLAME-3 GPU steps for PC1.md`. Case D (25 fires in play) needs a menu item that does not exist yet.

### Look changes (FlameBody.shader)

- Colour: deep orange-red edges and tips, saturated orange body, and a small white-yellow core low inside (the HDR part only there).
- Width: wide at the foot, a thin top.
- The top half breaks into licking fingers (a tall noise), and a faster noise cuts pieces off that ride up.
- In wind, the streaks lengthen and tear lower down.
- The body's foot sits inside the pile (5 cm up), and the side tongues are narrower and lick past the body.
- Oil uses the same shader, darker and redder.

### Finer snow where the player digs (report only, for the dig owner)

- Today the snow surface is one 0.5 m grid. A 1.5 m pit is 3 cells across, so it renders as a dip with no walls.
- Options:
  - (a) A local detail patch: a 0.1 m sub-grid (16x16 cells per 1.6 m square) made only where the player digs, holding its own depth and its own mesh piece, with the coarse cell under it taking the patch's mean.
    - The snow mesh skips the coarse quads under a patch.
    - Rays, footprints and melt read the patch when present.
    - Cost: ~250 floats per patch, plus a mesh rebuild of that piece when dug.
    - Work: about 2-3 days for the snow owner (data, mesh stitch at the patch edge, save/load, tests).
  - (b) A finer grid everywhere (0.25 m): 4x the memory and mesh, which touches every snow system. Not worth it for pits alone.
  - (c) A pit as an object: a dug-pit mesh (walls + floor) placed when a pit is dug and the snow cells under it lowered. This is cheapest (about 1 day), but it does not drift in or melt like snow.
- My pick: (a).

### Checks

- Suite 941/945 passed (4 skipped), 0 failed.
- Fire check passed.

---



Stills in `teepee/`: `sbs_flame_dusk/day.png` (size), `sbs_wind.png` (0/3/8 m/s, from the side and along the wind), and `sbs_dugpit.png`.

### Cons first

1. **The dug pit has to be 3.2 m across to show.** The snow surface is a 0.5 m grid, so a 1.5 m hole hides the wood but shows no walls (it renders flat). The rim is an octagon. A real dug pit needs a finer surface where the player digs, which is the snow/dig owner's job.
   - The pit's look works: the fire's own light makes the walls orange and the snow beyond stays blue.
   - The shelter the rules give comes from SinkM, which only melting sets. A fire laid in a dug pit may not get it; that is not checked. The dig is a sheet stand-in (snow taken off the grid), not the shovel.
2. **At 8 m/s from the side the body folds into a clump** (shear plus the bent axis). It reads as blown, but softer than a real flame in wind.
3. **Along the wind,** the card's top moves downwind in the world (the bent axis) and the flame goes shorter and flatter. It cannot lean in depth on screen; it reads as lower and wider.
4. **Gusts come from the wind at the fire** (the weather). Nothing extra is added.

### What changed

- **Size:** height = lit top x (1 + 2 x (draw - 1)), so 1x the pile for a heap and 2x for an open teepee.
  - Teardrop r = 2.2 y^0.3 (1-y)^1.3: wide at the foot.
  - A bigger white-yellow core.
- **Wind** (body only):
  - h x (1 - 0.35 lean), w x (1 + 0.3 lean), where lean = wind at the fire / 8.
  - Shader `_Wind`: the tip sheared downwind (x the wind's share across the card), the noise panning sideways, flicker speed x (1 + 1.5 lean).
  - Smoke, sparks and steam already lean with the same wind.

### Checks

- Suite as below; Fire check passed.

---



Rebased on trunk 6fb4cd17. Draw and NearKw: the draw sits in the air term (max with the wind's feed) and NearKw in the heat term; the two multiply.

Side-by-sides: `teepee/sbs_flame_dusk.png` and `sbs_flame_day.png`.
- The first column is a reference: the bonfire photo, then the tutorial-2 frame, then the photo again.
- Then three columns: PILE-1 card spikes, the PILE-2 card body, and the FlameBody shader.
- Rows: player's camera 3 m, 70 degrees down, close.

### Cons first

1. **It is a shader on cards, not particles.** One body plus 4 smaller cards over the lit pile, each with its own noise phase. Seen from 70 degrees down it is a soft glow over the wood: no flat cards, but no shape either.
2. **The VFX Graph package (com.unity.visualeffectgraph) is not in the project.** I did not add it. Tutorial 2 needs only a shader. If tutorial 1's particles are ever wanted, ask Coder 1 for the version that matches URP 17.6.0 (Unity 6000.6): com.unity.visualeffectgraph 17.6.0.
3. **The tutorial's small flames, embers and smoke layers are our existing particles** (sparks, smoke, the per-piece lick card). I did not move the lick to a particle burst.
4. **Bloom:** SurvivalLook already has bloom at threshold 0.95. The body's HDR core (glow x2) is the only thing over it, so the scene's look is unchanged; there is no with/without pair because nothing else changes. Vignette: none added.
5. **Cost.**
   - CPU (FireView.Show, pile sheet): 10 pieces 0.08 ms, 30 pieces 0.16 ms (worst 0.20), 60 pieces 0.29 ms (worst 0.47).
   - 25 fires at 30 pieces is about 4 ms of CPU, which is too much for side fires. They should take the PILE-1 path (fewer cards, no per-piece work) beyond the nearest 4.
   - GPU is not measured: batch mode has no GPU timer, so it needs a run on PC1. Per fire: 5 body cards with two noise reads each (overdraw ~0.3 m2 x 5), a halo card, the coal disc, up to 42 piece renderers (not batched: property blocks), 3 particle systems.
6. **Lights:** the PC renderer is Forward+ (no per-object limit; visible lights to 256), so 25 point lights fit the count. Shadows from them: none. Beyond about 8 near fires I'd drop the light and leave the halo card plus emissive coals; that is not built.
7. **At 60 pieces, 12 sticks are drawn within 3 cm of another.** The teepee ring is capped by stick length, so a big pile crowds.

### What it is

- `Resources/FlameBody.shader`, unlit and alpha-blended:
  - a vertical gradient, bright at the base;
  - UVs pushed by two tiling noises panning up at 0.52 and 0.24, added, x0.2, x a bell over the height;
  - a teardrop mask with a sharp tip;
  - the colour from orange edges to a yellow core, x the tint, x HDR glow 2 on the core;
  - the same fog let-through as Flame.shader.
- Noise: a 64 px tiling texture made in code.
- `FireView.BodyShader` switches it: on = shader, off = the painted card.
- Still driven by the rules: size, height (draw), wind lean and the camera-facing turn from above are unchanged.

### Checks

- Suite 936/940 passed (4 skipped), 0 failed.
- Fire check passed.

---



Branch survival/pile-2 from f6ab3610.
- Side-by-sides: `reports/playtest/2026-12-11_flame/teepee/sbs_pile2_dusk.png` and `sbs_pile2_day.png`. Each row shows the reference, then PILE-1 (before), then PILE-2 (after), on the same fire at 30 pieces. Rows: close, 6 m, the player's camera at 3 m, and 70 degrees down.
- No pit is forced.

### Cons first

1. **Still not the reference.**
   - The flame body is one teardrop through the middle; it does not wrap the whole pile. It is one flame texture on a quad, and wrapping the pile needs a mesh or several layered cards (a bigger job).
   - The pool is tighter but still a soft round halo. The reference has a hard-edged orange pool on the snow and blue snow right beside it, a contrast we only get with the pit.
   - The dusk sky and far snow are grey-blue, not the reference's deep blue. That is the day clock's colour (sky and ambient), not the fire; I left it alone.
2. **At 70 degrees down** the wood shows but the flame is a blob. It is far better than PILE-1's sheet of spikes, but still a card seen from above.
3. **The draw changes a test meaning.**
   - "Wind feeds a big fire" now holds only for a heap: a teepee already draws as much air as 10 m/s brings (calm 1.52 kg vs windy 1.60 kg in 10 min).
   - I made that test run with the draw off and added `WindAndDrawDoNotStack`.
   - These are Coder 3's test files (Fire/Tests/FireTests.cs, one test split in two).
4. **The draw comes from the pieces, not from how they are laid.** Every stick stands in our teepee, so "an open pile" means "lit sticks (1-12 cm), at least 2", and full draw is 5 sticks. Rounds and twigs add none. The player shapes it by what they feed, not by arranging; a flat heap of sticks does not exist in the game.
5. **The draw needs heat:** it starts at 8 kW and is full at 22 kW, the same gate as the wind's feed. Without the gate a small stick fire got the draw and no longer blew out in 10 m/s (the test caught it). So a small fire gets no bonus.
6. **Char from the foot up uses a 1x64 base-map texture on the shared wood material,** offset per piece. The emission cracks shift with it (same UV transform). It is not visible as a problem, but the cracks slide up as a piece burns.

### 1. Wood

- Thickness is the real piece's: log 8 cm, pole round 11 cm, branch 2.5 cm. A handful of twigs draws as one 2.5 cm bundle, because a 4 mm twig is invisible.
- Length comes from mass at wood density: log 0.83 m, branch 1.1 m (cut).
- The foot ring widens to about 1 m across at 30 pieces (pile r 0.48 m, top 0.84 m). The lean follows from the ring so the tops meet over the middle.
- Bark is 0.45x the old pale wood. Standing sticks glow at 0.35x, so they read dark against the flame, with glow only in the cracks.
- Char climbs black from the foot as the piece burns.

### 2. One flame body

- Over 3+ lit pieces: one body as wide as the pile (2.8 x the lit radius on the quad; the texture's flame fills about half of it) plus 4 narrower, lower tongues round it.
- Height = lit top x draw x (0.6..1 by lit mass): 1x the pile for a heap, 1.5x for a full teepee. It replaces the kW height while a pile burns.
- From above, the body is 35% shorter and 40% narrower so the wood shows.
- The coal bed is 1.3x the pile radius (it was a 1.15 m plate).
- Switch: `FireView.OneBody`.

### 3. Glow

- Light reach = 1.8 + 2.2 x pile radius + 0.6 x flame height (about 4 m at 30 pieces), instead of 3 + 2.2 x sqrt(kW) (20 m at 80 kW).
- Intensity is capped; the light sits low in the pile and is more orange.
- The halo card hugs the flame at 0.6x its brightness.
- Switch: `FireView.TightGlow`.

### 4. Draw in the rule

Burn rate x max(wind feed, draw); draw is never under 1.

`BurnSettings.drawMax` 1.5 (1 = off), `drawStandBelowCm` 12. `Burn.DrawOf(s)`, `Look.Draw`; the view uses the same number.

`TeepeeProbe.DrawInTheRule`: fed one a second onto 6 twigs + 4 logs, every tenth piece a 15 kg round, x48 clock:

| feed | wind | before: 90% burned / mean kW / peak | after | mean draw |
|---|---|---|---|---|
| 10 | calm | >60 min / 2.2 / 41 | >60 min / 2.2 / 53 | 1.02 |
| 30 | calm | 17.0 min / 21.3 / 93 | 13.6 min / 25.9 / 122 | 1.26 |
| 60 | calm | 15.9 min / 42.0 / 158 | 12.5 min / 50.9 / 202 | 1.31 |
| 10 | 8 m/s | >60 min / 1.5 / 54 | >60 min / 1.4 / 53 | 1.02 |
| 30 | 8 m/s | >60 min / 5.0 / 124 | >60 min / 4.9 / 124 | 1.05 |
| 60 | 8 m/s | 13.2 min / 45.6 / 208 | 13.1 min / 45.7 / 208 | 1.30 |

- ">60 min" = the round is left smouldering after the sticks are gone (it is 60% of the mass).
- In wind, nothing changes: the wind's feed is already the larger.
- Fire check: passed, 0 rule fails (it has no teepee of sticks in it).

### 5. Pit

Not forced. The rule melt leaves 0.67 m of snow from 0.70 after 10 minutes. The director is being asked about digging.

### Checks

- Suite 934/938 passed (4 skipped), 0 failed.
- Fire check passed.
- Frame cost: one more loop over the pieces per burn step (DrawOf) and per-piece map offsets; no new objects.

---



Sheet: `reports/playtest/2026-12-11_flame/teepee/` (`teepee.csv`; `sbs_*` = the reference beside ours). Probe: `FireScene/Tests/TeepeeProbe.cs` (Explicit; run it by name).

### Cons first

1. **There is no pit today.** At 55 cm of snow, a 30-piece Big fire (61 kW) melts about 1.7 cm per real minute under it. In the sheet, 10 minutes of burning with no more wood melted 3 cm; the fire was down to Ember by then. The melt rule takes ~30 min of Big fire for a 55 cm pit, and the pit is only 0.75 m wide: `baseRadius` 0.5 m, widened to 1.5 grid cells. So the fire sits on top of the snow, and the reference's glowing pit never forms in normal play.
   - The pit stills are **forced**: the snow is melted by the sheet.
     - `rulepit`: the width the rule melts, 0.75 m. A narrow well; the flame pokes out and the wood is hidden.
     - `widepit`: 1.5 m, like the reference. This is the one that reads.
   - The 0.5 m snow grid shows as a polygon edge on the wide pit.
   - The start fire gets its pit only because FireRig pre-melts 5 m under it.
2. **The look is not the reference yet** (`sbs_ref_vs_widepit_dusk.png`):
   - The glow halo washes the snow round the fire grey-white, where the reference keeps blue snow with orange only in the pit.
   - Our flame is separate tall streaks, not one bright body with a white core.
   - The sticks are thin and pale; the reference's are thick dark silhouettes against the flame.
   - Our "dusk" (19:53) is grey-purple, not blue.

   These are FireView look jobs; I stopped tuning here for your read.
3. **The draw factor is in the view only.** It stands the flame taller; the rules don't burn faster yet (the proposal is below). So the look already claims more air than the burn uses.
4. **Licks are look only, on Time.time.** On a slow frame the 1.2 s lick still runs on real time. A pile of more than 3 pieces arriving in one frame is treated as a load (no licks, no sparks), so dumping 4+ pieces at once gives no answer.
5. **Twigs vanish fast.** 30 fed leaves 21 in the fire; twigs are gone in about a second at x48. The teepee is the branches and logs.
6. **Rounds clip.** The heap stress (pile set) still uses the cell pile for rounds; sticks now stand round and on them, and may clip a round's ends.

### 1. Lay = teepee

- Sticks stand on a ring that widens as more are added (a sunflower spread).
  - They lean in 18–28° from upright, tops crossing over the middle.
  - Each stands on a round if one lies under its foot.
  - The ring closes in as sticks burn away.
- Stick lengths:
  - kindling 0.47 m;
  - branch 1.1 m;
  - log 1.3 m (was 0.55 for all).
- 30 fed: pile radius 0.34 m, top 0.89 m, the reference's size.
- Rounds still lie low (log cabin).
- Stills: `teepee_08_start`, `_10_fed`, `_20_fed`, `_30_fed` (dusk), `_30_fed_dusk_6m`, `_30_fed_day`.

### 2. Every piece answers within a second (look)

- On landing:
  - sparks (6 + 5 per piece);
  - the light jumps up to +35% and decays over 0.8 s;
  - a lick of flame climbs the piece from foot to top over 0.35 s and fades by 1.2 s.
- Stills: `teepee_13_lick_0.1s / 0.4s / 0.8s_dusk`.
- **Rule lag today** (x48 clock, calm, `TeepeeProbe`):

| fire | kind | lit after | output +10% after |
|---|---|---|---|
| small 1.7 kW | twig / branch | 0 s | 0.2 / 0.1 s |
| small 1.7 kW | log, pole round, round, damp branch | never (>120 s) | never |
| steady 7.5 kW | twig / branch / log | 0 s | 0.3 / 1.0 / 0.2 s |
| steady 7.5 kW | pole round | 0 s | 3.4 s |
| steady 7.5 kW | damp branch | 2.0 s | 4.3 s |
| steady 7.5 kW | round 15 kg | never (fire under 8 kW) | never |
| big 13.9 kW | twig / branch / log / pole round | 0 s | 0.4 / 0.8 / 2.6 / 2.5 s |
| big 13.9 kW | round 15 kg | 1.2 s | 1.7 s |
| big 13.9 kW | damp branch | 1.0 s | 2.6 s |

So the rules answer within about 1–4 s. The "not responsive" feel was the look:
- A new piece only glowed weakly.
- The flame height stepped with the kW classes.
- A piece too thick for the fire showed nothing at all. FEED-HINT says it in the hands box, but nothing shows on the fire.

### 3. Flame from the pile; ONE draw number

- Flame height = max(kW height, 1.4 × draw × lit top × √(lit kg / 10, ≤ 1)), at most 2.6 m. 30 fed: lit top 0.88 m → about 1.85 m, about 2x the teepee, like the reference.
- Tongue width is capped by the lit base (0.15 + 0.8 × lit radius). The coal bed is capped at 2.4 × the pile radius (it was a 1.6 m orange plate).
- **Draw** = 1 + 0.5 × clamp01((top / base radius − 0.5) / 1.5):
  - a flat heap (as high as half its width): 1.0;
  - an open teepee (2x as high as its base radius or more): 1.5.
- Proposal for the rules: burn rate × draw, the same place as the wind's feed.
- Draw is never under 1, so a heap burns exactly as today. A wrong pile is never punished; an open upright pile only burns bigger and hotter (the director's 12-12 principle: realistic, the hard part elsewhere). It is a bonus you can see, not a hidden rule.
- The "never" rows in the lag table (a log or round on a small fire) are what Coder 3's change removes: every dry piece catches, slower when thick.
- Burn times, 30-piece feed, calm (`TeepeeProbe`, burnPerS × draw):

| draw | 90% burned | mean kW | peak kW |
|---|---|---|---|
| 1.0 (today) | 17.4 min | 15.4 | 79 |
| 1.25 | 13.2 min | 19.9 | 94 |
| 1.5 (teepee) | 10.6 min | 24.1 | 108 |

- **With wind**, take the larger: air feed = max(windFeed, draw). Both bring air to the same flame, so they do not stack. Today windFeed = 1 + 0.06 × wind at the fire × fed share, so 1.48 at 8 m/s.
  - In calm, a teepee draws 1.5.
  - In 8 m/s, a heap and a teepee burn alike.
  - A pit shelters the wind (it is already in the rules) but not the draw.

  Cost: a teepee eats wood about 1.6x faster. That fits "more air, bigger fire", and the player pays in wood.

### 4. The pit by day and dusk vs the reference

- `sbs_ref_vs_today_nopit_dusk.png`: today, a teepee on 55 cm of snow, no pit.
- `sbs_ref_vs_rulepit_dusk.png`: the rule's pit, forced.
- `sbs_ref_vs_widepit_dusk.png` and `_day`: a 1.5 m pit, forced.
- `teepee_30_after10min_dusk.png`: what 10 minutes of burning really leaves.
- Log: `pit_after_600s` snow under 0.68 m (was 0.70).

My position: the wide pit is the look to aim for. It needs either a much faster melt under a fire (×5–10, which changes the wet-wood rules), or the player digging the pit with the shovel we have (Dig exists; build the fire in it). I'd go with digging: it is a choice, it costs work, and it is honest.

### Follow-ups (not done)

- Coder 3 draws its own small flame and light at the hand for a carried burning piece (FireRig), because it stayed out of FireView. Once PILE-1 is in, that hand flame should use this flame look (tongue + lick).
- The look gaps under Cons 2: glow halo vs blue snow, one flame body, dark sticks, dusk colour.
- If digging is the pit answer: a fire placed in a dug hole should sit on its floor (FirePos already uses the surface, so it does).

---



Branch `survival/pile-1` from 74bda288. Sheet: `reports/playtest/2026-12-11_flame/pile_after/` (`pile.csv` + stills).
No FireRig change. The rules (`baseRadius`) are **not** wired to the pile. That is the stop-and-report below.

## Cons first

1. **The rules still use the fixed 0.5 m fire.** The drawn pile reaches 0.87 m radius at 60 pieces, but these do not follow it yet: snow on the fire, the melt pit, "falls into the fire", the snow-throw skip, and the put-in reach. Wiring them is a large change (table below), so I stopped as ordered.
2. **Show costs about 0.28 ms per frame at 42 lit pieces** (0.48 ms worst). It was about 0.05 ms before. A round's footprint scans all 217 cells, once per round per frame. That is fine for one big fire; ten big fires would cost about 3 ms. The cheap fix, if needed: cache the cells under each footprint once per piece.
3. **A big fire is wide, not tall.** The pile top is 0.6–0.7 m for 10 to 60 pieces. Rounds (40 cm) lie low on the bed by design, and sticks lean on them. Flame height still comes from kW only, as before.
4. **Some pieces are drawn within 3 cm of another**: 0 of 7 at 10 pieces, 3 of 21 at 30, 5 of 42 at 60. These are sticks leaning in the same ring, crossing. They are not one inside another, but picking one there may hit its neighbour.
5. **There are no "before" stills at 30/60.** The old code drew at most 16 pieces, so the 17th piece on was invisible: 30 pieces looked like 16. The old layout drew rounds side by side with every stick in one teepee in the middle.
6. **Rounds are big (40 cm), so they spread the pile most.** At 10 pieces fed (7 left), the pile is already 0.57 m across because of one round. Twigs alone stay in the middle.
7. **Rebased on f0985a67** (Coder 3's fire-play-1) with no conflicts. Coder 3's side-fire edge uses base/flame radius, not the drawn pile. To make a wide pile join sooner, `FireView.Pile.PileRadius` is the number to feed it (not done).
8. **TOP-1 (flames seen from above) is a blend, not a real top-down flame.** From 70° at 4 m the old cards were already passable; the fault shows close and steep (85° at 2.2 m), where the cards splayed out like a starburst. The cards now turn to face the eye and stand along the camera's up, so the flame reads as one body rising toward the top of the screen. Straight above, that is still a 2D sprite, not a ring of fire. No added cost: same quads, two more vector ops per tongue.
9. **The coal bed reads as a big orange ball from above** (a squashed sphere, wide on a big pile). This was there before and is not fixed here.

## What it does

- `FirePile` (pure):
  - The bed is 9 hex-like rings, 0.15 m apart (217 cells).
  - A stick goes to the innermost ring that is not steeper than 35° against the next ring out, on the lowest cell there. So twigs stack up in the middle first, then the pile spreads outward like a cone.
  - A round lies flat on the bed (≤ 6 cm high where it goes). It covers every cell under its footprint and lifts them to its top, so rounds lie beside each other, never through each other, and sticks put there rest on them.
- `FirePieces`:
  - Up to 96 pieces drawn (was 16).
  - Each piece keeps its cell for life. Heights are redone every frame from the pieces' burned-down sizes, so the pile settles as wood burns (30 pieces: top 0.59 → 0.48 m after 5 minutes).
  - Sticks lean inward, steeper higher up (a teepee in the middle). Rounds criss-cross by layer, like a log cabin.
  - New members: `PileRadius`, `LitRadius`, `PileTop`, and `PieceAt(k)` (world spot of piece k, for picking it back out).
- `FireView`: tongue count, flame spread, glow size and bed size grow from `LitRadius`. They never shrink below what kW gave before.

## Stress (sheet, calm, stones base)

| fed | in fire | drawn | pile r | top | kW | size | Show mean / worst |
|---|---|---|---|---|---|---|---|
| 10 unlit | 10 | 10 | 0.42 m | 0.63 m | – | – | – |
| 10 lit | 7 | 7 | 0.57 m | 0.59 m | 27 | Big | 0.08 / 0.13 ms |
| 30 unlit | 30 | 30 | 0.57 m | 0.67 m | – | – | – |
| 30 lit | 21 | 21 | 0.57 m | 0.59 m | 74 | Big | 0.16 / 0.25 ms |
| 30, +5 min | 17 | 17 | 0.55 m | 0.48 m | 23 | Big | 0.15 / 0.38 ms |
| 60 unlit | 60 | 60 | 0.87 m | 0.73 m | – | – | – |
| 60 lit | 42 | 42 | 0.87 m | 0.59 m | 133 | Big | 0.28 / 0.48 ms |

"in fire" is less than "fed" on a lit fire because twigs burn out during the feed (one piece a second). Every piece in the fire is drawn as its own thing.

## Rules that change if the fire's radius follows the pile (not done; numbers for the call)

| rule (where) | uses | now (0.5 m) | 30 pcs (0.57 m) | 60 pcs (0.87 m) |
|---|---|---|---|---|
| snowfall onto the fire (Burn.cs:193) | πr² | 0.79 m² | 1.02 m² (×1.3) | 2.38 m² (×3.0) |
| melt pit area / sink speed (Burn.cs:193, 238) | πr² | 1× | sinks ÷1.3 | sinks ÷3.0, pit 0.87 m wide |
| start melt (FireRig.cs:99) | r | 0.5 m | 0.57 m | 0.87 m |
| lying wood falls into the fire (FireRig.cs:386) | r + 0.3 | 0.80 m | 0.87 m | 1.17 m |
| snow throw skips the fire's pit (FireRig.cs:517) | r + 0.5 | 1.00 m | 1.07 m | 1.37 m |
| put-in reach, NearestFire (FireRig.cs:540) | r + 0.4 | 0.90 m | 0.97 m | 1.27 m |
| catches from the fire (Spread.Catches) | centre distance | – | – | a log 1.0 m from the centre is 0.13 m from a 60-piece pile's edge, but is judged at 1.0 m |
| heat ring (Burn.Reach) | 2·√kW, no radius | unchanged | 17 m at 74 kW | 23 m at 133 kW |

My position:
- Wire the four distance rules (into, throw skip, put-in, start melt) to the pile radius. They are small and fix real faults: wood lying against a wide pile but "not in it", and the put-in reach falling short of a wide pile.
- Hold snowfall and the melt area. ×3 more snow onto a big fire changes blizzard balance. It helps the "hard" goal, but it needs a WOOD-BUDGET re-run before anyone decides.
- Measure Catches from the pile's edge, not its centre, once the Lead says yes. This is a one-line change in FireRig (Coder 3's file).

## TOP-1: flames from above (Lead's add-on)

- `FireView.SteepFace` (on). Between 30° and 70° of eye elevation over each tongue, the card blends from "turns round its upright" to "faces the eye". It is 30% shorter and 35% wider when fully steep. Its up is the camera's up, so it is steady even straight above.
- Before/after in the sheet, every pile and phase, day and night:
  - `pile_*_top70_before/after.png`: camera pitched 70°, 4 m off.
  - `pile_*_top85_before/after.png`: 85°, 2.2 m off (standing at the fire, looking down).
- Cost: 0 new objects. Show was 0.26 ms mean at 60 pieces, the same as without it.

## Checks

- `PileTests`: 6/6 pass (stacks before it spreads; cone no steeper than its slope; no two pieces in one place; rounds go low; same pieces, same pile; cells on their rings).
- Suite on f0985a67: 930/931 pass, 1 skipped (as before), 0 failed. Fire check: PASSED, 0 errors, 0 rule fails.
