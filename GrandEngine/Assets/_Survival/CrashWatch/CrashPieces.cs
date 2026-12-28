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
            public float GougeMid;                                                  // the gouge's middle, m right of the pivot's own line (a hull on its side lies beside its pivot)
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

        // SIDE-LYING HULLS (Art's page ART-HAULER-SIDE-2, director 12-29). A hull that tumbled may lie on a side: Art's own model for that (<name>_Side: the upright piece
        // without its loose things, same pivot), turned about its length until the named point is lowest. Every number here is Art's.
        public sealed class SideRule
        {
            public string Piece, SideDown, DownPoint; public float OpenHigherDeg, OpenLowerDeg; // the open end may lie this much higher or lower than the other end, along the piece
            public bool Wing; public float WingAlongLo, WingAlongHi, WingSideLo, WingSideHi;   // where wings go into the ground, m from the pivot: along (+ = toward the open end), side (+ = the way the roof points)
        }
        public static readonly SideRule[] Sides =
        {
            new SideRule { Piece = "Hauler_Mid", SideDown = "hole side", DownPoint = "PLACE_DownHole", OpenHigherDeg = 0f, OpenLowerDeg = 2f, Wing = true, WingAlongLo = -1.3f, WingAlongHi = 4.3f, WingSideLo = 3.0f, WingSideHi = 7.2f },
            new SideRule { Piece = "Hauler_Mid", SideDown = "closed side", DownPoint = "PLACE_DownClosed", OpenHigherDeg = 0f, OpenLowerDeg = 4f, Wing = true, WingAlongLo = -3.4f, WingAlongHi = 5.7f, WingSideLo = -0.4f, WingSideHi = 7.6f },
            new SideRule { Piece = "Hauler_Tail", SideDown = "doorway side", DownPoint = "PLACE_DownDoorway", OpenHigherDeg = 2f, OpenLowerDeg = 4f, Wing = true, WingAlongLo = -8.3f, WingAlongHi = -4.3f, WingSideLo = -1.3f, WingSideHi = 3.4f },
            new SideRule { Piece = "Hauler_Tail", SideDown = "other side", DownPoint = "PLACE_DownOther", OpenHigherDeg = 2f, OpenLowerDeg = 4f, Wing = true, WingAlongLo = -8.3f, WingAlongHi = -4.3f, WingSideLo = 0.3f, WingSideHi = 5.0f },
        };
        public const float SideRollLo = 80f, SideRollHi = 110f, SideSinkLo = 0.30f, SideSinkHi = 0.60f;
        // Art's table: how high the pivot stands over the ground under the hull's lowest part, by roll (Nose, Mid, Tail)
        public static float SidePivotOverLowest(float roll) { roll = Mathf.Clamp(roll, 80f, 110f); return roll < 90f ? Mathf.Lerp(2.74f, 2.91f, (roll - 80f) / 10f) : roll < 100f ? Mathf.Lerp(2.91f, 3.53f, (roll - 90f) / 10f) : Mathf.Lerp(3.53f, 4.06f, (roll - 100f) / 10f); }
        public sealed class SideFacts
        {
            public SideRule Rule; public Facts F;           // F: the lying hull as the layout reads a piece (its whole outline with the wing ground; Low* = what lies on the ground)
            public float RollDeg, SinkM, PivotUpM;          // the turn about its length (signed: the way the model is turned), how deep its lowest part lies, the pivot over the ground
            public Vector3 Length;                          // flat unit along the hull's length, toward the open end, in the model's frame (the Mid slid broadside: its length lies across its slide)
            public Vector3 Roof;                            // flat unit, the way the roof points after the turn
            public Vector3 Open;                            // the middle of the open end, model metres after the turn
            public float BodyAlongLo, BodyAlongHi, BodyAcrossLo, BodyAcrossHi; // what stands over the ground (the box on the maps)
            public float WingAlongLo, WingAlongHi, WingAcrossLo, WingAcrossHi; // the ground the wings go into, in the same frame (across = to the right of its slide)
        }
        static readonly Dictionary<string, SideFacts> sideFacts = new Dictionary<string, SideFacts>();
        public static SideFacts SideOf(string name, int side, float roll, float sink)
        {
            string key = name + "/" + side + "/" + roll.ToString("0.0") + "/" + sink.ToString("0.00"); if (sideFacts.TryGetValue(key, out var sf) && sf != null) return sf;
            var up = FactsOf(name); SideRule rule = null; int n = 0; foreach (var r in Sides) if (r.Piece == name && n++ == side) rule = r;
            var prefab = Resources.Load<GameObject>(Dir + name + "_Side"); if (up == null || rule == null || !prefab) return null;
            var root = prefab.transform; Mesh solid = null; Transform st = null; Vector3 down = Vector3.zero, open = Vector3.zero; bool gotDown = false, gotOpen = false;
            foreach (var t in prefab.GetComponentsInChildren<Transform>(true))
            {
                var l = root.InverseTransformPoint(t.position);
                if (t.name == rule.DownPoint) { down = l; gotDown = true; } else if (t.name == "PLACE_OpenEnd") { open = l; gotOpen = true; }
                else if (t.name.StartsWith("COL_")) { var mf = t.GetComponent<MeshFilter>(); if (mf) { solid = mf.sharedMesh; st = t; } }
            }
            if (!solid || !solid.isReadable || !gotDown || !gotOpen) return null;
            var d = up.Slide; var nr = new Vector3(d.z, 0f, -d.x); var e = new Vector3(open.x, 0f, open.z); if (e.sqrMagnitude < 1e-4f) return null; e.Normalize();
            float sgn = (Quaternion.AngleAxis(roll, e) * down).y < (Quaternion.AngleAxis(-roll, e) * down).y ? 1f : -1f; var q = Quaternion.AngleAxis(sgn * roll, e);
            sf = new SideFacts { Rule = rule, RollDeg = sgn * roll, SinkM = sink, PivotUpM = SidePivotOverLowest(roll) - sink, Open = q * open, Length = e };
            float bal = float.MaxValue, bah = float.MinValue, bcl = float.MaxValue, bch = float.MinValue, lal = float.MaxValue, lah = float.MinValue, lcl = float.MaxValue, lch = float.MinValue, ylo = float.MaxValue, yhi = float.MinValue;
            foreach (var v in solid.vertices)
            {
                var p = q * root.InverseTransformPoint(st.TransformPoint(v)); float gy = p.y + sf.PivotUpM, a = Vector3.Dot(p, d), c = Vector3.Dot(p, nr); ylo = Mathf.Min(ylo, p.y); yhi = Mathf.Max(yhi, p.y);
                if (gy >= -0.3f) { bal = Mathf.Min(bal, a); bah = Mathf.Max(bah, a); bcl = Mathf.Min(bcl, c); bch = Mathf.Max(bch, c); }
                if (gy >= -0.8f && gy <= 0.6f) { lal = Mathf.Min(lal, a); lah = Mathf.Max(lah, a); lcl = Mathf.Min(lcl, c); lch = Mathf.Max(lch, c); }
            }
            sf.BodyAlongLo = bal; sf.BodyAlongHi = bah; sf.BodyAcrossLo = bcl; sf.BodyAcrossHi = bch;
            var rf = q * Vector3.up; rf.y = 0f; rf.Normalize(); sf.Roof = rf; // the way the roof points after the turn
            sf.WingAlongLo = sf.WingAcrossLo = float.MaxValue; sf.WingAlongHi = sf.WingAcrossHi = float.MinValue;
            for (int k = 0; k < 4; k++) { var w = e * (k < 2 ? rule.WingAlongLo : rule.WingAlongHi) + rf * (k % 2 == 0 ? rule.WingSideLo : rule.WingSideHi); float a = Vector3.Dot(w, d), c = Vector3.Dot(w, nr); sf.WingAlongLo = Mathf.Min(sf.WingAlongLo, a); sf.WingAlongHi = Mathf.Max(sf.WingAlongHi, a); sf.WingAcrossLo = Mathf.Min(sf.WingAcrossLo, c); sf.WingAcrossHi = Mathf.Max(sf.WingAcrossHi, c); }
            var f = new Facts { Rule = new CrashPieceRule { Name = name, WalkIn = true, SinkLo = SideSinkLo, SinkHi = SideSinkHi, TiltAlong = Mathf.Max(rule.OpenHigherDeg, rule.OpenLowerDeg), TiltAcross = 0.01f }, Slide = d, YLo = ylo, YHi = yhi };
            f.AlongLo = rule.Wing ? Mathf.Min(bal, sf.WingAlongLo) : bal; f.AlongHi = rule.Wing ? Mathf.Max(bah, sf.WingAlongHi) : bah; f.AcrossLo = rule.Wing ? Mathf.Min(bcl, sf.WingAcrossLo) : bcl; f.AcrossHi = rule.Wing ? Mathf.Max(bch, sf.WingAcrossHi) : bch;
            f.LowAlongLo = lal; f.LowAlongHi = lah; f.LowAcrossLo = lcl; f.LowAcrossHi = lch; f.DugA = d * lah + nr * lcl; f.DugB = d * lah + nr * lch; f.GougeMid = (lcl + lch) * 0.5f;
            sf.F = f; sideFacts[key] = sf; return sf;
        }

        // Art's materials by name. Stand-ins (flat colours) until the steel shader reads the colours painted on the model (Art's page, weak point 2).
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        // Art's skins (ART-HAULER-TEX-1): Hull_Skin_Nose, _Mid, _Tail, _Small. Each is the game's steel shader reading the model's own UV0 with that set's three maps.
        // Any other material name (the first models' plain names) keeps the grey stand-in.
        public const string TexDir = "CrashWatch/Hauler/tex/"; public static float SkinSnow = 1f, SkinDayAir = 0.7f; public static int SkinsMade, SkinsMissing;
        static Material MatFor(string artName)
        {
            string key = artName.Replace(" (Instance)", ""); if (mats.TryGetValue(key, out var m) && m) return m;
            if (key.StartsWith("Hull_Skin_"))
            {
                string set = key.Substring("Hull_Skin_".Length); var sh = Shader.Find("GE/Survival/WallPlate");
                Texture2D col = Resources.Load<Texture2D>(TexDir + set + "_colour"), nrm = Resources.Load<Texture2D>(TexDir + set + "_normal"), msk = Resources.Load<Texture2D>(TexDir + set + "_mask");
                if (sh && col && nrm && msk)
                {
                    m = new Material(sh) { name = "CW " + key }; m.SetTexture("_Colour", col); m.SetTexture("_Bump", nrm); m.SetTexture("_Mask", msk); m.SetFloat("_UseUV", 1f); m.SetFloat("_TileM", 1f); m.SetFloat("_MacroK", 0f); m.SetFloat("_Post", 0f);
                    m.SetFloat("_Snow", SkinSnow); m.SetFloat("_DayAir", SkinDayAir); m.SetColor("_Tint", Color.white); mats[key] = m; SkinsMade++; return m;
                }
                SkinsMissing++; Debug.LogError($"CW pieces: the skin {key} cannot be made (shader {(sh ? "found" : "MISSING")}, colour {(col ? "found" : "MISSING")}, normal {(nrm ? "found" : "MISSING")}, mask {(msk ? "found" : "MISSING")}): grey stand-in");
                key += " (no skin)"; if (mats.TryGetValue(key, out m) && m) return m; // the stand-in is kept under its own name, so the skin is tried again next time
            }
            Color c = key == "Hull_Cloth" ? new Color(0.06f, 0.065f, 0.06f) : key.Contains("Inside") ? new Color(0.085f, 0.09f, 0.095f) : new Color(0.115f, 0.12f, 0.125f);
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "CW " + key + " (stand-in)" }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", key == "Hull_Cloth" ? 0.05f : 0.22f); m.SetFloat("_Metallic", key == "Hull_Cloth" ? 0f : 0.6f);
            mats[key] = m; return m;
        }

        // one piece made from its model: the drawn mesh with its materials, the solid found and checked, the points found. Returns null and says why if the model does not fit the rule.
        public static CrashPiece Make(string name, Transform parent, out string why, bool onItsSide = false)
        {
            why = null; var rule = Rule(name); if (rule == null) { why = "no piece rule named " + name; return null; }
            var prefab = Resources.Load<GameObject>(Dir + name + (onItsSide ? "_Side" : "")); if (!prefab) { why = name + ": model missing under Resources/" + Dir; return null; }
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
            else if (onItsSide) { } // a hull on its side carries Art's side points instead (the layout reads them: CrashPieces.SideOf)
            else if (!p.SlideTo || !p.DugA || !p.DugB) why = name + ": PLACE_SlideTo, PLACE_DugA or PLACE_DugB missing";
            else if (rule.WalkIn && (!p.Fire || !p.Stand)) why = name + ": a walk-in hull without PLACE_Fire or PLACE_Stand";
            if (why != null) { Object.Destroy(go); return null; }
            return p;
        }
    }
}
