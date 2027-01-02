# Play note: joint-17 with everything new switched on, 2 January 2027

Branch `office/joint-17-play`: joint-17 (c342aa704) plus two mends for what you found in joint-16. This folder holds `my-switches.csv` (109 rows, 87 ON).

## Turn it on
1. The project must stand on `office/joint-17-play`.
2. In the `GrandEngine` folder (the one that holds `Assets`), rename any `my-switches.csv` that is there. Copy this folder's `my-switches.csv` in its place.
3. Start a NEW world (press **N**). `land.start_low` moves the start, so an old save does not fit.

## What changed for you
- **You wake somewhere else.** On seed 1 you wake low in the forest by the lake or river. The start point is at (-422, -500), 2 m over the low ground. The old start was at (49, -1108), 70 m higher: the new one is 769 m away. The wreck lies about 95 m from the start point, and the wind comes from the north-west.
- **At the start you have only 3 matches, on the bar.** The rifle lies in the hull about 4 m from you: F puts the rifle and its 3 magazines into the PACK, not into your hands. Magazines that find no room in the pack are laid before you. Press E and right-click the rifle in the pack to hold it. There is no head light at the start; it is made at the bench.
- **What you pick up or make fills the bar first, then the pack** (`pack.pickups_to_pack` 0, your wish of 2 January). This counts for sticks, stones, tools, the heater and the head light: a thing joins a stack of its kind, else takes the first free bar place, else the first free pack place. With bar and pack both full it stays where it lies.
- **Weapons and magazines go in the pack only** (your decision of 3 January). A weapon or a magazine dragged onto the bar stays in the pack, and you read "weapons and magazines stay in the pack". An old save that had them on the bar puts them into the pack when it loads; if the pack is full, they are laid before you. R loads from the magazines in the pack.
- **What you wear is put on by hand** (`gear.worn_by_hand`): press E and right-click or shift-click the heater or the head light on the bar, or the rifle in the pack, to put it on. The same click on its worn place takes it off, into the pack. Warm clothes and snowshoes go to the pack first.
- **A head light made at the bench is EMPTY:** U does nothing until you have a power cell.
- **Logs for a column (mended).** A column takes 1 log. It now counts any log lying within 5 m of you: a split log first, then a round, then a whole trunk. A log still in your hand or on the rope does not count. The sledge's load does not count yet.
- **A floor on a column (mended).** Aim at the column's side with the floor in hand: the floor goes on its top. Home's walk with a real mouse proved it 9 of 9 (1 m and 2 m columns, and a second floor beside the first).
- **There is no beam yet.** Columns, walls and floors are there; the beam is not built.
- **Burnt trees near the wreck can't be cut.** This is as built: the trees on the burnt ground round the wreck, the fires and the lane are charred snags, and the lane's broken stubs are drawn only. Lying charred trunks and tall snags can be cut. Short charred stumps become real stumps with `tree.harm` and `tree.stump` (both ON).

## What stays OFF, and why
- **The 20 "bench proposal" looks** (`look.day_overcast`, `look.forest_airmist`, `airsky`, `airsnow`, `grade`, `hoar`, `lowfog`, `ridges`, `shade`, `skylight`, `snowcap`, `sparkle`, `sway`, `tonesteps`, `veil`, `wood`, `look.moon_path`, `look.sun_path`, `look.twilight`, `look.snow_blown`): SWITCHES.md keeps every look you did not accept OFF, and `snow_blown` is "not for the game in joint-17".
- **The Searcher** (`watch.searcher`, `watch.searcher_hears`): OFF. With the whole set it finds you at a sleeper at night and the raid runs on and on (8, then 30, then 40 machines chasing). A running raid holds every patrol back, so the new patrols (`patrol.by_player`, `enemy.start_has_way`) never came in those checks. Also: its body and numbers are stand-ins; while it is ON the Watcher is not on the summit; and its known red stands (running straight away for 40 s does not always shake it; 2 of 4 in its own check). To try it anyway, write both rows as 1.

## Known faults
- **The white disc of the head light (mended).** Home found the cause: the strap round his head had no usable normals (48 of 48 were zero), and the bloom spread its broken pixels into a white disc whenever the lamp was worn, on or off. U did not remove it. The strap now has outward normals.
- **After a load**, one cell with a felled trunk 59 m from you was closed on the machines' map where it should be open (seed 1). Cause not proven; likely `crash.trunks_block`.
- **The patrols follow you as you walk.** Patrols drawn by you go to where you were. If you keep walking, they may never reach you: nearest 49 m on seed 1, 64 m on seed 7, over a 10-minute walk. At the wreck they do come: on seed 1 the first patrol came 64 s after you woke and reached you.
- **The save lists** the worn heater, head light and rifle by name only. The load check passed.

## Not proven
- **Mouse clicks.** The checks run in batch: clicks, the wheel and the window are driven by the checks' own calls, not by a real mouse. Home then walked it with a real mouse (2 January): the floor on a column, logs, clicks in the pack, wearing the rifle and head light, save and load all worked.
- **The axe on a machine.** The check could not strike even wood with the whole set on.
- **The head light's beam with the set.** The office check could not make the lamp at the bench with the whole set, so the beam itself was not judged.
- **The Searcher's hearing.** Its check stopped at "rifle not in his hands".
- **Seed 7.** The check's own player died in the first fight (180 shots, 4 hits). That is the check's bot; balance was not judged.

## Heavy on a weak laptop
- The checks run in batch with a fixed frame clock, so they give **no real frame times**. On your laptop, watch the Unity Stats box at the fire and in a fight.
- Memory: Unity's batch runs peaked at 1.1 to 1.9 GB. The editor with its windows takes more.
- `enemy.patrol_map_stays` now reads the machines' map a little each frame (about 14 s) instead of in one stop of 0.1 to 0.25 s. The change between maps took 0.6 to 3.7 ms.
- The accepted looks draw the ground and bark with their own shaders, about +0.3 ms. The air looks (`forest_airglow`, `forest_airshafts`) need the depth texture.

## What the office ran (2 January)
Seeds 1 and 7 with the whole set: the start, the first hour (pack, bench, matches, window, bar, wheel, foundation, put-down), save and load, the hull, the first patrol, a tree felled, the patrol places and a walk. Then the Searcher looks, then the mends (column aim, start, bench, put-down). No game exception in any run, and no refused row.
With the set OFF, seed 1 is byte-equal to the trunk (67923c3d4).
Reds that only expect the old way (the rifle or lamp not worn, a rock or steep ground at a check's spot) are check reds, not game faults.
