using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Pulpit lever box (Art's PH_LeverBox_s0, director-locked art-leverbox-v01) on the deck of each face, wired to the engine.
    // Rule 17: the model is Art's, the spot is the LD's LeverBox_root in the trays module (lever_box_from_ld 1); knobs place it when
    // the LD's empty is missing (lever_box_a / _o / _y / _yaw, south frame). The newest PH_LeverBox_s0_vNN in Art/Props is used
    // (lever_box_ver pins one), so v02 (LB_DialBand on Dial_Red: _RedStart / _RedEnd) drops in with the same node names.
    // Nodes (Art - Lever box game model s0.md): Needle (local Y, +-90 for revs 0..1), Lamp_Shift_0..6, Lamp_Fire_1/3/4/2 (firing order),
    // FuelFill (scale local Z 0..1), Drum_Ratio_0..2 + Drum_Bars_0..2 (local X, 36 deg a digit), Lever (local X, ~50 deg toward the player).
    public class LeverStand : MonoBehaviour
    {
        public static readonly List<LeverStand> All = new List<LeverStand>();
        public int face;
        Transform needle, fuel, lever; Quaternion needleRest, leverRest; Vector3 fuelRest;
        readonly Transform[] ratio = new Transform[3], bars = new Transform[3]; readonly Quaternion[] ratioRest = new Quaternion[3], barsRest = new Quaternion[3];
        readonly float[] ratioAng = new float[3], barsAng = new float[3];
        readonly Material[] shiftLamps = new Material[7], fireLamps = new Material[4]; readonly Color[] shiftBase = new Color[7];
        Material red; float needleAng, leverAng;
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), RedStartId = Shader.PropertyToID("_RedStart"), RedEndId = Shader.PropertyToID("_RedEnd"), PulseId = Shader.PropertyToID("_Pulse");

        // the newest <prefix>_vNN model in Art/Props (a pin knob > 0 picks one)
        public static GameObject Model(string prefix, string pinKnob)
        {
#if UNITY_EDITOR
            int pin = Knobs.GetI(pinKnob, 0); string want = pin > 0 ? $"{prefix}_v{pin:00}" : null, best = null, bestPath = null;
            foreach (var g in UnityEditor.AssetDatabase.FindAssets(prefix + " t:Model", new[] { "Assets/_Game/Art/Props" }))
            {
                var p = UnityEditor.AssetDatabase.GUIDToAssetPath(g); var n = System.IO.Path.GetFileNameWithoutExtension(p);
                if (!n.StartsWith(prefix + "_v") || want != null && n != want) continue;
                if (best == null || string.CompareOrdinal(n, best) > 0) { best = n; bestPath = p; }
            }
            return bestPath != null ? UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(bestPath) : null;
#else
            return Resources.Load<GameObject>("Props/" + prefix + "_v01");
#endif
        }
        static GameObject Model() => Model("PH_LeverBox_s0", "lever_box_ver");

        // Art's Inspection Port (PH_InspectionPort_s0) on each of the LD's InspectionPort_root empties (deck, o -1.0), zero local
        // transform like the lever box. Visual only: the deck collider stays.
        static void MakePorts(Transform root)
        {
            if (Knobs.GetI("inspection_port_on", 1) != 1) return;
            var src = Model("PH_InspectionPort_s0", "inspection_port_ver"); if (!src) { Debug.LogWarning("PLACEHOLDER: no PH_InspectionPort_s0 model in Art/Props"); return; }
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == "InspectionPort_root")
                {
                    var go = Instantiate(src, t, false); go.name = src.name;
                    go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity; go.transform.localScale = Vector3.one;
                    foreach (var c in go.GetComponentsInChildren<Collider>(true)) Destroy(c);
                }
        }

        // after the trays modules are placed: one box per face, on the LD's LeverBox_root (or the knob spot)
        public static void MakeAll(Transform root)
        {
            All.Clear();
            MakePorts(root);
            var src = Model(); if (!src) { Debug.LogWarning("PLACEHOLDER: no PH_LeverBox_s0 model in Art/Props"); return; }
            var spots = new Transform[4];
            if (Knobs.GetI("lever_box_from_ld", 1) == 1)
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == "LeverBox_root") { var p = t.position; spots[Mathf.Abs(p.z) >= Mathf.Abs(p.x) ? (p.z >= 0 ? 0 : 2) : (p.x >= 0 ? 1 : 3)] = t; }
            for (int s = 0; s < 4; s++)
            {
                var go = Instantiate(src); go.name = src.name + "_" + "NESW"[s];
                if (spots[s])
                {
                    go.transform.SetParent(spots[s], false); // the LD parented the box at zero local transform
                    // identity: LeverBox_root already carries the FBX axis turn (adding the model's own -90 X flipped it upside down)
                    go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
                }
                else
                {
                    go.transform.SetParent(root, true);
                    go.transform.position = Layout.FaceToWorld(s, Knobs.Get("lever_box_a", 0f), Knobs.Get("lever_box_y", 3.9f), Knobs.Get("lever_box_o", -1.45f));
                    go.transform.rotation = LayoutModels.FaceRot(s) * Quaternion.Euler(0, Knobs.Get("lever_box_yaw", 180f), 0) * src.transform.rotation;
                }
                AddBodyCollider(go);
                var lb = go.AddComponent<LeverStand>(); lb.face = s; lb.Wire(); All.Add(lb);
            }
        }

        // Art's FBX has no colliders (playtest 2026-12-02: the player walked through the box). One box collider on the root,
        // fitted to the Lectern body (+ plinth) in the box's own space; the lever and the dials stay outside it, so F at the lever works.
        static void AddBodyCollider(GameObject go)
        {
            var body = LayoutModels.Find(go, "Lectern"); var mf = body ? body.GetComponent<MeshFilter>() : null;
            var bc = go.AddComponent<BoxCollider>();
            if (!mf || !mf.sharedMesh) { bc.center = new Vector3(0f, 0f, 0.65f); bc.size = new Vector3(1.24f, 0.78f, 1.3f); return; }
            var mb = mf.sharedMesh.bounds; Bounds b = default; bool first = true;
            for (int i = 0; i < 8; i++)
            {
                var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var p = go.transform.InverseTransformPoint(body.TransformPoint(c));
                if (first) { b = new Bounds(p, Vector3.zero); first = false; } else b.Encapsulate(p);
            }
            bc.center = b.center; bc.size = b.size;
        }

        Transform N(string n) => LayoutModels.Find(gameObject, n);
        Material Own(Transform t) { var r = t ? t.GetComponent<Renderer>() : null; if (!r) return null; var m = r.material; m.EnableKeyword("_EMISSION"); return m; }
        void Wire()
        {
            needle = N("Needle"); if (needle) needleRest = needle.localRotation;
            fuel = N("FuelFill"); if (fuel) fuelRest = fuel.localScale;
            lever = N("Lever"); if (lever) leverRest = lever.localRotation;
            for (int i = 0; i < 3; i++)
            {
                ratio[i] = N("Drum_Ratio_" + i); if (ratio[i]) ratioRest[i] = ratio[i].localRotation;
                bars[i] = N("Drum_Bars_" + i); if (bars[i]) barsRest[i] = bars[i].localRotation;
            }
            for (int i = 0; i < 7; i++) { shiftLamps[i] = Own(N("Lamp_Shift_" + i)); if (shiftLamps[i]) shiftBase[i] = shiftLamps[i].color; }
            int[] order = { 1, 3, 4, 2 }; for (int i = 0; i < 4; i++) fireLamps[i] = Own(N("Lamp_Fire_" + order[i]));
            var dr = N("Dial_Red"); red = dr ? dr.GetComponent<Renderer>()?.material : null;
            OutwardTicks(N("Dial_Ticks"), N("Dial_Face"));
        }

        // v04's Dial_Ticks mesh is inside out (each tick's top faces point into the dial, so they are culled, and the bottom
        // faces z-fight with the dial face): only a few ticks showed in Unity, while Blender (no culling) looked right.
        // Fixed here, not in the FBX: if the tick tops face into the dial, use a flipped copy (one per source mesh).
        // Once Art's mesh faces out this does nothing.
        static readonly Dictionary<Mesh, Mesh> flipped = new Dictionary<Mesh, Mesh>();
        static void OutwardTicks(Transform ticks, Transform face)
        {
            var mf = ticks ? ticks.GetComponent<MeshFilter>() : null; var ff = face ? face.GetComponent<MeshFilter>() : null;
            if (!mf || !mf.sharedMesh || !ff || !ff.sharedMesh) return;
            var src = mf.sharedMesh;
            if (flipped.TryGetValue(src, out var done))
            {
                if (ReferenceEquals(done, null)) return;          // checked before: already faces out
                if (done) { mf.sharedMesh = done; return; }
                flipped.Remove(src);                              // the copy was destroyed (a new play session): make it again
            }
            // the dial's front: the face's biggest flat side, turned toward the ticks (they stand proud of the face)
            var fv = ff.sharedMesh.vertices; var ft = ff.sharedMesh.triangles;
            Vector3 n = Vector3.zero; float best = 0f;
            for (int i = 0; i < ft.Length; i += 3)
            {
                var c = Vector3.Cross(face.TransformPoint(fv[ft[i + 1]]) - face.TransformPoint(fv[ft[i]]), face.TransformPoint(fv[ft[i + 2]]) - face.TransformPoint(fv[ft[i]]));
                if (c.magnitude > best) { best = c.magnitude; n = c.normalized; }
            }
            if (best <= 0f) { flipped[src] = null; return; }
            var tv = src.vertices; var tt = src.triangles;
            float Max(Vector3[] v, Transform t) { float m = float.MinValue; foreach (var p in v) m = Mathf.Max(m, Vector3.Dot(t.TransformPoint(p), n)); return m; }
            if (Max(tv, ticks) < Max(fv, face)) n = -n;
            float top = Max(tv, ticks);
            int outward = 0, inward = 0;
            for (int i = 0; i < tt.Length; i += 3)
            {
                Vector3 a = ticks.TransformPoint(tv[tt[i]]), b = ticks.TransformPoint(tv[tt[i + 1]]), c = ticks.TransformPoint(tv[tt[i + 2]]);
                if (top - Vector3.Dot(a, n) > 0.0005f || top - Vector3.Dot(b, n) > 0.0005f || top - Vector3.Dot(c, n) > 0.0005f) continue; // tops only
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f) outward++; else inward++; // Unity: clockwise is the front
            }
            if (inward <= outward) { flipped[src] = null; return; }
            var m2 = Instantiate(src); m2.name = src.name + "_outward";
            for (int i = 0; i < tt.Length; i += 3) { int k = tt[i + 1]; tt[i + 1] = tt[i + 2]; tt[i + 2] = k; }
            m2.triangles = tt;
            var nm = m2.normals; for (int i = 0; i < nm.Length; i++) nm[i] = -nm[i]; m2.normals = nm;
            var tg = m2.tangents; for (int i = 0; i < tg.Length; i++) tg[i] = new Vector4(-tg[i].x, -tg[i].y, -tg[i].z, tg[i].w); m2.tangents = tg;
            flipped[src] = m2; mf.sharedMesh = m2;
            Debug.Log($"LeverStand: {src.name} was inside out ({inward} of {inward + outward} tick tops faced in); using a flipped copy");
        }

        static Color Grade(int g) => g == 2 ? new Color(1f, 0.78f, 0.3f) : g == 1 ? new Color(0.92f, 0.9f, 0.82f) : g == 3 ? new Color(1f, 0.22f, 0.12f) : new Color(0.5f, 0.58f, 0.66f);
        static void Digits(float v, int n, int[] d) { int k = Mathf.Clamp(Mathf.RoundToInt(v), 0, (int)Mathf.Pow(10, n) - 1); for (int i = n - 1; i >= 0; i--) { d[i] = k % 10; k /= 10; } }
        readonly int[] dig = new int[3];
        void Roll(Transform[] t, Quaternion[] rest, float[] ang, float dt)
        {
            for (int i = 0; i < 3; i++)
            {
                if (!t[i]) continue;
                float want = dig[i] * 36f; ang[i] = Mathf.LerpAngle(ang[i], want, 1f - Mathf.Exp(-12f * dt)); // ~0.25 s ease
                t[i].localRotation = rest[i] * Quaternion.AngleAxis(ang[i] * Knobs.Get("lever_box_drum_sign", -1f), Vector3.right);
            }
        }

        void Update()
        {
            var e = EngineCore.I; if (!e) return;
            float dt = Time.deltaTime; bool open = EngineCore.SideOpen(face), run = e.Running;
            // needle: the same dial as the HUD (HudBurn): heat / RedEnd sweeps -90..+90, so it meets the red band where the HUD's does
            float hv = Mathf.Clamp01(e.Heat / Mathf.Max(1f, e.RedEnd));
            float nWant = run ? Mathf.Lerp(-90f, 90f, hv) : -90f;
            float ease = Knobs.Get("lever_needle_ease", 18f); // Rev Bench knob: 0 = no smoothing (the needle sits on the value)
            needleAng = ease <= 0f ? nWant : Mathf.Lerp(needleAng, nWant, 1f - Mathf.Exp(-ease * dt));
            if (needle) needle.localRotation = needleRest * Quaternion.AngleAxis(needleAng * Knobs.Get("lever_box_needle_sign", 1f), Vector3.up);
            // the moving red zone (v02's LB_DialBand, dial units like the HUD: start = RedStart / RedEnd, end = 1); v01's static band ignores it
            if (red && red.HasProperty(RedStartId))
            {
                red.SetFloat(RedStartId, Mathf.Clamp01(e.RedStart / Mathf.Max(1f, e.RedEnd))); red.SetFloat(RedEndId, 1f);
                red.SetFloat(PulseId, run && e.InRed ? e.Closeness : 0f);
            }
            // shift lamps climb with the revs (3 green, 2 amber, 2 red)
            for (int i = 0; i < 7; i++)
                if (shiftLamps[i]) shiftLamps[i].SetColor(EmissionId, open && run && e.Rev >= (i + 1) / 8f ? shiftBase[i] * 2.5f : Color.black);
            // firing-order row: one lamp per shift this burn, in its grade colour
            for (int i = 0; i < 4; i++)
                if (fireLamps[i]) fireLamps[i].SetColor(EmissionId, open && run && i < e.shifts.Count ? Grade(e.shifts[i]) * 2f : Color.black);
            // fuel glass: the coal in the engine
            if (fuel) { var sc = fuelRest; sc.z *= Mathf.Max(0.001f, Mathf.Clamp01(e.Count / (float)Mathf.Max(1, GameState.Capacity))); fuel.localScale = sc; }
            // drums: the ratio (x.yy, the dot after the first) and the bars if shipped now
            Digits((run ? e.Multiplier : 1f) * 100f, 3, dig); Roll(ratio, ratioRest, ratioAng, dt);
            Digits(run ? e.ForgePreview : 0, 3, dig); Roll(bars, barsRest, barsAng, dt);
            // the lever: pulled down while F is held at this face (ignite or ship)
            var en = Engineer.I; float hold = 0f;
            if (en && en.ShipHold > 0f) { var p = en.transform.position; int q = Mathf.Abs(p.z) >= Mathf.Abs(p.x) ? (p.z >= 0 ? 0 : 2) : (p.x >= 0 ? 1 : 3); if (q == face) hold = en.ShipHold; }
            float lWant = hold * Knobs.Get("lever_box_pull_deg", 50f);
            leverAng = Mathf.Lerp(leverAng, lWant, 1f - Mathf.Exp(-20f * dt));
            if (lever) lever.localRotation = leverRest * Quaternion.AngleAxis(leverAng * Knobs.Get("lever_box_lever_sign", 1f), Vector3.right);
        }
    }
}
