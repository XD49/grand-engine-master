using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CAM-CLIP (director 12-17, Lead's order; Coder 2): the third-person camera against the world, opt-in (FollowCamera.Clip; null =
    // exactly as before). The calm boom, the aim ray and the framing numbers are not changed; only how the boom gives way:
    //   1 fast in, slow out: the boom shortens quickly when something comes between (inS, at most inMaxMS unless the camera would
    //     otherwise sit inside a solid) and lets out slowly (outS); the side shift and the rise do the same; nothing pops.
    //   2 thin things never move it: a collider thinner than thinM across (a trunk under ~25 cm, a stick), a loose body (wood,
    //     a carried or dragged piece, a cobble) or what SeeThrough names; the renderers of such things between the camera and the
    //     head are dithered out (FadeShader), never the character.
    //   3 the lens: the casts are as wide as the near plane's corners (with nearM brought down), so the picture's corners stay out too.
    //   4 side feelers: while the player walks and does not turn the view, the boom is tried a few angles round (feelDeg); a blocker
    //     that would shorten it swings the camera gently round instead (orbitDegS); the mouse always wins (a turn folds the swing in).
    //   5 the snow top (SnowTop, when the host gives one) under the camera.
    //   The body: the camera never comes nearer the body's axis than bodyClearM; in a tight spot (the boom under minBoomM) the pivot
    //   rises (riseM) over the shoulder instead of the camera going in.
    [System.Serializable]
    public sealed class CamClip
    {
        [Tooltip("1: the boom shortens with this time constant, s")] public float inS = 0.05f;
        [Tooltip("1: ... but at most this fast, m/s, unless the camera would sit inside a solid (then at once)")] public float inMaxMS = 2.8f;
        [Tooltip("1: looked ahead this far along the turn and the walk, s: a blocker the view is turning or walking into is met in time at inMaxMS (no late snap)")] public float leadS = 0.6f;
        [Tooltip("1: the boom lets out with this time constant, s")] public float outS = 0.6f;
        [Tooltip("2: things thinner than this across never block, m (a trunk under 25 cm, a stick)")] public float thinM = 0.25f;
        [Tooltip("2: a body that moves (not kinematic) never blocks: loose wood, carried and dragged pieces, cobbles")] public bool looseSeeThrough = true;
        [Tooltip("2: a thin thing between the camera and the head is dithered to this share gone")] public float fadeMax = 0.85f;
        [Tooltip("2: a smooth see-through fade (else the old 4x4 dither, which reads as a checker)")] public bool fadeSoft = true;
        [Tooltip("2: ... over this time, s")] public float fadeS = 0.15f;
        [Tooltip("3: the near clip, m (far is 45 m: depth is fine)")] public float nearM = 0.03f;
        [Tooltip("3: the casts are at least this wide, m (the near plane's corners and a margin)")] public float minRadiusM = 0.1f;
        [Tooltip("4: the angles the boom is tried round, deg (each side)")] public float[] feelDeg = { 15f, 30f, 45f };
        [Tooltip("4: the swing goes at most this fast, deg/s")] public float orbitDegS = 35f;
        [Tooltip("4: only while the body moves faster than this, m/s")] public float moveMS = 0.3f;
        [Tooltip("4: ... and the mouse has been still this long, s")] public float lookQuietS = 0.35f;
        [Tooltip("4: a swing only for a boom at least this much longer, m")] public float orbitGainM = 0.35f;
        [Tooltip("Body: the camera keeps this far from the body's axis, m")] public float bodyClearM = 0.5f;
        [Tooltip("Body: under this boom the pivot starts to rise, m")] public float minBoomM = 1.0f;
        [Tooltip("Body: the pivot rises at most this much in a tight spot, m")] public float riseM = 0.6f;
        [Tooltip("5: the camera keeps this far above the snow top, m")] public float snowClearM = 0.15f;
        [Tooltip("6 (ANIM-2b): a fall. The look-ahead of 1 is level, so falling past a ledge the boom met it all at once (about 1 m in a frame). The fall is looked ahead too: his arc this many seconds on, down to the ground under him; 0 = off (as before). Only off the ground and not rising, or a followed body falling faster than the second, m/s")] public float fallLeadS = 0.8f, fallFromMS = 1.5f;
        [Tooltip("6: in a fall the boom may come in this fast, m/s (the walk's inMaxMS was a metre short at a 2 to 3 m ledge)")] public float fallInMS = 5.5f;
        [Tooltip("6: ... and the way in is planned at this share of it: lower = the boom starts earlier and comes in slower (0.7 with a fallLeadS of 0.6 = before ANIM-3: it started late, trailed by 0.2 m and was put in at once at the block, 36 cm in a frame)")] public float fallPlan = 0.4f;
        [Tooltip("6: ... and gathers that speed at this rate, m/s2")] public float fallAccel = 30f;
        // 7 (ANIM-3, the Lead's grant 12-23): a slot. A wall behind him and a wall in front, nearer together than slotM: the boom has no
        // room, and the old tight spot (rise, the whole side shift) looked past him at the far wall. There the camera goes close behind
        // and above his shoulder and looks down the slot at him. Laid over the pose of 1 to 6 with a weight that is 0 anywhere else.
        [Tooltip("7: the slot rule; off = the tight spot as before (the one switch)")] public bool slotOn = true;
        [Tooltip("7: a slot: the walls behind and in front of him nearer together than this, m (it comes in over the 0.3 m above it)")] public float slotM = 1.5f;
        [Tooltip("7: the camera this far over his feet, m")] public float slotUpM = 2.25f;
        [Tooltip("7: ... and at most this far behind him, m (less when the wall is nearer; the side shift shrinks with it)")] public float slotBackM = 0.6f;
        [Tooltip("7: the view goes down with the camera until this height of him is in the picture, m over his feet (hips)")] public float slotSeeM = 0.9f;
        [Tooltip("7: ... this far inside the picture's lower edge, deg")] public float slotEdgeDeg = 6f;
        [Tooltip("7: in and out over this time, s")] public float slotS = 0.5f;
        // 8 (HULL-CAM-1, the Lead's order 12-25): a room. Under a roof, where a wall cuts the boom, the short boom of rule 1 sat over his head
        // (the pivot is 1.8 m up, and rose more): he dropped out of the picture's lower edge and the floor at his feet with him. There the pivot
        // comes down to his shoulder and further out to the side, the rise stays out, and the view goes a little down. 0 with no roof over him.
        [Tooltip("8: the room rule; off = as before (the one switch)")] public bool roomOn = true;
        [Tooltip("8: under any roof in full (the Lead 12-25); off = only as far as a wall cuts the boom (the first form)")] public bool roomAnyRoof = true;
        [Tooltip("8 (round 3, the new hull 12-26): under a roof the camera itself stays under a roof and the picture is not cut by something near the camera (the arm is cut, or the camera goes over his other shoulder); off = round 2")] public bool roomKeepIn = true;
        [Tooltip("8 (round 3): of 15 lines through the picture, this many may meet something near the camera")] public int roomCutMax = 1;
        [Tooltip("8 (round 3): each cut line counts as this much arm lost, m, when the two shoulders are weighed")] public float roomCutCostM = 0.3f;
        [Tooltip("8 (round 3): the other shoulder only when it is this much better, m")] public float roomSwapGainM = 0.4f;
        [Tooltip("8 (round 3): from one shoulder to the other over this time, s")] public float roomSwapS = 1.2f;
        [Tooltip("8 (round 3): on the way from one shoulder to the other the arm comes in to this, m")] public float roomSwapArmM = 0.5f;
        [Tooltip("8 (round 3): after a change of shoulder, no change back for this long, s")] public float roomSwapHoldS = 1.5f;
        [Tooltip("8 (round 3): the roof is felt for with a ball this wide, m (a thin one slips through the seam between two roof panels)")] public float roomRoofR = 0.2f;
        [Tooltip("8: a roof: something over him nearer than this, m over his feet")] public float roomRoofM = 5f;
        [Tooltip("8: full when the boom has only this much room, m (it comes in from the whole boom down to this)")] public float roomFullM = 0.6f;
        [Tooltip("8: the pivot comes down to this height, m over his feet (the usual is 1.8)")] public float roomUpM = 1.55f;
        [Tooltip("8: ... and out to this far right, m (the usual is 0.4)")] public float roomRightM = 0.6f;
        [Tooltip("8: the view goes this much further down, deg (never past 60 down by itself)")] public float roomDownDeg = 10f;
        [Tooltip("8: in and out over this time, s")] public float roomS = 0.35f;
        [Tooltip("8 (CAM-TIGHT-1, a PROPOSAL): a low roof presses the camera down before it cuts the arm: the camera stays this far under the roof, m (the pivot comes down, never under roomUpMinM); 0 = off")] public float roomRoofClearM = 0.15f;
        [Tooltip("8 (CAM-TIGHT-1): ... the pivot never lower than this, m over his feet")] public float roomUpMinM = 1.1f;
        [Tooltip("8 (CAM-TIGHT-1): no step out to roomRightM while a wall stands within this of that spot, on that side, m (the wall beside the camera filled a third of the picture); 0 = off")] public float roomSideClearM = 1.4f;
        [Tooltip("8 (CAM-TIGHT-1): when the two shoulders are weighed, a wall right beside the camera counts as this much arm lost, m (whole at 0 m, nothing at 1 m)")] public float roomSideCostM = 0.4f;
        [Tooltip("8 (CAM-TIGHT-1): ... and a shoulder from which the round cannot reach the point under the crosshair (a wall or a door post beside the muzzle) counts as this much arm lost, m; 0 = off")] public float roomMuzzleCostM = 0.8f;
        [Tooltip("8 (CAM-TIGHT-1): where the muzzle is taken to be, m right, up and ahead of his feet in the view's frame (measured on the rifle: 0.24, 1.26, 0.79)")] public Vector3 roomMuzzleAt = new Vector3(0.24f, 1.26f, 0.79f);
        [Tooltip("8 (CAM-TIGHT-1): no change of shoulder while the view turns faster than this, deg/s ...")] public float roomSwapTurnDegS = 25f;
        [Tooltip("8 (CAM-TIGHT-1, the Lead 12-27): no change of shoulder while a climb carries him (on a wall the change pulled the camera to 0.55 m behind his head and his back filled the picture)")] public bool roomSwapNotCarried = true;
        [Tooltip("8 (CAM-TIGHT-1, the Lead 12-27): in a room the camera lifts so the top of his head stays inside this share of the half picture height (0 = off), and the top of his head is this far over his height, m")] public float roomHeadInK = 0.85f; public float roomHeadTopM = 0.05f;
        [Tooltip("8 (CAM-TIGHT-1, the Lead 12-27): the rule that keeps walls out of the picture never brings the camera nearer than this, m, while there is room behind him (on a wall in a 1.6 m room it brought it to 0.35 m and his back filled the picture)")] public float roomKeepMinM = 1.2f;
        [Tooltip("8 (CAM-TIGHT-1): under a roof the camera's side spot stays this far off a side wall, m (at 0.03 the arm slid along the wall and caught a wall post 0.06 m proud: arm 0.35 m in a 1.6 m room)")] public float roomSideGapM = 0.12f;
        [Tooltip("8 (CAM-TIGHT-1): ... nor for this long after, s ...")] public float roomSwapQuietS = 0.5f;
        [Tooltip("8 (CAM-TIGHT-1): ... unless the shoulder he has is worth less than this, m (then it changes at once)")] public float roomSwapMustM = 0.35f;
        [Tooltip("8 (CAM-TIGHT-1): the pose with no arm behind him turns his view at most this much further down, deg (it was as far as it took to see his hips: up to 50); under 0 = as HULL-PICTURE-1 (view B, tipped: the director picked view A on 12-27, so play keeps this at 15; under 0 is for the probe's -cwClip only)")] public float roomSlotDownMaxDeg = 15f;
        [Tooltip("8 (CAM-TIGHT-1): ... and the camera sits this far over the top of his head, m, a shoulder's width to the side (it was at slotUpM, straight behind his head)")] public float roomSlotOverHeadM = 0.15f;
        [Tooltip("8 (CAM-TIGHT-1): ... to the side by this share of how far it is behind him (0.58 = his head 30 deg left of the middle), never less than roomSlotSideMinM")] public float roomSlotSideK = 0.58f; public float roomSlotSideMinM = 0.18f;
        [Tooltip("8 (HULL-PICTURE-1, a PROPOSAL, the Lead 12-27): under a roof with the wall behind him so near that the arm is under this, m, the camera goes up over his head and looks down at him as in a slot (rule 7); it comes in over the 0.2 m under it; 0 = off (as before)")] public float roomSlotArmM = 0.7f;
        public static CamClip Default => new CamClip();
    }

    public sealed partial class FollowCamera
    {
        // CAM-CLIP opt-in (null = as before)
        [System.NonSerialized] public CamClip Clip;
        // the shader thin things are dithered with (Hold/Resources/CamDither.shader); null = no fade
        public static Shader FadeShader;
        public float OrbitNow => orbitNow;
        public float DistNow => distNow; /* probes only (CAM-TIGHT-1) */ public float HeadLiftNow => headLiftNow; public string RoofHitSay = ""; public bool KeepNow => keepNow;
        public float RiseNow => riseNow;
        public float SideM { get; private set; } // how far the pivot sits out from the head now, m
        public float WantDist { get; private set; }
        public int Faded => fades.Count;

        float fallRate, distNow = -1f, sideNow = 1f, riseNow, orbitNow, lastLookT = -9f; Vector3 lastBody; bool haveBody;
        float rNow, lastYaw, yawVel; Vector3 bodyVel; bool haveYaw;

        void ClipLook(Vector2 d)
        {
            if (d.sqrMagnitude < 0.25f) return;
            lastLookT = Time.time;
            if (orbitNow != 0f) { Yaw += orbitNow; orbitNow = 0f; } // the swing becomes the view: no jump, the mouse goes on from it
        }

        // ---- what blocks ----
        readonly Dictionary<Collider, bool> thinCache = new Dictionary<Collider, bool>();
        public bool Thin(Collider c)
        {
            if (!c) return true;
            if (SeeThrough != null && SeeThrough(c)) return true;
            var rb = c.attachedRigidbody; if (Clip.looseSeeThrough && rb && !rb.isKinematic) return true;
            if (thinCache.TryGetValue(c, out bool t)) return t;
            if (thinCache.Count > 4096) thinCache.Clear();
            float across = float.MaxValue; var sc = c.transform.lossyScale;
            switch (c)
            {
                case CapsuleCollider cc:
                {
                    float a = cc.direction == 0 ? Mathf.Max(Mathf.Abs(sc.y), Mathf.Abs(sc.z)) : cc.direction == 1 ? Mathf.Max(Mathf.Abs(sc.x), Mathf.Abs(sc.z)) : Mathf.Max(Mathf.Abs(sc.x), Mathf.Abs(sc.y));
                    across = 2f * cc.radius * a; break;
                }
                case SphereCollider sp: across = 2f * sp.radius * Mathf.Max(Mathf.Abs(sc.x), Mathf.Max(Mathf.Abs(sc.y), Mathf.Abs(sc.z))); break;
                case BoxCollider bx: { var z = Vector3.Scale(bx.size, sc); across = Mid(Mathf.Abs(z.x), Mathf.Abs(z.y), Mathf.Abs(z.z)); break; }
                case MeshCollider mc when mc.convex && mc.sharedMesh: { var z = Vector3.Scale(mc.sharedMesh.bounds.size, sc); across = Mid(Mathf.Abs(z.x), Mathf.Abs(z.y), Mathf.Abs(z.z)); break; }
            }
            t = across < Clip.thinM; thinCache[c] = t; return t;
        }
        static float Mid(float a, float b, float c) => Mathf.Max(Mathf.Min(a, b), Mathf.Min(Mathf.Max(a, b), c));
        // CAM-TIGHT-1 (the Lead 12-28): the hold's "body keep-out" capsule follows him without being his child. The roof feeler took it for a roof 1.85 m over his feet as he topped out: the room rule pressed the camera 0.25 m down and cut the arm to 1.2 m for a moment (a jolt of 8 to 11 cm off the wall, his head out of the picture 0.58 s). It is his body, not the world (as CrashWatchRig and LedgeFind.Skip have it)
        static readonly System.Collections.Generic.Dictionary<Collider, bool> keepOut = new System.Collections.Generic.Dictionary<Collider, bool>();
        /// <summary>Probes only: on = as before the mend (for a before and after picture)</summary>
        public static bool KeepOutIsWorld;
        // CAM-TIGHT-1's switch (the director's switches file, row cam.tight; reports/gate/SWITCHES.md). OFF (the default) = his camera exactly as before
        // CAM-TIGHT-1 and HULL-CAM-1 round 3: the room rule's first form (RoomW0), the body keep-out capsule felt like any wall, no head lift in a room.
        // Each later CAM-TIGHT-1 line then multiplies by 1 or adds 0 (roofNow and keepNow stay false, the shoulder stays right). ON = CAM-TIGHT-1 as on its branch.
        public static bool TightOn;
        // the switch's check (TRUNK-MERGE-1, office): -camTrace <file> writes the camera's pose every frame at a fixed 50 frames a second (Time.captureFramerate),
        // so a run of today's game and a run with the switch off can be compared line for line. Nothing in the game passes it.
        static readonly string traceTo = TraceArg(); static System.Text.StringBuilder traceSb; static int traceN;
        static string TraceArg() { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-camTrace"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void TraceOne(Vector3 p, Quaternion q)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture; if (traceSb == null) { traceSb = new System.Text.StringBuilder(); Time.captureFramerate = 50; System.IO.File.WriteAllText(traceTo, ""); }
            traceSb.Append(traceN++).Append(' ').Append(p.x.ToString("F4", ci)).Append(' ').Append(p.y.ToString("F4", ci)).Append(' ').Append(p.z.ToString("F4", ci)).Append(' ').Append(q.eulerAngles.y.ToString("F3", ci)).Append(' ').Append(q.eulerAngles.x.ToString("F3", ci)).Append('\n');
            if (traceN % 50 == 0) { System.IO.File.AppendAllText(traceTo, traceSb.ToString()); traceSb.Clear(); }
        }
        static bool KeepOut(Collider c) { if (KeepOutIsWorld || !TightOn) return false; if (!keepOut.TryGetValue(c, out bool k)) { if (keepOut.Count > 4096) keepOut.Clear(); keepOut[c] = k = c.name == "body keep-out"; } return k; }
        bool Mine(Collider c) => Target && (c.transform.IsChildOf(Target.transform) || KeepOut(c));
        bool Blocks(Collider c) => c && !Mine(c) && !Thin(c);

        // the nearest blocking hit along a sphere cast (thin things, the body and what is carried skipped)
        /// <summary>HULL-CAM-1 round 3 (the Checker): a meter for the probe. On: the casts and the time of the camera's pose are summed; off costs two tests a frame</summary>
        public static bool Meter; public static int MeterCasts; public static double MeterMs; static readonly System.Diagnostics.Stopwatch meterSw = new System.Diagnostics.Stopwatch();
        bool ClipCast(Vector3 from, float r, Vector3 dir, float len, out RaycastHit hit)
        {
            if (Meter) MeterCasts++;
            int n = Physics.SphereCastNonAlloc(from, r, dir, castHits, len, ~0, QueryTriggerInteraction.Ignore);
            hit = default; float best = float.MaxValue;
            for (int i = 0; i < n; i++) { var h = castHits[i]; if (h.distance >= best || !Blocks(h.collider)) continue; if (h.distance <= 0f && h.point == Vector3.zero) continue; best = h.distance; hit = h; }
            return best < float.MaxValue;
        }
        static readonly Collider[] overlap = new Collider[16];
        bool InsideSolid(Vector3 p, float r)
        {
            int n = Physics.OverlapSphereNonAlloc(p, r * 0.8f, overlap, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (Blocks(overlap[i])) return true; return false;
        }
        float Radius()
        {
            float near = Clip.nearM, hh = near * Mathf.Tan(Cam.fieldOfView * 0.5f * Mathf.Deg2Rad), hw = hh * Mathf.Max(1f, Cam.aspect);
            return Mathf.Max(Clip.minRadiusM, Mathf.Sqrt(hh * hh + hw * hw + near * near) + 0.02f);
        }
        // how far back the boom may go from the pivot along the facing `rot`
        float BoomRoom(Vector3 pivot, Quaternion rot, float back, float r)
        {
            var dir = rot * Vector3.back; return ClipCast(pivot, r, dir, back, out var h) ? Mathf.Max(0f, h.distance - 0.03f) : back;
        }

        /// <summary>6: true while something else carries him (a climb clip): the fall look-ahead stays out of it.</summary>
        public System.Func<bool> FallLeadOff;
        Vector3 ClipPose(float k, float run, CameraSettings s, out Quaternion rotC)
        {
            if (Meter) meterSw.Restart(); var c = Clip; float dt = Mathf.Max(1e-4f, Time.deltaTime);
            Cam.nearClipPlane = c.nearM; float r = rNow = Radius();
            // 3: the look sets near 0.1 each frame (SurvivalLook); ours goes in right before this camera draws
            if (!nearHooked) { nearHooked = true; UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += NearHook; }
            float up = Mathf.Lerp(s.up, Boom != null ? Boom.up : s.up, k) + HaulUp, right = Mathf.Lerp(s.right, Boom != null ? Boom.right : s.right, k);
            float back = Mathf.Lerp(s.back, Boom != null ? Boom.back : s.back, k) * (1f + s.sprintBack * run) + HaulBack;
            var body = TargetAt; // ANIM-1o: the follow point (Follow null = the walker, as before)
            // the turn and the walk now, for the look ahead (1)
            if (haveYaw) { yawVel = Mathf.Lerp(yawVel, Mathf.DeltaAngle(lastYaw, Yaw + orbitNow) / dt, 1f - Mathf.Exp(-dt / 0.06f)); } lastYaw = Yaw + orbitNow; haveYaw = true;
            if (haveBody) bodyVel = Vector3.Lerp(bodyVel, (body - lastBody) / dt, 1f - Mathf.Exp(-dt / 0.1f));
            if (haveBody && (body - lastBody).sqrMagnitude > 4f) slotNow = 0f; // 7: moved away (a respawn): the slot does not come along
            float h = Target.Settings != null ? Target.Settings.height : 1.8f, br = Target.Settings != null ? Target.Settings.radius : 0.3f;
            // 8: a room (0 with no roof over him: every number below is as before)
            float roomW = RoomW(body, h, up, right, back, r, dt), roomDown = 0f;
            if (roomW > 0f) { up = Mathf.Lerp(up, Mathf.Min(up, c.roomUpM), roomW); right = Mathf.Lerp(right, Mathf.Max(right, c.roomRightM), roomW * roomRightNow) * roomSideNow; roomDown = Mathf.Max(0f, Mathf.Min(Pitch + c.roomDownDeg * roomW, Mathf.Max(Pitch, 60f)) - Pitch); } else right *= roomSideNow; // round 5: the shoulder is the shoulder also once the room rule has eased out (the hold can keep the other one for a moment outside the roof; without this the side jumped back whole in one frame when roomW reached 0)
            { // CAM-TIGHT-1: a low roof presses the camera down before it cuts the arm (the whole boom at this view must end roomRoofClearM under the roof)
                float low = 0f; if (roomW > 0f && c.roomRoofClearM > 0f && roofOverM < 50f && c.roomAnyRoof && keepNow) { float pt = Pitch + roomDown; if (pt > 0f) low = Mathf.Max(0f, up - Mathf.Max(c.roomUpMinM, roofOverM - r - c.roomRoofClearM - (distNow < 0f ? back : Mathf.Min(back, distNow + 0.3f)) * Mathf.Sin(pt * Mathf.Deg2Rad))); }
                upLowNow = Mathf.MoveTowards(upLowNow, low, 1.5f * dt); up -= upLowNow * roomW;
            }
            var head = body + Vector3.up * Mathf.Min(up, h * 0.9f);

            // 4: the side feelers (the boom tried round), only while walking and the mouse still
            float speed = haveBody ? new Vector2(body.x - lastBody.x, body.z - lastBody.z).magnitude / dt : 0f; lastBody = body; haveBody = true;
            bool steer = speed > c.moveMS && Time.time - lastLookT > c.lookQuietS;
            if (steer)
            {
                float roomNow = Room(orbitNow), goal = orbitNow;
                if (Room(0f) >= back * 0.97f) goal = 0f;
                else
                {
                    float best = roomNow;
                    foreach (var a in c.feelDeg) foreach (var sgn in new[] { -1f, 1f })
                    {
                        float o = sgn * a, room = Room(o);
                        if (room > best + c.orbitGainM || (room >= best - 0.05f && Mathf.Abs(o) < Mathf.Abs(goal) && room >= roomNow)) { best = room; goal = o; }
                    }
                }
                orbitNow = Mathf.MoveTowards(orbitNow, goal, c.orbitDegS * dt);
            }
            rotC = Quaternion.Euler(Pitch + roomDown + HaulDown, Yaw + orbitNow, 0f); var yawC = Quaternion.Euler(0f, Yaw + orbitNow, 0f);

            // the pivot: up and over the shoulder, risen in a tight spot; the way from the head to it may be cut (fast in, slow out)
            var pivotFull = body + Vector3.up * (up + riseNow) + yawC * Vector3.right * right;
            var toP = pivotFull - head; float lenP = toP.magnitude, sideWant = 1f;
            if (lenP > 0.01f && ClipCast(head, r, toP / lenP, lenP, out var hp)) { sideWant = Mathf.Clamp01((hp.distance - (roofNow && c.roomAnyRoof ? c.roomSideGapM : 0.03f)) / lenP); LastHit = hp.collider; }
            sideNow = Ease(sideNow, sideWant, dt, 1f);
            var pivot = head + toP * sideNow; SideM = lenP * sideNow;

            // the boom's room behind the pivot
            float room0 = BoomRoom(pivot, rotC, back, r); RoofArmFree = room0; RoofArmNow = -1f; if (roofNow && c.roomAnyRoof && keepNow) { room0 = UnderRoof(pivot, rotC, room0); RoofArmNow = room0; } float wantD = room0; // 8 (round 3): the camera stays in the room
            // 1 ahead: where the turn and the walk will put the boom in t; to be there in time at inMaxMS, start now
            // (the turn's arc is tried at least every 6 deg, up to 90 deg ahead, so a narrow trunk is not stepped over in a quick turn)
            if (c.leadS > 0f && (Mathf.Abs(yawVel) > 5f || bodyVel.sqrMagnitude > 0.04f))
            {
                float aw = Mathf.Abs(yawVel), arc = Mathf.Min(aw * c.leadS, 90f), tEnd = aw > 1e-3f ? Mathf.Min(c.leadS, arc / aw) : c.leadS;
                int n = Mathf.Clamp(Mathf.CeilToInt(arc / 6f), 8, 16);
                for (int i = 1; i <= n; i++)
                {
                    float t = tEnd * i / n, yA = Yaw + orbitNow + yawVel * t; var bA = body + new Vector3(bodyVel.x, 0f, bodyVel.z) * t;
                    var rA = Quaternion.Euler(Pitch + HaulDown, yA, 0f); var pvA = bA + Vector3.up * (up + riseNow) + Quaternion.Euler(0f, yA, 0f) * Vector3.right * right * sideNow;
                    wantD = Mathf.Min(wantD, BoomRoom(pvA, rA, back, r) + c.inMaxMS * 0.7f * t); // (0.7: room for a turn that speeds up)
                }
            }
            // 6: the fall ahead (his arc, not under the ground he will land on)
            bool fallAhead = false;
            if (c.fallLeadS > 0f && (FallLeadOff == null || !FallLeadOff()) && ((!Target.Grounded && bodyVel.y < 0.5f) || (Follow != null && bodyVel.y < -c.fallFromMS)))
            {
                fallAhead = true; float floor = ClipCast(body + Vector3.up * 0.3f, 0.03f, Vector3.down, 30f, out var fh) ? fh.point.y : body.y - 30f;
                for (int i = 1; i <= 16; i++)
                {
                    float t = c.fallLeadS * i / 16f; var bA = body + bodyVel * t + Physics.gravity * (0.5f * t * t); bA.y = Mathf.Max(bA.y, floor);
                    var pvA = bA + Vector3.up * (up + riseNow) + yawC * Vector3.right * right * sideNow;
                    wantD = Mathf.Min(wantD, BoomRoom(pvA, rotC, back, r) + c.fallInMS * c.fallPlan * t);
                    pvA.x = pivot.x; pvA.z = pivot.z; wantD = Mathf.Min(wantD, BoomRoom(pvA, rotC, back, r) + c.fallInMS * c.fallPlan * t); // and straight down (he may lose his way forward in the air)
                }
            }
            WantDist = wantD;
            if (room0 < back - 0.01f && ClipCast(pivot, r, rotC * Vector3.back, back, out var hb)) LastHit = hb.collider;
            // tight: rise (fast in, slow out like the boom)
            float riseWant = room0 < c.minBoomM ? c.riseM * Mathf.Clamp01(1f - room0 / Mathf.Max(0.01f, c.minBoomM)) : 0f; if (roomW > 0f) riseWant *= 1f - roomW; // 8: in a room the pivot does not rise
            riseNow = Mathf.Max(0f, Ease(riseNow, riseWant, dt, c.riseM, true));
            if (roofNow && roomSideNow != sideWant) wantD = Mathf.Min(wantD, Mathf.Lerp(c.roomSwapArmM, back, roomSideNow * roomSideNow)); // 8 (round 3): on the way from one shoulder to the other the arm comes in close behind his head (a strut may stand between the two shoulders); eased like any way in, so the picture does not jump
            if (distNow < 0f) distNow = room0;
            float distWas = distNow; distNow = Ease(distNow, wantD, dt, back);
            // in a fall the way in gathers speed (fallAccel): whole at once, the first frame of a fall moved the picture 9 cm more than the one before
            bool fallIn = fallAhead && distWas > wantD; fallRate = fallIn ? Mathf.MoveTowards(fallRate, c.fallInMS, c.fallAccel * dt) : Mathf.MoveTowards(fallRate, 0f, c.fallAccel * dt);
            if (fallIn) distNow = Mathf.MoveTowards(distWas, wantD, fallRate * dt);
            // never inside a solid: in at once if the eased spot would be
            var want = pivot + rotC * Vector3.back * distNow;
            if (distNow > room0 + 0.02f && InsideSolid(want, r)) { distNow = room0; want = pivot + rotC * Vector3.back * distNow; }

            // the body: never nearer its axis than bodyClearM (up and to the side, not through it)
            var a0 = body + Vector3.up * br; var a1 = body + Vector3.up * Mathf.Max(br, h - br);
            var q = ClosestOnSeg(want, a0, a1); var off = want - q; float clear = Mathf.Max(c.bodyClearM, br + 0.1f);
            if (off.magnitude < clear)
            {
                var flat = new Vector3(off.x, 0f, off.z); if (flat.sqrMagnitude < 1e-4f) flat = yawC * Vector3.right;
                want = q + (off.sqrMagnitude > 1e-6f ? off.normalized : flat.normalized) * clear;
            }
            // 5: the snow top
            if (SnowTop != null) want.y = Mathf.Max(want.y, SnowTop(want.x, want.z) + r + c.snowClearM);
            { // 8 (CAM-TIGHT-1, the Lead 12-27): in a room the top of his head stays inside the frame: where the camera is squeezed close behind him it lifts, as far as the roof lets it
                float lift = 0f;
                if (TightOn && roomW > 0f && c.roomAnyRoof && c.roomHeadInK > 0f && Cam)
                {
                    var top = body + Vector3.up * (h + c.roomHeadTopM); float lim = Mathf.Tan(Cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * c.roomHeadInK; var inv = Quaternion.Inverse(rotC);
                    for (int i = 0; i < 4; i++) { var v = inv * (top - (want + Vector3.up * lift)); if (v.z <= 0.05f) break; float over = v.y - v.z * lim; if (over <= 0.001f) break; lift += over; }
                    float capUp = roofNow && roofOverM < 50f ? Mathf.Max(0f, body.y + roofOverM - r - 0.05f - want.y) : 1.5f; lift = Mathf.Min(lift, capUp);
                    if (lift > 0f && ClipCast(want, r, Vector3.up, lift, out var hl)) lift = Mathf.Max(0f, hl.distance - 0.03f);
                }
                headLiftNow = Mathf.MoveTowards(headLiftNow, lift, 2.5f * dt);
                if (headLiftNow > 0f)
                { // the eased lift too stays under the roof (the Checker 12-27): a lift left over from open sky is cut at once when a roof comes over him
                    if (roofNow && roofOverM < 50f) headLiftNow = Mathf.Min(headLiftNow, Mathf.Max(0f, body.y + roofOverM - r - 0.05f - want.y));
                    if (headLiftNow > 0f && ClipCast(want, r, Vector3.up, headLiftNow, out var hn)) headLiftNow = Mathf.Max(0f, hn.distance - 0.03f);
                }
                want.y += headLiftNow;
            }
            OpenAt = want; OpenRot = rotC;
            // 7: a slot (0 anywhere else: the pose above goes out as it is)
            slotNow = Mathf.MoveTowards(slotNow, c.slotOn ? SlotWant(body, yawC, h, right, back, r) : 0f, dt / Mathf.Max(0.02f, c.slotS));
            if (slotNow > 0f) want = SlotPose(want, body, yawC, right, back, r, ref rotC);
            if (Meter) MeterMs += meterSw.Elapsed.TotalMilliseconds; if (traceTo != null) TraceOne(want, rotC); return want;

            float Room(float o) { var rr = Quaternion.Euler(Pitch + HaulDown, Yaw + o, 0f); var yr = Quaternion.Euler(0f, Yaw + o, 0f); var pv = body + Vector3.up * (up + riseNow) + yr * Vector3.right * right; return BoomRoom(pv, rr, back, r); }
        }

        // ---- 8: a room ----
        public float RoomNow => roomNow; float roomNow, roomRightNow = 1f, roomSideNow = 1f, sideWant = 1f, swapHoldT; bool keepNow; /// <summary>Round 3: while this says yes (the free climber, on a climb) the keep-in part of the room rule stands off: the wider roof feeler took the wall he climbs for a roof and cut the arm (out of the picture 6.4 s under the overhang)</summary>
        [System.NonSerialized] public System.Func<bool> RoomHold; bool roofNow, slotIsRoom; float roofOverM = 99f, upLowNow, headLiftNow, turnT = -9f, hNow = 1.8f;
        /// <summary>Probes only (CAM-TIGHT-1): the roof the rule found, m over his feet (99 = none); how far the roof presses the pivot down, m; whether the shoulder weighed last frame had a blocked muzzle line</summary>
        public float RoofOverM => roofOverM; public float UpLowNow => upLowNow; public bool MuzzleBlockedNow { get; private set; }
        /// <summary>8 (round 3): the shoulder the camera is over, 1 right to -1 left.</summary>
        public float RoomSideNow => roomSideNow;
        /// <summary>8: true while the rule finds a roof over him.</summary>
        public bool RoofNow => roofNow;
        /// <summary>Probes only (round 9): the arm the roof rule gave this frame (-1 = the rule did not act), and the free arm before it</summary>
        public float RoofArmNow { get; private set; } = -1f; public float RoofArmFree { get; private set; }
        /// <summary>Probes only (round 9), not used by the camera: of 8 level ways round a point, how many meet something within `reach`</summary>
        public int SidesClosed(Vector3 at, float reach) { int n = 0; for (int i = 0; i < 8; i++) if (ClipCast(at, 0.05f, Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward, reach, out _)) n++; return n; }
        // round 3: the longest arm (at most `room`) whose end still has a roof over it: under a roof the camera does not go out through a gap in the wall
        float UnderRoof(Vector3 pivot, Quaternion rot, float room) => UnderRoof(pivot, rot, room, out _);
        float UnderRoof(Vector3 pivot, Quaternion rot, float room, out int cutAt)
        {
            cutAt = 0;
            var c = Clip; var dir = rot * Vector3.back;
            // ... and the picture is not cut: of 15 lines through the picture, at most roomCutMax meet something in the near 0.7 of the way to him
            float ty = Mathf.Tan(Cam.fieldOfView * 0.5f * Mathf.Deg2Rad), tx = ty * Cam.aspect, keepMin = Mathf.Max(0.3f, c.roomKeepMinM), bestD = Mathf.Min(room, keepMin); int bestCut = 99;
            for (float d = room; d > keepMin; d -= 0.15f)
            {
                var at = pivot + dir * d; if (!ClipCast(at, c.roomRoofR, Vector3.up, c.roomRoofM, out _)) continue;
                int cut = 0; for (int ix = -2; ix <= 2; ix++) for (int iy = -1; iy <= 1; iy++) if (ClipCast(at, 0.03f, rot * new Vector3(tx * ix * 0.4f, ty * iy * 0.6f, 1f).normalized, d * 0.7f, out _)) cut++;
                if (cut <= c.roomCutMax) { cutAt = cut; return d; }
                if (cut < bestCut) { bestCut = cut; bestD = d; }
            }
            cutAt = bestCut == 99 ? 15 : bestCut; return bestD;
        }
        // CAM-TIGHT-1 switch off: the room rule as it was before CAM-TIGHT-1 (word for word)
        float RoomW0(Vector3 body, float h, float up, float right, float back, float r, float dt)
        {
            var c = Clip; float want = 0f; roofNow = false; keepNow = false; roomRightNow = 1f; roomSideNow = 1f; sideWant = 1f; roofOverM = 99f; // the switch off
            if (haveBody && (body - lastBody).sqrMagnitude > 4f) roomNow = 0f; // moved away (a respawn)
            if (c.roomOn && ClipCast(body + Vector3.up * (h * 0.9f), 0.05f, Vector3.up, Mathf.Max(0.1f, c.roomRoofM - h * 0.9f), out _))
            {
                var yawQ = Quaternion.Euler(0f, Yaw + orbitNow, 0f); var head = body + Vector3.up * Mathf.Min(up, h * 0.9f); var toP = body + Vector3.up * up + yawQ * Vector3.right * right - head; float len = toP.magnitude;
                var pivot = len > 0.01f && ClipCast(head, r, toP / len, len, out var hp) ? head + toP * Mathf.Clamp01((hp.distance - 0.03f) / len) : head + toP;
                want = Mathf.Clamp01((back - BoomRoom(pivot, Quaternion.Euler(Pitch, Yaw + orbitNow, 0f), back, r)) / Mathf.Max(0.05f, back - c.roomFullM));
            }
            roomNow = Mathf.MoveTowards(roomNow, want, dt / Mathf.Max(0.02f, c.roomS)); return Mathf.SmoothStep(0f, 1f, roomNow);
        }
        // how much of the room rule: a roof over him, and how far the wall cuts the boom. Asked of the plain pivot and the plain view, so the answer does not hang on what the camera does about it.
        float RoomW(Vector3 body, float h, float up, float right, float back, float r, float dt)
        {
            if (!TightOn) return RoomW0(body, h, up, right, back, r, dt);
            var c = Clip; float want = 0f, rightWant = 1f; roofNow = false; sideWant = Mathf.Sign(sideWant); keepNow = c.roomKeepIn && (RoomHold == null || !RoomHold());
            if (haveBody && (body - lastBody).sqrMagnitude > 4f) { roomNow = 0f; roomRightNow = 1f; roomSideNow = 1f; sideWant = 1f; } // moved away (a respawn)
            roofOverM = 99f; hNow = h; if (Mathf.Abs(yawVel) > c.roomSwapTurnDegS) turnT = Time.time;
            if (c.roomOn && ClipCast(body + Vector3.up * (h * 0.9f), keepNow ? c.roomRoofR : 0.05f, Vector3.up, Mathf.Max(0.1f, c.roomRoofM - h * 0.9f), out var hRoof))
            {
                roofOverM = h * 0.9f + hRoof.distance + (keepNow ? c.roomRoofR : 0.05f); RoofHitSay = $"{hRoof.collider.name} at {hRoof.point - body} normal {hRoof.normal}";
                var yawQ = Quaternion.Euler(0f, Yaw + orbitNow, 0f); var head = body + Vector3.up * Mathf.Min(up, h * 0.9f); var toP = body + Vector3.up * up + yawQ * Vector3.right * right - head; float len = toP.magnitude;
                var pivot = len > 0.01f && ClipCast(head, r, toP / len, len, out var hp) ? head + toP * Mathf.Clamp01((hp.distance - (c.roomAnyRoof ? c.roomSideGapM : 0.03f)) / len) : head + toP;
                roofNow = true;
                if (c.roomAnyRoof && keepNow)
                {
                    // round 3: the arm the rule has over each shoulder, kept in the room and the picture not cut. The step out to the side only where it costs no arm.
                    float upR = Mathf.Min(up, c.roomUpM) - upLowNow, down = Mathf.Max(0f, Mathf.Min(Pitch + c.roomDownDeg, Mathf.Max(Pitch, 60f)) - Pitch); var rotR = Quaternion.Euler(Pitch + down, Yaw + orbitNow, 0f);
                    var headR = body + Vector3.up * Mathf.Min(upR, h * 0.9f);
                    float ArmAt(float rightM, out int cut, out Vector3 camAt) { var tp = body + Vector3.up * upR + yawQ * Vector3.right * rightM - headR; float l = tp.magnitude; var pv = l > 0.01f && ClipCast(headR, r, tp / l, l, out var hq) ? headR + tp * Mathf.Clamp01((hq.distance - (c.roomAnyRoof ? c.roomSideGapM : 0.03f)) / l) : headR + tp; float arm = UnderRoof(pv, rotR, BoomRoom(pv, rotR, back, r), out cut); camAt = pv + rotR * Vector3.back * arm; return arm; }
                    // CAM-TIGHT-1: a wall right beside the camera on its own side (it fills the picture's edge), and the round's way from the muzzle to the point under the crosshair
                    float SideCost(float sg) { if (c.roomSideCostM <= 0f) return 0f; float reach = Mathf.Abs(right) + 1f; return ClipCast(headR, 0.05f, yawQ * Vector3.right * sg, reach, out var hs) ? c.roomSideCostM * (1f - Mathf.Clamp01((hs.distance - Mathf.Abs(right)) / 1f)) : 0f; }
                    bool MuzzleCut(Vector3 camAt) { if (c.roomMuzzleCostM <= 0f) return false; var fw = rotR * Vector3.forward; var pt = ClipCast(camAt, 0.02f, fw, 60f, out var ha) ? ha.point : camAt + fw * 60f; var chest = body + Vector3.up * c.roomMuzzleAt.y; var mz = body + yawQ * new Vector3(c.roomMuzzleAt.x, c.roomMuzzleAt.y, c.roomMuzzleAt.z); var cm = mz - chest; if (ClipCast(chest, 0.02f, cm.normalized, cm.magnitude, out _)) return false; /* the gun itself is in a wall: not the camera's to mend */ var to = pt - mz; float l = to.magnitude; if (l < 0.3f || Vector3.Dot(to, fw) <= 0f) return false; return ClipCast(mz, 0.02f, to / l, l - 0.15f, out _); }
                    // the shoulder: the side he has now, and the other one; the other only when it is plainly better (a strut beside him on this side cuts the picture at any arm)
                    float outM = Mathf.Max(right, c.roomRightM); float armIn = 0f, armOut = 0f, scoreNow = 0f;
                    for (int pass = 0; pass < 2; pass++)
                    {
                        float sg = pass == 0 ? sideWant : -sideWant; float aI = ArmAt(sg * right, out int cI, out var camI), aO = ArmAt(sg * outM, out int cO, out _);
                        bool mzCut = MuzzleCut(camI); float score = Mathf.Max(aI - c.roomCutCostM * cI, aO - c.roomCutCostM * cO) - SideCost(sg) - (mzCut ? c.roomMuzzleCostM : 0f);
                        if (pass == 0) { armIn = aI; armOut = aO; scoreNow = score; MuzzleBlockedNow = mzCut; }
                        else if (score > scoreNow + c.roomSwapGainM && Time.time >= swapHoldT && !(c.roomSwapNotCarried && FallLeadOff != null && FallLeadOff()) && (Time.time - turnT >= c.roomSwapQuietS || scoreNow < c.roomSwapMustM)) /* CAM-TIGHT-1: not while he turns the view (it went back and forth), unless the shoulder he has is no good at all */ { sideWant = sg; armIn = aI; armOut = aO; swapHoldT = Time.time + c.roomSwapHoldS; }
                    }
                    rightWant = armOut >= armIn - 0.05f ? 1f : 0f; if (rightWant > 0f && c.roomSideClearM > 0f && ClipCast(headR, 0.05f, yawQ * Vector3.right * sideWant, outM + c.roomSideClearM, out _)) rightWant = 0f; // CAM-TIGHT-1: no step out toward a near wall
                    want = 1f; // in full under any roof (the Lead 12-25), as round 2
                }
                else if (c.roomAnyRoof) want = 1f; /* the Lead 12-25: one rule for any roof over his head, also with room behind him */ else want = Mathf.Clamp01((back - BoomRoom(pivot, Quaternion.Euler(Pitch, Yaw + orbitNow, 0f), back, r)) / Mathf.Max(0.05f, back - c.roomFullM));
            }
            if ((!roofNow || !(c.roomAnyRoof && keepNow)) && sideWant < 0f && Time.time >= swapHoldT) { sideWant = 1f; swapHoldT = Time.time + c.roomSwapHoldS; } /* round 5 (the Lead 12-26): the roof lost, or the keep-in off: back to his own shoulder, but never sooner than the hold after the last change (it went back at once: a change 1.2 s after the last on the walk through the mouth) */ roomSideNow = Mathf.MoveTowards(roomSideNow, sideWant, dt / Mathf.Max(0.02f, c.roomSwapS) * 2f);
            roomRightNow = Mathf.MoveTowards(roomRightNow, rightWant, dt / Mathf.Max(0.02f, c.roomS));
            roomNow = Mathf.MoveTowards(roomNow, want, dt / Mathf.Max(0.02f, c.roomS)); return Mathf.SmoothStep(0f, 1f, roomNow);
        }

        // ---- 7: a slot ----
        /// <summary>The pose of rules 1 to 6 this frame, before the slot (gates: the camera's own place is this one wherever SlotNow is 0).</summary>
        public Vector3 OpenAt { get; private set; } public Quaternion OpenRot { get; private set; } = Quaternion.identity;
        public float SlotNow => slotNow; float slotNow;
        // 1 = he stands between a wall behind and a wall in front nearer together than slotM, and the boom of rule 1 has no room. Asked
        // of the plain pivot (no rise), so the answer does not hang on what the camera does about it.
        float SlotWant(Vector3 body, Quaternion yawC, float h, float right, float back, float r)
        {
            float w0 = SlotWant0(body, yawC, h, right, back, r); var c = Clip; slotIsRoom = false; if (w0 >= 1f || !c.roomOn || !roofNow || c.roomSlotArmM <= 0f) return w0;
            // HULL-PICTURE-1 (a proposal): in a room with no arm left behind him (a wall under ~0.6 m at his back) the short arm sat beside his head and he was out of the picture's lower edge
            var pv = body + Vector3.up * Mathf.Min(Settings.up, h * 0.9f) + yawC * Vector3.right * Mathf.Min(right, 0.1f); float room = BoomRoom(pv, yawC * Quaternion.Euler(Pitch, 0f, 0f), back, r);
            float wr = Mathf.Clamp01((c.roomSlotArmM - room) / 0.2f); slotIsRoom = wr > w0; return Mathf.Max(w0, wr);
        }
        float SlotWant0(Vector3 body, Quaternion yawC, float h, float right, float back, float r)
        {
            var c = Clip; float far = c.slotM + 0.3f; var chest = body + Vector3.up * (h * 0.75f);
            if (!ClipCast(chest, 0.05f, yawC * Vector3.back, far, out var hb)) return 0f;
            var n = hb.normal; if (Mathf.Abs(n.y) > 0.5f) return 0f; n.y = 0f; n.Normalize(); // across the slot: the wall's own way, not the view's
            if (!ClipCast(chest, 0.05f, -n, far, out var h0) || !ClipCast(chest, 0.05f, n, far, out var h1) || Mathf.Abs(h1.normal.y) > 0.5f) return 0f;
            float wide = h0.distance + h1.distance + 0.1f; if (wide >= far) return 0f;
            var pivot = body + Vector3.up * Mathf.Min(Settings.up, h * 0.9f) + yawC * Vector3.right * Mathf.Min(right, 0.1f);
            if (BoomRoom(pivot, yawC * Quaternion.Euler(Pitch, 0f, 0f), back, r) >= c.minBoomM) return 0f;
            return Mathf.Clamp01((far - wide) / 0.3f);
        }
        Vector3 SlotPose(Vector3 open, Vector3 body, Quaternion yawC, float right, float back, float r, ref Quaternion rotC)
        {
            var c = Clip; float w = Mathf.SmoothStep(0f, 1f, slotNow);
            // up over his head as far as there is room, then back as far as the wall lets it, the side shift in the same share as the boom
            bool close = roofNow && c.roomAnyRoof && c.roomSlotArmM > 0f && c.roomSlotDownMaxDeg >= 0f; /* CAM-TIGHT-1: in a room the pose is a close one over his shoulder at nearly his own view, not a look down on his head */ float from = 1.2f, up = close ? Mathf.Min(c.slotUpM, hNow + c.roomSlotOverHeadM) : c.slotUpM; if (ClipCast(body + Vector3.up * from, r, Vector3.up, up - from, out var hu)) up = from + Mathf.Max(0f, hu.distance - 0.03f);
            var at = body + Vector3.up * up; float b = ClipCast(at, r, yawC * Vector3.back, c.slotBackM, out var hb) ? Mathf.Max(0f, hb.distance - 0.03f) : c.slotBackM;
            float side = close ? Mathf.Sign(right) * Mathf.Min(Mathf.Abs(right), Mathf.Max(c.roomSlotSideMinM, c.roomSlotSideK * b)) : right * Mathf.Clamp01(b / Mathf.Max(0.01f, back)); at += yawC * Vector3.back * b;
            if (ClipCast(at, r, yawC * Vector3.right * Mathf.Sign(side), Mathf.Abs(side), out var hs)) side = Mathf.Sign(side) * Mathf.Max(0f, hs.distance - 0.03f); at += yawC * Vector3.right * side;
            // the view goes down with it: at the start pitch his hips are just inside the picture; the mouse goes on from there
            float need = Mathf.Atan2(up - c.slotSeeM, Mathf.Max(0.05f, b)) * Mathf.Rad2Deg - Cam.fieldOfView * 0.5f + c.slotEdgeDeg;
            float down = Mathf.Max(0f, need - Settings.startPitchDeg); if (close) down = Mathf.Min(down, c.roomSlotDownMaxDeg); float pitch = Mathf.Max(Pitch, Mathf.Min(Pitch + down, 85f));
            rotC = Quaternion.Slerp(rotC, yawC * Quaternion.Euler(pitch, 0f, 0f), w);
            return Vector3.Lerp(open, at, w);
        }

        // fast in (down), slow out (up); `span` scales the speed cap
        float Ease(float now, float goal, float dt, float span, bool _ = false)
        {
            var c = Clip;
            if (goal < now)
            {
                float next = Mathf.Lerp(now, goal, 1f - Mathf.Exp(-dt / Mathf.Max(1e-3f, c.inS)));
                float cap = c.inMaxMS * dt * Mathf.Clamp01(span / Mathf.Max(0.01f, Settings != null ? Settings.back : 1.85f) + 0.5f);
                return Mathf.Max(next, now - cap);
            }
            return Mathf.Lerp(now, goal, 1f - Mathf.Exp(-dt / Mathf.Max(1e-3f, c.outS)));
        }
        static Vector3 ClosestOnSeg(Vector3 p, Vector3 a, Vector3 b) { var ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)); return a + ab * t; }

        // ---- 2: thin things between the camera and the head, dithered out ----
        sealed class Fade { public Material[] Orig; public Material[] Dith; public float F; public bool On; }
        readonly Dictionary<Renderer, Fade> fades = new Dictionary<Renderer, Fade>();
        readonly Dictionary<Material, Material> dithOf = new Dictionary<Material, Material>();
        readonly HashSet<Renderer> seen = new HashSet<Renderer>(); readonly List<Renderer> drop = new List<Renderer>();
        static readonly List<Renderer> rs = new List<Renderer>();
        MaterialPropertyBlock mpb; static readonly int FadeId = Shader.PropertyToID("_Fade");

        void ClipAfter(Vector3 camAt)
        {
            if (FadeShader == null) FadeShader = Shader.Find("GE/Survival/CamDither");
            if (FadeShader == null || Clip.fadeMax <= 0f) return;
            seen.Clear();
            var head = TargetAt + Vector3.up * (Target.Settings != null ? Target.Settings.height * 0.75f : 1.35f);
            var d = head - camAt; float len = d.magnitude;
            if (len > 0.05f)
            {
                int n = Physics.SphereCastNonAlloc(camAt, 0.12f, d / len, castHits, len, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    var col = castHits[i].collider; if (!col || Mine(col) || !Thin(col)) continue;
                    var root = col.attachedRigidbody ? col.attachedRigidbody.transform : col.transform;
                    root.GetComponentsInChildren(false, rs);
                    foreach (var rd in rs) if (rd is MeshRenderer && !rd.transform.IsChildOf(Target.transform)) seen.Add(rd);
                }
            }
            float step = Time.deltaTime / Mathf.Max(1e-3f, Clip.fadeS);
            foreach (var rd in seen) if (!fades.ContainsKey(rd)) fades[rd] = new Fade();
            drop.Clear();
            foreach (var kv in fades)
            {
                var rd = kv.Key; var f = kv.Value; if (!rd) { drop.Add(rd); continue; }
                f.F = Mathf.MoveTowards(f.F, seen.Contains(rd) ? 1f : 0f, step);
                if (f.F > 0f && !f.On)
                {
                    f.Orig = rd.sharedMaterials; f.Dith = new Material[f.Orig.Length];
                    for (int i = 0; i < f.Orig.Length; i++) f.Dith[i] = DithOf(f.Orig[i]);
                    rd.sharedMaterials = f.Dith; f.On = true;
                }
                if (f.On)
                {
                    mpb ??= new MaterialPropertyBlock(); rd.GetPropertyBlock(mpb); mpb.SetFloat(FadeId, f.F * Clip.fadeMax); rd.SetPropertyBlock(mpb);
                    if (f.F <= 0f) { if (SameAs(rd.sharedMaterials, f.Dith)) rd.sharedMaterials = f.Orig; mpb.SetFloat(FadeId, 0f); rd.SetPropertyBlock(mpb); f.On = false; drop.Add(rd); }
                }
            }
            foreach (var rd in drop) fades.Remove(rd);
        }
        static bool SameAs(Material[] a, Material[] b) { if (a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false; return true; }
        Material DithOf(Material m)
        {
            if (!m) return m; if (dithOf.TryGetValue(m, out var d) && d) return d;
            d = new Material(FadeShader) { name = m.name + " (CAM-CLIP dither)" };
            if (m.HasProperty("_BaseColor")) d.SetColor("_BaseColor", m.GetColor("_BaseColor")); else if (m.HasProperty("_Color")) d.SetColor("_BaseColor", m.GetColor("_Color"));
            if (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap")) { d.SetTexture("_BaseMap", m.GetTexture("_BaseMap")); d.SetTextureScale("_BaseMap", m.GetTextureScale("_BaseMap")); d.SetTextureOffset("_BaseMap", m.GetTextureOffset("_BaseMap")); }
            if (m.HasProperty("_Smoothness")) d.SetFloat("_Smoothness", m.GetFloat("_Smoothness"));
            if (m.HasProperty("_EmissionColor") && m.IsKeywordEnabled("_EMISSION")) d.SetColor("_EmissionColor", m.GetColor("_EmissionColor"));
            // the smooth fade (transparent, blended, no depth) or the old screen dither (opaque, clipped)
            bool soft = Clip == null || Clip.fadeSoft;
            d.SetFloat("_Soft", soft ? 1f : 0f); d.SetFloat("_SrcBlend", soft ? 5f : 1f); d.SetFloat("_DstBlend", soft ? 10f : 0f); d.SetFloat("_ZWrite", soft ? 0f : 1f);
            d.renderQueue = soft ? 3000 : 2450;
            dithOf[m] = d; return d;
        }
        // every faded renderer back to its own materials and the fade materials dropped (they are made again on the next fade)
        /// <summary>The clip's eased state forgotten (boom length, side, rise): after a teleport the next frame starts from the room there is, not from where the last place left it.</summary>
        public void ResetClip() { distNow = -1f; sideNow = 1f; riseNow = 0f; orbitNow = 0f; slotNow = 0f; roomNow = 0f; roomRightNow = 1f; roomSideNow = 1f; sideWant = 1f; fallRate = 0f; haveBody = false; upLowNow = 0f; headLiftNow = 0f; turnT = -9f; }
        public void ResetFades()
        {
            foreach (var kv in fades) if (kv.Key && kv.Value.On && SameAs(kv.Key.sharedMaterials, kv.Value.Dith)) kv.Key.sharedMaterials = kv.Value.Orig;
            fades.Clear(); dithOf.Clear();
        }
        bool nearHooked;
        void NearHook(UnityEngine.Rendering.ScriptableRenderContext _, Camera cam) { if (this && cam == Cam && Clip != null) { cam.nearClipPlane = Clip.nearM; NearDrawn = cam.nearClipPlane; } }
        public float NearDrawn { get; private set; } = -1f;
        void OnDisable() { if (nearHooked) { nearHooked = false; UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= NearHook; } foreach (var kv in fades) if (kv.Key && kv.Value.On && SameAs(kv.Key.sharedMaterials, kv.Value.Dith)) kv.Key.sharedMaterials = kv.Value.Orig; fades.Clear(); }
    }
}
