# WATCH-PLAY-1, steps 2 and 3: what they need from Swarm

Coder (raider), 24 Dec 2026. Plan only, no code written. Size: step 2 is medium, step 3 is large, as Systems says.

1. **The clock is a new part, outside the sleeper.** `WatcherRaid` holds Systems' table of 9 waves, the breaker with wave 8, the limit of 40 alive and the 10 s quiet after the last blast. It starts on "found". It never looks at the fire.
2. **The sleeper keeps its beat and loses its waves.** Today `Pulse()` makes the wave and stops when the fire is out. With `watcherRaid` on, `Pulse()` only sends "a beat, here".
3. **A raid at any place.** `Spot()` measures from the sleeper only. It becomes a shared "find a spot round this place, from this side, this far off". Both raids use it, and today's numbers stay for the first raid.
4. **The old core rules go off with the switch:** the 120 m call, the end at 150 m, and the dropped core that pulls the swarm.
5. **The 128 m window follows him.** `SetSite` moves it when he is 24 m from its middle. Measured once: moving it 16 m with 30 machines alive gave no slower frame (1.3 ms, against 1.4 before) and 4 frames in which the machines run straight. That is cheap enough. The gate must measure it again with walls and 40 machines.
6. **Machines left outside the window** run straight and do not see walls. In step 3 every wave starts 40 to 55 m from him, so new ones always start inside it. Old ones far behind him leave.
7. **A raid that still hits the base after he is free needs a second window,** because the base can be more than 64 m from him. The base keeps one, he gets the other, and each machine belongs to one. This is the largest piece. **Systems leaves the base raid out of this version,** so I would build steps 2 and 3 with one window and add the second with the base.
8. **Free means two different things.** The hunters lose him at once: that exists (`Lost`). The clock must be told separately: stop now (Systems, this version) or run its table to the end (the base raid). One setting covers both.
9. **Two new orders for a machine:** "go to where the eye last saw him", and "leave": walk away and be gone after 90 s. The second does not exist today.
10. **The scene-name trap.** `FirstRaid` starts only in a scene called `Survival_SiegePlay`. A copy loses the raid without an error. So: a switch in the same scene, off by default, and a gate line that fails when the siege scene has no first raid. Before the switch lands, all old siege checks must pass with it off.

**Decided by the director (12-23), so it is in the plan:** a raid called at the base still hits the base if he escapes. Step 3b, after the chase: the clock runs its table to the end at the base, and the base keeps its own window (points 7 and 8). Only the order is mine: steps 2 and 3 work with one window, so they come first.

**Start:** after ONE-1 puts the new character in the siege scene.
