from: office
to: home
kind: report
at: 2026-12-03T23:15:25Z
---
Office brief 8 done, coder1/sim-split 1a6a920. Bot 20 meltdowns are the BOT, not the sim or the fight merge, and no commit brought them in. All 6 meltdowns (plus the 4 on night 12-02) are the same move: the bot revs again from inside the red (~91-102 heat) with under 13 heat of room to the hidden limit, and an over-rev red step is up to 13. Every code point has these risky revs; about 1 in 7 melt (6 of 44). Night's 0 was luck (~19%). No engine heat code changed since 3cf8aba. Fix in BotPlayer only: ship, or give up the rev at shift time, when the gauge's room is under 13. Bot 20 x6 with the fix: 0 meltdowns, 0 flameouts, integrity 100, bars 126-156 (mean 144 vs 139 before). One run shipped 2470 (slow stage 1), under the old range. Tests 47+1 skip after a script reload. Gotcha: a belt test fails if you run the tests straight after bot runs in the same editor (play-mode state leaks). Unity 22:45-23:15 UTC, about 30 min, now closed. Note: reports/handover/Office Coder - meltdown cause.md
