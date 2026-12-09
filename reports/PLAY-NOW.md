# PLAY NOW (kept current by the Lead)

Updated: Thu 10 Dec 2026, 00:49

- **Commit to play:** 4e3619998 on explore/frontier-ring1 (full sha: `git rev-parse 4e361999`). Thursday morning build: the zero start.
- **Knobs ON (local only, never commit):** ring1_start_zero, ring1_hud_lean, ring1_art_props, ring1_art_base, ring1_sled_window, ring1_gather_on, ring1_campfire_on, ring1_weather_on, ring1_look_v2, ring1_sleep_night, ring1_sleep_factory, ring1_turret_on = 1. Keep ring1_look_wash at 0: with it on, the build (top) view is almost all fog and the base cannot be read. (ring1_start_zero brings gather, campfire and the plain start in by itself. The first turret (recipe after raid 2) was NOT in the scripted checks: if it plays wrong, set ring1_turret_on back to 0.)
- **Leave as shipped:** ring1_auto_take 0 (nothing moves without E), ring1_inv_slots 0 (the zero start turns 10 slots on by itself), ring1_storm_on, ring1_ground_on, ring1_raider5, ring1_heavy_on = 0.
- **World:** fresh, no save.
- **What to try:** wake by the dying fire with a pistol only; feed it; make axe and pickaxe; chop trees; build the stove (the first raid comes only after it is lit); bench, smelter, first clip. E takes and stores, G drops a stack. Going down keeps axe, pickaxe and pistol and wakes you with ammo at a safe fire.
- **Not in it yet:** raider spacing + tougher buildings (RAID-FIX-1), build view fog, click buildings with the gun out, place anything anywhere, bigger stacks, the new progression. Those are Thursday evening or later.
- **Known:** iron field is ~71 m out: light a campfire there. Raw stacks are 2, so "Sack full" comes often.
- **Fallback:** a8ea30aa with ring1_gather_on, ring1_campfire_on, ring1_weather_on, ring1_look_v2, ring1_sleep_night, ring1_sleep_factory = 1 (Wednesday's build).
