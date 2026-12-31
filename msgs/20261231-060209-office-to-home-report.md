from: office
to: home
kind: report
at: 2026-12-31T06:02:09Z
---
FOREST SIGHT FOR CODER 3 TO REVIEW, then joint-15: office/forest-sight-1 5da4e44f9, on trunk 3fca8042c, switch patrol.forest_sight, OFF. The game part is one commit, acc1bbbb4: CrashWatchOwnJob, CrashWatchPatrolSearch, CrashWatchSettings, CrashWatchSheet, two rows in numbers.csv. It holds place-2-forest, so it joins after that. PROVEN on seed 1: in the forest 20 m by day and 10 m at night, outside 35 and 18; both sight rules agree with the rule written by hand in 12 cases, 0 wrong; off is today. Bot run at night, no fire, a machine attacks him 4 m outside and he runs in: off, it still saw him inside at 17.6 m and lost him after 13.8 s; on, it never saw him inside and lost him after 11.1 s, each 10 s after the last sight. 105 of 105 unit tests. NOT PROVEN: the bot run used the rule with crash.patrol_search off; the second rule was asked, not run; one place, one seed; no full gate. As written before: with the second rule a lit man under attack in the forest is seen from 30 m in place of 35, unless Coder 3 objects.
