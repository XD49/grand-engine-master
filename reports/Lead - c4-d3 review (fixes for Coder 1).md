# Lead - c4-d3 review (fixes for Coder 1)

Branch coder1/c4-d3 a10b0336. Read-only review, Sun 6 Dec 02:10. Nothing was compiled or run.
**Verdict: merge after fixes 1-3.** No merge conflicts with main or with coder2/knocker-v2.

## Fix before the merge
1. **Debt never clears in smelter mode** (EngineCore.cs:529-541, 593-594, 818). `owed` is cleared only in EndRun, which the continuous smelter never calls. Take back 30 iron and use it elsewhere: the next 30 iron from inserters get no Delivered credit and no beltItems count. Clear or cap the debt in smelter mode.
2. **Pack cap reads the local player** (Pack.cs:91 Room / SlotsUsed use Engineer.I; CmdItems.cs:77 applies the command for Who(c.player)). In co-op, player 2 is capped by the host's pack. Read the pack of the command's player.
3. **Sim/view break** (HudWindows.cs:373 MakeClick): the MAKE > FIGHT clip tile calls Fight.QueueClip() directly, no command. Add a command; QueueClip is in Fight.cs (Coder 2's file), so send the Lead the one-line need, or wrap it from your side.

## Fix soon (may follow the merge)
4. Legacy mode only (smelt_on=0): put ore while idle, take it back, ignite, ship: Delivered credit each run for ore never spent; `seen` is not undone, so Variety counts taken-back ores.
5. Tutorial (CmdItems.cs:39): take back belt-fed ore, then hand-feed: no hand_in fires until the debt is paid; a hand-feed step can look stuck.
6. Cap overshoot (CmdItems.cs:77): Fit counts only same-type items, so a mixed "any" take with one free slot can land 41 slots. No caller does this today.
7. Window puts skip the mouth rule and work mid-burn (HandAccepts(anyMouth)); the sim trusts Via.Window with no reach check. Say if this is intended.
8. run.sh `tests` mode always exits 0, even on failures: return non-zero on a failed test.

## Notes
- Filter removed: inserters now always feed all three raw ores, so the hopper can fill with an unwanted ore. Intended?
- Tests: one added (SmelterTests.TakeBack_NoFarm). Please add: coal, partial puts, pack cap, the command path.
- pack_cap and tray_tap_s are code defaults only (no knobs.csv rows).
- Not checked: save/load, HUD layout and drag code, the P1 MAKE / row-2 commits in depth.

After the fixes: tests + tutorial + bot 20, then the Lead sends it to QA and merges on PASS. The knockdown line (Engineer.cs) comes after knocker-v2 is merged.
