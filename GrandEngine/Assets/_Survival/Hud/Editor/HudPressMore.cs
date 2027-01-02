using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1, the cases the first check left out:
    //   what throws the dark oval beside the 10 degree floor; a floor laid by the mouse button with the hammer in his hand; him standing
    //   where the land moves; a burning fire, the work bench and a thing frozen in ice beside a new block; the lone cube from his eyes.
    //   REAL: the number key, the look by the mouse, the left button. FORCED: the stones and the hammer in his pack, where he stands,
    //   the fire, the bench; without a window the mouse is not locked, so the builder is told it is (GridBuild.GateLocked).
    public static partial class HudGate
    {
        public static void GroundPressMore()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = Environment.GetCommandLineArgs();
            int ai = Array.IndexOf(args, "-liftStills");
            flDir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : "";
            if (flDir != "")
                Directory.CreateDirectory(flDir);
            gpSave = Path.Combine(Path.GetTempPath(), "ground_press_gate.sav");
            Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(Path.GetTempPath(), "ground_press_none.sav"));
            Begin("ground_press_more.txt", RunGroundPressMore());
        }

        static IEnumerator RunGroundPressMore()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            gpWords.Clear();
            Say(g && fdBag && fdBag.Inv != null && GridBuild.PressOn, $"the builder is in the world, he has a pack, and the blocks press ({GridBuild.PressOn})");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.PressOn)
                yield break;
            yield return ForestCalm();
            FdStock();
            yield return GpOval(g);
            yield return GpClicks(g);
            yield return GpStands(g);
            yield return GpFireAndBench(g);
            yield return GpIce(g);
            yield return GpLone(g);
            Log($"WORDS {(gpWords.Count == 0 ? "nothing was refused" : string.Join("; ", gpWords.OrderByDescending(x => x.Value).Select(x => $"{x.Value} x {x.Key}")))}");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }

        // ---------------- the dark oval ----------------

        // the mean light of a small square of the picture from a place (0..1); the picture is not kept
        static float GpLight(Vector3 at, Vector3 from, float u, float v)
        {
            var cam = O.Valley.Camera.GetComponent<Camera>();
            var t = cam.transform;
            var p0 = t.position;
            var r0 = t.rotation;
            t.position = from;
            t.rotation = Quaternion.LookRotation(at + Vector3.up * 0.4f - from, Vector3.up);
            var rt = RenderTexture.GetTemporary(1600, 900, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = old;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(40, 24, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(u * 1600f - 20f, v * 900f - 12f, 40, 24), 0, 0);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            float s = 0f;
            foreach (var c in tex.GetPixels())
                s += c.grayscale;
            Object.DestroyImmediate(tex);
            t.position = p0;
            t.rotation = r0;
            return s / (40f * 24f);
        }

        static Vector3 gpOpen;

        static IEnumerator GpOval(GridBuild g)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Log("   the dark oval: NOT ASKED: Unity draws nothing here");
                yield break;
            }
            var at = GpFind(10f, 20f);
            yield return GpFloor(g, at, GpDownhill(at), "the slope of 10 degrees", "o_10deg", false);
            var s = gpLast;
            if (s == null)
                yield break;
            gpOpen = s.At;
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            var from = s.At + turn * new Vector3(7f, 4f, -5f);
            // the middle of the oval in the first picture: 775 from the left, 685 from the top
            const float U = 775f / 1600f;
            const float V = 1f - 685f / 900f;
            var cam = O.Valley.Camera.GetComponent<Camera>();
            var p0 = cam.transform.position;
            var r0 = cam.transform.rotation;
            cam.transform.position = from;
            cam.transform.rotation = Quaternion.LookRotation(s.At + Vector3.up * 0.4f - from, Vector3.up);
            float aspect = cam.aspect;
            cam.aspect = 1600f / 900f;
            var ray = cam.ViewportPointToRay(new Vector3(U, V, 0f));
            cam.aspect = aspect;
            cam.transform.SetPositionAndRotation(p0, r0);
            var spot = ray.origin;
            for (float m = 0.5f; m < 30f; m += 0.02f)
            {
                spot = ray.GetPoint(m);
                if (spot.y < FdH(spot.x, spot.z))
                    break;
            }
            var lp = Quaternion.Inverse(turn) * (spot - s.At);
            var gd = O.Valley.Ground;
            gd.Nearest(spot.x, spot.z, out int pi, out int pj);
            Log($"   OVAL its middle lies {lp.x:0.00} m right and {lp.z:0.00} m downhill of the floor's middle (the floor ends at 2.5), {spot.y - s.Level0:+0.00;-0.00} m against the floor; the land there was moved {gd.LandAt(pi, pj):+0.00;-0.00} m");
            string cut = "";
            for (float z = -6f; z <= 1f; z += 0.5f)
            {
                var q = s.At + turn * new Vector3(lp.x, 0f, z);
                gd.Nearest(q.x, q.z, out int i, out int j);
                cut += $" {z:0.0}: {FdH(q.x, q.z) - s.Level0:+0.00;-0.00} (seed {FdH(q.x, q.z) - gd.LandAt(i, j) - s.Level0:+0.00;-0.00});";
            }
            Log($"   OVAL the land on a line downhill through it, metres against the floor:{cut}");
            float here = GpLight(s.At, from, U, V);
            var sun = Object.FindObjectsByType<Light>().Where(l => l.type == LightType.Directional && l.enabled && l.intensity > 0f).OrderByDescending(l => l.intensity).FirstOrDefault();
            if (!sun)
            {
                Log("   OVAL no sun is found");
                yield break;
            }
            var to = -sun.transform.forward;
            var he = O.Valley.Player.transform.position;
            Log($"   OVAL the sun stands {Mathf.Asin(to.y) * Mathf.Rad2Deg:0} degrees up; he stands {(Flat3(he) - Flat3(spot)).magnitude:0.0} m from the oval's middle, {Vector3.Cross(he + Vector3.up - spot, to).magnitude:0.0} m off the line from it to the sun; the picture's light there: {here:0.00}");
            var was = sun.shadows;
            sun.shadows = LightShadows.None;
            float bare = GpLight(s.At, from, U, V);
            FlStillFrom("o_10deg_5_shadows_off", s.At, from);
            sun.shadows = was;
            Log($"   OVAL with the sun's shadows off the light there is {bare:0.00}: {(bare > here + 0.05f ? "it IS a shadow, thrown by something" : "it is NOT a thrown shadow")}");
            // does the land itself stand in the sun's way: now, and with the seed's land
            float Blocked(Vector3 q, bool seed, out float where)
            {
                float most = -9f;
                where = 0f;
                float flat = new Vector2(to.x, to.z).magnitude;
                for (float m = 0.3f; m < 40f; m += 0.1f)
                {
                    float x = q.x + to.x / flat * m;
                    float z = q.z + to.z / flat * m;
                    if (!gd.Contains(x, z))
                        break;
                    gd.Nearest(x, z, out int i, out int j);
                    gd.Nearest(q.x, q.z, out int qi, out int qj);
                    float h = FdH(x, z) - (seed ? gd.LandAt(i, j) : 0f) - (q.y - (seed ? gd.LandAt(qi, qj) : 0f)) - m * to.y / flat;
                    if (h <= most)
                        continue;
                    most = h;
                    where = m;
                }
                return most;
            }
            float nowUp = Blocked(spot, false, out float nowAt);
            float seedUp = Blocked(spot, true, out float seedAt);
            Log($"   OVAL on the line to the sun the land stands {nowUp * 100f:+0;-0} cm over the line, {nowAt:0.0} m off; before the floor was laid {seedUp * 100f:+0;-0} cm");
            for (float z = -5f; z <= 0.1f; z += 0.5f)
            {
                string row = "";
                for (float x = 0f; x <= 6.1f; x += 0.5f)
                {
                    var q = s.At + turn * new Vector3(x, 0f, z);
                    q.y = FdH(q.x, q.z);
                    row += Blocked(q, false, out _) > 0.02f ? (Blocked(q, true, out _) > 0.02f ? " o" : " X") : " .";
                }
                Log($"   OVAL {z:+0.0;-0.0} m:{row}   (from the floor's middle to 6 m right; X in the land's shadow now and not before, o both)");
            }
            // who throws it: every drawn thing near the line to the sun, taken away one after the other
            string who = "";
            foreach (var r in Object.FindObjectsByType<Renderer>())
            {
                if (!r.enabled || r.shadowCastingMode == ShadowCastingMode.Off)
                    continue;
                var b = r.bounds;
                b.Expand(0.6f);
                if (!b.IntersectRay(new Ray(spot + to * 0.05f, to)))
                    continue;
                // only its shadow goes: it is still drawn itself
                var cast = r.shadowCastingMode;
                r.shadowCastingMode = ShadowCastingMode.Off;
                float without = GpLight(s.At, from, U, V);
                r.shadowCastingMode = cast;
                string line = r.name;
                for (var t = r.transform.parent; t; t = t.parent)
                    line = t.name + "/" + line;
                Log($"   OVAL on the line to the sun: {line} ({r.GetType().Name}, {r.shadowCastingMode}, {r.bounds.size.x:0.0} x {r.bounds.size.y:0.0} x {r.bounds.size.z:0.0} m, {(r.bounds.center - spot).magnitude:0.0} m off): without its shadow {without:0.00}");
                if (without > here + 0.05f)
                    who += (who == "" ? "" : "; ") + line;
            }
            // him out of the way, everything else as it is
            O.Valley.Player.Teleport(Ground(s.At + turn * new Vector3(-14f, 0f, 9f)) + Vector3.up * 0.1f, s.Yaw);
            yield return Kept(1.5);
            float gone = GpLight(s.At, from, U, V);
            FlStillFrom("o_10deg_6_he_stands_elsewhere", s.At, from);
            Log($"   OVAL with him 16 m off the light there is {gone:0.00}");
            Say(who != "" || gone > here + 0.05f || bare <= here + 0.05f, $"the dark oval is told: thrown by {(who == "" ? "nothing drawn by a renderer" : who)}; he {(gone > here + 0.05f ? "DOES" : "does not")} throw it");
        }

        // ---------------- by the mouse button ----------------

        static IEnumerator GpHammer(GridBuild g)
        {
            var inv = fdBag.Inv;
            FdStock();
            if (inv.CountOf(GridBuild.HammerId) == 0)
                inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            if (!g.HammerInHand && hs >= 0 && hs < inv.BarSlots)
            {
                yield return GateInput.Tap(GateInput.Digit(hs));
                yield return Frames(6);
            }
            Say(g.HammerInHand, $"the hammer is in his hand by the number key (place {hs + 1})");
            yield return FdHold(GridBuild.Piece.Slab);
        }

        static IEnumerator GpClicks(GridBuild g)
        {
            yield return GpHammer(g);
            if (!g.HammerInHand)
                yield break;
            GridBuild.GateLocked = true;
            var at = GpFind(10f, 20f);
            float yaw = GpDownhill(at);
            int slabs = g.Slabs.Count;
            int clicks = 0;
            O.Valley.Player.Teleport(Ground(at - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 2.6f) + Vector3.up * 0.05f, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(1.5);
            for (int n = 0; n < 4 && g.Slabs.Count == slabs; n++)
            {
                yield return GateInput.LookAt(O.Valley.Camera, Ground(at + Vector3.right * n * 0.7f), 0.8f, 160);
                yield return Frames(6);
                yield return GateInput.Click();
                clicks++;
                yield return Kept(0.4);
            }
            Say(g.Slabs.Count == slabs + 1, $"BY CLICKS the first block is set with the left button ({clicks} clicks; '{g.LastLine}')");
            if (g.Slabs.Count != slabs + 1)
            {
                GridBuild.GateLocked = false;
                yield break;
            }
            var s = g.Slabs[g.Slabs.Count - 1];
            var order = new List<Vector2Int>();
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                    if (i != 0 || j != 0)
                        order.Add(new Vector2Int(i, j));
            order = order.OrderBy(k => Mathf.Abs(k.x) + Mathf.Abs(k.y)).ToList();
            int set = 1;
            float sank = 0f;
            float hung = 0f;
            foreach (var k in order)
            {
                int had = g.BlocksOf(s);
                FdStock();
                // he stands on the far side of the square from the floor and looks at the land there, as a player does
                var mid = Ground(g.CellWorld(s, k));
                var out2 = (Flat3(mid) - Flat3(s.At)).normalized;
                for (int n = 0; n < 4 && g.BlocksOf(s) == had; n++)
                {
                    var stand = Ground(mid + Quaternion.Euler(0f, n * 50f, 0f) * out2 * 2.3f);
                    float yw = Mathf.Atan2(mid.x - stand.x, mid.z - stand.z) * Mathf.Rad2Deg;
                    O.Valley.Player.Teleport(stand + Vector3.up * 0.05f, yw);
                    O.Valley.Camera.ResetView(yw);
                    yield return Kept(0.8);
                    yield return GateInput.LookAt(O.Valley.Camera, mid, 0.6f, 160);
                    yield return Frames(6);
                    if (g.AimK != k)
                        continue;
                    yield return GateInput.Click();
                    clicks++;
                    yield return Kept(0.4);
                    var feet = O.Valley.Player.transform.position;
                    float over = feet.y - O.Valley.Ground.FirmHeight(feet.x, feet.z);
                    sank = Mathf.Min(sank, over);
                    hung = Mathf.Max(hung, over);
                }
                if (g.BlocksOf(s) > had)
                    set++;
                else
                    FdCount(gpWords, "by a click at " + k + ": " + FdKey(g.AimK == k ? g.LastLine : "the ghost was not on the square"));
            }
            GridBuild.GateLocked = false;
            yield return Kept(1.0);
            Say(set == 9 && s.Press, $"BY CLICKS {set} of 9 blocks stand ({clicks} clicks of the left button), and the build presses the land ({s.Press})");
            var gd = O.Valley.Ground;
            float most = -9f;
            foreach (var c in s.Cells.Values)
                if (c.Block)
                    for (float x = -0.45f; x <= 0.46f; x += 0.15f)
                        for (float z = -0.45f; z <= 0.46f; z += 0.15f)
                        {
                            var p = g.CellWorld(s, c.K + new Vector2(x, z));
                            most = Mathf.Max(most, gd.SurfaceHeight(p.x, p.z) - g.BaseY(s, c.K, c.BlockLv));
                        }
            Say(most < 0.02f, $"BY CLICKS the land stands nowhere over a block's top ({most * 100f:0} cm)");
            Say(sank > -0.12f && hung < 0.15f, $"BY CLICKS after each click he stood on the firm snow: {sank * 100f:0} to {hung * 100f:0} cm over it");
            FlStillFrom("p_clicked_floor", s.At, s.At + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(5f, 3f, -4f));
        }

        // ---------------- he stands where the land moves ----------------

        static IEnumerator GpStands(GridBuild g)
        {
            var at = GpFind(15f, 20f);
            float yaw = GpDownhill(at);
            var turn = Quaternion.Euler(0f, yaw, 0f);
            string why = "";
            O.Valley.Player.Teleport(Ground(at + turn * new Vector3(6f, 0f, 0f)) + Vector3.up * 0.05f, yaw);
            yield return Kept(2.0);
            if (!g.FirstOk(Ground(at), yaw, out why))
            {
                Log($"   he stands where the land moves: NOT ASKED: no first block goes there ('{why}')");
                yield break;
            }
            g.FoundSet(0, null, Vector2Int.zero, Ground(at), yaw);
            var s = g.Slabs[g.Slabs.Count - 1];
            yield return Kept(1.0);
            // the next block, and him beside it: downhill the land rises under him, uphill it sinks
            foreach (var (k, off, name) in new[] { (new Vector2Int(0, 1), new Vector2(0f, 2.05f), "downhill of the new block"), (new Vector2Int(0, -1), new Vector2(0f, -2.05f), "uphill of it"), (new Vector2Int(0, 2), new Vector2(0f, 3.05f), "downhill of the third"), (new Vector2Int(0, -2), new Vector2(0f, -3.05f), "uphill of the fourth") })
            {
                var stand = Ground(g.CellWorld(s, off));
                O.Valley.Player.Teleport(stand + Vector3.up * 0.02f, yaw);
                yield return Kept(1.5);
                var p0 = O.Valley.Player.transform.position;
                float gap0 = p0.y - O.Valley.Ground.FirmHeight(p0.x, p0.z);
                if (!g.BlockOk(s, k, out int lv, out why))
                {
                    Log($"   STANDS {name}: NOT ASKED: '{why}'");
                    continue;
                }
                float h0 = FdH(p0.x, p0.z);
                g.FoundSet(0, s, k, s.At, yaw);
                float moved = FdH(p0.x, p0.z) - h0;
                float low = 9f;
                float high = -9f;
                float side = 0f;
                string trace = "";
                float t0 = Time.time;
                while (Time.time - t0 < 1.5f)
                {
                    yield return null;
                    var p = O.Valley.Player.transform.position;
                    float gap = p.y - O.Valley.Ground.FirmHeight(p.x, p.z);
                    if (trace.Length < 260)
                        trace += $" {gap * 100f:0}";
                    low = Mathf.Min(low, gap);
                    high = Mathf.Max(high, gap);
                    side = Mathf.Max(side, (Flat3(p) - Flat3(p0)).magnitude);
                }
                Say(low > -0.02f && high < gap0 + 0.03f && side < 0.1f, $"STANDS {name}: the land moved {moved * 100f:+0;-0} cm under him; his feet were {gap0 * 100f:0} cm over the firm snow and stayed between {low * 100f:0} and {high * 100f:0} over the next 1.5 s; pushed aside {side * 100f:0} cm");
                Log($"   STANDS {name}, frame by frame, cm:{trace}");
            }
        }

        // ---------------- a burning fire and the work bench ----------------

        static IEnumerator GpFireAndBench(GridBuild g)
        {
            // the open snow round the first floor of this check
            var at = gpOpen;
            float yaw = 0f;
            var turn = Quaternion.identity;
            string why = "";
            O.Valley.Player.Teleport(Ground(at + Vector3.right * 7f) + Vector3.up * 0.05f, 0f);
            yield return Kept(2.5);
            bool free = false;
            for (float r = 11f; r < 50f && !free; r += 2f)
                for (int n = 0; n < 24 && !free; n++)
                {
                    var q = Ground(gpOpen + Quaternion.Euler(0f, n * 15f, 0f) * Vector3.forward * r);
                    float deg = FdDeg(q);
                    if (deg < 8f || deg > 17f)
                        continue;
                    yaw = GpDownhill(q);
                    turn = Quaternion.Euler(0f, yaw, 0f);
                    free = g.FirstOk(q, yaw, out why) && GpClear(q + turn * new Vector3(0f, 0f, -2.4f), q + turn * new Vector3(0f, 0f, 2.6f), out _);
                    if (free)
                        at = q;
                }
            O.Valley.Player.Teleport(Ground(at + turn * new Vector3(6f, 0f, 0f)) + Vector3.up * 0.05f, yaw);
            yield return Kept(2.0);
            // the fire 1.1 m uphill of the block's edge, the bench as far downhill
            var hearth = Ground(at + turn * new Vector3(0f, 0f, -1.6f));
            var mine = new List<WoodPiece>();
            for (int i = 0; i < 5; i++)
            {
                var c = hearth + Vector3.up * (0.04f + 0.03f * i);
                var half = Quaternion.Euler(0f, i * 36f, 0f) * Vector3.forward * 0.3f;
                var p = Wood.W.Make("stick", 0.1f, c - half, c + half);
                Wood.W.Pieces.Add(p);
                mine.Add(p);
                for (int n = 0; n < p.S.Length; n++)
                    Wood.W.Light(p, p.S[n].At, false);
            }
            var craft = CraftSlice.I;
            var extra = BuildExtras.All.OfType<IBuildExtraAt>().FirstOrDefault(x => ((IBuildExtra)x).Id == GridBuild.BenchId);
            var benchAt = Ground(at + turn * new Vector3(0f, 0f, 1.7f));
            for (int i = 0; i < 40 && fdBag.Inv.CountOf("stick") < 20; i++)
                if (fdBag.Inv.Add("stick", Wood.W.MakeOf("stick", 3f, 0.9f, 0f, at, at + Vector3.right)) < 0)
                    break;
            if (extra != null)
                extra.SetAt(benchAt, yaw, out why);
            // a storage box, beside the fire on the uphill side
            if (!StorageBoxes.I)
            {
                StorageBoxes.SwitchOn = true;
                StorageBoxes.Begin(fdBag.gameObject);
            }
            var box = StorageBoxes.I.Build(Ground(at + turn * new Vector3(1.4f, 0f, -1.6f)), yaw);
            yield return Kept(3.0);
            float BoxGap() => box.Root.position.y - FdH(box.Root.position.x, box.Root.position.z);
            float boxGap = BoxGap();
            float boxY = box.Root.position.y;
            bool bench = craft && craft.BenchBuilt;
            Log($"   the bench is set {(bench ? "by the call the hammer makes" : "NOT: '" + why + "'")}");
            float benchGap = bench ? craft.BenchAt.y - FdH(craft.BenchAt.x, craft.BenchAt.z) : 0f;
            float FireGap() => mine.Where(p => !p.AllAsh).Select(p => p.Mid.y - FdH(p.Mid.x, p.Mid.z)).DefaultIfEmpty(0f).Average();
            float Kw() => Wood.W.Groups.Where(x => (Flat3(x.At) - Flat3(hearth)).magnitude < 1f).Sum(x => x.Kw);
            float kw0 = Kw();
            float gap0 = FireGap();
            float fireLand = FdH(hearth.x, hearth.z);
            float benchLand = FdH(benchAt.x, benchAt.z);
            if (!g.FirstOk(Ground(at), yaw, out why))
            {
                Log($"   the fire and the bench beside a new block: NOT ASKED: no first block goes there ('{why}')");
                yield break;
            }
            g.FoundSet(0, null, Vector2Int.zero, Ground(at), yaw);
            var s = g.Slabs[g.Slabs.Count - 1];
            yield return Frames(3);
            Log($"   the land moved {(FdH(hearth.x, hearth.z) - fireLand) * 100f:+0;-0} cm under the fire and {(FdH(benchAt.x, benchAt.z) - benchLand) * 100f:+0;-0} cm under the bench");
            float gap1 = FireGap();
            float kw1 = Kw();
            float boxGap1 = BoxGap();
            yield return Kept(4.0);
            Say(Mathf.Abs(boxGap1 - boxGap) < 0.03f && Mathf.Abs(BoxGap() - boxGap) < 0.03f, $"BOX the land moved it {(box.Root.position.y - boxY) * 100f:+0;-0} cm; it stands {boxGap * 100f:0} cm over the snow before, {boxGap1 * 100f:0} just after, {BoxGap() * 100f:0} later");
            Say(kw0 > 0.1f && kw1 > 0.5f * kw0 && Kw() > 0.1f, $"FIRE it burns on: {kw0:0.0} kW before the block, {kw1:0.0} just after, {Kw():0.0} four seconds later");
            Say(Mathf.Abs(gap1 - gap0) < 0.05f && Mathf.Abs(FireGap() - gap0) < 0.08f, $"FIRE its sticks lie {gap0 * 100f:0} cm over the snow before, {gap1 * 100f:0} just after, {FireGap() * 100f:0} later");
            if (bench)
            {
                float now = craft.BenchAt.y - FdH(craft.BenchAt.x, craft.BenchAt.z);
                Say(Mathf.Abs(now - benchGap) < 0.03f && Mathf.Abs(craft.BenchSolid.bounds.min.y - craft.BenchAt.y) < 0.03f, $"BENCH it stands {benchGap * 100f:0} cm over the snow before and {now * 100f:0} after, its solid part with it");
                var over = WoodFireRig.FloorOver;
                float told = over != null ? over(craft.BenchAt.x, craft.BenchAt.z) : float.NaN;
                Say(Mathf.Abs(craft.BenchSolid.bounds.max.y - told) < 0.03f, $"BENCH its top is {craft.BenchSolid.bounds.max.y - s.Level0:+0.00;-0.00} m against the floor; the wood's own list of floors says {told - s.Level0:+0.00;-0.00}");
                var k = new Vector2Int(0, 1);
                bool may = g.BlockOk(s, k, out _, out why);
                Say(!may, $"BENCH no block goes under it: '{why}'");
                // the save and the load: once over the same land, not twice
                float y0 = craft.BenchAt.y;
                Log("   " + O.SaveDebug(gpSave));
                yield return Kept(2.0);
                Log("   " + O.LoadDebug(gpSave));
                yield return Kept(5.0);
                Say(craft.BenchBuilt && Mathf.Abs(craft.BenchAt.y - y0) < 0.02f, $"BENCH after a load it stands at the same height ({(craft.BenchAt.y - y0) * 100f:0} cm off, standing {craft.BenchBuilt})");
            }
            FlStillFrom("q_fire_and_bench", s.At, s.At + turn * new Vector3(5f, 2.5f, -1f));
        }

        // ---------------- a thing frozen in ice ----------------

        static IEnumerator GpIce(GridBuild g)
        {
            var me = O.Valley.Player.transform.position;
            CrashWatchThaw.Look ice = null;
            for (float r = 0f; r < 700f && ice == null; r += 90f)
                for (int a = 0; a < (r < 1f ? 1 : 6) && ice == null; a++)
                {
                    O.Move.Place(Ground(me + Quaternion.Euler(0f, a * 60f, 0f) * Vector3.forward * r), 0f);
                    yield return Kept(1.5);
                    ice = CrashWatchThaw.Shown.Where(l => l.Root).OrderBy(l => (Flat3(l.Root.position) - Flat3(O.Valley.Player.transform.position)).sqrMagnitude).FirstOrDefault();
                }
            if (ice == null)
            {
                Log($"   ICE: NOT ASKED: nothing frozen in ice within 700 m (thaw on: {CrashWatchThaw.On})");
                yield break;
            }
            var at = ice.Root.position;
            float reach = 0.5f * Mathf.Max(ice.Site.Kind.Size.x, ice.Site.Kind.Size.z);
            O.Move.Place(Ground(at + Vector3.right * (reach + 7f)), 0f);
            yield return Kept(2.5);
            at = ice.Root.position;
            bool under = g.FirstOk(Ground(at), 0f, out string why);
            Say(!under, $"ICE {ice.Site.Kind.Id}: no block goes under it: '{why}'");
            bool laid = false;
            for (int a = 0; a < 8 && !laid; a++)
            {
                var q = Ground(at + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * (reach + 0.9f));
                if (!g.FirstOk(q, 0f, out why))
                    continue;
                float gap0 = ice.Root.position.y - FdH(at.x, at.z);
                float land0 = FdH(at.x, at.z);
                g.FoundSet(0, null, Vector2Int.zero, q, 0f);
                laid = true;
                yield return Kept(1.0);
                float gap1 = ice.Root.position.y - FdH(at.x, at.z);
                Say(Mathf.Abs(gap1 - gap0) < 0.02f, $"ICE the land moved {(FdH(at.x, at.z) - land0) * 100f:+0.0;-0.0} cm under it and it went along ({gap0 * 100f:0} cm over the snow before, {gap1 * 100f:0} after)");
            }
            if (!laid)
                Log($"   ICE beside it: NOT ASKED: '{why}'");
        }

        // ---------------- the lone cube, from his eyes ----------------

        static IEnumerator GpLone(GridBuild g)
        {
            // the same floor as in the first check: the slope of 20 degrees nearest to where that one began
            var at = GpFind(20f, 20f);
            yield return GpFloor(g, at, GpDownhill(at), "the slope of 20 degrees", "r_20deg", false);
            var s = gpLast;
            if (s == null)
                yield break;
            // the block that stands a whole metre off its neighbours
            var c = s.Cells.Values.Where(x => x.Block).OrderByDescending(x => s.Cells.Values.Count(o => o.Block && Mathf.Abs(o.K.x - x.K.x) + Mathf.Abs(o.K.y - x.K.y) == 1 && o.BlockLv != x.BlockLv)).ThenByDescending(x => Mathf.Abs(x.BlockLv)).First();
            var mid = g.CellWorld(s, c.K);
            mid.y = g.BaseY(s, c.K, c.BlockLv);
            Log($"   LONE the square {c.K} stands on level {c.BlockLv}; the levels: {string.Join(", ", s.Cells.Values.Where(x => x.Block).GroupBy(x => x.BlockLv).Select(x => $"{x.Key} m: {x.Count()}"))}");
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            int n = 0;
            foreach (var o in new[] { new Vector3(3.5f, 0f, -3.5f), new Vector3(-3.5f, 0f, -3.5f), new Vector3(4.5f, 0f, 2f), new Vector3(0f, 0f, 5f) })
            {
                var eye = Ground(mid + turn * o) + Vector3.up * 1.65f;
                FlStillFrom($"r_20deg_eye_{++n}", mid - Vector3.up * 0.6f, eye);
            }
        }
    }
}
