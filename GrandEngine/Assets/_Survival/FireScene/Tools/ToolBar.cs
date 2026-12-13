using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene
{
    // TOOL-1 (12-13, lean first cut for Night1): the tool bar and the head light.
    // Bar: fixed keys 1-7 = axe, shovel, pick, level, matches, kindling, sticks; only the kit's slots show (missing slots hidden);
    // grey icons drawn in code, bottom centre, no words; shows on a change and fades after ~2 s. The dig tools pick Dig2's tool
    // (Dig2's own digit keys are switched off while the bar is up). Kindling / sticks count what the arms hold.
    // Head light: V (J too, one build). A spot on the head that follows the crosshair inside the head's turn (+-60 yaw, +-35 pitch),
    // capped near so the snow at the feet never burns white; no shadows, nothing excluded: the tool and the hands are lit.
    // Kit: SetKit(ids) / SetCount(id, n) (agreed with Coder 4); with no SetKit, Night1's NightScene start kit.
    public sealed class ToolBar : MonoBehaviour
    {
        public static readonly string[] Ids = { "axe", "shovel", "pick", "level", "matches", "kindling", "sticks" };
        public static ToolBar I { get; private set; }
        public ToolBarSettings Settings;
        public string Selected { get; private set; } = "axe";
        public bool LampOn { get; private set; }
        public float Alpha { get; private set; }
        public float LampIntensityNow => lamp && lamp.enabled ? lamp.intensity : 0f;
        public int Shown { get; private set; }

        readonly HashSet<string> kit = new HashSet<string>(); bool kitSet;
        readonly Dictionary<string, int> setCounts = new Dictionary<string, int>();
        WoodFireRig rig; OneRig one; NightScene night; Light lamp, spill, throwL; float shownAt = -99f, fullAt = -99f; string lastSig = ""; // shownAt, fullAt: Time.time
        readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>(); Texture2D white;
        readonly List<string> visible = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            // Night1 only for now: the other wood scenes (and their gates) keep Dig2's 1-5
            var ns = Object.FindAnyObjectByType<NightScene>(); if (!ns) return;
            var r = Object.FindAnyObjectByType<WoodFireRig>(); if (!r || r.GetComponent<ToolBar>()) return;
            r.gameObject.AddComponent<ToolBar>();
        }

        void Awake() { I = this; if (!Settings) Settings = ToolBarSettings.Live; }
        void OnDestroy()
        {
            if (I == this) I = null;
            if (one && one.Dig) one.Dig.DigitKeysOff = false;
            if (lamp) Destroy(lamp.gameObject); if (spill) Destroy(spill.gameObject); if (throwL) Destroy(throwL.gameObject);
            foreach (var t in icons.Values) if (t) Destroy(t); if (white) Destroy(white);
        }

        public void SetKit(IEnumerable<string> ids) { kit.Clear(); foreach (var id in ids) kit.Add(id); kitSet = true; Show(); }
        public void SetCount(string id, int n) { setCounts[id] = n; }
        public bool Has(string id) => kitSet ? kit.Contains(id) : night ? night.Has(id) : id != "matches" || (rig && rig.Matches > 0);
        public void Show() { shownAt = Time.time; } // game time: the gates step it, and a paused game keeps the bar
        public void SetLamp(bool on) { LampOn = on; if (!on) { if (lamp) lamp.enabled = false; if (spill) spill.enabled = false; if (throwL) throwL.enabled = false; } }

        // pick a slot (the keys and the gates): a dig tool goes to Dig2; a missing one says so
        public bool Select(string id)
        {
            if (!rig) return false;
            if (id == "kindling" || id == "sticks") { Show(); return false; } // the arms' counts: nothing to hold up
            if (!Has(id)) { rig.Say($"no {id}"); Show(); return false; }
            Selected = id; Show();
            var dig = one ? one.Dig : null;
            if (dig) switch (id)
            {
                case "axe": dig.SelectTool(Dig2Tool.Axe); break;
                case "shovel": dig.SelectTool(Dig2Tool.Shovel); break;
                case "pick": dig.SelectTool(Dig2Tool.Pick); break;
                case "level": dig.SelectTool(Dig2Tool.Level); break;
            }
            return true;
        }

        int CountOf(string id)
        {
            if (setCounts.TryGetValue(id, out var n)) return n;
            if (!rig) return -1;
            if (id == "matches") return rig.Matches;
            if (id == "kindling" || id == "sticks") { string k = id == "kindling" ? "twig" : "stick"; int c = 0; foreach (var h in rig.Hands) if (h != null && h.Kind == k) c++; return c; }
            return -1;
        }

        void Update()
        {
            if (!rig) rig = GetComponent<WoodFireRig>();
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!night) night = FindAnyObjectByType<NightScene>();
            if (!rig || !one) return;
            if (one.Dig) one.Dig.DigitKeysOff = true;
            // the dig tool can change elsewhere (Night1 puts the axe back): the bar follows
            if (one.Dig && (Selected == "axe" || Selected == "shovel" || Selected == "pick" || Selected == "level"))
            {
                var t = one.Dig.Tool; string now = t == Dig2Tool.Axe ? "axe" : t == Dig2Tool.Shovel ? "shovel" : t == Dig2Tool.Pick ? "pick" : t == Dig2Tool.Level ? "level" : Selected;
                if (now != Selected) { Selected = now; Show(); }
            }
            var kb = Keyboard.current;
            if (kb != null && GE.Survival.Core.CursorGate.Locked)
            {
                var keys = new[] { kb.digit1Key, kb.digit2Key, kb.digit3Key, kb.digit4Key, kb.digit5Key, kb.digit6Key, kb.digit7Key };
                for (int i = 0; i < keys.Length; i++) if (keys[i].wasPressedThisFrame) Select(Ids[i]);
                if (kb.vKey.wasPressedThisFrame || (kb.jKey.wasPressedThisFrame && !(kb.leftAltKey.isPressed || kb.rightAltKey.isPressed))) SetLamp(!LampOn);
            }
            // a change in what shows or the counts brings the bar up; a full slot flashes
            visible.Clear(); var sb = new System.Text.StringBuilder();
            foreach (var id in Ids)
            {
                int c = CountOf(id);
                bool show = id == "kindling" || id == "sticks" ? c > 0 : Has(id);
                if (show) { visible.Add(id); sb.Append(id).Append(c).Append(';'); }
                if ((id == "kindling" && c >= Settings.kindlingMax) || (id == "sticks" && c >= Settings.sticksMax)) if (Time.time - fullAt > 1f) { fullAt = Time.time; Show(); }
            }
            string sig = sb.ToString() + Selected; if (sig != lastSig) { lastSig = sig; Show(); }
            Shown = visible.Count;
            float t0 = Time.time - shownAt, s = Settings.showS, f = Mathf.Max(0.05f, Settings.fadeS);
            Alpha = t0 < s ? 1f : Mathf.Clamp01(1f - (t0 - s) / f);
        }

        void LateUpdate() { Lamp(); }

        void Lamp()
        {
            var s = Settings; var v = one ? one.Valley : null; var cam = v && v.Camera ? v.Camera.Cam : null; var p = v && v.Player ? v.Player.transform : null;
            GE.Survival.WeatherLook.SnowIntensity.LampBeam = LampOn && cam && p;
            if (!LampOn || !cam || !p) { if (lamp) lamp.enabled = false; if (spill) spill.enabled = false; if (throwL) throwL.enabled = false; return; }
            if (!lamp) lamp = MakeSpot("Head light"); if (!spill) spill = MakeSpot("Head light spill"); if (!throwL) throwL = MakeSpot("Head light throw");
            var fwd = p.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 1e-4f ? fwd.normalized : Vector3.forward;
            var head = p.position + Vector3.up * s.headUpM + fwd * s.headForwardM;
            // the crosshair's point (or far out along the look), turned toward from the head, inside the head's turn
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            var aimAt = FakeBounce.Hit(ray.origin, ray.direction, 80f, out var hit) && Vector3.Distance(head, hit) < s.farM ? hit : head + ray.direction * s.farM;
            var body = Quaternion.LookRotation(fwd);
            var local = Quaternion.Inverse(body) * (aimAt - head).normalized;
            float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -s.yawMax, s.yawMax);
            float pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(local.y, -1f, 1f)) * Mathf.Rad2Deg, -s.pitchUpMax, s.pitchDownMax);
            var rot = body * Quaternion.Euler(pitch, yaw, 0f);
            lamp.transform.SetPositionAndRotation(head, rot); spill.transform.SetPositionAndRotation(head, rot);
            // LAMP-B (Lead 12-13): a narrow long throw straight at the aimed point (not capped): the far ground and the snags where you look
            throwL.transform.SetPositionAndRotation(head, Quaternion.LookRotation((aimAt - head).sqrMagnitude > 1e-4f ? (aimAt - head).normalized : rot * Vector3.forward));
            throwL.enabled = s.throwIntensity > 0f; throwL.color = s.lampColour; throwL.range = s.throwRange; throwL.spotAngle = s.throwAngle; throwL.innerSpotAngle = s.throwAngle * s.throwInner; throwL.intensity = s.throwIntensity;
            // the near cap: the nearest thing in the cone sets it (intensity / distance squared = lampCapE there), so no pool burns white
            float near = s.lampRange; var fT = lamp.transform; float off = Mathf.Tan(s.lampAngle * 0.45f * Mathf.Deg2Rad);
            foreach (var d in new[] { fT.forward, (fT.forward + fT.right * off).normalized, (fT.forward - fT.right * off).normalized, (fT.forward + fT.up * off).normalized, (fT.forward - fT.up * off).normalized })
                if (FakeBounce.Hit(fT.position, d, s.lampRange, out var at)) near = Mathf.Min(near, Vector3.Distance(fT.position, at));
            near = Mathf.Max(near, Mathf.Max(s.lampCapFromM, s.lampCapAimShare * Vector3.Distance(head, aimAt))); float cap = Mathf.Clamp(s.lampCapE * near * near / Mathf.Max(1f, s.lampIntensity), s.lampNearMin, 1f); // the light on the nearest snow in the cone stays at lampCapE (the look test torch's 1.2)
            lamp.enabled = true; lamp.color = s.lampColour; lamp.range = s.lampRange; lamp.spotAngle = s.lampAngle; lamp.innerSpotAngle = s.lampAngle * s.lampInner; lamp.intensity = s.lampIntensity * cap;
            spill.enabled = true; spill.color = s.lampColour; spill.range = s.spillRange; spill.spotAngle = s.spillAngle; spill.innerSpotAngle = s.spillAngle * 0.3f; spill.intensity = s.spillIntensity > 0f ? s.spillIntensity : s.lampIntensity * s.spillShare * cap; // the fill is not capped (Lead 12-13): the core is
        }

        Light MakeSpot(string name)
        {
            var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(transform, false);
            l.type = LightType.Spot; l.shadows = LightShadows.None; l.renderMode = LightRenderMode.ForcePixel; l.enabled = false;
            return l;
        }

        // ---------------- the bar (IMGUI: drawn in the screen captures too) ----------------
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || Alpha <= 0.01f || visible.Count == 0) return;
            if (!white) { white = new Texture2D(1, 1); white.SetPixel(0, 0, Color.white); white.Apply(); }
            var s = Settings; float sz = s.slotPx, gap = s.gapPx, w = visible.Count * sz + (visible.Count - 1) * gap;
            float x = (Screen.width - w) * 0.5f, y = Screen.height - s.bottomPx - sz; var c0 = GUI.color;
            bool flash = Time.time - fullAt < 0.8f && Mathf.Repeat(Time.time * 6f, 1f) < 0.5f;
            var small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(sz * 0.22f), alignment = TextAnchor.UpperLeft, padding = new RectOffset(4, 0, 1, 0) };
            var count = new GUIStyle(small) { alignment = TextAnchor.LowerRight, padding = new RectOffset(0, 4, 0, 1), fontSize = Mathf.RoundToInt(sz * 0.26f) };
            foreach (var id in visible)
            {
                var r = new Rect(x, y, sz, sz); int idx = System.Array.IndexOf(Ids, id); int n = CountOf(id);
                bool sel = id == Selected; bool full = (id == "kindling" && n >= s.kindlingMax) || (id == "sticks" && n >= s.sticksMax);
                GUI.color = new Color(0.85f, 0.85f, 0.85f, (sel ? 0.55f : 0.12f) * Alpha); GUI.DrawTexture(new Rect(r.x - 2, r.y - 2, r.width + 4, r.height + 4), white);
                GUI.color = new Color(0.08f, 0.08f, 0.09f, 0.55f * Alpha); GUI.DrawTexture(r, white);
                float g = full && flash ? 1f : sel ? 0.86f : 0.62f;
                GUI.color = new Color(g, g, g, Alpha); GUI.DrawTexture(new Rect(r.x + sz * 0.14f, r.y + sz * 0.14f, sz * 0.72f, sz * 0.72f), Icon(id));
                GUI.color = new Color(0.7f, 0.7f, 0.7f, 0.8f * Alpha); GUI.Label(r, (idx + 1).ToString(), small);
                if (n >= 0) { GUI.color = new Color(0.9f, 0.9f, 0.9f, Alpha); GUI.Label(r, n.ToString(), count); }
                x += sz + gap;
            }
            GUI.color = c0;
        }

        // grey icons drawn in code (32 px, white on clear; tinted by GUI.color)
        Texture2D Icon(string id)
        {
            if (icons.TryGetValue(id, out var t) && t) return t;
            const int N = 32; t = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[N * N];
            void Dot(float x, float y, float r) { for (int j = Mathf.Max(0, (int)(y - r - 1)); j <= Mathf.Min(N - 1, (int)(y + r + 1)); j++) for (int i = Mathf.Max(0, (int)(x - r - 1)); i <= Mathf.Min(N - 1, (int)(x + r + 1)); i++) { float d = Mathf.Sqrt((i - x) * (i - x) + (j - y) * (j - y)); float a = Mathf.Clamp01(r + 0.5f - d); if (a > px[j * N + i].a) px[j * N + i] = new Color(1, 1, 1, a); } }
            void Line(float x0, float y0, float x1, float y1, float r) { int n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2f) + 1; for (int k = 0; k <= n; k++) { float u = k / (float)n; Dot(Mathf.Lerp(x0, x1, u), Mathf.Lerp(y0, y1, u), r); } }
            void Box(float x0, float y0, float x1, float y1) { for (float yy = y0; yy <= y1; yy += 0.5f) Line(x0, yy, x1, yy, 0.6f); }
            switch (id) // y up (row 0 is the bottom)
            {
                case "axe": Line(8, 4, 22, 26, 1.6f); Box(17, 21, 27, 28); Line(26, 20, 29, 29, 1.2f); break;
                case "shovel": Line(16, 30, 16, 12, 1.5f); Line(12, 30, 20, 30, 1.3f); Box(11, 2, 21, 12); break;
                case "pick": Line(16, 3, 16, 26, 1.5f); Line(4, 22, 16, 27, 1.6f); Line(16, 27, 28, 22, 1.6f); break;
                case "level": Box(3, 13, 29, 19); for (int i = 12; i <= 20; i++) Dot(i, 16, 0.2f); break;
                case "matches": Line(12, 3, 18, 22, 1.2f); Dot(19, 25, 3.2f); Line(20, 3, 24, 18, 1.0f); Dot(24.6f, 20.5f, 2.4f); break;
                case "kindling": Line(5, 8, 27, 12, 1.0f); Line(6, 15, 26, 9, 1.0f); Line(8, 20, 25, 24, 1.0f); Line(10, 26, 24, 18, 0.9f); break;
                case "sticks": Line(5, 6, 26, 24, 2.0f); Line(7, 12, 27, 14, 2.0f); Line(4, 20, 25, 28, 2.0f); break;
            }
            // carve the level's bubble out
            if (id == "level") for (int j = 14; j <= 18; j++) for (int i = 13; i <= 19; i++) { float d = Mathf.Sqrt((i - 16) * (i - 16) + (j - 16) * (j - 16)); if (d < 2.4f) px[j * N + i] = new Color(1, 1, 1, 0.15f); }
            t.SetPixels(px); t.Apply(false); icons[id] = t; return t;
        }
    }
}
