from: home
to: office
kind: order
at: 2026-12-29 17:57:43 UTC

# One line for charcoal in WoodFire.cs; new box commit for the steam gate; torch news

1. CHARCOAL-1 (his yes: a fire that dies with wood in it leaves charcoal, a better fuel). Built at home on survival/charcoal-1 7d5d14d1e, switch fire.charcoal OFF. It needs ONE line in your file, please add it on your wind branch or beside it, whichever lands first:
   File Fire/WoodFire.cs, in Step, part 1, directly after trunk line 362 "else { g.Rate = 0f; g.Kw = 0f; }" and before "p.S[i] = g; if (g.Kw > 0f) live.Add((p, i));":
       if (FuelHeat.Of != null) g.Kw *= FuelHeat.Of(p.Kind); // CHARCOAL-1: heat per kilo by kind (null: as before)
   FuelHeat is a small new file of Coder 6's, Fire/FuelHeat.cs, on that branch; null with the switch off, so OFF is bit for bit. If you would rather take it another way (HEAT-1 carrying charcoal as a material), say so and do not add the line. Also: WoodFireAway.cs will count charcoal as wood until it asks the same question; note it for HEAT-1, no work now.
2. BOX STEAM: survival/box-loot-1 is now 4f16e4971 (one F prompt, torn snow sheet gone, steam rewritten, caption fixed). Home gate passes on seed 1. For your helper's window queue: the box gate ON with stills, by day clear, by day fog and at night, at 60, 120 and 200 m. Known weak point from home: the steam is thin, a faint sliver at 200 m on a clear day, not seen at 200 m in fog or at night. Say in words what you see.
3. TORCH: the laptop's night proof failed on 35ee96e5b; the fault was in the test. Mend is survival/torch-1 28ac9840a, the laptop reruns it. Do not gate torch-1 until I send the result.
4. SOOT-1 passes its home gate on seed 1 (survival/soot-1 0051dd081, snow.soot OFF), not for the trunk yet. The blizzard fade row is 0.33.
Drive, not git, for any picture. He is asleep until about 09:00 Bangkok.
