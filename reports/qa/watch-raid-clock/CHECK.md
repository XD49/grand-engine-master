# Check: the Watcher's raid clock, the switch and the crowd helper

**PASS WITH NOTES.** Step 2 follows Systems' table and the decisions. Coder 3 can join the gaze to it.

Checked: `RAID-CLOCK.md`, `gates.txt` and the code at `aafd97543`, against the Watcher decisions, SYS-WATCH-1 and the build order. I ran nothing.

1. **Late waves were seen at full size only because the gate emptied the field.**
   - The gate removes every machine right after wave 7 (`SwarmGateRaidClock.cs`, `if (rc.Wave == 7) ClearAll(rig)`).
   - So waves 8 and 9 came with 15 and 16. The page says wave 7 was cut to 2, but not this.
   - By the code, if nobody is killed, waves 8 and 9 send no machine at all. Only the breaker comes.
2. **`Hold(seconds)` for a thrown flash has no gate line.** Only the last blast's 10 s was run. The page offers the call for a flash and does not say it is untried.
3. **Two sleepers can reset the raid.**
   - `Begin` goes on only for the same sleeper as last time. Another sleeper sets the count to zero, and going back starts at wave 1 again.
   - SYS-WATCH-1: the assault comes "once for each sleeper", and "goes on from where it stopped".
   - It does no harm in this version, where only sleeper B beats. The page does not say it.
4. **The worst frame is not on the page.** `gates.txt` has 148 ms for one whole frame, and 14.4 ms in the swarm's own code. The page gives only the crowd's mean, and calls the frame time unusable because the PC was busy.
5. **The life gate is red on 2c.** The page says so: 28 of 29, the cause not found. The same line was red once before this work.

Not proved yet, and the page says so: the gaze and the clock together, the crash world, the panel on a screen.

Matches the decisions: the raid goes on with the fire out, a pulled or dropped core is silent, and a beat only calls the Watcher. With the switch off, the old raid's gates pass.

Holds up: nine waves at the right times (the later times in the gate include the 10 s blast and the pause), one breaker with wave 8, at most 40 alive, and 40 of 40 in the crowd.

My four ENV-1 notes: three are in `ENV-1.md`, and the base raid is step 3b in the plan. All four are closed.
