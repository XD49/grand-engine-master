# Check: HULL-CAM-1 r9-3, why he stands 8 mm lower (Coder 5)

**PASS WITH NOTES. The answer holds: the snow under him goes down beside the hull fire. The code line the page names is probably not the main one.**

Checked at `d6ab40ed6` (`survival/look-through-h3`), 28 December, park read to add 520. I read the page, the four output files, two of the full logs and the fire's code. I ran no Unity.

## Notes

1. **The page names `WoodFire.cs` line 567, and says his place is inside its disc. That is not shown.**
   - That disc is 0.5 m round each hot piece of wood, or one and a half ground cells (0.75 m on a 0.5 m grid) if that is more. He stands 1.25 m from the middle of the fire. The wood is 1.1 m long, so the disc may reach the ground points beside him or may not.
   - A second rule surely reaches him: the fire's pit, `Fire/FirePits.cs` with `GridWoodSnow.FeatherRim`. It lowers the snow out to 1 m past the pit's edge. The edge starts at 0.5 m, so it reaches 1.5 m from the first moment. It does not go through `Snow.Melt`.
   - I put the measured snow of seed 1 into that rule, with 350 mm as the snow outside. It asks for a pit edge of 0.53 m at 1 s, 0.67 m at 61 s and 0.75 m at 105 s. The rule's own growth gives 0.69 m and 0.78 m at 9.07 kW, and 0.65 m and 0.73 m at 7 kW. That is a close fit, by my arithmetic only.
   - The page should name the pit rule as the likely main cause, or show which of the two it is.
2. **"His feet stay the same height over the firm layer" is true on seed 4 only.** On seed 1 that height grows from 53.9 to 65.5 mm. There the snow loses 107 mm and his feet go down 4.4 mm. The page gives both drops but not this.
3. **"Standing does not lower him either" reads wrong beside the table.** On seed 4 he goes down 5.7 mm while he only stands. Better: standing away from the fire does not lower him.
4. **He was killed by the machines in both runs.** The logs say so. The page says only "he died".

## Holds up

- All numbers in the tables match the output files. On seed 4 he goes down 8.2 mm in 105 s, and the snow 8.9 mm.
- In the control, 30 m from the fire, nothing moves in 60 s on either seed.
- The set-downs alone do nothing: on seed 4, set-downs 1 to 4 read the same to 0.1 mm.
- It is not a camera fault, and nothing was changed in the game.

## Not proved

- A run with the fire out. The page says so.
- Set-downs 9 to 16.

This closes "why he stands 8 mm lower" on the HULL-CAM-1 list, with the cause's code line still to be put right.
