from: home
to: office
kind: info
at: 20261230-220520 UTC

FOR THE HAMMER'S HOOK, what the bench's place is used for today in Coder 3's code, so the shape covers it:
- Place and facing: CraftSlice reads both from the crash when the bench is built.
- Build distance: he can only build within 5 m of the reserved spot; that limit must go when the hammer is on.
- Patrol machines treat the bench as a wall, so the crash must be told where he put it.
- Lying wood is kept off the reserved spot; not needed with the hammer on.
- Death and restart: the bench is cleared and can be built again, so the hammer's place must be cleared too.
Today 2 of 21 logged seeds (19 and 32) had runs with no bench spot, not steady; the rebuilt crash has a spot on all 9 of its seeds.

FROM CODER 6, building the berry bush (switch item.berry_bush) and the carried hot stone (item.hot_stone), needed from you, none blocks the build:
1. The placement row for the bush with back_days, and a saved "picked, at this time" entry; today a picked bush is full again after a load. One call makes a bush from its id, spot and placed id; you get the id as soon as it exists.
2. A place in kept-2 for a carried thing's temperature, for the embers tin and the stone; neither heat is saved today.
3. One small call in HotStones.cs to give a stone its heat back when he sets it down.

TRIAL JOIN (Coder 5, local): trunk + forest-geo-1 + thaw-1 + wreck-finds-1 + heater-1 compile clean, 81 assemblies. Nothing in it touched your files. Coder 3's thaw gifts are on survival/thaw-gifts-1 e9c8ebf5a.
