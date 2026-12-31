using System.Collections;
using System.IO;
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
    // C3 (Lead 31 Dec): the storage box as a piece of the hammer, played in the seeded world. Run with the director's rows (-mySwitches):
    // gear.storage_box and grid.frame on. FORCED: noon and clear, the hammer in the pack, plank weight laid beside him (no plank lies there),
    // he is set down by the check, the creatures that hunt him stopped. The piece is picked through the menu's own pick, the aim is the
    // camera's, the set is the builder's left mouse gate, the take-down its right mouse gate.
    public static partial class HudGate
    {
        public static void BoxPiece()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1800;
            Begin("box_piece.txt", RunBoxPiece());
        }
        static float BoxKg() { float kg = 0f; foreach (var c in BuildPay.CostOf(StorageBoxes.BoxId)) kg += c.Kg; return kg; }
        static int SlotOf(GE.Survival.Inventory.Inventory v, string id) { for (int i = 0; i < v.Slots.Length; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == id) return i; return -1; }
        static int BoxCount(StorageBox b, string id) { int n = 0; foreach (var s in b.Inside.Slots) if (!s.Empty && s.Id == id) n += s.Things.Count; return n; }

        // JOINT-16 (the Lead 1 Jan): the right mouse as he presses it: a real hold of grid.take_hold_s (a tap opens the menu), the mouse taken as locked
        static IEnumerator BpHold()
        {
            bool was = GridBuild.GateLocked; GridBuild.GateLocked = true;
            GateInput.Right(true); float to = Time.unscaledTime + HammerSettings.Live.takeHoldS + 0.15f; while (Time.unscaledTime < to) yield return null;
            GateInput.Right(false); yield return Frames(4); GridBuild.GateLocked = was;
        }
        // JOINT-16 (BoxPiece fb-a1: a forest tree stood between the camera and the box, so his crosshair was on the tree): he stands where he
        // sees the box, as a player steps round a tree; the check tries 12 sides at 2.2 m and takes the first whose crosshair meets the box
        static IEnumerator BpSee(StorageBox b)
        {
            var cam = O.Valley.Camera; var pl = O.Valley.Player.transform;
            for (int k = 0; k < 12; k++)
            {
                var dir = Quaternion.Euler(0f, 30f * k, 0f) * b.Root.forward;
                O.Move.Place(Ground(b.At + dir * 2.2f), 0f); yield return Kept(k == 0 ? 1 : 0.3);
                yield return GateInput.LookAt(cam, b.At + Vector3.up * 0.35f, 1f, 240); yield return Frames(3);
                Collider near = null; float best = 99f;
                foreach (var h in Physics.RaycastAll(cam.AimRay, 30f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl) && h.distance < best) { best = h.distance; near = h.collider; }
                if (near && near.transform.IsChildOf(b.Root)) { if (k > 0) Log($"   --   the box seen from side {k + 1} of 12 (something stood in the way from the sides before)"); yield break; }
            }
            Log("   --   from no side of 12 does his crosshair meet the box");
        }
        // what lies under the crosshair as the hammer reads it (the nearest collider on the aim ray, not his own)
        static void BpUnder(GridBuild g, string when)
        {
            var cam = O.Valley.Camera; var pl = O.Valley.Player.transform; if (!cam) return; var r = cam.AimRay; string near = "nothing"; float best = 99f;
            foreach (var h in Physics.RaycastAll(r, 30f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pl) && h.distance < best) { best = h.distance; near = $"{h.collider.name} (under {h.collider.transform.root.name}) at {h.distance:0.00} m"; }
            Log($"   --   {when}: the hammer in the hand {g.HammerInHand}, the menu open {g.MenuOpen}, holding {g.Holding}; under the crosshair: {near}");
        }

        static IEnumerator RunBoxPiece()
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
            var sb = StorageBoxes.I; var g = Object.FindAnyObjectByType<GridBuild>();
            Say(StorageBoxes.SwitchOn && sb && GridBuild.FrameOn && g, $"his rows are read: gear.storage_box {StorageBoxes.SwitchOn} (the boxes are in this world {(bool)sb}), grid.frame {GridBuild.FrameOn}");
            if (!sb || !g || !GridBuild.FrameOn) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var hull = O.Valley.Player.transform.position;
            yield return Kept(3);
            string dir = Path.Combine(Application.temporaryCachePath, "box_piece_gate"); Directory.CreateDirectory(dir);
            string before = Path.Combine(dir, "before.sav"); string said = O.SaveDebug(before);
            Say(said.StartsWith("saved"), $"a save before any box: \"{said}\"");
            int boxes0 = sb.All.Count;

            // ===== the hammer's menu has it =====
            if (g.Hammers == 0) Lay(v, GridBuild.HammerId, 1, 0);
            int slot = -1; for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == GridBuild.HammerId) slot = i;
            Say(slot >= 0, $"a hammer lies on the bar (place {slot + 1})"); if (slot < 0) yield break;
            if (v.Selected != slot) bag.Select(slot); yield return Kept(1);
            IBuildExtra piece = g.MenuExtras("camp").Find(x => x.Id == StorageBoxes.BoxId);
            Say(g.HammerInHand && piece != null && piece.Name == "Storage box", $"hammer in the hand: the menu's camp column lists \"{piece?.Name}\" with \"{piece?.Cost}\"");
            if (piece == null) yield break;

            // ===== well away from the hull: no plank, then plank weight beside him =====
            var from = hull + new Vector3(60f, 0f, 0f); Vector3 spot = default;
            O.Move.Place(Ground(from), 0f); yield return Kept(2);
            g.OpenMenu(); bool picked = g.MenuPick(piece); yield return Frames(3);
            Say(picked && g.HeldExtra == piece && !g.MenuOpen, $"picked in the menu it is the piece in the hammer ('{g.LastLine}')");
            yield return AimAhead(g, from, s => spot = s);
            float kg = BoxKg(); var me = O.Valley.Player.transform.position;
            bool poor = HaulStock.KgNear("plank", me, HammerSettings.Live.nearM) + 1e-3f < kg;
            if (poor)
            {
                Say(!g.AimOk && g.ExtraGhost, $"aimed at the ground with too little plank near: the ghost shows and says \"{g.AimWhy}\"");
                GridBuild.GateLeft = true; yield return Frames(4);
                Say(sb.BoxSets == 0 && sb.All.Count == boxes0, $"the left mouse then sets nothing ('{g.LastLine}')");
                HaulStock.Put("plank", kg, me + new Vector3(-1.2f, 0f, -0.8f)); yield return Frames(4);
            }
            else Log("   --   plank enough lay near him already: the refusal is not played");
            if (!g.AimOk) yield return AimAhead(g, from, s => spot = s);
            Say(g.AimOk, $"with the plank near the place takes it (\"{g.AimWhy}\")");
            var foot = g.ExtraFoot; float near0 = HaulStock.KgNear("plank", O.Valley.Player.transform.position, HammerSettings.Live.nearM);
            GridBuild.GateLeft = true; yield return Kept(2);
            StorageBox b = sb.All.Count > boxes0 ? sb.All[sb.All.Count - 1] : null;
            float near1 = HaulStock.KgNear("plank", O.Valley.Player.transform.position, HammerSettings.Live.nearM);
            Say(b != null && sb.BoxSets == 1 && (b.At - foot).magnitude < 0.05f && near0 - near1 > kg - 0.05f,
                $"the left mouse sets it where he aimed ({(b != null ? (b.At - foot).magnitude : -1f):0.00} m from the ghost); the plank near him paid it ('{g.LastLine}')");
            if (b == null) yield break;

            // ===== something in it: the take-down refuses =====
            Lay(v, CraftSlice.Metal, 2, v.BarSlots); int ms = SlotOf(v, CraftSlice.Metal);
            int moved = ms >= 0 ? sb.PutIn(b, ms) : 0;
            Say(BoxCount(b, CraftSlice.Metal) == 2, $"two wreck metal put in the box ({moved} moved)");
            var cam = O.Valley.Camera; yield return BpSee(b);
            int backs0 = sb.BoxBacks; BpUnder(g, "full"); yield return BpHold();
            Say(sb.All.Contains(b) && sb.BoxBacks == backs0 && g.LastExtraWhy.Contains("empty it first"), $"the hammer's right mouse on it while it holds things: it stays, and says \"{g.LastExtraWhy}\"");

            // ===== emptied: taken down, the plank comes back =====
            int got = sb.TakeOut(b); yield return Frames(2);
            Say(BoxCount(b, CraftSlice.Metal) == 0 && Count(v, CraftSlice.Metal) >= 2, $"F empties it into the pack ({got} taken)");
            var at = b.At; float back0 = HaulStock.KgNear("plank", at, 3f);
            yield return GateInput.LookAt(cam, at + Vector3.up * 0.35f, 1f, 240); yield return Frames(2);
            BpUnder(g, "emptied"); yield return BpHold();
            float back1 = HaulStock.KgNear("plank", at, 3f);
            Say(!sb.All.Contains(b) && sb.BoxBacks == backs0 + 1 && back1 - back0 > kg - 0.05f, $"emptied, the right mouse takes it down: gone, its plank laid beside where it stood ('{g.LastLine}')");

            // ===== set again with a thing in it: save, load =====
            O.Move.Place(Ground(from), 0f); yield return Kept(1);
            if (g.HeldExtra != piece) { g.OpenMenu(); g.MenuPick(piece); yield return Frames(3); }
            yield return AimAhead(g, from, s => spot = s); foot = g.ExtraFoot;
            GridBuild.GateLeft = true; yield return Kept(2);
            b = sb.All.Count > boxes0 ? sb.All[sb.All.Count - 1] : null;
            Say(b != null && sb.BoxSets == 2, "set again with the plank it gave back");
            if (b == null) yield break;
            ms = SlotOf(v, CraftSlice.Metal); if (ms >= 0) sb.PutIn(b, ms);
            int inBox = BoxCount(b, CraftSlice.Metal); var atS = b.At; float yawS = b.Root.eulerAngles.y;
            string with = Path.Combine(dir, "with.sav"); said = O.SaveDebug(with);
            Say(said.StartsWith("saved") && inBox > 0, $"saved with the box standing and {inBox} wreck metal in it: \"{said}\"");
            said = O.LoadDebug(with); yield return Kept(5); sb = StorageBoxes.I;
            StorageBox lb = null; if (sb) foreach (var x in sb.All) if ((x.At - atS).magnitude < 0.05f) lb = x;
            Say(said.StartsWith("loaded") && lb != null && Mathf.Abs(Mathf.DeltaAngle(lb.Root.eulerAngles.y, yawS)) < 0.5f && BoxCount(lb, CraftSlice.Metal) == inBox,
                $"loaded (\"{said}\"): the box stands where it stood, turned as it was, with {(lb != null ? BoxCount(lb, CraftSlice.Metal) : -1)} wreck metal in it");
            said = O.LoadDebug(before); yield return Kept(5); sb = StorageBoxes.I;
            Say(said.StartsWith("loaded") && sb && sb.All.Count == boxes0, $"the save from before any box, loaded: {(sb ? sb.All.Count : -1)} box(es), as then (\"{said}\")");
        }
    }
}
