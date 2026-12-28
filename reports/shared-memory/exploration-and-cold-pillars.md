---
name: exploration-and-cold-pillars
description: 12-14 director: every mechanic should serve exploration and fighting the cold; stamina yes, no hunger-to-survive, health only by food/potion; climbing idea; discussion open
metadata:
  type: project
---

Director, Mon 14 Dec 2026, while walking Terrain1: "all the mechanic should be about exploration and fighting the cold."
- Stamina: he thinks we need it.
- Health: heals only by eating food or a potion.
- No eating food to survive (no hunger): it would not encourage exploration.
- He is starting to think about a climbing mechanic (from the terrain).

**Why:** hunger is a chore that pulls the player home; he wants needs that push outward.
**How to apply:** check every new mechanic against the two pillars (exploration, cold). Nothing here is locked; it is a discussion.

Lead's opinion given the same turn (mine, not approved): agree on no hunger; food as heal + timed boost with better food farther out (Valheim model); cold damage heals by warming at a fire, wounds only by food/medicine; cold lowers the stamina cap; slope drains stamina first, true climbing later as a gear gate; drop thirst too. See [[terrain-direction-12-14]], [[cold-hurts-and-back-gauge]], [[survival-progression-principles]], [[fire-easy-juggling-hard]].

## Later the same evening
- Director: "Yes I want stamina in."
- Director agrees food must not solve dying from cold; it should be shown differently. His idea: food regenerates only a certain amount over a period of time, while cold always depletes life fast.
- Lead's stamina rule proposal (sent for his yes, not approved yet): drains on slope, deep snow, load, running; cold lowers the cap; empty = slow walk, never a stop; try on the wedge terrain before Night1 moves over.

## Stamina plan APPROVED 12-14 night ("Agree start stamina plan")
- His correction: stamina empty = NORMAL walk (not a slow heavy walk), no running.
- His diagnosis of Night1: easy because he could work and run with no consequence, and running heats the body, so running had no drawback. "We might have to tune how this play because this will affect a lot."
- Life and warmth must show clearly, "just like what we have"; the read-out sits on the BACK of the character; the design there can change. (Settles the open "body bar place" question: the back.)
- Briefed: STAM-1 to Coder 4 (after step 1c, before 1b items 3-5); BACK-1 to Art (4 mockup options for life / warmth / stamina on the back). Lead looks first.

## Back read-out steer (12-14 night, after BACK-1 boards v01-v04)
- He did not pick the two-glasses option (Lead's E/F). Life and warmth must be two SEPARATE reads; both on the back are hard to tell apart. Life can go on the screen or elsewhere.
- To not be like Dead Space he prefers the CIRCLE version, designed clearer: maybe a dial that removes itself round the ring.
- Idea: a spinning DEVICE on the back that heats us, maybe the first unlock (not owned at the first stage). Asked the Lead to explore. Not decided.
- Lead's idea offered (mine, not approved): the device stores heat at a fire and spends it while exploring (a tether like Subnautica oxygen); upgrades = bigger ring = go farther.
- BACK-2 briefed to Art: warmth-only round heater device (4 designs), pre-unlock and broken states, life off the back (3 options).

## Director agreed 12-14 late: "I agree with everything you said about the heat bar and life bar"
- Back = warmth only, as a round heater device bolted to the pack (no floating hoop, no needle).
- Life = thin on-screen bar that fades out when full.
- Device as the first unlock; start with a broken glow-only one, repair gives the amount.
- Heat-store tether (charge at a fire, spend while exploring, bigger ring = farther): he agreed with the idea as said; I told him it changes the cold rules and needs its own talk with numbers before any build. Treat as direction, not a build order.

## Director's design 12-14 late night (after BACK-2 v02): heater pick + ice over the life bar
- Heater look: he likes 2 (rotor behind a round grille). Wants it COMBINED with the outer coil ring, each coil segment fading slowly for a finer read.
- First phase: just the body, no machine on the pack.
- Cold is told by the RED life bar: white ice creeps in over it; when the ice has swallowed the whole bar we start to be hurt and the iced bar shrinks. "Hurt by cold is a clear tell."
- The heater on the back is an EXTENSION of the body: when it runs out we start losing heat fast; in higher areas very fast, "like 30 seconds to live".
- So three layers: heater charge -> body warmth (ice creeping) -> life. Implies higher = colder (answers the open cold-with-height question his way).
- Lead's opinion given (mine): agree; rate should come from the place (height, wind, night), not from owning the device; needs warning before the 30 s; life lost to cold now costs food (I dropped my 'heals at the fire' position because two buffers come first); numbers sheet owed before any build.
- BACK-3 briefed to Art.

## Verdict on BACK-3 v01 (12-14 late night)
- Heater (rotor + fading 12-segment coil ring): "I like it already" = approved design. Lead's calls on top: 28 cm, dimmer rotor.
- Life bar: visual of A (frost, crystal edge) + size of C (fat bar) + B's rime on the outside edges; ice comes in from the LEFT, not the right. Art drawing v02.

## Life bar APPROVED 12-14 midday ("I like this life bar version already") = LIFE-BAR v05
- Sheet: ArtSource/Board/Cold/life_bar_v05/life_bar_v05.jpg (script tools/art/life_bar_board_v05.py).
- Steel housing with a recessed slot; life = dull red fill from the left; grey steel back wall where life is gone.
- Cold = broken white frost crust (about 50 % cover) + 8 px spikes on the housing's top and bottom edges, growing from the left along the FULL bar with a crisp front; 40 % see-through frost on the bare back wall; ~15 % frost texture on the red (red stays red); ice cap at 100 %.
- Rule: life and cold both left-anchored, longer = more; cold measured on the full bar, hurts only at 100 %; a wound = red shrinks with no frost.
- Heater on the back approved earlier the same day: rotor + 12 fading coil segments (sheet back_heater_v04). Rotor brightness still open (Lead dimmed it; best judged in motion).
- Not built in the game yet. Owed: Lead's numbers sheet for the three layers (heater charge -> cold -> life) for his yes.

## Also 12-14 early afternoon
- Director: the backpack on the mock-up body always distracts him; wants a base body WITHOUT the backpack (not final look, just accurate to the base model). BODY-B briefed to Art; pack kept as an attachable piece.
- Director: remove the hand-holding-flashlight IK in Night1 for now. Queued to Coder 4 (setting, default off).

## STAM-1 built (Mon 14 Dec 2026 afternoon), not yet played by the director
- Branch survival/night1-stam 5f81a372 (off survival/night1 676a2546), scene Survival_Night1. Lead looked at stills; sent to PC1 to hold until he asks.
- Numbers: run empties in 45 s; free load 10 kg; swing cost 3 (34 swings); empty = normal walk, no run, swings x1.4, back at 30; refill x2 near a fire (felt heat >= 5 C, about 2 m); warmth caps the bar top (60 % at warmth 0); steep cost from 30 deg. Lead calls: MoveSettings change allowed; NO exertion heat (his 12-13 rule: number on screen is the whole truth).
- Same build: flashlight hand IK off (HandAimSettings.handIK), default body "B no pack" (Body B v02, 8d9251d6), F7 cycles bodies (Mannequin too), amber back tube hidden (ColdBodyFrost.tubeOn off), day air -4.7 so camp feels like -8 (full warmth bar 121 s).
- FACT for the cold sheet: as-played before this, day felt -11.3 (bar 85 s), night -23 (42 s); running gave 0 warmth; height already cools 0.25 C per metre and wind grows 25 % per 10 m (OneSnowSettings coolPerM) - stronger than the 1 C per 10 m the Lead proposed.
- Lead's cold numbers sheet (ice time = life time per place: basin day 2 min, night 55 s, high 37 s, summit 24 s; meal +30 life over a minute; first heater ~3 min of basin day) PROPOSED to him, NOT answered. Also not answered: looser seed rule (one way out on foot + two landform types, rest free).
- Open: Bot P still dies 8 times in Night1 (balance item, older than STAM-1).

## Director's answers Mon 14 Dec evening (word for word where quoted)
- Stamina: "Stamina UI is okay however I think we have too much.. we should have like 1/3 of that". Lead reads it as amount (not confirmed). Live fields MoveSettings.asset > stamina: runDrainPerS 6.667, swingCost 9, loadPerKgM 0.12, drainPerMetre 0.9. Defaults change only after he has tried them.
- Life bar in the HUD: "lets try with small first" = 328x22 px at 720p (mock ArtSource/Board/Cold/life_bar_hud_v02). LIFE-BAR-1 briefed to Coder 4: ice = warmth lost, red = health, draws existing values only. Lead's worry: white frost on a white day screen has little contrast.
- Fire while away DECIDED: "the fire should derive in to a timer countdown on when the fire will die. And resume right when we came back". FIRE-AWAY-1 briefed (death time stored at freeze; on return out, or resumed at the state for that moment).
- Seed rule (random + guarantees): "agree but i should try play first" = he walks the terrain first; no rule change until then.
- Mask: later talk. Cold numbers sheet: Lead owes a corrected table (game cools 0.25 C per metre).
- TERRAIN-1b step 3 done: survival/terrain1b 9015b360 (wood, hold, fire on the moving window; frozen pages). Step 4 = OneSave on a world anchor, in progress.

## Stamina as the director tuned it while playing, Mon 14 Dec night
- Build survival/night1-stam 6941d28b (life bar small b9f87706 inside). His values: runDrainPerS 8.888 (run 11 s), swingCost 12 (9 swings), loadPerKgM 0.15, refillRest 5, refillMoving 2, refillDelayS 2 ("a bit of delay before stamina start recovery again.. around 2 seconds", "recovery in general slower *0.5").
- DECIDED: walking costs NO stamina, in snow or uphill: "losing stamina while walking in snow disrupt the flow abit.. just having them walk slower in snow is already enough". Carry over 10 kg still costs ("I think carry is ok"). drainPerMetre 0; STAM-3 briefed to make it the default.
- Lesson for the Lead: he tunes by feel in the inspector; give him the live field names at once.

## 12-16: hunger and water are OPEN again
Director: "I don't even know if we need hunger or water or not, so this first loop will tell." So: the first playable loop has NO hunger and NO thirst; decide after playing it. Do not argue either way before then.

**12-24: cold display changed by the director:** cold is now a second amber warmth bar on the HUD (v4 screen), not ice over the red life bar. See [[ui-ammo-and-stamina-picks]].
