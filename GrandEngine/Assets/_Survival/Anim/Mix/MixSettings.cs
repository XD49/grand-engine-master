using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-1 (director 12-20, all player animation redone from Mixamo): the numbers of the new body. The clip table is measured by
    // MixImport (each clip's own ground speed and length); the rest are the feel numbers the bench's sliders change on a Play copy.
    [System.Serializable]
    public sealed class LedgeRules
    {
        [Tooltip("A wall is looked for this far ahead of him, m; he may face it up to this many degrees off")] public float reach = 0.9f, faceTurnDeg = 50f;
        [Tooltip("A face steeper than this is a wall, deg; 0 = the move rules' hands top (steeper than he may go on hands)")] public float wallFromDeg = 75f; // ANIM-2b: bare hands. A face between the hands top and this is refused (the gear free-climb band), not climbed with clips made for 90 degrees
        [Tooltip("A top steeper than this is no top, deg; 0 = the move rules' hands top (the walker may be there: walk or hands)")] public float topMaxDeg = 0f;
        [Tooltip("Ledge heights over his feet, m: lower than the first the walker steps it; higher than the second is refused")] public float minHeight = 0.35f, maxHeight = 3.2f;
        [Tooltip("The top must go on this far past its crest, m; and have this much room over it for the crouch, m")] public float minDepth = 0.4f, headroom = 1.2f;
        [Tooltip("The top must be there this far to each side of the middle too, m (one hand's place). 0 = not asked. A crate's corner: one hand held the air")] public float handRoom = 0.24f;
        [Tooltip("2c. 'climb wall up' needs a face under its top: within this far behind the edge, at 6 in 10 of the heights looked at, m. 0 = not asked (a wing plate was climbed against air)")] public float wallUnder = 0.45f; [Tooltip("2c. No cut is on offer while the surface under his feet is within this, m, of the ground the climb began on (S still asks for it)")] public float cutStartBand = 0.2f;
        [Tooltip("2c. On ground: refuse a climb whose top would slide him back off (the walker's own fall-line rule, firm snow)")] public bool holdCheck = true; [Tooltip("2c. Refused when the place he would stand on the top is this much lower than its edge, m")] public float standDrop = 0.3f;
        [Tooltip("Height bands, m: the box clip under the first, Climbing To Top under the second, the free hang under the third, the wall climb over it")] public float boxTo = 0.85f, topTo = 1.9f, hangTo = 2.6f; [Tooltip("ANIM-3. A top under this, m, is no climb: Space is the normal jump, lifted to the top plus jumpClearM, and with no move key he is carried onto it at jumpPushMs, m/s (0 = the old low step clips, under boxTo)")] public float jumpTo = 0.7f, jumpClearM = 0.2f, jumpPushMs = 2.2f; [Tooltip("ANIM-3. The climb down starts by itself, no key, when he walks straight at an edge: the first ground he could stand on is this far or more under his feet, m (0 = never; the fall rules hurt nothing under 1.5 m, 10 health at 2 m). Coder 6 reads the same value")] public float downFromM = 1.5f, mantleMinS = 1.0f /* ANIM-3: a held move key cuts the mantle no sooner than this, s */, downFallTopDeg = 20f /* ANIM-3: the hang and fall only where the top he stands on is no steeper than this, deg */, downSeeM = 12f /* ANIM-3: over downMax and up to this, m, he turns round on the edge, hangs and lets go: the rest is a real fall (0 = refused, as before) */, downRateTall = 1.15f /* at downMax; from hangTo up the rate goes from downRate to this */, downRate = 1.5f /* ANIM-3: the climb down plays this much faster */, downClearM = 1.5f /* ANIM-3: the walk begins no climb down where anything stands within this far out from the edge, under it (a gap) */, downOutS = 0.2f /* ANIM-3: going down, the keys are back this long after his feet are down (0 = the clip plays out) */, downCancelBlendS = 0.25f, downCancelS = 0.25f /* ANIM-3: Space in the first this many seconds of the climb-down clip the walk began drops it for a jump */; [Tooltip("ANIM-3. ...his move key is within this of straight out over the edge, deg; held this long, s; the edge this near, m")] public float downAtDeg = 30f, downHoldS = 0.2f, downNearM = 0.45f; [Tooltip("ANIM-3. A top from topTo to hangTo, from the ground: Space is the normal jump and he takes the edge by himself in the air (off = the old dead hang, climb freehang)")] public bool catchJump = true; [Tooltip("ANIM-3. In the air the mantle takes an edge up to this over his feet, m (the clip is made for 2.09); the catch after the jump comes when the edge is this far over his feet, m, or at the top of the jump")] public float airTopTo = 2.15f, catchAtM = 1.75f; [Tooltip("ANIM-3. ...only tops under this, m (higher: the old hang to hangTo, then the wall climb)")] public float catchTo = 2.5f;
        [Tooltip("The blend from where he stands to where the clip wants him, s (longer when he is further from the wall: 1 s per this many m)")] public float startS = 0.3f, startSpeed = 2.2f;
        [Tooltip("ANIM-3 (director 12-23: his back to a wall, S held, Space: he whipped round and climbed it. 'I think the character should turn around smoothly instead'). A wall more than faceDeg off where his body looks: he stands and turns to it first, half a turn in turnRoundS, s (less for less, never under turnMinS), then the climb. Up there he turns back to the view in turnBackS, s. In the air there is no time for it: only what he faces")] public float faceDeg = 60f, turnRoundS = 0.4f, turnMinS = 0.15f, turnBackS = 1.1f;
        [Tooltip("... walking backward off an edge his back is to the drop already: the climb down begins at this second of the turn-round clip, past its turn, blended in this long, s, at this speed (1 = as made). Backward or sideways the view stays the player's")] public float downBackFromS = 1.05f, downBackFadeS = 0.55f, downBackRate = 1f;
        [Tooltip("ANIM-3. A low step (the box clip, under boxTo): the clips play this much faster (0 = the old way: he is taken back to the clip's start place first); the box clip begins at this second of it; its body is then this far behind his feet, m; blended in over this long, s. Middle climbs (Climbing To Top, under topTo) play this much faster")] public float quickRate = 2f, quickFromS = 0.3f, quickBodyBack = 0f, quickFadeS = 0.4f, mantleRate = 1.1f;
        [Tooltip("ANIM-3. The mantle (boxTo to topTo): the run-up clip 'climb low b' from this second of it (both hands on the edge; 0 = the old Climbing To Top chain), blended in this long, handed back this long before its end, s")] public float mantleFromS = 1.85f, mantleFadeS = 0.4f, mantleCutS = 0.75f;
        [Tooltip("ANIM-3. The mantle's feet on the real top (a tilted top is higher or lower than the clip's flat one): the right foot is held on it between these seconds of the clip, the left from this second on")] public Vector2 mantlePinR = new Vector2(2.62f, 2.92f); public float mantlePinL = 2.95f;
        [Tooltip("ANIM-3. The low step (under boxTo): a jump up onto the top by 'climb hop', from this second of it (0 = the box clip), blended in this long, played this much faster; he is carried onto the top between these seconds of the clip, to stand this far in from the edge, m")] public float hopFromS = 0.25f, hopFadeS = 0.2f, hopRate = 1.2f, hopIn = 0.2f; public Vector2 hopCarryS = new Vector2(0.52f, 0.83f); [Tooltip("ANIM-3. On the low step his arms and chest hold the rifle this much (0 = the clip's arms, thrown over his head)")] [Range(0f, 1f)] public float hopArms = 1f;
        [Tooltip("A height between two clips. The box and the climb down begin with his feet on the ground: the clip is carried by the difference from this to this second of it (the others begin on the wall: the blend to the clip carries it)")] public Vector2 boxShift = new Vector2(0.2f, 0.85f), downShift = new Vector2(0.65f, 1.2f), fallShift = new Vector2(0.4f, 0.78f);
        [Tooltip("Snow: a hand goes down through loose snow to what is firm, at most this deep, m")] public float handSink = 0.25f;
        [Tooltip("Going down, m: a drop lower than the first is walked off; up to the second he climbs down; up to the third he hangs and drops; higher is refused")] public float downMin = 0.5f, downClimbTo = 1.3f, downMax = 3.2f;
        [Tooltip("Going down by the hang: the blend from standing on the edge to hanging under it, s (no clip turns him round on an edge yet)")] public float downHangS = 0.6f, hangHandsY = 2.52f;
        [Tooltip("ANIM-2b. Going down by Drop To Freehang (he turns round on the edge): from this drop, m, he hangs free and lets go by Freehang Drop; lower, his legs would be in the floor: the turn is cut at the second, s, and the braced drop takes over, blended the third, s, from the fourth, s, of it")] public float hangFreeFrom = 2.3f, hangTurnCutS = 1.15f, hangToBracedS = 0.25f, hangBracedFrom = 0.15f;
        [Tooltip("ANIM-2b. ... the free hang is left this long before the turn clip's end (its tail is the swing), s; the release blends in this long, s; its fall carries the extra height from this to this second of it")] public float hangTailCutS = 0.5f, hangDropBlendS = 0.2f; public Vector2 hangFallShift = new Vector2(0.25f, 0.62f);
        [Tooltip("2c2. On: the braced drop turns him in the air so he lands facing away from the wall (under a wall of 2 m or more the camera is then squeezed against it). Off: he lands facing the wall")] public bool hangLandOut = false;
        [Tooltip("Hands on the ground: the state comes in over this many degrees under the move rules' hands-from angle; and this fast, s")] public float handsBlendDeg = 6f, handsS = 0.25f;
            [Tooltip("2f: he slides down a face of a shape that is this much steeper than the hands top, deg (0 = off)")] public float steepSlideOverDeg = 2f;
        [Tooltip("ANIM-3 (director 12-23: 'jump from one ground to another ledge and catch'). A jump that falls short: coming down, moving toward an edge and facing it within gapFaceDeg, he takes it by himself, no key, when it is between gapFromM (his waist) and gapToM (his full reach) over his feet and within gapArmM of his shoulders")] public float hangAwayM = 0.2f, hangAwayS = 0.35f; /* let go of a hang: he drifts this far off the wall, m, in this long, s */ public bool gapCatch = true; public float gapFaceDeg = 45f, gapFromM = 1f, gapToM = 2.15f, gapArmM = 0.8f;
        [Tooltip("... not where the ground under him is less than this under the edge, m (his legs would be in it: he lands and climbs); not falling faster than this, m/s")] public float gapClearM = 1.9f, gapMaxMs = 12f, gapBrakeS = 0.06f; [Tooltip("ANIM-4. W let go this soon after the catch still means the hang, s")] public float gapLetGoS = 0.25f; [Tooltip("ANIM-4. On the mantle a toe further out to the side of the hips than this, m, shows only this share of the rest (1 = the clip)")] public float mantleLegM = 0.35f, mantleLegShare = 0.4f;
        [Tooltip("... W held through the catch: he goes straight up by the mantle, one flow. Not held: he hangs by his hands (the free hang clip) till W or Space pulls him up by the same mantle, from this second of it, blended in this long, s; S or Left Ctrl lets go")] public float hangPullFromS = 1.6f, hangPullFadeS = 0.35f; [Tooltip("The hang costs this much stamina a second (0 = nothing); at none left he lets go")] public float hangStaminaS = 0f;
        [Tooltip("Space with no ledge: a second tap within this is the dive, s")] public float tapS = 0.4f; [Tooltip("ANIM-3. Space in the air at an edge within reach: he climbs it")] public bool airCatch = true; [Tooltip("ANIM-3. The hands state (all fours on steep ground) is shown. Off = never: he stays on his feet in the walk clips; the move rules' own hands speed is MoveSettings climb.handsFromDeg (0 = none)")] public bool handsState = true;
    }
    [CreateAssetMenu(menuName = "Survival/Mix (ANIM-1) settings")]
    public sealed class MixSettings : ScriptableObject
    {
        /// <summary>The set his body will copy, told by PlayerRig.Build: the balance sheet is read before he has a body, so its numbers go here</summary>
        [System.NonSerialized] public static MixSettings Source;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetSource() => Source = null;

        [System.Serializable] public sealed class Clip { public string name; public float vx, vz, length; public float Speed => Mathf.Sqrt(vx * vx + vz * vz); }

        public GameObject body;                       // Mannequin_v03.prefab (Humanoid; only the 41 bones are read, so the mesh may change)
        public List<Clip> clips = new List<Clip>();   // measured: the body's speed over the ground in its own frame, m/s, and the clip's length, s

        [Header("Stride")]
        [Tooltip("Playback may slow to this and speed to this to keep the feet on the ground")] public float minRate = 0.55f;
        public float maxRate = 1.35f;
        [Tooltip("The walk clip alone is kept up to this playback (quicker steps) before the run blends in; the blend eases back to 1 at the run")] public float walkStretch = 1.2f;
        [Tooltip("Direction and gait follow the real velocity with these time constants, s")] public float dirSmoothS = 0.10f, gaitSmoothS = 0.18f;
        [Tooltip("Moving from this speed, m/s")] public float moveFrom = 0.15f;
        [Tooltip("Cross-fades, s")] public float fadeS = 0.2f;

        [Header("Facing")]
        [Tooltip("The body turns to the aim this fast while it moves, deg/s")] public float faceDegS = 540f;
        [Tooltip("Standing: the feet stay till the aim is this far round, deg; then a turn step")] public float turnAtDeg = 55f;
        [Tooltip("Standing twisted more than this, deg, for this long, s: a turn step squares the feet up")] public float settleDeg = 18f, settleS = 0.7f;
        [Tooltip("A turn step lasts this share of its clip")] public float turnShare = 0.75f;
        [Tooltip("Standing twist: this share of the angle goes into the spine")] public float twistShare = 1f;

        [Header("Aim")]
        [Tooltip("Share of the camera pitch on spine, chest, upper chest")] public float pitchSpine = 0.25f, pitchChest = 0.35f, pitchUpper = 0.4f;
        [Tooltip("Share of the pitch the body takes when not aiming (rifle at the ready)")] public float pitchRelaxed = 0f;
        [Tooltip("Aiming (RMB): the upper body takes the aiming pose by this much while moving")] public float aimLayer = 1f;
        [Tooltip("Aim in and out, s")] public float aimS = 0.12f;
        [Tooltip("Not aiming (RMB up): share of the standing twist the spine takes. 0 = the torso does not follow the camera")] public float twistRelaxed = 0f;
        [Tooltip("ANIM-1d: the spine never twists more than this against the hips, deg; past it the body turns (at 'body turns to the aim, deg/s') and the gun lags")] public float twistMax = 70f;
        [Header("Left hand (ANIM-1d: the fore-end sits on the palm)")]
        [Tooltip("1 = palm up under the handguard (socket on the rifle); 0 = the older place from the clip's hand")] public bool leftSocket = true;
        [Tooltip("The socket along the rifle from the grip, m (at rifle length 0.9)")] public float leftAlong = 0.30f;
        [Tooltip("The first knuckle sits this far to the far side of the rifle's middle, m")] public float leftAcross = 0.030f;
        [Tooltip("...and this far under the handguard's underside, m")] public float leftGap = 0.012f;
        [Tooltip("The fingers point across the rifle, turned this much toward the muzzle, deg")] public float leftFingerYaw = 35f;
        [Tooltip("The palm rolls about the rifle's line, deg (+ tips the far side up)")] public float leftRoll = 0f;
        [Tooltip("The left elbow is swung under the gun by this share")] public float elbowDown = 1f;
        [Header("Left hand (ANIM-1f: the U cup, Art's Grip_L_cup)")]
        [Tooltip("1 = the cup: handguard's bottom on the middle of the palm, fingers up the far side, thumb up the near side; 0 = ANIM-1d's place")] public bool leftCup = true;
        [Tooltip("The joint the fingers fold at stands this far outside the handguard's far face, m (half the finger's thickness)")] public float cupFoldOut = 0.005f;
        [Tooltip("ANIM-1h: the finger block is stood straight up the far face by this share (0 = Art's pose as the hand frame leaves it, leaning out)")] public float cupFingerUp = 1f;
        [Tooltip("...then leaned in over the handguard by this much, deg")] public float cupFingerIn = 0f;
        [Tooltip("...and this far under the handguard's bottom face, m (the palm's thickness over its bones)")] public float cupUnder = 0.012f;
        [Tooltip("The handguard lies turned this much across the hand, deg (16.5 lays the thumb of Art's v2 flat along the near face: this hand frame points between the index and thumb roots, not along the arm)")] public float cupYaw = 16.5f;
        [Tooltip("ANIM-1g: the cup's thumb is closed onto the near face by this share (0 = Art's pose as it is, the default since Art's v2 lays the thumb on the face)")] public float cupThumb = 0f;
        [Tooltip("...its tip bone ends this far off the near face, m (half the thumb's thickness, so the skin touches and does not sink in)")] public float cupThumbOff = 0.009f;
        [Tooltip("1 = the two thumb joints after the base are also turned onto the face (the thumb stands straight up it); 0 = the base alone, Art's bend kept")] public float cupThumbJoints = 1f;

        [Header("Rifle (measured from the aiming pose by MixImport)")]
        public Vector3 gripPos; public Quaternion gripRot = Quaternion.identity;   // the rifle in the right hand's frame
        public Vector3 leftPos; public Quaternion leftRot = Quaternion.identity;   // the left wrist in the rifle's frame
        [Tooltip("Left hand held on the fore-end by this much")] public float leftHand = 1f;
        public float rifleLength = 0.9f;
        [Tooltip("Art's finger poses over the clips' open hands: 0 the clip's own fingers, 1 the grip (rifle) or relaxed (no rifle) pose")] public float handPose = 1f;
        [Tooltip("Fingers close and open in, s")] public float gripS = 0.15f;
        [Tooltip("The left wrist's place is lowered by this under the fore-end, m (the cupped fingers must not sink into it)")] public float leftDown = 0f;
        [Tooltip("Aiming: the spine turns by this, deg, so the rifle's line is on the aim (the pose stands bladed)")] public float aimYawFix;

        [Tooltip("The thumbs are set on their bones (Humanoid cannot reach Art's thumb angles): share")] public float thumbDirect = 1f;
        [Tooltip("The left thumb is laid up the side of the fore-end: share")] public float leftThumbUp = 1f;
        public Quaternion[] thumbGripL = new Quaternion[0], thumbRelaxL = new Quaternion[0], thumbGripR = new Quaternion[0], thumbRelaxR = new Quaternion[0]; // Art's thumb joints (local), read by MixImport
        [Tooltip("Not aiming: the spine turns by this share of restYawFix so the rifle at the ready points along the view")] public float restYawShare = 0.85f;
        public float restYawFix; // measured from the idle pose by MixImport, deg

        [Header("Feet (ANIM-1c: the planted-foot lock and the ground under each foot)")]
        public bool lockFeet = true;
        [Tooltip("The toe counts as down while it is within this of its lowest height in the clip, m")] public float plantBand = 0.035f;
        [Tooltip("...and while it moves over the ground slower than this share of the body's speed")] public float plantSpeedShare = 0.45f;
        [Tooltip("...or slower than this, m/s")] public float plantSpeedMin = 0.35f;
        [Tooltip("Release if the clip's toe gets this far from the held one, m")] public float lockReleaseDist = 0.25f;
        [Tooltip("A released foot blends back onto the clip in, s")] public float lockBlendOut = 0.12f;
        [Tooltip("Crouched: the down band and the slow speed are this many times wider")] public float crouchLockLoose = 2f;
        [Tooltip("ANIM-1j. Crouched: a held foot may be this many times further from the clip's toe before it is let go (the bent legs have the reach)")] public float crouchLockReach = 1f;
        [Tooltip("ANIM-1m. Climbs: a hand the clip holds still off the surface is planted on our ledge (off = the clip's bare hands)")] public bool climbHands = true;
        [Tooltip("ANIM-1m. A raised hand that the climb clip holds still off the surface (the clip was made for a hold that our ledge does not have) is planted on the ledge's top, edge or face while the arm can reach it; blended in and out over this long, s")] public float climbHandS = 0.15f;
        [Tooltip("2c. On real ground the clip's flat block is tilted to the top found (pitch and roll): near the top's height the hands ride the difference")] public bool climbTopTilt = true; [Tooltip("2c. A planted hand keeps its hold through a change of clip")] public bool climbHoldInJoin = true; [Tooltip("2c. A pinned foot's knee keeps the side the clip has it on")] public bool climbKneeKeep = true; [Tooltip("2c. The hips rise for a foot pinned above the clip's floor")] public bool climbHipsUp = true;
        [Header("ANIM-2: hands on the ground (the move rules' hands band): the all-fours loops")]
        [Tooltip("Set by the import: the three crawl clips are in the set (crawl run, crawl, crawl back)")] public bool handsClips;
        [Tooltip("WALK-UNARMED-1. Set by the import: the plain walk, run and idle are in the set (no rifle in his hands)")] public bool plainClips;
        [Tooltip("WALK-UNARMED-1. 1 = with the rifle on his back he walks, runs and stands in the plain set; 0 = the rifle set always, as before")] [Range(0f, 1f)] public float plainWalk = 1f;
        [Tooltip("HUNCH-1. In the plain set (standing, walking, running) his upper body leans forward by this, deg: from the hips and the upper back, shoulders rounded, head a little down. 0 = upright as the clips are. Feet and stride are not touched")] [Range(0f, 25f)] public float hunchDeg;
        [Tooltip("HUNCH-1. The share of that lean he keeps with the rifle in his hands and not aimed. 0 = none")] [Range(0f, 1f)] public float hunchWithRifle;
        [Tooltip("The clips' own speeds, m/s (read by the import): the loop's rate follows the walker's speed over these")] public float handsRunSpeed = 1.5f, handsCrawlSpeed = 0.6f, handsBackSpeed = 0.5f;
        [Tooltip("The forward loop: on = 'crawl run' (hands and feet, knees off the ground), off = 'crawl' (hands and knees)")] public bool handsRun = true;
        [Tooltip("Share of the ground's slope along his facing the body is tilted by on his hands (1 = hands and feet lie on the slope)")] [Range(0f, 1f)] public float handsPitch = 1f;
        [Tooltip("The loop's rate limits (walker speed / clip speed)")] public float handsRateMin = 0.1f, handsRateMax = 1.6f;
        [Tooltip("ANIM-2b. On his hands the rifle lies across his back (upright it stuck out over his head): where it sits behind the chest (x right, y up the line of his back from the chest, z forward, m); how far the barrel leans from that line, deg")] public Vector3 stowCrawlPos = new Vector3(0f, -0.22f, -0.15f); public float stowCrawlLean = 35f;
        [Tooltip("How far a hand or foot is moved up or down onto the real ground on his hands, m at most")] public float handsReach = 0.3f;
        // ANIM-2d: the scramble made proper. One state with a way in and a way out (it does not sit half-way on a 40 degree slope); each hand and foot is held where it came down for its stance and steps in its swing
        [System.Serializable] public sealed class HandsStance { public string clip; public float speed; /* the loop's own ground speed, m/s: how fast its limbs go back under him while they are down */ public Vector2[] win = new Vector2[4]; public float[] low = new float[4]; } // per limb (left hand, right hand, left toe, right toe): x = where its stance begins in the loop (0..1), y = the share of the loop it lasts; low = its height over the clip's ground while down, m
        [Tooltip("Read by the import from the three crawl clips: when each hand and foot is down")] public List<HandsStance> handsStance = new List<HandsStance>();
        [Tooltip("He goes down onto his hands when the slope's hands share reaches the first, and stands up again under the second (shares of the blend band under the move rules' hands-from angle)")] public float handsOnAt = 0.85f, handsOffAt = 0.35f;
        [Tooltip("ANIM-2e: the way onto his hands comes with the slope: from the second share above he stoops and sets his hands on the slope in front of him, more the steeper it is; at the move rules' hands angle he is on them whole. Off: the 2d switch")] public bool handsGradual = true;
        [Tooltip("ANIM-2e: the stoop begins at this much of the way down (under it he walks upright); it is only for the way up: how far he faces up the slope (dot of his facing and the way up) from none of it to all of it")] public float handsPartFrom = 0.15f; public Vector2 handsPartFace = new Vector2(-0.1f, 0.5f);
        [Tooltip("Getting down onto the hands, s; pushing back up, s")] public float handsInS = 0.5f, handsOutS = 0.55f;
        [Tooltip("Hands and feet are held where they came down (off = the bare loop, as before 2d)")] public bool handsPlant = true;
        [Tooltip("ANIM-2d: backing down on his hands plays the way-up loop backwards (the same all-fours pose both ways). Off: the 'crawl back' clip (a belly crawl with a rest in it)")] public bool handsDownReverse = true;
        [Tooltip("ANIM-2d: share of the loop's own stride he takes on his hands (the loop is played that much faster than his speed asks; under 1 = short, quick steps)")] public float handsStride = 0.5f;
        [Tooltip("On his hands he faces up the slope (he backs down, he shuffles across), turning at most this fast, deg/s; 0 = he faces the view as on his feet")] public float handsFaceDegS = 160f;
        [Tooltip("A limb's step back to the loop takes this share of its swing; it lifts this high over the ground on the way, m; a hold further than this share of the limb's length is let go")] public float handsSwingShare = 0.75f, handsStepLift = 0.05f, handsPullShare = 0.97f;
        [Tooltip("Standing still on his hands, a limb that hangs off its ground is set down in a step this long, s")] public float handsSettleS = 0.25f;
        [Tooltip("Down and across the slope on his hands he goes no faster than the move rules' hands speed for that slope (up is the move rules' own)")] public bool handsCapSpeed = true;
        [Tooltip("On his hands the camera looks this much lower (his body lies along the slope, under where his head stood), m")] public float handsCamDrop = 0.9f;
        [Tooltip("ANIM-2. Climbing real ground: every limit of the ledge finder and the height bands. Bare hands today; a second profile (climbing gear) can replace this one")] public LedgeRules ledge = new LedgeRules();
        [Tooltip("ANIM-1q. The rifle goes to his back on the tall climbs: how long the move takes, s; where it sits behind the chest (x right, y up, z forward, m); how far the barrel leans from upright, deg")] public float stowS = 0.25f; [Tooltip("ANIM-3. After he lets go of an edge his hands stay in front of the wall for this long, s")] public float fallFaceS = 1.6f; [Tooltip("ANIM-3. The rifle kept on his back off a climb: his arms go to hanging in this long, s; how far they stand out, deg; the elbows' bend, deg; their swing against his legs (1 = as far as the leg)")] public float restArmS = 0.3f, restArmOut = 14f, restElbow = 18f, restArmSwing = 0.7f; [Tooltip("ANIM-3. He takes it back: the reach behind him and round to the front, s (half each way; the swap is in the middle); the same when he aims, s; how far the hand goes out round his side, m")] public float reachS = 0.5f, reachAimS = 0.46f; [Tooltip("ANIM-5. His hand further than this from the rifle takes longer to it, m; and for each metre it is over his shoulder, times this")] public float reachFarM = 0.75f, reachHigh = 2.2f; [Tooltip("ANIM-5. ...and at least this many times longer while the way out of a climb still carries him")] public float reachExit = 2f; [Tooltip("How far the hand goes out round his side, m")] public float reachOut = 0.18f; public Vector3 stowPos = new Vector3(0.03f, 0.02f, -0.17f); public float stowLean = 25f;
        [Tooltip("ANIM-4. A wall nearer than the muzzle: the rifle comes up across his chest, by no more than it needs (off = as before). How far it stays off the wall, m; it looks this far ahead at his speed, s")] public bool nearRaise = true; public float nearGapM = 0.04f, nearLeadS = 0.15f; [Tooltip("ANIM-5. ... and this far ahead along his turn, s (he swings round to the view beside a wall)")] public float nearTurnLeadS = 0.2f;
        [Tooltip("ANIM-4. ... how fast it comes up and goes down again, s; the right hand's place from the chest in the full pose (right, up, forward, m); where the barrel points and where the rifle's top is turned there")] public float nearUpS = 0.07f, nearDownS = 0.14f; public Vector3 nearPos = new Vector3(0.14f, -0.24f, 0.22f), nearBarrel = new Vector3(-0.6f, 0.78f, 0.05f), nearTop = new Vector3(0.78f, 0.6f, 0f);
        [Tooltip("ANIM-FOOD-1. Eating, the injector, setting down and picking up, searching")] public ActSettings act = new ActSettings();
        [Tooltip("ANIM-4. After a fall his lower toe is kept on the ground (the landing clip's body goes 0.5 m under its start)")] public bool landOnGround = true;
        [Tooltip("ANIM-1q. One top-out for every tall climb. Climb To Top and the free hang hand over to Braced Hang To Crouch at this second of their own clip (both hands on the edge), into that clip from this second, blended this long")] public float climbTopAt = 0.45f, climbTopOutFrom = 0.18f, climbHangAt = 0.35f, climbHangFrom = 0f, climbTopOutBlendS = 0.3f;
        [Tooltip("ANIM-1m. In a climb the camera's target rides the body, smoothed over this long, s; after the climb it eases back to the walker over the second, s")] public float climbCamS = 0.12f, climbCamBackS = 0.2f;
        [Tooltip("ANIM-1m. A climb cut short by a move or dodge input (feet planted) blends to the rifle idle over this long, s; let go with the drop key, the body is back with the walker over the second, s")] public float climbCutBlendS = 0.22f, climbDropS = 0.26f, climbDropTurnDegS = 360f /* ANIM-3: a let-go that turns him takes at least the turn over this, deg/s */;
        [Tooltip("ANIM-1l. Crouched, when a held foot is let go: 0 = as walking; 1 = when the clip's foot begins its swing; 2 = only when lifted")] public int crouchRelease = 1;
        [Tooltip("Rule 1: the swing has begun when the clip's toe goes the body's way at over this share of his speed, two frames running")] public float crouchSwingShare = 0.15f;
        public bool groundFeet = true;
        [Tooltip("The hips drop at most this far so the lower foot reaches its ground, m")] public float maxHipDrop = 0.12f;
        [Tooltip("The hips follow in, s")] public float hipDampS = 0.08f;
        [Tooltip("KNEES-1: the same with anim.knee_reach on, s (the firm ground under loose snow is more uneven than its top)")] public float kneeHipS = 0.2f;
        [Tooltip("A foot on the ground tilts to the slope by this share")] public float footTilt = 0.8f;

        [Header("Roll (ANIM-1d item 4: the game's dive plays a roll clip; MoveAct still moves the body)")]
        [Tooltip("Forward roll clip: 0 auto (always the Running Dive Roll), 1 Dive Roll, 2 Running Dive Roll, 3 Stand To Roll, 4 Sprinting Forward Roll")] public float rollForward = 0f;
        [Tooltip("1: the dive takes the roll clip's own time (the travel spread over the rolling part); 0: the game's dive timing, the clip squeezed into it")] public bool rollOwnTiming = true;
        [Tooltip("Roll playback (own timing)")] public float rollRate = 1.4f;
        [Tooltip("Own timing: the body travels during this share of the clip, then gets up on the spot")] public float rollTravelShare = 0.75f;
        [Tooltip("Left hand kept on the fore-end through the roll")] public float rollLeftHand = 1f;
        [Tooltip("ANIM-1i: 0 = every dodge direction plays the forward roll with the body turned to face it; 1 = a dodge to the side plays Roll Left / its mirror")] public float rollSideClips = 0f;
        [Tooltip("The body turns to face the dodge direction over this long, s; after the roll it eases back to the aim facing over this long, s")] public float rollTurnInS = 0.12f, rollTurnBackS = 0.35f;

        [Header("Leap (FIGHT-LEAP-1): parts of the Running Dive Roll clip, s")]
        [Tooltip("The leap begins here in the clip; his hands meet the ground; he stands")] public float leapFromS = 0.2f, leapTouchS = 0.75f, leapStandS = 1.75f;
        [Tooltip("From his stride into the leap, s")] public float leapFadeS = 0.07f;

        [Header("Climb (ANIM-1e): the rifle stays in the right hand, lying flat on the surface the hand pushes on")]
        [Tooltip("1: the rifle lies flat under the right palm; 0: left in the usual grip (to compare)")] public bool climbFlat = true;
        [Tooltip("The barrel, turned about the palm's normal from the way the fingers point, deg (180 = along the forearm)")] public float climbBarrelDeg = 0f;
        [Tooltip("Which side of the rifle is down: 1 pistol grip to the thumb's side, 0 to the little finger's")] public bool climbGripToThumb = false;
        [Tooltip("The rifle under the palm: shifted along the barrel / across it, m")] public float climbAlong = -0.25f, climbAcross = 0f;
        [Tooltip("1: the right hand is raised off the surface by the rifle's thickness (arm IK); 0: offsets alone")] public bool climbHandLift = true;
        [Tooltip("The rifle goes flat within this of a surface, m; and blends in / out over this long, s")] public float climbNear = 0.45f, climbBlendS = 0.18f;
        [Tooltip("ANIM-1i, the way out of a climb: the blend to the rifle idle lasts this long, s")] public float climbExitS = 0.4f;
        [Tooltip("...the box climb ends bent over the box, a long way from standing: its blend lasts this long, s")] public float climbExitBoxS = 0.7f;
        [Tooltip("The wall climb down ends with its lower foot this far over the cycle's origin at the cut, m")] public float climbWallFoot = 0.72f;
        [Tooltip("...the clip is cut this long before its end (its still tail), s: climb box, climb down, climb freehang")] public float climbCutBox = 0.3f, climbCutDown = 0.45f, climbCutFreehang = 0.05f;
        [Tooltip("The wall climb tops out through the free hang clip: begun this far into it, s; blended in over this long, s")] public float climbTopFrom = 0.2f, climbTopBlendS = 0.3f;
        [Tooltip("The box climb's exit stands him on the box (1) or back on the ground in front of it (0)")] public float climbBoxOnTop = 1f;
        [Tooltip("1: surface-aware (usual grip away from the surface, flat on it in reach, pushed out of it); 0: the flat offset alone, all the climb")] public bool climbSurface = true;
        [Tooltip("Surface-aware: the rifle starts to turn flat this far from the surface, m")] public float climbFar = 0.75f;
        [Tooltip("Surface-aware: what is still inside the surface is pushed out (the rifle leaves the palm by that much)")] public bool climbPushOut = true;
        // each climb clip's own surface, in the clip's space (he starts at 0, facing +z): the solid is behind a vertical face
        // (dot(p, into) > face), under 'top' and over 'bottom'. rise: a looping climb goes up this much a cycle. end: where he ends.
        [Header("ANIM-1j: the climbs' ways out are chains of clips; the feet are pinned through each change of clip")]
        [Tooltip("Wall up: it goes over the top through 'braced hang to crouch' from this far into the wall cycle, s; that clip's hands are this far over the cycle's origin, m; it begins this far in, s; blended over this long, s")] public float climbUpAt = 0.65f;
        public float climbUpDy = 0.95f, climbUpFrom = 0f, climbUpBlendS = 0.3f;
        [Tooltip("Through a change of clip both clips play this slow (so they do not part under the blend); after it they come back to full speed over this long, s")] public float climbJoinRate = 0.15f, climbJoinBackS = 0.2f;
        [Tooltip("Wall down: it ends through 'braced hang drop' from this far into the wall cycle, s; the drop's ground is this far over the cycle's origin, m; blended over this long, s")] public float climbDownAt = 1.1f;
        public float climbDownDy = 0.07f, climbDropBlendS = 0.35f;
        [Tooltip("The drop: he turns this much in the air (deg), between these times of the drop clip, s: he lands facing away from the wall")] public float climbDropTurn = 135f;
        public float climbDropTurnFrom = 0.42f, climbDropTurnTo = 0.8f;
        [Tooltip("The box: the stand-up clip takes over this long before the box clip's end, s; blended over this long, s")] public float climbBoxCutS = 0.7f;
        public float climbBoxStandS = 0.5f;
        [Tooltip("Crouched on the top -> the stand-up clip: blended over this long, s")] public float climbStandBlendS = 0.3f;
        [Tooltip("The last blend, to the rifle idle, s")] public float climbIdleS = 0.35f;
        [Tooltip("A foot that has to move at a change of clip is lifted this high and carried, m; a foot within this of its place stays pinned, m")] public float climbStepLift = 0.07f;
        public float climbStepMin = 0.04f;
        [Tooltip("A pin takes hold / lets go over this long, s")] public float climbPinInS = 0.08f, climbPinOutS = 0.25f; [Tooltip("ANIM-2f: a pin let go: the toe goes to where the walk has it no faster than this, m/s (0 = by the time above, as before)")] public float climbPinOutMs = 2.2f; [Tooltip("ANIM-2f: a leg put on a place stops at this share of its full length (1 = may go straight)")] [Range(0.9f, 1f)] public float climbLegReach = 0.975f;
        [Tooltip("2f, walking: a face steeper than this under a toe is a wall: the foot is not lifted onto it and is kept out of it (0 = off)")] public float footWallDeg = 55f;
        [Tooltip("2f, walking: a foot goes up onto its ground and back out of a wall no faster than this, m/s (0 = at once)")] public float footRiseMs = 3f;
        [Tooltip("The rifle idle's toes, from the body's own place (import)")] public Vector3 idleToeL, idleToeR, idleHips;
        [Tooltip("ANIM-2f: on his hands his hips are this much nearer the slope than the loop has them, m; and his back is bent this much further down to it, deg")] public float handsLow = 0.03f, handsSpineDeg = 18f;
        [Tooltip("ANIM-2f: on his hands his feet are this share of the loop's width apart (1 = the loop's own frog squat)")] [Range(0.3f, 1f)] public float handsAcrossFeet = 0.55f;
        [Tooltip("ANIM-2f: his hands are held on the slope from this much of the hands pose (the stoop under the hands angle: at 0.45 they hung in the air on a 40 deg slope)")] public float handsTouchAt = 0.2f;
        [Tooltip("ANIM-2f: under the hands angle: off = he stays on his feet and leans into the slope by up to so many deg; on = the stoop of ANIM-2e (hands toward the ground, part of the hands pose)")] public bool handsPartStoop = false; public float handsLeanDeg = 22f;
        [Tooltip("ANIM-2f: the top speed of the place a held hand is asked to go to, m/s")] public float climbHandToMs = 6f; [Tooltip("ANIM-3. The mantle: a hold for the palm this far out of the arm's reach, m, is left for the edge or the face")] public float climbHandOverM = 0.05f; [Tooltip("ANIM-3. A mantle foot pin brings the toe to the real top no faster than this, m/s (0 = by the pin time alone)")] public float climbPinToMs = 3.5f;
        [Tooltip("ANIM-2f: a leg put on a place: its knee goes round the hip-to-foot line no faster than this, deg/s (0 = no limit)")] public float climbKneeDegS = 480f; [Tooltip("ANIM-3: on a climb a knee, an ankle or a toe behind the real face is put back in front of it (off = the clips' own legs: made for a ledge with nothing under it)")] public bool climbLegsOut = true;
        [Tooltip("ANIM-2f: after a climb with the move key held all the way, he does not walk on while the top ends within this of where he stands, in the way he would walk, m (the key must be let go first); 0 = off")] public float climbNarrowM = 1f;
        [Tooltip("ANIM-2e: a climb cut short while his hips face within this of the view ends with him facing the view, deg (further round, he keeps the way his hips face)")] public float climbCutViewDeg = 60f;
        // part: a piece of another climb's way out (not a stand of its own). l0, r0: the toes at the clip's start, in the clip's space
        [System.Serializable] public class Climb { public string name; public Vector3 into; public float face, top, bottom, rise, length; public Vector3 end; public float endYaw; public bool loop, part; public Vector3 l0, r0, h0; public float endFace; }
        public List<Climb> climbs = new List<Climb>();
        public static float ClimbDepth(Climb c, Vector3 p, out Vector3 n)
        {
            float a = Vector3.Dot(p, c.into) - c.face, b = c.top - p.y, e = p.y - c.bottom; n = Vector3.up; if (a <= 0f || b <= 0f || e <= 0f) return 0f;
            if (a <= b && a <= e) { n = -c.into; return a; } if (b <= e) return b; n = Vector3.down; return e;
        }
        // outside the solid: how far the nearest of its top and its face is, and that face's normal
        public static float ClimbNearest(Climb c, Vector3 p, out Vector3 n)
        {
            float a = Vector3.Dot(p, c.into) - c.face, up = p.y - c.top; n = Vector3.up;
            if (p.y < c.bottom - 0.05f) return 9f;
            if (up >= 0f && a > -0.04f) return up;
            if (a <= 0f && up < 0.04f) { n = -c.into; return -a; }
            if (a <= 0f && up >= 0f) { if (-a > up) n = -c.into; return Mathf.Sqrt(a * a + up * up); }
            return -ClimbDepth(c, p, out n); // inside: minus the depth, and the way out
        }

        [Header("Bench only")]
        [Tooltip("Crouched: this share of the walk speed (used only when the walk speed is not known)")] public float crouchShare = 0.8f;
        [Tooltip("SLEEPER-1. Walking and aiming: this share of the walk's swing is taken out of the chest, so the rifle keeps its line (0 = off, the rifle swings up to 24 deg left once a step)")] [Range(0f, 1f)] public float aimKeep = 1f;
        [Tooltip("ANIM-1i. Crouched: the body moves at this speed, m/s; each crouch clip is played at the rate that makes its feet cover it. The import does not touch it (it did till WALK-UNARMED-1)")] public float crouchSpeed = 1.93f;
        [Tooltip("The crouch clips' own speed at playback 1 (the slowest of the 8 directions), m/s: written by the import")] public float crouchNatural = 1.93f;
        [Tooltip("Hop (J): this high, m, in this long, s")] public float hopM = 0.45f, hopS = 0.6f;
        [Tooltip("The body follows the capsule's height with this time constant, s (steps)")] public float ySmoothS = 0.07f;
        [Tooltip("Falling from this long off the ground, s")] public float fallAfterS = 0.18f; [Tooltip("He counts as on the ground till this long off it, s (a slide leaves it for single frames); 0 = as the walker says")] public float groundGraceS = 0.1f; [Tooltip("ANIM-3. A jump shows the jump-up clip this long, then the fall, s")] public float jumpUpS = 0.22f; [Tooltip("ANIM-6 (director 12-23: the jump and the body going up are on two beats). The jump-up clip begins at this second of it, its push-off, blended in this long, s")] public float jumpFromS = 0.3f, jumpFadeS = 0.08f; [Tooltip("ANIM-6. In the idle his hips look this far to the right of where he faces, deg")] public float idleHipYaw = 56f; [Tooltip("ANIM-3. ...or this share of the time the jump goes up, whichever is longer (0 = jumpUpS alone)")] public float jumpUpShare = 1f; [Tooltip("ANIM-3. From the top of a jump he folds into the fall pose (the landing squat) over this share of the time it went up, s at least 0.15: at 0.15 s his hips fell 0.5 m at the top while the jump still hung")] public float jumpFoldShare = 0.95f; [Tooltip("ANIM-3. After a jump the landing clip plays only when he comes down this much lower than he jumped from, m (a jump on level ground has none, as high as it may be)")] public float landJumpM = 0.5f; [Tooltip("ANIM-3. The landing clip plays after a drop of at least this, m (from the highest point of the fall); under it he unfolds from the fall pose over landFadeS")] public float landFromM = 1f, landFadeS = 0.3f;

        public Clip Find(string n) { foreach (var c in clips) if (c.name == n) return c; return null; }
        public static readonly string[] Dirs = { "forward", "forward right", "right", "backward right", "backward", "backward left", "left", "forward left" };
        public static readonly string[] Gaits = { "walk", "run", "sprint", "walk crouching" };
        public static Vector2 DirPos(int d) { float a = d * 45f * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }

        // the speed the feet cover at playback 1 for gait g (0 walk, 1 run, 2 sprint, 3 crouch), going at `deg` clockwise from the
        // body's front. A blend's children run in step (their lengths blend), so its speed is (sum w v D) / (sum w D).
        public float Natural(float g, float deg, float plain = 0f)
        {
            deg = Mathf.Repeat(deg, 360f); int d0 = Mathf.FloorToInt(deg / 45f) % 8, d1 = (d0 + 1) % 8; float fd = deg / 45f - Mathf.Floor(deg / 45f);
            int g0 = Mathf.Clamp(Mathf.FloorToInt(g), 0, 3), g1 = g0 >= 2 ? g0 : g0 + 1; float fg = g0 >= 2 ? 0f : Mathf.Clamp01(g - g0);
            float L = 0f, D = 0f, p = plainClips ? Mathf.Clamp01(plain) : 0f;
            void Add(string n, float w) { var c = Find(n); if (c == null || w <= 0f) return; L += w * c.Speed * c.length; D += w * c.length; }
            void Set(int gi, float w, bool pl)
            {
                if (w <= 0f) return;
                if (pl && gi < 2)
                {   // WALK-UNARMED-1: the plain set has four ways (forward, right, backward, left)
                    int q0 = Mathf.FloorToInt(deg / 90f) % 4, q1 = (q0 + 1) % 4; float fq = deg / 90f - Mathf.Floor(deg / 90f);
                    Add(PlainName(gi, q0), w * (1f - fq)); Add(PlainName(gi, q1), w * fq);
                }
                else { Add(Gaits[gi] + " " + Dirs[d0], w * (1f - fd)); Add(Gaits[gi] + " " + Dirs[d1], w * fd); }
            }
            Set(g0, (1f - fg) * (1f - p), false); Set(g0, (1f - fg) * p, true);
            if (g0 < 2) { Set(g1, fg * (1f - p), false); Set(g1, fg * p, true); }
            return D > 1e-4f ? L / D : 0f;
        }
        /// <summary>WALK-UNARMED-1: the clip of the plain set for gait 0 or 1 going forward (0), right (1), backward (2) or left (3)</summary>
        public static string PlainName(int gait, int quarter) => Gaits[gait] + " plain " + (quarter == 0 ? "forward" : quarter == 1 ? "right" : quarter == 2 ? "backward" : "left");

        // the gait (0..2) for a speed going at deg: the walk clip alone up to walkStretch x its speed, then the walk-run blend whose
        // feet cover the speed at a playback easing from walkStretch back to 1 at the run, then run to sprint at playback 1
        public float GaitFor(float speed, float deg, float plain = 0f)
        {
            float st = Mathf.Max(1f, walkStretch), n0 = Natural(0f, deg, plain), n1 = Natural(1f, deg, plain), n2 = Natural(2f, deg, plain);
            if (speed <= n0 * st) return 0f;
            if (speed < n1) { float lo = 0f, hi = 1f; for (int i = 0; i < 14; i++) { float m = (lo + hi) * 0.5f; if (Natural(m, deg, plain) * Mathf.Lerp(st, 1f, m) < speed) lo = m; else hi = m; } return (lo + hi) * 0.5f; }
            if (speed < n2) { float lo = 0f, hi = 1f; for (int i = 0; i < 14; i++) { float m = (lo + hi) * 0.5f; if (Natural(1f + m, deg, plain) < speed) lo = m; else hi = m; } return 1f + (lo + hi) * 0.5f; }
            return 2f;
        }
    }
}
