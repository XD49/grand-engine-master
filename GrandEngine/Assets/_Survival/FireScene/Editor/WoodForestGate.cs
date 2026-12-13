using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FOREST step 6, gate leg 13: the stand is built in code as placeholder poles (a dark pole and a flat crown disc coloured by state:
    // grey cold, yellow drying, orange burning, dark red smouldering, black burnt). No tree art, no tree view. Wind and snowfall are set
    // directly on the stand (no new weather). Fixed seeds. Stand legs step the stand on its own clock (0.5 s ticks) and shoot top-down at
    // 0, 5, 15, 30 min; the coupled legs run the real wood fire in Play: a campfire 1 m from a tree at 15 m/s, and the 20-piece pile 3 m
    // upwind of a small stand at 10 m/s near the player (embers on the ground light real thin wood; burning crowns drop real branches)
    public static partial class WoodFireGate
    {
        static bool forestOnly;
        static readonly Color[] LookCol = { new Color(0.55f, 0.58f, 0.55f), new Color(0.95f, 0.85f, 0.2f), new Color(1f, 0.45f, 0.05f), new Color(0.45f, 0.05f, 0.03f), new Color(0.05f, 0.05f, 0.05f) };

        sealed class Poles
        {
            public readonly List<Renderer> Discs = new List<Renderer>(); public readonly List<GameObject> All = new List<GameObject>(); public Material[] Mats;
            public void Show(ForestStand f) { for (int i = 0; i < Discs.Count; i++) Discs[i].sharedMaterial = Mats[(int)f.Trees[i].Look]; }
            public void Clear() { foreach (var g in All) Object.DestroyImmediate(g); foreach (var m in Mats) Object.DestroyImmediate(m); }
        }
        static Poles MakePoles(ForestStand f)
        {
            var dg = O.Snow.Field.Data;
            var sh = Shader.Find("Universal Render Pipeline/Unlit"); var ps = new Poles { Mats = new Material[LookCol.Length] };
            for (int k = 0; k < LookCol.Length; k++) { ps.Mats[k] = new Material(sh); ps.Mats[k].SetColor("_BaseColor", LookCol[k]); }
            var poleMat = ps.Mats[(int)TreeLook.Burnt];
            foreach (var t in f.Trees)
            {
                float y = dg.SurfaceHeight(t.At.x, t.At.z);
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder); pole.name = "gate tree pole"; Object.DestroyImmediate(pole.GetComponent<Collider>());
                pole.GetComponent<Renderer>().sharedMaterial = poleMat; pole.transform.localScale = new Vector3(t.Dia, t.Height * 0.5f, t.Dia); pole.transform.position = new Vector3(t.At.x, y + t.Height * 0.5f, t.At.z);
                var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder); disc.name = "gate tree crown"; Object.DestroyImmediate(disc.GetComponent<Collider>());
                disc.transform.localScale = new Vector3(2f * f.Set.crownRM, 0.05f, 2f * f.Set.crownRM); disc.transform.position = new Vector3(t.At.x, y + t.Height, t.At.z);
                ps.All.Add(pole); ps.All.Add(disc); ps.Discs.Add(disc.GetComponent<Renderer>());
            }
            ps.Show(f); return ps;
        }
        static string Counts(ForestStand f) => $"cold {f.Count(TreeLook.Cold)}, drying {f.Count(TreeLook.Drying)}, burning {f.Count(TreeLook.Burning)}, smouldering {f.Count(TreeLook.Smoulder)}, burnt {f.Count(TreeLook.Burnt)}; caught {f.CaughtCount}";

        // the camera straight down over the stand, readout, HUD, body and falling snow off, fog off (shots only)
        static IEnumerator TopDown(WoodFireRig r, Vector3 mid, float height, string name, string note)
        {
            var fc = O.Valley.Camera; var cam = fc.Cam.transform; fc.enabled = false; bool dbg = r.DebugShown; r.DebugShown = false; string was = r.Note; r.Note = "";
            var off = new List<Behaviour>(); foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.enabled) { c.enabled = false; off.Add(c); }
            var hid = new List<Renderer>(); foreach (var x in Body.GetComponentsInChildren<Renderer>()) if (x.enabled) { x.enabled = false; hid.Add(x); }
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (ps.gameObject.name == "Falling snow") { var pr = ps.GetComponent<ParticleSystemRenderer>(); if (pr && pr.enabled) { pr.enabled = false; hid.Add(pr); } }
            bool fog = RenderSettings.fog; RenderSettings.fog = false; float far = fc.Cam.farClipPlane; fc.Cam.farClipPlane = Mathf.Max(far, height + 50f);
            cam.position = mid + Vector3.up * height; cam.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward); yield return Ticks(3);
            Log($"still {name}: {note}"); still = name; float ts = Time.timeScale; Time.timeScale = 0f; while (still != null) yield return Ticks(1); Time.timeScale = ts; // GATE-DET: no game time passes while the still is written
            RenderSettings.fog = fog; fc.Cam.farClipPlane = far;
            foreach (var x in hid) x.enabled = true; foreach (var c in off) c.enabled = true; fc.enabled = true; r.DebugShown = dbg; r.Note = was; yield return Ticks(2);
        }

        static IEnumerator ForestLeg(WoodFireRig r)
        {
            var east = Vector2.right; float y0 = Body.position.y; var origin = new Vector3(Body.position.x - 33f, y0, Body.position.z - 18f); // the stand round the player, on the valley floor
            Log("forest: P = kW x (1 + wind / 5); threshold 200; 4 m grid, 0.5 s tick; wind toward +x (east) in every leg");
            // 13a: the threshold ladder (the model alone, no pictures): the 90 kW pile 3 m upwind of one dry dead tree
            foreach (float w in new[] { 0f, 5f, 10f, 15f })
            {
                var f = new ForestStand(r.W.Set, null, 11); int i = f.Add(Vector3.zero, 0.4f, 7f); f.Ground.Add((new Vector3(-3f, 0f, 0f), 90f, w));
                for (int k = 0; k < 2400; k++) f.Tick(0.5f, east, w, 0f);
                Log($"ladder {w:0} m/s: pile P {90f * (1f + w / 5f):0}, tree {(f.Trees[i].CaughtAt >= 0f ? $"caught at {f.Trees[i].CaughtAt / 60f:0.0} min" : "never caught in 20 min")}, {f.Embers} embers");
            }
            // 13b..e: the 100-tree stand with a 6 m and a 12 m firebreak, lit along its upwind edge, at 0, 5, 15, 30 min
            foreach (var (tag, w, water, snow) in new[] { ("13b_dry10", 10f, 0.1f, 0f), ("13c_dry5", 5f, 0.1f, 0f), ("13d_snowed6", 6f, 0.1f, 1f), ("13e_snowed10", 10f, 0.1f, 1f), ("13f_wet40", 10f, 0.4f, 0f) })
            {
                var f = new ForestStand(r.W.Set, null, 3); float x = 0f; int[] rows = { 4, 3, 3 }; float[] gaps = { 6f, 12f };
                for (int b = 0; b < 3; b++) { for (int row = 0; row < rows[b]; row++, x += 4f) for (int c = 0; c < 10; c++) f.Add(origin + new Vector3(x, 0f, c * 4f), 0.4f, 7f, water, snow); if (b < 2) x += gaps[b] - 4f; }
                for (int c = 0; c < 10; c++) f.Light(c);
                var poles = MakePoles(f); var mid = origin + new Vector3(x * 0.5f, 0f, 18f); float clock = 0f;
                foreach (float m in new[] { 0f, 5f, 15f, 30f })
                {
                    while (clock < m * 60f - 1e-3f) { f.Tick(0.5f, east, w, 0f); clock += 0.5f; }
                    poles.Show(f); mid.y = O.Snow.Field.Data.SurfaceHeight(mid.x, mid.z); yield return TopDown(r, mid, 48f, $"{tag}_{m:00}min", $"{tag} wind {w:0} m/s, water {water:P0}, crown snow {snow:0}: {Counts(f)}, {f.Embers} embers");
                }
                Log($"{tag}: blocks {ForestBlocks(f)}; worst tick {f.WorstTickMs:0.000} ms");
                poles.Clear();
            }
            // 13g: cost: 100 trees all burning; and 1,000 trees with a 100-tree front
            {
                var a = new ForestStand(r.W.Set, null, 5); for (int j = 0; j < 10; j++) for (int i = 0; i < 10; i++) a.Add(new Vector3(i * 4f, 0f, j * 4f), 0.4f, 7f);
                for (int i = 0; i < 100; i++) a.Light(i); for (int k = 0; k < 10; k++) a.Tick(0.5f, east, 10f, 0f);
                double sa = 0; for (int k = 0; k < 200; k++) { a.Tick(0.5f, east, 10f, 0f); sa += a.TickMs; }
                var b = new ForestStand(r.W.Set, null, 5); for (int j = 0; j < 25; j++) for (int i = 0; i < 40; i++) b.Add(new Vector3(i * 4f, 0f, j * 4f), 0.4f, 7f);
                for (int j = 0; j < 25; j++) for (int i = 0; i < 4; i++) b.Light(j * 40 + i); for (int k = 0; k < 10; k++) b.Tick(0.5f, east, 10f, 0f);
                double sb = 0; int nb = 0; for (int k = 0; k < 200; k++) { b.Tick(0.5f, east, 10f, 0f); sb += b.TickMs; nb += b.BurningNow; }
                Log($"cost: 100 of 100 burning {sa / 200:0.000} ms a tick (worst {a.WorstTickMs:0.000}); 1,000 trees, {nb / 200} burning on average, {sb / 200:0.000} ms a tick (worst {b.WorstTickMs:0.000})");
            }
            // 13h: coupled, in Play: a campfire 1 m upwind of a tree at 15 m/s, 10 min
            {
                r.Setup(); yield return Ticks(10); Wind(15f); yield return Ticks(3);
                var at = Body.position + Body.forward * 4f; at.y = O.Snow.Field.Data.SurfaceHeight(at.x, at.z); BuildFire(r, at, "campfire");
                var f = new ForestStand(r.W.Set, null, 9); var toward = O.Snow.WindToward; int tree = f.Add(at + new Vector3(toward.x, 0f, toward.y) * 1f, 0.4f, 7f);
                yield return Coupled(r, f, at, 600f, "13h_campfire15", toward);
                Log($"campfire 1 m upwind at {r.WindMs:0} m/s: tree {(f.Trees[tree].CaughtAt >= 0f ? "CAUGHT" : "never caught")}, highest fire P seen {coupledMaxP:0}, heat on the crown {f.Trees[tree].Heat:0.00}, {f.Embers} embers");
            }
            // 13i: coupled: the 20-piece pile 3 m upwind of a 5 x 5 stand at 10 m/s, near the player, 10 min
            {
                r.Setup(); yield return Ticks(10); Wind(10f); yield return Ticks(3);
                var at = Body.position + Body.forward * 4f; at.y = O.Snow.Field.Data.SurfaceHeight(at.x, at.z); BuildFire(r, at, "pile");
                var toward = O.Snow.WindToward; var tw = new Vector3(toward.x, 0f, toward.y); var sd = new Vector3(-toward.y, 0f, toward.x);
                var f = new ForestStand(r.W.Set, null, 13); for (int a = 0; a < 5; a++) for (int c = 0; c < 5; c++) f.Add(at + tw * (3f + 4f * a) + sd * (c - 2) * 4f, 0.4f, 7f);
                yield return Coupled(r, f, at + tw * 10f, 600f, "13i_pile10", toward);
                Log($"pile 3 m upwind of 25 trees at {r.WindMs:0} m/s: {Counts(f)}; embers {f.Embers}, {f.EmberHits} lit crowns, {f.GroundHits} lit wood on the ground; {drops} burning branches dropped near the player; highest fire P {coupledMaxP:0}");
            }
            Wind(0f); r.Setup(); yield return Ticks(5);
        }
        static float coupledMaxP; static int drops;
        // the stand beside the real wood fire: its groups are the stand's ground fires each tick; embers on the ground spark real thin wood;
        // burning crowns near the player drop real burning branches. Stills top-down at 0, 5, 10 min (and the stand's look)
        static IEnumerator Coupled(WoodFireRig r, ForestStand f, Vector3 mid, float capS, string tag, Vector2 toward)
        {
            coupledMaxP = 0f; drops = 0; var poles = MakePoles(f);
            f.EmberOnGround = p => { p.y = O.Snow.Field.Data.SurfaceHeight(p.x, p.z) + 0.05f; return r.W.Spark(p, f.Set.emberGroundM, f.Set.emberGroundCm, f.Set.emberMaxWet * 0.5f, f.Set.emberMaxSnow); };
            f.DropBurning = i =>
            {
                var t = f.Trees[i]; var a = t.At + new Vector3(0.6f, 0f, 0.3f); a.y = O.Snow.Field.Data.SurfaceHeight(a.x, a.z);
                var p = r.W.Make("branch", 0.05f, a, a + Vector3.forward); r.W.Pieces.Add(p); r.PlaceAt(p, a, Quaternion.Euler(0f, 37f * drops, 0f) * Vector3.forward);
                for (int k = 0; k < p.S.Length; k++) { var s = p.S[k]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[k] = s; } drops++;
            };
            f.ShelterAt = xz => 0f; float t0s = r.SceneS, last = r.SceneS; int shot = 0; float[] marks = { 0f, 300f, 600f };
            Time.captureDeltaTime = 0.2f;
            while (true)
            {
                float el = r.SceneS - t0s;
                if (shot < marks.Length && el >= marks[shot]) { poles.Show(f); yield return TopDown(r, mid, 30f, $"{tag}_{marks[shot] / 60f:00}min", $"{tag}: {Counts(f)}; wood fires {Fires(r)}"); shot++; }
                if (el >= capS) break;
                f.Ground.Clear(); foreach (var g in r.W.Groups) { if (g.Held || g.Kw <= 0f) continue; f.Ground.Add((g.At, g.Kw, g.WindMs)); coupledMaxP = Mathf.Max(coupledMaxP, g.P); }
                f.Player = Body.position; f.Step(r.SceneS - last, toward, r.WindMs, r.FallCmH); last = r.SceneS;
                poles.Show(f); yield return Ticks(1);
            }
            Time.captureDeltaTime = 1f / 30f; poles.Clear();
        }
        static string ForestBlocks(ForestStand f)
        {
            // blocks by x: rows 0-3 A, then B, then C (the order the stand was built in: 40, 30, 30)
            int a = 0, b = 0, c = 0; for (int i = 0; i < f.Trees.Count; i++) { if (f.Trees[i].CaughtAt < 0f) continue; if (i < 40) a++; else if (i < 70) b++; else c++; }
            return $"A {a}/40, past the 6 m break B {b}/30, past the 12 m break C {c}/30";
        }
    }
}
