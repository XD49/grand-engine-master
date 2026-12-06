using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v7: the engine powers the factory. Machines inside the power field run (no fuel of their own);
    // outside it they stand still. A burn surges the field (the multiplier is the power level),
    // a ship leaves a surge that fades, a meltdown blacks the factory out. Belts, splitters, racks and chests need no power.
    // v7.1: the field is a zone in front of each open engine side (the engine is 31 tiles wide).
    // It reaches Reach metres out from the wall and runs a little past the engine's corners. Each stage reaches further.
    public static class Power
    {
        public const float BaseReachOld = 24f, ReachPerStage = 8f, Overhang = 6f, BlackoutTime = 25f;
        public static float SurgeMult = 1f, Blackout, Lift; // SurgeMult: the last ship's gear multiplier (the lift's top); Lift 0..1: how much is left (EngineCore sets it from the heat H each frame)
        static readonly LineRenderer[] rings = new LineRenderer[4];
        static float shownR = -1f; static int shownMode = -1, shownSides = -1;

        public static int Stage => Shift.I ? Shift.I.index : 0;
        public static float Level
        {
            get
            {
                if (Blackout > 0) return 0f;
                var e = EngineCore.I;
                if (e && e.Running) return EngineCore.Continuous ? (Lift > 0f ? Mathf.Lerp(1f, SurgeMult, Lift) : 1f) : e.Multiplier; // smelter: always lit; a ship lifts the factory over its bonus
                if (e && e.Cold) return EngineCore.ColdPower; // v8.1: a cold engine runs the factory at half speed
                if (Lift > 0f) return Mathf.Lerp(1f, SurgeMult, Lift); // heat carry-over step 2: the lift follows the heat H (was a 40 s line); speed only
                return 1f;
            }
        }
        // how far out from the engine wall the field reaches (shown as "field N m")
        public static float BaseReach => Layout.FieldBase; // layout test bed: field_base_m (24 on today's map)
        public static float Radius => Shape == 2 ? HeatR - EngineCore.Half : BaseReach + ReachPerStage * Stage; // item 7: no burn swell
        // Radial heat (Locked 2026-12-02, Systems' radial heat mechanic): HeatR = the full R from the engine centre (+ heat_face_bonus_m
        // per extra open face). Each open face's own front rolls out from the face at heat_warm_mps from when it opened (the south
        // face: from the first ignite) until it reaches the warm ring. A sealed face is 0 (frozen).
        // Item 7 (director 2026-12-02, option a): the burn swell is gone, so a ship (Level dropping) never pulls the edge back in.
        // systems-warm-ring-v01 (Locked 2026-12-06): the full R = the chamber's average fuel radius (by count) x (1 + ring_stage_mult x
        // stage); with coal that is the old 50 / 65 / 80 / 95 / 110 m ladder. The edge itself is WarmR, which moves (systems-cold-shrink).
        // R is a sum of sources: upgrades and other things add theirs with Power.HeatSources.Add(() => metres).
        public static readonly List<System.Func<float>> HeatSources = new List<System.Func<float>>
        {
            () => ChamberFuelR * (1f + Knobs.Get("ring_stage_mult", 0.3f) * Stage),
            () => Knobs.Get("heat_face_bonus_m", 0f) * Mathf.Max(0, EngineCore.SidesOpen - 1),
        };
        public static float HeatR { get { float r = 0f; for (int i = 0; i < HeatSources.Count; i++) r += HeatSources[i](); return r; } }
        static readonly float[] openAt = { -1f, -1f, -1f, -1f }, rf = new float[4];
        static int rfFrame = -1; static long rfTick = -1;
        static void TrackOpen()
        {
            var e = EngineCore.I; bool lit = e && e.EverLit;
            for (int s = 0; s < 4; s++)
                if (!EngineCore.SideOpen(s)) openAt[s] = -1f;
                else if (openAt[s] < 0f && lit) openAt[s] = Sim.Time; // warm ring: sim time (it was Time.time), the sim reads it now
        }
        // each face's heat radius (m from the centre; 0 = sealed or not lit yet), N E S W in FaceOf order, the same as Art's _HeatR
        public static float[] FaceR
        {
            get
            {
                if (rfFrame == Time.frameCount && rfTick == Sim.TickNo) return rf;
                rfFrame = Time.frameCount; rfTick = Sim.TickNo; TrackOpen();
                float R = RingOn ? WarmR : HeatR, warm = Knobs.Get("heat_warm_mps", 2f); // systems-cold-shrink: capped by the moving edge
                for (int s = 0; s < 4; s++) rf[s] = openAt[s] < 0f ? 0f : Mathf.Min(R, EngineCore.Half + (Sim.Time - openAt[s]) * warm);
                return rf;
            }
        }
        // signed metres inside the heat edge (> 0 warm). Mirrors Art's HeatS (Heat.hlsl) exactly; the engine centre is the origin.
        public static float HeatS(float x, float z)
        {
            var r = FaceR; int q = FaceOf(x, z); float R = r[q];
            if (R <= 0f) return -1000f;
            float s = R - Mathf.Sqrt(x * x + z * z);
            var d = Grid.Dirs[q]; var n = Grid.Dirs[(q + 1) & 3];
            float u = x * d.x + z * d.y, w = x * n.x + z * n.y;
            if (r[(q + 1) & 3] <= 0f) s = Mathf.Min(s, (u - w) * 0.70710678f);
            if (r[(q + 3) & 3] <= 0f) s = Mathf.Min(s, (u + w) * 0.70710678f);
            return s;
        }
        public static float HalfWidth => EngineCore.Half + Overhang;

        public static bool Needs(Building b) => !(b is BeltTile || b is Splitter || b is Crossing || b is Rack || b is Chest || b is EngineDock || b is Wall);
        // ld-buildline A (Locked): field_shape 1 = the square ring lit by quarter; 0 = the old box in front of each open side
        public static int Shape => Knobs.GetI("field_shape", 1);
        static int FaceOf(float x, float z) => Mathf.Abs(z) >= Mathf.Abs(x) ? (z >= 0 ? 0 : 2) : (x >= 0 ? 1 : 3);
        public static bool Covers(Vector3 p)
        {
            if (Shape == 2)
            {
                float m = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z));
                if (m < EngineCore.Half - 0.5f) return false; // the engine itself
                if (Frozen) { var e = EngineCore.I; return e && e.Count > 0 && m <= EngineCore.Half + Knobs.Get("ember_zone_m", 4f); } // full freeze: the ember zone, while coal is in
                return HeatS(p.x, p.z) >= 0f; // outside the engine, inside the heat
            }
            if (Shape == 1)
            {
                float m = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z));
                if (m < EngineCore.Half - 0.5f || m > EngineCore.Half + Radius) return false;
                if (Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.z)) < 0.01f) // on the diagonal: either face
                    return EngineCore.SideOpen(p.z >= 0 ? 0 : 2) || EngineCore.SideOpen(p.x >= 0 ? 1 : 3);
                return EngineCore.SideOpen(FaceOf(p.x, p.z));
            }
            float reach = Radius;
            for (int s = 0; s < 4; s++)
            {
                if (!EngineCore.SideOpen(s)) continue;
                var d = Grid.Dirs[s];
                float outward = p.x * d.x + p.z * d.y;
                float across = Mathf.Abs(p.x * d.y - p.z * d.x);
                if (outward >= EngineCore.Half - 0.5f && outward <= EngineCore.Half + reach && across <= HalfWidth) return true;
            }
            return false;
        }
        // Locked coder-integrity-0 (director 2026-12-02, option c): integrity 0 = the engine goes dark, not the end of the run. Every
        // building stops (machines and belts); walls, chests and the engine itself don't. Mending: hand-fed parts + a ship (EngineCore).
        public static bool Dark => GameState.Integrity <= 0f && EngineCore.SmelterOn; // M1 v2 C1-1: raider bites can still crack it, but with no ships nothing mends it, so no dark at knob 0
        static bool Keeps(Building b) => b is Wall || b is Chest || b is Rack || b is EngineDock; // storage, walls and the engine never stop
        public static float At(Building b)
        {
            if (Heat.On) return Heat.At(b); // C1-4: heat as an amount (the network's share)
            if (!EngineCore.SmelterOn) return 1f; // M1 v2 C1-1: no ring and no dark: every building runs (heat comes with C1-4)
            if (Dark || Frozen) return Keeps(b) ? 1f : 0f; // one stop path: integrity 0 (coder-integrity-0) and the full freeze at zero
            if (Keeps(b)) return 1f;
            if (RingOn && Shape == 2 && Mathf.Max(Mathf.Abs(b.Centre.x), Mathf.Abs(b.Centre.z)) >= EngineCore.Half - 0.5f && !Covers(b.Centre)) return 0f; // systems-cold-shrink: past the edge it freezes (belts, turrets too), items + hp kept
            return !Needs(b) ? 1f : Covers(b.Centre) ? Level : 0f;
        }

        // systems-cold-shrink (Locked 2026-12-06, replaces world rule 6) + systems-warm-ring-v01: the warm ring really moves. WarmR is
        // the edge now (m from the centre, sim state). Its target is HeatR while the fire is in, 0 when COLD (the COLD timer ran out,
        // the chamber is dry, or dark) and after a COLD until the next ship. Ground Shaft (rule 6): TODO, no shaft in the code yet. It rises at heat_warm_mps and falls at (HeatR - face) / ring_fall_s, so COLD to zero is 5 min
        // at any stage. At the face it is zero: the full freeze (Frozen). Covers, At, building and the cold hurt all follow it.
        public static float WarmR;
        public static bool RingOn { get { var e = EngineCore.I; return Shape == 2 && e && e.EverLit; } }
        public static bool Frozen => ringLive && RingOn && WarmR <= EngineCore.Half + 0.01f;
        static bool ringLive; // the sim has ticked the ring since the last Reset (a fresh world or test is never frozen before its first step)
        // fuel radius per fuel tier: coal, pressed coal, pitch blend, crater fuel. Only coal is an item today (the rest come in M2+).
        static readonly string[] fuelKnob = { "fuel_r_coal", "fuel_r_pressed", "fuel_r_pitch", "fuel_r_crater" };
        static readonly float[] fuelDef = { 50f, 80f, 110f, 140f };
        public static int FuelTier(OreType t) => t == OreType.Coal ? 0 : -1;
        public static float FuelRadius(int tier) => Knobs.Get(fuelKnob[tier], fuelDef[tier]);
        // the average fuel radius of the chamber by count (an empty chamber reads as coal, so the full R is never 0)
        public static float ChamberFuelR
        {
            get
            {
                var e = EngineCore.I; float s = 0f; int n = 0;
                if (e) foreach (var t in e.contents) { int f = FuelTier(t); if (f >= 0) { s += FuelRadius(f); n++; } }
                return n > 0 ? s / n : FuelRadius(0);
            }
        }
        public static bool FireOut
        {
            get
            {
                var e = EngineCore.I; if (!e || !e.EverLit) return true;
                if (e.Running) return false;
                return e.Count == 0 || (EngineCore.Continuous ? e.NeedsCrank : e.Cold);
            }
        }
        // Lead call 12-06: after a COLD the ring waits for a ship (the crank only turns the engine; the ember zone holds). A ship clears it.
        public static bool NeedShip;
        public static float WarmTarget => RingOn && !FireOut && !NeedShip ? HeatR : 0f;
        static bool wasFrozen;
        public static void SimTick(float dt)
        {
            if (!RingOn) { WarmR = 0f; wasFrozen = false; ringLive = false; return; }
            TrackOpen(); ringLive = true;
            float h = EngineCore.Half, target = WarmTarget;
            if (target > WarmR)
            {
                if (WarmR < h) WarmR = h; // the fire is in: it rolls out from the face
                WarmR = Mathf.MoveTowards(WarmR, target, dt * Knobs.Get("heat_warm_mps", 2f));
            }
            else WarmR = Mathf.Max(h, Mathf.MoveTowards(WarmR, target, dt * Mathf.Max(0.01f, HeatR - h) / Mathf.Max(1f, Knobs.Get("ring_fall_s", 300f))));
            bool z = Frozen, cold = FireOut;
            if (cold != wasCold) { wasCold = cold; if (cold) NeedShip = true; Telemetry.Log(cold ? "cold_start" : "cold_end", "r", Mathf.Round(WarmR)); }
            if (z != wasFrozen) { wasFrozen = z; LogRing(z ? "ring_zero" : "ring_thaw"); }
            else if (Mathf.Abs(WarmR - loggedR) >= 3f) LogRing("ring_r");
        }
        // PC1 proof (Lead 12-06): the ring's radius every 3 m it moves, with how many buildings are frozen past it (and the change)
        static bool wasCold; static float loggedR = -99f; static int frozenN;
        static void LogRing(string what)
        {
            loggedR = WarmR; int n = 0;
            var list = Grid.all;
            for (int i = 0; i < list.Count; i++) { var b = list[i]; if (!b.wrecked && !Keeps(b) && At(b) <= 0f) n++; }
            Telemetry.Log(what, "r", Mathf.Round(WarmR), "target", Mathf.Round(WarmTarget), "frozen", n, "froze", Mathf.Max(0, n - frozenN), "thawed", Mathf.Max(0, frozenN - n));
            frozenN = n;
        }

        public static void OnShip(float mult) { SurgeMult = Mathf.Max(1f, mult); if (NeedShip) { NeedShip = false; Telemetry.Log("ring_ship", "r", Mathf.Round(WarmR)); } }
        public static void OnMeltdown() { Blackout = BlackoutTime; Lift = 0f; }
        public static void Reset() { NeedShip = false; WarmR = 0f; wasFrozen = false; ringLive = false; wasCold = false; loggedR = -99f; frozenN = 0; rfTick = -1; SurgeMult = 1f; Lift = 0f; Blackout = 0; Creep = 0f; shownR = -1f; shownMode = -1; shownSides = -1; dashR = -1f; for (int s = 0; s < 4; s++) { openAt[s] = -1f; shownRf[s] = -1f; } rfFrame = -1; loggedStage = -1; }
        static readonly float[] shownRf = { -1f, -1f, -1f, -1f };
        static int loggedStage = -1;
        // field_shape 2: one quarter's outline = an arc at radius R (+-45 deg, or where the circle leaves the engine face when R < Half x 1.41)
        // with the diagonal from the engine corner where the neighbour is sealed (or colder: a front still rolling out); fill = the whole quarter
        static Vector3[] Arc(int s, float h, float R, float Rprev, float Rnext, bool merge, bool fill)
        {
            var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x); var up = Vector3.up * (fill ? 0.04f : 0.12f);
            var pts = new System.Collections.Generic.List<Vector3>();
            if (R <= h + 0.01f) return pts.ToArray();
            float diag = h * 1.41421356f, tmax = R >= diag ? 45f : Mathf.Acos(h / R) * Mathf.Rad2Deg;
            System.Func<float, float, Vector3?> end = (Rn, sgn) => // the diagonal's inner end on the +a (sgn 1) or -a (sgn -1) side
            {
                if (R < diag) return null;
                if (fill || !merge || Rn <= 0f) return o * h + a * (h * sgn) + up;
                if (Rn < R - 0.05f) return (o + a * sgn).normalized * Mathf.Max(Rn, diag) + up;
                return null;
            };
            var e0 = end(Rprev, 1f); if (e0.HasValue) pts.Add(e0.Value);
            int n = Mathf.Max(8, Mathf.CeilToInt(tmax * 2f / 3f));
            for (int i = 0; i <= n; i++) { float t = (tmax - 2f * tmax * i / n) * Mathf.Deg2Rad; pts.Add((o * Mathf.Cos(t) + a * Mathf.Sin(t)) * R + up); }
            var e1 = end(Rnext, -1f); if (e1.HasValue) pts.Add(e1.Value);
            return pts.ToArray();
        }
        static void FillPoly(Mesh mesh, Vector3[] v)
        {
            mesh.Clear(); if (v.Length < 3) return;
            var t = new System.Collections.Generic.List<int>();
            for (int i = 1; i < v.Length - 1; i++) { t.Add(0); t.Add(i); t.Add(i + 1); t.Add(0); t.Add(i + 1); t.Add(i); } // both sides
            mesh.vertices = v; mesh.triangles = t.ToArray(); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }
        static Material frostMat;
        // Art's frost ground (Resources/Frost/M_FrostGround, shader GrandEngine/FrostGround) on the Ground when the heat is radial
        public static void UseFrostGround(Renderer ground)
        {
            if (Shape != 2 || !ground) return;
            if (!frostMat) frostMat = Resources.Load<Material>("Frost/M_FrostGround");
            if (frostMat) ground.sharedMaterial = frostMat;
        }
        // Blackout frost creep (Systems' radial heat doc): look only. Over the 25 s blackout the frost the shader draws creeps in from the edge
        // toward the face, then retreats at heat_warm_mps when power returns. The real edge (WarmR, systems-cold-shrink) moves on its own;
        // FaceR / HeatS / Covers follow it, and _HeatR draws it.
        public static float Creep;
        static void TickCreep(float dt)
        {
            if (Blackout > 0f) { Creep = Mathf.MoveTowards(Creep, 1f, dt / BlackoutTime); return; }
            if (Creep <= 0f) return;
            float span = Mathf.Max(1f, (HeatR - EngineCore.Half) * Knobs.Get("heat_blackout_creep", 1f));
            Creep = Mathf.MoveTowards(Creep, 0f, dt * Knobs.Get("heat_warm_mps", 2f) / span);
        }
        static float LookR(float r)
        {
            if (r <= 0f || Creep <= 0f) return r;
            float face = EngineCore.Half, k = Mathf.Clamp01(Knobs.Get("heat_blackout_creep", 1f));
            return Mathf.Max(face, r - Mathf.SmoothStep(0f, 1f, Creep) * k * (r - face));
        }
        static void SetHeatGlobals()
        {
            var r = FaceR; var e = EngineCore.I;
            Shader.SetGlobalVector("_HeatR", new Vector4(LookR(r[0]), LookR(r[1]), LookR(r[2]), LookR(r[3])));
            Shader.SetGlobalVector("_HeatCentre", Vector4.zero);
            Shader.SetGlobalFloat("_HeatWarmth", e && e.Running ? Mathf.Clamp01(Level - 1f) : 0f);
            Shader.SetGlobalFloat("_HeatBuild", Builder.I && Builder.I.on ? 1f : 0f);
        }

        public static void Make()
        {
            var root = new GameObject("PowerField");
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject("Field_" + "NESW"[i]);
                go.transform.SetParent(root.transform, false);
                var r = go.AddComponent<LineRenderer>();
                r.loop = false; r.positionCount = 4; r.useWorldSpace = true;
                r.widthMultiplier = 0.22f;
                r.sharedMaterial = Prim.Emissive(new Color(0.3f, 0.75f, 1f));
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                rings[i] = r;
                // sealed quarter: a dim dashed line (a cut-out dash texture tiled along the line)
                var dgo = new GameObject("FieldSealed_" + "NESW"[i]);
                dgo.transform.SetParent(root.transform, false);
                var dl = dgo.AddComponent<LineRenderer>();
                dl.loop = false; dl.positionCount = 4; dl.useWorldSpace = true; dl.widthMultiplier = 0.12f;
                dl.textureMode = LineTextureMode.Tile; dl.sharedMaterial = DashMat();
                dl.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                dashes[i] = dl;
                // open quarter: a faint fill on the ground
                var fgo = new GameObject("FieldFill_" + "NESW"[i]);
                fgo.transform.SetParent(root.transform, false);
                fills[i] = fgo.AddComponent<MeshFilter>();
                var mr = fgo.AddComponent<MeshRenderer>(); mr.sharedMaterial = FillMat(); mr.enabled = mr.sharedMaterial != null; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                fills[i].sharedMesh = new Mesh();
            }
        }
        static readonly LineRenderer[] dashes = new LineRenderer[4];
        static readonly MeshFilter[] fills = new MeshFilter[4];
        static float dashR = -1f;
        static Material DashMat()
        {
            var tex = new Texture2D(2, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels(new[] { Color.white, new Color(1, 1, 1, 0) }); tex.Apply();
            var m = new Material(Prim.Lit) { color = new Color(0.36f, 0.45f, 0.55f) };
            m.SetTexture("_BaseMap", tex); m.mainTextureScale = new Vector2(0.5f, 1f); // 1 m dash, 1 m gap
            m.SetFloat("_AlphaClip", 1f); m.SetFloat("_Cutoff", 0.5f); m.EnableKeyword("_ALPHATEST_ON");
            return m;
        }
        static Material FillMat()
        {
            // a Lit material switched to transparent at runtime blew out the post effects (black/white frame), so: the plain
            // alpha-blended sprite shader, unlit. Without it (or field_fill_alpha 0) there is no fill.
            float al = Knobs.Get("field_fill_alpha", 0.025f); var sh = Shader.Find("Sprites/Default");
            if (al <= 0f || sh == null) return null;
            return new Material(sh) { color = new Color(0.3f, 0.75f, 1f, al), renderQueue = 3000 };
        }
        // one quarter's outline: the diagonal from the +a engine corner, the outer edge, the diagonal back; a diagonal shared
        // with an open neighbour is dropped (only for an open face) so open quarters merge into one outline
        static Vector3[] Quarter(int s, float h, float F, bool merge)
        {
            var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x); var up = Vector3.up * 0.12f;
            var pts = new System.Collections.Generic.List<Vector3>();
            if (!(merge && EngineCore.SideOpen((s + 3) % 4))) pts.Add(o * h + a * h + up);
            pts.Add(o * F + a * F + up); pts.Add(o * F - a * F + up);
            if (!(merge && EngineCore.SideOpen((s + 1) % 4))) pts.Add(o * h - a * h + up);
            return pts.ToArray();
        }
        static void FillMesh(Mesh mesh, int s, float h, float F)
        {
            var d = Grid.Dirs[s]; var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x); var up = Vector3.up * 0.04f;
            mesh.Clear();
            mesh.vertices = new[] { o * h + a * h + up, o * F + a * F + up, o * F - a * F + up, o * h - a * h + up };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }; // both sides
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }

        public static void Tick(float dt)
        {
            Blackout = Mathf.Max(0, Blackout - dt);
            Gasket.Tick();
            if (!rings[0]) return;
            float r = Radius;
            int mode = Blackout > 0 ? 2 : Level > 1.01f ? 1 : 0;
            int sides = EngineCore.SidesOpen;
            if (Shape == 2)
            {
                TickCreep(dt);
                SetHeatGlobals();
                if (Stage != loggedStage) { loggedStage = Stage; Telemetry.Log("heat_r", "stage", Stage, "r", Mathf.Round(HeatR)); }
                var fr = FaceR; float h = EngineCore.Half; bool moved = sides != shownSides;
                for (int s = 0; s < 4; s++) moved |= Mathf.Abs(fr[s] - shownRf[s]) > 0.05f;
                // Art's frost ground draws the edge itself (its orange line, build mode only): the field lines and fill stay hidden
                if (frostMat && Knobs.GetI("heat_lines_on_frost", 0) == 0)
                {
                    for (int s = 0; s < 4; s++) { rings[s].enabled = false; dashes[s].enabled = false; if (fills[s].gameObject.activeSelf) fills[s].gameObject.SetActive(false); }
                    shownSides = -1;
                }
                else if (moved)
                {
                    bool sidesChanged = sides != shownSides; shownSides = sides; shownR = r;
                    for (int s = 0; s < 4; s++)
                    {
                        shownRf[s] = fr[s];
                        bool lit = fr[s] > h + 0.01f, open = EngineCore.SideOpen(s);
                        rings[s].enabled = lit; fills[s].gameObject.SetActive(lit); dashes[s].enabled = !open;
                        if (lit)
                        {
                            var p = Arc(s, h, fr[s], fr[(s + 3) & 3], fr[(s + 1) & 3], true, false); rings[s].positionCount = p.Length; rings[s].SetPositions(p);
                            FillPoly(fills[s].sharedMesh, Arc(s, h, fr[s], 0f, 0f, false, true));
                        }
                    }
                    if (sidesChanged || Mathf.Abs(HeatR - dashR) > 1f) // a sealed quarter: the dim dashed arc where its heat would reach
                    {
                        dashR = HeatR;
                        for (int s = 0; s < 4; s++) { var p = Arc(s, h, dashR, 0f, 0f, false, false); dashes[s].positionCount = p.Length; dashes[s].SetPositions(p); }
                    }
                }
            }
            else if (Shape == 1)
            {
                if (Mathf.Abs(r - shownR) > 0.05f || sides != shownSides)
                {
                    bool sidesChanged = sides != shownSides;
                    shownR = r; shownSides = sides;
                    float h = EngineCore.Half, F = h + r;
                    for (int s = 0; s < 4; s++)
                    {
                        bool open = EngineCore.SideOpen(s);
                        rings[s].enabled = open; fills[s].gameObject.SetActive(open); dashes[s].enabled = !open;
                        if (open) { var p = Quarter(s, h, F, true); rings[s].positionCount = p.Length; rings[s].SetPositions(p); FillMesh(fills[s].sharedMesh, s, h, F); }
                    }
                    if (sidesChanged || Mathf.Abs(r - dashR) > 1f) // the dashes only follow the stage reach, not every burn wobble
                    {
                        dashR = r;
                        for (int s = 0; s < 4; s++) { var p = Quarter(s, h, F, false); dashes[s].positionCount = p.Length; dashes[s].SetPositions(p); }
                    }
                }
            }
            else if (Mathf.Abs(r - shownR) > 0.05f || sides != shownSides)
            {
                shownR = r; shownSides = sides;
                for (int s = 0; s < 4; s++) { dashes[s].enabled = false; fills[s].gameObject.SetActive(false); rings[s].positionCount = 4; }
                float h = EngineCore.Half, w = HalfWidth;
                for (int s = 0; s < 4; s++)
                {
                    rings[s].enabled = EngineCore.SideOpen(s);
                    var d = Grid.Dirs[s];
                    var o = new Vector3(d.x, 0, d.y); var a = new Vector3(-d.y, 0, d.x);
                    var up = Vector3.up * 0.12f;
                    rings[s].SetPosition(0, o * h + a * w + up);
                    rings[s].SetPosition(1, o * (h + r) + a * w + up);
                    rings[s].SetPosition(2, o * (h + r) - a * w + up);
                    rings[s].SetPosition(3, o * h - a * w + up);
                }
            }
            if (mode != shownMode)
            {
                shownMode = mode;
                var c = mode == 2 ? new Color(1f, 0.25f, 0.2f) : mode == 1 ? new Color(1f, 0.75f, 0.3f) : new Color(0.3f, 0.75f, 1f);
                var m = Prim.Emissive(c); m.SetColor("_EmissionColor", c * 1.6f);
                foreach (var ring in rings) ring.sharedMaterial = m;
            }
        }
    }
}
