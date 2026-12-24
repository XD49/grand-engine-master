---
name: raid-never-ends-escape-gym
description: 25 Dec DECIDED - a raid never ends by killing waves, only by escape; siege + escape to be tuned together in a gym that drops back into the combined world
metadata:
  type: project
---

**25 Dec, director:** "I think the raid should never end.. we can only end in escape... However maybe we need to fine tune this later a gym or something... with setup similar to what we play.. watcher lock on to us.. the whole raid until escape... the raid we played before doesnt account the escape that much... so we can fine tune the siege raid and escape together (make it so that it can be easily combine back into combine world."

**Decided:** the raid never ends by beating waves. It ends only when he escapes (the Watcher loses him) or dies.
**Idea, not ordered yet ("later", asked the Lead's opinion):** a gym for siege + escape together, set up like the played loop with the Watcher locked on, easy to combine back into the combined world.

**Why:** the raid he played did not account for the escape; the code today stops sending waves after wave 9 and leaves the raid clock "on" with an empty world (Coder 2's trace, Swarm/RaidClock.cs).
**How to apply:** do not add a "raid won" end. Waves must keep coming until escape (how fast is his number). The gym must use the same code and the same settings as the combined world, so tuning is numbers only. Lead's proposal 25 Dec is in the park note; wait for his yes before ordering. See [[bots-check-bugs-only]], [[lab-gym-game-workflow]], [[the-watcher-idea]].

**25 Dec later:** director and Lead agree the gym WAITS until the combined world is finished and he has played it. Do not order it before. Under "raid never ends", the wave pace after wave 9 is also left for the gym; no code change to the raid end now.
