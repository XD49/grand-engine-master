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
    // Behind gear.head_lamp, OFF: nothing of this is made. ON: he has none at the start; the bench makes one (CrashWatch.CraftSlice.HeadLight), worn at once and empty.
    [DefaultExecutionOrder(30200)] // after everything that poses the body (the axe 30000, the grip 30100)
    public sealed class HeadLamp : MonoBehaviour
    {
        /// <summary>gear.head_lamp</summary>
        public static bool SwitchOn;
        public static HeadLamp I { get; private set; }

        /// <summary>What a save keeps of it</summary>
        [Serializable] public struct Kept { public bool worn, on; public CellPower.Kept cell; }

        public bool Worn { get; private set; }
        public bool On { get; private set; }
        /// <summary>Seconds of light left</summary>
        public float LeftS => Power.LeftS;
        /// <summary>Its power cell: the part any device can use</summary>
        public readonly CellPower Power = new CellPower(() => HeadLampSettings.Live.drainPerS);
        public float Share => Power.Share;
        /// <summary>Times he switched it, times it ran empty (gates)</summary>
        public int Clicks { get; private set; }
        public int RanOut { get; private set; }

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
        Vector3 bobWay = Vector3.forward, wayNow; bool fresh = true, relit = true; float even; Quaternion standWas = Quaternion.identity; float centreC, poolC, ahead, sayT = -99f, flick = 1f; string say = ""; GameHud hud; float hudT;
        readonly RaycastHit[] hits = new RaycastHit[16];

        /// <summary>PlayerRig calls it once his body stands; with the switch off it does nothing</summary>
        public static void Begin(PlayerRig rig)
        {
            if (!SwitchOn || !rig || !rig.Mix || rig.GetComponent<HeadLamp>()) return;
            var l = rig.gameObject.AddComponent<HeadLamp>(); l.rig = rig; I = l;
            if (!l.Fit()) { Debug.LogError("HEADLAMP: his body has no head bone; no lamp"); Destroy(l); return; }
            l.gear.gameObject.SetActive(false); CellPower.DebugCells = Mathf.RoundToInt(HeadLampSettings.Live.debugCells); if (CellPower.DebugCells > 0) l.Wear(); // lamp.debug_cells: a test world without a bench
        }
        void OnDestroy() { if (gear) Destroy(gear.gameObject); if (centre) Destroy(centre.gameObject); if (pool) Destroy(pool.gameObject); if (lensMat) Destroy(lensMat); if (I == this) I = null; }

        // ---------------- having one ----------------
        /// <summary>He has had a lens in his pack since this world began: the bench shows the recipe from then on, also when the lens is gone</summary>
        public bool LensHeld { get; private set; }
        /// <summary>The thing's id in Tables/things.csv: one he finds goes on his head at once, empty, like the made one. While he wears one, another stays in the pack</summary>
        public const string ThingId = "head_lamp";
        void LookInPack()
        {
            if (CellPower.InPack == null) return;
            if (!LensHeld && CellPower.InPack("lens") > 0) LensHeld = true;
            if (Worn || CellPower.InPack(ThingId) <= 0 || !CellPower.TakeCell(ThingId)) return;
            Wear(); Sfx.Play("pickup_rustle", lens.position, 1f, 0.9f); Tell("the head light: worn, and empty (U puts a power cell in)");
        }
        /// <summary>Puts one on him, switched off, with no cell in it (a crafted one) or with this one</summary>
        public void Wear(CellPower.Kept cell = default) { Worn = true; Power.Put(cell); Set(false); gear.gameObject.SetActive(Worn); }
        /// <summary>Off his head</summary>
        public Kept TakeOff() { var k = Keep(); Set(false); Worn = false; gear.gameObject.SetActive(false); return k; }
        /// <summary>For a save, and back from it</summary>
        public Kept Keep() => new Kept { worn = Worn, on = On, cell = Power.Keep() };
        public void Put(Kept k) { if (k.worn) { Wear(k.cell); Set(k.on); } else TakeOff(); }

        /// <summary>Puts one power cell in the empty lamp; it stays off. False, and no cell is taken: no lamp on his head, the lamp still has charge, or he has no cell. For the pack too</summary>
        public bool Refill()
        {
            if (!Worn || !Power.Refill()) return false;
            Sfx.Play("lamp_on", lens.position, 0.6f, 0.8f); return true;
        }
        /// <summary>U: the switch on the lamp. On an empty lamp it puts in a new power cell if he has one, and lights it</summary>
        public void Click()
        {
            if (!Worn) return;
            if (Power.Empty && !Refill()) { Sfx.Play("lamp_off", lens.position, 0.4f, 1.2f); Tell("the head light needs a power cell"); return; }
            Set(!On); Clicks++; Sfx.Play(On ? "lamp_on" : "lamp_off", lens.position, 0.6f);
        }
        void Set(bool on) { On = on && Worn && !Power.Empty; relit = true; Show(On ? 1f : 0f); }
        void Empty() { Set(false); RanOut++; Sfx.Play("lamp_off", lens.position, 0.8f, 0.6f); Tell("the head light is empty"); }
        void Tell(string s) { say = s; sayT = Time.time; }

        void Update()
        {
            LookInPack(); var kb = Keyboard.current;
            if (Worn && kb != null && Time.timeScale > 0f && kb.uKey.wasPressedThisFrame) Click();
            if (On && Power.Drain(Time.deltaTime)) Empty();
            // its charge: a sign with a line that gets shorter, by the HUD's own call (the HUD shows it once its list has the name)
            if (!hud && Time.unscaledTime >= hudT) { hudT = Time.unscaledTime + 1f; hud = FindAnyObjectByType<GameHud>(); }
            if (!hud) return;
            if (Worn) hud.State.Sign(HudName, LeftS, Mathf.Max(1f, Power.FullS));
            if (Time.time - sayT < 3f && string.IsNullOrEmpty(hud.State.Message)) hud.State.Message = say;
        }
        public const string HudName = "head light";

        // ---------------- the light ----------------
        void LateUpdate()
        {
            if (!Worn || !head) { fresh = true; return; } // it keeps its way while it is dark too, so a light switched on in a tumble goes on from there
            var s = HeadLampSettings.Live; float dt = Time.deltaTime; var body = rig.Mix.transform;
            var fwd = body.forward; fwd.y = 0f; if (fwd.sqrMagnitude < 1e-4f) fwd = rig.Player.transform.forward; fwd.y = 0f;
            // his standing frame: which way he faces. Head over heels (the tumble) the body has none, so the last one stands
            var stand = !fresh && body.up.y < 0.7f ? standWas : Quaternion.LookRotation(fwd.sqrMagnitude > 1e-4f ? fwd.normalized : Vector3.forward); standWas = stand;
            // the head's own way, in his standing frame, its nod smoothed out
            var own = Quaternion.Inverse(stand) * HeadWay; bobWay = fresh ? own : Vector3.Slerp(bobWay, own, 1f - Mathf.Exp(-dt / Mathf.Max(0.001f, s.bobS)));
            // the crosshair's way, inside the head's turn; looked at from behind his back it fades to straight ahead
            var cam = rig.Cam.Cam ? rig.Cam.Cam.transform : rig.Cam.transform; var view = Quaternion.Inverse(stand) * cam.forward;
            float yaw = Mathf.Atan2(view.x, view.z) * Mathf.Rad2Deg, down = -Mathf.Asin(Mathf.Clamp(view.y, -1f, 1f)) * Mathf.Rad2Deg, back = Mathf.InverseLerp(170f, 110f, Mathf.Abs(yaw));
            var look = Quaternion.Euler(Mathf.Clamp(down, -s.upDeg, s.downDeg), Mathf.Clamp(yaw, -s.yawDeg, s.yawDeg) * back, 0f) * Vector3.forward;
            var way = stand * Vector3.Slerp(bobWay, look, s.viewShare);
            wayNow = fresh ? way : Vector3.RotateTowards(wayNow, Vector3.Slerp(wayNow, way, 1f - Mathf.Exp(-dt / Mathf.Max(0.001f, s.turnS))), s.turnDegS * Mathf.Deg2Rad * dt, 0f);
            var rot = Quaternion.LookRotation(wayNow, Vector3.up); var at = lens.position + wayNow * 0.03f;
            centre.transform.SetPositionAndRotation(at, Quaternion.AngleAxis(-s.centreUpDeg, rot * Vector3.right) * rot); var down1 = Quaternion.AngleAxis(s.poolDownDeg, rot * Vector3.right) * rot; fresh = false; if (!On) return;
            // the nearest thing straight ahead, to the sides and above sets how bright the centre may be: near snow never burns white, far things still get all of it
            float off = Mathf.Tan(s.centreDeg * 0.4f * Mathf.Deg2Rad), c = s.centreLight, front = s.centreM, cos;
            for (int k = 0; k < 4; k++) { float d = Free(at, rot * new Vector3(k == 1 ? off : k == 2 ? -off : 0f, k == 3 ? off : 0f, 1f).normalized, s.centreM, out cos); if (k == 0) front = d; c = Mathf.Min(c, Most(s, d, cos)); }
            // the wide pool: at a wall right before him (he climbs) it goes back inside his head, evener and brighter, so the wall gets a wide patch and not a dot; never behind him, where it would light his back
            float wall = Mathf.InverseLerp(1.5f, 0.6f, front), go = Mathf.Lerp(s.poolAheadM, -s.wallBackM, wall), e = 1f - Mathf.Exp(-dt / 0.15f); ahead = relit ? go : Mathf.Lerp(ahead, go, e); even = relit ? wall : Mathf.Lerp(even, wall, e);
            float most = Mathf.Lerp(s.poolNearLight, s.wallLight, wall) / Mathf.Max(0.01f, s.nearLight), low = Free(at, down1 * Vector3.forward, s.poolM, out cos), p = Mathf.Min(s.poolLight, most * Mathf.Min(Most(s, low - Mathf.Min(0f, ahead), cos), Most(s, front - Mathf.Min(0f, ahead), 1f)));
            centreC = relit ? c : Mathf.Lerp(centreC, c, e); poolC = relit ? p : Mathf.Lerp(poolC, p, e);
            pool.transform.SetPositionAndRotation(at + wayNow * ahead, down1);
            Flicker(s); relit = false; Show(flick);
        }
        // the most a light may give a thing this far off that it meets at this slant
        static float Most(HeadLampSettings s, float d, float cos) { float m = Mathf.Max(s.nearFromM, d); return s.nearLight * m * m / Mathf.Max(0.5f, cos); }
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
                centre.spotAngle = s.centreDeg; centre.innerSpotAngle = s.centreDeg * s.centreSoft; pool.spotAngle = s.poolDeg; pool.innerSpotAngle = s.poolDeg * Mathf.Lerp(s.poolSoft, s.wallSoft, even);
                centre.intensity = centreC * k; pool.intensity = poolC * k;
                centre.shadows = s.shadow > 0.5f ? LightShadows.Soft : LightShadows.None; centre.shadowNearPlane = s.shadowNearM;
            }
            if (lensMat) lensMat.SetColor("_EmissionColor", c * (lit ? 6f * k : 0f));
        }
        float Free(Vector3 at, Vector3 d, float max, out float cos)
        {
            cos = 1f;
            int n = Physics.RaycastNonAlloc(at, d, hits, max, ~0, QueryTriggerInteraction.Ignore); float best = max; var me = rig.Player.transform;
            for (int i = 0; i < n; i++) if (hits[i].distance < best && !hits[i].collider.transform.IsChildOf(me) && !GE.Survival.AnimMix.LedgeFind.Skip.Contains(hits[i].collider)) { best = hits[i].distance; cos = Mathf.Abs(Vector3.Dot(hits[i].normal, d)); }
            return best;
        }

        // ---------------- on the head ----------------
        // The strap's size is his head's, measured from Mannequin_v03's own points (rows lamp.strap_*); a new head needs new numbers there.
        bool Fit()
        {
            var a = rig.Mix.GetComponentInChildren<Animator>(); head = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null; if (!head) return false;
            var made = rig.Settings.mix.body.transform; Transform madeHead = null; foreach (var t in made.GetComponentsInChildren<Transform>(true)) if (t.name == head.name) { madeHead = t; break; }
            if (!madeHead) return false; bindToBody = Quaternion.Inverse(madeHead.rotation) * made.rotation; // his own axes (up, ahead) seen from the bone
            var hs = HeadLampSettings.Live; float up = hs.strapUpM, front = hs.strapAheadM, rear = -hs.strapBehindM, side = hs.strapSideM;
            Fitted = $"{front * 100f:0.0} cm ahead, {-rear * 100f:0.0} cm behind, {side * 100f:0.0} cm to the side, {up * 100f:0} cm over the joint";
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
