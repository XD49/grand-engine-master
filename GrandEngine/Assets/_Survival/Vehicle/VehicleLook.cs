using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: Art's three grey hulls (ART-VEH-1), stretched to the sizes in the panel. The towed sledge, and a hull that is missing, stay PLACEHOLDER boxes. Only drawn: the solid part is VehicleBody's hull.
    [DefaultExecutionOrder(150)]
    public sealed class VehicleLook : MonoBehaviour
    {
        public sealed class Kit { public Material Hull, Run, Glass, Clear; public Font Font; public Material Sign; }
        public float Bar; // the draw bar of a towed one, m
        Transform root;
        VehicleBody body;
        readonly List<(Transform T, VehicleBody.Place[] On, float Up, bool Turns, bool Rolls, float R)> parts = new List<(Transform, VehicleBody.Place[], float, bool, bool, float)>();
        float rolled;

        public void Build(VehicleBody b, Kit kit)
        {
            body = b;
            if (root) Destroy(root.gameObject);
            parts.Clear();
            root = new GameObject("PLACEHOLDER look").transform;
            root.SetParent(transform, false);
            var s = b.S;
            float hullH = Mathf.Max(0.15f, s.heightM - s.bellyM);
            Transform Box(string n, Vector3 at, Vector3 size, Material m, PrimitiveType type = PrimitiveType.Cube)
            {
                var g = GameObject.CreatePrimitive(type);
                g.name = n;
                Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(root, false);
                g.transform.localPosition = at;
                g.transform.localScale = size;
                g.GetComponent<Renderer>().sharedMaterial = m;
                return g.transform;
            }
            void Part(Transform t, float up, bool turns, bool rolls, float r, params VehicleBody.Place[] on) => parts.Add((t, on, up, turns, rolls, r));
            var P = b.Places;
            Fitted(s, kit);
            if (Art(s, P, kit)) return;
            switch (s.runs)
            {
                case Runs.Wheels:
                {
                    Box("bed", new Vector3(0f, s.bellyM + hullH * 0.2f, 0f), new Vector3(s.widthM * 0.8f, hullH * 0.4f, s.lengthM), kit.Hull);
                    Box("cab", new Vector3(0f, s.bellyM + hullH * 0.7f, s.lengthM * 0.22f), new Vector3(s.widthM * 0.8f, hullH * 0.6f, s.lengthM * 0.3f), kit.Hull);
                    Box("windscreen", new Vector3(0f, s.bellyM + hullH * 0.75f, s.lengthM * 0.372f), new Vector3(s.widthM * 0.7f, hullH * 0.35f, 0.03f), kit.Glass);
                    float r = Mathf.Clamp(s.bellyM + 0.15f, 0.25f, 0.9f);
                    foreach (var c in P)
                    {
                        var hub = new GameObject("wheel").transform;
                        hub.SetParent(root, false);
                        hub.localPosition = c.At + Vector3.up * r;
                        var w = Box("tyre", Vector3.zero, new Vector3(2f * r, 0.16f, 2f * r), kit.Run, PrimitiveType.Cylinder);
                        w.SetParent(hub, false);
                        w.localRotation = Quaternion.Euler(0f, 0f, 90f);
                        // a bar across it, so its turning shows
                        var mark = Box("spoke", Vector3.zero, new Vector3(0.36f, 0.12f, r * 1.7f), kit.Hull);
                        mark.SetParent(hub, false);
                        Part(hub, r, c.Steers, true, r, c);
                    }
                    break;
                }
                case Runs.Tracks:
                {
                    Box("hull", new Vector3(0f, s.bellyM + hullH * 0.35f, 0f), new Vector3(s.widthM * 0.62f, hullH * 0.7f, s.lengthM), kit.Hull);
                    Box("cabin", new Vector3(0f, s.bellyM + hullH * 0.75f, s.lengthM * 0.12f), new Vector3(s.widthM * 0.8f, hullH * 0.5f, s.lengthM * 0.55f), kit.Hull);
                    Box("windscreen", new Vector3(0f, s.bellyM + hullH * 0.8f, s.lengthM * 0.397f), new Vector3(s.widthM * 0.7f, hullH * 0.28f, 0.03f), kit.Glass);
                    float h = Mathf.Max(0.35f, s.bellyM + hullH * 0.25f);
                    for (int side = 0; side < 2; side++)
                    {
                        var on = new[] { P[side * 4], P[side * 4 + 1], P[side * 4 + 2], P[side * 4 + 3] };
                        Part(Box("track", new Vector3(on[0].At.x, h * 0.5f, 0f), new Vector3(on[0].HalfWide * 2f, h, s.lengthM * 0.95f), kit.Run), h * 0.5f, false, false, 0f, on);
                    }
                    break;
                }
                case Runs.SkisAndTrack:
                {
                    Box("tunnel", new Vector3(0f, s.bellyM + hullH * 0.25f, -s.lengthM * 0.15f), new Vector3(0.5f, hullH * 0.5f, s.lengthM * 0.7f), kit.Hull);
                    Box("nose", new Vector3(0f, s.bellyM + hullH * 0.35f, s.lengthM * 0.25f), new Vector3(s.widthM * 0.6f, hullH * 0.7f, s.lengthM * 0.4f), kit.Hull);
                    Box("screen", new Vector3(0f, s.bellyM + hullH * 0.85f, s.lengthM * 0.2f), new Vector3(s.widthM * 0.5f, hullH * 0.35f, 0.04f), kit.Glass);
                    Box("bars", new Vector3(0f, s.bellyM + hullH * 0.8f, s.lengthM * 0.12f), new Vector3(s.widthM * 0.75f, 0.05f, 0.05f), kit.Run);
                    foreach (var c in P) if (c.Steers) Part(Box("ski", c.At + Vector3.up * 0.04f, new Vector3(0.2f, 0.06f, s.lengthM * 0.42f), kit.Run), 0.04f, true, false, 0f, c);
                    var tr = P.FindAll(c => c.Pulls).ToArray();
                    Part(Box("track", new Vector3(0f, s.bellyM * 0.5f + 0.04f, -s.lengthM * 0.24f), new Vector3(0.42f, s.bellyM + 0.08f, s.lengthM * 0.5f), kit.Run), s.bellyM * 0.5f + 0.04f, false, false, 0f, tr);
                    break;
                }
                default:
                {
                    Box("deck", new Vector3(0f, s.bellyM + 0.05f, 0f), new Vector3(s.widthM, 0.1f, s.lengthM), kit.Hull);
                    Box("load", new Vector3(0f, s.bellyM + 0.1f + (hullH - 0.1f) * 0.5f, -0.05f), new Vector3(s.widthM * 0.8f, Mathf.Max(0.1f, hullH - 0.1f), s.lengthM * 0.8f), kit.Run);
                    for (int side = 0; side < 2; side++)
                        Part(Box("runner", new Vector3(P[side * 3].At.x, s.bellyM * 0.5f, 0f), new Vector3(0.1f, s.bellyM, s.lengthM * 1.05f), kit.Run), s.bellyM * 0.5f, false, false, 0f, P[side * 3], P[side * 3 + 1], P[side * 3 + 2]);
                    if (Bar > 0f) Box("bar", new Vector3(0f, 0.3f, s.lengthM * 0.5f + Bar * 0.5f), new Vector3(0.07f, 0.07f, Bar), kit.Run);
                    break;
                }
            }
            foreach (float side in new[] { -1f, 1f }) Sign(kit, new Vector3(side * (s.widthM * 0.5f + 0.02f), s.bellyM + hullH * 0.45f, 0f), Quaternion.Euler(0f, -side * 90f, 0f), Mathf.Clamp(s.lengthM * 0.09f, 0.12f, 0.35f));
        }
        /// <summary>Art's hull is drawn (not the boxes)</summary>
        public bool FromArt { get; private set; }
        /// <summary>The model as it stands, for the gate</summary>
        public Transform Root => root;
        // the sizes the three were made for: x wide, y high, z long
        bool Art(VehicleSpec s, List<VehicleBody.Place> P, Kit kit)
        {
            FromArt = false;
            string n = s.runs == Runs.SkisAndTrack ? "Sled" : s.runs == Runs.Tracks ? "Crawler" : s.runs == Runs.Wheels ? "Truck" : null;
            var made = n == "Sled" ? new Vector3(1.1f, 1.1f, 2.8f) : n == "Crawler" ? new Vector3(2.5f, 2.4f, 4.6f) : new Vector3(2f, 2.1f, 4.6f);
            var model = n == null ? null : Resources.Load<GameObject>("VehicleHulls/VEH1_" + n);
            if (!model) return false;
            root.name = "ART-VEH-1 " + n;
            var go = Instantiate(model, root, false);
            go.transform.localPosition = Vector3.zero;
            root.localScale = new Vector3(s.widthM / made.x, s.heightM / made.y, s.lengthM / made.z);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var m = r.sharedMaterials;
                for (int k = 0; k < m.Length; k++) m[k] = m[k] && m[k].name.Contains("Run") ? kit.Run : m[k] && m[k].name.Contains("Glass") ? kit.Clear : kit.Hull;
                r.sharedMaterials = m;
            }
            foreach (var t in go.GetComponentsInChildren<Transform>())
            {
                bool ski = t.name.Contains("_Ski_"), wheel = t.name.Contains("_Wheel_"), track = t.name.Contains("_Track");
                if (!ski && !wheel && !track) continue;
                var at = root.InverseTransformPoint(t.position);
                bool one = n == "Sled" && track;
                var on = P.FindAll(c => (n != "Sled" || c.Steers == ski) && (one || c.At.x * at.x > 0f) && (!wheel || c.At.z * at.z > 0f)).ToArray();
                if (on.Length == 0) continue;
                t.SetParent(root, true);
                parts.Add((t, on, at.y, wheel ? on[0].Steers : ski, wheel, Mathf.Max(0.1f, at.y * root.localScale.y)));
            }
            return FromArt = true;
        }
        // VEH-2: a box with its name for every module it carries, along its back edge. A stand-in: each module needs its own model
        Transform fitted;
        void Fitted(VehicleSpec s, Kit kit)
        {
            if (fitted) Destroy(fitted.gameObject);
            fitted = new GameObject("PLACEHOLDER modules").transform;
            fitted.SetParent(transform, false);
            const float size = 0.34f;
            for (int k = 0; k < Mathf.Min(s.slots, s.modules.Count); k++)
            {
                if (string.IsNullOrEmpty(s.modules[k])) continue;
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                g.name = "module " + s.modules[k];
                Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(fitted, false);
                g.transform.localPosition = new Vector3((k - (s.slots - 1) * 0.5f) * (size + 0.04f), s.heightM * 0.75f, -s.lengthM * 0.5f - size * 0.5f);
                g.transform.localScale = Vector3.one * size;
                g.GetComponent<Renderer>().sharedMaterial = kit.Run;
                Sign(kit, g.transform.localPosition + new Vector3(0f, 0f, -size * 0.51f), Quaternion.identity, 0.06f, s.modules[k].Replace(' ', '\n'), fitted);
            }
        }
        void Sign(Kit kit, Vector3 at, Quaternion rot, float high, string text = "PLACEHOLDER", Transform on = null)
        {
            if (!kit.Font) return;
            var go = new GameObject("sign");
            go.transform.SetParent(on ? on : root, false);
            go.transform.localPosition = at;
            go.transform.localRotation = rot;
            var t = go.AddComponent<TextMesh>();
            t.text = text;
            t.font = kit.Font;
            t.fontSize = 64;
            t.characterSize = high / 6.4f;
            t.anchor = TextAnchor.MiddleCenter;
            t.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = kit.Sign;
        }

        void LateUpdate()
        {
            if (!body || body.S == null || !root) return;
            rolled += body.Speed * Time.deltaTime;
            float steer = body.SteerNow * 28f, most = body.S.travelM;
            foreach (var p in parts)
            {
                if (!p.T) continue;
                float g = 0f;
                foreach (var c in p.On) g += Mathf.Clamp(c.Give, -most, most);
                g /= p.On.Length;
                var at = p.T.localPosition;
                at.y = Mathf.Lerp(at.y, p.Up + g / root.localScale.y, 1f - Mathf.Exp(-Time.deltaTime * 25f));
                p.T.localPosition = at;
                if (p.Turns || p.Rolls) p.T.localRotation = Quaternion.Euler(0f, p.Turns ? steer : 0f, 0f) * Quaternion.Euler(p.Rolls ? rolled / p.R * Mathf.Rad2Deg : 0f, 0f, 0f);
            }
        }
    }
}
