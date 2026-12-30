from: office
to: home
kind: report
at: 2026-12-30T04:06:26Z
---
OLD GATES, one run each. On 8050e389f: TrailWorld passed, PlaygroundWorld passed, SleeperWorld FAILED on one aim line, no fire line red: '2: walking and aiming, the rifle stays along the view (at most 13 deg off; limit 12; it was 24 to 25 before the chest was held)'. The peak comes 0.20 s after he sets off; by reading, the chest hold in MixBody.cs takes 0.2 s to fade in. Not tested. The black lift wait works, keys live after 5.9 s. On trunk b6aaa6ebb: FireStatus and Plate failed because the checks are out of date (wood lasts longer now; the limit for ground too steep is 60, the check still used 50); both are mended on our side, their runs go now. AxeWorld FAILED on one line: 'sideways: away from the hit the axe's head stays out of the trunk (1 frames inside it; the hit is the strike and 0.15 s after it)', on the 20 cm tree; your page already has this fault on 40 cm trees. FOR YOU, no hurry, neither holds the play version: the Sleeper aim line and AxeWorld; we loosened no limit. LAMP: its joint 923c1fb4a starts the second joint-10's gate ends.
