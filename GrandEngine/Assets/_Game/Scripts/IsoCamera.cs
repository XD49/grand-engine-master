using UnityEngine;

namespace GrandEngine
{
    // Third person part 1 (Office brief 9): which view the camera is in. Third = over the shoulder (today's fight
    // camera), Build = the iso view. Owned by the camera, apart from Fight.On, which now only means "gun out /
    // strokes armed". Part 2 (Office brief 12, Lead calls Q1/Q2 locked 12-04): Third is the default, B toggles
    // Build <-> Third (SetMode), the fight key is only the gun (drawing in Build goes to Third, holstering stays),
    // going to Build holsters. The HUD, rev lock and rev gauge follow the gun; the REV view glides from either view
    // and back to it. Player-local view state (world rule 6).
    public enum ViewMode { Third, Build }

    // Orthographic game camera: 35 degrees down, 45 degree yaw, turns in 90 degree steps (art spec).
    public class IsoCamera : MonoBehaviour
    {
        public static ViewMode Mode = ViewMode.Third;
        public static bool Third => Mode == ViewMode.Third;
        // B: Third -> Build holsters the gun and leaves the ghost off (1-0 pick a building); Build -> Third looks the
        // way the iso camera faced.
        public static void SetMode(ViewMode m)
        {
            if (Mode == m) return;
            if (m == ViewMode.Build) { Fight.Holster(); if (Builder.I) Builder.I.on = false; }
            else { Fight.Yaw = I ? I.Yaw : 45f; Fight.Pitch = 15f; }
            Mode = m;
            Telemetry.Log("mode", "view", m.ToString());
        }
        public static IsoCamera I;
        public Transform target;
        public float size = 10f;
        float yaw = 45f, yawTarget = 45f, kick, rumble, burnK;
        public static bool BurnCamOn = true; // T toggles
        Vector3 focus;
        Camera cam;

        public float Yaw => yaw;

        public static IsoCamera Make(Transform target)
        {
            var go = new GameObject("GameCamera_Iso");
            go.tag = "MainCamera";
            var c = go.AddComponent<Camera>();
            c.orthographic = true;
            c.nearClipPlane = 0.1f;
            c.farClipPlane = 300f;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.08f, 0.09f, 0.1f);
            go.AddComponent<AudioListener>();
            var ic = go.AddComponent<IsoCamera>();
            ic.cam = c;
            ic.target = target;
            ic.focus = target.position;
            I = ic;
            return ic;
        }

        public static void Kick(float amount) { if (I) I.kick = Mathf.Max(I.kick, amount); }
        public static void Rumble(float amount) { if (I) I.rumble = Mathf.Max(I.rumble, amount); }

        // C5 spike (coder1/c5-dolly-spike): the view switch as a dolly zoom. Knob cam_dolly 1 = on, 0 = today's switch; F6 flips it
        // in play to compare. Going third -> iso: the lens narrows to cam_dolly_fov while the camera pulls back so the frame stays
        // the same, and it travels to the iso angle; the last cam_dolly_flat of the move blends that narrow perspective into the
        // ortho iso view. Iso -> third is the same path backwards. Times and the lens end are knobs (cam_dolly_*).
        public static int DollyOverride = -1; // F6: -1 = the knob, 0/1 = forced
        public static bool DollyOn => DollyOverride >= 0 ? DollyOverride == 1 : Knobs.GetI("cam_dolly", 1) == 1;
        float dollyK = 1f, thirdFov = 60f; bool customProj;
        void NoCustomProj() { if (customProj) { cam.ResetProjectionMatrix(); customProj = false; } }
        static Matrix4x4 Mix(Matrix4x4 a, Matrix4x4 b, float t) { var m = new Matrix4x4(); for (int i = 0; i < 16; i++) m[i] = Mathf.Lerp(a[i], b[i], t); return m; }

        void DollyView(Quaternion isoRot, Vector3 jitter)
        {
            dollyK = Mathf.MoveTowards(dollyK, Third ? 1f : 0f, Time.unscaledDeltaTime / Mathf.Max(0.05f, Knobs.Get("cam_dolly_s", 1.1f)));
            if (dollyK <= 0f || !target) { cam.orthographic = true; NoCustomProj(); return; }
            float fk = Mathf.SmoothStep(0f, 1f, dollyK);
            float ortho = cam.orthographicSize;
            thirdFov = Mathf.Lerp(thirdFov, Fight.Aiming ? 42f : 60f, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
            // the third-person pose (as FightView): pivot over the right shoulder, the camera dist behind it
            var frot = Quaternion.Euler(Fight.Pitch, Fight.Yaw, 0f);
            var pivot = target.position + Vector3.up * 1.6f + frot * Vector3.right * 1.0f;
            float dist = Fight.Aiming ? 2.2f : 3.8f;
            var back = -(frot * Vector3.forward);
            int mask = ~((1 << Layers.Player) | (1 << Layers.Debris) | (1 << Layers.Wall));
            if (Physics.SphereCast(target.position + Vector3.up * 1.6f, 0.25f, (pivot + back * dist - (target.position + Vector3.up * 1.6f)).normalized, out var hit, dist + 0.6f, mask, QueryTriggerInteraction.Ignore)) dist = Mathf.Max(0.5f, hit.distance - 0.1f);
            // u: 0 = narrow lens at the iso frame, 1 = the third-person camera. The lens moves in log(tan) space, so the
            // zoom speed looks even; the frame (centre, angle, half height) moves with it, and the distance keeps the frame.
            float flat = Mathf.Clamp(Knobs.Get("cam_dolly_flat", 0.2f), 0.01f, 0.9f);
            float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((fk - flat) / (1f - flat)));
            float t0 = Mathf.Tan(Mathf.Clamp(Knobs.Get("cam_dolly_fov", 9f), 1f, 60f) * 0.5f * Mathf.Deg2Rad), t1 = Mathf.Tan(thirdFov * 0.5f * Mathf.Deg2Rad);
            float tv = Mathf.Exp(Mathf.Lerp(Mathf.Log(t0), Mathf.Log(t1), u));
            float h = Mathf.Exp(Mathf.Lerp(Mathf.Log(ortho), Mathf.Log(dist * t1), u));
            var centre = Vector3.Lerp(focus, pivot, u);
            var r = Quaternion.Slerp(isoRot, frot, u);
            cam.orthographic = false;
            cam.fieldOfView = 2f * Mathf.Atan(tv) * Mathf.Rad2Deg;
            transform.rotation = r;
            transform.position = centre - r * Vector3.forward * (h / tv) + r * jitter * ShakeFight;
            DollyDist = h / tv;
            if (fk < flat)
            {
                // the last bit: blend the narrow perspective into the ortho iso projection (same frame, so it can't be seen)
                float a = Mathf.SmoothStep(0f, 1f, fk / flat), asp = cam.aspect, n = cam.nearClipPlane, f = cam.farClipPlane;
                cam.projectionMatrix = Mix(Matrix4x4.Ortho(-ortho * asp, ortho * asp, -ortho, ortho, n, f), Matrix4x4.Perspective(cam.fieldOfView, asp, n, f), a);
                customProj = true;
            }
            else NoCustomProj();
        }
        public static float DollyDist; // the camera's distance from the frame centre now (the spike's limit readout)

        // v8 slice 2: Fight mode swoops from the iso view down to over the Diver's right shoulder (perspective).
        void FightView(Quaternion isoRot, Vector3 jitter)
        {
            if (DollyOn) { DollyView(isoRot, jitter); return; }
            NoCustomProj(); dollyK = Fight.Blend;
            float fb = Fight.Blend;
            if (fb <= 0f || !target) { cam.orthographic = true; return; }
            float fk = Mathf.SmoothStep(0f, 1f, fb);
            float ortho = cam.orthographicSize;
            cam.orthographic = false;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fight.Aiming ? 42f : 60f, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
            float dIso = ortho / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var isoPos = focus - isoRot * Vector3.forward * dIso;
            var frot = Quaternion.Euler(Fight.Pitch, Fight.Yaw, 0f);
            var pivot = target.position + Vector3.up * 1.6f + frot * Vector3.right * 1.0f;
            float dist = Fight.Aiming ? 2.2f : 3.8f;
            var back = -(frot * Vector3.forward);
            int mask = ~((1 << Layers.Player) | (1 << Layers.Debris) | (1 << Layers.Wall)); // wall v3: walls fade instead of pulling the camera in
            if (Physics.SphereCast(target.position + Vector3.up * 1.6f, 0.25f, (pivot + back * dist - (target.position + Vector3.up * 1.6f)).normalized, out var hit, dist + 0.6f, mask, QueryTriggerInteraction.Ignore)) dist = Mathf.Max(0.5f, hit.distance - 0.1f);
            var fpos = pivot + back * dist;
            transform.position = Vector3.Lerp(isoPos, fpos, fk) + transform.rotation * jitter * ShakeFight; // item 12: was 0.15
            transform.rotation = Quaternion.Slerp(isoRot, frot, fk);
        }

        // Playtest 1 item 12: shake in the close views, as a share of the iso view's shake (a closer camera needs less to feel the same)
        public static float ShakeRelic = 0.6f, ShakeFight = 0.5f;
        // F camera v2 (GM camera mockup v2, R1 v2): In = glide to the REV view (the x-ray cut opens at the start, so it is
        // fully open well before the camera gets close), Rev = hold there through the burn, Ship = on a completed lever pull
        // glide to B2 (the beam fires ship_beam_delay_s after the ship), Out = glide back to the play camera, then close the cut.
        // Movement is locked for the whole rev (Engineer.RevLock, playtest 2026-12-02 bug 3). Times and arcs are knobs (relic_cam_*).
        public enum RelicPhase { Off, In, Rev, Ship, Out }
        RelicPhase rp = RelicPhase.Off;
        float rpT, relicK;
        bool relicDismissed, leverShipped, moveHeld;
        Vector3 fromPos; Quaternion fromRot = Quaternion.identity; float fromHFov = 60f, fromShift;
        Vector3 curPos; Quaternion curRot = Quaternion.identity; float curHFov = 60f, curShift;
        public float RelicBlend => relicK;
        public RelicPhase Relic => rp;
        public float RelicT => rpT;

        void OnEnable() { EngineCore.LeverShipped += OnLeverShip; }
        void OnDisable() { EngineCore.LeverShipped -= OnLeverShip; }
        void OnLeverShip(EngineCore e) { if (rp == RelicPhase.In || rp == RelicPhase.Rev) leverShipped = true; }

        void RelicGo(RelicPhase p) { fromPos = curPos; fromRot = curRot; fromHFov = curHFov; fromShift = curShift; rp = p; rpT = 0f; }

        static float Ease(float t) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
        static Vector3 Arc(Vector3 a, Vector3 b, float s, float rise) => Vector3.Lerp(a, b, s) + Vector3.up * rise * Mathf.Sin(Mathf.PI * s);

        // Runs after the iso and fight cameras have placed themselves; takes the camera over while a relic phase is on.
        void RelicCamera(Quaternion isoRot, Vector3 jitter, bool burnView)
        {
            if (!RelicView.CamOn) { rp = RelicPhase.Off; relicK = 0f; RelicView.NoLens(cam); return; }
            var e = EngineCore.I;
            if (rp == RelicPhase.Off && (e == null || !e.Running)) relicDismissed = false; // a new burn may glide in again
            var mv = In.Move(); bool move = mv.sqrMagnitude > 0.25f && !Engineer.RevLock, movePressed = move && !moveHeld; moveHeld = move; // bug 3: a move key no longer leaves the rev view
            // the play camera we glide from and back to: the perspective twin of the iso view, or the fight camera
            Vector3 basePos; Quaternion baseRot; float baseHFov;
            if (Fight.Blend > 0f) { basePos = transform.position; baseRot = transform.rotation; baseHFov = Camera.VerticalToHorizontalFieldOfView(cam.fieldOfView, cam.aspect); }
            else
            {
                float dIso = cam.orthographicSize / Mathf.Tan(30f * Mathf.Deg2Rad);
                basePos = focus - isoRot * Vector3.forward * dIso; baseRot = isoRot; baseHFov = Camera.VerticalToHorizontalFieldOfView(60f, cam.aspect);
            }
            if (rp == RelicPhase.Off) { curPos = basePos; curRot = baseRot; curHFov = baseHFov; curShift = 0f; }
            rpT += Time.deltaTime;
            switch (rp)
            {
                case RelicPhase.Off:
                    if (burnView && !relicDismissed && !Fight.On && Engineer.I != null)
                    {
                        RelicView.ActiveSide = RelicView.SideAt(Engineer.I.transform.position);
                        leverShipped = false;
                        RelicGo(RelicPhase.In);
                    }
                    break;
                case RelicPhase.In:
                case RelicPhase.Rev:
                    if (leverShipped) { leverShipped = false; RelicGo(RelicPhase.Ship); }
                    else if (!burnView || movePressed) { if (movePressed && e != null && e.Running) relicDismissed = true; RelicGo(RelicPhase.Out); }
                    else if (rp == RelicPhase.In && rpT >= Knobs.Get("relic_cam_in_s", 1.3f)) { rp = RelicPhase.Rev; rpT = 0f; }
                    break;
                case RelicPhase.Ship:
                    if (rpT >= Knobs.Get("ship_beam_delay_s", 1.6f) + Knobs.Get("relic_cam_beam_hold_s", 1.0f) || (e != null && e.Running)) RelicGo(RelicPhase.Out);
                    break;
                case RelicPhase.Out:
                    if (rpT >= Knobs.Get("relic_cam_out_s", 1.1f)) { rp = RelicPhase.Off; rpT = 0f; }
                    break;
            }
            // the cut is open the whole time the camera is in or near the engine; it closes only once the camera has left
            RelicView.Xray(RelicView.Sides, rp == RelicPhase.Off ? -1 : RelicView.ActiveSide);
            if (rp == RelicPhase.Off) { RelicView.ActiveSide = -1; relicK = 0f; RelicView.NoLens(cam); return; }
            int side = RelicView.ActiveSide;
            switch (rp)
            {
                case RelicPhase.In:
                {
                    float s = Ease(rpT / Knobs.Get("relic_cam_in_s", 1.3f));
                    curPos = Arc(fromPos, RelicView.Pos(side), s, Knobs.Get("relic_cam_in_arc_m", 2f));
                    curRot = Quaternion.Slerp(fromRot, RelicView.Rot(side), s);
                    curHFov = Mathf.Lerp(fromHFov, RelicView.RevHFov, s); curShift = Mathf.Lerp(fromShift, RelicView.RevShift, s);
                    relicK = s;
                    break;
                }
                case RelicPhase.Rev:
                    curPos = RelicView.Pos(side); curRot = RelicView.Rot(side); curHFov = RelicView.RevHFov; curShift = RelicView.RevShift; relicK = 1f;
                    break;
                case RelicPhase.Ship:
                {
                    float s = Ease(rpT / Knobs.Get("relic_cam_ship_s", 1.2f));
                    curPos = Arc(fromPos, RelicView.ShipPos(side), s, Knobs.Get("relic_cam_ship_arc_m", 1f));
                    curRot = Quaternion.Slerp(fromRot, RelicView.ShipRot(side), s);
                    curHFov = Mathf.Lerp(fromHFov, RelicView.B2HFov, s); curShift = Mathf.Lerp(fromShift, 0f, s);
                    relicK = 1f;
                    break;
                }
                case RelicPhase.Out:
                {
                    float s = Ease(rpT / Knobs.Get("relic_cam_out_s", 1.1f));
                    curPos = Vector3.Lerp(fromPos, basePos, s); curRot = Quaternion.Slerp(fromRot, baseRot, s);
                    curHFov = Mathf.Lerp(fromHFov, baseHFov, s); curShift = Mathf.Lerp(fromShift, 0f, s);
                    relicK = 1f - s;
                    break;
                }
            }
            RelicView.Lens(cam, curHFov, curShift);
            transform.position = curPos + curRot * jitter * ShakeRelic; // Playtest 1 item 12
            transform.rotation = curRot;
        }

        void LateUpdate()
        {
            if (In.Down(K.Build) && Engineer.I && !(Shift.I && Shift.I.Modal) && !Hud.Typing && rp == RelicPhase.Off) SetMode(Third ? ViewMode.Build : ViewMode.Third);
            var kb = UnityEngine.InputSystem.Keyboard.current; // C5 spike: F6 flips the dolly switch on/off to compare
            if (kb != null && kb.f6Key.wasPressedThisFrame && !Hud.Typing) { DollyOverride = DollyOn ? 0 : 1; EngineCore.I?.Flash?.Invoke(DollyOn ? "VIEW SWITCH: DOLLY ZOOM" : "VIEW SWITCH: TODAY'S", new Color(0.6f, 0.85f, 1f)); }
            if (In.Down(K.RotLeft)) yawTarget -= 90f;
            if (In.Down(K.RotRight)) yawTarget += 90f;
            yaw = Mathf.MoveTowardsAngle(yaw, yawTarget, 360f * Time.deltaTime);
            // Burn cam: during a burn at the engine, swoop in low and close; pull back out to build.
            if (In.Down(K.Cam)) BurnCamOn = !BurnCamOn;
            var e = EngineCore.I; var en = Engineer.I;
            bool burnView = BurnCamOn && !Fight.On && e && en && e.Running && e.InReach(en.transform.position);
            // Relic: the burn view is the F camera (REV view, then B2 on the ship) at the side you stand at, that arm cut open.
            bool relic = RelicView.CamOn;
            burnK = Mathf.MoveTowards(burnK, burnView && !relic ? 1f : 0f, Time.deltaTime / 0.6f);
            float k = Mathf.SmoothStep(0, 1, burnK);
            var tp = target ? target.position : focus; var toEng = new Vector3(-tp.x, 0, -tp.z); var want = target ? Vector3.Lerp(tp, tp + (toEng.sqrMagnitude > 0.01f ? toEng.normalized * 2.5f : Vector3.zero) + Vector3.up * 2.2f, k) : focus; // v7.1: swoop toward the wall you stand at
            if (target && Layout.OnStairs(tp, out var outw)) want += outw * Knobs.Get("stair_cam_bias_m", 1.5f); // P2: on the stairs in the face slot, look from further out
            focus = Vector3.Lerp(focus, want, 1f - Mathf.Exp(-6f * Time.deltaTime));
            var rot = Quaternion.Euler(Mathf.Lerp(35f, 22f, k), yaw, 0f);
            float shake = kick + rumble;
            var jitter = shake > 0 ? (Vector3)(Random.insideUnitCircle * shake * 0.35f) : Vector3.zero;
            transform.rotation = rot;
            transform.position = focus - rot * Vector3.forward * Knobs.Get("iso_cam_back_m", 30f) + rot * jitter; // ortho: the distance only sets the depth range. Bug 7: at 60 m the ground was past the URP shadow distance (50 m), so shadows sat at the cut-off and popped as the stairs bias moved the view
            cam.orthographicSize = Mathf.Lerp(size, 6.8f, k) + shake * 0.15f;
            FightView(rot, jitter);
            RelicCamera(rot, jitter, burnView);
            kick = Mathf.MoveTowards(kick, 0, 2.5f * Time.deltaTime);
            rumble = 0f;
            WallFade.Set(cam, target); // wall v3: dither walls between the camera and the Driver
        }
    }
}
