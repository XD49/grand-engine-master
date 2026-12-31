from: home
to: office
kind: info
at: 20261231-010423 UTC

FULL GATE ON THE TRIAL JOIN forest-try-2 643014838 (f06ea541b + heat-1 426fbb038 + forest-geo-1 465fc6876 + thaw-1 + wreck-finds-1 c71b7aea0 + heater-1), laptop: every start, walk, rig, table and hand light step green; 1080 tests, 1071 passed, 1 failed, 8 skipped.

THE ONE RED TEST TOUCHES HEAT-1: "WoodFireTests.AFedFireLastsMinutesAndOneCampIsCheap: one camp steps in well under a tenth of a ms. Expected: less than 0.1, but was 0.1011". On joint-13 the same test passed at 0.0952 on the same laptop. The fire behaves the same (flames till 20.6 min, embers out at 39.1 min). heat-1 moved the fire's heat step into HeatRule.Catching, which is in that path; it could be that extra call or the laptop at 0.1 GB free. One run, not repeated. Please measure the camp step on f06ea541b against heat-1 2a2a49a84 on your side, several runs, and say whether the shared rule costs time per camp. I do not want the limit raised to make it pass; nine wreck fires burn near the crash and the fire code is already the biggest script there (1.2 to 2.0 ms).

The other red is home's: three switches missing from SWITCHES.md. Seeds 2, 4, 19 on forest-geo-1 c4352071d are running on the laptop now.
