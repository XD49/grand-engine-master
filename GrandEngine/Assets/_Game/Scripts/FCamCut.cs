using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // F camera v2 on the grey box (Layout.Outline: the relic arm is not built). While the F camera is at a face:
    //  - the x-ray cut opens that face's arm corridor in the step stone (camera side a < 0, o -20.2..-8.0, h 2.2..16;
    //    GM camera mockup v2), through the Section shader's box limit;
    //  - PLACEHOLDER (rule 17, logged): code proxies of the 1.5x straight-4 (crankcase, jacket, bores, pistons, rods,
    //    crank; GM mockup v0 table (a)) stand in that corridor, because without them the cut shows an empty trench.
    //    They go when Art's / the LD's cylinder model arrives. Hidden whenever the cut is closed, so iso never sees them.
    public static class FCamCut
    {
        static readonly float[] CylO = { -19f, -16f, -13f, -10f };   // cylinder 1 (innermost) .. 4, metres out from the face line
        const float CrankH = 4.5f, Stroke = 2.7f, TopTdc = 11.7f, PistonH = 1.2f;
        static readonly float[] Phase = { 0f, Mathf.PI, Mathf.PI, 0f }; // flat-plane straight-4: 1 and 4 together, 2 and 3 opposite (fires 1-3-4-2)

        static bool built; static EngineCore builtFor;
        static readonly List<Renderer> stone = new List<Renderer>();
        static readonly List<Material> stoneNormal = new List<Material>();
        static readonly List<Material> stoneCut = new List<Material>();
        static readonly List<Material> proxyCut = new List<Material>();
        static Transform holder;
        static readonly Transform[] pistons = new Transform[4], rods = new Transform[4], throws = new Transform[4];
        static Transform crank;
        static int open = -1;
        static float theta, spin;
        public static int OpenSide => open;
        public static float Theta => theta; // the crank angle the section shows (rad, grows): RevScreen's firing dots, one every pi

        static float Z(float o) => -(EngineCore.Half + o); // south: o (out from the face line) -> world z

        // side -1 closes the cut and hides the proxies.
        public static void Set(int side)
        {
            if (!built || builtFor != EngineCore.I) { stone.Clear(); stoneNormal.Clear(); stoneCut.Clear(); proxyCut.Clear(); holder = null; open = -1; Build(); }
            if (side == open) return;
            if (holder == null) { open = -1; return; }
            open = side;
            bool on = side >= 0;
            if (on)
            {
                // plane through the arm axis, positive on the camera side (south: a < 0 = -x); box along the arm, outward
                var n = RelicBuild.Turn(side) * Vector3.left;
                var axis = RelicBuild.Turn(side) * Vector3.back;
                var range = new Vector4(EngineCore.Half - 20.2f, EngineCore.Half - 8.0f, 2.2f, 16f); // along the outward axis: r 3.3 .. 15.5, h 2.2 .. 16
                foreach (var m in stoneCut) { m.SetVector("_Plane", new Vector4(n.x, n.y, n.z, 0f)); m.SetVector("_Axis", new Vector4(axis.x, axis.y, axis.z, 0f)); m.SetVector("_Range", range); }
                foreach (var m in proxyCut) { m.SetVector("_Plane", new Vector4(n.x, n.y, n.z, 0f)); }
                holder.localRotation = RelicBuild.Turn(side);
            }
            for (int i = 0; i < stone.Count; i++) stone[i].sharedMaterial = on ? stoneCut[i] : stoneNormal[i];
            holder.gameObject.SetActive(on);
        }

        static void Build()
        {
            built = true;
            var e = EngineCore.I; builtFor = e;
            var sh = Resources.Load<Shader>("Relic/Section");
            if (e == null || sh == null || !sh.isSupported) { Debug.LogWarning("FCamCut: no engine or Section shader; the F camera cut is off"); return; }
            foreach (var r in e.GetComponentsInChildren<Renderer>(true))
                if (r.name == "Step1" || r.name == "Step2" || r.name == "Step3")
                {
                    var src = r.sharedMaterial;
                    var m = new Material(sh) { name = "FCamCut_" + r.name };
                    m.SetColor("_BaseColor", src && src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor") : new Color(0.75f, 0.75f, 0.76f));
                    // the stone's inside reads as darker stone; orange stays for the engine's own cut walls
                    m.SetColor("_CapColor", m.GetColor("_BaseColor") * 0.55f);
                    m.SetFloat("_Gloss", 0.1f);
                    stone.Add(r); stoneNormal.Add(src); stoneCut.Add(m);
                }
            Debug.Log($"FCamCut: PLACEHOLDER cylinder proxies (code, rule 17) for the F camera; {stone.Count} step meshes cut");

            holder = new GameObject("FCamCut_PLACEHOLDER_Cylinders").transform;
            holder.SetParent(e.transform, false);
            var steel = new Color(0.42f, 0.43f, 0.47f);
            Material Cut(Color c, Color cap, float gloss)
            {
                var m = new Material(sh); m.SetColor("_BaseColor", c); m.SetColor("_CapColor", cap); m.SetFloat("_Gloss", gloss); proxyCut.Add(m); return m;
            }
            var caseM = Cut(new Color(0.36f, 0.37f, 0.41f), new Color(0.78f, 0.36f, 0.16f), 0.3f);
            var boreM = Cut(new Color(0.16f, 0.16f, 0.18f), new Color(0.2f, 0.19f, 0.2f), 0.6f);
            float oIn = -20.1f, oOut = -8.6f, zMid = (Z(oIn) + Z(oOut)) * 0.5f, len = Mathf.Abs(Z(oIn) - Z(oOut));
            // crankcase and jacket: cut boxes (the cut shows their walls in orange) with a dark back wall behind the bores
            Box("Crankcase", new Vector3(4.2f, 7.3f - 0.45f, len), new Vector3(0f, (0.45f + 7.3f) * 0.5f, zMid), caseM);
            Box("Jacket", new Vector3(2.9f, 13.05f - 7.3f, len), new Vector3(0f, (7.3f + 13.05f) * 0.5f, zMid), caseM);
            Prim.Box("CaseBack", holder, new Vector3(0.1f, 7.3f - 2.2f, len - 0.2f), new Vector3(2.0f, (2.2f + 7.3f) * 0.5f, zMid), new Color(0.22f, 0.22f, 0.25f), false);
            Prim.Box("JacketBack", holder, new Vector3(0.1f, 13.05f - 7.3f - 0.3f, len - 0.2f), new Vector3(1.3f, (7.3f + 13.05f) * 0.5f, zMid), new Color(0.22f, 0.22f, 0.25f), false);
            // crank along the arm at h 4.5, from the flywheel hub (o -8) in to the pulley end (o -20.3)
            crank = new GameObject("Crank").transform; crank.SetParent(holder, false);
            crank.localPosition = new Vector3(0f, CrankH, (Z(-8f) + Z(-20.3f)) * 0.5f);
            var shaft = Prim.Shape(PrimitiveType.Cylinder, "Shaft", crank, new Vector3(0.6f, Mathf.Abs(Z(-8f) - Z(-20.3f)) * 0.5f, 0.6f), Vector3.zero, new Color(0.75f, 0.6f, 0.3f));
            shaft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            for (int i = 0; i < 4; i++)
            {
                float z = Z(CylO[i]);
                var bore = Prim.Shape(PrimitiveType.Cylinder, "Bore_" + (i + 1), holder, new Vector3(1.95f, (12.6f - 7.3f) * 0.5f, 1.95f), new Vector3(0f, (7.3f + 12.6f) * 0.5f, z), Color.black);
                bore.GetComponent<Renderer>().sharedMaterial = boreM;
                pistons[i] = Prim.Shape(PrimitiveType.Cylinder, "Piston_" + (i + 1), holder, new Vector3(1.75f, PistonH * 0.5f, 1.75f), new Vector3(0f, TopTdc, z), new Color(0.72f, 0.72f, 0.7f)).transform;
                rods[i] = Prim.Box("Rod_" + (i + 1), holder, new Vector3(0.22f, 1f, 0.22f), new Vector3(0f, 7f, z), new Color(0.6f, 0.6f, 0.62f), false).transform;
                throws[i] = Prim.Box("Throw_" + (i + 1), holder, new Vector3(0.7f, 0.9f, 0.5f), new Vector3(0f, CrankH, z), new Color(0.75f, 0.6f, 0.3f), false).transform;
            }
            foreach (var c in holder.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
            foreach (var r in holder.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            holder.gameObject.AddComponent<FCamCutRun>();
            holder.gameObject.SetActive(false);
        }

        static void Box(string name, Vector3 size, Vector3 at, Material m)
        {
            var b = Prim.Shape(PrimitiveType.Cube, name, holder, size, at, Color.grey);
            b.GetComponent<Renderer>().sharedMaterial = m;
        }

        // The proxies run with the engine: revs set the crank speed; after a ship it spins up until the beam, then winds down.
        // Piston fix A (director 2026-12-03): while running, the speed is even with the needle like the Mechanic Lab,
        // piston_idle_tps..piston_top_tps turns/s, and follows it at piston_follow both ways (a shift drops it with the needle).
        // After the ship they follow the heat H (HeatSpin, heat carry-over step 1).
        public static float NeedleSpin(float rev) => rev < 0f ? Knobs.Get("piston_idle_tps", 0.6f) * Mathf.Clamp01(1f - rev / Mathf.Min(-0.001f, EngineCore.MinRev)) * 2f * Mathf.PI : Mathf.Lerp(Knobs.Get("piston_idle_tps", 0.6f), Knobs.Get("piston_top_tps", 6f), Mathf.Clamp01(rev)) * 2f * Mathf.PI; // rad/s
        public static float Follow(float dt) { float k = Knobs.Get("piston_follow", 30f); return k <= 0f ? 1f : 1f - Mathf.Exp(-k * dt); }
        // Heat carry-over step 1 (director 2026-12-03): after a ship the pistons follow the heat H: piston_idle_tps at heat_base,
        // up to piston_top_tps at the red, slowing to a stop as H cools to 0; reached at piston_heat_follow (gentler than the rev).
        public static float HeatSpin(float h)
        {
            float b = EngineCore.HeatBase, red = EngineCore.I != null ? EngineCore.I.RedStart : 80f, idle = Knobs.Get("piston_idle_tps", 0.6f);
            // playtest 3 item 2: with idle_rpm on, the same speed the needle gives at that heat (so the catch and the F entry don't jump)
            if (EngineCore.I != null && EngineCore.IdleRpm > 0f)
                return h >= b ? NeedleSpin(EngineCore.I.HeatRev(h)) : NeedleSpin(EngineCore.I.HeatRev(b)) * Mathf.Clamp01(h / Mathf.Max(1f, b));
            float tps = h <= b ? idle * Mathf.Clamp01(h / Mathf.Max(1f, b)) : Mathf.Lerp(idle, Knobs.Get("piston_top_tps", 6f), Mathf.Clamp01((h - b) / Mathf.Max(1f, red - b)));
            return tps * 2f * Mathf.PI; // rad/s
        }
        public static float HeatFollow(float dt) { float k = Knobs.Get("piston_heat_follow", 3f); return k <= 0f ? 1f : 1f - Mathf.Exp(-k * dt); }
        public static void Tick(float dt)
        {
            var e = EngineCore.I;
            if (e != null && e.Running) spin = Mathf.Lerp(spin, NeedleSpin(e.Rev), Follow(dt));
            else spin = Mathf.Lerp(spin, e != null ? HeatSpin(e.H) : 0f, HeatFollow(dt));
            theta += spin * dt;
            float half = Stroke * 0.5f, mid = TopTdc - half;
            for (int i = 0; i < 4; i++)
            {
                if (pistons[i] == null) continue;
                float a = theta + Phase[i];
                float top = mid + half * Mathf.Cos(a);
                var p = pistons[i].localPosition; p.y = top - PistonH * 0.5f; pistons[i].localPosition = p;
                var throwPos = new Vector3(half * Mathf.Sin(a), CrankH + half * Mathf.Cos(a), p.z);
                throws[i].localPosition = throwPos;
                throws[i].localRotation = Quaternion.Euler(0f, 0f, -a * Mathf.Rad2Deg);
                var pin = new Vector3(0f, top - PistonH * 0.7f, p.z);
                rods[i].localPosition = (pin + throwPos) * 0.5f;
                var d = pin - throwPos;
                rods[i].localScale = new Vector3(0.22f, d.magnitude, 0.22f);
                rods[i].localRotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
            }
            if (crank) crank.localRotation = Quaternion.Euler(0f, 0f, -theta * Mathf.Rad2Deg);
        }
    }

    public class FCamCutRun : MonoBehaviour
    {
        void Update() => FCamCut.Tick(Time.deltaTime);
    }
}
