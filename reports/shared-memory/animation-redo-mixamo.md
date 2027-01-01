---
name: animation-redo-mixamo
description: 12-20 DECIDED - all player animation redone from Mixamo; mannequin body rebuilt from the low-poly human the director sent as the base; nothing today is good enough
metadata:
  type: project
---

Director, 20 Dec 2026 morning, after seeing the rifle stills (hands open, rifle not held):

- The Lead's plan (Mixamo rifle set retargeted onto the grey mannequin, our speeds kept, left hand pinned to the gun, built in the animation playground first, then the shared default for siege and one world): **YES**.
- "I want all animation redone. Nothing is good enough right now. Every animation is just a distraction at this point." So not only the rifle hold: every player clip.
- "Fix the 3D model of the mannequin. I think it needs to be from the 3D low poly human I sent you, as the base." FOUND 12-20: it was a link, https://www.cgtrader.com/free-3d-models/character/man/male-and-female-low-poly-base-mesh-ps1-style-3d-model (CGTrader, by hikkigami890, free, Royalty Free License "no AI", BLEND 313 KB + FBX/OBJ, rigged, male 242 polys / female 264, upper arms/hands/feet separate, no textures). Not downloaded yet: not in the repo.
- He asked the Lead to download the Mixamo clips for him. Mixamo needs an Adobe sign-in; the Lead may drive the browser only after he signs in himself.

**Why:** the body sits in the middle of the screen all game; bad motion distracts from everything else ([[first-raid-verdict-12-20]], mannequin liked because it is not distracting).
**How to apply:** keep the plain grey look. Lead's proposed order (his to change): rifle + locomotion first, then actions (reload, climb, fall, hit, death), then carrying/building, which Mixamo covers poorly. Shared settings, never siege-only ([[playground-standard]]). See [[character-motion-heavy-loaded]] for the wanted weight.

12-20: director confirmed the order (rifle + movement, then actions, then carrying/building) and said yes to downloading the base mesh. CGTrader's Download button asks for a login (Google / Facebook / email): the Lead cannot sign in, waiting for him to sign in in the browser pane (tab is open on the model page).

12-20 browser pane limits found: CGTrader signed in and the download page lists Base Meshes.zip (313 KB), Male.fbx (90 KB), Female.fbx, OBJs, but clicking the download arrow in the browser pane saves NO file (request aborted, nothing in Downloads). mixamo.com navigation in the pane was denied. So downloads need the director's own click, or Claude in Chrome if he agrees.

12-20 DONE via Claude in Chrome (director allowed it, Google account of his work email): base mesh downloaded and unpacked to ArtSource/Characters/BaseMesh/source_cgtrader/ (Male/Female .blend, FBX, OBJ + SOURCE.md). Mixamo is signed in in his Chrome (Adobe via Google). Chrome saves downloads to C:/Users/User/Downloads; the browser pane cannot. Next: Art preps the male mesh for Mixamo's auto-rigger (one joined mesh, T-pose, OBJ/FBX), Lead uploads it and downloads the clips "with skin" once, then "without skin".

12-20 DONE: Art delivered Mannequin_v02 (2c91507b; 604 tris, one closed mesh, mitten hand + thumb, thinner than v01). Lead rigged it in Mixamo (skeleton "2 Chain Fingers (41)", FROZEN) and downloaded the rigged T-pose body + the 49-clip rifle pack into ArtSource/Characters/BaseMesh/v01/mixamo/ (README there). Still to fetch: reload, fire, hits, climb, fall, dive, carry/drag/build. Still to do: Art splits the rigged body into hide zones; a coder builds the new set in the animation playground. Art's licence flag: base mesh is "no AI"; Lead read it as no AI-training use, auto-rigging is not that; told the director.

## Bench verdict 12-20 (director played Survival_AnimMix)
"In general I love it a lot more... This is the final method." Mixamo + the v03 body is the way for all player animation.
His comments:
- Left hand: the rifle's fore-end must SIT ON THE PALM (palm up under the handguard, fingers wrapped up the far side; he sent a photo). Current hold is wrong.
- Aim: 0% when the right mouse button is up, locks to 100% when it is pressed. (Lead reads this as the behaviour he wants kept/made exact.)
- Fast camera spin past 180 degrees: the torso follows at once, twists past the back and flips to the other side. No human can; must be limited.
- Dodge looks like the body just rotates to lie down; wants a real Mixamo dodge/roll clip.
- Asked for: climbing with and without a gun in hand; bare-hand set, axe, hauling, picking up rocks.

## Climbing with the rifle (director 12-20)
The gun stays IN THE HAND while climbing: held flat against the surface the hand pushes on, no shooting during the climb. If that proves hard, fallback = rifle on the back. (Axe / carrying: not answered yet.)

## Left hand, second rejection (12-20)
After the 1d stills: "still not correct. The palm should face up and low enough that the thumb can be on the other side." = hand fully UNDER the handguard, handguard resting in the palm, thumb up the near side, fingers up the far side (U cup). I passed 1d too early on this point: check the thumb is on the opposite side to the fingers before showing him.

## Left hand, his drawing (12-20)
He drew over Art's Grip_L_cup front still (ArtSource/Characters/BaseMesh/v03_zones/hand_poses/review/director_cup_drawing_12-20.png): a TIGHT U. Palm flat against the bottom face; fingers straight up touching the far face, bent over the top edge; thumb straight up touching the near face. No gaps, no leaning out. Also asked for a faster dodge (roll).
Second drawing (near side, review/director_thumb_drawing_12-20.jpg): the thumb is a short post lying ON the near face, rising from the bottom edge to about mid-height, set toward the muzzle side of the palm; not standing off, not above the top.

## Rifle on the back (director 12-20, DECIDED)
Rifle goes on the back when using the axe and when carrying. Climbing: rifle stays in the hand (flat on the surface).

## Dodge (director 12-20, DECIDED)
The normal forward dodge always uses the RUNNING roll clip, also from standing; it reads more natural. Its speed gets tuned by him in Play.

## Left hand pose accepted (12-20)
Art's Grip_L_cup v2 (4a6f8de7) beside his drawing: "the finger straight up over is acceptable." Pose final: fingers stand straight past the top, handguard stays 46 x 50 mm, no slimmer-handguard rule.

## Play verdict on 4ec00c79 (12-20)
- Dodge DECIDED: every direction uses the same running roll; side rolls removed. He asked whether diagonal rolls travel less (being measured).
- Climb clips: "all okay. Very nice." Likes climb up / climb down a lot. Worry: the exits. Box climb ends lying on the box; after a descent the blend into the next animation must be really good.
- Later (not now): wall climbing as a real mechanic with these clips; climbing costs stamina.
- Crouch DECIDED (12-20): crouch is clearly slower than walking (the quiet, careful move); its speed follows the crouch clip's natural step speed, which also cures the foot slide.

**12-22 bench eye (climbs):** (1) Climb To Top: right hand grabs air at the last move. (2) Camera and climb animation move separately; camera must follow the character. (3) Worry: climbs feel long and cannot be interrupted; dying while locked in an animation feels unfair. (4) Free hang: legs pop for a few ms at the end. Ordered as ANIM-1m from Coder 5; Lead rule to TRY for (3): let go any time before over the top, cut the tail by move/dodge once feet are planted, max ~1.2 s locked. Crouch + dodge not yet commented.

**12-22 bench eye 2 (DECIDED by director):** (1) gun put away during free hang / wall up / wall down / climb to top (box keeps it). (2) Climb to top right hand still hovers -> use Braced Hang To Crouch + Crouch To Stand as the one shared top-out for tall climbs. (3) "The animation is working already, I need to see how it works in real terrain": update the playground so he can traverse it (ledge detection on real shapes, no bench keys). Ordered as ANIM-1q + ANIM-2 from Coder 5. Lead agreed with all three.

**12-22:** director: "our map will be full of sloped tops, we need a way for it too" -> sloped tops are in scope of ANIM-2 (top = anything the walker can stand on; edge = crest; per-hand/per-foot IK). Steep-but-not-wall slopes (walk limit to ~70 deg) = possible scramble move, to be measured and put to him, not built.

**25 Dec, director:** "Please fix axe chopping too. Animation is really bad. Try mixamo ?" Ordered to Coder 5: both cuts (sideways into a standing tree, overhead into lying wood) redone with Mixamo clips, hit frame + damage timing unchanged, clips to the Lead first. Coder 2 stops polishing the old procedural swing (AXE-1 superseded).

**2 Jan 2027 (director): "you owe me the normal walk with no rifle held. Currently the player walk 45 degree"** = unarmed he still walks in the rifle set, body turned ~45 degrees. Job WALK-UNARMED-1 ordered at Coder 5 (plain walk/jog/sprint set when nothing two-handed is held, per player, behind a switch).
**1 Jan ~14:45, Coder 5 fixed it:** cause = with no rifle he played the RIFLE clips (not the aim layer). Switch anim.plain_walk: walk 4 deg off (was 39), jog 1 (was 50); check passes on and off; on 276ea3144, pushed 59675c6dd branch survival/walk-unarmed-2. Clip for the director still owed (needs a Unity slot). Joint-17 hand-in.
**1 Jan 2027, verdict on the unarmed walk clip (59675c6dd):** "walk cycle- can we try hunching forward alittle bit. But overall i think it is okay". Ordered at Coder 5: a forward hunch on the unarmed walk/run as a tunable value behind the same switch, clip with two strengths.
