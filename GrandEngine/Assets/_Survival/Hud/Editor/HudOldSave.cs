using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // OLD-SAVE-1 (the Lead 1 Jan: "an old save that breaks would be the worst thing he could meet tomorrow"): a save written by the
    // TRUNK (67923c3d4) with the rows he played (play-set-joint15.csv), loaded by the candidate with his new rows. THREE runs, each a new start:
    //   1. OldSaveWrite, on the trunk: he carries things, a fire burns, a bench stands, a box holds things, a dead soldier is searched, wood
    //      lies; the lines of all that are written, then the game's own save (the debug save F5 writes, to the check's own file).
    //   2. OldSaveTrunkRead, on the trunk: a new start loads that file by the game's own load (F9): what the OLD game itself gives back.
    //   3. OldSaveRead (HudOldSaveRead.cs), on the candidate: a new start, the question answered "continue" with C, then the claims.
    // THIS FILE IS RUN ON BOTH CODES (copied, not committed, into the trunk's folder for runs 1 and 2): it uses only calls that are the
    // same in 67923c3d4 and 276ea3144. The files go to one folder both projects see: the system's temp folder, ge_old_save_gate.
    // FORCED: noon and clear, the creatures that hunt him stopped, the things given by the check (not found or made), the fire lit by the
    // wood's own Light call with a match, the bench set by the piece's own SetAt, the box by the boxes' own Build, the soldier searched by
    // the dead's own SearchBody. Nothing here is a claim about the candidate; runs 1 and 2 only write what the trunk did.
    public static partial class HudGate
    {
        public static void OldSaveWrite() => OldSaveBegin("old_save_write.txt", OldSaveRunWrite());
        public static void OldSaveTrunkRead() => OldSaveBegin("old_save_trunk_read.txt", OldSaveRunTrunkRead());
        static void OldSaveBegin(string file, IEnumerator run)
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            // the candidate's start question reads this file, never a real last save of this PC (the trunk has no question and ignores it)
            System.Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(OldDir, "none.sav"));
            GateRun.Begin();
            mostS = 1500;
            Begin(file, run);
        }
        static string OldDir => Path.Combine(Path.GetTempPath(), "ge_old_save_gate");
        static string OldSav => Path.Combine(OldDir, "old.sav");
        const float OldNearM = 25f, OldUnderM = 0.15f;

        // the save point: where he stands when the save is written (x z), and the fire's place; written by run 1
        static Vector3 oldAt, oldFire;
        static bool OldPoints()
        {
            string f = Path.Combine(OldDir, "points.txt"); if (!File.Exists(f)) return false;
            var ci = System.Globalization.CultureInfo.InvariantCulture; var s = File.ReadAllText(f).Trim().Split(' ');
            oldAt = new Vector3(float.Parse(s[0], ci), 0f, float.Parse(s[1], ci)); oldFire = new Vector3(float.Parse(s[2], ci), 0f, float.Parse(s[3], ci)); return true;
        }

        // ---- the lines, the same code on both: what a load must bring back ----
        static List<string> OldLines(LoopInventory bag)
        {
            var l = new List<string>(); var ci = System.Globalization.CultureInfo.InvariantCulture;
            var cs = CraftSlice.I; l.Add(cs && cs.BenchBuilt ? string.Format(ci, "bench: at {0:0.00}, {1:0.00}, turned {2:0}", cs.BenchAt.x, cs.BenchAt.z, cs.BenchYaw) : "bench: none");
            if (StorageBoxes.I) foreach (var b in StorageBoxes.I.All)
            {
                var inside = new SortedDictionary<string, int>(); foreach (var s in b.Inside.Slots) if (!s.Empty) { inside.TryGetValue(s.Id, out int n); inside[s.Id] = n + s.Count; }
                l.Add(string.Format(ci, "box: at {0:0.00}, {1:0.00}: {2}", b.At.x, b.At.z, string.Join(", ", inside.Select(k => k.Value + " " + k.Key))));
            }
            if (LoopHearth.I) foreach (var h in LoopHearth.I.All) l.Add(string.Format(ci, "hearth: at {0:0.00}, {1:0.00}, radius {2:0.00}, {3} stones", h.At.x, h.At.z, h.R, h.Stones.Count));
            var fd = GE.Survival.Camp.FrozenDead.I; if (fd) foreach (var b in fd.Bodies) if (b.Searched) l.Add(string.Format(ci, "soldier searched: at {0:0.0}, {1:0.0}", b.At.x, b.At.z));
            if (bag) { var had = new SortedDictionary<string, int>(); foreach (var s in bag.Inv.Slots) if (!s.Empty) { had.TryGetValue(s.Id, out int n); had[s.Id] = n + s.Count; } foreach (var k in had) l.Add($"carried: {k.Value} {k.Key}"); }
            return l;
        }
        // the wood lying within 25 m of the save point, one line each: kind, middle (x y z), burning, under the ground
        struct OldWood { public string Kind; public Vector3 Mid; public bool Burning, Under; }
        static List<OldWood> OldWoodNear()
        {
            var l = new List<OldWood>();
            foreach (var p in Wood.W.Pieces)
            {
                if (p.Held || p.Carried) continue; var m = p.Mid; if (new Vector2(m.x - oldAt.x, m.z - oldAt.z).magnitude > OldNearM) continue;
                float top = O.Valley.Ground.SurfaceHeight(m.x, m.z);
                l.Add(new OldWood { Kind = p.Kind, Mid = m, Burning = p.AnyBurning, Under = m.y < top - OldUnderM });
            }
            return l;
        }
        static void OldWoodWrite(string file, List<OldWood> w)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            File.WriteAllLines(Path.Combine(OldDir, file), w.Select(x => string.Format(ci, "{0} {1:0.000} {2:0.000} {3:0.000} {4} {5}", x.Kind, x.Mid.x, x.Mid.y, x.Mid.z, x.Burning ? 1 : 0, x.Under ? 1 : 0)));
        }
        static List<OldWood> OldWoodRead(string file)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture; var l = new List<OldWood>(); string f = Path.Combine(OldDir, file); if (!File.Exists(f)) return l;
            foreach (var line in File.ReadAllLines(f)) { var s = line.Split(' '); if (s.Length < 6) continue; l.Add(new OldWood { Kind = s[0], Mid = new Vector3(float.Parse(s[1], ci), float.Parse(s[2], ci), float.Parse(s[3], ci)), Burning = s[4] == "1", Under = s[5] == "1" }); }
            return l;
        }
        // a piece of `want` is found in `got` when one of the same kind lies within 5 cm across and 10 cm up (each found piece is used once)
        static int OldWoodMissing(List<OldWood> want, List<OldWood> got, List<string> said, float skipNearFireM)
        {
            var used = new bool[got.Count]; int missing = 0;
            foreach (var w in want)
            {
                if (skipNearFireM > 0f && new Vector2(w.Mid.x - oldFire.x, w.Mid.z - oldFire.z).magnitude < skipNearFireM) continue; // a fire's wood burns on: it is counted apart
                int hit = -1; for (int i = 0; i < got.Count && hit < 0; i++) if (!used[i] && got[i].Kind == w.Kind && new Vector2(got[i].Mid.x - w.Mid.x, got[i].Mid.z - w.Mid.z).magnitude <= 0.05f && Mathf.Abs(got[i].Mid.y - w.Mid.y) <= 0.10f) hit = i;
                if (hit >= 0) used[hit] = true; else { missing++; if (said.Count < 8) said.Add($"{w.Kind} at {w.Mid.x:0.00}, {w.Mid.y:0.00}, {w.Mid.z:0.00}"); }
            }
            return missing;
        }
        static int OldBurning(List<OldWood> w) => w.Count(x => x.Burning && new Vector2(x.Mid.x - oldFire.x, x.Mid.z - oldFire.z).magnitude < 3f);

        // both codes: a new start up to the moment he can play, the hunters stopped
        static IEnumerator OldSaveUp()
        {
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
        }

        // ===== run 1, on the trunk: the save he could have =====
        static IEnumerator OldSaveRunWrite()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return OldSaveUp();
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv;
            var cs = CraftSlice.I;
            Say(cs && StorageBoxes.I && GE.Survival.Camp.FrozenDead.I && GE.Survival.Camp.FrozenDead.I.Bodies.Count > 0, $"his old rows are read: craft.slice {(bool)cs}, gear.storage_box {(bool)StorageBoxes.I}, frozen dead {(GE.Survival.Camp.FrozenDead.I ? GE.Survival.Camp.FrozenDead.I.Bodies.Count : 0)}, the hearth {(bool)LoopHearth.I}");
            if (!cs || !StorageBoxes.I) yield break;
            bool win = O.Valley is IWindowSave ws && ws.Windowed; Say(win, "the ground is the seeded world: the save is the game's own"); if (!win) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear);
            Directory.CreateDirectory(OldDir); foreach (var f in Directory.GetFiles(OldDir)) File.Delete(f); // the check's own folder: last night's files out
            var hull = O.Valley.Player.transform.position;
            oldAt = Ground(hull + new Vector3(45f, 0f, 20f)); O.Move.Place(oldAt, 270f); yield return Kept(3);
            oldAt = O.Valley.Player.transform.position;
            (float cm, float len) KindSize(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return (k.cm, k.len); return (2f, 0.7f); }

            // ---- a bench, set by the piece's own call, paid with 4 sticks of its own ----
            var st = KindSize("stick");
            for (int i = 0; i < 4; i++) { var p = Wood.W.MakeOf("stick", st.cm, st.len, 0.3f, Vector3.zero, Vector3.right * st.len); v.Add(LoopInventory.IdOf(p), p); }
            // the bench's own OkAt picks the spot: 8 ways round him at 2.5 m, the first it takes (one spot alone met a slope on the trunk, 1 Jan)
            var piece = (IBuildExtraAt)cs; var benchAt = Vector3.zero; bool okAt = false; string whyAt = "";
            for (int k = 0; k < 8 && !okAt; k++) { float a = (180f + k * 45f) * Mathf.Deg2Rad; benchAt = Ground(oldAt + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 2.5f); okAt = piece.OkAt(benchAt, 90f, out whyAt); }
            if (okAt) piece.SetAt(benchAt, 90f, out whyAt); yield return Kept(2);
            Say(cs.BenchBuilt, $"a bench is set 2.5 m from him ('{whyAt}')");
            // ---- things carried ----
            void Give(string id, int n) { for (int i = 0; i < n; i++) v.Add(id, id); }
            Give("cobble", 6); Give("scrap", 3); Give("metal", 4); Give(LoopInventory.Match, 3);
            for (int i = 0; i < 2; i++) { var p = Wood.W.MakeOf("stick", st.cm, st.len, 0.3f, Vector3.zero, Vector3.right * st.len); v.Add(LoopInventory.IdOf(p), p); }
            int carried = 0; foreach (var s in v.Slots) if (!s.Empty) carried += s.Count;
            Say(carried >= 18, $"he carries {carried} things (stones, scrap, metal, matches, sticks)");
            // ---- a storage box with things in it ----
            var box = StorageBoxes.I.Build(Ground(oldAt + new Vector3(0f, 0f, 2.2f)), 40f);
            for (int i = 0; i < 5; i++) box.Inside.Add("cobble", "cobble"); box.Inside.Add("scrap", "scrap"); box.Inside.Add("metal", "metal");
            int inBox = 0; foreach (var s in box.Inside.Slots) if (!s.Empty) inBox += s.Count;
            Say(inBox == 7, $"a storage box 2.2 m from him holds {inBox} things (5 stones, a scrap, a metal)");
            // ---- a hearth, if his rows have it ----
            if (LoopHearth.I) { var h = LoopHearth.I.Set(Ground(oldAt + new Vector3(-3f, 0f, 3f)), 0.8f); Say(h != null, $"a stone hearth of {(h != null ? h.Stones.Count : 0)} stones 4 m from him"); }
            // ---- a dead soldier searched: the nearest one, by the dead's own call ----
            var fd = GE.Survival.Camp.FrozenDead.I; GE.Survival.Camp.FrozenDead.Body near = null;
            foreach (var b in fd.Bodies) if (!b.Searched && (near == null || (b.At - oldAt).sqrMagnitude < (near.At - oldAt).sqrMagnitude)) near = b;
            if (near != null) for (int k = 0; k < 4 && !near.Searched; k++) { fd.SearchBody(near); yield return Kept(1); } // what did not fit stays on him: searched again
            Say(near != null && near.Searched, $"the nearest dead soldier ({(near != null ? (near.At - oldAt).magnitude : 0f):0} m away) is searched");
            // ---- wood lying: 3 sticks, 2 branches, a log, 5 to 8 m from him ----
            var lay = new (string kind, Vector3 at)[] { ("stick", new Vector3(5f, 0f, 0f)), ("stick", new Vector3(5.5f, 0f, 1.5f)), ("stick", new Vector3(6f, 0f, -1.5f)), ("branch", new Vector3(7f, 0f, 2f)), ("branch", new Vector3(7f, 0f, -2f)), ("log", new Vector3(8f, 0f, 0f)) };
            foreach (var (kind, at) in lay) { var p = Wood.W.Make(kind, 0.2f, Vector3.zero, Vector3.right); Wood.W.Pieces.Add(p); Wood.PlaceAt(p, Ground(oldAt + at) + Vector3.up * 0.06f, Vector3.right); }
            // ---- a fire: 4 twigs, 3 sticks and a log, dry, 4 m from him, lit with a match by the wood's own call ----
            oldFire = Ground(oldAt + new Vector3(3f, 0f, -3f)); WoodPiece first = null;
            for (int i = 0; i < 8; i++)
            {
                string kind = i < 4 ? "twig" : i < 7 ? "stick" : "log"; float a = i * 45f * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var p = Wood.W.Make(kind, 0f, Vector3.zero, Vector3.right); Wood.W.Pieces.Add(p); Wood.PlaceAt(p, oldFire + Vector3.up * (0.05f + 0.04f * (i / 4)), dir); if (first == null) first = p;
            }
            // a tinder piece the match takes by the fire's own MatchTooThick (on the trunk even kindling is too thick for a match with fat sticks on, 1 Jan)
            float tcm = KindSize("twig").cm; var tinder = Wood.W.MakeOf("twig", tcm, 0.3f, 0f, Vector3.zero, Vector3.right * 0.3f);
            for (int g = 0; g < 8 && Wood.W.MatchTooThick(tinder); g++) { tcm *= 0.6f; tinder = Wood.W.MakeOf("twig", tcm, 0.3f, 0f, Vector3.zero, Vector3.right * 0.3f); }
            Wood.W.Pieces.Add(tinder); Wood.PlaceAt(tinder, oldFire + Vector3.up * 0.03f, Vector3.forward); first = tinder;
            yield return Kept(3);
            var lit = Wood.W.Light(first, oldFire, true); yield return Kept(20);
            var wood = OldWoodNear(); int burning = OldBurning(wood), under = wood.Count(x => x.Under);
            Say(burning > 0, $"the fire burns: {burning} pieces burning within 3 m of it (the match said {lit})");
            Say(under == 0, $"no wood lies under the ground within {OldNearM:0} m before the save ({under})");
            File.WriteAllText(Path.Combine(OldDir, "points.txt"), string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.000} {1:0.000} {2:0.000} {3:0.000}", oldAt.x, oldAt.z, oldFire.x, oldFire.z));
            var lines = OldLines(bag); File.WriteAllLines(Path.Combine(OldDir, "written.txt"), lines); OldWoodWrite("written_wood.txt", wood);
            string said = O.SaveDebug(OldSav);
            Say(said.StartsWith("saved") && File.Exists(OldSav), $"saved by the game's own debug save: \"{said}\"");
            foreach (var s in lines) Log("   --   " + s);
            Log($"   --   wood within {OldNearM:0} m: {wood.Count} pieces ({string.Join(", ", wood.GroupBy(x => x.Kind).Select(g => g.Count() + " " + g.Key))}), {burning} burning");
        }

        // ===== run 2, on the trunk: what the old game itself gives back from that file =====
        static IEnumerator OldSaveRunTrunkRead()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return OldSaveUp();
            Say(File.Exists(OldSav) && OldPoints(), $"the save of run 1 is there ({(File.Exists(OldSav) ? new FileInfo(OldSav).Length / 1024 : 0)} KB)"); if (!File.Exists(OldSav) || !OldPoints()) yield break;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); int err0 = errors.Count;
            string said = O.LoadDebug(OldSav); yield return Kept(3);
            yield return Until(() => CraftSlice.I && CraftSlice.I.BenchBuilt, 60); yield return Kept(2);
            Say(said.StartsWith("loaded"), $"loaded by the game's own load (F9): \"{said}\"");
            Say(errors.Count == err0, $"no error or exception from the load ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
            var lines = OldLines(bag); File.WriteAllLines(Path.Combine(OldDir, "trunk_read.txt"), lines);
            var wood = OldWoodNear(); OldWoodWrite("trunk_read_wood.txt", wood);
            var written = new List<string>(File.ReadAllLines(Path.Combine(OldDir, "written.txt")));
            foreach (var s in written) Log($"   --   {(lines.Contains(s) ? "the old game keeps " : "the old game does NOT keep ")} \"{s}\"");
            // the Lead 1 Jan: no box at all after the old load is said plainly as "the box is gone", never "the box is empty"
            if (written.Any(s => s.StartsWith("box:")) && !lines.Any(s => s.StartsWith("box:"))) Log("   --   THE BOX IS GONE: after the old game's own load no storage box stands at all (not an empty box: none)");
            Log($"   --   wood within {OldNearM:0} m after its load: {wood.Count} pieces, {OldBurning(wood)} burning at the fire, {wood.Count(x => x.Under)} under the ground");
        }
    }
}
