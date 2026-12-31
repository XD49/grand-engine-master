using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // FINDS-REST-1 (the director 1 Jan, of the hand stones: "currently what we have is under the hull. So it is not correct. If it is on top of the hull floor then i wouldnt mind").
    // Read-out: every find of crash_finds as it lies in the running game. What is over it, what is under it, by the wreck's own solid faces and by the faces it is drawn with, read here anew and not by the rule that laid it.
    public static partial class HudGate
    {
        public static void FindsRest()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-restSeed"); // any seed: the land asset's own number, held in memory only, never saved
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true); System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1500; Begin("finds_rest.txt", RunFindsRest());
        }
        static string HandName(GE.Survival.Items.ItemThing t) { if (t.Member < 300000 || t.Member >= 300100) return "land "; var b = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); return b && b.Loose.Contains(t) ? "START " : "FIRE "; } // two hands give the same numbers: the builder's start stones and the fire's cobbles
        static Vector3 SizeOf(GE.Survival.Items.ItemThing t) { var tb = Object.FindAnyObjectByType<GE.Survival.Items.ItemsRig>().Table; return tb.rows[t.Row].Size; }
        /// <summary>every face of the wreck in the column, solid and drawn, top down, down to this height</summary>
        static List<(float y, string name, bool solid)> FacesAt(CrashWatchRig r, float x, float z, float low)
        {
            var o = new List<(float, string, bool)>(); float from = Mathf.Max(r.ModelTop(x, z, 1e9f, true), r.GroundY(x, z) + 3f) + 0.5f;
            for (int k = 0; k < 60 && from > low; k++) { if (!Physics.Raycast(new Vector3(x, from, z), Vector3.down, out var h, from - low, ~0, QueryTriggerInteraction.Ignore)) break; if (h.collider.transform.IsChildOf(r.CrashRoot)) o.Add((h.point.y, h.collider.name, true)); from = h.point.y - 0.01f; }
            float below = 1e9f; for (int k = 0; k < 60; k++) { float y = r.ModelTop(x, z, below, true); if (y < low) break; o.Add((y, "drawn", false)); below = y - 0.01f; }
            return o.OrderByDescending(a => a.Item1).ToList();
        }
        static bool RestBad(CrashWatchRig r, CrashFinds.Thing f, out string says)
        {
            const float Over = 1f, Touch = 0.03f; var at = f.At; float ground = r.GroundY(at.x, at.z); var faces = FacesAt(r, at.x, at.z, at.y - 1.5f);
            var up = faces.Where(a => a.y > at.y + Touch).ToList(); var dn = faces.Where(a => a.solid && a.y <= at.y + Touch).ToList();
            bool under = up.Any(a => a.y < at.y + Over), roof = up.Count > 0; bool onHull = dn.Count > 0 && at.y - dn[0].y < 0.6f; float rest = Mathf.Max(ground <= at.y + Touch ? ground : -1e9f, dn.Count > 0 ? dn[0].y : -1e9f), gap = at.y - rest;
            int ring = 0; for (int k = 0; k < 8; k++) { float x = at.x + Mathf.Sin(k * Mathf.PI / 4f) * 0.15f, z = at.z + Mathf.Cos(k * Mathf.PI / 4f) * 0.15f; if (FacesAt(r, x, z, at.y).Any(a => a.y > at.y + 0.1f && a.y < at.y + Over)) ring++; }
            int shut = 0; foreach (var d in new[] { Vector3.up, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) foreach (var h in Physics.RaycastAll(at + Vector3.up * 0.15f, d, 0.6f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.transform.IsChildOf(r.CrashRoot)) { shut++; break; }
            bool bare = roof && !onHull, buried = ground > at.y + Touch, bad = under || ring > 0 || bare || buried || shut >= 4 || gap > 0.1f;
            says = $"{(bad ? "BAD " : "good")} {f.Row} at ({at.x:0.0}, {at.y:0.00}, {at.z:0.0}), {f.FromM:0.0} m off: {(under ? $"UNDER {string.Join(", ", up.Where(a => a.y < at.y + Over).OrderBy(a => a.y).Take(4).Select(a => $"{a.name} {(a.y - at.y) * 100f:+0} cm"))}; " : "")}{(ring > 0 ? $"covered at {ring} of 8 points round it; " : "")}{(bare ? $"on bare ground UNDER the wreck, {up[up.Count - 1].name} {(up[up.Count - 1].y - at.y) * 100f:+0} cm over it; " : "")}{(buried ? $"IN THE GROUND by {(ground - at.y) * 100f:0} cm; " : "")}{(shut >= 4 ? "INSIDE a body; " : "")}" +
                $"rests on {(onHull && dn[0].y >= ground ? dn[0].name : onHull ? "the snow over " + dn[0].name : "the ground")}, gap {gap * 100f:0} cm; the ground lies {(ground - at.y) * 100f:+0;-0;0} cm from it; {(roof ? "a roof over it" : "open sky")}";
            return bad;
        }
        static IEnumerator RunFindsRest()
        {
            yield return Play(true); if (errors.Count > 0) errors.Clear();
            yield return Until(() => { O = Object.FindAnyObjectByType<OneRig>(); Wood = Object.FindAnyObjectByType<WoodFireRig>(); Cold = Object.FindAnyObjectByType<ColdBody>(); H = Object.FindAnyObjectByType<GameHud>(); return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid; }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = Application.isBatchMode; keepWell = true; foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            var r = CrashWatchRig.I; var home = O.Valley.Player.transform.position; bool atBlack = CrashFinds.Done("sight"); yield return Until(() => CrashFinds.Done("nose") && CrashFinds.Done("sight"), 90); yield return Kept(5);
            Log($"   ==   seed {r.T.Seed}; finds by rule {CrashFinds.Active(r)}; what lies in sight was laid {(atBlack ? "behind the black" : "AFTER the black went")}, the worst part took {CrashFinds.WorstMs:0} ms; the hull open {(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-restOpen") >= 0 ? "ON" : "off")}; short: {(CrashFinds.Short.Count == 0 ? "none" : string.Join(" | ", CrashFinds.Short))}");
            // the faces the laying read, against the faces that are there now
            var top = typeof(CrashWatchRig).GetField("topFor", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var stale = CrashFinds.All.Select(x => r.ModelTop(x.At.x, x.At.z, 1e9f, true)).ToList(); top.SetValue(r, null); int moved = 0; for (int i = 0; i < CrashFinds.All.Count; i++) if (Mathf.Abs(r.ModelTop(CrashFinds.All[i].At.x, CrashFinds.All[i].At.z, 1e9f, true) - stale[i]) > 0.02f) moved++;
            Log($"   ==   at {moved} of {stale.Count} finds the drawn wreck stands otherwise now than the laying read it");
            foreach (var near in new[] { "mid", "tail" })
            {
                var h = CrashFinds.Hull(near); if (h == null) { Log($"   --   no {near} on this seed"); continue; } if (CrashFinds.Done(near)) continue;
                var at = new Vector3(h.Centre.x, 0f, h.Centre.y); at += (new Vector3(home.x, 0f, home.z) - at).normalized * (h.Rad + 8f); at.y = r.GroundY(at.x, at.z); O.Move.Place(at + Vector3.up * 0.2f, 0f); yield return Until(() => CrashFinds.Done(near), 60); yield return Kept(4);
            }
            Physics.SyncTransforms(); top.SetValue(r, null); int bad = 0, unseen = 0, rocks = 0, rockBad = 0; var by = new Dictionary<string, int[]>();
            foreach (var x in CrashFinds.All)
            {
                bool b = RestBad(r, x, out string says); if (x.What == "rock") { rocks++; if (b) rockBad++; bool seen = CrashFinds.SeenAwake(x.At), way = r.WayOnFoot(r.HullBodyAt, x.At) != null; if (!seen || !way) unseen++; says += $"; {(seen ? "seen" : "NOT SEEN")} from where he wakes, {(way ? "a way" : "NO WAY")} on foot{(x.Lit ? ", by a fire" : "")}"; }
                if (b) bad++; if (!by.TryGetValue(x.Row, out var c)) by[x.Row] = c = new int[2]; c[0]++; if (b) c[1]++; Log("   ==   " + says);
            }
            Log($"   ==   TOTAL seed {r.T.Seed}: {bad} of {CrashFinds.All.Count} finds lie under or inside something; by row: {string.Join(", ", by.Select(x => $"{x.Key} {x.Value[1]} of {x.Value[0]}"))}");
            var rows = TableReader.Get("crash_finds"); int want = rows.Rows.Sum(w => w.Whole("count")); Say(CrashFinds.All.Count == want, $"{CrashFinds.All.Count} of {want} finds laid"); Say(bad == 0, $"{bad} finds under a hull floor, in the ground, inside a body or in the air"); Say(rocks == 0 || rockBad == 0, $"{rockBad} of {rocks} hand stones among them"); Say(unseen == 0, $"{unseen} hand stones he cannot see from where he wakes or cannot walk to");
            // every loose thing round him, whoever laid it: the land's own stones and reeds, what the start lays beside him, the wood
            O.Move.Place(home + Vector3.up * 0.1f, 0f); yield return Kept(8); Physics.SyncTransforms(); var mine = new HashSet<GE.Survival.Items.ItemThing>(CrashFinds.All.Where(x => x.Item).Select(x => x.Item)); var all = new Dictionary<string, int[]>(); int told = 0;
            void One(string kind, Vector3 at) { float d = new Vector2(at.x - home.x, at.z - home.z).magnitude; if (d > 40f) return; bool b = RestBad(r, new CrashFinds.Thing { Row = kind, At = at, FromM = d }, out string says); if (!all.TryGetValue(kind, out var c)) all[kind] = c = new int[2]; c[0]++; if (!b || !(says.Contains("UNDER") || says.Contains("INSIDE") || says.Contains("covered"))) return; c[1]++; if (told++ < 60) Log("   ==   ROUND HIM " + says); }
            foreach (var t in Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None)) if (!mine.Contains(t)) One(HandName(t) + t.Id, t.transform.position);
            foreach (var t in Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.Member >= 300000 && t.Member < 300100) Log($"   ==   {HandName(t)}stone, number {t.Member}, {(t.gameObject.activeInHierarchy ? "there" : "hidden")}, at {t.transform.position}, {new Vector2(t.transform.position.x - home.x, t.transform.position.z - home.z).magnitude:0.0} m from where he wakes");
            var campR = Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>(); int campN = 0, campBad = 0; if (campR) foreach (var t in campR.Stones) if (t) { var a = t.transform.position; float d = new Vector2(a.x - home.x, a.z - home.z).magnitude; campN++; if (RestBad(r, new CrashFinds.Thing { Row = "camp " + t.Id, At = a, FromM = d }, out string says)) campBad++; Log("   ==   CAMP STONE " + says); }
            Log($"   ==   TOTAL CAMP STONES, seed {r.T.Seed}: {campBad} of {campN} do not rest as they should"); Say(campBad == 0, $"{campBad} of {campN} camp stones and reeds under the snow, under a floor or in the air");
            foreach (var p in Wood.W.Pieces) if (!p.Held && !p.Carried) One("wood " + p.Kind, p.Mid);
            Log($"   ==   TOTAL ROUND HIM, seed {r.T.Seed}, within 40 m, under the wreck or in it: {string.Join(", ", all.OrderByDescending(x => x.Value[1]).Select(x => $"{x.Key} {x.Value[1]} of {x.Value[0]}"))}");
            int handN = all.Where(x => x.Key.StartsWith("START") || x.Key.StartsWith("FIRE")).Sum(x => x.Value[0]), handBad = all.Where(x => x.Key.StartsWith("START") || x.Key.StartsWith("FIRE")).Sum(x => x.Value[1]); Say(handBad == 0, $"{handBad} of {handN} stones the start lays beside him lie under a floor or inside a body");
            // the pictures: from where he wakes to the stones, then from close by
            string to = (System.Environment.GetEnvironmentVariable("GE_WINDOW_OUT") ?? Out) + "/"; Directory.CreateDirectory(to); var st = CrashFinds.All.Where(x => x.What == "rock").OrderBy(x => x.FromM).ToList(); foreach (var t in Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None)) if (t.Member >= 300000 && t.Member < 300100) st.Insert(0, new CrashFinds.Thing { Row = "START", At = t.transform.position });
            if (st.Count > 0)
            {
                O.Move.Place(home + Vector3.up * 0.1f, 0f); yield return Kept(6); int n = 0; foreach (var x in new[] { st[0], st[st.Count / 2], st[st.Count - 1] }) { yield return LookAt(x.At); yield return Shot(); File.WriteAllBytes(to + $"seed{r.T.Seed}_wake_{++n}.png", shot.EncodeToPNG()); }
                n = 0; foreach (var x in st.Take(4)) { var d = home - x.At; d.y = 0f; var p = x.At + d.normalized * 2f; p.y = Mathf.Max(r.GroundY(p.x, p.z), r.StandY(p.x, p.z)) + 0.1f; O.Move.Place(p, 0f); yield return Kept(2); yield return LookAt(x.At); yield return Shot(); File.WriteAllBytes(to + $"seed{r.T.Seed}_near_{++n}.png", shot.EncodeToPNG()); }
            }
            // the camp's stones: from close by, with what the game offers there
            if (campR) { int n = 0; foreach (var t in campR.Stones.Where(x => x && x.Id == "cobble").Take(2).Concat(campR.Stones.Where(x => x && x.Id != "cobble").Take(2)).ToList()) { var a = t.transform.position; var p = a + Vector3.forward * 1.2f; p.y = r.GroundY(p.x, p.z) + 0.1f; O.Move.Place(p, 0f); yield return Kept(4); if (!t) continue; yield return LookAt(new Vector3(a.x, r.GroundY(a.x, a.z), a.z)); yield return Shot(); File.WriteAllBytes(to + $"seed{r.T.Seed}_camp_{++n}_{t.Id}.png", shot.EncodeToPNG()); var cam = O.Valley.Camera.transform; Vector2 F(Vector3 v) => new Vector2(v.x, v.z); var got = t.GetComponentInParent<GE.Survival.Items.ItemsRig>()?.Pickable(F(cam.forward).normalized, F(cam.position), F(O.Move.transform.position), out _); Log($"   ==   CAMP {t.Id} at {a.x:0.0000} {a.y:0.0000} {a.z:0.0000}, {(a.y - r.GroundY(a.x, a.z)) * 100f:0.0} cm over the snow; what F would take there: {(got ? got.Id + (got == t ? ", this one" : ", another one") : "nothing")}"); } }
            // the fire's cobbles laid once more by the game's own call, out on open ground: each must lie where the snow's height puts it, as before the mend
            var lay = typeof(FireRocks).GetMethod("LayAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var laidF = typeof(FireRocks).GetField("laid", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); int open = 0, off = 0;
            if (FireRocks.On && FireRocks.Lay != null && lay != null && laidF != null) for (int k = 0; k < 24 && open < 12; k++)
            {
                var q = home + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * (60f + 20f * (k / 8)); q.y = r.GroundY(q.x, q.z); if (O.Valley.Ground.WaterDepth(q.x, q.z) > 0f) continue; O.Move.Place(q + Vector3.up * 0.1f, 0f); yield return Kept(8); Physics.SyncTransforms();
                var list = (List<object>)laidF.GetValue(null); var keep = new List<object>(list); list.Clear(); System.Func<float, float, float> g = (x, z) => O.Valley.Ground.SurfaceHeight(x, z); lay.Invoke(null, new object[] { O.Valley.Player.transform, g });
                foreach (var o in list) if (o is GE.Survival.Items.ItemThing t && t) { var a = t.transform.position; float snow = g(a.x, a.z); bool floor = SolidTop.Find(new Vector3(a.x, snow, a.z), Mathf.Max(O.Move.transform.position.y, snow) + 1f, snow, out float _, t.transform, O.Move.transform); if (floor) { Log($"   ==   OPEN GROUND place {k}: something solid under this one, not counted, {a.x:0.0000} {a.z:0.0000}, {(a.y - snow) * 100f:0.00} cm over the snow"); continue; } open++; if (Mathf.Abs(a.y - snow - 0.35f * SizeOf(t).y) > 0.0005f) off++; Log($"   ==   OPEN GROUND place {k}: cobble at {a.x:0.0000} {a.y:0.0000} {a.z:0.0000}, {(a.y - snow) * 100f:0.00} cm over the snow"); }
                foreach (var o in list) FireRocks.Unlay?.Invoke(o); list.Clear(); list.AddRange(keep);
            }
            Say(!FireRocks.On || open > 0 && off == 0, $"{open} cobbles laid on open ground by the game's own call; {off} not at the snow's height, where they lay before the mend");
            keepWell = false; CursorGate.Driven = false; GateInput.End(); Log($"   --   errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}"); yield return Play(false);
        }
    }
}
