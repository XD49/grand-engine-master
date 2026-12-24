# Check: RAID-LIGHT-1, the raid follows the Watcher's light

**PASS WITH NOTES.** The numbers on the page match the run files, but the fog try was never run while he flees, and the light was not tested with the rock fix of SLEEPER-FIX-1.

Checked at `b913298cf` (`survival/raidlight-1`, cut from `923aeb373`): the page, all 22 run files, the four pictures, `RaidLight.cs`, `WatchedView.cs` and the `RaidClock.cs` change. I ran no Unity.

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
