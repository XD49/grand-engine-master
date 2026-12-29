using System;
using GE.Survival.Core;
using GE.Survival.Hud;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Rig
{
    // HEADLAMP-1 (the director 12-29: "this time make it useful so we can use it", "stick to the head", "turn it on and off, so we can plan how we use it"):
    // a small lamp on a strap round his head. It is a child of the head bone, so whatever poses the body (clip, climb, haul, dodge) carries it.
    // U: on / off. The battery drains only while it is on. Empty, it goes dark and stays on his head; a new power cell makes it full again (the director 12-29: "the power cell instead of remaking the whole lamp").
    // Behind gear.head_lamp, OFF: nothing of this is made. Until the item and its recipe are in the game's tables, the switch itself gives him one at the start.
    [DefaultExecutionOrder(30200)] // after everything that poses the body (the axe 30000, the grip 30100)
    public sealed class HeadLamp : MonoBehaviour
    {
        /// <summary>gear.head_lamp</summary>
        public static bool SwitchOn;
        public static HeadLamp I { get; private set; }

        /// <summary>What a save keeps of it</summary>
        [Serializable] public struct Kept { public bool worn, on; public float leftS; }

        public bool Worn { get; private set; }
        public bool On { get; private set; }
        /// <summary>Seconds of light left</summary>
        public float LeftS { get; private set; }
        public static float FullS => Mathf.Max(1f, HeadLampSettings.Live.batteryMin * 60f);
        public float Share => Mathf.Clamp01(LeftS / FullS);
        /// <summary>Times he switched it, times it ran empty (gates)</summary>
        public int Clicks { get; private set; }
        public int RanOut { get; private set; }

        /// <summary>Takes one power cell from what he carries; false: he has none. The inventory sets this once the item exists; until then (null) the granted cells are used</summary>
        public static Func<bool> TakeCell;
        /// <summary>The stand-in cells left (lamp.debug_cells at the start)</summary>
        public int DebugCells { get; set; }

        /// <summary>What it gives off for whoever looks for light: on or off, the place, which way, how far it is seen, how wide it shines (all of it, the wide pool, in degrees)</summary>
        public struct Signal { public string Kind; public bool On; public Vector3 At, Way; public float FarM, WideDeg; }
        /// <summary>The signal now. Nothing reads it yet (the enemies are not told)</summary>
        public static Signal Shining()
        {
            var g = new Signal { Kind = "light", Way = Vector3.forward }; if (!I || !I.On || !I.centre) return g;
            g.On = true; g.At = I.lens.position; g.Way = I.centre.transform.forward; g.FarM = HeadLampSettings.Live.seenFromM; g.WideDeg = HeadLampSettings.Live.poolDeg; return g;
        }

        // read-outs for gates
        public Transform Head => head;
        public Transform Lens => lens;
        public Light Centre => centre;
        public Light Pool => pool;
        /// <summary>The way the head itself looks now</summary>
        public Vector3 HeadWay => head ? head.rotation * bindToBody * Vector3.forward : Vector3.forward;
        public string Fitted { get; private set; } = "";

        PlayerRig rig; Transform head, gear, lens; Light centre, pool; Material lensMat; Quaternion bindToBody = Quaternion.identity;
        Vector3 bobWay = Vector3.forward, wayNow; bool fresh = true; float near = 5f, sayT = -99f, flick = 1f; string say = ""; GameHud hud; float hudT;
        readonly RaycastHit[] hits = new RaycastHit[16];

        /// <summary>PlayerRig calls it once his body stands; with the switch off it does nothing</summary>
        public static void Begin(PlayerRig rig)
        {
            if (!SwitchOn || !rig || !rig.Mix || rig.GetComponent<HeadLamp>()) return;
            var l = rig.gameObject.AddComponent<HeadLamp>(); l.rig = rig; I = l;
            if (!l.Fit()) { Debug.LogError("HEADLAMP: his body has no head bone; no lamp"); Destroy(l); return; }
            l.Wear(FullS); l.DebugCells = Mathf.RoundToInt(HeadLampSettings.Live.debugCells); // the stand-ins for crafting one and for finding a cell
        }
        void OnDestroy() { if (gear) Destroy(gear.gameObject); if (centre) Destroy(centre.gameObject); if (pool) Destroy(pool.gameObject); if (lensMat) Destroy(lensMat); if (I == this) I = null; }

        // ---------------- having one ----------------
        /// <summary>Puts one on him with this much light left (the crafted one: FullS). It comes switched off</summary>
        public void Wear(float leftS) { Worn = true; LeftS = Mathf.Clamp(leftS, 0f, FullS); Set(false); gear.gameObject.SetActive(Worn); }
        /// <summary>Off his head</summary>
        public Kept TakeOff() { var k = Keep(); Set(false); Worn = false; gear.gameObject.SetActive(false); return k; }
        /// <summary>For a save, and back from it</summary>
        public Kept Keep() => new Kept { worn = Worn, on = On, leftS = LeftS };
        public void Put(Kept k) { if (k.worn) { Wear(k.leftS); Set(k.on); } else TakeOff(); }

        /// <summary>Takes one power cell and makes the lamp full, on or off as it was. False, and no cell is taken: no lamp on his head, the lamp is full already, or he has no cell. For the pack too</summary>
        public bool Refill()
        {
            if (!Worn || LeftS >= FullS || !(TakeCell != null ? TakeCell() : DebugCells-- > 0)) { DebugCells = Mathf.Max(0, DebugCells); return false; }
            LeftS = FullS; Sfx.Play("lamp_on", lens.position, 0.6f, 0.8f); return true;
        }
        /// <summary>U: the switch on the lamp. On an empty lamp it puts in a new power cell if he has one, and lights it</summary>
        public void Click()
        {
            if (!Worn) return;
            if (LeftS <= 0f && !Refill()) { Sfx.Play("lamp_off", lens.position, 0.4f, 1.2f); Tell("the head light needs a power cell"); return; }
            Set(!On); Clicks++; Sfx.Play(On ? "lamp_on" : "lamp_off", lens.position, 0.6f);
        }
        void Set(bool on) { On = on && Worn && LeftS > 0f; fresh = true; Show(On ? 1f : 0f); }
        void Empty() { LeftS = 0f; Set(false); RanOut++; Sfx.Play("lamp_off", lens.position, 0.8f, 0.6f); Tell("the head light is empty"); }
        void Tell(string s) { say = s; sayT = Time.time; }

        void Update()
        {
            var kb = Keyboard.current;
            if (Worn && kb != null && Time.timeScale > 0f && kb.uKey.wasPressedThisFrame) Click();
            if (On) { LeftS -= Time.deltaTime; if (LeftS <= 0f) Empty(); }
            // its charge: a sign with a line that gets shorter, by the HUD's own call (the HUD shows it once its list has the name)
            if (!hud && Time.unscaledTime >= hudT) { hudT = Time.unscaledTime + 1f; hud = FindAnyObjectByType<GameHud>(); }
            if (!hud) return;
            if (Worn) hud.State.Sign(HudName, LeftS, FullS);
            if (Time.time - sayT < 3f && string.IsNullOrEmpty(hud.State.Message)) hud.State.Message = say;
        }
        public const string HudName = "head light";

        // ---------------- the light ----------------
        void LateUpdate()
        {
            if (!On || !head) return;
            var s = HeadLampSettings.Live; float dt = Time.deltaTime; var body = rig.Mix.transform;
            var fwd = body.forward; fwd.y = 0f; if (fwd.sqrMagnitude < 1e-4f) fwd = rig.Player.transform.forward; fwd.y = 0f; var stand = Quaternion.LookRotation(fwd.sqrMagnitude > 1e-4f ? fwd.normalized : Vector3.forward);
            // the head's own way, in his standing frame, its nod smoothed out
            var own = Quaternion.Inverse(stand) * HeadWay; bobWay = fresh ? own : Vector3.Slerp(bobWay, own, 1f - Mathf.Exp(-dt / Mathf.Max(0.001f, s.bobS)));
            // the crosshair's way, inside the head's turn; looked at from behind his back it fades to straight ahead
            var cam = rig.Cam.Cam ? rig.Cam.Cam.transform : rig.Cam.transform; var view = Quaternion.Inverse(stand) * cam.forward;
            float yaw = Mathf.Atan2(view.x, view.z) * Mathf.Rad2Deg, down = -Mathf.Asin(Mathf.Clamp(view.y, -1f, 1f)) * Mathf.Rad2Deg, back = Mathf.InverseLerp(170f, 110f, Mathf.Abs(yaw));
            var look = Quaternion.Euler(Mathf.Clamp(down, -s.upDeg, s.downDeg), Mathf.Clamp(yaw, -s.yawDeg, s.yawDeg) * back, 0f) * Vector3.forward;
            var way = stand * Vector3.Slerp(bobWay, look, s.viewShare);
            wayNow = fresh ? way : Vector3.Slerp(wayNow, way, 1f - Mathf.Exp(-dt / Mathf.Max(0.001f, s.turnS)));
            var rot = Quaternion.LookRotation(wayNow, Vector3.up); var at = lens.position + wayNow * 0.03f;
            centre.transform.SetPositionAndRotation(at, rot);
            pool.transform.SetPositionAndRotation(at + wayNow * s.poolAheadM, Quaternion.AngleAxis(s.poolDownDeg, rot * Vector3.right) * rot);
            // the nearest thing in the bright centre sets how bright it may be there
            float n = s.centreM, off = Mathf.Tan(s.centreDeg * 0.4f * Mathf.Deg2Rad);
            for (int k = 0; k < 5; k++) { var d = rot * new Vector3(k == 1 ? off : k == 2 ? -off : 0f, k == 3 ? off : k == 4 ? -off : 0f, 1f).normalized; n = Mathf.Min(n, Free(at, d, n)); }
            near = fresh ? n : Mathf.Lerp(near, n, 1f - Mathf.Exp(-dt / 0.15f));
            Flicker(s); fresh = false; Show(flick);
        }
        void Flicker(HeadLampSettings s)
        {
            if (Share >= s.flickerShare) { flick = 1f; return; }
            float worse = 1f - Share / Mathf.Max(0.001f, s.flickerShare); // the nearer the end, the more often it drops
            float v = Mathf.PerlinNoise(Time.time * s.flickerHz, 3.7f); flick = v < Mathf.Lerp(0.3f, 0.55f, worse) ? s.flickerLow : 1f;
        }
        void Show(float k)
        {
            if (!centre) return;
            var s = HeadLampSettings.Live; var c = new Color(s.red, s.green, s.blue); bool lit = On;
            centre.enabled = pool.enabled = lit;
            if (lit)
            {
                centre.color = pool.color = c; centre.range = s.centreM; pool.range = s.poolM;
                centre.spotAngle = s.centreDeg; centre.innerSpotAngle = s.centreDeg * 0.25f; pool.spotAngle = s.poolDeg; pool.innerSpotAngle = s.poolDeg * 0.2f;
                float m = Mathf.Max(s.nearFromM, near); centre.intensity = Mathf.Min(s.centreLight, s.nearLight * m * m) * k; pool.intensity = s.poolLight * k;
                centre.shadows = s.shadow > 0.5f ? LightShadows.Soft : LightShadows.None; centre.shadowNearPlane = s.shadowNearM;
            }
            if (lensMat) lensMat.SetColor("_EmissionColor", c * (lit ? 6f * k : 0f));
        }
        float Free(Vector3 at, Vector3 d, float max)
        {
            int n = Physics.RaycastNonAlloc(at, d, hits, max, ~0, QueryTriggerInteraction.Ignore); float best = max; var me = rig.Player.transform;
            for (int i = 0; i < n; i++) if (hits[i].distance < best && !hits[i].collider.transform.IsChildOf(me) && !GE.Survival.AnimMix.LedgeFind.Skip.Contains(hits[i].collider)) best = hits[i].distance;
            return best;
        }

        // ---------------- on the head ----------------
        // The head's shape is read from the body's own mesh (the points the head bone holds), in the pose it was made in, so the strap fits this head and any later one.
        bool Fit()
        {
            var a = rig.Mix.GetComponentInChildren<Animator>(); head = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null; if (!head) return false;
            var made = rig.Settings.mix.body.transform; Transform madeHead = null; foreach (var t in made.GetComponentsInChildren<Transform>(true)) if (t.name == head.name) { madeHead = t; break; }
            if (!madeHead) return false; bindToBody = Quaternion.Inverse(madeHead.rotation) * made.rotation; // his own axes (up, ahead) seen from the bone
            float up = HeadLampSettings.Live.strapUpM, front = 0.11f, rear = -0.1f, side = 0.085f; int seen = 0;
            foreach (var r in rig.Mix.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                int b = Array.IndexOf(r.bones, head); if (b < 0 || !r.sharedMesh || !r.sharedMesh.isReadable) continue;
                var v = r.sharedMesh.vertices; var w = r.sharedMesh.boneWeights; var bind = r.sharedMesh.bindposes[b]; var size = head.lossyScale; float f = -9f, bk = 9f, sd = 0f; int n = 0;
                for (int i = 0; i < v.Length && i < w.Length; i++)
                {
                    if (w[i].boneIndex0 != b || w[i].weight0 < 0.5f) continue; var p = Quaternion.Inverse(bindToBody) * Vector3.Scale(bind.MultiplyPoint3x4(v[i]), size);
                    if (Mathf.Abs(p.y - up) > 0.025f) continue; f = Mathf.Max(f, p.z); bk = Mathf.Min(bk, p.z); sd = Mathf.Max(sd, Mathf.Abs(p.x)); n++;
                }
                if (n >= 6) { front = f; rear = bk; side = sd; seen += n; }
            }
            Fitted = $"{(seen > 0 ? $"{seen} points of the head" : "the body's mesh gave no points: a plain head's size")}: {front * 100f:0.0} cm ahead, {-rear * 100f:0.0} cm behind, {side * 100f:0.0} cm to the side, {up * 100f:0} cm over the joint";
            gear = new GameObject("Head light (HEADLAMP-1)").transform; gear.SetParent(head, false); gear.localRotation = bindToBody; gear.localScale = Inv(head.lossyScale); gear.localPosition = Vector3.Scale(bindToBody * new Vector3(0f, up, 0f), Inv(head.lossyScale));
            if (rig.Settings.headLamp)
            {
                var m = Instantiate(rig.Settings.headLamp, gear, false); foreach (var t in m.GetComponentsInChildren<Transform>()) if (t.name == "lens") lens = t; if (!lens) lens = m.transform;
                var lr = lens.GetComponent<Renderer>(); if (lr) lensMat = lr.material; // its own copy: it glows with the light
            }
            else StandIn(front, rear, side);
            foreach (var r in gear.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // its own case must not shade its light
            centre = Spot("Head light, the bright centre"); pool = Spot("Head light, the wide pool");
            return true;
        }
        // the grey stand-in, until Art's model is set in PlayerRigSettings.headLamp
        void StandIn(float front, float rear, float side)
        {
            var lit = Shader.Find("Universal Render Pipeline/Lit"); var dark = new Material(lit) { name = "head light strap" }; dark.SetColor("_BaseColor", new Color(0.13f, 0.13f, 0.13f)); dark.SetFloat("_Smoothness", 0.2f);
            var grey = new Material(lit) { name = "head light case" }; grey.SetColor("_BaseColor", new Color(0.36f, 0.37f, 0.38f)); grey.SetFloat("_Smoothness", 0.35f);
            lensMat = new Material(lit) { name = "head light lens" }; lensMat.SetColor("_BaseColor", new Color(0.7f, 0.7f, 0.66f)); lensMat.EnableKeyword("_EMISSION"); lensMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            // the strap: a flat band round the head, 2.5 cm high, a few mm off it
            const int N = 24; const float High = 0.0125f, Off = 0.006f; var mid = (front + rear) * 0.5f; float rz = (front - rear) * 0.5f + Off, rx = side + Off; var vs = new Vector3[N * 2]; var ts = new int[N * 12];
            for (int i = 0; i < N; i++)
            {
                float g = i * Mathf.PI * 2f / N; var q = new Vector3(Mathf.Sin(g) * rx, 0f, mid + Mathf.Cos(g) * rz); vs[i * 2] = q - Vector3.up * High; vs[i * 2 + 1] = q + Vector3.up * High;
                int j = (i + 1) % N, o = i * 12; int A = i * 2, B = A + 1, C = j * 2, D = C + 1; int[] both = { A, C, B, B, C, D, A, B, C, B, D, C }; Array.Copy(both, 0, ts, o, 12);
            }
            var band = new Mesh { name = "head light strap", vertices = vs, triangles = ts }; band.RecalculateNormals(); band.RecalculateBounds();
            var bandGo = new GameObject("strap", typeof(MeshFilter), typeof(MeshRenderer)); bandGo.transform.SetParent(gear, false); bandGo.GetComponent<MeshFilter>().sharedMesh = band; bandGo.GetComponent<MeshRenderer>().sharedMaterial = dark;
            Part(PrimitiveType.Cube, "case", new Vector3(0f, 0f, front + Off + 0.015f), Vector3.zero, new Vector3(0.055f, 0.042f, 0.03f), grey);
            Part(PrimitiveType.Cube, "battery", new Vector3(0f, 0f, rear - Off - 0.012f), Vector3.zero, new Vector3(0.06f, 0.036f, 0.024f), grey);
            lens = Part(PrimitiveType.Cylinder, "lens", new Vector3(0f, 0f, front + Off + 0.032f), new Vector3(90f, 0f, 0f), new Vector3(0.032f, 0.004f, 0.032f), lensMat);
        }
        static Vector3 Inv(Vector3 s) => new Vector3(1f / Mathf.Max(1e-5f, s.x), 1f / Mathf.Max(1e-5f, s.y), 1f / Mathf.Max(1e-5f, s.z));
        Transform Part(PrimitiveType t, string name, Vector3 at, Vector3 turn, Vector3 size, Material m)
        {
            var g = GameObject.CreatePrimitive(t); g.name = name; DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(gear, false); g.transform.localPosition = at; g.transform.localEulerAngles = turn; g.transform.localScale = size; g.GetComponent<Renderer>().sharedMaterial = m; return g.transform;
        }
        // the two lights are not under the bone: where they point is eased, not the clip's
        Light Spot(string name) { var l = new GameObject(name).AddComponent<Light>(); l.transform.SetParent(transform, false); l.type = LightType.Spot; l.shadows = LightShadows.None; l.enabled = false; return l; }
    }
}
