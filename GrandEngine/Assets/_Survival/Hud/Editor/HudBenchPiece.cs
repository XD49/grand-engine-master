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
    // PLAY-FIX-1 (5): the work bench as a piece of the hammer, played in the seeded world. Run with the director's rows
    // (-mySwitches): play.one_window, craft.slice and grid.frame on. FORCED: noon and clear, the hammer, the sticks, the metal and the powder
    // laid in the pack, he is set down by the check, the creatures that hunt him stopped. The piece is picked through the menu's
    // own pick (MenuPick), the aim is the camera's, the set is the builder's left mouse gate, a make is the window's own StartMake.
    public static partial class HudGate
    {
        public static void BenchPiece()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1800;
            Begin("bench_piece.txt", RunBenchPiece());
        }
        static IEnumerator AimAhead(GridBuild g, Vector3 from, System.Action<Vector3> spotOut)
        {   // he is set down at `from`, then turned until the place 3 m ahead takes the piece (eight ways)
            for (int k = 0; k < 8; k++)
            {
                float yaw = k * 45f; O.Move.Place(Ground(from), yaw); var cam = O.Valley.Camera; if (cam) cam.ResetView(yaw); yield return Kept(1);
                var spot = Ground(from + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 3f);
                yield return GateInput.LookAt(cam, spot, 1f, 240); yield return Frames(5);
                spotOut(spot); if (g.AimOk || !g.AimWhy.Contains("steep") && !g.AimWhy.Contains("in the way")) yield break;
            }
        }

        static IEnumerator RunBenchPiece()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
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
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bag.Inv;
            Say(OneWindow.On && CraftSlice.I && GridBuild.FrameOn, $"his rows are read: play.one_window {OneWindow.On}, craft.slice {(bool)CraftSlice.I}, grid.frame {GridBuild.FrameOn}");
            if (!OneWindow.On || !CraftSlice.I || !GridBuild.FrameOn) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var cs = CraftSlice.I; var g = Object.FindAnyObjectByType<GridBuild>(); var hull = O.Valley.Player.transform.position;
            Say(g, "the builder is in this world"); if (!g) yield break;
            // PLAY-FIX-4 (the director 12-31): a new world gives no stick in the pack and lays no neat stack; what else it gives is listed
            for (float w0 = Time.realtimeSinceStartup; g.StockedStones == 0 && Time.realtimeSinceStartup - w0 < 60f;) yield return null; yield return Seconds(3f);
            { var had = new Dictionary<string, int>(); foreach (var sl in v.Slots) if (!sl.Empty) { had.TryGetValue(sl.Id, out int n0); had[sl.Id] = n0 + sl.Count; } var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>();
              Say(Count(v, "stick") == 0 && Count(v, "kindling") == 0 && g.StockedSticks == 0 && g.LooseSticksLaid == 0, $"no stick in his pack at the start and none laid by the builder ({g.StockedSticks} given, {g.LooseSticksLaid} laid)");
              Log($"   --   LIST in his pack at the start: {string.Join(", ", had.Select(k => k.Value + " " + k.Key))}; {(gun ? $"{gun.Mags} magazines, {gun.Shells} shells" : "no gun")}; the builder laid {g.LooseStonesLaid} stones");
              var c0 = O.Valley.Player.transform.position; Log("   --   LIST of wood within 20 m of him: " + string.Join(", ", Wood.W.Pieces.Where(p => !p.Held && (p.Mid - c0).magnitude < 20f).GroupBy(p => p.Kind).Select(k => k.Count() + " " + k.Key))); }
            yield return Kept(3);
            bool win = O.Valley is IWindowSave ws && ws.Windowed; Say(win, "the ground is the game's moving window (the seeded world): the save is the game's own");
            string dir = Path.Combine(Application.temporaryCachePath, "bench_piece_gate"); Directory.CreateDirectory(dir);
            string before = Path.Combine(dir, "before.sav"); string said = O.SaveDebug(before);
            Say(said.StartsWith("saved"), $"a save before any bench: \"{said}\"");

            // ===== the hammer's menu has it =====
            // PLAY-FIX-4: the price is 4 sticks (its row in pieces.csv), no metal; what lies near him counts as for the hammer's own pieces
            const string St = "stick"; int cost = CraftSlice.BenchCosts; Say(cost == 4 && CraftSlice.BenchPays == St, $"the price of its row: {cost} {CraftSlice.BenchPays}s");
            while (Count(v, CraftSlice.Metal) > 0) bag.TakeOne(CraftSlice.Metal); while (Count(v, St) > 0) bag.TakeOne(St);
            if (g.Hammers == 0) Lay(v, GridBuild.HammerId, 1, 0);
            int slot = -1; for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == GridBuild.HammerId) slot = i;
            Say(slot >= 0, $"a hammer lies on the bar (place {slot + 1})"); if (slot < 0) yield break;
            if (v.Selected != slot) bag.Select(slot); yield return Kept(1);
            var camp = g.MenuExtras("camp"); IBuildExtra piece = camp.Find(x => x.Id == GridBuild.BenchId);
            Say(g.HammerInHand && piece != null, $"hammer in the hand: the menu's camp column lists \"{piece?.Name}\" with \"{piece?.Cost}\"");
            if (piece == null) yield break;
            Say(piece.Name == "Work bench" && piece.Cost.StartsWith($"4 sticks, you have {g.NearCount(St)} ") && piece.Cost.Contains("it cannot be moved later") && g.BenchIsPiece, $"its words with no stick in the pack ({g.NearCount(St)} lie near): \"{piece.Cost}\"; the old BY HAND row is hidden ({g.BenchIsPiece})");
            Say(!cs.BenchBuilt && !cs.CanBuildBench, "no bench stands at the hull, and none can be built by hand there");

            // ===== well away from the hull: too few sticks, then 4 =====
            var from = hull + new Vector3(60f, 0f, 0f); Vector3 spot = default;
            O.Move.Place(Ground(from), 0f); yield return Kept(2);
            g.OpenMenu(); bool picked = g.MenuPick(piece); yield return Frames(3);
            Say(picked && g.HeldExtra == piece && !g.MenuOpen, $"picked in the menu it is the piece in the hammer ('{g.LastLine}')");
            { int off = 0; var c = O.Valley.Player.transform.position; for (int i = Wood.W.Pieces.Count - 1; i >= 0; i--) { var p = Wood.W.Pieces[i]; if (p.Held || p.Carried || p.Fixed || LoopInventory.IdOf(p) != St || (p.Mid - c).magnitude > 25f) continue; Wood.W.Pieces.RemoveAt(i); off++; } Log($"   --   FORCED: {off} loose stick(s) within 25 m of the place taken out of the world, so that the count is known"); }
            yield return Kept(1); yield return AimAhead(g, from, s => spot = s);
            Say(!g.AimOk && g.AimWhy == "4 sticks, you have 0" && g.ExtraGhost, $"aimed at the ground with no stick: the ghost shows and says \"{g.AimWhy}\"");
            GridBuild.GateLeft = true; yield return Frames(4);
            Say(cs.BenchSets == 0 && !cs.BenchBuilt, $"the left mouse then sets nothing ('{g.LastLine}')");
            Lay(v, CraftSlice.Metal, 6, v.BarSlots); yield return Frames(4);
            Say(!g.AimOk && g.AimWhy == "4 sticks, you have 0", $"6 wreck metal and no stick do not pay: \"{g.AimWhy}\"");
            Lay(v, St, 3, v.BarSlots); yield return Frames(4);
            Say(!g.AimOk && g.AimWhy == "4 sticks, you have 3", $"with 3 in the pack: \"{g.AimWhy}\"");
            {   // the fourth lies on the ground beside him
                var me = O.Valley.Player.transform.position; var a = Ground(me + new Vector3(-1.5f, 0f, -1.5f)) + Vector3.up * 0.06f;
                var p = Wood.W.MakeOf(St, 3f, 0.9f, 0f, a - Vector3.right * 0.45f, a + Vector3.right * 0.45f); Wood.W.Pieces.Add(p); Wood.PlaceAt(p, a, Vector3.right); yield return Kept(1);
            }
            if (!g.AimOk) yield return AimAhead(g, from, s => spot = s);
            Say(g.AimOk, $"3 in the pack and {g.NearCount(St)} lying near: the place takes it (\"{g.AimWhy}\")");
            var foot = g.ExtraFoot; float yawSet = g.ExtraYaw;
            GridBuild.GateLeft = true; yield return Kept(2);
            float far = Vector3.Distance(new Vector3(cs.BenchAt.x, 0f, cs.BenchAt.z), new Vector3(hull.x, 0f, hull.z));
            Say(cs.BenchBuilt && cs.BenchSets == 1 && Count(v, St) == 0 && g.NearCount(St) == 0 && Count(v, CraftSlice.Metal) == 6 && (cs.BenchAt - foot).magnitude < 0.01f && Mathf.Abs(Mathf.DeltaAngle(cs.BenchYaw, yawSet)) < 0.01f && far > 40f,
                $"the left mouse sets it where he aimed: {far:0} m from where he woke, {(cs.BenchAt - foot).magnitude:0.00} m from the ghost, sticks left {Count(v, St)} in the pack and {g.NearCount(St)} near, metal left {Count(v, CraftSlice.Metal)} of 6 ('{g.LastLine}'; \"{cs.LastSaid}\")");
            if (!cs.BenchBuilt) yield break;
            var at = cs.BenchAt; float yawAt = cs.BenchYaw;
            Lay(v, St, 4, v.BarSlots); yield return AimAhead(g, from + new Vector3(0f, 0f, 8f), s => spot = s);
            Say(!g.AimOk && g.AimWhy.StartsWith("one work bench"), $"a second one with 4 more sticks: \"{g.AimWhy}\"");
            while (Count(v, CraftSlice.Metal) > 0) bag.TakeOne(CraftSlice.Metal); while (Count(v, St) > 0) bag.TakeOne(St);

            // ===== the window opens the bench's recipes there =====
            bag.Select(slot); yield return Kept(0.5);
            O.Move.Place(Ground(at + new Vector3(2f, 0f, 0f)), 270f); yield return Kept(2);
            Lay(v, CraftSlice.Powder, 2, v.BarSlots); Lay(v, CraftSlice.Metal, 2, v.BarSlots);
            int mags0 = Count(v, CrashWatchPatrol.MagId);
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(Win && Win.Open && Win.StationLit(1), "2 m from it the window's BENCH mark is lit");
            if (Win && Win.Open)
            {
                bool started = Win.StartMake(Win.Book.RecipeOf("ammo")); yield return Frames(2); // as a click on its tile does (no window is drawn without a graphics card: the tile cannot be clicked here)
                Say(started && Win.Queue.Jobs.Count == 1, $"rifle ammo starts at it: in the queue ({Win.Queue.Jobs.Count}; said \"{Win.Said}\")");
                yield return Kept(8);
                Say(Win.Queue.Jobs.Count == 0 && Count(v, CrashWatchPatrol.MagId) > mags0, $"made at it: magazines {mags0} to {Count(v, CrashWatchPatrol.MagId)}");
                yield return Shut(bag);
            }
            O.Move.Place(Ground(hull + new Vector3(3f, 0f, 0f)), 0f); yield return Kept(2);
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(Win && Win.Open && !Win.StationLit(1), "back at the hull, 60 m from it: the BENCH mark is dark (nothing stands at the reserved spot)");
            yield return Shut(bag);

            // ===== he goes far: its land page leaves the window, and comes back =====
            {
                bool away = false; float went = 0f;
                foreach (float d in new[] { 800f, 1600f, 3000f })
                {
                    O.Move.Place(Ground(at + new Vector3(0f, 0f, d)), 0f); went = d; double until = NowS + 40; while (NowS < until && !cs.BenchAway) { Keep(); var p = O.Valley.Player.transform.position; if (O.Valley.Ground.Contains(p.x, p.z)) { float y = O.Valley.Ground.SurfaceHeight(p.x, p.z); if (!float.IsNaN(y) && p.y < y - 1f) O.Move.Place(Ground(p), 0f); } yield return null; }
                    if (cs.BenchAway) { away = true; break; }
                }
                if (!away) Log($"   --   NOT PLAYED: its land page did not leave the window within {went:0} m (bench built {cs.BenchBuilt})");
                else
                {
                    Log($"   --   {went:0} m off its land page left the window: the bench is out of the scene, kept with the page");
                    Say(!cs.BenchBuilt && !cs.OkAt(Ground(O.Valley.Player.transform.position + Vector3.forward * 3f), 0f, out string whyAway) && whyAway.StartsWith("one work bench"), "while it is away no second one can be set");
                    int back0 = cs.BenchLoads; O.Move.Place(Ground(at + new Vector3(2f, 0f, 0f)), 270f);
                    yield return Until(() => cs.BenchBuilt, 90); yield return Kept(2);
                    Say(cs.BenchBuilt && (cs.BenchAt - at).magnitude < 0.01f && Mathf.Abs(Mathf.DeltaAngle(cs.BenchYaw, yawAt)) < 0.01f && cs.BenchLoads == back0 + 1, $"back at its place: the bench stands again where it stood ({(cs.BenchAt - at).magnitude:0.000} m off)");
                }
                O.Move.Place(Ground(hull + new Vector3(3f, 0f, 0f)), 0f); yield return Kept(3);
            }

            // ===== save, load =====
            string with = Path.Combine(dir, "with.sav"); said = O.SaveDebug(with);
            Say(said.StartsWith("saved"), $"saved with the bench standing: \"{said}\"");
            int loads0 = cs.BenchLoads; said = O.LoadDebug(with); yield return Kept(5);
            cs = CraftSlice.I;
            Say(said.StartsWith("loaded") && cs && cs.BenchBuilt && (cs.BenchAt - at).magnitude < 0.01f && Mathf.Abs(Mathf.DeltaAngle(cs.BenchYaw, yawAt)) < 0.01f,
                $"loaded (\"{said}\"): the bench stands in the same place ({(cs ? (cs.BenchAt - at).magnitude : -1f):0.000} m off, set anew by the load {(cs ? cs.BenchLoads - loads0 : 0)} time(s))");
            if (cs && cs.BenchBuilt)
            {
                bag = Object.FindAnyObjectByType<LoopInventory>(); v = bag.Inv;
                O.Move.Place(Ground(at + new Vector3(2f, 0f, 0f)), 270f); yield return Kept(2);
                if (Count(v, CraftSlice.Powder) < 2) Lay(v, CraftSlice.Powder, 2, v.BarSlots); if (Count(v, CraftSlice.Metal) < 2) Lay(v, CraftSlice.Metal, 2, v.BarSlots);
                mags0 = Count(v, CrashWatchPatrol.MagId);
                yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                Say(Win && Win.Open && Win.StationLit(1), "after the load the window's BENCH mark is lit at it");
                if (Win && Win.Open) { Win.StartMake(Win.Book.RecipeOf("ammo")); yield return Kept(8); Say(Count(v, CrashWatchPatrol.MagId) > mags0, $"and ammo is made at it: magazines {mags0} to {Count(v, CrashWatchPatrol.MagId)}"); yield return Shut(bag); }
            }
            said = O.LoadDebug(before); yield return Kept(5); cs = CraftSlice.I;
            Say(said.StartsWith("loaded") && cs && !cs.BenchBuilt && !cs.BenchAway, $"the save from before the bench, loaded: no bench stands (\"{said}\")");
        }
    }
}
