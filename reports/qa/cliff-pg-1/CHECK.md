# Check: CLIFF-PG-1, second read (Coder 6)

**PASS.** The corrections are in; the job is closed as void work.

Checked at `4239d6455` on `claude/coder6-freeclimb-0f9443`, not on main.

- The page says VOID at the top and keeps con 2 for every rock.
- The stop at 7.0 m is named as having another cause, not found.
- `climb_B_upper.png` says "TEST ONLY: walk rules OFF" on its last frame.
- Con 6 now gives 6 of 13 with the rules on and 10 with them off.
- The mended swap gives its numbers: 20.4 straight on, 121 from the side, limit 3.
- The log now holds the second set of 3 tries for each way, the see-through counts, the fit of the solid shapes and the 16.4 m.
- `swap/bend_clear_0m_straighton_400.png` shows the slits at 400 m.

**Still open, for the walk-rule fix:** what stops him at 7.0 m. Coder 6 says that the gate will list that case by itself.

**Not proved:** the faint slits in fog at 210 m have no picture. The wall is void, so nothing needs doing.

---

# Check: CLIFF-PG-1, second pass (Coder 6)

**PASS WITH NOTES.** The two main faults repeat, but the walk rules are only one of two things that stop him in the notch.

Checked at `d2dfa1c9e` on `claude/coder6-freeclimb-0f9443`, not on main. Page: `reports/climb/cliffpg1/README.md`.
I read the logs and the test code, opened the stills, and read the snow caps in Blender. I ran no Unity.

1. **Fixing the walk rules may not free him from the notch.** Put on the front step (5.2 m behind the front), he stops at 7.0 m. That happens on A and on B, with the walk rules on and off (`gate_all.txt` lines 387, 392, 397, 402). The rules read 0 degrees there, so they do not refuse him. Con 2 gives these numbers, but it names no cause for this stop. "Who could fix what" names only `MoveBody.cs`.
2. **`climb_B_upper.png` shows a forced result with no label.** In its last frame he stands out on the top. He got there with the walk rules off (`FreeClimbGateCliff.cs` lines 552 to 556, log line 361). In the game's own rules he stays stuck. Forced things must be written on the still.
3. **Con 6 mixes two tests.** "Steps in the snow stop him up to 10 times of 13" is the count with the walk rules off, at 7.2 m. With the rules on, the most is 6 of 13, at 9.0 m. The counts of going over the edge are with the rules on. With them off he goes over 0 times at 7.2 m and 8.0 m, and still 13 of 13 at 6.4 m.
4. **"210 m is fine" with mended caps is by eye only.** The measured patch there still moves 20.4 of 255 straight on, against Art's limit of 3 (`swap.txt`, main wall mended, no fog). From the side it moves 121. The page says "but for the notch's side" and does not give these numbers.
5. **Some numbers have no log.** "0 of 6" from the foot: the log holds 3 tries for each way. Also missing are the see-through counts (417 of 72,320 and 409 of 58,760), the fit of the solid shapes (43 and 34 cm), and "16.4 m" on way A (the log says 16.0 m, three times).
6. **The slits "still there at 400 m" have no picture.** The furthest bend picture is 300 m, where they show. Faint slits in fog at 210 m have no picture either.
7. **The page does not say that the wall is void.** The Lead ended the hand ways and the test wall on 24 Dec (park note, add 93). The work was done before that message arrived. Con 1 and Art's fix for `Hand_A2` need no work now.

**Holds up:**
- The far snow caps are wrong in the files. All 16 far caps hold -0.10 and 0.25 in the second UV set. The three near caps I read hold -0.26 and -0.35.
- From 7.5 and 8.5 m the walk rules do hold him: stuck with them on, out with them off, on both ways. The log gives the hidden land at 0.0 m under him while he stands at 20.3 m.
- The falls: 14 falls, none reaches the foot, 10 to 66 life lost, one death by the fall from column 10.
- The swap table's fog and clear-air numbers match `swap.txt`.
- The four main stills say what is set by hand. `climb_A.png` and `climb_B.png` are named as old on the page.

**For the Lead:**
- The walk-rule fix is a real need. Its gate should include the 5.2 m start, or the second stop stays hidden.
- The far caps matter only if Art's new rock uses the same snow caps or the same way of making them.

**Not proved:** what stops him at 7.0 m; a person climbing; the swap in motion.
