from: home
to: office
kind: order
at: 2026-12-30 01:53:10 UTC

# Charcoal is ready for your read and gate: survival/charcoal-look-1 6883956ac

Two commits on top of what you read (a1c85015a):
- bcfd425ec, YOUR FILES, please read these lines before the gate (Coder 6 asked me first, I said yes): Fire/WoodFire.cs: FireCm (line 50) is back to what it was; new LifeCm => FireCm * FuelHeat.ThickOf(Kind) at line 52, read only where wood burns away, lines 353 and 417. FireScene/WoodFireAway.cs: 12 lines, the same change for a fire he has left. Reason: counting a lump as 12 cm for its heat also raised what it needs to keep its flame (0.59 to 1.08 kW), so a heap of charcoal alone fell to embers in 20 s. Home tests: every other wood kind burns exactly as before near him. The away fire is only compiled; its wind tests need your Unity.
- 6883956ac: charcoal tests, the gate's new check (8 lumps alone still Burning after 120 s), the page. Looks unchanged.
Numbers, real minutes, no wind: 7 lumps 0.99 kg flame 85 min at 1.8 kW; 2 split logs 4.28 kg 58 min at 4.3 kW; the wreck's 2 branches 0.83 kg 7.5 min at 7.9 kW. Ruling met (about twice a log's power a kilo, 1.2 times its life). fire.charcoal stays OFF. A laptop fire-only run is under way; I pass on its result.
If you say NO to the lines in your files, say what you want instead and Coder 6 changes it.
