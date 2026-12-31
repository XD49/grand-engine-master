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
