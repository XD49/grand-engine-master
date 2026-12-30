using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop
{
    // TIER-0 point 8 (Lead 12-17, the director's standing rule): every player action answers with something seen or heard at that
    // moment. The sound side is hooks only (no clip is made or played here): one LoopSound.Play(name, where) per event, and the Sound
    // team's player (wired by Coder 4) listens on LoopSound.Played. The seen side lives with the action itself where it has one
    // (the trunk's shake, the top-line words); this component watches what no single call site owns:
    //   an axe strike that lands on a standing tree: the trunk shakes (shakeDeg, the night finding: 1.0) + axe_hit; on lying wood: axe_cut
    //   a tree starting to fall (tree_falls) and landing (tree_lands): a small camera kick when it lands within landKickM
    //   the camp fire down to embers / dead / catching again: a top-line word + fire_embers / fire_dies / fire_catches
    //   stamina at zero: "out of breath" + out_of_breath
    //   the hands and the inventory: pick_up / put_down / drag_start / drag_end (throw is the G key's own call)
    public static class LoopSound
    {
        public const string PunchHit = "punch_hit", AxeHit = "axe_hit", AxeCut = "axe_cut", TreeFalls = "tree_falls", TreeLands = "tree_lands",
            ToolBreaks = "tool_break", CraftAxe = "craft_axe", BenchSet = "bench_set", BenchPiece = "bench_piece", BenchBuilt = "bench_built", SledgeMade = "sledge_made",
            PickUp = "pick_up", PutDown = "put_down", DragStart = "drag_start", DragEnd = "drag_end", Throw = "throw",
            FireEmbers = "fire_embers", FireDies = "fire_dies", FireCatches = "fire_catches", OutOfBreath = "out_of_breath", Refused = "refused", MatchStrike = "match_strike",
            SplitStrike = "split_strike", LogSplit = "log_split", Shave = "shave", BuildSet = "build_set", BuildRemove = "build_remove"; // BUILD-PLAY-1
        public static readonly string[] All = { PunchHit, AxeHit, AxeCut, TreeFalls, TreeLands, ToolBreaks, CraftAxe, BenchSet, BenchPiece, BenchBuilt, SledgeMade,
            PickUp, PutDown, DragStart, DragEnd, Throw, FireEmbers, FireDies, FireCatches, OutOfBreath, Refused, MatchStrike, SplitStrike, LogSplit, Shave, BuildSet, BuildRemove };
        // the hook: (event name, where in the world). Null until the sound player subscribes
        public static event System.Action<string, Vector3> Played;
        public static readonly Dictionary<string, int> Counts = new Dictionary<string, int>(); // the gates read these
        public static int VoicedFrame = -1; // a hand change already voiced by its own call this frame (throw, a bench piece): no put_down too
        public static void Play(string id, Vector3 at)
        {
            Counts.TryGetValue(id, out int n); Counts[id] = n + 1;
            Played?.Invoke(id, at);
        }
        public static int Count(string id) => Counts.TryGetValue(id, out int n) ? n : 0;
    }

    public sealed class LoopFeedback : MonoBehaviour
    {
        LoopRig loop; LoopCraft craft; LoopInventory inv; WoodFireRig rig; NightScene ns; WoodAxe axe; OneRig one; MoveBody body;
        int fell0 = -1, cut0 = -1, split0 = -1; readonly HashSet<WoodAxe.Standing> falling = new HashSet<WoodAxe.Standing>(), gone = new HashSet<WoodAxe.Standing>();
        readonly Dictionary<WoodAxe.Standing, Vector3> landAt = new Dictionary<WoodAxe.Standing, Vector3>();
        int fireState = -1; bool breathless; int hands0 = -1, invTotal0 = -1, reach0 = -1, dipLit0 = -1, dipRef0 = -1; WoodPiece dragged0;
        float kickT = -1f, kickDeg, kickApplied;
        public int Kicks { get; private set; }
        public string FireWord { get; private set; } = "";

        void Update()
        {
            if (!loop) { loop = GetComponent<LoopRig>(); craft = GetComponent<LoopCraft>(); inv = GetComponent<LoopInventory>(); rig = GetComponent<WoodFireRig>(); ns = GetComponent<NightScene>(); axe = GetComponent<WoodAxe>(); one = FindAnyObjectByType<OneRig>(); }
            if (!loop || !loop.settings || !rig || !rig.Ready || !axe || one == null || one.Valley == null || !one.Valley.Player) return;
            if (!body) body = one.Valley.Player.GetComponent<MoveBody>();
            var s = loop.settings; var me = one.Valley.Player.transform.position;

            // the axe's landed strikes (its own counts): a standing tree shakes; lying wood is cut
            if (fell0 < 0) { fell0 = axe.SwingsFell; cut0 = axe.SwingsCut; split0 = axe.SwingsSplit; }
            if (axe.SwingsFell > fell0)
            {
                bool byAxe = craft && craft.AxeInHand; // the fist's last blow goes through the axe's fall: the fist already shook it
                if (byAxe)
                {
                    WoodAxe.Standing t = axe.GateTree ?? axe.OnTree; float bd = 3.5f;
                    if (t == null) foreach (var x in axe.Trees) { float d = Flat(x.At - me).magnitude - WoodAxe.TrunkR(x); /* SIZE-C: the drawn bark */ if (d < bd) { bd = d; t = x; } }
                    if (t != null) loop.Shake(t);
                    LoopSound.Play(LoopSound.AxeHit, t != null ? t.At + Vector3.up * 1f : me);
                }
                fell0 = axe.SwingsFell;
            }
            if (axe.SwingsCut > cut0 || axe.SwingsSplit > split0) { LoopSound.Play(LoopSound.AxeCut, rig.AimPoint); cut0 = axe.SwingsCut; split0 = axe.SwingsSplit; }

            // trees falling and landing (the fallen tree the camp lays at the start is not a fall the player made)
            foreach (var t in axe.Trees)
                if (t.Falling && !falling.Contains(t) && !loop.Fallen.Contains(t))
                { falling.Add(t); landAt[t] = t.At + t.FallDir * t.H * 0.6f; LoopSound.Play(LoopSound.TreeFalls, t.At + Vector3.up * t.H * 0.5f); }
            gone.Clear(); foreach (var t in falling) if (!axe.Trees.Contains(t)) gone.Add(t);
            foreach (var t in gone)
            {
                falling.Remove(t); var at = landAt[t]; landAt.Remove(t); LoopSound.Play(LoopSound.TreeLands, at);
                float d = Flat(at - me).magnitude; if (d < s.landKickM) { kickT = 0f; kickDeg = s.landKickDeg * (1f - d / s.landKickM) * Mathf.Clamp01(t.ButtCm / 15f + 0.4f); Kicks++; }
            }

            // the camp fire: 2 flame, 1 embers, 0 dead
            // CAMP-ANYWHERE-1: "the fire" is the live fire nearest him (any fire he lit anywhere), else the start camp; when that changes to
            // another fire the words start over (no word for the switch itself)
            // CAMP-ANYWHERE-1 follow-up (b): every fire that newly takes (a pit turning live anywhere: a match on a lay, a dropped torch)
            // is heard at its place, whichever fire is nearer or already burning; the first look at the world only notes the live ones
            foreach (var pt in rig.W.Pits.Pits)
            {
                if (pt.Live && livePits.Add(pt)) { if (pitsSeen) { NewFires++; var y = one.Valley.Ground.SurfaceHeight(pt.At.x, pt.At.y); LoopSound.Play(LoopSound.FireCatches, new Vector3(pt.At.x, y, pt.At.y)); } }
                else if (!pt.Live) livePits.Remove(pt);
            }
            pitsSeen = true;
            var fc = FireCentre(me); if (Vector2.Distance(fc, fireAt) > 2f) { fireAt = fc; fireState = -1; }
            int st = FireState();
            bool tell = LoopTorch.Tells(rig, fireAt, st); // TORCH-1: only a fire he stands at and sees, never the torch
            if (fireState >= 0 && st != fireState)
            {
                if (st == 1 && fireState == 2) { if (tell) Word("the fire is down to embers: feed it", LoopSound.FireEmbers); }
                else if (st == 0) { if (tell) Word("the fire is dead", LoopSound.FireDies); }
                else if (st == 2) { if (tell) Word("the fire catches", LoopSound.FireCatches); }
            }
            fireState = st;

            // out of breath
            bool b = body && (body.Exhausted || body.Stamina <= 0.01f);
            if (b && !breathless) Word("out of breath", LoopSound.OutOfBreath, me);
            breathless = b;

            if (reach0 >= 0 && rig.OutOfReach != reach0) LoopSound.Play(LoopSound.Refused, rig.AimPoint); reach0 = rig.OutOfReach;
            // FIX-PLAY 8: the stick held in the flames catches (the fire's own catch sound at its tip); a dip refused
            if (dipLit0 >= 0 && rig.DipLit != dipLit0 && rig.Live != null) LoopSound.Play(LoopSound.FireCatches, rig.Live.Mid); dipLit0 = rig.DipLit;
            if (dipRef0 >= 0 && rig.DipRefused != dipRef0) LoopSound.Play(LoopSound.Refused, rig.AimPoint); dipRef0 = rig.DipRefused; // FIX-PLAY 3: F on wood out of reach
            // the hands and the inventory
            int hn = rig.Hands.Count, it = inv && inv.Inv != null ? inv.Inv.Total : 0;
            if (inv && inv.BarMoving) return; // a piece on its way from the bar to the hand (two frames): not a pick up nor a put down
            if (hands0 >= 0)
            {
                if (rig.Dragged != dragged0) { if (dragged0 != null) LoopSound.Play(LoopSound.DragEnd, dragged0.Mid); if (rig.Dragged != null) LoopSound.Play(LoopSound.DragStart, rig.Dragged.Mid); }
                if (hn + it > hands0 + invTotal0) LoopSound.Play(LoopSound.PickUp, rig.AimPoint);
                else if (hn + it < hands0 + invTotal0 && LoopSound.VoicedFrame != Time.frameCount) LoopSound.Play(LoopSound.PutDown, rig.AimPoint);
            }
            hands0 = hn; invTotal0 = it; dragged0 = rig.Dragged;
        }

        // the camera's kick when a tree lands near: a short dip of the view, given back in full (the player's own pitch is unchanged after)
        void LateUpdate()
        {
            if (kickT < 0f || one == null || one.Valley == null || !one.Valley.Camera) return;
            var s = loop.settings; kickT += Time.deltaTime; float k = Mathf.Clamp01(kickT / Mathf.Max(0.05f, s.landKickS));
            float want = k >= 1f ? 0f : kickDeg * Mathf.Sin(k * Mathf.PI) * (1f - k);
            one.Valley.Camera.Pitch += want - kickApplied; kickApplied = want;
            if (k >= 1f) { kickT = -1f; kickApplied = 0f; }
        }

        int FireState()
        {
            if (!ns) return 2;
            var c = fireAt; bool hot = false;
            foreach (var p in rig.W.Pieces)
            {
                if (p.Held || Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), c) > p.Len * 0.5f + 1.6f) continue;
                foreach (var sg in p.S) { if (sg.S == SegState.Burning && Vector2.Distance(new Vector2(sg.At.x, sg.At.z), c) < 1.6f) return 2; }
                if (p.AnyHot) hot = true;
            }
            return hot || (Vector2.Distance(c, new Vector2(ns.Camp.x, ns.Camp.z)) < 0.5f && ns.CampKw() > 0.05f) ? 1 : 0;
        }
        public Vector2 FireAt => fireAt;
        public int NewFires { get; private set; }
        readonly HashSet<FirePits.Pit> livePits = new HashSet<FirePits.Pit>(); bool pitsSeen;
        Vector2 fireAt = new Vector2(1e9f, 1e9f);
        Vector2 FireCentre(Vector3 me)
        {
            var m = new Vector2(me.x, me.z); Vector2 best = ns ? new Vector2(ns.Camp.x, ns.Camp.z) : m; float bd = float.MaxValue;
            foreach (var pit in rig.W.Pits.Pits) { if (!pit.Live) continue; float d = Vector2.Distance(pit.At, m); if (d < bd && d < loop.settings.fireNearM) { bd = d; best = pit.At; } }
            return best;
        }
        void Word(string w, string sound, Vector3? at = null)
        {
            FireWord = w; rig.Say(w, loop.settings.wordS); LoopSound.Play(sound, at ?? new Vector3(fireAt.x, ns ? ns.Camp.y : 0f, fireAt.y));
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
