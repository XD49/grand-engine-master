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
