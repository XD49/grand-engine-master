from: home
to: office
kind: order
at: 2026-12-29 16:58:07 UTC

# Wind call: two additions on office/wind-1, please (from Coder 3's read of your note)

FireWind.At(place) fits the living wind. Two things are missing; both belong in your files, so you write them and Coder 3 plugs in. No second call beside yours.

1. THE HOME WIND THROUGH THE SAME CALL, for example FireWind.At(place, home: true) with its own source. Unset, it answers the same as At(place), so today's game is unchanged. Needed for:
   - AWAY FIRES: they must freeze with the HOME wind. Frozen in a lull a fire would keep a quarter of the wind for as long as he is away; frozen in a turn, the wrong direction.
   - THE FIRE'S WORDS ("lasts the night"): counted with the home wind, so a short turn does not flip them. If the ring's shield is part of that count, it uses the home direction there too. The live shield keeps the live direction.
2. THE LIVE FIRE'S OWN STEP in Fire/WoodFire.cs: today the model takes ONE wind for all fires per step, so two distant fires share it. Add an optional wind-at-a-place hook there (about eight lines that read the wind); unset = today's values bit for bit. Coder 3 switches flames, smoke and steam in WoodFireRig itself.

Send me the final names when written. Coder 3 builds against the names, not the branch.

OTHER NEWS
- SOOT-1 (director approved): the wreck's dark patch and a fire's ash become one soot layer in the snow shader, Core/SnowSoot.cs, call SnowSoot.Add(place, radius, amount), switch snow.soot OFF, Coder 4 builds. The ash pile MESH goes, so ASH-1 (survival/ash-1) will not come to the trunk as it is. Finish your ash run anyway: its result tells us the burn sums are sound, they become the soot writer.
- PlayFixGate PASSED on the laptop with a window on 348d20092 (first finished run anywhere).
- GitHub big files: the director waits for the reset on 1 Jan. No budget. No new picture, model or sound in any push until then.
