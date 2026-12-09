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
        // B: Third -> Build holsters the gun; what you hold stays held (PF-4); Build -> Third looks the
        // way the iso camera faced.
        public static void SetMode(ViewMode m)
        {
            if (m == ViewMode.Build && Ring1FireOnly.On) return; // ZERO-1: no build view in the fire-only build (B and the wheel)
            if (Mode == m) return;
            if (m == ViewMode.Build) { Fight.Holster(); if (I) { I.yaw = I.yawTarget = Mathf.Round(Fight.Yaw / 90f) * 90f; I.yawSet = true; } } // PF-4 item 7: a building in hand stays in hand; PF-6 item 10: it faces the way the third-person camera faced, snapped to 90
            else { Fight.Yaw = I ? I.Yaw : 45f; Fight.Pitch = Fight.RestPitch; }
            Mode = m;
            Telemetry.Log("mode", "view", m.ToString());
        }
        // SCROLL-1 (12-09): the wheel walks one ladder. Third person: out pulls back up to cam_scroll_third_steps steps
        // (cam_scroll_step_m each); one more out glides up into the build view at its closest zoom. Build view: the wheel zooms as
        // before, and in from the closest zoom glides back down behind the character. B uses the same glide (cam_scroll_glide_s).
        // Not while aiming, with a window open, or while down. Movement switches frame at the glide's half-way point (Engineer.Move).
        public static int ThirdStep;
        public static bool ScrollOn => Knobs.Get("cam_scroll_on", 1f) > 0.5f;
        public static float GlideS => ScrollOn ? Mathf.Max(0.05f, Knobs.Get("cam_scroll_glide_s", 0.4f)) : Fight.SwitchTime;
        public static bool ScrollBlocked => Fight.Aiming || Hud.WindowOpen || Hud.Typing || (Shift.I && Shift.I.Modal)
            || (Engineer.I && Players.Get(Engineer.I.id).Dead) || (I && I.rp != RelicPhase.Off);
        // one wheel step (w > 0 = in); true when the ladder used it (the build zoom then skips it)
        public static bool Scroll(float w)
        {
            if (Mathf.Abs(w) < 0.01f || !ScrollOn) return false;
            bool settled = Fight.Blend <= 0f || Fight.Blend >= 1f; // no hand-over mid-glide
            int steps = Mathf.Max(0, Knobs.GetI("cam_scroll_third_steps", 2));
            float zMin = Knobs.Get("build_zoom_min_m", 5f);
            if (Mode == ViewMode.Third)
            {
                if (w > 0f) { if (ThirdStep > 0) ThirdStep--; }
                else if (ThirdStep < steps) ThirdStep++;
                else if (settled) { SetMode(ViewMode.Build); BuildZoom = zMin; Telemetry.Log("cam", "scroll", "build"); }
                return true;
            }
            if (w > 0f && BuildZoom <= zMin + 0.001f)
            {
                if (settled) { SetMode(ViewMode.Third); ThirdStep = steps; Telemetry.Log("cam", "scroll", "third"); }
                return true;
            }
            return false;
        }
        float scrollNext; // a smooth-scrolling pad sends many small ticks: one ladder step per cam_scroll_tick_s
        public static IsoCamera I;
        public Transform target;
        public float size = 10f;
        float yaw = 45f, yawTarget = 45f, kick, rumble, burnK; bool yawSet;
        public static bool BurnCamOn = true; // T toggles
        Vector3 focus;
        Camera cam;

        public float Yaw => yaw;

        // C1-3 part 3: the build camera's tilt, three presets on K.Tilt (P), the start from build_cam_pitch (90 = straight down).
        // The yaw still turns in quarter steps only, so the grid stays square to the screen at every tilt.
        // PF-2: four steps (90 / 60 / 45 / 35), one knob row each: build_cam_pitch_steps_1..4 (0 or less = no step)
        static float[] pitches; static int pitchKv = -1;
        public static float[] Pitches
        {
            get
            {
                if (pitches != null && pitchKv == Knobs.Version) return pitches;
                pitchKv = Knobs.Version; float[] d = { 90f, 60f, 45f, 35f }; var l = new System.Collections.Generic.List<float>();
                for (int i = 0; i < d.Length; i++) { float p = Knobs.Get($"build_cam_pitch_steps_{i + 1}", d[i]); if (p > 0f) l.Add(p); }
                if (l.Count == 0) l.Add(90f);
                return pitches = l.ToArray();
            }
        }
        public static float BuildPitch = -1f;
        public static float NextPitch(float cur)
        {
            int best = 0;
            for (int i = 1; i < Pitches.Length; i++) if (Mathf.Abs(Pitches[i] - cur) < Mathf.Abs(Pitches[best] - cur)) best = i;
            return Pitches[(best + 1) % Pitches.Length];
        }
        // C1-3 part 3: one knob sets the fog and the far tier together (fog_far_m in third person, fog_far_build_m in the build
        // view): past it nothing is drawn (ViewCull.Far). Plain render fog, the background colour, linear from fog_start_frac.
        public static float FogFar => Mode == ViewMode.Build ? Mathf.Max(Knobs.Get("fog_far_build_m", 90f), BuildZoom * Knobs.Get("build_zoom_far_mult", 2.2f)) : Knobs.Get("fog_far_m", 60f);
        // PF-1 (director's first play): the build view's mouse-wheel zoom, the ortho half-height in metres (build_zoom_min_m..max_m).
        // Zoomed out it shows far more than third person; the fog and the far-draw limit widen with it (build_zoom_far_mult).
        public static float BuildZoom = -1f;
        // the fog is round the player: start and end are measured from the camera, so the camera's own distance is added
        // C1-3 review (PC1: no fog in third person): perspective fog is measured from the camera and ends at fog_end_frac of the
        // cull distance, so everything has faded into the fog colour before the cull round the player takes it away. A straight-
        // down ortho view sees the ground at one depth: there the old range stands (camera distance + far) and the cull does it.
        public static void FogRange(float camDist, float far, float startFrac, bool ortho, out float start, out float end)
        {
            far = Mathf.Max(1f, far);
            if (ortho) { end = camDist + far; start = camDist + far * Mathf.Clamp01(startFrac); return; }
            end = far * Mathf.Clamp(Ring1Mood.Dusk ? Knobs.Get("ring1_dusk_fog_end_frac", 0.7f) : Knobs.Get("fog_end_frac", 0.9f), 0.1f, 1f); // 12-09: dusk fog full sooner
            start = Mathf.Min(far * Mathf.Clamp01(startFrac), end - 1f);
        }
        // the fog and the sky behind it, so the far ground fades out instead of cutting off. C1-5b whiteout: fog_white blends the old
        // cold grey (0) towards the lit snow's brightness (1), so in third person the far ground melts into a white sky with no line.
        public static Color FogColor => Ring1Mood.Dusk ? Ring1Mood.DuskSky : Color.Lerp( // ring 1 dusk: the dark blue-grey sky
            new Color(0.34f, 0.37f, 0.4f), new Color(0.86f, 0.88f, 0.9f), Mathf.Clamp01(Knobs.Get("fog_white", 1f)))
            * Mathf.Clamp(Knobs.Get("fog_bright", 1f), 0f, 2f);
        static float stormLook; // the view's eased Storm.Look (ring1_storm_ease_s to come and go)
        static float StormLook { get { stormLook = Mathf.MoveTowards(stormLook, Storm.Look, Time.deltaTime / Mathf.Max(0.1f, Knobs.Get("ring1_storm_ease_s", 8f))); return stormLook; } }
        // 12-09: under the dusk the sky is the DuskSky shader (fog colour at the horizon, a little darker overhead), not the flat clear
        static Material skyMat;
        void DuskSkyOn(bool on)
        {
            if (on && !skyMat) { var sh = Shader.Find("GrandEngine/DuskSky"); if (sh) skyMat = new Material(sh); else on = false; }
            if (on)
            {
                skyMat.SetFloat("_Top", Knobs.Get("ring1_dusk_sky_top", 0.8f)); skyMat.SetFloat("_Band", Mathf.Max(0.05f, Knobs.Get("ring1_dusk_sky_band", 0.6f)));
                if (RenderSettings.skybox != skyMat) RenderSettings.skybox = skyMat;
            }
            var want = on ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            if (cam.clearFlags != want) cam.clearFlags = want;
        }
        void Fog()
        {
            float d = target ? Vector3.Distance(transform.position, target.position) : Knobs.Get("iso_cam_back_m", 30f);
            bool build = Mode == ViewMode.Build; // C1-5b: the build view keeps its thinner fog (its own start)
            FogRange(d, FogFar, build ? Knobs.Get("fog_start_frac_build", 0.35f) : Knobs.Get("fog_start_frac", 0.1f), cam.orthographic, out var s, out var e);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = cam.backgroundColor = FogColor; // the sky is the fog's colour
            DuskSkyOn(Ring1Mood.Dusk && Knobs.Get("ring1_dusk_sky_grad", 1f) > 0f);
            float sk = Mode == ViewMode.Build || Weather.On ? 0f : StormLook; // WX-1: with the weather on, WeatherLook owns the storm look // STORM-1: sight drops to ring1_storm_sight_m round the player
            if (sk > 0f) { e = Mathf.Lerp(e, d + Knobs.Get("ring1_storm_sight_m", 8f), sk); s = Mathf.Min(Mathf.Lerp(s, d * 0.5f, sk), e - 1f); RenderSettings.fogColor = cam.backgroundColor = FogColor * Mathf.Lerp(1f, Knobs.Get("ring1_storm_dark", 0.55f), sk); }
            RenderSettings.fogStartDistance = s;
            RenderSettings.fogEndDistance = e;
            cam.farClipPlane = e + 5f;
        }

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

        // v8 slice 2: Fight mode swoops from the iso view down to over the Diver's right shoulder (perspective).
        void FightView(Quaternion isoRot, Vector3 jitter)
        {
            float fb = Fight.Blend;
            if (fb <= 0f || !target) { cam.orthographic = true; return; }
            float fk = Mathf.SmoothStep(0f, 1f, fb);
            float ortho = cam.orthographicSize;
            cam.orthographic = false;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fight.CamFov, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime)); // fight_cam_* knobs (Coder 2, Fight.cs)
            float dIso = ortho / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var isoPos = focus - isoRot * Vector3.forward * dIso;
            var frot = Quaternion.Euler(Fight.Pitch, Fight.Yaw, 0f);
            var pivot = target.position + Vector3.up * Fight.CamUp + frot * Vector3.right * Fight.CamRight;
            float dist = Fight.CamBack + ThirdStep * Knobs.Get("cam_scroll_step_m", 0.6f); // SCROLL-1: the third-person pull-back steps
            var back = -(frot * Vector3.forward);
            int mask = ~((1 << Layers.Player) | (1 << Layers.Debris) | (1 << Layers.Wall)); // wall v3: walls fade instead of pulling the camera in
            Vector3 fpos;
            if (Fight.CamV2) // CAM-1: a sphere cast from the head to the camera keeps it out of the ground and buildings
            {
                var from = target.position + Vector3.up * Knobs.Get("fight_cam_head_m", 1.6f);
                var to = pivot + back * dist; var ray = to - from; float len = ray.magnitude;
                fpos = len > 0.01f && CamCast(from, Knobs.Get("fight_cam_cast_r_m", 0.2f), ray / len, len, mask, out float hd) ? from + ray / len * hd : to;
            }
            else
            {
                if (Physics.SphereCast(target.position + Vector3.up * Fight.CamUp, 0.25f, (pivot + back * dist - (target.position + Vector3.up * Fight.CamUp)).normalized, out var hit, dist + 0.6f, mask, QueryTriggerInteraction.Ignore)) dist = Mathf.Max(0.3f, Mathf.Min(dist, hit.distance - 0.1f));
                fpos = pivot + back * dist;
            }
            transform.position = Vector3.Lerp(isoPos, fpos, fk) + transform.rotation * jitter * ShakeFight; // item 12: was 0.15
            transform.rotation = Quaternion.Slerp(isoRot, frot, fk);
        }

        // FUN-1b: the CAM-1 cast stops at the first solid thing, but not at moving bodies (a raider behind you, its thrown pieces):
        // those pulled the camera onto your back at close range. cam_cast_skip_mobs 0 = the old cast.
        static readonly RaycastHit[] camHits = new RaycastHit[16];
        public static int CamSkipped; // Play checks
        static bool CamCast(Vector3 from, float r, Vector3 dir, float len, int mask, out float d)
        {
            d = len;
            if (Knobs.GetI("cam_cast_skip_mobs", 1) != 1)
            { if (Physics.SphereCast(from, r, dir, out var h, len, mask, QueryTriggerInteraction.Ignore)) { d = h.distance; return true; } return false; }
            int n = Physics.SphereCastNonAlloc(from, r, dir, camHits, len, mask, QueryTriggerInteraction.Ignore); bool any = false;
            for (int i = 0; i < n; i++)
            {
                var c = camHits[i].collider; if (!c) continue;
                if (c.attachedRigidbody || c.GetComponentInParent<Gleaner>()) { CamSkipped++; continue; }
                if (camHits[i].distance < d) { d = camHits[i].distance; any = true; }
            }
            return any;
        }

        // Playtest 1 item 12: shake in the close views, as a share of the iso view's shake (a closer camera needs less to feel the same)
        public static float ShakeRelic = 0.6f, ShakeFight = 0.5f;
        // F camera v2 (GM camera mockup v2, R1 v2): In = glide to the REV view (the x-ray cut opens at the start, so it is
        // fully open well before the camera gets close), Rev = hold there through the burn, Ship = on a completed lever pull
        // glide to B2 (the beam fires ship_beam_delay_s after the ship), Out = glide back to the play camera, then close the cut.
        // Movement is locked for the whole rev (Engineer.RevLock, playtest 2026-12-02 bug 3). Times and arcs are knobs (relic_cam_*).
        public enum RelicPhase { Off, In, Rev, Ship, Out }
        RelicPhase rp = RelicPhase.Off;
        public static bool InRev => I != null && I.rp == RelicPhase.Rev; // the revving screen (RevScreen) shows only in the held REV view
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
            if (rp == RelicPhase.Off && (e == null || !e.Running || (EngineCore.Continuous && !Engineer.Seated))) relicDismissed = false; // a new burn (smelter: a new step-in) may glide in again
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
                    if (rpT >= Knobs.Get("ship_beam_delay_s", 1.6f) + Knobs.Get("relic_cam_beam_hold_s", 1.0f) || (e != null && e.Running && !EngineCore.Continuous)) RelicGo(RelicPhase.Out); // smelter: the engine stays lit, so the glide plays out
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
            if (In.Down(K.Build) && Engineer.I && !(Shift.I && Shift.I.Modal) && !Hud.Typing && rp == RelicPhase.Off) { bool toThird = !Third; SetMode(Third ? ViewMode.Build : ViewMode.Third); if (toThird) ThirdStep = 0; } // PLAY-0: B lands at third-person step 0 (the wheel lands at the far step)
            if (In.Down(K.RotLeft)) yawTarget -= 90f;
            if (In.Down(K.RotRight)) yawTarget += 90f;
            yaw = Mathf.MoveTowardsAngle(yaw, yawTarget, 360f * Time.deltaTime);
            // Burn cam: during a burn at the engine, swoop in low and close; pull back out to build.
            if (In.Down(K.Cam)) BurnCamOn = !BurnCamOn;
            var e = EngineCore.I; var en = Engineer.I;
            bool burnView = BurnCamOn && !Fight.On && e && en && e.Running && e.InReach(en.transform.position) && (!EngineCore.Continuous || Engineer.Seated); // smelter: only while stepped in
            // Relic: the burn view is the F camera (REV view, then B2 on the ship) at the side you stand at, that arm cut open.
            bool relic = RelicView.CamOn;
            burnK = Mathf.MoveTowards(burnK, burnView && !relic ? 1f : 0f, Time.deltaTime / 0.6f);
            float k = Mathf.SmoothStep(0, 1, burnK);
            var tp = target ? target.position : focus; var toEng = new Vector3(-tp.x, 0, -tp.z); var want = target ? Vector3.Lerp(tp, tp + (toEng.sqrMagnitude > 0.01f ? toEng.normalized * 2.5f : Vector3.zero) + Vector3.up * 2.2f, k) : focus; // v7.1: swoop toward the wall you stand at
            if (target && Layout.OnStairs(tp, out var outw)) want += outw * Knobs.Get("stair_cam_bias_m", 1.5f); // P2: on the stairs in the face slot, look from further out
            focus = Vector3.Lerp(focus, want, 1f - Mathf.Exp(-6f * Time.deltaTime));
            if (!yawSet) { yawSet = true; yaw = yawTarget = Knobs.Get("build_cam_yaw0", 0f); } // M1 v2 C1-1: square to the grid
            if (BuildPitch < 0f) BuildPitch = Knobs.Get("build_cam_pitch", 45f); // PF-3: starts at 45
            if (BuildZoom < 0f) BuildZoom = Knobs.Get("build_zoom_start_m", size);
            bool wheelUsed = false;
            if (Engineer.I && !ScrollBlocked && Mathf.Abs(In.Wheel) > 0.01f && Time.unscaledTime >= scrollNext)
            {
                float zNow = BuildZoom;
                wheelUsed = Scroll(In.Wheel) || BuildZoom != zNow;
                if (wheelUsed) scrollNext = Time.unscaledTime + Knobs.Get("cam_scroll_tick_s", 0.08f);
            }
            if (Mode == ViewMode.Build && !Hud.Typing && !Hud.WindowOpen && !wheelUsed)
            {
                float w = In.Wheel;
                if (Mathf.Abs(w) > 0.01f) BuildZoom *= w > 0f ? 1f / Knobs.Get("build_zoom_step", 1.15f) : Knobs.Get("build_zoom_step", 1.15f);
                BuildZoom = Mathf.Clamp(BuildZoom, Knobs.Get("build_zoom_min_m", 5f), Knobs.Get("build_zoom_max_m", 70f));
            }
            if (Mode == ViewMode.Build && In.Down(K.Tilt) && !Hud.Typing)
            {
                BuildPitch = NextPitch(BuildPitch);
                EngineCore.I?.Flash?.Invoke($"Tilt {BuildPitch:0}", Color.white);
                Telemetry.Log("cam", "pitch", BuildPitch);
            }
            float pitch = Mode == ViewMode.Build ? BuildPitch : 35f; // M1 v2 C1-1: the build camera looks straight down (C1-3 part 3: or a preset)
            var rot = Quaternion.Euler(Mathf.Lerp(pitch, 22f, k), yaw, 0f);
            float shake = kick + rumble;
            var jitter = shake > 0 ? (Vector3)(Random.insideUnitCircle * shake * 0.35f) : Vector3.zero;
            transform.rotation = rot;
            transform.position = focus - rot * Vector3.forward * Knobs.Get("iso_cam_back_m", 30f) + rot * jitter; // ortho: the distance only sets the depth range. Bug 7: at 60 m the ground was past the URP shadow distance (50 m), so shadows sat at the cut-off and popped as the stairs bias moved the view
            cam.orthographicSize = Mathf.Lerp(Mode == ViewMode.Build ? BuildZoom : size, 6.8f, k) + shake * 0.15f; // PF-1: the wheel zooms the build view only
            FightView(rot, jitter);
            RelicCamera(rot, jitter, burnView);
            kick = Mathf.MoveTowards(kick, 0, 2.5f * Time.deltaTime);
            rumble = 0f;
            WallFade.Set(cam, target); // wall v3: dither walls between the camera and the Driver
            Fog();
        }
    }
}
