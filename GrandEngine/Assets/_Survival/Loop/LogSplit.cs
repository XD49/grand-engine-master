using System;
using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.LogSplitSheetRows))]

namespace GE.Survival.Loop
{
    // WOOD-SPLIT-1 (the director 2 Jan: "lengthwise split and no logs in the pack"): two of the 18 Dec wood rules in the real world, each
    // behind its own switch, without the rest of LoopWood (no shave, no bundles, no sticks bench, no thicker sticks).
    //   wood.split_lengthwise: the axe on a lying log's END splits it along its length into sticks. Along the middle it cuts across as
    //     before. The crosshair decides, and only it. Rounds and split logs are as before: a round goes to the axe's own rule first, a
    //     split log (0.33 m) is under the shortest length. A log over the longest length is cut shorter first.
    //     How many: the log's own dry wood / one stick's weight x split_yield, to the nearest, at least 1. Each strike takes its sticks off
    //     and the log is that much thinner, so nothing half done has to be kept: what is left is a log like any other.
    //     With it every stick is the one standard stick (Fire/OneStick.cs), from every source, and the pack weighs it as the ground does.
    //   wood.no_log_in_pack: a log, a length, a round, a split log is hauled. One already in the pack stays until it is taken out.
    // Per piece: what is left in it is the log's. Per player: what this player's crosshair is on. No text says who.
    [Serializable]
    public sealed class LogSplitRules
    {
        public static readonly LogSplitRules Live = new LogSplitRules();
        public static bool Split, NoLogInPack;
        public float yieldShare = 0.18f, endM = 0.25f, perStrike = 4f, bodiesMax = 24f, minLenM = 0.4f, maxLenM = 1f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { NoLogInPack = false; SetSplit(false); }
        public static void SetSplit(bool on) { Split = on; OneStick.On = on; GE.Survival.Inventory.CarrySettings.KgHook = on ? StickKg : null; }
        static readonly Func<string, float> StickKg = id => id == "stick" ? OneStick.Kg : 0f;

        /// <summary>wood bigger than a stick: a log, a length, a trunk, a round, a split log</summary>
        public static bool IsLog(WoodPiece p) => p != null && !p.Stone && (p.Kind == "log" || p.Kind == "trunk" || p.Kind == "round");
        /// <summary>this kind and length splits along its length (what state it is in is asked elsewhere)</summary>
        public bool Splits(WoodPiece p) => Long(p) && p.Len <= maxLenM + 0.01f;
        /// <summary>it would, once it is cut shorter</summary>
        public bool TooLong(WoodPiece p) => Long(p) && p.Len > maxLenM + 0.01f;
        bool Long(WoodPiece p) => p != null && !p.Stone && (p.Kind == "log" || p.Kind == "trunk") && p.Len >= minLenM;
        /// <summary>the sticks in so much dry wood</summary>
        public int SticksIn(float kg) => Mathf.Max(1, Mathf.FloorToInt(kg * yieldShare / OneStick.Kg + 0.501f));
        public int Sticks(WoodPiece p) => SticksIn(p.Kg);
        /// <summary>the sticks one strike takes off, never more than may drop in one frame</summary>
        public int PerStrike => Mathf.Max(1, Mathf.RoundToInt(Mathf.Min(perStrike, bodiesMax)));
        public int StrikesFor(int sticks) => Mathf.Max(1, (sticks + PerStrike - 1) / PerStrike);
        public int Strikes(WoodPiece p) => StrikesFor(Sticks(p));
        /// <summary>the wood that leaves the log with so many sticks, kg (the waste with them), so the count of the rest is the count less these</summary>
        public float WoodOf(int sticks) => sticks * OneStick.Kg / Mathf.Max(0.01f, yieldShare);
        /// <summary>a point this far along the log lies on an end; nearA: on which</summary>
        public bool OnEnd(float along, float len, out bool nearA) { nearA = along <= len * 0.5f; return (nearA ? along : len - along) <= endM; }
    }

    static class LogSplitSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<LogSplitRules>(() => new[] { LogSplitRules.Live });
            SheetRows.H<LogSplitRules>("wood.split_yield", s => s.yieldShare, (s, v) => s.yieldShare = v);
            SheetRows.H<LogSplitRules>("wood.split_end_m", s => s.endM, (s, v) => s.endM = v);
            SheetRows.H<LogSplitRules>("wood.split_sticks_per_strike", s => s.perStrike, (s, v) => s.perStrike = v);
            SheetRows.H<LogSplitRules>("wood.split_bodies_max", s => s.bodiesMax, (s, v) => s.bodiesMax = v);
            SheetRows.H<LogSplitRules>("wood.split_max_len_m", s => s.maxLenM, (s, v) => s.maxLenM = v);
            SheetRows.H<LogSplitRules>("wood.split_min_len_m", s => s.minLenM, (s, v) => s.minLenM = v);
            SheetRows.SwStatic("wood.split_lengthwise", () => LogSplitRules.Split, v => LogSplitRules.SetSplit(v));
            SheetRows.SwStatic("wood.no_log_in_pack", () => LogSplitRules.NoLogInPack, v => LogSplitRules.NoLogInPack = v);
        }
    }

    // added by LoopRig while the switch is on; before WoodAxe (order 0), so the axe has this frame's log
    [DefaultExecutionOrder(-40)]
    public sealed class LogSplit : MonoBehaviour
    {
        public static LogSplit I { get; private set; }
        WoodFireRig rig; LoopCraft craft; LoopRig loop; WoodAxe axe; OneRig one; Dig2Rig dig;
        static LogSplitRules R => LogSplitRules.Live;

        public WoodPiece EndAimed { get; private set; } // the log whose end this player's crosshair is on, in the axe's reach
        bool nearA;
        /// <summary>what the next strike does, for the HUD; "": nothing of this rule</summary>
        public string Word { get; private set; } = "";
        /// <summary>true: the word is what the left mouse does; false: it says where to aim</summary>
        public bool Acts { get; private set; }
        public Vector3 WordAt { get; private set; }
        public int SplitsDone { get; private set; }
        public int SticksMade { get; private set; }
        public int Strikes { get; private set; }
        public int ThinMade { get; private set; } // thin lengths cut off that became standard sticks
        WoodPiece mine; // the target this gave the axe
        Func<WoodPiece, Vector3, bool> strike;

        void OnEnable() { I = this; strike = Strike; odd.Clear(); WoodFire.MadeHook += Note; }
        void OnDisable()
        {
            LetGo(); WoodFire.MadeHook -= Note; odd.Clear();
            if (WoodAxe.SplitHook == strike) WoodAxe.SplitHook = null;
            if (dig && dig.AxeTarget == targetMine) dig.AxeTarget = targetWas;
            if (line) line.gameObject.SetActive(false);
            if (lineX) lineX.gameObject.SetActive(false);
            if (I == this) I = null;
        }
        bool Ready()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); craft = GetComponent<LoopCraft>(); loop = GetComponent<LoopRig>(); axe = GetComponent<WoodAxe>(); one = FindAnyObjectByType<OneRig>(); }
            return rig && rig.Ready && axe && craft && one && one.Valley != null && one.Valley.Player && one.Valley.Camera;
        }
        bool Free(WoodPiece p) => p != null && (R.Splits(p) || R.TooLong(p)) && !p.Held && !p.Carried && !p.Fixed && p != rig.Dragged && !p.AnyHot && !p.AllAsh && rig.W.Pieces.Contains(p);
        bool InReach(WoodPiece p)
        {
            var c = one.Valley.Player.transform.position + Vector3.up * 1.2f; var ab = p.B - p.A;
            return Vector3.Distance(c, p.A + ab * Mathf.Clamp01(Vector3.Dot(c - p.A, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude))) - p.R <= axe.pieceReach;
        }
        // how far along the log from A the crosshair is: where it lies on the wood, else where its ray passes nearest
        float Along(WoodPiece p)
        {
            var ab = p.B - p.A; float len = Mathf.Max(1e-4f, ab.magnitude); var u = ab / len;
            float t = Mathf.Clamp(Vector3.Dot(rig.AimPoint - p.A, u), 0f, len);
            if (Vector3.Distance(rig.AimPoint, p.A + u * t) <= WoodFireRig.VisR(p) + 0.1f) return t;
            return WoodAxe.AlongM(one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), p.A, p.B);
        }

        void Update()
        {
            bool on = LogSplitRules.Split && Ready();
            if (on) WoodAxe.SplitHook = strike; else if (WoodAxe.SplitHook == strike) WoodAxe.SplitHook = null;
            Word = ""; Acts = false; EndAimed = null;
            if (!on || !craft.AxeInHand || rig.Dragged != null) { LetGo(); return; }
            var p = rig.Aimed;
            if (!Free(p) || !InReach(p)) { LetGo(); return; }
            if (R.TooLong(p))
            {
                LetGo(); Acts = axe.OnPiece == p; WordAt = p.Mid; // the strike cuts across, as the axe's ring shows
                Word = "cut it shorter first, then split the pieces"; return;
            }
            int n = R.Sticks(p);
            if (R.OnEnd(Along(p), p.Len, out nearA))
            {
                EndAimed = p; Acts = true; int left = R.StrikesFor(n);
                Word = $"split along its length: {Many(n, "stick")}, {Many(left, "strike")}"; WordAt = EndPoint(p);
                // the axe goes to this log and not to a tree or a longer log beside it (a length it cannot cut across is never its own pick)
                if (axe.GateTarget == null || axe.GateTarget == mine) axe.GateTarget = mine = p;
                return;
            }
            LetGo();
            Acts = axe.OnPiece == p;
            Word = Acts ? $"cut across here; at an END: split into {Many(n, "stick")}" : $"aim at an END: split into {Many(n, "stick")}"; WordAt = p.Mid;
        }
        static string Many(int n, string what) => $"{n} {what}{(n == 1 ? "" : "s")}";
        void LetGo() { if (axe && mine != null && axe.GateTarget == mine) axe.GateTarget = null; mine = null; }
        Vector3 EndPoint(WoodPiece p) { var e = nearA ? p.A : p.B; return e + ((nearA ? p.B : p.A) - e).normalized * Mathf.Min(0.08f, p.Len * 0.2f) + Vector3.up * WoodFireRig.VisR(p); }

        // WoodAxe.Hit asks here after its own rule for rounds; true: the strike was a split strike
        bool Strike(WoodPiece p, Vector3 at)
        {
            if (!LogSplitRules.Split || p == null || p != EndAimed || !Ready() || !Free(p) || !R.Splits(p)) return false;
            Strikes++; var end = nearA ? p.A : p.B;
            Sfx.Play("wood_split_axe", end, 0.8f, 1.1f); LoopSound.Play(LoopSound.SplitStrike, end);
            int all = R.Sticks(p), off = Mathf.Min(all, R.PerStrike), left = all - off; string name = p.Name; float drawnCm = WoodFireRig.VisR(p) * 200f;
            var mid = p.Mid; var ax = (p.B - p.A).normalized; float r = WoodFireRig.VisR(p), len = p.Len, wet = p.Wet; bool burnt = loop && loop.BurntIds.Contains(p.Id);
            var side = Vector3.Cross(Vector3.up, ax); side = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right;
            Rest(p, left, burnt); Lay(off, mid, ax, side, r, len, wet, burnt);
            if (left > 0) rig.Say($"{Many(off, "stick")} off; {left} left in it", 2f);
            else
            {
                Sfx.Play("wood_crack", mid, 1f); LoopSound.Play(LoopSound.LogSplit, mid); SplitsDone++; StartCoroutine(Halves(mid, ax, side, r, len));
                rig.Say($"{Many(off, "stick")} off: that was all of it", 3f);
            }
            Debug.Log($"WOODSPLIT {name} {len:0.00} m, {drawnCm:0} cm as drawn: {off} sticks off, {left} left (player {SaveParts.Me})");
            return true;
        }
        // the log without the wood that came off: a thinner one in its place, or none
        void Rest(WoodPiece p, int left, bool burnt)
        {
            float had = 0f, kg = p.Kg; foreach (var s in p.S) had += s.Kg0;
            rig.W.Pieces.Remove(p); axe.Stems.Remove(p.Id); axe.Progress.Remove(p.Id); LetGo(); EndAimed = null; Word = "";
            if (left <= 0) return;
            // what is left gives exactly the count that was said: the sticks' wood and their waste are gone from it
            float share = R.WoodOf(1), rest = Mathf.Clamp(kg - R.WoodOf(R.PerStrike), (left - 0.49f) * share, (left + 0.49f) * share), cm = p.Cm * Mathf.Sqrt(rest / Mathf.Max(1e-4f, had));
            var n = rig.W.MakeOf(cm < 16f ? "log" : p.Kind, cm, p.Len, p.Wet, p.A, p.B); n.Side = p.Side; n.Alone = p.Alone;
            if (n.S.Length == p.S.Length) for (int i = 0; i < n.S.Length; i++) n.S[i].Charred = p.S[i].Charred;
            rig.W.Pieces.Add(n); rig.PlaceAt(n, p.Mid - Vector3.up * (WoodFireRig.VisR(p) - WoodFireRig.VisR(n)), (p.B - p.A).normalized);
            if (burnt) loop.BurntIds.Add(n.Id);
        }
        // the sticks are in the world at once (a save in this moment loses nothing), in lanes beside the log, each strike's on from the last
        void Lay(int n, Vector3 mid, Vector3 ax, Vector3 side, float r, float len, float wet, bool burnt)
        {
            float sl = OneStick.LenM; int perRow = Mathf.Max(1, Mathf.FloorToInt(len / sl + 0.01f));
            for (int i = 0; i < n; i++)
            {
                int k = laid++, row = k % perRow, lane = k / perRow % 12, up = i / (perRow * 12); float sgn = lane % 2 == 0 ? -1f : 1f;
                var at = mid + ax * (sl * (row - (perRow - 1) * 0.5f)) + side * sgn * (r + 0.08f + 0.075f * (lane / 2)); at.y = Mathf.Max(mid.y - r, one.Valley.Ground.SurfaceHeight(at.x, at.z)) + 0.05f + 0.075f * up;
                var s = rig.W.MakeOf("stick", OneStick.Cm, sl, wet, at - ax * (sl * 0.5f), at + ax * (sl * 0.5f));
                rig.W.Pieces.Add(s); rig.PlaceAt(s, at, ax); if (burnt) loop.BurntIds.Add(s.Id); SticksMade++;
            }
        }
        int laid;

        // ---------------- a thin length the axe cut off is standard sticks too ----------------
        // A whole thin tree or its top (longer than the longest length) stays the pole it is: it is hauled, and the axe does not cut it
        readonly List<WoodPiece> odd = new List<WoodPiece>(); int axeDid;
        void Note(WoodFire w, WoodPiece p) { if (OneStick.On && OneStick.IsOdd(p)) odd.Add(p); }
        void Thin()
        {
            int did = axe.RoundsOff + axe.Felled + axe.StumpsOut; bool now = did != axeDid; axeDid = did;
            if (odd.Count == 0) return;
            if (now) foreach (var p in odd.ToArray())
            {
                if (p.Len > R.maxLenM + 0.01f || p.Held || p.Carried || p.Fixed || p == rig.Dragged || !OneStick.Whole(p) || !rig.W.Pieces.Contains(p)) continue;
                int n = R.Sticks(p); var ax = (p.B - p.A).normalized; var side = Vector3.Cross(Vector3.up, ax); bool burnt = loop && loop.BurntIds.Contains(p.Id);
                rig.W.Pieces.Remove(p); axe.Stems.Remove(p.Id); axe.Progress.Remove(p.Id); if (axe.GateTarget == p) axe.GateTarget = null;
                Lay(n, p.Mid, ax, side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right, 0f, p.Len, p.Wet, burnt); ThinMade += n;
            }
            odd.Clear();
        }
        IEnumerator Halves(Vector3 mid, Vector3 ax, Vector3 side, float r, float len)
        {
            if (!halfMat) halfMat = Mat("Split half (WOOD-SPLIT-1)", new Color(0.62f, 0.5f, 0.34f));
            var h = new[] { Bar("Split half", halfMat), Bar("Split half", halfMat) }; var rot = Quaternion.LookRotation(ax, Mathf.Abs(ax.y) > 0.95f ? Vector3.forward : Vector3.up);
            foreach (var t in h) { t.SetParent(transform, true); t.localScale = new Vector3(r, r * 2f, len); }
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                float k = t / 0.35f, e = 1f - (1f - k) * (1f - k);
                for (int i = 0; i < 2; i++) { float s = i == 0 ? -1f : 1f; h[i].SetPositionAndRotation(mid + side * s * (r * 0.5f + 0.35f * e) - Vector3.up * (r * 0.4f * e), rot * Quaternion.Euler(0f, 0f, s * 80f * e)); }
                yield return null;
            }
            foreach (var t in h) if (t) Destroy(t.gameObject);
        }

        // ---------------- what it looks like ----------------
        Func<Vector3?> targetMine, targetWas; bool asking;
        void LateUpdate()
        {
            if (!Ready()) return;
            Thin();
            // the axe's head comes down on the end, not on the place of a cut
            if (!dig) dig = one.Dig;
            if (dig)
            {
                targetMine ??= () => { if (EndAimed != null) return EndPoint(EndAimed); if (asking) return null; asking = true; try { return targetWas?.Invoke(); } finally { asking = false; } };
                if (dig.AxeTarget != targetMine) { targetWas = dig.AxeTarget; dig.AxeTarget = targetMine; }
            }
            Line();
        }

        // a thin line along the log where it will split, in the colours of the axe's ring; that ring is not drawn on it meanwhile.
        // DEBT, as in LoopWood: the axe's marks are read by reflection until WoodAxe has an accessor
        Transform line, lineX; Material halfMat, lineMat, lineXMat;
        static readonly System.Reflection.FieldInfo marks = typeof(WoodAxe).GetField("pieceMarks", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        static readonly System.Reflection.FieldInfo markRoot = typeof(WoodAxe).GetNestedType("Mark", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.GetField("Root");
        static readonly System.Reflection.FieldInfo aimMat = typeof(WoodAxe).GetField("aimMat", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        static readonly System.Reflection.FieldInfo aimXray = typeof(WoodAxe).GetField("aimXray", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        void Line()
        {
            var p = EndAimed;
            if (p == null) { if (line) { line.gameObject.SetActive(false); lineX.gameObject.SetActive(false); } return; }
            if (marks?.GetValue(axe) is IDictionary d && d.Contains(p.Id) && markRoot?.GetValue(d[p.Id]) is Transform ring && ring) ring.gameObject.SetActive(false);
            if (!line)
            {
                var m = aimMat?.GetValue(axe) as Material; var x = aimXray?.GetValue(axe) as Material;
                if (!m) m = lineMat = Mat("Split line (WOOD-SPLIT-1)", new Color(1f, 0.85f, 0.3f));
                line = Bar("Split line (WOOD-SPLIT-1)", m); lineX = Bar("Split line, seen through (WOOD-SPLIT-1)", x ? x : m);
            }
            var dir = (p.B - p.A).normalized; var at = p.Mid + Vector3.up * (WoodFireRig.VisR(p) + axe.aimOffM * 0.3f);
            var rot = Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.95f ? Vector3.forward : Vector3.up); var size = new Vector3(axe.aimWidthM * 0.45f, 0.004f, p.Len * 0.98f);
            foreach (var t in new[] { line, lineX }) { t.gameObject.SetActive(true); t.SetPositionAndRotation(at, rot); t.localScale = size; }
        }
        static Transform Bar(string name, Material m)
        {
            var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = name; var c = t.GetComponent<Collider>(); c.enabled = false; Destroy(c);
            var r = t.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return t;
        }
        static Material Mat(string name, Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); return m; }
        void OnDestroy()
        {
            if (line) Destroy(line.gameObject); if (lineX) Destroy(lineX.gameObject);
            foreach (var m in new[] { halfMat, lineMat, lineXMat }) if (m) Destroy(m);
        }
    }
}
