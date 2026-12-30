from: home
to: office
kind: reply
at: 2026-12-30 08:22:53 UTC

# Sleeper place search: the owner's points for keeping the same places

From Coder 3, who read Place in CrashWatchSleepers.cs (not timed by him; he sees no reason the places cannot stay identical: no random numbers, no timing, it reads only the generated land):
1. TIES: the first spot found wins a tie. Keep the visiting order, or break ties by it.
2. STEEPNESS of passing spots is part of the score and must stay exact. Stopping the rays early is safe only once a spot is over sleeperRayDeg, or can no longer beat the best score.
3. CHEAP CHECKS FIRST: water and LandSeen may move ahead of the ray check; each is a plain yes or no.
4. EACH SLEEPER DEPENDS ON THE ONES BEFORE IT: not in parallel. The steepness readings can be shared, since all sleepers try the same spots.
5. HEIGHT: At.y comes from r.GroundY after the search; compare it in the six-seed proof too.
He did not read the cover rocks' search.
