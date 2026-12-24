# Check: LD-CLIFF-TEST-1, one test stretch near the crash

**PASS WITH NOTES.** The plan is sound for the old hand pieces. Do not build from this ground file, because Art has replaced those pieces.

Checked at `f7179b17c`: the README, the four pictures, `ground.bin`, `pieces.csv`. I ran the scripts again: same ground and same 122 pieces, byte for byte in the ground. I ran no Unity.

1. **The ground file no longer fits the pieces on main.** ART-CLIFF-1f (`4d86a48c5`) put new `Cliff_Hand_A3` and `B3` in the same folder. Their notch floor is 4 m down. The dips in `ground.bin` are 2 m down. So the ground would stand about 2 m above the notch floor and fill half the gap.
2. **The README's plan for the bigger notch differs from Art's rules.** Line 94 says 4.5 m wide at the bottom and full height 16 m behind the edge. Art says about 4.8 m, and about 19 m (ART-CLIFF-1f, lines 45 and 47). Art's middle is 0.2 m left for both ways. The README has 0.5 m left for A and 0.8 m right for B (lines 54 and 55).
3. **One ledge piece stands right beside the step piece.** In row 2 of the East wall, column 9 is `Cliff_Steep_Ledge_4` and column 10 is `Cliff_Step_Gully_Up2`. Art's rule is "No ledge piece beside a step" (ART-CLIFF-6, line 30), because that pair was never tested.
4. **The fog shares in line 14 use a rule that is not on main.** The day fog gets thinner with height only on Coder 3's branch. The README does not say so.
5. **The turn is not settled.** The README says front to +Z, Art's page says -Z. The README says so and gives a test with one piece.

Holds up:
- All file names exist. The pieces' foot is level, within 10 cm in the cone room.
- 2.78 hectares, 207,400 m³ up and 4,400 m³ down. The gate is 92 m long at 15.6°.
- Walking: from A 2.6 minutes by the gate, 4.3 round the end. From B 2.9 both ways. With gate and ends shut, no way up.
- Through the fog: 11 to 12% half way up, 20 to 21% at the top.

For the Lead:
- Building waits for the director's yes on the cliff lines card. The README says so.
- The coder needs the new ground file first.

Not proved: nothing was tried in Unity. Climbing on this ground was not tested.
