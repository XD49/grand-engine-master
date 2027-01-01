---
name: searcher-replaces-far-eye
description: 1 Jan 2027 - director ordered a test of a big flying searcher (helicopter-like) in place of the far Watcher eye; his answers so far
metadata:
  type: project
---

1 Jan 2027 discussion, then "Yes please build the searcher". The far eye on the summit had line-of-sight trouble over random land; he proposed "a helicopter enemy that flies close by and there could be many".

His answers (decided for the TEST, final verdict waits for his play):
- Can be shot down; DECIDED: takes about 4 rifle magazines.
- No far beam from the summit. The light need not be seen from the wake place ([[beam-not-massif]]).
- Flies high; when it finds the player it lowers itself but stays above the treetops.
- On foot you CANNOT outrun it (corrected by him the same day; the Lead first read it the other way). Only a vehicle outruns it. Before vehicles the only escape once found is the flashbang ([[flashbang-escape-idea]]); otherwise it calls the raid and there is no getting away. Purpose: it stays scary in the first hours.
- His picture: "like a flying tank, big and slow and hard to shoot down". Lead's reading: heavy and slow to turn/accelerate, but top speed still above his sprint; lamp turns faster than the body.
- A BIG flying thing. When it comes: a lot of sound and wind blowing, "just like helicopter". This overrules the Lead's "not a helicopter in sound" condition.

Lead's proposals he has not answered: tower stays on the summit as the dark final place ([[the-watcher-idea]]); few searchers, not many, more with height ([[attention-follows-progress]]); shot down = drops a component, a new one arrives later; light angled forward so trunks cast hiding shadows.

**How to apply:** test = SEARCHER-1 by Coder 4, switch `watch.searcher` OFF, old eye untouched until he has played it. Raid-follows-the-spotlight stays ([[sleeper-play-1-12-24]]). Build it co-op ready ([[coop-plan]]): hunts the nearest player, not `Him`.

**1 Jan 2027 DECIDED (director), noise and the searcher:** Coder 3's check proved loud noise never raised attention (never built). His answer: "yes, heavy shooting should call the searcher to me, but it come to the last place that the sound has been trigger the attention, so we might be able to run away before it reach us. So the searcher go to the place they hear the sound and they search around." = shots (and blasts) build a fading count; when it trips, the searcher flies to that PLACE and searches around it; it does not know where he is. Axe, felling, running stay silent (Lead's guard from his 25 Dec rule, he did not object). Ordered at Coder 4 on survival/searcher-1 as watch.searcher_hears, OFF.

**1 Jan 2027 ~22:35, DECIDED (director, "Agree with A"):** dead trees MAY hide him from the searcher; on losing sight it flies to where it last saw him and searches there (as for sound). He gains seconds, not freedom: running on foot must still not get him clear (test had 2 of 4 runs red, worst 90 m clear = the fault to mend). Ordered at Coder 4 as a small switched piece AFTER the joint-17 hand-in (search radius/time as data rows, per hunted player).

**1 Jan 2027 ~21:00, LEAD PICK (to present to the director):** Coder 4 found he can get clear of the searcher on foot for good by hiding 3-8 s and turning 90 degrees (the light flies on along his last seen heading). Lead said yes: while searching it may NOTICE him in plain sight within 40 m of its light (data row, behind the same OFF switch); noticing = only a new last seen place, never a lock; trees, roofs, hull still hide him; 8 s or more hidden with a turn still gets him away. Widens Coder 3 condition 3. Not pushed yet.
**~21:10, APPROVED by the director: "Yes to coder 4"** = the searcher noticing him in plain sight within 40 m while it searches is his decision now, not only a Lead pick.
**1 Jan 2027 late evening:** Coder 4 pushed survival/searcher-search-1 b6ce5d421 (switch watch.searcher_last_seen, OFF): searches round the last seen place, notices him in plain sight (row searcher.lost_notice_m = 40 m on a clear day; in fog, snowfall or night it uses the patrols 18 m rule). Harder check green twice on seed 1. Still escapes on foot: 8 s hidden with a 90 degree turn in snowfall; worked out (not run) about 4 s in fog or at night. Ordinary daytime snowfall counts as fog (97 pct cover at 35 m against a 60 pct limit). To make snowfall harder the value is the 18 m, which is also the patrols row: for the director, not changed. Co-op: checks every player, not tested with two.
