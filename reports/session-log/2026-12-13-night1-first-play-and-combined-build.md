# 2026-12-13 (Sunday) Lead session log: Night1 first play, combined build

## Done
- Trunk explore/frontier-ring1 moved to addc3854 (director pushed).
- Match rule (survival/match-aim 65bd399e) and snow-cover fix (survival/smother-cover 511de4b7): home PASS, PC1 PASS (pc1/qa-12-06 4e8ca11c). Not on the trunk yet.
- Director played Survival_Night1 (night1 35448518) for the first time: far too easy.
- One combined build for his next playtest approved; both coders briefed and working.

## Decisions (director)
- Weather: snow always falls, fog always, clear sky only rare after a long blizzard; blizzard ~2 % at the start is fine.
- Day look: old WX-0 white day, a step greyer for depth and silhouette; the Lead picks the grey step.
- Falling snow: built from the WIND STREAKS (Cold1 night look), big flakes out; snow takes scene light; intensity must rise with weather; wind lifts snow off the ground.
- Match lights the thinnest dry piece near the crosshair line.
- Hard start: leaving the fire = diving (Subnautica); man not dressed for it; wind, snowfall, short view, colder; warmth empty ~45 s outside, dead ~30 s later; burn rate unchanged. Never tell him it is too hard.
- Hold from the bench + armful (simple count), bench camera, thin snag trunk must cut; track made by foot prints; fix saw-tooth snow edges and the dusk shadow.
- Process: coders report per block only; Lead gives him ONE summary morning and evening plus decisions and "ready"; batch tests; full suite + PC1 once on the combined build; two bots, one video; clear chats at block ends.

## State of work
- Coder 4 (GE-merge-12-13, survival/night1 75e8494d local): report 1 accepted: wind 7-9 m/s, fog 4-38 m, air -32, warmth empty 48-55 s, forest trip does not fit; dusk shadow fixed. Now block 2: foot prints (0 pressed so far), snow edges. Then combined build + bots P/U + video.
- Coder 3 (GE-hands, survival/hands off night1 35448518): block B = hold + armful (budget 30: twig 1, stick 3, split 6) + thin snag cut (6 pieces). Then block D = streak snow, day look + grey strip (Lead picks), intensity ladder, tool bar + head light (to build, ~1.5 h). weather-sim pushed 2352dc6b (Live/Pin/Release API).
- Date told to the director: Tuesday 15 Dec evening, Wednesday if prints or bots need a second pass.

## Open / waiting
- Morning summary owed to the director (Mon 14 Dec): where both coders stand.
- Trunk move for match-aim + smother-cover: with the combined build, one push command for him.
- PC1 notes to close before the combined build: embers reach further after the cover fix; Fire2 leg 5 out at 30.6 vs 60.3 min; "revived" line must need a burning segment (Coder 3).
- Snow build-up without limit (1 m per 10 game days): his answer whether it can wait is still open.
- Side branch survival/night1-carry a0e4c5c7 (carried fire max +5) is merged into Coder 4's build; tell him in the summary.
