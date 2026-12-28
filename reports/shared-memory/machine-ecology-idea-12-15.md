---
name: machine-ecology-idea-12-15
description: 12-15 director idea (not locked): machines are the main life here and each "species" survives the winter by its own way of making heat; real tracks in the snow from real mobs
metadata:
  type: project
---

Director, Tue 15 Dec 2026 ~02:00, his current idea of the mob (asked "what do you think", not a build order):

- "The machine is the main things living here"; animals or not = decide later.
- The machines "are all trying to survive the winter too"; different machine "species" heat themselves in different ways. His examples: some make camp fires like us; a moving fire colossus that devours a whole coal mine to survive; one that must run very fast to keep heat; small species working together to harness heat from a geyser.
- TRACKS (his original plan): tracks in the snow come from actual mobs walking around, using our snow mechanics; we find a trail, know someone else is around, and choose to follow or not. Enemy or passive mob.

Verdict on LAND-RULES-2 (v02 valley map), same message:
- "looks a lot better"; likes it as it is, "we can try it as it is first" (no wider floor check needed yet).
- Big FRESH (live) trees liked; their use is decided later.
- Agrees with all ten of the Lead's first-set picks: river ice, open water, gravel bar, log jam, fallen-log tangle, stump field, spruce island, willow, lone boulder, drifts.
- Note/question: should the thin dead trees come in patches too? They look very scattered.

**Why:** gives the world one law (everything needs heat), fits [[exploration-and-cold-pillars]], [[enemy-ai-method]] (ecosystem + motive first), [[systemic-game]], and answers [[heat-dilemma]].
**How to apply:** treat as direction under discussion; Lead's view given: strong, start with ONE species + tracks, each species = a heat strategy the player can read and exploit; risks = AI cost, art cost, and tracks need mobs simulated far away. Related: [[beat-rule-and-terrain-v2-12-14]], [[enemy-redo]].

## Fire maker first (Tue 15 Dec ~02:30)
Director: "agree.. the first one fire maker.. combine it with the yesterday idea that we can kill them or allow them to steal our resources.. and they have complex behaviour.. so we should design its characteristic too.. lets build on that" (the neutral heat-seeking mob that remembers, [[next-mechanic-ideas-12-14]]).
Lead's sheet sent, NOT judged yet: reports/design/machine-species/species_sheet_v01.html. Working name Stoker: 0.9 m, firebox in chest, timid, group of 2-4 with its own small fire; hidden drives Cold / Wood hunger / Wariness / Debt; ladder Hunted - Wary - Stranger - Guest - Kin; kill = firebox prize now, sharing = slow bigger prize (Kin feeds your fire while away, brings finds); frozen one can be re-lit; four build steps; Runner, Geyser colony, Fire colossus in short. All numbers are Lead guesses.

## Verdict on the Stoker sheet + v03 map (Tue 15 Dec ~03:00)
- "yes go on" to both (v03 patchy map; Stoker character + ladder), with changes:
- NO SCRIPTED ENCOUNTER: "I want the mob to have rules of their survival and our encounter is just us stumble upon them.. so it shouldnt be first night by design."
- If we hunt many of them: later they lure an aggressive mob to us, OR they have a kin species, bigger and harder hitting, hard for us to deal with.
- Wants to explore the LOOK and BACK STORY of the mobs in three directions: (1) family friendly, not scary; (2) mechanical diesel punk; (3) a bit tragic like Elden Ring.
- Lead's sheet v02 (reports/design/machine-species/species_sheet_v02.html): 7 survival rules, hunt answers A lure / B big kin (Lead pick B), three look+story directions (Lead pick: 3 in story, 2 in build). Art Director briefed for concept pictures of the three looks. Not judged yet.
- Tue 15 Dec ~05:15, director on the look: "lets try explore all 3 looks and we go from there" (no pick yet). Art briefed for MOB-LOOK-2: all three taken further.
- Tue 15 Dec ~08:00, verdict on MOB-LOOK-2 (ArtSource/Board/Mob/stoker_look_v02/, textured Tripo models): "my opinion lean toward diesel punk one.. but we should try more options for this direction.. also try one option where we give them some fabric to cover.. since they are wandering too and try to protect themselves from cold". Friendly and tragic stop. Art briefed MOB-LOOK-3: five diesel-punk options (box stove, boiler, kettle on bird legs, lantern, fabric-wrapped). Lead's own steer (not his): feeling through posture and self-care, no cartoon eyes, no child face. Lead had picked tragic; overruled, do not re-argue.

## Director's own sketch + heat core (Tue 15 Dec ~08:45)
- His pencil sketch: ArtSource/Board/Mob/director_sketch/stoker_director_sketch_2026-12-15.jpg. 80 cm tall; rounded barrel/egg body with square shoulders; a big round core on the chest like a spoked wheel or fan (the main feature); small head with a slit visor on top; arms hanging at the sides; short legs.
- His idea: "what we could get from them is the heat core we use for our back pack". Ties to the back heater ([[cold-hurts-and-back-gauge]]).
- Lead's view given: yes, it makes the kill prize concrete and visible on the body. Risk: if the core is the area's heat upgrade, killing stops being a choice. Lead's proposals (not decided): cores can also come from one found frozen (weaker/cracked) or as a Kin gift (slow); killing = the fast sure way; big kin carries a bigger core = next tier.
- Art told to add his sketch as the lead option in MOB-LOOK-3.

## Core sources + scope (director, Tue 15 Dec ~09:30, DECIDED)
- Heat cores can also be found on fire makers lying broken or "cold-out" in the snow: harder to find, rewards exploration. Killing is not the only way.
- Friendship (Guest/Kin, gifts) is a LATE-GAME mechanic, maybe; his picture: "like farming in minecraft but a bit more complicated". Not now.
- Scope now: only the natural Stranger behaviour (their own survival rules, we stumble on them). "Lets see from there if we want to add more complexity." So: no trust ladder, no Debt drive, no gift path, no hunt answers (lure / big kin) in the first build.
- Lead's position still stands: no mob code before he walks the one world.

## Verdict on MOB-LOOK-3 option F (Tue 15 Dec ~11:00)
- Director: "Can we try to have the exact proportion as what I drew? I show you side way too. It is not a barrel.. more like a robot." Second sketch with a side view: ArtSource/Board/Mob/director_sketch/stoker_director_sketch_front_side_2026-12-15.jpg.
- Lead's mistake: I read the first sketch as a barrel/egg body and briefed Art that way. Rule: trace his drawing, do not interpret it.
- Art briefed MOB-LOOK-4: trace both views as reference planes, overlay check, no other options.

## Director shaped it himself (Tue 15 Dec ~13:00)
- He reshaped the traced model in Blender on the laptop (copy at D:\Game Dev\Stoker\ on PC1, outside git; Playtester (PC1) asked to push it as ArtSource/Characters/Stoker/G/stoker_G_director_v01.blend).
- His words: his file is "a rough proportion I want"; "please use my proportion and go on detail more". (Corrected same hour: NOT a hard lock, see below.)
- Heat core: his grille is only a wireframe mock-up; he prefers the earlier core from Art's boards ("a fan heating mechanic inside") and wants more grille designs explored. Lead's reading: the segmented-ring back-heater core as on F in stoker_look_v03 (confirm with him).
- Working pattern that suits him: he can open the .blend on the laptop and shape it himself; reach the laptop via SendMessage "Playtester (PC1)", which has no art checkout (Unity clone only).

- Correction (15 Dec ~13:30): "It is the right save. The body didn't connect with the arm yet. Connect them yourself with mechanic design or detail that fits. Follow the proportion loosely, make sure it is realistic." So his proportion is a guide; Art designs the shoulder and other joints so it could be built and could walk, and lists every departure. Lead over-read "use my proportion" as a lock.

## Verdict on the first detail pass, stoker_look_v06 (Tue 15 Dec ~15:00)
- Size: scale the whole mob up so one core fits both mob and backpack; height must NOT exceed the player's waist (~1.0 m); enlarge the core a bit too if still not enough.
- Art adjusts the body model: ridges, joint detail; arms properly connected.
- Vent: YES.
- Grille stays DOME shaped. Grille pattern not picked yet.
- "I expect more mechanical detail from the body, not just rivet texture. Detailed realistic robot design, but still low poly, as low as our main character."
- Hands, legs, feet need more detail.
- He asked how the core works (do they open the grille and put firewood in?). Lead's proposal (not decided): core = hinged drum (grille + fan + ember basket), swings open like a stove door to feed the firebox behind; lifted off its hinge pins it is the part the player carries. Art briefed MOB-LOOK-6.
- Lesson: for him "detail" means mechanical design (how it works, how parts join), not surface texture.
- Movement (15 Dec ~16:00, AGREED): the fire maker moves by procedural animation (feet step to real ground spots, joints solved, body reacts; prints = real foot positions), plus a few hand-made poses for special actions (pick up stick, feed core, sit). Art builds the model for it: rigid named parts, origins on pivots, one axis per joint, joint table with limits and lengths, proof poses. Far away = numbers only.

## MOB-LOOK-6 result, stoker_look_v08 (Tue 15 Dec ~17:00, sent to the director, NOT judged yet)
- Art commit 9b47d4a9; board ArtSource/Board/Mob/stoker_look_v08.html; model ArtSource/Characters/Stoker/G/stoker_G_v08_mech.blend (his v01 untouched). v07 = in-between pass 5b (3e739afc).
- 0.97 m (his model x1.25); ONE 22 cm core drum for mob and pack, no adapter; pack bay must become 22 cm (was 28). 7,440 tris vs player Body B 7,452.
- Core mechanic drawn as Lead's proposal: dome drum on a side hinge, swings open, sticks into the ember basket, lifts off the pin with a carry handle. Grilles L (ring + spokes on dome) and M (beehive rings).
- Open with the director: core mechanic yes/no, grille L or M, feet (17 kPa on one foot, still sinks), live fire riding on the player's back (no rules yet).
- Lead's view given: big step, reads as a machine; cons: three-toe feet look like flippers (comic risk), back is cluttered with small tabs, shoulder still a blob, rivets not baked.
- Still queued with Art: build for the procedural walk (rigid named parts, pivots, joint table, proof poses).

## Director's verdict on v08 (Tue 15 Dec ~17:30) - DECIDED
- Core mechanic: YES, swing-open drum (dome grille + fan + ember basket on a side hinge; wood goes in behind; lifts off the pin = the part the player carries, 22 cm, same on the pack).
- Grille: L, the ring with spokes.
- Feet: no toes, only a plain wide plate.
- Art briefed for v08b: these three + shoulder sunk into the shell + hip socket + procedural-walk prep. Back layout not judged. Open design gap: live fire riding on the player's back (no rules yet).
- Dead body (15 Dec ~18:00, director): the dead / cold-out fire maker lies FACE UP "so we can feed fire into it if we want". Lead's reading (not yet confirmed by him): a cold-out one can be fed and re-lit by the player; what it then does (stranger again? a warm spot? grateful?) is undesigned and touches the parked friendship idea. Ask him before designing it. Art briefed.
- Rig-ready model v09 (Art 895c9667, 15 Dec evening): ArtSource/Characters/Stoker/G/stoker_G_v09_rig.blend, 39 rigid parts, joints_v09.md/json, poses (stand, mid-stride, crouch-pick, feed, sit on a log), sole outline; board stoker_look_v09.html. Lead checked 5 poses: good. NOT shown to the director yet. Open: still three-toe feet (plate fix briefed), walk only 0.3 m/s with the comfortable step (Lead target 1.0 walk / 2 flee, asked Art for max step + quick-gait numbers), one-axis shoulder, 7,450/7,452 tris. Folders now: v10 = dead body + small backpack, v11 = texture test.
- v08b (Art 92ec2fec, 15 Dec night) = current base: ArtSource/Characters/Stoker/G/stoker_G_v08b_rig.blend, board stoker_look_v08b.html, joints_v08b.md/json. Plain plates 18 x 26 cm (6.5 kPa two feet, 12.9 one), sunk shoulder and hip sockets, grille L, back tidied, 6,992 tris, 37 parts. Lead accepted it for the director's board (he has NOT seen it). Walk facts: leg 0.277 m; 1.0 m/s = 0.25 m x 4 steps/s (scurry) or shin +30% at ~3.3 steps/s (body 5 cm higher); true walk caps ~1.3 m/s, so 2 m/s flee = trot with a flight phase. Lead asked Art: flue pipe run back on the back, and a side-by-side of the long-shin variant for the director to pick. Then v10 dead body + backpack, v11 texture.
- v10 (Art 6f559b8c, 15 Dec night): board stoker_look_v10.html. Flue run back (7,086 tris). Dead body face up in 3 states (shut, fed, core gone). Small core pack: 28 x 36 cm plate, 7.5 cm proud, 0.64 % of the CAM-1 frame vs 2.35 % for the old A2b pack; Coder notes: rigid on Chest, no spring. Long shin +30 % = 1.016 m, OVER the waist line. Lead asked v10b: shin variant at ~+19 % (under 1.0 m), raised forearm as the 25 m marker for the dead body, real recessed socket for the core-gone state, fill Body B coat holes + dark steel pack material. Then v11 texture. Director has seen none of v08b/v09/v10 yet.
- v10b (Art 9876288f, 15 Dec night): board stoker_look_v10b.html, rigs stoker_G_v10b_rig.blend + stoker_G_v10b_longshin_rig.blend. Long shin +19 % = 0.998 m, 0.285 m x 3.5 steps/s at 1.0 m/s; base 0.966 m, 0.255 m x 3.9 steps/s. Dead body has a raised forearm (Lead's call) and a real empty socket; 7,176 tris. Pack dark steel, 0.65 % of frame. Lead accepted; held pack_zoom_b off the director's board (coat back is a ragged render patch). Queued: v11 texture test, then CHAR-COAT-1 (close the Body B coat back properly).
- v11 texture test (Art 6c1f849c, night 15-16 Dec): board stoker_look_v11.html, one atlas baked at 2048 -> 1024/512/128; maps in ArtSource/Characters/Stoker/G/tex_v11/. At 128 px rivets and seams vanish (46 px/m); readable at 1024; no difference at 25 m. Lead's working pick 1024 (OPEN with the director). Lead's verdict: tech pass, look not ready (pale grey clay on grey snow, plastic, no wear story). Asked v11b material pass: darker forged steel separating from snow, soot/ash/worn edges/dull rust/oil, photo-based steel, frost on the dead one, orange key at night; then CHAR-COAT-1.
- v11b material pass (Art 741165cf, early 16 Dec): board stoker_look_v11b.html, maps G/tex_v11b/, rigs stoker_G_v11b_tex1024_rig.blend + _dead1024_rig.blend. Photo steel base (ambientCG Metal063), value B (mid-dark), 1024, packing 58 % (571 px/m on the shell), soot/ash/edges/rust/oil, dead set with frost as a world-up shader rule. Lead: big gain, reads as steel. Asked v11c (grade only): stronger soot/ash/edges, rust under 10 %, core must hold orange at night (rim blew out cream), back seams and rivets must read, no warm glow in dead shots. Then CHAR-COAT-1. Director has seen nothing since v08.
- v11c (Art 11d95b44, early 16 Dec) = the look Lead ACCEPTED to put to the director: board stoker_look_v11c.html, rigs stoker_G_v11c_tex1024_rig.blend + _dead1024_rig.blend, maps G/tex_v11c/. Near-black soot ring and plume, rust 4 %, back seams and rivets in the normal map, core deep orange holding colour at night (cost: reads as paint by day; Coder item: emission tied to exposure/core heat), frost shader rule written for the Coder. Art now on CHAR-COAT-1, then MOB-BOARD-1 = one director page stoker_director_board_v01.html. Open for the director: leg option, 1024, raised arm, how a re-lit one behaves.

## Director verdict on the fire maker body (15 Dec evening)
- Rejected: body-to-arm/leg connection "still doesnt work... even worst... like there floating now".
- Chest must be a real hole: see through it; grille opens; firewood goes in.
- "The body dont use my mesh. Create new mesh"; split upper and lower body so it can bend a bit, "not this stiff".
- Backpack: rougher; "we might be just carry the upper part of this robot as backpack"; first starter heating concept; "we are just surviving. So we just use whatever the world have".
- Lead: briefed Art as MOB-BODY-1 (new torso mesh, seated joints, open chest, waist joint, upper body detachable as the salvage pack). Pack options v02 (A/B/C core) superseded. Lead's own caution, told to him: the upper body is bigger than the core that already failed his pack-size rule; Art measures it and shows a cut-down salvage next to it.

## v13 body verdict (15 Dec late)
Director likes the concept (open chest, seated joints, two-part body). Changes: old grille design back (v12b dome, ring with spokes), chest ring thinner, body a bit thinner. Art has MOB-BODY-2 (v14 shape, then texture); shape pictures to the Lead first.
- 15 Dec night, on v14: director wants the fire maker's back wall CLOSED ("or else the heat escape"); see-through = into the chest through the grille only. Pack: he sketched it higher (about a third of its height up, top just above the shoulder line). Art briefed.
- 15 Dec night: v14b (39548684) has the closed back wall + pack v3 raised (top 7.3 cm above the shoulder joint, 19.7 cm out, hood clearance 0.3-4.2 cm); shown to the director. Director then circled elbow, both wrists and the waist front: "The shape still doesnt connect propoerly and mesh is not optimize some shape is just shapes within shape. Optimizate the shape. Retopology. Before texture. I like the shape now so please be more detailed about finishing the work". Shape APPROVED; Art job MOB-MESH-1: whole robot incl. limbs, real joints (fork/pin, ball/cup), no shapes inside shapes, clean retopo, wireframe board to the Lead first, texture only after.

**Update 12-15 late: Stoker v15g LOCKED by the director** ("I like the current version where art ring match now"): clean mesh, thin arms, plate knees, clean 12-bar glow ring with 6 spokes on every second bar, hexagon mid ring; textured, heat-driven glow map (2.0*h^1.6), clamp grip. Files: ArtSource/Characters/Stoker/G/v15gtex/ (FBX + import note), board ArtSource/Board/Mob/stoker_look_v15g.html, commit 7b1ce9b5, 9,614 tris, 3 materials. He prefers the clean simple mechanical look over chunky stacked detail.
