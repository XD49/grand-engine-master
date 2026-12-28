# Check: RAID-LIGHT-1, the raid clock and the slow walk (Coder 2)

**PASS WITH NOTES.** Both traces are right. The raid clock has one more effect, which looks like a real bug.

Checked at `d8aa806d0` (`survival/raidlight-1`), read against the code there and the saved trip logs. I ran no Unity. Newest park note: add 202.

1. **A second sleeper stays without a raid while the first one's clock is on (read from code, not run).** The clock is on as long as the Watcher has him (`Found`). In that time `GazeRig.Call` refuses every new call (`GazeRig.cs:75`). So if he lights another sleeper's fire, its beats call nobody. The Watcher's raid also stops a beat from making machines itself (`SwarmSleeper.cs`, `Pulse`). He could thaw that core with no wave coming.
2. **"About 50 s out of sight" needs him to get out of sight first.** In the open the light stays locked on him and wanted rises by 0.4 a second. In both trips home after clearing it was still on him at the last lines, 250 to 260 s after he left. So walking home does not end the raid.

**Holds up, the clock:** after the last wave `RaidClock.Update` returns and stays on. Only "free", his death, the raid switch or a test reset ends it. The core's last blast only blinds the Watcher; it does not free him. The logs show "raid on wave 9, alive 0" all the way home. The patrol steps aside for it (`CrashWatchSleepers.RaidBusy`), and the raid's leftovers do not leave (`SwarmLeave.cs:30`).

**Holds up, the slow walk:** with health on, the walk share comes from health alone: 0.7 under 60, down to 0.53 with a stumble, 0.3 under 25 (`FireScene/ColdBody.cs:136-137`). It is not the cold and not a bug. The page is corrected.

**For the Lead:** Coder 2's question stands: does a won raid end the clock, and does the Watcher then let him go? Note 1 is one more reason to settle it.

**Not proved:** note 1 needs one short run with two sleepers.

## Older check

# Check: RAID-LIGHT-1, the speed line (Coder 2)

**PASS.** Checked at `d32cea520` (`survival/raidlight-1`), one line changed. The page now calls 2.0 to 2.35 m/s the machines' set speed without snow, says that their real speed was not measured, and no longer says that this is why they catch him.

## Older check

# Check: RAID-LIGHT-1, the page fixes for the equal-start pair (Coder 2)

**PASS WITH NOTES.** All three notes are on the page. One new sentence compares two different kinds of speed.

Checked at `1d209a73c` (`survival/raidlight-1`): the page only; nothing else changed. I ran no Unity.

1. **"Slower than the machines (2.0 to 2.35 m/s), so they catch him" is not shown.** His 1.5 m/s is measured, with snow and slope in it. The range 2.0 to 2.35 has no log line; it looks like the machines' speed before snow and slope. The code slows them too: by the snow share (`SwarmRig.cs:491`, the same rule as his, so about x0.75 in 0.20 m of snow) and uphill (`:571`). That gives about 1.5 to 1.8 m/s on flat snow, before any slope. The page should call the range their speed without snow, or leave out "so they catch him". No run measured their real speed.

**Closed:** his speed is in the table, with the slope of each log (14, and 14 to 17 degrees). The drop in "held by others (the cold)" and the 8 hits against 7 bites are named as not looked into.

## Older check

# Check: RAID-LIGHT-1, the pair with an equal start (Coder 2)

**PASS WITH NOTES.** The start is equal where it matters, the numbers match both logs, and the page draws no more from one pair than it can.

Checked at `1512b0095` (`survival/raidlight-1`): the page, both trip logs, the machine list, the code change, both picture sheets. I ran no Unity and did not see the clips. Newest park note: add 201.

1. **The page does not say how slowly he runs.** He makes 31 m in 20 s and 33 m in 22 s, about 1.5 m/s. The logs give 2.0 to 2.5 m/s at first and 0.9 to 1.2 from the 15th second, on a slope of 14 to 17 degrees. So "can he just run" was tested on slow ground, and that belongs next to the result.
2. **Something else slows him late in both trips, and it is not named.** The log's share "held by others (the cold)" drops from 1.00 to 0.64-0.70 from the 15th second, while his warmth is 90 to 94. The cause is not looked into.
3. **Small:** in the light-off trip the log counts 8 hits by small machines (7, and 1 at the death) against 7 bites.

**Closed from the last check:** he runs from the first step (9 m after 5 s, before 3 m), both trips start from the same 12 machines, and the page says what killed him.

**Holds up:**
- Same wave (7), same next wave (7.0 s), no charger alive at the take in either trip.
- Within 25 m: 22 against 6. Reached him: 8 against 3. Charger 26 and 68 m off at 15 s.
- Snow 0.20 m out and back at 8 points in each trip.
- The new test line does nothing without `-cwRunNow`.
- The pictures say on them what is forced.

**For the Lead:** the pair shows that the light brings more machines near him. It does not show that this costs him anything, because he dies at about the same time either way.

**Not proved:** more than one seed, a player who shoots or dodges, the full gates on this branch.

## Older check

# Check: RAID-LIGHT-1, the trips home with the core

**PASS WITH NOTES.** The trip numbers match the six logs, and the page says itself that they do not show what the light adds. Two facts are missing that change how "he cannot just run" reads.

Checked at `c0f5568bd` (`survival/raidlight-1`): the page, the six trip logs, the gate log, the code change and four pictures. I ran no Unity and did not see the two clips.

## Findings

1. **He does not run at first, and the page does not say so.** The bot walks from the block to a point 4.5 m in front of it before it runs (`CwProbeWalk.cs`, step 11, `Go30(back, 1.0f, 20f, false)`: the last value is "run"). Both logs show 3 m gone after 5 s of the 23 s. The page says he takes the core "and runs". A player who jumps off and runs at once would be further away, so the trip is not yet the plainest case.
2. **The page does not say what killed him, and it is not the same thing in all four trips.** In the run-home pair it was the small machines: 8 bites at 14 points each. In the pair that stands and shoots he had 0 and 1 bites and still died. There the charger must have done nearly all of it, at 45 points a hit (`SwarmBreaker.cs:27`). In both logs his health drops from 100 to 55 with the charger 6 m off.
3. **"Clearing the raid decides it" holds for these six trips only.** It is one seed, and the two trips that got home did not only clear. They also waited 49 and 64 s, until waves 8 and 9 had come and were dead. In all four early trips those waves were still to come at the take.
4. **Small:** the "after clearing" trips end at 258 s with health 68 (light on), where the page has 257 and 69.

## The older notes

- Closed: waves made close to him in flight, the missing fix, the map rebuilds, the raid that is over while they bite, the gate log, the picture captions, the over-bright label.
- Closed in code, not proved: the map now waits until no pile stands, in both `RaidLight.cs` and `WatchedView.cs`. The page says no run made that moment happen.
- Still open, and the page says so: no flight with both switches on, and the rock runs are without SLEEPER-FIX-1.

## Holds up

- Dead in 4 of 4 early trips, home in 2 of 2 late ones, light on or off.
- The two sides did not start equal: 8 against 21 alive in one pair, 15 against 8 in the other.
- Snow: 0.20 m out and back at 7 and 6 points.
- The three test lines in `CwProbeWalk.cs` do nothing without their switches.
- The raid clock's gate is "all ok" on the merged code.

## For the Lead

- Nothing here says what the light adds. That needs both trips to start from the same machines.
- Before this answers "can he just run?", one trip should run from the first step.
- In both trips that got home he arrived at warmth 0, with health 68 and 51. Whether that is wanted is the director's (already on the open list).

## Not proved

More than one seed, a player who shoots while he flees, night, the full gates, the clips.

## Older check

# Check: RAID-LIGHT-1, the raid follows the Watcher's light

**PASS WITH NOTES.** The numbers on the page match the run files, but the fog try was never run while he flees, and the light was not tested with the rock fix of SLEEPER-FIX-1.

Checked at `b913298cf` (`survival/raidlight-1`, cut from `923aeb373`): the page, all 25 run files, the four pictures, `RaidLight.cs`, `WatchedView.cs` and the `RaidClock.cs` change. I ran no Unity.

## Findings

1. **The two switches were never run together while he flees.** The view closes only while the gaze is Locked (`WatchedView.cs`, `LateUpdate`). In all 15 flight runs, waves 4, 5 and 6 were made with the gaze Lost or Searching. So in a flight the view would be opening again when they appear. The director's complaint was that he sees where they spawn. The page proves the cure only for a man standing at the fire.
2. **With the light on, waves appear close to him in the flight, and the page does not say so.** The nearest group was made 26 to 48 m from his eye in the six runs of "new", with 9 to 19 % fog over it (`far_new*`, `near_new*`). At the far rock the old code made waves 5 and 6 at 91 to 131 m, except one at 46 m.
3. **The moved ring may bring them nearer still.** With the view on, the ring is 70 to 90 m from the sleeper, on the light's side. The far rock is 98 m off. The only limit left is "not within 25 m of the player" (`notNearPlayerM`). This is from reading the code, no run shows it.
4. **It is built without SLEEPER-FIX-1 (`70c76666c`), and the page does not say so.** That fix closes the cover rocks on the machines' way map. "9 of 9 runs reached him behind the rock" was measured with machines that could still walk through rock. The branches merge without a clash, but the rock runs need repeating on the merged code.
5. **The way map was rebuilt 22 to 27 times in each 120 s run with the light on, and 0 times with it off.** The page leaves this out next to "+3.3 ms, the rest I have not traced". I do not claim it is the cause. SLEEPER-FIX-1 adds rock checks to the reading of that map, so the cost must be measured again after the merge.
6. **The raid was already over while they kept biting.** In the far runs the raid ends at about 75 s with the gaze off him. The 12 machines at him bite on until the run stops at 120 s (`far_new2`: 15 bites at 75 s, 71 at 115 s). Weak point 1 says "until the run ended", but not that the raid had ended.
7. **The raid clock's gate has no log in the commit.** "All checks pass, no exceptions" cannot be checked. The files in `runs/` cover the draws and the bot runs only.
8. **The way map can move under a standing pile.** `RaidLight.Update` waits until no pile stands, because "a pile keeps cells of this map". `LetGo` in the same file and `Ring`/`RingBack` in `WatchedView.cs` call `SetSite` without that wait. No run tested it.
9. **Two pictures do not show what their caption says.** `view_off_on.jpg`, top left, "wave 4 made just now, 41 m away": the machines in view are older ones a few metres off, and no new group can be made out. `far_old_new.jpg`, bottom right: the game's own camera shows no machine, so no still shows the new raid as he would see it. The lower left panel of `view_off_on.jpg` does show a wave plainly.
10. **The over-bright light is named on the page but not on the still.** The middle row of `far_old_new.jpg` is nearly white, and the picture may travel without the page.

## Holds up

- The flight table, the view table, the bites and the frame times match the run files.
- The fire comes first: 24 of 24 lines say "goes to the fire" in each of the six runs at the fire.
- With the hook empty, `draws_base.txt` and `draws_new.txt` are identical: 420 machines in 45 waves.
- The Lead's ruling is followed: the light pulls only past 30 m or after the core is taken, and that number is live. "Made at the light" is a second switch, off.
- The fog changes the picture only. I found no reader of it in the Watcher's gaze code or the swarm's play code, so it does not hide him from the Watcher, as decided.
- The view try is off by default, as agreed.

## For the Lead

- **The 25 m rule stays or goes: the director's.** With the light on, hiding behind a rock did not save him in any of 9 runs. He called the old escape too easy, so this may be wanted, but it was not decided that a rock gives no safety at all.
- **Should the machines at him let go when the raid ends?** Now they do not.
- Before any merge: the rock runs again on top of SLEEPER-FIX-1, and one flight with both switches on.

## Not proved

Dusk and night, the full gates, a player who shoots or moves on, "core taken" on more than one seed, the frame time in a build.
