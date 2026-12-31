---
name: approved-ui-is-the-only-ui
description: 31 Dec - director lost trust: the play set showed the old bench list, not the one window he approved 30 Dec; new crafts were built into the old list
metadata:
  type: feedback
---

31 Dec 2026, director: "Why did you do that. I lose trust in you now. I was very clear. And how did you missed it ?" He saw Coder 2's screenshot of crafting on joint-15: the OLD bench list. He approved the ONE WINDOW on 30 Dec (ui_5_one_window, `play.one_window`, see [[inventory-direction-12-16]]).

What went wrong (the Lead's faults): (1) snowshoes, shovel, heater and plate were built by the home coders into the old bench list after the window was approved; the Lead never ordered them into the window's `Tables/recipes.csv`. (2) The Lead wrote the play set from the switch names it had in mind and never read the switch page against his approvals, so `play.one_window` stayed off. (3) Nobody's check ran with the window on.

**Why:** an approved screen is a lock ([[check-locks-before-presenting]]); showing him the old one reads as his decision being ignored.
**How to apply:** once he approves a screen or system, every NEW feature is ordered into it, never into the thing it replaces; every order says so. Before any play set goes out, read EVERY switch on the page against his approvals: each approved one is on, or he is told why not before he asks. The gate's play-set run uses the approved UI.

**31 Dec night, AUDIT of joint-15 (bdcf8c8df) against his 30-31 Dec decisions, after he asked "are there other things we talked yesterday and still wrong?":**
- APPROVED, BUILT, but OFF in the Lead's play set (now being added after a laptop run): crash.real_logs, fire.light_follows_warmth, fire.shadow_brightest, snow.soot (498 ms spike of 30 Dec never closed), hud.battery_bar, patrol.forest_sight, enemy.ice_blue_glow, enemy.packs_snow, forest.litter_back, forest.rocks_back, anim.knee_reach (mend, unjudged); crash.patrol_search (shape decided 30 Dec, only the Lead's "unjudged" kept it off; own run first). play.one_window also carries: fight keys 1-4, the red flash when hurt with the pack open, forest.rows.
- BUILT WRONG / NOT BUILT in joint-15: bench is still an automatic spot at the hull, not the 1x2 grid piece he places (30 Dec); machines cannot break bench, box or hearth (31 Dec); storage box only by a test key, no plank cost; snowfield -3 C by wind not built; the one seed wind / living wind not reachable in play; no 15 degree snap or align toggle; narrow wood despawn rule not built; heater not in loot boxes (thaw crate only); beam reach 3 (home note) vs 4 (office sheet) unclear.
- With the window on in bdcf8c8df NO bench opens the old list (Coder 2, by reading): snowshoes, shovel, heater cannot be made until WINDOW-ROWS-1 (office/window-rows-1, Coder 5 proves on survival/window-checks-1).
- Approved but honestly not ready: enemy.climb_high (step 1 of 4), thaw.sleeper_big_fire (waits for the raid curve), watch.poor_sight (gaze off).
