using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // The director, joint-17: "I cant climb up the wall". In his play world with his rows: Space pressed 10 times in front of each built piece.
    // Read: what the climb said, and where he is 2 s after it ended (on the top, or not).
    // FORCED: the builds are set by call, each on its own flat place; he is set down in front of them; weather clear, no enemies.
    public static partial class HudGate
    {
        sealed class LbPiece
        {
            public string Name;
            public GridBuild.Slab S;
            // the square he climbs, the side he stands on, and the top he should stand on (over that square's middle)
            public Vector2Int K;
            public Vector2Int From;
            public float Top;
            public float Half;
            public int Up, Stayed;
            public string Why = "";
        }
        static readonly List<Vector3> lbTaken = new List<Vector3>();
        static MixClimber lbC;

        public static void LedgeBuilt()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            PfDir();
            mostS = 5000;
            Begin("ledge_built.txt", RunLedgeBuilt());
        }

        static Vector3 LbPlace()
        {
            var site = forestHe;
            float best = float.MaxValue;
            for (float x = -80f; x <= 80f; x += 4f)
                for (float z = -80f; z <= 80f; z += 4f)
                {
                    var p = Ground(forestHe + new Vector3(x, 0f, z));
                    if (lbTaken.Any(q => Flat(q - p).magnitude < 11f))
                        continue;
                    if (Physics.CheckBox(p + Vector3.up * 1.7f, new Vector3(4.5f, 1.3f, 4.5f)))
                        continue;
                    float lo = float.MaxValue, hi = float.MinValue;
                    for (int i = 0; i < 9; i++)
                    {
                        float h = FdH(p.x + (i % 3 - 1) * 3f, p.z + (i / 3 - 1) * 3f);
                        lo = Mathf.Min(lo, h);
                        hi = Mathf.Max(hi, h);
                    }
                    if (hi - lo < best)
                    {
                        best = hi - lo;
                        site = p;
                    }
                }
            lbTaken.Add(site);
            return site;
        }

        static GridBuild.Slab LbSlab()
        {
            var s = fdG.FoundBegin(LbPlace(), 0f);
            fdG.FoundBlock(s, Vector2Int.zero, 0);
            fdG.FoundRecount(s);
            return s;
        }

        // walls so many high on the squares (from..to, 0) beside the block
        static int LbWalls(GridBuild.Slab s, int from, int to, int high)
        {
            int foot = int.MinValue;
            for (int x = from; x <= to; x++)
            {
                var k = new Vector2Int(x, 0);
                if (foot == int.MinValue)
                    foot = fdG.Foot(s, k);
                for (int i = 0; i < high; i++)
                    fdG.SetWall(s, k, foot + 2 * i);
                fdG.FoundRecount(s);
            }
            return foot;
        }

        static float LbTop(GridBuild.Slab s, Vector2Int k)
        {
            Physics.SyncTransforms();
            var p = fdG.CellWorld(s, k);
            p.y = FdH(p.x, p.z) + 8f;
            return Physics.Raycast(p, Vector3.down, out var h, 12f, ~0, QueryTriggerInteraction.Ignore) ? h.point.y : float.NaN;
        }

        static LbPiece LbMake(string name)
        {
            var s = LbSlab();
            var k = new Vector2Int(2, 0);
            float half = 0.1875f;
            switch (name)
            {
                case "wall 1 block, in a row": LbWalls(s, 1, 3, 1); break;
                case "wall 2 blocks, in a row": LbWalls(s, 1, 3, 2); break;
                case "wall 3 blocks, in a row": LbWalls(s, 1, 3, 3); break;
                case "wall 1 block, alone": LbWalls(s, 2, 2, 1); half = 0.25f; break;
                case "wall 2 blocks, alone": LbWalls(s, 2, 2, 2); half = 0.25f; break;
                case "wall 1 block, floor on it":
                case "wall 2 blocks, floor on it":
                {
                    int n = name[5] - '0';
                    int lv = LbWalls(s, 1, 3, n) + 2 * n;
                    fdG.SetFloor(s, k, lv, fdG.BaseY(s, k, lv));
                    half = 0.5f;
                    break;
                }
                case "floor edge, out from a wall":
                {
                    int lv = LbWalls(s, 1, 3, 1) + 2;
                    fdG.SetFloor(s, k, lv, fdG.BaseY(s, k, lv));
                    k = new Vector2Int(2, 1);
                    fdG.FoundRecount(s);
                    var f = fdG.SetFloor(s, k, lv, fdG.BaseY(s, k, lv));
                    if (!f)
                        Log("   the floor was refused: " + fdG.LastLine);
                    half = 0.5f;
                    break;
                }
                case "column 1 m":
                case "column 2 m":
                {
                    var w = fdG.SetColumn(s, k, name == "column 1 m" ? GridBuild.Piece.Column : GridBuild.Piece.ColumnTall);
                    if (!w)
                        Log("   the column was refused: " + fdG.LastLine);
                    half = 0.15f;
                    break;
                }
                case "stair, from its high side":
                case "stair, from its side":
                {
                    fdG.SetWall(s, k, fdG.Foot(s, k), name.EndsWith("high side") ? 3 : 0);
                    half = 0.5f;
                    break;
                }
            }
            fdG.FoundRecount(s);
            var pc = new LbPiece { Name = name, S = s, K = k, From = new Vector2Int(0, name.StartsWith("stair, from its high") ? -1 : 1), Half = half };
            pc.Top = LbTop(s, k);
            return pc;
        }

        static IEnumerator LbShot(string name, LbPiece p)
        {
            if (pfDir == "")
                yield break;
            var mid = fdG.CellWorld(p.S, p.K);
            mid.y = p.Top;
            var from = mid + new Vector3(3.4f, 0.9f, p.From.y * 2.2f);
            from.y = Mathf.Max(from.y, FdH(from.x, from.z) + 1f);
            var to = mid + new Vector3(0f, -0.1f, p.From.y * 0.5f);
            pfDue.Add(() =>
            {
                var t = O.Valley.Camera.transform;
                var pos = t.position;
                var rot = t.rotation;
                t.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
                pfNoCross = true;
                PfWrite(name);
                pfNoCross = false;
                t.SetPositionAndRotation(pos, rot);
            });
            while (pfDue.Count > 0)
                yield return null;
        }

        // one press. i even: no key held; odd: W held through it
        static IEnumerator LbPress(LbPiece p, int i, string shot)
        {
            var mid = fdG.CellWorld(p.S, p.K);
            var outw = new Vector3(0f, 0f, p.From.y);
            float gap = 0.45f + 0.08f * (i % 5);
            float side = (i % 3 - 1) * (p.Half > 0.3f ? 0.12f : p.Half < 0.16f ? 0.02f : 0.05f);
            var at = Ground(mid + outw * (p.Half + gap) + Vector3.right * side);
            float yaw = p.From.y > 0 ? 180f : 0f;
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.9);
            var you = O.Valley.Player;
            float feet = you.transform.position.y;
            if (shot != "")
                yield return LbShot(shot + "_1", p);
            bool w = i % 2 == 1;
            if (w)
                GateInput.Hold(Key.W, true);
            yield return Frames(2);
            string pre = LbSees(outw);
            yield return GateInput.Tap(Key.Space);
            string said = lbC.WorldNote;
            var l = lbC.LastLedge;
            float t0 = Time.time, high = feet, over = float.NaN;
            bool mid1 = false;
            string track = "";
            float nextT = 0f;
            var an = lbC.Mix.Anim;
            while (Time.time - t0 < 1.2f || ((lbC.Mix.Climbing || lbC.Mix.ClimbExiting || !you.Grounded) && Time.time - t0 < 8f))
            {
                Keep();
                high = Mathf.Max(high, you.transform.position.y);
                if (lbC.Mix.Climbing)
                {
                    if (i == 0 && Time.time >= nextT)
                    {
                        nextT = Time.time + 0.15f;
                        float In(HumanBodyBones b) => Vector3.Dot(an.GetBoneTransform(b).position - (mid + outw * p.Half), -outw) * 100f;
                        float Hi(HumanBodyBones b) => (an.GetBoneTransform(b).position.y - p.Top) * 100f;
                        track += $"\n        {lbC.Mix.ClimbNow?.name} {lbC.Mix.ClimbClipS:0.00} s: toes in {In(HumanBodyBones.LeftToes):0} / {In(HumanBodyBones.RightToes):0} cm, over the top {Hi(HumanBodyBones.LeftToes):0} / {Hi(HumanBodyBones.RightToes):0}; hips in {In(HumanBodyBones.Hips):0}";
                    }
                    said = lbC.WorldNote;
                    l = lbC.LastLedge;
                    if (!mid1 && shot != "" && Time.time - t0 > 0.7f)
                    {
                        mid1 = true;
                        yield return LbShot(shot + "_2", p);
                    }
                }
                else if (float.IsNaN(over) && you.transform.position.y > p.Top - 0.2f && lbC.Mix.ClimbExiting)
                    over = Vector3.Dot(you.transform.position - (mid + outw * p.Half), -outw);
                yield return null;
            }
            if (shot != "" && !mid1)
                yield return LbShot(shot + "_2", p);
            // a stair goes up 1 m over its square: p.Top is its middle
            float near = p.Name.StartsWith("stair") ? 0.5f : 0.15f;
            bool up = Mathf.Abs(you.transform.position.y - p.Top) < near && you.Grounded;
            yield return Kept(2);
            bool stay = Mathf.Abs(you.transform.position.y - p.Top) < near && you.Grounded && Flat(you.transform.position - mid).magnitude < 0.9f;
            if (w)
                GateInput.Hold(Key.W, false);
            yield return Frames(3);
            if (shot != "")
                yield return LbShot(shot + "_3", p);
            p.Up += up ? 1 : 0;
            p.Stayed += stay ? 1 : 0;
            if (!up || p.Why == "")
                p.Why = said;
            float at1 = Vector3.Dot(you.transform.position - mid, -outw) * 100f;
            Log($"   {i + 1,2} {(w ? "W held" : "no key")}, {gap * 100f:0} cm off: the top is {p.Top - feet:0.00} m over his feet; '{said}' ({l.Verdict}, height {l.Height:0.00}, depth {l.Depth:0.00}); highest {high - feet:0.00} m; {(up ? "UP" : "not up")}{(up ? stay ? ", stands there 2 s later" : ", FELL OFF within 2 s" : "")}; he is {at1:+0;-0} cm past its middle{track}{(up ? "" : pre)}");
        }

        // what the climb sees just before the key: for a press that fails
        static string LbSees(Vector3 outw)
        {
            var you = O.Valley.Player;
            var at = you.transform.position;
            var body = Flat(lbC.Mix.transform.forward).normalized;
            string s = $"\n        before the key: his body looks {Vector3.Angle(body, -outw):0} deg off the piece, on the ground {you.Grounded}, climbing {lbC.Mix.Climbing}, leaving a climb {lbC.Mix.ClimbExiting}, feet {at.y:0.00}";
            var q = lbC.Query();
            foreach (var w in new[] { body, -outw })
            {
                var l = LedgeFind.Find(q, at, w);
                s += $"\n        sees {l.Verdict}, height {l.Height:0.00}, depth {l.Depth:0.00}; rays from the front:";
                for (float h = 0.2f; h < 3.4f; h += 0.06f)
                    if (LedgeFind.Ray(q, at + Vector3.up * h - w * 0.15f, w, 1.45f, out var x))
                        s += $" {h:0.00}:{x.distance - 0.15f:0.00}m/{Vector3.Angle(x.normal, Vector3.up):0}";
            }
            return s;
        }

        static IEnumerator RunLedgeBuilt()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            lbC = Object.FindAnyObjectByType<MixClimber>();
            Say(g && lbC && GridBuild.FrameOn, $"the builder and the climber are there; climb.ledge_on_built {LbSwitch()}");
            if (!g || !lbC)
                yield break;
            yield return ForestCalm();
            PfHook();
            GridBuild.GateLocked = true;
            lbTaken.Clear();
            lbTaken.Add(forestHe);
            var R = lbC.S.ledge;
            Log($"   the rules now: height {R.minHeight:0.00} to {R.maxHeight:0.00} m over his feet (under {R.jumpTo:0.00} the jump; {R.topTo:0.0} to {R.catchTo:0.0} the jump and the catch); the top {R.minDepth:0.00} m deep or more, {R.handRoom:0.00} m to each side, {R.headroom:0.0} m clear over it; any layer, no triggers");
            var all = new List<LbPiece>();
            string one = Environment.GetEnvironmentVariable("LB_ONLY") ?? "";
            foreach (var n in new[]
            {
                "wall 1 block, in a row", "wall 2 blocks, in a row", "wall 3 blocks, in a row", "wall 1 block, alone", "wall 2 blocks, alone", "column 1 m", "column 2 m",
                "wall 1 block, floor on it", "wall 2 blocks, floor on it", "floor edge, out from a wall", "stair, from its high side", "stair, from its side",
            })
            {
                if (one != "" && !one.Split('|').Any(n.Contains))
                    continue;
                var p = LbMake(n);
                // the builder may refuse a piece at a place: another place then
                for (int again = 0; again < 4 && !(p.Top - FdAt(p) > 0.5f); again++)
                    p = LbMake(n);
                Say(p.Top - FdAt(p) > 0.5f, $"{n}: it stands");
                all.Add(p);
                yield return Kept(1);
                Log($"--- {n}");
                string shot = n.Replace(",", "").Replace(' ', '_');
                for (int i = 0; i < 10; i++)
                    yield return LbPress(p, i, i == 0 ? shot : "");
            }
            Log("--- all");
            foreach (var p in all)
                Log($"   SUM: {p.Name} | top {p.Top - FdAt(p):0.00} m over the snow | up {p.Up} of 10, still there 2 s later {p.Stayed} | {p.Why}");
            Say(errors.Count == err0, $"no errors in play ({errors.Count - err0}): {string.Join(" | ", errors.Skip(err0).Take(3))}");
        }

        static float FdAt(LbPiece p)
        {
            var at = fdG.CellWorld(p.S, p.K) + new Vector3(0f, 0f, p.From.y * (p.Half + 0.5f));
            return FdH(at.x, at.z);
        }

        static string LbSwitch() => LedgeOnBuilt.On ? "ON" : "off";
    }
}
