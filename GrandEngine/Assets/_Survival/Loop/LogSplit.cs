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
    //     split log (0.33 m) is under the shortest length.
    //   wood.no_log_in_pack: a log, a length, a round, a split log is hauled. One already in the pack stays until it is taken out.
    // Per piece: the strikes and the crack are the log's. Per player: what this player's crosshair is on. No text says who.
    [Serializable]
    public sealed class LogSplitRules
    {
        public static readonly LogSplitRules Live = new LogSplitRules();
        public static bool Split, NoLogInPack;
        public float sticksPerM = 8f, endM = 0.25f, cmPerStrike = 6f, minCm = 5f, minLenM = 0.4f;
        public float stickCm = 2.5f, stickLenM = 1f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { Split = NoLogInPack = false; }

        /// <summary>wood bigger than a stick: a log, a length, a trunk, a round, a split log</summary>
        public static bool IsLog(WoodPiece p) => p != null && !p.Stone && (p.Kind == "log" || p.Kind == "trunk" || p.Kind == "round");
        /// <summary>this kind and size splits along its length (what state it is in is asked elsewhere)</summary>
        public bool Splits(WoodPiece p) => p != null && !p.Stone && (p.Kind == "log" || p.Kind == "trunk") && p.Cm >= minCm && p.Len >= minLenM;
        public int Sticks(WoodPiece p) => Mathf.Max(1, Mathf.RoundToInt(p.Len * sticksPerM));
        public int Strikes(WoodPiece p) => Mathf.Clamp(Mathf.CeilToInt(p.Cm / Mathf.Max(1f, cmPerStrike)), 1, 8);
        /// <summary>a point this far along the log lies on an end; nearA: on which</summary>
        public bool OnEnd(float along, float len, out bool nearA) { nearA = along <= len * 0.5f; return (nearA ? along : len - along) <= endM; }
    }

    static class LogSplitSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<LogSplitRules>(() => new[] { LogSplitRules.Live });
            SheetRows.H<LogSplitRules>("wood.split_sticks_per_m", s => s.sticksPerM, (s, v) => s.sticksPerM = v);
            SheetRows.H<LogSplitRules>("wood.split_end_m", s => s.endM, (s, v) => s.endM = v);
            SheetRows.H<LogSplitRules>("wood.split_cm_per_strike", s => s.cmPerStrike, (s, v) => s.cmPerStrike = v);
            SheetRows.H<LogSplitRules>("wood.split_min_len_m", s => s.minLenM, (s, v) => s.minLenM = v);
            SheetRows.SwStatic("wood.split_lengthwise", () => LogSplitRules.Split, v => LogSplitRules.Split = v);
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
        readonly Dictionary<int, int> prog = new Dictionary<int, int>();
        readonly Dictionary<int, Transform> cracks = new Dictionary<int, Transform>();
        WoodPiece mine; // the target this gave the axe
        Func<WoodPiece, Vector3, bool> strike;

        void OnEnable() { I = this; strike = Strike; }
        void OnDisable()
        {
            LetGo();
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
        bool Free(WoodPiece p) => p != null && R.Splits(p) && !p.Held && !p.Carried && !p.Fixed && p != rig.Dragged && !p.AnyHot && !p.AllAsh && rig.W.Pieces.Contains(p);
        public int Progress(WoodPiece p) => p != null && prog.TryGetValue(p.Id, out int n) ? n : 0;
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
            int n = R.Sticks(p);
            if (R.OnEnd(Along(p), p.Len, out nearA))
            {
                EndAimed = p; Acts = true;
                int left = R.Strikes(p) - Progress(p);
                Word = $"split along its length: {n} sticks, {left} strike{(left == 1 ? "" : "s")}"; WordAt = EndPoint(p);
                // the axe goes to this log and not to a tree or a longer log beside it (a length it cannot cut across is never its own pick)
                if (axe.GateTarget == null || axe.GateTarget == mine) axe.GateTarget = mine = p;
                return;
            }
            LetGo();
            Acts = axe.OnPiece == p;
            Word = Acts ? "cut across here; at an END: split into sticks" : $"aim at an END: split into {n} sticks"; WordAt = p.Mid;
        }
        void LetGo() { if (axe && mine != null && axe.GateTarget == mine) axe.GateTarget = null; mine = null; }
        Vector3 EndPoint(WoodPiece p) { var e = nearA ? p.A : p.B; return e + ((nearA ? p.B : p.A) - e).normalized * Mathf.Min(0.08f, p.Len * 0.2f) + Vector3.up * WoodFireRig.VisR(p); }

        // WoodAxe.Hit asks here after its own rule for rounds; true: the strike was a split strike
        bool Strike(WoodPiece p, Vector3 at)
        {
            if (!LogSplitRules.Split || p == null || p != EndAimed || !Ready() || !Free(p)) return false;
            int need = R.Strikes(p), n = Progress(p) + 1; prog[p.Id] = n; Strikes++;
            var end = nearA ? p.A : p.B;
            Sfx.Play("wood_split_axe", end, 0.55f + 0.3f * n / need, 1.1f); LoopSound.Play(LoopSound.SplitStrike, end);
            if (n < need) { Crack(p, nearA, n / (float)need); rig.Say($"the {p.Name} cracks open ({n} / {need})", 2f); return true; }
            Open(p); return true;
        }
        // a dark line along the top from the struck end, longer with each strike
        void Crack(WoodPiece p, bool fromA, float share)
        {
            if (!cracks.TryGetValue(p.Id, out var c) || !c) cracks[p.Id] = c = Bar("Split crack (WOOD-SPLIT-1)", crackMat ? crackMat : crackMat = Mat("Split crack (WOOD-SPLIT-1)", new Color(0.06f, 0.04f, 0.03f)));
            var e0 = fromA ? p.A : p.B; var dir = ((fromA ? p.B : p.A) - e0).normalized; float l = Mathf.Max(0.08f, p.Len * Mathf.Clamp01(share));
            c.SetPositionAndRotation(e0 + dir * (l * 0.5f) + Vector3.up * (WoodFireRig.VisR(p) + 0.006f), Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.95f ? Vector3.forward : Vector3.up));
            c.localScale = new Vector3(Mathf.Max(0.012f, p.R * 0.18f), 0.012f, l);
        }
        // the sticks are in the world at once (a save in this moment loses nothing); the two halves falling apart are drawn over them
        void Open(WoodPiece p)
        {
            var mid = p.Mid; var ax = (p.B - p.A).normalized; var side = Vector3.Cross(Vector3.up, ax);
            side = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right;
            float r = WoodFireRig.VisR(p), len = p.Len, wet = p.Wet; int n = R.Sticks(p); string name = p.Name; bool burnt = loop && loop.BurntIds.Contains(p.Id);
            Forget(p.Id); rig.W.Pieces.Remove(p); axe.Stems.Remove(p.Id); axe.Progress.Remove(p.Id); LetGo(); EndAimed = null; Word = "";
            Sfx.Play("wood_crack", mid, 1f); Sfx.Play("wood_split_axe", mid, 0.9f, 0.9f); LoopSound.Play(LoopSound.LogSplit, mid);
            float sl = Mathf.Min(R.stickLenM, len); int perRow = Mathf.Max(1, Mathf.FloorToInt(len / sl + 0.01f)); float pad = (len - perRow * sl) * 0.5f;
            var start = mid - ax * (len * 0.5f);
            for (int i = 0; i < n; i++)
            {
                int row = i % perRow, lane = i / perRow; float sgn = lane % 2 == 0 ? -1f : 1f;
                var at = start + ax * (pad + sl * (row + 0.5f)) + side * sgn * (0.12f + 0.05f * (lane / 2)) + Vector3.up * (0.03f + 0.03f * (lane / 4));
                var s = rig.W.MakeOf("stick", R.stickCm, sl, wet, at - ax * (sl * 0.5f), at + ax * (sl * 0.5f));
                rig.W.Pieces.Add(s); rig.PlaceAt(s, at, ax); if (burnt) loop.BurntIds.Add(s.Id); SticksMade++;
            }
            SplitsDone++; StartCoroutine(Halves(mid, ax, side, r, len));
            rig.Say($"the {name} splits into {n} sticks", 3f); Debug.Log($"WOODSPLIT {name} {len:0.00} m {p.Cm:0} cm -> {n} sticks (player {SaveParts.Me})");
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
        void Forget(int id) { prog.Remove(id); if (cracks.TryGetValue(id, out var c) && c) Destroy(c.gameObject); cracks.Remove(id); }

        // ---------------- what it looks like ----------------
        Func<Vector3?> targetMine, targetWas; bool asking;
        float tidyT; readonly HashSet<int> alive = new HashSet<int>(); readonly List<int> gone = new List<int>();
        void LateUpdate()
        {
            if (!Ready()) return;
            // the axe's head comes down on the end, not on the place of a cut
            if (!dig) dig = one.Dig;
            if (dig)
            {
                targetMine ??= () => { if (EndAimed != null) return EndPoint(EndAimed); if (asking) return null; asking = true; try { return targetWas?.Invoke(); } finally { asking = false; } };
                if (dig.AxeTarget != targetMine) { targetWas = dig.AxeTarget; dig.AxeTarget = targetMine; }
            }
            Line();
            if (prog.Count == 0 || (tidyT -= Time.deltaTime) > 0f) return; tidyT = 0.25f;
            // a cracked log that was carried, cut, burnt up or taken away with its ground: its crack goes with it
            alive.Clear(); foreach (var p in rig.W.Pieces) if (prog.ContainsKey(p.Id)) { alive.Add(p.Id); if (cracks.TryGetValue(p.Id, out var c) && c) { bool lies = !p.Held && !p.Carried && p != rig.Dragged; if (c.gameObject.activeSelf != lies) c.gameObject.SetActive(lies); if (lies) c.position += p.Mid + Vector3.up * (WoodFireRig.VisR(p) + 0.006f) - Nearest(p, c.position); } }
            gone.Clear(); foreach (int id in prog.Keys) if (!alive.Contains(id)) gone.Add(id); foreach (int id in gone) Forget(id);
        }
        // the point on the crack's line over the log nearest q: moves the crack with a log that was nudged
        static Vector3 Nearest(WoodPiece p, Vector3 q) { var u = (p.B - p.A).normalized; return p.Mid + Vector3.up * (WoodFireRig.VisR(p) + 0.006f) + Vector3.ProjectOnPlane(q - p.Mid - Vector3.up * (WoodFireRig.VisR(p) + 0.006f), u); }

        // a thin line along the log where it will split, in the colours of the axe's ring; that ring is not drawn on it meanwhile.
        // DEBT, as in LoopWood: the axe's marks are read by reflection until WoodAxe has an accessor
        Transform line, lineX; Material crackMat, halfMat, lineMat, lineXMat;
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
            foreach (var c in cracks.Values) if (c) Destroy(c.gameObject);
            if (line) Destroy(line.gameObject); if (lineX) Destroy(lineX.gameObject);
            foreach (var m in new[] { crackMat, halfMat, lineMat, lineXMat }) if (m) Destroy(m);
        }
    }
}
