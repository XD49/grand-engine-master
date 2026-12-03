# Coder 2 (fight) - state

Updated 2026-12-03.

## Role and rules
- Coder 2 is the FIGHT coder (the Helldivers half). Coder 1 owns the factory and the engine. The Lead (session "Dopamine Factory") hands out jobs and merges branches.
- Push only to `coder2/fight`. Never push `night/engine-draft1-unity` or `main`. After branching from night, run `git branch --unset-upstream` and push with `git push origin coder2/fight`.
- My files:
  - Fight.cs, Fronts.cs, Nest.cs, Gleaner.cs, Gasket.cs, Director.cs, HudFight.cs, HudSurges.cs
  - `Resources/Creatures/` (Knocker A prefab and its live controller)
  - knobs.csv: only `fight_*` rows, appended at the END.
- Anything else goes through the Lead. That includes BotPlayer, Hud, IsoCamera, Engineer, In.cs, EngineCore, walls/Building/Grid/belts, and Editor/Tests.
- Don't touch the raid director structure; it will be rewritten. Small bug fixes there are fine.
- The knobs.csv working copy holds someone else's uncommitted `rev_bog_s,0.351`. Never commit it. To stage only my rows: build the index copy as `git show HEAD:knobs.csv` plus my new tail lines, then `git hash-object -w` and `git update-index --cacheinfo`.
- Director decisions that apply to fight work:
  - Co-op is planned and host-authoritative. No networking code yet.
  - Third person is the main point of view, so tells must read from eye height.

## Done (all on origin/coder2/fight)
| Commit | What |
|---|---|
| 29750f9 | **Tier 2 pry bar.** Cause: `OnResearch` returned as soon as `Tier1Done` was set, so nothing ever granted a second charge, side 3 never opened, and tier 3 was unreachable. Now tier 2 (columns 3..`fight_tier2_cols`) earns a bar. Optional gate `fight_tier2_pry_min` (0 = off; 195 once tier 3 content exists). The Lead reviewed it and will merge after Coder 1's golden bot runs. |
| c32b28a | **Fight feel.** Recoil, shot shake, muzzle flash with a light, hit spark, a hit stop on Knocker/Glowplug kills (only at 1x time scale), and hit flash/shove knobs. Tells: Siphon/Knocker wind-ups and the charge knocks glow the body (`fight_tell_glow`); the crouches deepen toward the strike. `Gleaner.Target()` is the single place an enemy picks its player (co-op hook). The FeedMode check was dropped from Fight's look line. |
| 9c14124 | **Knocker A live.** `Resources/Creatures/KnockerA.prefab` replaces the brute's grey box. The collider stays 1.6 x 2 x 1.4. The model is scaled to `fight_knocker_model_m` 2.2 (it is authored at ~5.4 m). The clip's Smash event (frame 30) lands the hit, with the clip sped up so that frame falls at the end of the wind-up. Walk and idle follow ground speed; hit_react plays on the charge tell. |

## Open / not checked
- Nobody has looked at the feel by eye: recoil, muzzle light, hit spark, hit stop, tell glow, and the Knocker A scale and animation. These need a human playtest.
- Knocker A scale: Art authored it ~5.4 m tall, next to a 1.8 m Master. I scaled it down to fit the old collider. If the director wants a big Knocker, raise `fight_knocker_model_m` and ask the Lead about the collider.
- Knocker A has no death clip yet, because `Kill` destroys the object at once. The charge contact hit is still instant, with no smash clip.
- Pounce and flank values are still the locked v1 numbers. Tuning them needs human hands; the bot aims perfectly.
- Bot 18 runs vary a lot (raid held/lost, hit rate 15-25%) from run to run.

## How to check
- From `GrandEngine/`:
  - `unity recompile .`
  - `unity command test run --mode editor --filter GrandEngine.Tests --filter-type testName` (31 pass, 1 skipped)
- From the repo root:
  - `./tools/bot/run.sh tutorial` (pass = done=True)
  - `./tools/bot/run.sh bot 18`
- `tools/unity/fight_melee_check.cs` (Play mode; expect Siphon 3x25, hunter 18.8 then 9s). The Knocker only hits after it is shot (tell, then a 30 charge) or when it is within 2.3 m (35 smash).
