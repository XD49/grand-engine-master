# Coder 4: JOB 3 + JOB 4 checkpoint (cons first) + hand-over 6

- **Branch:** survival/levelpack2. LEVEL-PACK2 b171023f; JOB 3/4 come on top of it.
- **Worktree:** D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4.

## Cons first
1. **The state sheet is the look for each state's inputs, not the fire rules reaching those states.**
   - `FlameStatesTool` feeds seven fire views the values each state has: kW, lit pieces, wetness, wind at the fire, fading, water, soot.
   - The real fire going through the states with the real keys is the JOB 3 fire-loop video. That is NOT recorded yet (next step).
2. **The flames are flat camera-facing quads.** Seen from straight above they thin out. They are grey-box: one code-made texture, no animation frames.
   - The oil fire reads as separate cut-out tongues.
3. **Wet sputter:** tongues drop out about half the time while steam is high, so in a single still a wet fire can show almost no flame.
4. **Wind-torn lean is capped at about 48° from upright (full at 8 m/s at the fire).**
   - A sheltered fire gets the lower wind-at-fire from the rules, so it stands up.
   - Not yet shown side by side with a sheltered fire.
5. **The firelight is unchanged in kind (one point light).** Next to a steep drift it still makes a bright blot on the drift. That is real light, but it can hide the flame.
6. **Wood:** sticks are now a small teepee (0.48 m sticks). They char toward black and shrink with the wood left, measured against the most wood the fire held. A refilled fire resets this.
7. **JOB 3 night fill is Survival_Fire only:** ambient += `nightSkyFill` (0.08, 0.09, 0.12) × darkness, added after OneRig. Survival_One's night is unchanged. Not judged in a capture yet.
8. **The JOB 3 HUD overlap fix is by position, from reading the code, not from a capture.**
   - The fire debug readout (I) moved below the dig HUD's OnGUI block (y −190).
   - The fire message line moved below "wind chill / fire" (y −112).
   - OnGUI does not show in cam.Render frames, so the frames cannot prove the top-left.

## Done (this checkpoint)
- **JOB 4 flame look:** `FireScene/FireView.cs` rewritten. The egg is gone.
  - **Tongues:** up to 7 camera-facing quads with a code-made flame texture, alpha-blended so they read on white snow. Each sits on a lit stick, outside the teepee.
    - Count = lit pieces (capped by kW).
    - Height = flame m from kW.
    - Width follows height.
    - Lean and stretch downwind with the wind at the fire.
    - Dying: tongues drop out and colour reddens. Wet: sputter gaps and a duller colour.
    - Oil: 7 tongues spread over the pool, 1.25× taller, yellower, black smoke ×1.6.
  - **Ember bed:** a low dome. Glow from the coals (squared, so it dims fast). Size from the wood left. Drowned = black.
  - **Sparks:** a small stretched particle set. Rate follows kW and wind (wind-torn ×4) and is cut by sputter. The wind carries them.
  - **Drowned:** a steam burst once (60 puffs), black wet wood with a sheen, no glow.
  - **Firelight:** intensity, range and colour follow kW as before. It now flickers more when dying or sputtering.
  - **Smoke and steam** lean with the wind (as before).
  - **Cost per fire:** 7 quads, 1 dome, ≤ 9 sticks, 3 particle systems (≤ 780 particles max, typically < 150), 1 unshadowed point light, about 20 transform writes per frame. One shared flame material, colour by property block.
- **State sheet:** `reports/playtest/2026-12-11_flamelook/sheet_all_states_day_night.png`. Per-state stills: `<n>_<state>_<day|night>.png`, plus `00_row_*`.
  - Run with `-executeMethod GE.Survival.FireScene.EditorTools.FlameStatesTool.Sheet`. Rows are placed on the flattest ground 15-45 m from the scene's fire.
- **JOB 3:**
  - Big wind word: "calm" → "no wind" (it is the wind, not the preset; test updated).
  - Info line: `WeatherLabel()` tells the wind added (from LEVEL-PACK).
  - Burning cue: orange edge vignette + "burning: step out of the fire", only while HurtNow > 0 (from LEVEL-PACK, not yet seen in a capture).
  - Night fill and HUD positions (above).

## Next (in order)
1. **The Survival_Fire real-key drive + fire-loop video.**
   - Extend `One/Editor/PlayDriveTools.cs` with a `Fire` entry. Same PlayerLoop key driving, `CursorGate.Driven`, frames + captions at font 64.
   - Survival_Fire's editor asmdef may need the Input System reference. Or put the drive in FireScene/Editor and reuse the pattern.
   - Keys (FireRig): F pick up / chop (hold), X put one in the fire, Q lay one down, C strike a match, V throw a shovel of snow on the fire, L new fire place (Shift+L on stones), O pour oil, K shoot, I readout, [ ] wind, 5-8 weather, N clock.
   - **Show:** the tools 1-4 working in the scene (scoop+throw, pick, raise, level).
   - **Then the fire loop:** embers → put wood in (X), strike a match (C) = catching → steady → wind up with ] = wind-torn → a damp piece = wet/steam → let it die = dying embers → snow on it (V ×n) = drowned → oil (O) + match/shot = oil fire → stand in it = the burning cue.
   - **Then night** (Shift+N) = night fill.
   - Check the weather label with wind added.
2. **Stills from the video moments.** Cons first. Suite green. Push, send the sha.

## Rules
- Stay out of BornDrift/BornSnow/DriftRules/the walker. No Survival_World.
- Revert TimeManager.asset after batch runs. No bare stash.
- Check Unity.exe on this worktree before batch runs. Cons first.
