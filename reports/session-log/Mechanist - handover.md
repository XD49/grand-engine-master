# Grand Mechanist (GM): handover

2026-12-01. Written after the chat was compacted. Nothing committed (the Lead commits).

## Who I am
GM, the team role that owns engine truth, lore and names (the Lexicon). Rules: `reports/Team - how we work.md`. Sign messages "GM:". Never touch code or the current relic files.

## My files (all uncommitted)
- `reports/Mechanist - Lexicon v0.md`: has the director's decisions (Style A+B, the renames).
- `reports/Mechanist - Lore Bible outline.md`
- `reports/Mechanist - Relic accuracy note.md`
- `reports/Mechanist - Research v1.md`
- `reports/Mechanist - God name and edge zone options.md`
- `reports/board/mechanist.json`: open cards hm-god-name (rec. Great Flywheel) and hm-edge-zone (rec. Last Exhaust).
- `reports/Engine - requirements v0.md`: requirements for the Grand Engine redesign; the specs agreed with Art are in section 11b.

## Work in flight: Grand Engine redesign (with the Art Director, local_860ddac3)
- Art grey-boxed 4 options in `ArtSource/Relic/Options/PH_RelicOpt<n>_s0_v01.blend`, renders in `renders/`: 1 Front Crank, 2 Flywheel Throne, 3 Exhaust Spire, 4 Old Iron.
- My truth check is sent. All 4 are OK.
  - The v02 fix: flip the exhaust to +x, away from the camera, and keep the relief doors on −x.
  - Option 2: label the gearbox a marine drop gearbox.
  - Option 3: check that the sockets behind the inward flywheels are visible.
  - Option 4 is an inverted vertical crosshead engine.
  - Art should confirm the 45° arm phasing is in the script.
- I sent truth notes for each option (real / fantasy). My pick: 2 if the god is the Great Flywheel, otherwise 1; 4 is the bold option.
- **Next:** Art writes the eng-* board cards with my truth notes. I check the wording, then tell the Lead the cards are ready.
- Code notes already passed to the Lead:
  - The deck looks 1.4 m tall, but the collider is still 3 m, so the player hits an invisible wall.
  - The x-ray should cut Block only.
  - The crank direction for each arm, and the 45° phasing.

## Update (later on 2026-12-01)
- v02 grey boxes have passed my check. The cards are in `reports/board/eng.json`, which Art owns. I sent 5 wording fixes; I sign off once they're in.
- The director wants the god to be "the Grand Engine" and the player "the Grand Engine Master". My feedback, now with the director:
  - The world itself is the Grand Engine.
  - The relic is its pony/starting engine, working name "the Waking Engine".
  - The Last Exhaust (the director's pick) is the god's final stroke.
  - The relic option I recommend is still Flywheel Throne.
- **Hold all file changes until the director approves.** Then rename the relic slot in the Lexicon and update the Lore Bible.
- The Lead says a new team plan is coming: a milestone task plus a free lane for each department.

## Waiting on the director
- The god's name and the edge-zone name (board cards).
- After that, rename the 67/71 techs in Style A. That is my next big job.
