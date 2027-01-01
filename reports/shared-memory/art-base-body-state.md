---
name: art-base-body-state
description: "1 Jan 2027 Art seat state - NOW BODY-2K-1 step 1 (hand-built 2,000-tri body: head + hands first, stop for his eyes); v04 rejected, v03 stays"
metadata:
  node_type: memory
  type: project
  originSessionId: d45c1f05-1232-43ea-8a6c-639a6e55ecb6
  modified: 2027-01-01T07:48:36.710Z
---

The Art seat session (local_860ddac3-c761-41b2-adf9-da21dcd38c18) reports to the Lead (local_02a763ff-6e6d-45ad-a30e-983ccab19d7e).

**NOW (1 Jan, after compaction): BODY-2K-1, final polygon word "About 2,000, built by hand, head and hands first."**
- Order: a new body of our own, about 2,000 tris (ceiling 2,200), PS2 MGS style, edges follow forms, smooth shaded with planes kept (he rejected v04's soft joints), real face, separate fingers. Not Rocketbox, not tool-reduced. Skinned to the frozen Mixamo "2 Chain Fingers"; same height/proportions as v03; keep the 15 zones.
- STEP 1 = head + hands only, on the v03 body, grey. Two 1920-wide phone pictures with big labels + tri counts: (1) head wire + smooth, front 3/4 and behind; (2) hand wire + smooth, open and gripping a rifle-sized bar. Send to the Lead, then STOP for his eyes.
- Scripts: v1/v2 committed (1c63f5972, 21d158545). v2 head (lathe, 674) and v2 hand were judged "lathed grid pushed into a face" / "thin crossed spikes" by the Lead; NOT shown to the director.
- LEAD ORDER (1 Jan, after v2): one more pass on head AND hand, then both pictures together, plus a new tile = head from behind at the game camera on the v03 body. Head: loops round eyes + mouth, nose = bridge + tip + two wings, cheek/jaw line ear -> chin, 8-side neck, strong male profile in silhouette, skull widest above the ears, ear = bowl + rim at eye-nose height tilted back, lid shelf socket, breaks at brow/cheekbone/jaw. Hand: flat (square / flat-hex) fingers, 3 tapering segments, blunt tips, knuckle arc, cupped palm thinner at the fingers, raised knuckle row, wrist narrower than palm; state on the picture that all 4 fingers are on the Index chain (no bones added, a later Lead decision); light the open palm from the palm side.
- REBUILD B (5ae4caaba) reached the Lead crossed with his fallback order: if the scripted grid can't make a face, use a CC0 MakeHuman base and retopo by hand; not CGTrader, not Rocketbox, no rips. Acceptance (smooth grey, no texture): (1) profile reads as a man, (2) behind at game camera reads as a head, (3) 3/4 shows brow, cheekbone, nose wing, lips, jaw angle, (4) grip = four blunt fingers round the bar, no spikes or crossing.
- ROUTE C DONE (ba3f0c23d): head_2k_c.py snaps B's loop layout onto the MakeHuman hm08 male head (mh_base.py + CC0 targets in art-out/body-2k-1/src/makehuman, source log row 449), 518 tris. Hand = hand_2k_b (own build, 270, fingertips hooked 32 deg). Pictures: reports/art/body-2k-1/BODY_2K_1_head_c.jpg + hand_c.jpg. look_2k renders with no self-shadow on the head (false seams). Sent to the Lead; wait for his call, then the director's eyes.
- FIX PASS DONE 1 Jan (Lead's 8 notes): head_2k_c 530 tris (quad crown cap, cheekbone + temple, ears brow->nose base, upper lip), hand_2k_c 286 (grip curl 0,40,80, bar auto-placed at the curl circle, thumb mound, pinky short/low + pre-curl). Pictures BODY_2K_1_head_c2.jpg / hand_c2.jpg. look_2k keeps head self-shadow OFF: Eevee shadow acne draws lines across faces; offsets don't fix it. HandIndex4 exists but its head sits 16 mm past our dip ring, so the tip bend is built in. Next: Lead shows the director.
- D1 VERDICT (1 Jan): every helmet on the board passes as DIRECTION. Director: "We can have many helmets... we have to find a different silhouette too that still fit with the whole thing... this is just a start of a long big art scope, so we can tackle it later... please note that this is the direction that we want to explore further." No helmet work now. Later task = a helmet family with clearly different silhouettes in the 1950s-60s high-altitude world.
- Lead add-on for BODY-2K-1: build the head so a hard helmet, a mask and a wrap can each sit on it later (clean skull cap line, neck ring), at no extra triangles.
- Report must say: the 2-chain skeleton makes all four fingers curl together.
- Budget plan: head ~670 + hands 2 x ~250 + body ~850 = ~2,000.
- After his yes: the rest of the body, then the A1 under-suit texture over A2 wool.

**1 Jan verdict: v04 REJECTED.** The director said "I like the old version of base model more." v03 stays the game body. v04 files are kept on disk with no more work on them, and there are no more joint fixes unless he asks.

**Orders from the Lead after the boards (1 Jan, newest last; the last one wins):**
- Director on A: "A1 is the based heated underlayer. A4 is the style of how we are wearing all this make shift item from enemy. agree with A2. A3: I like the helmet design ... when we start equip things it felt like A4 + A3 combine."
  - UNCLOTHED = A1 wired heated suit over A2 wool long johns, darkened and dirtied. GEARED = A4 makeshift enemy scraps + A3 retro space gear.
  - Helmet = "The pilot hard helmet in the bottom left photo" on A3 (1950s X-1E pilot: hard shell, visor, oxygen mask, laced partial-pressure suit). NOT mesh hoods.
- No game screenshots or model rips, ever (not ours to reproduce). The B1 screenshot board and its src/b1 were DELETED from disk and were never in git.
- Polygon rule, final word: the director said "maybe can be higher poly a little bit ... look at the Metal Gear Solid in PlayStation 2 ... low poly but still enough that it's trying to be high poly". This replaced an earlier "no more polygons" rule.
- DONE 1 Jan (sent to the Lead and the director):
  - PS2-STUDY-1: reports/art/ps2-study-1/PS2_study_1_close.jpg and _behind.jpg. Scripts in tools/art/ps2_study_1/ (db815b48e). The blend is at ArtSource/Characters/BaseMesh/ps2_study_1/ps2_study_1b.blend (disk only).
    - Findings: 1,800 is the first budget that reads as PS2. From behind at game distance, 1,800 and 3,500 look the same.
    - Art's pick: about 2,000-2,500 tris, hand-built, with most of the added triangles in the head and hands.
  - D1: reports/art/base-body-ref-1/D1_geared_pilot_helmet.jpg (PD helmet photos in art-out/.../src/d1).
  - The v03 hand IS a mitten (four fingers fused). An earlier note called it 'fingers'; that note was wrong.
- NOW: waiting for the director's verdict on PS2-STUDY-1 and D1. Then comes the first under-suit concept.
- QUEUE (as given):
  1. PS2-STUDY-1 (first): our own study from the v03 body at 3 whole-body budgets (870 / about 1,800 / about 3,500), frozen Mixamo skeleton. For each budget: a grey wireframe and a smooth-shaded view. Two phone pictures, 1920 wide with big labels: (1) the three close on head + shoulders + collar + one hand, (2) the three from behind at game camera distance. Whole-body count printed big. Say frankly which budget first reads as PS2 and what each step buys. Era budgets from memory are fine, marked as such.
     - Plan: decimate the Rocketbox Male_Adult_04 (MIT) mesh to each budget. It was downloaded to D:/Game Dev/art-out/ps2-study-1/src/.
     - Rocketbox head textures are in art-out/base-body-1/src/rocketbox (m004). A photo face may use only CC0 or public-domain sources, or a licence that allows it; Rocketbox is MIT and stays a stand-in.
  2. C board: done and sent.
  3. D1 board: the geared look, 1950s-60s hard pilot helmets with visor and mask hose plus the laced pressure suit, beside A4 wraps. Public-domain NASA / air force photos only.
  4. After his yes on D1: the first under-suit concept on the body, two phone pictures (from behind at game camera, and front).

**Done on 1 Jan 2027**
- The director asked directly: "adjust the model at the sharp edge at how the leg connect to body. And at the shoulder."
- Mannequin v04 answers it, commit 140768875. Tris went 870 -> 1084. The skeleton and the 15 zones are unchanged, and the seams hold. Shading is still flat.
- Script: tools/art/mannequin_v04/soften_joints_v04.py.
- The mesh is at ArtSource/Characters/BaseMesh/v04_zones/ (the fbx and blend stay on disk only).
- Picture: reports/art/base-body-1/15_joints_v03_v04.jpg.
- The picture went to the director and the report went to the Lead. A coder has to import v04 into Unity; the Art seat does not.

**1 Jan PASS D DONE (49080f9fb), sent to Lead, waits for verdict:** torso_2k.py welds a new upper torso (trap, collarbones, throat pit; rings R1/R2/R2B/R3 + cut ring z1.28 read from v03; arm sockets capped) onto the head's neck = 800 tris together. hand_2k_d.py = one closed hand (shared knuckle-row verts, webbing verts, thumb grown from a palm hole, v03 forearm copied in and stitched 12->4 at the wrist), 298 tris, only the elbow end open; grip default curl (0,40,80) thumb (70,40,40). Pictures reports/art/body-2k-1/BODY_2K_1_neck_d.jpg + hand_d.jpg (compose_2k_d.py; env TORSO=1 for look_2k, ROOTS=1 FINAL=1 HANDMOD=hand_2k_d for look_hand). Weak: capped arm socket shows as a flat patch in profile; step where new chest meets v03 belly at z1.28; thumb root streak at the wrist; forearm still the v03 box; bar sits forward of the palm.
**1 Jan D2 (240b28971) + E (6feb48a9e):** own 12-ring forearm, 5 deg tip, bar in palm (BARPALM=1 BARU=-0.020 BARB=0.027), chest flat planes smooth only at the neck; neck_e/hand_e sent. Director on D2: "The hand doesn't look right at all" -> our box-built hand REJECTED as a form.
**1 Jan HAND-FROM-MH (in flight):** order = CC0 MakeHuman hm08 hand, two reductions ~300 tris (<=340): (a) decimate + hand clean, (b) our loops snapped on MH; beside full MH + D2; grip on 32 mm bar (4 fingers on Index bones); phone sheet 4 open over 4 grip; say which wins + what decimate breaks. Script tools/art/body_2k_1/hand_mh.py (untested at compaction). Weights: default_weights.mhw (CC0, makehuman 101de03da) in art-out/body-2k-1/src/mh_rigs/. Proxies: makehumancommunity/googlecode 627aa9ca6 data/proxymeshes: proxy741 = 741 v / 1,460 tris, male1591 = 3,140 tris (assets CC0 per makehuman2 data/licenses/makehuman_license.txt section C, 'base mesh and proxies'); downloaded to art-out/body-2k-1/src/mh_proxies/. Also answer: would reducing the whole MH body to 2,200 be faster. Arms still wait for the neck verdict.
**1 Jan HAND-FROM-MH DELIVERED (d32a0183f):** sheet reports/art/body-2k-1/BODY_2K_1_hand_mh_a.jpg (look_mh.py env FITBONES=1 ONLY=mh,a,b,d2; compose_mh.py). (a) decimate 299 tris reads best now; (b) our loops 278 has a knuckle spike, wrist fold, index-root flap. KEY FINDING: v03 rig has only Index+Thumb chains, finger joints sit 2-4.5 cm past a real hand's (Index4 head beyond the real fingertip; v03 hand 23 cm vs real ~19) -> D2 fingers 1.6x long; frozen joints mangle any real hand in the grip. fit_bones() (test only) moves Index/Thumb bind joints onto MH mean joints = clean fist. Asked the Lead for a decision on moving bind joints (same bones/names). MH thumb mapped finger1-1/2/3 -> HandThumb2/3/4.
**1 Jan BODY-FROM-MH** (IN FLIGHT, Lead order; absorbs HAND-FROM-MH; director: neck 'doesn't look right yet', pass E not shown). tools/art/body_2k_1/body_mh.py (fit_body: whole hm08 + caucasian-male-young 1.0 + universal-male-young-maxmuscle-minweight 0.6, each MH bone segment mapped onto v03 joints, blended by MH CC0 weights; decimate; cut_above) + look_body.py (v03 / a / b, q34 + game cam, WIRE=1). First run: a=2,192 tris (head C 642 + decimated MH cut at z1.528), b=1,632 (v03 parts snapped onto MH + hand B mirrored). Scratch renders bd1/. Proxy741 licence NOT clear (googlecode copy says AGPL3) -> proxies unused; source log corrected. Next: fix (a) neck flap + toes, compose phone sheet + hand sheet, commit, report with route pick. UPDATE: first delivery made: sheet reports/art/body-2k-1/BODY_2K_1_body_mh_a.jpg (compose_body.py; renders scratch fin_nw/fin_w). (a) 2,190 one mesh (head welded by bridge, toes capped as boot front, flat = crumpled, hard-edge 25-40 deg = blob); (b) 1,715 = pass E torso rings + v03 parts snapped + hand B, still v03 boxy limbs. My pick: (b) redone with new loops at the bends shaped by the fitted MH. Waiting on the director's route pick.
**1 Jan PROXY TEST DELIVERED:** sheet reports/art/body-2k-1/BODY_2K_1_proxy_test_a.jpg (look_proxy.py, proxy_mh.py places proxies by MH's own .proxy binding, compose_proxy.py). CC0 proxies from the official system asset pack (src/mh_sysassets_cc0). proxy741 fitted to v03 joints + head C = 1,598 tris, clean quad loops, mitten hand; male1591 has 5 fingers (3,140). v03 vs MH (scaled to same height): neck x0.66, clavicle x0.76, forearm x1.12, shin x0.89, foot x1.20; Head joint 6.3 cm low, wrist 4.7 cm too far out in T-pose, ankle 2.9 cm high, hips 2.3 cm narrow. Lead: (b) hand pass ON HOLD (director said 'hand D2 looks right', Lead confirming); keep D2. Bind joints: Coder 5 asked; test scene only.
**1 Jan DIRECTOR VERDICT: v03 STAYS.** 'the first base model is still the best one... proportion is important'. MakeHuman whole-body route STOPPED (a, b, proxy741 fitted = reference only); v03 proportions, planes and body joints do not move. Only small adjustments, not yet defined; Lead asked for a list (hands with D2 look, head C with plane treatment, shoulder seam edges), no building until he says. Finger table for Coder 5 delivered: reports/art/body-2k-1/FINGER_JOINTS_v03_to_MH.md (2627fcfa2), option A slide-only recommended.
**1 Jan SMOOTH TEST + SUIT 2:** smooth test (969ba76d6, tools/art/body_2k_1/smooth_look.py): smooth-all = rubber dummy, 30 deg crease ~ flat; no verdict, body stays FLAT. Director then: 'texture this model again... replicate this proportion but give a bit more detail'. BODY-SUIT-2 delivered (d889307b6): A1 suit painted on v03 as is (tools/art/body_suit_2/, work in art-out/body-suit-2/work; v03 copied to fresh mesh because adding UV to the original crashes 5.1), seams only between sewn panels on mesh edges, leather shoulder cap, zip, hip plug, knit balaclava with painted eye opening. Pictures reports/art/body-2k-1/BODY_SUIT_2_front34/back34.png. Order 2 answered: in-place loops add no visible detail when flat; proposed moves <=5-8 mm, ~1,860 tris, proof = outline overlay. Waiting for his verdict.

**Stopped by the Lead:** the under-suit texture takes (knit, quilt, cable) on the stand-in body. The quilt and cable bakes came out black and were never fixed.

**BASE-BODY-REF-1: all 7 boards were sent to the Lead on 1 Jan; waiting for the director's picks.**
- Boards: reports/art/base-body-ref-1/*.jpg. Scripts: 7a4a841e1.
- Art's picks (superseded by the orders above): A1 with A4 wraps as found gear; B at 3,500-4,500 tris with a real head of about 1,000-1,200 tris (the head is 136 tris now; the hands are 150-tri mittens); seams placed on clothing seams (raglan or yoke); cold shown as frost-bead and red-skin decals.

**Earlier brief: BASE-BODY-REF-1, reference boards for the director's phone**
- Format: 1920 wide, a big title, 4-6 large pictures, and one line on what we take from it. Free sources only. Open each board before sending it, and send each one to the Lead as soon as it is ready.
- Boards:
  - A1 heated flying suit (the Lead's lean)
  - A2 worker's wool long johns
  - A3 technical bodysuit
  - A4 post-cyberpunk salvage
  - B1 PS2-era low-poly bodies with photo faces, with tri counts
  - B2 how PS2 shoulders and collars were built
  - C cold on a body
- After the boards: one pick per group, plus what our body needs to reach B's level (a triangle budget and a real head).
- Tools:
  - tools/art/base_body_1/ref_commons.py (Commons search/get, writes credits.txt)
  - ref_contact.py (contact sheet)
  - bb1_meshlook.py (grey close-ups)
- Sources go to D:/Game Dev/art-out/base-body-ref-1/src/<board>/. A1 has 6 public-domain photos in src/a1b. The best are Lusic 1943 01 (long johns + blue heated suit) and 02 (suit worn). It still lacks a close-up of the wiring or plug.
- Commons has little on heated suits. Museum pages are the next lead: the 303rdbg.com F-1/F-2/F-3 gallery, NMUSAF, NASM, and Science Museum Group.

Related: [[ps2-art-style]], [[cards-need-visuals]], [[look-before-sending-stills]].
**1 Jan BODY-OWN-1 (director: 'Ok art build its own body with the same proportion'; v03 = CGTrader, own body has no licence/AI limit):** first build delivered (b2b4c19f8). tools/art/body_own_1/: measure_v03.py -> reports/art/body-own-1/V03_MEASURE_TABLE.md + v03_numbers.json (numbers only); build_body_own.py (deletes v03 meshes, keeps Mixamo armature; torso 16-pt, legs 10-pt, arms 12-pt rings + head C (neck +16%) + hand D2 welded) -> art-out/body-own-1/BodyOwn_v01.blend, 2,088 tris flat; look_own.py (v03 review cam/light, v03 appended only for outline) + compare_own.py (red outline, gap mm) + label_own.py. Gaps: front 26 mm crotch, side 33 head (head C), body ~1-2 cm. Weak: briefs pelvis, slab chest, neck-back notch, tube legs, not skinned. Rig = Mixamo skeleton (joint placement by Mixamo auto-rigger on v03). A1 suit texture to move onto it after shape OK. Waiting on the director.
**1 Jan BODY-OWN-1 METHOD CHANGE (Lead, 3 msgs, whole current order):** director: 'I dont like the flat shading. I like smooth shading'; pilot flight suit 'perfect', own body 'so bad'; 'this method to face and hand and feet too'. Lead did NOT show the 2,088 build; it becomes the hidden INNER FORM (fix only neck-back notch + bring head C 3 cm forward to v03 face line). Build A1 under-suit the PL_FlightSuit way (ArtSource/Props/CrashPilot/v01 make_pilot.py -> make_crashfield_s1.py B rings/tube + paint + bake albedo+normal+metal/smooth, frost, grime, 8-sided smooth rings): quilted heating channels, padded shoulder caps, collar, cuffs, zip, hip plug; thinner than the flight suit, inside its volume. Inner boots (fit inside flight boots), glove liners with real fingers (D2 look) + knit cuff, knit hood with modelled eye opening + brow/nose bridge/sockets (else propose goggles/mask). Skin to Mixamo without v03 weights (say if that tie remains). Honest tri budget suit+head+hands+feet. Proof: (a) T-pose 3/4 in suit.jpg render setup, (b) idle/run/aim from Coder 5 clips in a row, (c) head+hand+foot close row; red outline vs v03 for the Lead only.

UNDER-1 (1 Jan 2027) DELIVERED: A1 under-suit built the pilot way, scripts tools/art/body_own_1/undersuit/ (make -> paint -> fit -> sheet), work D:/Game Dev/art-out/body-own-1/us1 (stage.blend, tex, UnderSuit_v01.blend, PL_UnderSuit_Skinned.fbx, r/ renders). 2,790 tris (suit 1,182, hood+face 512, gloves 672, boots 424). Weights = bone heat on BodyOwn_v01 then nearest-surface transfer; gloves keep D2 weights; no v03 surface. Outline vs v03: front 38 mm / side 36 mm (feet, head). Weak: face in slot reads only as nose + sockets, quilt channels faint, glove fingers thin, frost rime switched off for PL_ clothes.

UNDER-2 (1 Jan 2027) IN PROGRESS (Lead order quoting director: seams hip+shoulder one garment, NO hood bare head real face, bare feet + ankle cuff, gloves thicker smooth, bright clean quilted suit no stains, 3 colourways orange/blue/own pick, proofs a-d to the LEAD ONLY, never SendUserFile). make_undersuit2.py written + runs (work D:/Game Dev/art-out/body-own-1/us2): suit = UNDER-1 shells voxel-remeshed 4.5 mm + smooth + decimate + smooth (one surface), collar/ankle cuffs/zip/plug sewn on; head C + eyeballs, guide_PL_UnderHead.npz (fitted hm08 head + MH UVs) for photo skin; PL_HairCap variant; hm08 feet remeshed (toes block); hm08 glove hands + knit cuffs. Tris: suit 1,846, head 770, hair cap 208, gloves 758, feet 440. Skin photos (CC0 MakeHuman 1.1 PNGs, .mhmat have stale AGPL header - flag) in art-out/body-own-1/src/mh_skins. NEXT: paint_undersuit2 (guide photo sampling, no DIRT, colourways), fit2, sheets, commit, report.

UNDER-2 DELIVERED to the Lead (1 Jan 2027): 3,814 tris (suit 1,846, head 770, gloves 758, feet 440) + hair cap 204. Proofs reports/art/body-own-1/UNDER2_a_tpose/b_poses/c_close/d_colourways.jpg (jpg not in git). Work us2: UnderSuit_v02.blend, PL_UnderSuit2_Skinned.fbx, tex_orange/blue/red. Run: make_undersuit2 (blender) -> CW=x paint_undersuit2 -> fit_undersuit2 (blender) -> sheet_undersuit2. Weak: ears still a bit pointed, eyes pinkish, hair cap reads as a beanie, toes one soft block, quilt bands look horizontal stripes, knee wear reads as blotch. Waiting on Lead verdict.

## 1 Jan 2027 late: UNDER-3 DELIVERED to the Lead (waits for the director)
- Scripts: tools/art/body_own_1/undersuit/make_undersuit3.py, paint_undersuit3.py, fit_undersuit3.py, sheet_undersuit3.py, make_hair.py, sheet_hair.py. Work folder D:/Game Dev/art-out/body-own-1/us3 (UnderSuit_v03.blend, PL_UnderSuit3_Skinned.fbx, Hair_proposal_v01.blend).
- Proofs: reports/art/body-own-1/UNDER3_a..e.jpg, UNDER3_f_hair_proposal.jpg, UNDER3_proposal_hair_faces_body.md.
- Tint rule for the game: base = lerp(A, A*TINT*2, T.r); orange (.86,.30,.05) default, red (.82,.10,.07), blue (.12,.30,.66), black (.095,.095,.10). _T.png = suit cloth mask.
- Lessons: the baked AO made a pale crack on the head skin, so AO is off on skin/ear parts. Ears use their own guide (guide_<fam>_ear.npz). Head skin is sampled mirrored from the -x half.
- Open weak points: small tooth on the collar rim when the head turns; hair pieces are shape blocks (helmet-like, hard hairline); beard 606 tris and ragged; a few stray seam marks on the torso.
- Next, only on the Lead's word: the real hair set (~1.5-2 days), faces 6+6 from CC0 MH skins/targets, body shape decision (my position: bone sliders now, decide on a female 2nd build early).

## 1 Jan 2027: BODY SHAPE DECIDED (director): five bone-scale sliders, looks only; one male + one female base
- Sliders: height, shoulders, chest and waist, arms, legs. Allowed ranges and bone sets are in reports/art/body-own-1/UNDER3_proposal_hair_faces_body.md section (c). Test tool: tools/art/body_own_1/undersuit/slider_test.py. Sheet: BODY_SHAPE_sliders.jpg.
- My rule from now on: every garment is skinned to Mixamo bones only (no helper bones), with soft joint weights; run slider_test at the allowed ends (T + run) before delivery.
- Female base = second body on the same skeleton (hm08 female targets, same scripts). Torso and hip garments get refitted; gloves, boots, hats, pack and hair do not.

## UNDER-4 in progress (1 Jan 2027, after compaction)
- Work dir D:/Game Dev/art-out/body-own-1/us4; scripts tools/art/body_own_1/undersuit/{make_undersuit4,paint_undersuit4,fit_undersuit4,look_head4,make_hair2}.py (NOT committed yet).
- Head done: MH hm08 head reduced whole (1362 tris + eyeballs), ears welded 82 tris each, no face UV seam, no sharp edges, average_islands_scale; crack + pink rims + collar tooth fixed.
- Hair (make_hair2): messy 1598 tris, long tied 1470 (hair6.png); ragged lock alpha, cards from inside out, tail hangs on nape; needs two-sided + cut-out alpha in game.
- Still to do: crew/side part/slick back + beard (<=350 or leave out), two CC0 faces (old_lightskinned, middleage_darkskinned in art-out/body-own-1/src/mh_skins), face sheet + hair sheet (reports/art/body-own-1/UNDER4_a_face.jpg, UNDER4_b_hair.jpg), source-log row, commit, SendMessage Lead. Sliders already in a5b375f7a.
- UNDER-4 DELIVERED 1 Jan (commit 5e257dcb3): sheets reports/art/body-own-1/UNDER4_a_face.jpg + UNDER4_b_hair.jpg (jpgs now BLOCKED from git by a hook: keep on disk). Waiting for the Lead's verdict on the hair method; then crew/side part/slick back. Beard left out for now. Alt faces: UNDER_SKIN/UNDER_TEXDIR env on paint_undersuit4 + face_alt4.py.
- 1 Jan DIRECTOR APPROVED body-shape sliders AS IS ("i like the skeletal scale. It works. Just keep it at that."): five bone-scale sliders, allowed ranges from a5b375f7a; NO blend shapes, no heavier/leaner sculpt, no wider ranges. Rule: every garment skinned to Mixamo bones only and tested with slider_test.py at the allowed ends before delivery.
- 1 Jan LATER: slider approval WITHDRAWN ("Art please try again with right method. Forget what i approved."). slider_test.py stacked scale down each chain (forearm .72/1.32, shin .77/1.32, upper chest .70/1.48, neck .72/1.36). REDO: inherit_scale NONE on every child of a scaled bone (slider number = each bone's final size), shoulder joints stay put when chest grows (game bakes sizes into the mesh copy), fresh ranges by look, height shown .95/1.05 vs .92/1.08 (Coder 5 starts .95-1.05), answer: female base on v03 joint places - can it look right? Rule stays: garments Mixamo-bones only, tested at the ends.
- Slider v2 DONE (slider_test2.py, sheet_sliders2.py, BODY_SHAPE_sliders_v2.jpg on disk; proposal md (c) rewritten): allow height .92-1.08 (Coder starts .95-1.05), shoulders .80-1.25, chest .82-1.22 (shoulder joints fixed), arms .80-1.18, legs .82-1.18. Female: keep v03 joints + default height .95 / shoulders .85.
- Lead queue after sliders (1 Jan): NO new hair pieces until the director decides; (2) long tied hairline = soft irregular alpha cards thinning onto forehead/temples + raised locks + parting; (3) suit: navel + lower-back seam marks, shoulder caps, white zip tick on collar; (4) lips + eyelids (mouth pinched from front), a few more tris allowed.

## 2027-01-01 late: long tied v2 + UNDER-5 suit fixes (Art)
- Long tied v2 delivered (ac7dc9231), sheet reports/art/body-own-1/UNDER4_c_tied.jpg (disk only). Root cause was cards running the wrong way; now inside-out, strand-only texture, parting x=.032, 8 raised locks, 1,616 tris. Weak: small teeth at the edge, faint parting. Still NO new hair pieces until the director decides.
- UNDER-5 (c5db928ab): make_undersuit5 / paint_undersuit5 / fit_undersuit5 (+ suit_look4.py close-ups); work D:/Game Dev/art-out/body-own-1/us5, UnderSuit_v05.blend, PL_UnderSuit5_Skinned.fbx. Folds = fins from the reduction -> unfold() collapses edges > 100 deg; collar tick = throat poking through (neck tube scale .97 -> .88); caps teardrop + 6 mm clearance. Sheet UNDER5_a_suit.jpg (disk only). Pipeline: make5 -> paint5 -> fit5 (~3 min).
- Next in the Lead's queue: lips + eyelids on the head (mouth pinched from the front; more tris allowed), in the UNDER-5 scripts.

- UNDER-5 lips + lids done (same scripts, us5): 'keep' vertex group on lips/lids, inverted, weight x.003 (anything stronger starves the ears), dissolve 0.3 mm, group cleared before skinning (it tore the face on a head turn); lid margin 2.2 mm towards the eyeball, full depth in the corners; chin smoothed. Head 1,648 tris. Sheet UNDER5_b_face.jpg (disk only). Lead's queue is empty after this.

## 2027-01-01 night (Art seat)
- Director: no body sliders; character creation = head shape + hair style + suit colour (orange/red/blue/black) + gender. Long tied hair / lock-and-card method REJECTED.
- UNDER-6 neck + collar APPROVED by the director (do not soften the collar or change the shoulders): make/paint/fit_undersuit6.py, work us6, commit 7fbb2487d. Trapezius raised to v03's shoulder line, collar 8 mm under the jaw (ZT6 table), collar top half weighted up to .6 Head.
- Six face shapes: faces6.py (a08faaf8b) = shape keys face_broad/long/round/lean/old/asian on PL_UnderHead in us6/UnderSuit_v06_faces.blend; CC0 targets in art-out/body-2k-1/src/makehuman_t; skins painted per dir us6/tex_<skin> (UNDER_SKIN + UNDER_TEXDIR, paint takes ~5 min each). Sheets UNDER6_c/_d (disk only). Sent to the Lead, awaiting verdict.
- NEXT: hair three ways on one sheet with tris: (a) MakeHuman CC0 hair reduced (check licence lines, no AGPL), (b) solid sculpted PS2 hair (MGS2 ref) with baked strand texture + few fringe strips, (c) buzz/crop as scalp texture + thin shell. Then the female base on v03's skeleton.


## 2027-01-01 late night (Art seat): UNDER-7..11
- UNDER-7 verdict: PS2 smooth way picked, 128 px too low. UNDER-8 = face 5 at 256 px (paint_ps8.py, textures us6/tex_ps2h).
- UNDER-9/10/11 = a private head of the director. STRICT privacy: all work in D:/Game Dev/art-out/director-face-work (scan_work/ for the scan one), never in git, no upload, no AI tool; pictures go to the Lead only.
- UNDER-10 public part: uv7.py (8235ac664) re-lays PL_UnderHead UV for EVERY face: face island 207x235 px of 256, ~803 px/m (was ~475); old UV kept as UVMap_v06; blend art-out/body-own-1/us7/UnderSuit_v07_uv.blend. Faces 4/5/6 textures still need repainting on the new UV.
- Head mesh facts: eye openings are holes (28 boundary verts each) with separate 34-vert eyeballs; neck ring z 1.5.
- UNDER-11 (in progress): no eye hole (closed skin + painted eyes), lips painted exactly on the mouth loop (wire overlay), clean chin, clean hair (not a helmet, ~330 tris), ear seam speck. Also a short answer owed: how many faces can come from one base head.


2 Jan 2027 UNDER-12 (private, art-out only): director rejected UNDER-11 (painted eyes closed, face shape shifted). Rule: HIS FACE IS THE TRUTH, mesh goes to the scan, nothing painted. His eyes are OPEN narrow slits (old fit_scan.py skipped lids as "closed" = root cause). Refit u12/fit12.py with lid/lip/seam landmarks: face 0.73 mm mean (was 1.16). Bake 512 from scan, clean-up only. Hair cap 312 tris from scan surface, shared hairline.py (symmetric, min -20 deg). Picture UNDER12_a_scan_head_phone.jpg sent to Lead, waiting verdict.

## 2027-01-02 UNDER-14 + add-on (Art seat, private, art-out only)
- UNDER-14 delivered: eyes on own 64x32 UV islands (iris reads blue from cool photo ref4), hair cap 840 tris; Lead sent only the hair picture to the director.
- Director 2 Jan: head x0.92 APPROVED; hair needs MESH VOLUME, realistic texture (his or clean own/CC0), hairline read as crooked.
- Add-on done: x0.92 baked into PL_UnderHead (basis + face_scan) by Head weight, pivot (0,-.0243,1.5701) -> scan_work/UnderSuit_v15_scan.blend; suit untouched. Scan scaled the same in render_u15.
- Hair = u15/hair15.py (exec'd by render_u15.py): 1512 tris, offset along smoothed skin normals (radial offset dropped the fringe over the brow), curtain below the skull behind the ears, line: flat high forehead, -27 deg sideburn, -36 deg behind ears, -26 nape. Texture = own numpy strands x his scan hair colour.
- make_tex15 cleans dark scan hair under the new line (temple sides + above z 1.742 only; wider zones erased the brows). Pictures UNDER14_c_hairvolume_phone.jpg + UNDER14_d_body_phone.jpg sent to Lead. Weak: reads like a hood, no waves/sweep, greyish, small temple marks.

## UNDER-15 (2 Jan 2027, delivered to the Lead as one gate picture, private)
- Eyes: lids opened in the TEXTURE (eyes_photo.py OPEN 1.35: lid skin moved up/down, nothing painted), gaze level; whole eye patch desat .9 then one gain balance to his skin ring -> iris dark grey-brown, no blue. Eye island seam re-matched after PS2.
- PS2 pass in make_tex15 (PS2=1): per-island blur sigma 4, eyes/brows kept crisper, light flatten .87-1.15 (not on eye islands); hand brow mask BROW; temple/brow-tail band -> his forehead skin; side skin one even tone; smooth pull fill for unscanned texels.
- Hair (hair15.py; old copy hair15_pre_u15.py): NC 7 wave lumps (GROOVE 15 mm, S-bend), fringe swept to his left (+x flow + edge 7 deg lower on his left), sides end at SIDE_EL -5 deg, behind ear -21, nape -24, curtain only at the back, side boost .20, colour x[1.22,1.02,.82]x1.12 -> [.44,.33,.24], LUMPB light/dark lumps.
- Blend WITH hair: scan_work/UnderSuit_v15b_hair.blend (saved by render_u15 full run). Picture: director-face-work/UNDER15_gate_phone.jpg (phone16.py). Before set in u15/r_c.
- Weak, said to the Lead: hair still near a helmet from the front (his real hair is bigger + messier); fringe has no loose locks; ear only a tip; iris grey-brown not rich brown.

## MASK-1 (2 Jan 2027) — covered head, director: "I think i want to go mask route now"
- All bare-head work (scan head, hair, eyes, UNDER-10..15) PARKED and private; do not restore UNDER-10.
- Built three covers on us7 with head x0.92 applied (by Head weight, pivot = Head bone head): A suit hood + goggles + mouth panel (670 tris, tinted via T), B makeshift wrap + scarf + welding strip (570), C pilot hard helmet + visor + O2 mask + hose (744, over cap).
- Method: polar shell raycast onto the head, smoothed; lower rows horizontal neck rings; weights copied from the head skin under each vertex (B scarf blends to the collar's) → no collar gap on 60° turn + nod. Head skin mesh hidden under a cover (game needs a "cover worn" switch).
- One 256 set per option (A, T, R, M), procedural paint on baked pos/normal/id + Cycles AO. No normal map yet.
- Files: art-out/body-own-1/mask1 (Mask1_options.blend, tex/, r/, MASK1_gate_phone.jpg). Scripts tools/art/mask_1 (749c68244).
- Gate sent to the Lead; my pick C (only one not reading as a bald head from behind). Waiting for the verdict.
- MASK-1 CHANGED (Lead, 2 Jan): A/B/C dropped. Director's three ref shapes (art-out/mask-ref-1, other people's pictures: shape + coverage only, never in git) made ours: 1 full fabric cover + insect goggles + breathing panel (668 tris, pale and suit tint), 2 forged steel dome to the nose bridge, eyes in shadow, NO fins (director: "Remove the tall fin") (360), 3 black brow+eye shell + knit cap (540). Bare skin = face 5 (face_old key, us6/tex_ps2h on UVMap_v06); face 5 eyes z 1.671-1.696 after x0.92.
- Scripts make/render/phone_mask1b.py; work art-out/body-own-1/mask1b; gate MASK1b_gate_phone.jpg sent to the Lead; my pick 2 (steel dome). Waiting.

- 2 Jan 2027 MASK-2 (director ref 4, knit balaclava + goggle band, suit-colour knit): built as tools/art/mask_1/make_mask2.py + render_mask2.py + phone_mask2.py (reuse make_mask1.py library). Joins a tucked 656 / b flared 736 / c rolled 776 tris, 256 set incl. tangent normal map (bake_tan). Gate art-out/body-own-1/mask2/MASK2_gate_phone.jpg sent to Lead; my pick join a; weak: rib reads as stripes, orange knit melts into suit from behind (dark knit reads). MASK-1b options parked, no cloth pass.

- 2 Jan 2027 MASK-3 (director verdict: knit balaclava + goggles IS the head cover, join a tucked inside, knit in suit colour liked, goggles fixed to ref 4 measured proportions, balaclava colour separate from suit). tools/art/mask_1/make_mask3.py + render_mask3.py + phone_mask3.py. Two parts: PL_Balaclava_01 (HEAD.BALACLAVA.KNIT_01, 552 tris, own MULTIPLY node "BalaclavaTint") + PL_Goggles_01 (EYES.GOGGLES.BAND_01, 416 tris, 100% Head bone); per player. Gate art-out/body-own-1/mask3/MASK3_gate_phone.jpg to Lead. Darker-knit advice was overruled: do not argue it again.

- 2 Jan 2027 MASK-3b (Lead pass while director looks at MASK-3): lens frames wrap 18 deg + tip 4, rings cast along the frame axis onto a thick band (rim 3.6 mm proud nose side, 2.2 temple), dark glass with crisp rime ring + 2 scratches + painted sky band, goggles normal map, crown rows redistributed. 956 tris (552 + 404). make_mask3b.py / render_mask3b.py / phone_mask3b.py; gate art-out/body-own-1/mask3b/MASK3b_gate_phone.jpg. A flat lens plane was tried and rejected (deep plate walls).

- 2 Jan 2027 MASK-3c: director said MASK-3 goggles "Too big. Alot smaller"; ref 4 now gives only the idea (band, two lenses, studs), do NOT tune to its fractions again. Size ladder S/M/L (Lead fractions of head width: lens .24/.28/.32, band .36/.42/.48, gap .12/.11/.10) built with the MASK-3b finish: make_mask3c.py/render_mask3c.py/phone_mask3c.py, gate art-out/body-own-1/mask3c/MASK3c_gate_phone.jpg. My pick M.

- 2 Jan 2027 MASK-3d FINAL: director "I like M"; head cover shape LOCKED (knit balaclava, M band, tucked in collar, suit colour default + own BalaclavaTint). Finish: rim 16 sides, goggles 512, crown rib fades, deeper uneven rib (256 kept). 1012 tris (552 + 460). Handover on disk art-out/body-own-1/mask3d/handover/ (2 FBX + tex + facts json + note); note also in ArtSource/Characters/HeadCover/HANDOVER_MASK3d.md. Scripts make/render/phone/export_mask3d.py.

- 2 Jan 2027 MASK-3e: director "goggle frost too even" -> one-sided uneven frost (bottom + outer low corner, clear under brow, fingers, specks, breath fog on his right lens, crystals on a scratch, lenses differ), glass UVs scaled 2.6x before packing. Only goggles texture changed. Handover now art-out/body-own-1/mask3e/handover/ (export_mask3d.py reused). Scripts make/render/phone_mask3e.py.
