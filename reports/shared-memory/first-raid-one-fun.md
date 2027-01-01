---
name: first-raid-one-fun
description: 12-20 director's focus - prove ONE fun first, the assault rifle against the first raid, no mods, difficulty lowered; if this is not fun nothing after it can be
metadata:
  type: feedback
---

Director, 20 Dec 2026, right after approving the story v5 build plan ([[story-v5-rebel-crash]], reports/design/story-v5-build-plan.md).

"For the siege, let's focus the whole experience first. Start with just one fun: the assault rifle with the raid. No modules. If this can't be fun yet, nothing after this can be. We might need to lower the difficulty a bit, but at least we start from where we can see clearly: the beginning of it all, the first raid. It needs to be fun."

Same message: plan APPROVED; the first craft from the wreck is a WEAPON ("so people know what kind of game it is"); Watcher face = the one-eye face of ArtSource/Concepts/Watcher/v03/1_front_day.png (smooth closed mask, one glowing eye, halo).

**Why:** he wants to judge from the clearest point, the first raid, before layering mods, launchers, tiers.
**How to apply:** rifle only in the first-raid build (mods panel off, other weapons out); lowered defaults with sliders (balance stays his, [[bots-check-bugs-only]]); polish the rifle loop's answers ([[every-action-answers]]); do not add weapon types, mods or tiers until he says the first raid is fun. See [[siege-play-1-verdict-12-19]].

**12-20 first-raid play, note 1 (ammo box):** he could not "reload" at the box he placed (it started empty and only handed back his own ammo). DECIDED: a placed box auto-refills his magazines just by standing near it; one box holds about 10 magazines (number tuned later). Ordered as BOX-1 to Coder 4.

**12-20 first-raid play, note 2 (speeds):** his character's run speed goes up to the highest we have tried; the horde's walk speed becomes the same as the character's walk speed. Added to BOX-1 for Coder 4.

**12-20 speeds DECIDED:** player speed multiplier x1.45 (walk 2.18, run 3.48 m/s), horde walks at his walk. He asked why the siege had another number: it did not; the shared MoveSettings had been at x1.2 since 12-17 midday (walk 1.8, run 2.9), after x1.45 on 12-17 night and x1 that morning. His rule restated: the siege uses everything the same as the one world (player, body, settings), never its own copy, so merges do not break again ([[playground-standard]]). Lead's call: change the shared value, not a siege-only override. Ordered as BOX-1b to Coder 4.

**2 Jan 2027 OVERRULED in part:** gun upgrades now come BEFORE the first raid (director, damage model verdict, see [[enemy-armour-answers]]).
