# Check: ART-DAUGHTER-RULES, how a daughter is laid out, second pass

**PASS.** All four notes are mended.

Checked at `9583f1122`, park read to add 317. I ran `check_routes.py` and my own walk test on the Blender file, and looked at the remade pictures on contact sheets. I ran no Unity.

- Check 6 now counts slag, stacks and a way 1 m wide. The script tests 0.98 m, a hair less for rounding, and its own text says so.
- The number of floor squares to a pier is 20.
- "Throw the layout away" is now for a generator only, and the page says both daughters were patched by hand.
- The page says what the script does not test: the free heights. Checks 2 and 4 were done by eye.

**Not proved:** that a generator could follow the rules. Nobody has tried.

---

## Older check

### Check: ART-DAUGHTER-RULES, how a daughter is laid out

**PASS WITH NOTES.** The rules match the two layouts, but for one number and one rule that the first daughter breaks.

Checked at `bd224dcfa`, park read to add 317. I compared the page with `scene.py` and with my own measurements of both files.

1. **"Both daughters pass now" is too strong.** Rule 7.4 says no way is narrower than 1 m. In the first daughter the slag heaps leave less than 0.9 m on both sides of the ramp. No check in section 9 tests for width or names slag.
2. **Section 5: "16" floor squares to one pier is wrong.** The second joining hall has 20 floor squares and one pier. 18 of the squares have a roof. The other two numbers, 9 and 12.5, are right.
3. **The test script is not on main.** Section 9 rests on it. The page says honestly which checks it ran and which were done by eye.
4. **"Throw the layout away, do not patch it" is not what was done.** The first daughter was patched in three places. If the rule is meant only for a generator, the page should say so.

**Holds up:** the hall sizes, the distances from tap to turn and to mould, the pieces that join the heart, and the rule for ramps match the layouts. No rule makes the land serve a hand-made plan.

**Not proved:** that a generator could follow it. Nobody has tried, and the page says that the rules come from two layouts by one hand.
