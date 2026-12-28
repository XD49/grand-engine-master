using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-REBUILD-1 step 1 (the director 12-28: full rebuild). THE PIECE RULE, for any landmark:
    // a piece = one drawn model + one solid shape (its COL_ mesh, one static non-convex collider) + one size number.
    // The pieces are Art's (ART-HAULER-PIECES-1, main 594c98867 + f8199b729), made at 1.3, so the size number is 1 for all of them.
    // Each piece names its own points (PLACE_*); the layout reads those, never a plan in metres. Nothing here lays a piece: that is the layout's job.
    public sealed class CrashPieceRule
    {
        public string Name;            // the model's name under Resources/CrashWatch/Hauler
        public bool WalkIn;            // a hull he walks into (it has PLACE_Fire and PLACE_Stand)
        public float Size = 1f;        // the one size number
        public float SinkLo, SinkHi;   // m under its pivot, Art's limits
        public float TiltAlong, TiltAcross; // degrees, Art's limits: along the slide and across it (one oval: a tilt in between gets a limit in between)
        public bool FrontDownOnly;     // the Fin: "edge down" = its front end down (PLACE_DugA deeper), never turned about its edge
        public float TiltLimit(float offSlideDeg)
        {
            float c = Mathf.Cos(offSlideDeg * Mathf.Deg2Rad), s = Mathf.Sin(offSlideDeg * Mathf.Deg2Rad);
            return 1f / Mathf.Sqrt(c * c / (TiltAlong * TiltAlong) + s * s / (TiltAcross * TiltAcross));
        }
    }

    public sealed class CrashPiece
    {
        public CrashPieceRule Rule; public Transform Root; public MeshCollider Solid; public readonly List<MeshRenderer> Drawn = new List<MeshRenderer>();
        public Transform SlideTo, DugA, DugB, Fire, Stand;
        public Vector3 SlideDir { get { var d = SlideTo ? SlideTo.position - Root.position : Root.forward; d.y = 0f; return d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.forward; } }
        public float DugEdgeM => DugA && DugB ? Vector3.Distance(DugA.position, DugB.position) : 0f;
        // the piece's own width across its slide line and its length along it, from the solid's corners (m, flat)
        public void Footprint(out float alongLo, out float alongHi, out float acrossLo, out float acrossHi)
        {
            alongLo = acrossLo = float.MaxValue; alongHi = acrossHi = float.MinValue; var d = SlideDir; var n = new Vector3(d.z, 0f, -d.x);
            var m = Solid ? Solid.sharedMesh : null; if (!m) { alongLo = alongHi = acrossLo = acrossHi = 0f; return; }
            var b = m.bounds; var t = Solid.transform;
            for (int k = 0; k < 8; k++)
            {
                var p = t.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1))) - Root.position;
                float a = Vector3.Dot(p, d), c = Vector3.Dot(p, n); alongLo = Mathf.Min(alongLo, a); alongHi = Mathf.Max(alongHi, a); acrossLo = Mathf.Min(acrossLo, c); acrossHi = Mathf.Max(acrossHi, c);
            }
        }
        // the gouge this piece cuts is as wide as the wider of its dug-in edge and its own width across the slide (HULL-METHOD-1 A4 step 2)
        // "its own width" is read LOW: only the solid's points under 1 m over the pivot count, so a wing or a fin held in the air does not widen the cut.
        // The Fin's edge lies along its slide (Art), so its edge does not count as a width.
        public float LowWidthM(float underM = 1f)
        {
            var m = Solid ? Solid.sharedMesh : null; if (!m) return 0f; var d = SlideDir; var n = new Vector3(d.z, 0f, -d.x); var t = Solid.transform; float lo = float.MaxValue, hi = float.MinValue;
            foreach (var v in m.vertices) { var p = t.TransformPoint(v) - Root.position; if (p.y > underM) continue; float c = Vector3.Dot(p, n); lo = Mathf.Min(lo, c); hi = Mathf.Max(hi, c); }
            return hi > lo ? hi - lo : 0f;
        }
        public float GougeWidthM => Mathf.Max(Rule.FrontDownOnly ? 0f : DugEdgeM, LowWidthM());
    }

    public static class CrashPieces
    {
        public const string Dir = "CrashWatch/Hauler/";
        public static readonly CrashPieceRule[] All =
        {
            new CrashPieceRule { Name = "Hauler_Nose", WalkIn = true, SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 4f, TiltAcross = 4f },
            new CrashPieceRule { Name = "Hauler_Mid", WalkIn = true, SinkLo = 0.10f, SinkHi = 0.35f, TiltAlong = 4f, TiltAcross = 2f },
            new CrashPieceRule { Name = "Hauler_Tail", WalkIn = true, SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 4f, TiltAcross = 4f },
            new CrashPieceRule { Name = "Hauler_HullSlice", SinkLo = 0.25f, SinkHi = 0.40f, TiltAlong = 3f, TiltAcross = 3f }, // 25 cm or more so he can step onto its floor
            new CrashPieceRule { Name = "Hauler_Engine", SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 10f, TiltAcross = 10f },   // 10 degrees is Art's judgement, not a test
            new CrashPieceRule { Name = "Hauler_Fin", SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 10f, TiltAcross = 10f, FrontDownOnly = true },
            new CrashPieceRule { Name = "Hauler_Propeller", SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 10f, TiltAcross = 10f },
            new CrashPieceRule { Name = "Hauler_WingEnd", SinkLo = 0.10f, SinkHi = 0.40f, TiltAlong = 10f, TiltAcross = 10f },
        };
        public static CrashPieceRule Rule(string name) { foreach (var r in All) if (r.Name == name) return r; return null; }

        // What the layout needs to know of a piece before any piece is made: read once from the model itself (its points and its solid), in the model's own metres.
        public sealed class Facts
        {
            public CrashPieceRule Rule; public Vector3 Slide, Fire, Stand, DugA, DugB; // Slide: flat unit, the way it slid
            public float AlongLo, AlongHi, AcrossLo, AcrossHi;                     // the whole solid, against the pivot, along its slide and across it (across = to the right of the slide)
            public float LowAcrossLo, LowAcrossHi, LowAlongLo, LowAlongHi;         // only what lies under 1 m over the pivot
            public float YLo = float.MaxValue, YHi = float.MinValue;                // the solid's lowest and highest point against the pivot
            public float GougeWidth => Mathf.Max(Rule.FrontDownOnly ? 0f : Vector3.Distance(DugA, DugB), LowAcrossHi - LowAcrossLo);
            public static float YawFor(Vector3 slideLocal, Vector2 slideWorld) => Mathf.Atan2(slideWorld.x, slideWorld.y) * Mathf.Rad2Deg - Mathf.Atan2(slideLocal.x, slideLocal.z) * Mathf.Rad2Deg;
            public Vector2 World(Vector3 local, Vector2 at, float yawDeg) { var v = Quaternion.Euler(0f, yawDeg, 0f) * local; return at + new Vector2(v.x, v.z); }
        }
        static readonly Dictionary<string, Facts> facts = new Dictionary<string, Facts>();
        public static Facts FactsOf(string name)
        {
            if (facts.TryGetValue(name, out var f) && f != null) return f;
            var rule = Rule(name); var prefab = Resources.Load<GameObject>(Dir + name); if (rule == null || !prefab) return null;
            f = new Facts { Rule = rule, Slide = Vector3.forward }; var root = prefab.transform; Mesh solid = null; Transform st = null;
            foreach (var t in prefab.GetComponentsInChildren<Transform>(true))
            {
                var l = root.InverseTransformPoint(t.position);
                if (t.name == "PLACE_SlideTo") { l.y = 0f; if (l.sqrMagnitude > 1e-6f) f.Slide = l.normalized; }
                else if (t.name == "PLACE_Fire") f.Fire = l; else if (t.name == "PLACE_Stand") f.Stand = l; else if (t.name == "PLACE_DugA") f.DugA = l; else if (t.name == "PLACE_DugB") f.DugB = l;
                else if (t.name.StartsWith("COL_")) { var mf = t.GetComponent<MeshFilter>(); if (mf) { solid = mf.sharedMesh; st = t; } }
            }
            if (!solid || !solid.isReadable) return null;
            var d = f.Slide; var n = new Vector3(d.z, 0f, -d.x); f.AlongLo = f.AcrossLo = f.LowAcrossLo = f.LowAlongLo = float.MaxValue; f.AlongHi = f.AcrossHi = f.LowAcrossHi = f.LowAlongHi = float.MinValue;
            foreach (var v in solid.vertices)
            {
                var p = root.InverseTransformPoint(st.TransformPoint(v)) * rule.Size; float a = Vector3.Dot(p, d), c = Vector3.Dot(p, n);
                f.YLo = Mathf.Min(f.YLo, p.y); f.YHi = Mathf.Max(f.YHi, p.y); f.AlongLo = Mathf.Min(f.AlongLo, a); f.AlongHi = Mathf.Max(f.AlongHi, a); f.AcrossLo = Mathf.Min(f.AcrossLo, c); f.AcrossHi = Mathf.Max(f.AcrossHi, c);
                if (p.y <= 1f) { f.LowAlongLo = Mathf.Min(f.LowAlongLo, a); f.LowAlongHi = Mathf.Max(f.LowAlongHi, a); f.LowAcrossLo = Mathf.Min(f.LowAcrossLo, c); f.LowAcrossHi = Mathf.Max(f.LowAcrossHi, c); }
            }
            f.Fire *= rule.Size; f.Stand *= rule.Size; f.DugA *= rule.Size; f.DugB *= rule.Size; facts[name] = f; return f;
        }

        // Art's materials by name. Stand-ins (flat colours) until the steel shader reads the colours painted on the model (Art's page, weak point 2).
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static Material MatFor(string artName)
        {
            string key = artName.Replace(" (Instance)", ""); if (mats.TryGetValue(key, out var m) && m) return m;
            Color c = key == "Hull_Cloth" ? new Color(0.06f, 0.065f, 0.06f) : key.Contains("Inside") ? new Color(0.085f, 0.09f, 0.095f) : new Color(0.115f, 0.12f, 0.125f);
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "CW " + key + " (stand-in)" }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", key == "Hull_Cloth" ? 0.05f : 0.22f); m.SetFloat("_Metallic", key == "Hull_Cloth" ? 0f : 0.6f);
            mats[key] = m; return m;
        }

        // one piece made from its model: the drawn mesh with its materials, the solid found and checked, the points found. Returns null and says why if the model does not fit the rule.
        public static CrashPiece Make(string name, Transform parent, out string why)
        {
            why = null; var rule = Rule(name); if (rule == null) { why = "no piece rule named " + name; return null; }
            var prefab = Resources.Load<GameObject>(Dir + name); if (!prefab) { why = name + ": model missing under Resources/" + Dir; return null; }
            var go = Object.Instantiate(prefab, parent, false); go.name = name; go.transform.localScale = Vector3.one * rule.Size;
            var p = new CrashPiece { Rule = rule, Root = go.transform };
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.StartsWith("COL_"))
                {
                    var mr = t.GetComponent<MeshRenderer>(); if (mr) mr.enabled = false; // the import takes the renderer off; this is the second lock
                    p.Solid = t.GetComponent<MeshCollider>(); var mf = t.GetComponent<MeshFilter>();
                    if (!p.Solid && mf && mf.sharedMesh) { p.Solid = t.gameObject.AddComponent<MeshCollider>(); p.Solid.sharedMesh = mf.sharedMesh; }
                }
                else if (t.name == "PLACE_SlideTo") p.SlideTo = t; else if (t.name == "PLACE_DugA") p.DugA = t; else if (t.name == "PLACE_DugB") p.DugB = t;
                else if (t.name == "PLACE_Fire") p.Fire = t; else if (t.name == "PLACE_Stand") p.Stand = t;
                else { var mr = t.GetComponent<MeshRenderer>(); if (mr) { p.Drawn.Add(mr); var sm = mr.sharedMaterials; for (int k = 0; k < sm.Length; k++) sm[k] = MatFor(sm[k] ? sm[k].name : "Hull_Plate"); mr.sharedMaterials = sm; } }
            }
            if (!p.Solid || !p.Solid.sharedMesh) why = name + ": no COL_ solid";
            else if (!p.Solid.sharedMesh.isReadable) why = name + ": the solid's mesh is not readable (import)";
            else if (p.Drawn.Count == 0) why = name + ": no drawn mesh";
            else if (!p.SlideTo || !p.DugA || !p.DugB) why = name + ": PLACE_SlideTo, PLACE_DugA or PLACE_DugB missing";
            else if (rule.WalkIn && (!p.Fire || !p.Stand)) why = name + ": a walk-in hull without PLACE_Fire or PLACE_Stand";
            if (why != null) { Object.Destroy(go); return null; }
            return p;
        }
    }
}
