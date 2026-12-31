using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // BUILD-FACTS (the director 31 Dec, "I cant seem to build on the actual game land"): a count, no fix. Run with his rows (grid.frame on).
    // Round where he wakes on seed 1: 200 spots at random within 150 m (seeded, so the same spots every run), each asked the builder's
    // own ground rule as it reads today (GridBuild.Read / Foot: the five heights of a 0.96 m square, flatSpreadM; the levels from the
    // slab's square) and BUILD-1's rock and trunk rule (Loop/Grid/GridRocks.cs in joint-16, grid.rock_allow_m: copied below). Also: the standing trees and the
    // sticks and logs that lie within 60 m of him. Nothing is set and nothing is changed.
    public static partial class HudGate
    {
        public static void BuildLand()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1200;
            Begin("build_land.txt", RunBuildLand());
        }

        // the builder's own ground read (GridBuild.G: the fine dug ground if there is one, else the land), taken from it so the count asks exactly what it asks
        static System.Func<float, float, float> bg;
        static float BG(float x, float z) => bg != null ? bg(x, z) : O.Valley.Ground.SurfaceHeight(x, z);
        static float Earth(float x, float z) => Mathf.Min(BG(x, z), O.Valley.Ground.GroundHeight(x, z)); // GridColumns.Earth: under the snow
        static float EarthLo(Vector3 mid, float yaw)
        {   // GridColumns.EarthLo: five earth heights over the post's own 0.3 m square
            float lo = float.MaxValue, h = GridWall.ColW * 0.5f; var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (var o in new[] { new Vector2(-h, -h), new Vector2(h, -h), new Vector2(-h, h), new Vector2(h, h), Vector2.zero }) { var q = mid + rot * new Vector3(o.x, 0f, o.y); lo = Mathf.Min(lo, Earth(q.x, q.z)); }
            return lo;
        }
        static readonly Dictionary<string, int> pwpWhy = new Dictionary<string, int>();
        static void Tally(string w) { pwpWhy.TryGetValue(w, out int k); pwpWhy[w] = k + 1; }
        // the builder's cell read: lowest and highest of five heights on a 0.96 m square, turned by yaw
        static void Cell(Vector3 mid, float yaw, out float lo, out float hi)
        {
            lo = float.MaxValue; hi = float.MinValue; var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (var o in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero })
            { var p = mid + rot * new Vector3(o.x * 0.96f, 0f, o.y * 0.96f); float h = BG(p.x, p.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
        }

        // BUILD-1's rule (Loop/Grid/GridRocks.cs WorldThingIn, joint-16) copied here as written, so it can be asked on eb1a56350's land where it is not built
        const float RockAllowM = 0.15f;
        static GE.Survival.Terrain.TerrainTrees treesRigBL; static readonly List<(Vector3 at, float r)> treesNearBL = new List<(Vector3, float)>();
        static string WorldThing(Vector3 centre, Vector3 half, float yaw)
        {
            float a = RockAllowM; var h = new Vector3(Mathf.Max(0.02f, half.x - a), Mathf.Max(0.02f, half.y - a), Mathf.Max(0.02f, half.z - a)); var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (var c in Physics.OverlapBox(centre, h, rot, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!c) continue;
                var it = c.GetComponentInParent<GE.Survival.Items.ItemThing>(); if (it && GE.Survival.Items.ItemShapes.IsRock(it.Id)) return "rock";
                if (c.GetComponentInParent<GE.Survival.Terrain.TerrainTrees>()) return "tree";
            }
            if (!treesRigBL) treesRigBL = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>();
            if (treesRigBL)
            {
                treesNearBL.Clear(); treesRigBL.StandingNear(centre, h.x + h.z + 1f, treesNearBL);
                foreach (var t in treesNearBL)
                {
                    var d = Quaternion.Inverse(rot) * new Vector3(t.at.x - centre.x, 0f, t.at.z - centre.z);
                    float dx = Mathf.Max(0f, Mathf.Abs(d.x) - h.x), dz = Mathf.Max(0f, Mathf.Abs(d.z) - h.z);
                    if (dx * dx + dz * dz < t.r * t.r && centre.y + h.y > t.at.y) return "tree";
                }
            }
            return "";
        }

        static IEnumerator RunBuildLand()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                return O && O.Ready && Wood && Wood.Ready && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(10); // the near land, its rocks and trees settle
            var g = GridBuild.Live; float flat = g ? g.flatSpreadM : 0.25f;
            var gm = typeof(GridBuild).GetMethod("G", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new[] { typeof(float), typeof(float) }, null);
            bg = g && gm != null ? (System.Func<float, float, float>)System.Delegate.CreateDelegate(typeof(System.Func<float, float, float>), g, gm) : null;
            if (bg == null) Log("   --   the builder's ground read was not found: the land's own height is used");
            var me = O.Valley.Player.transform.position;
            Log($"=== BUILD-FACTS seed 1: he wakes at ({me.x:0.0}, {me.z:0.0}); grid.frame {(GridBuild.FrameOn ? "on" : "OFF")}; flatSpreadM {flat:0.00} m; grid.rock_allow_m {RockAllowM:0.00} m (BUILD-1's default; in eb1a56350 no rock or trunk refuses a piece: this count asks BUILD-1's rule as written)");
            var rng = new System.Random(20261231);
            pwpWhy.Clear(); int pwpOk = 0, pwpRock = 0, pwpRockOnly = 0; int n = 0, cellOk = 0, cellRock = 0, cellBoth = 0, ringFlat = 0, ringLevel = 0, ringRock = 0, ringAll = 0, ringAllNoRock = 0, inWater = 0;
            var spreads = new List<float>();
            for (int i = 0; i < 200; i++)
            {
                float a = (float)(rng.NextDouble() * Mathf.PI * 2.0), r = 150f * Mathf.Sqrt((float)rng.NextDouble()), yaw = (float)(rng.NextDouble() * 360.0);
                var c = me + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); c.y = BG(c.x, c.z); n++;
                if (O.Valley.Ground != null && !O.Valley.Ground.Contains(c.x, c.z)) { inWater++; continue; }
                // one wall piece on the ground at the spot
                Cell(c, yaw, out float lo, out float hi); float sp = hi - lo; spreads.Add(sp);
                bool flatOk = sp < flat; string thing = WorldThing(new Vector3(c.x, lo + 0.5f, c.z), new Vector3(0.5f, 0.5f, 0.5f), yaw);
                if (flatOk) cellOk++; if (thing != "") cellRock++; if (flatOk && thing == "") cellBoth++;
                // POST + WALL + POST in a row (posts on squares -1 and +1, the wall on 0, along yaw), the slab's square just behind the wall (0, -1)
                {
                    var rt = Quaternion.Euler(0f, yaw, 0f);
                    Cell(c + rt * new Vector3(0f, 0f, -1f), yaw, out float sl, out float sh); float lv0 = sh - 0.03f;
                    string pwhy = "";
                    for (int part = 0; part < 3 && pwhy == ""; part++)
                    {
                        var m = c + rt * new Vector3(part - 1, 0f, 0f);
                        if (part != 1)
                        {
                            float earth = EarthLo(m, yaw); GridBuild.ColumnFit(earth, lv0, 2, flat, out int plv, out _);
                            if (plv < 0) { GridBuild.ColumnFit(earth, lv0, 4, flat, out int plv4, out _); pwhy = plv4 < 0 ? "post: the earth lies more than 1.25 m under the slab's level (no post long enough)" : "post: the 1 m post is too short here (the earth lies more than 0.25 m under the slab's level; the 2 m post would go)"; }
                        }
                        else
                        {
                            Cell(m, yaw, out float wl, out float wh); int foot = GridBuild.FootOf(wl, lv0, flat);
                            if (foot < 0) pwhy = "wall: the ground lies under the build's level (it asks for a column)";
                            else if (wh - wl >= flat) pwhy = $"wall: not flat (spread {flat:0.00} m or more)";
                            else if (foot > 0) Tally("(passes, but the wall stands a level up, sunk into the slope)");
                        }
                    }
                    if (pwhy == "") { pwpOk++; Tally("passes"); } else Tally(pwhy);
                    bool rockLine = false; for (int part = -1; part <= 1; part++) { var m = c + rt * new Vector3(part, 0f, 0f); Cell(m, yaw, out float ql, out _); if (WorldThing(new Vector3(m.x, ql + 0.5f, m.z), new Vector3(0.5f, 0.5f, 0.5f), yaw) != "") rockLine = true; }
                    if (rockLine) { pwpRock++; if (pwhy == "") pwpRockOnly++; }
                }
                // a first shelter: 2 x 2 squares inside, its ring of 12 wall squares; the slab's square is the first ring corner (level 0 from its highest ground)
                var rot = Quaternion.Euler(0f, yaw, 0f); bool allFlat = true, allLevel = true, anyThing = false; float level0 = 0f; bool first = true;
                for (int x = -2; x <= 1; x++) for (int z = -2; z <= 1; z++)
                {
                    bool ring = x == -2 || x == 1 || z == -2 || z == 1; if (!ring) continue;
                    var m = c + rot * new Vector3(x + 0.5f, 0f, z + 0.5f); Cell(m, yaw, out float l, out float h);
                    if (first) { level0 = h - 0.03f; first = false; }
                    if (h - l >= flat) allFlat = false;
                    int foot = GridBuild.FootOf(l, level0, flat); if (foot != 0) allLevel = false; // 0: the build's own level; <0 needs a column, >0 stands sunk a level up
                    if (WorldThing(new Vector3(m.x, l + 0.5f, m.z), new Vector3(0.5f, 0.5f, 0.5f), yaw) != "") anyThing = true;
                }
                if (allFlat) ringFlat++; if (allFlat && allLevel) ringLevel++; if (anyThing) ringRock++; if (allFlat && allLevel && !anyThing) ringAll++; if (allFlat && allLevel) ringAllNoRock++;
            }
            spreads.Sort(); float Q(float q) => spreads.Count == 0 ? 0f : spreads[Mathf.Clamp(Mathf.RoundToInt(q * (spreads.Count - 1)), 0, spreads.Count - 1)];
            int m2 = n - inWater;
            Log($"   spots {n}, off the land or in water {inWater}, asked {m2}");
            Log($"   the spread of one square (high minus low of five heights): a quarter under {Q(0.25f):0.00} m, half under {Q(0.5f):0.00} m, three quarters under {Q(0.75f):0.00} m, 90 % under {Q(0.9f):0.00} m");
            Log($"   ONE WALL PIECE on the ground: flat enough {cellOk} of {m2} ({100f * cellOk / Mathf.Max(1, m2):0} %); in a rock or trunk (BUILD-1) {cellRock}; both rules pass {cellBoth} ({100f * cellBoth / Mathf.Max(1, m2):0} %)");
            Log($"   POST + WALL + POST (the slab just behind): all three go {pwpOk} of {m2} ({100f * pwpOk / Mathf.Max(1, m2):0} %); the first refusal met, counted:");
            foreach (var kv in pwpWhy) Log($"      {kv.Value,4}  {kv.Key}");
            Log($"   with BUILD-1's rock and trunk rule as well (not in eb1a56350): a rock or trunk in one of the three squares at {pwpRock} spots; of the spots that pass today it would refuse {pwpRockOnly}");
            Log($"   A FIRST SHELTER (12 wall squares round 2 x 2): every square flat {ringFlat} ({100f * ringFlat / Mathf.Max(1, m2):0} %); flat and all on the slab's level (no column) {ringLevel} ({100f * ringLevel / Mathf.Max(1, m2):0} %); a rock or trunk in one of them {ringRock}; all pass with BUILD-1 {ringAll} ({100f * ringAll / Mathf.Max(1, m2):0} %)");
            // what lies round him
            var trees = new List<(Vector3 at, float r)>(); var tr = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>();
            float nearest = -1f;
            if (tr) { tr.StandingNear(me, 150f, trees); foreach (var t in trees) { float d = Vector2.Distance(new Vector2(t.at.x, t.at.z), new Vector2(me.x, me.z)); if (nearest < 0f || d < nearest) nearest = d; } }
            int t30 = 0, t60 = 0, t100 = 0; foreach (var t in trees) { float d = Vector2.Distance(new Vector2(t.at.x, t.at.z), new Vector2(me.x, me.z)); if (d <= 30f) t30++; if (d <= 60f) t60++; if (d <= 100f) t100++; }
            Log($"   standing trees: within 30 m {t30}, within 60 m {t60}, within 100 m {t100}; the nearest {nearest:0} m");
            int s30 = 0, s60 = 0, l60 = 0, k60 = 0; float kg60 = 0f;
            foreach (var p in Wood.W.Pieces)
            {
                if (p == null || p.Held || p.Fixed || p.Stone) continue; float d = Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), new Vector2(me.x, me.z)); if (d > 60f) continue;
                string id = LoopInventory.IdOf(p); if (id == "stick") { s60++; if (d <= 30f) s30++; } else if (p.Kind == "log") { l60++; kg60 += p.Kg; } else k60++;
            }
            Log($"   lying wood within 60 m: sticks {s60} ({s30} within 30 m), logs {l60} ({kg60:0} kg), other wood pieces {k60}");
            yield return Kept(0.5);
        }
    }
}
