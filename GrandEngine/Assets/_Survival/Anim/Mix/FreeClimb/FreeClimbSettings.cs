using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-1: every number of the gear free climb. All of them are live: change them while it plays.
    [CreateAssetMenu(menuName = "Survival/Free climb (CLIMB-1) settings")]
    public sealed class FreeClimbSettings : ScriptableObject
    {
        // track: hips, left wrist, right wrist, left toes, right toes for every 1/30 s in the clip's own frame (FreeClimbImport)
        [System.Serializable] public sealed class Clip
        {
            public string name; public AnimationClip clip; public float length; public Vector3[] track = new Vector3[0];
            public int Rows => track.Length / 5;
            public Vector3 At(int bone, float t01)
            {
                int n = Rows; if (n < 2) return Vector3.zero;
                float f = Mathf.Clamp01(t01) * (n - 1); int i = Mathf.Min((int)f, n - 2); return Vector3.Lerp(track[i * 5 + bone], track[(i + 1) * 5 + bone], f - i);
            }
        }
        public List<Clip> clips = new List<Clip>();
        public Clip Get(string n) => clips.Find(c => c.name == n);

        [Header("Which faces hold him")]
        [Tooltip("He sticks to faces from this steep (deg; 0 = the move rules' hands top) up to this steep; past the second it is an overhang and is refused")] public float fromDeg = 0f;
        public float overhangDeg = 100f;
        [Tooltip("Ground of this kind is refused (only terrain knows its kind)")] public bool refuseIce = true;
        [Tooltip("Loose snow deeper than this is refused, m (only terrain knows its snow)")] public float looseSnowMax = 0.2f;
        [Tooltip("The face must be there this high over his feet, m, before he takes it (lower blocks stay with the ledge climbs)")] public float minFace = 1.5f;

        [Header("Taking hold")]
        [Tooltip("The move key held into the face this long, s; within this angle of it, deg; from this far, m (body's middle to face)")] public float attachHoldS = 0.15f;
        public float attachAngle = 60f, attachReach = 0.95f;
        [Tooltip("The blend from standing onto the wall, s")] public float attachS = 0.35f;

        [Header("Moving")]
        [Tooltip("Playback of the climb clips (1 = as recorded): up, down, sideways")] public float rateUp = 1.25f;
        public float rateDown = 1.25f, rateSide = 1.25f;
        [Tooltip("The surface under him is followed this smoothly, s (turning; distance)")] public float turnS = 0.14f;
        public float distS = 0.08f;
        [Tooltip("Clips blend over this long when the direction changes, s")] public float blendS = 0.18f;

        [Header("Hands and feet on the surface")]
        [Tooltip("A limb is held to its place while the clip moves it slower than this over the wall, m/s")] public float plantSpeed = 0.45f;
        [Tooltip("...let go when the clip is this far from it, m; and eases on and off in this long, s")] public float plantReach = 0.28f;
        public float plantS = 0.10f;
        [Tooltip("The wrist and the toes stay this far off the surface, m")] public float wristOff = 0.05f;
        public float toeOff = 0.03f;
        [Tooltip("The arm or leg is moved in or out by this much at most to reach the real surface, m")] public float reachMax = 0.40f;

        [Header("Lunge")]
        [Tooltip("How far a lunge goes, m: up; sideways at most (it lands on the nearest hold from its own hop length on)")] public float lungeUp = 0.9f;
        public float lungeSideMax = 1.9f;
        [Tooltip("The lunge clips' playback")] public float lungeRate = 1.3f;
        [Tooltip("Pushing off backwards: out from the face, m/s; up, m/s; and this far out in all, m (the director, 12-23: not so far)")] public float pushOut = 2.8f;
        public float pushUp = 0.4f;
        public float pushFar = 0.7f;
        [Tooltip("S + Space: the crouch before it, s")] public float pushCrouchS = 0.04f;

        [Header("CLIMB-2 A: the push")]
        [Tooltip("Every lunge begins, in the key's frame, with a crouch into the wall this long, s; this far into it and down, m; and the body is back on the clip's own path after this long, s")] public float crouchS = 0.11f;
        public float crouchIn = 0.14f, crouchDown = 0.19f, extendS = 0.12f;
        [Tooltip("The hop-up clip stands still at its start: it is played from here (share of the clip)")] public float hopUpFrom = 0.09f;
        [Tooltip("S + Space: legs and arms stretch for this long, s; the hands leave the rock at this share of it; he leans in by half of this and out by all of it, deg")] public float pushS = 0.08f;
        public float handsOffAt = 0.55f, pushLean = 14f;
        [Tooltip("In the air the stretched limbs give way to the fall's pose over this long, s; where hands and feet are held till then, m from the hips (to the side, up, toward the wall)")] public float pushAirS = 0.12f;
        public Vector3 airHand = new Vector3(0.36f, 0.42f, 0.5f), airFoot = new Vector3(0.14f, -0.72f, 0.56f);

        [Header("CLIMB-2 B: climbing instead of the crawl")]
        [Tooltip("THE SWITCH. On: from slopeFrom up it is all climbing. Off: the crawl, as before")] public bool slope = true;
        [Tooltip("Walking ends and climbing begins at this angle, deg (0 = the move rules' hands-from angle, 42); on the slope, he walks again when it is this much gentler, deg")] public float slopeFrom = 0f;
        public float slopeBack = 4f;
        [Tooltip("Bare hands hold up to this angle, deg; steeper needs the gear")] public float bareTo = 60f;
        [Tooltip("On: the low band needs the gear too")] public bool slopeNeedsGear = false;
        [Tooltip("Packed snow holds him in the low band (off: he slides on it, as before)")] public bool slopePacked = false;
        [Tooltip("Out of stamina on a slope of the low band: on, he loses his hold, goes down it and is hurt by the height lost, by the fall rules; off, he rests on it and nothing hurts (as before)")]
        public bool tiredTumbles = true;
        [Tooltip("Out of stamina he is shown with the fall clips: a roll down a slope, a flat landing off a wall, then he gets up (off: the walker's own slide and landing, as before)")]
        public bool fallClips = true;
        // B26: the fall's clips to choose from (0 = A, 1 = B, 2 = C)
        [Tooltip("Off a wall. 0: belly down, flat landing (12-23). 1: 'Falling A' in the air, the same flat landing. 2: 'Falling B': upright, lands on hands and knees and gets up from there. 3: on his back ('Falling Back Death'). 4: feet first, rolls out onto his feet ('Falling To Roll')")] [Range(0, 4)] public int wallFall = 2;
        [Tooltip("Down a slope. 0: he rolls. 1: he slides on his back, feet first, no rolling. 2: he slides on his seat ('Falling Down')")] [Range(0, 2)] public int slopeTumble = 0;
        [Tooltip("Getting up from his belly. 0: today's. 1: 'Standing Up', slower. 2: 'Stand Up', a quick push-up. From the slides and from wall falls 2, 3 and 4 he has one way up")] [Range(0, 2)] public int getUp = 1;
        [Tooltip("Getting up takes this long, s; from this far into it a move key cuts it, s")]
        public float getUpS = 1.5f;
        public float getUpCutS = 1.0f;
        [Tooltip("On a hold his body warns before his stamina runs out (off: no sign till he falls)")]
        public bool tiredWarns = true;
        [Tooltip("Stamina left under which his arms shake / shake hard, his knees too / a boot slips (a lunge costs 12: from there one more and he falls)")]
        public float warnAt = 50f;
        public float warnHardAt = 30f;
        public float warnSlipAt = 14f;
        [Tooltip("How far his elbows swing, deg each way: shaking / shaking hard; how fast, per s")]
        // B25 (the director, 12-23: too much, down by a third): these four were 10, 50, 0.015 and 0.05
        public float warnDeg = 6.7f;
        public float warnHardDeg = 33.3f;
        [Tooltip("B19. His body sways on the hold under warnHardAt, and under warnSlipAt, m each way (hands and toes stay)")]
        public float warnSwayM = 0.01f;
        public float warnSwayHardM = 0.0333f;
        public float warnHz = 9f;
        [Tooltip("B24. All of it, arm shake and body sway together: 0 = none, 1 = as built")]
        public float warnShake = 0.22f;
        [Tooltip("The boot that slips goes this far down, m; it slips again after this long, s")]
        public float warnSlipM = 0.18f;
        public float warnSlipEveryS = 2.5f;
        [Tooltip("A rim of packed snow with walkable ground this near behind it does not stop his hands, m")] public float slopeRim = 1.3f;
        [Tooltip("The low band's stamina, times today's hands cost (1 per metre of height); its speed, times the wall's")] public float slopeCost = 1f;
        public float slopeRate = 1f;
        [Tooltip("Taking hold with his back to the slope takes this share longer")] public float slopeTurn = 0.7f;
        [Tooltip("On a slope he lies this much nearer to it than the wall's clips do, m: his hands reach it")] public float slopePull = 0.09f;
        [Tooltip("At the lowest slope he climbs (fading to none at 60): hips this much further off it, m, and his chest bent down to it by this, deg")] public float slopeOut = 0.12f;
        public float slopeBow = 24f;
        [Tooltip("Climbing down a low slope: his head lifted this much, deg, so it does not hang between his arms")] public float slopeHead = 32f;
        [Tooltip("Where his hips come to when he takes the slope he stands on, m up it from his feet")] public float slopeHipsUp = 0.62f;

        [Header("UI-NIGHT-1, 1A: his stamina as a line beside him on a hold")]
        public bool lineOn = true;
        [Tooltip("The old stamina number stays on the screen too while he climbs")] public bool lineOld = false;
        [Tooltip("From his hips to the line, m: to the right (less than 0: to the left); to its middle, up; how long it is, m; how thick, pixels of a 1080 screen")]
        public float lineSide = 0.63f;
        public float lineUp = -0.26f;
        public float lineLong = 0.32f;
        public float lineThick = 8.19f;

        [Header("Stamina")]
        [Tooltip("Spent a second: holding still; moving")] public float drainHold = 2f;
        public float drainMove = 6.5f;
        [Tooltip("Spent by one lunge")] public float lungeCost = 12f;
        [Tooltip("The drain is multiplied by these; 1 = off (the Lead sets them): the first comes in from coldFromC and is in full at coldFullC (what he feels without the wind: air, fire, wet, clothes, C); the second from 5 m/s of wind at his body (after shelter) and is in full at 15")] public float coldMul = 1f;
        public float windMul = 1f, coldFromC = 0f, coldFullC = -30f;
        [Tooltip("Out of stamina he slides down at this speed, m/s; reached in this long, s")] public float slideSpeed = 2.5f;
        public float slideInS = 0.4f;

        [Header("Getting off")]
        [Tooltip("Faces from this steep top out over the edge (the shared top-out); less steep are climbed over the crest, deg")] public float topOutFrom = 70f;
        [Tooltip("The blend from the wall to standing (bottom and laid-back crest), s")] public float exitS = 0.48f;
        [Tooltip("Letting go: the blend into the fall, s")] public float dropS = 0.35f;

        [Header("CLIMB-1b: catching a face in the air")]
        [Tooltip("The move key toward a face in the air catches it. It costs this much stamina, and this much more for every m/s he falls at; falling faster than the third, m/s, his hands slip off")] public float catchCost = 8f;
        public float catchPerMs = 2f, catchMaxMs = 16f;
        [Tooltip("The face may be this far from his middle for a catch, m")] public float catchReach = 1.1f;

        [Header("CLIMB-1b: tops he cannot stand on")]
        [Tooltip("He looks for a place to stand this far to each side, m; and moves over a thin top at this speed, m/s")] public float asideMax = 2.2f;
        public float overMs = 1.3f;

        [Header("CLIMB-1b: the rifle on his back while he climbs")]
        [Tooltip("From the chest, m (right, up, back); and its lean, deg: low and slanted, so it is not between the camera and his head")] public Vector3 stowPos = new Vector3(0.02f, -0.17f, -0.17f);
        public float stowLean = 48f;
        [Tooltip("CLIMB-2: where the rifle lies along his spine. Its middle this far up from the hips, m")] public float rifleUp = 0.20f;
        [Tooltip("Its middle this far out from the spine, m")] public float rifleBack = 0.125f;
        [Tooltip("Its slant across the back, deg: a little, so the barrel passes beside his head")] public float rifleLean = 12f;

        [Header("Camera")]
        [Tooltip("CLIMB-1b. The whole body is kept inside this share of the picture's height on the wall; the camera goes back (at most this far, m) and up or down for it, this smoothly, s")] public float camFill = 0.9f;
        public float camBackMax = 1.8f, camFrameS = 0.3f;
        [Tooltip("The view is turned toward the face when it is more than this off it, deg; at most this fast, deg/s (0 = never)")] public float viewOffDeg = 80f;
        public float viewDegS = 90f;
        [Tooltip("CLIMB-1d. When he takes a face behind him (a catch, a step back onto it, from the top) the view is turned round to it: at most this fast, deg/s; gathering and losing speed by this much, deg/s a second")] public float turnDegS = 140f;
        public float turnAcc = 500f;
        [Tooltip("CLIMB-1e. Where in the up clip he begins (0 to 1): here both hands and both feet hold; and a hand off the rock for this long, s, holds on where it is")] public float startPhase = 0.42f, handAirS = 0.2f;
        [Tooltip("CLIMB-1e. Taking hold from the top: the blend into the turn on the edge, s; the turn is played this many times as fast as it was recorded")] public float topBlendS = 0.35f;
        [Tooltip("With the gear, walking at an edge: straight into the hold under it, s (the director, 12-23: no turn on the edge)")] public float topTakeS = 0.37f;
         public float topRate = 1.2f;
        [Tooltip("CLIMB-1d. While he takes hold the camera's follow point goes no faster than this, m/s, or than it already went in the fall: a catch never speeds the camera up")] public float catchCamMs = 6f;
        [Tooltip("CLIMB-1d. Over a sharp top he lies this low, deg from upright, with his hips this far over it, m: his hands reach the rock")] public float overLean = 62f;
        public float overHips = 0.30f;
        [Tooltip("CLIMB-2. Across a ridge onto its far face his hips pass this much lower, m: turning round on it his shoulder swung out of his arm's reach of the crest")] public float ridgeLow = 0.06f;
        [Tooltip("CLIMB-2. Just after taking hold, a hand that comes short of the rock brings him nearer to the face at this speed, m/s")] public float nearMs = 0.15f;
    }
}
