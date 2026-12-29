using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // BUILD-PLAY-1 day 1 (the director's wood rules, Lead 12-18): three kinds only. LOG (hauled, never in the pack), STICK (the
    // crafting and building unit, stack 50), KINDLING (the old "twig": the same piece, named so; the fire reads its size, not its name).
    //   SPLIT: the axe in the hand, a lying log, the crosshair within splitEndM of one END (the end grain): the end shows a ring and the
    //     hint says "split"; each strike opens a crack along the log from that end (seen), wood_split_axe (heard); the last strike opens
    //     it in two halves that fall apart into sticksPerM sticks a metre (stickLenM long), wood_crack + wood_split_axe. Aimed along the
    //     middle the axe cuts across as before (rounds: fire fuel). Through WoodAxe.SplitHook (2 lines in WoodAxe, granted 12-18).
    //   SHAVE: a stick selected (or in the hand), hold shaveKey (V) shaveHoldS: the stick is used up, shaveKindling kindling go into the
    //     pack (or lie at the feet when it is full). Seen: pale shavings falling from the hand while held; heard: the shave hook
    //     (a recording named "shave" if one is ever added, else pickup_rustle, pitched up) on the start and the end.
    [DefaultExecutionOrder(-40)]
    public sealed class LoopWood : MonoBehaviour
    {
        public LoopSettings settings;
        WoodFireRig rig; LoopInventory inv; LoopCraft craft; WoodAxe axe; OneRig one;
        public int Splits, SplitStrikes, SticksMade, Shaves, KindlingMade, ShaveStops;
        public WoodPiece EndAimed { get; private set; } // the log whose end the crosshair is on (the split spot)
        public Vector3 EndAt { get; private set; }
        public string Hint { get; private set; } = "";
        public float ShaveK { get; private set; }       // 0..1 while V is held on a stick
        public bool Opening { get; private set; }        // the two halves falling apart (a moment, then the sticks)
        readonly Dictionary<int, int> prog = new Dictionary<int, int>();
        readonly Dictionary<int, Transform> cracks = new Dictionary<int, Transform>();
        Material crackMat, chipMat, halfMat;
        readonly List<(Transform t, Vector3 v, float until)> chips = new List<(Transform, Vector3, float)>();
        float chipT; bool shaving;

        bool Ready()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); inv = GetComponent<LoopInventory>(); craft = GetComponent<LoopCraft>(); axe = GetComponent<WoodAxe>(); one = FindAnyObjectByType<OneRig>(); }
            if (!settings) { var lr = GetComponent<LoopRig>(); if (lr) settings = lr.settings; }
            return settings && rig && rig.Ready && inv && inv.Inv != null && one != null && one.Valley != null && one.Valley.Player;
        }
        void OnEnable() { WoodAxe.SplitHook = Strike; WoodFireRig.RadiusHook = Radius; }
        void OnDisable() { if (WoodAxe.SplitHook == Strike) WoodAxe.SplitHook = null; if (WoodFireRig.RadiusHook == Radius) WoodFireRig.RadiusHook = null; }
        // the director 12-18: sticks drawn (and so rested, pushed, picked) stickLookK times thicker; a kindling item is a handful
        // kindlingBundleCm thick. Kg, the burn and the stacks read Cm, not this (WoodFireRig.RadiusHook, 2 lines granted 12-18)
        float Radius(WoodPiece p)
        {
            if (!settings || p == null) return 1f;
            return LookOf(p, GE.Survival.Items.DropLook.Stick, GE.Survival.Items.DropLook.Kindling);
        }
        // SMALL-DROPS-LOOK-1: fat and kindlingFat are 1 in the look he played; a bundle in the fire is not made fatter by them
        float LookOf(WoodPiece p, float fat, float kindlingFat)
        {
            if (p.Kind == "stick") return Mathf.Max(0.1f, settings.stickLookK) * (BundleN.TryGetValue(p.Id, out int bn) && bn > 1 ? Mathf.Max(fat, settings.bundleLookK * Mathf.Sqrt(bn)) : fat);
            if (p.Kind == "twig") return Mathf.Max(1f, settings.kindlingBundleCm / Mathf.Max(0.1f, p.Cm)) * kindlingFat;
            return 1f;
        }
        /// <summary>How much of a piece's drawn radius (over its drawn wood) is the fat look's own</summary>
        public float FatRadius(WoodPiece p) => settings ? Radius(p) - LookOf(p, 1f, 1f) : 0f;
        Vector3 Me => one.Valley.Player.transform.position;
        Vector3 Hand() { var t = one.Valley.Player.transform; return t.position + Vector3.up * 1.0f + t.forward * 0.4f + t.right * 0.15f; }

        // ---------------- the log split ----------------
        public bool Splittable(WoodPiece p)
        {
            if (p == null || p.Held || p.Carried || p == rig.Dragged || p.AnyHot || p.AllAsh) return false;
            if (p.Kind == "round" || p.Kind == "twig" || p.Kind == "stick" || p.Kind == "branch") return false;
            return p.Cm >= settings.splitMinCm && p.Len >= settings.splitMinLenM;
        }
        // how far along the log from its A end the point lies (m), and the distance to the nearer end
        static float Along(WoodPiece p, Vector3 q, out float toEnd, out bool nearA)
        {
            var ab = p.B - p.A; float len = ab.magnitude; float t = len > 1e-4f ? Mathf.Clamp(Vector3.Dot(q - p.A, ab / len), 0f, len) : 0f;
            nearA = t <= len * 0.5f; toEnd = nearA ? t : len - t; return t;
        }
        public int SticksOf(WoodPiece p) => Mathf.Max(1, Mathf.RoundToInt(p.Len * settings.sticksPerM));
        public int StrikesOf(WoodPiece p) => Mathf.Clamp(Mathf.CeilToInt(p.Cm / Mathf.Max(1f, settings.splitCmPerStrike)), 1, 8);
        public int Progress(WoodPiece p) => p != null && prog.TryGetValue(p.Id, out var n) ? n : 0;

        // WoodAxe.Hit asks first: true = this strike was a split strike (WoodAxe does nothing more with it)
        bool Strike(WoodPiece p, Vector3 at)
        {
            if (!Ready() || Opening || !Splittable(p)) return false;
            // the end the crosshair is on wins; else the strike point the axe gives
            bool onEnd = EndAimed == p; if (!onEnd) { Along(p, at, out float d, out _); onEnd = d <= settings.splitEndM; }
            if (!onEnd) return false;
            Along(p, EndAimed == p ? EndAt : at, out _, out bool fromA);
            int need = StrikesOf(p); int n = Progress(p) + 1; prog[p.Id] = n; SplitStrikes++;
            var end = fromA ? p.A : p.B;
            Sfx.Play("wood_split_axe", end, 0.55f + 0.3f * n / need, 1.1f); LoopSound.Play(LoopSound.SplitStrike, end);
            Crack(p, fromA, n / (float)need);
            if (n < need) { rig.Say($"the {p.Name} cracks open ({n} / {need})", settings.wordS); return true; }
            StartCoroutine(Open(p, fromA)); return true;
        }
        // the crack: a dark line along the top of the log from the struck end, growing with each strike
        void Crack(WoodPiece p, bool fromA, float share)
        {
            if (!crackMat) crackMat = Mat("Split crack (BUILD-PLAY-1)", new Color(0.06f, 0.04f, 0.03f));
            if (!cracks.TryGetValue(p.Id, out var c) || !c) { c = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; c.name = "Split crack"; Destroy(c.GetComponent<Collider>()); c.GetComponent<Renderer>().sharedMaterial = crackMat; cracks[p.Id] = c; }
            var e0 = fromA ? p.A : p.B; var dir = ((fromA ? p.B : p.A) - e0).normalized; float l = Mathf.Max(0.08f, p.Len * Mathf.Clamp01(share));
            c.position = e0 + dir * (l * 0.5f) + Vector3.up * (WoodFireRig.VisR(p) + 0.006f); c.rotation = Quaternion.LookRotation(dir, Vector3.up);
            c.localScale = new Vector3(Mathf.Max(0.012f, p.R * 0.18f), 0.012f, l);
        }
        // the last strike: the log opens in two halves that fall apart, then they are the sticks
        IEnumerator Open(WoodPiece p, bool fromA)
        {
            Opening = true;
            var mid = p.Mid; var ax = (p.B - p.A).normalized; var side = Vector3.Cross(Vector3.up, ax).normalized; float r = p.R, len = p.Len, wet = p.Wet;
            int n = SticksOf(p); string name = p.Name;
            if (cracks.TryGetValue(p.Id, out var c) && c) Destroy(c.gameObject); cracks.Remove(p.Id); prog.Remove(p.Id);
            rig.W.Pieces.Remove(p); // the log is gone: the halves stand in for it a moment
            Sfx.Play("wood_crack", mid, 1f); Sfx.Play("wood_split_axe", mid, 0.9f, 0.9f); LoopSound.Play(LoopSound.LogSplit, mid);
            if (!halfMat) halfMat = Mat("Split half (BUILD-PLAY-1)", new Color(0.62f, 0.5f, 0.34f));
            var halves = new Transform[2];
            for (int k = 0; k < 2; k++)
            {
                var h = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; h.name = "Split half"; Destroy(h.GetComponent<Collider>()); h.GetComponent<Renderer>().sharedMaterial = halfMat;
                h.position = mid + side * (k == 0 ? -r * 0.5f : r * 0.5f); h.rotation = Quaternion.LookRotation(ax, Vector3.up); h.localScale = new Vector3(r, r * 2f, len); halves[k] = h;
            }
            float t0 = Time.time, dur = Mathf.Max(0.05f, settings.splitOpenS);
            while (Time.time - t0 < dur)
            {
                float k = (Time.time - t0) / dur, e = 1f - (1f - k) * (1f - k);
                for (int i = 0; i < 2; i++) { float sgn = i == 0 ? -1f : 1f; halves[i].position = mid + side * sgn * (r * 0.5f + 0.35f * e) + Vector3.up * (-r * 0.4f * e); halves[i].rotation = Quaternion.LookRotation(ax, Vector3.up) * Quaternion.Euler(0f, 0f, sgn * 80f * e); }
                yield return null;
            }
            foreach (var h in halves) if (h) Destroy(h.gameObject);
            // the sticks: stickLenM long, in rows along where the log lay, the two halves' sides
            float sl = Mathf.Min(settings.stickLenM, len); int perRow = Mathf.Max(1, Mathf.FloorToInt(len / sl + 0.01f));
            var start = mid - ax * (len * 0.5f);
            for (int i = 0; i < n; i++)
            {
                int row = i % perRow, lane = i / perRow; float sgn = lane % 2 == 0 ? -1f : 1f;
                var at = start + ax * (sl * (row + 0.5f) + (perRow * sl < len ? (len - perRow * sl) * 0.5f : 0f)) + side * sgn * (0.12f + 0.05f * (lane / 2)) + Vector3.up * (0.03f + 0.03f * (lane / 4));
                var s = rig.W.MakeOf("stick", settings.stickCm, sl, wet, at - ax * (sl * 0.5f), at + ax * (sl * 0.5f));
                rig.W.Pieces.Add(s); rig.PlaceAt(s, at, ax); SticksMade++;
            }
            Splits++; Opening = false;
            rig.Say($"the {name} splits into {n} sticks", settings.wordS * 1.5f); Debug.Log($"BUILDPLAY split: a {name} {len:0.00} m {r * 200f:0} cm -> {n} sticks");
        }

        // ---------------- the stick shave ----------------
        Key ShaveKey => System.Enum.TryParse<Key>(settings.shaveKey, true, out var k) ? k : Key.V;
        public bool StickInHand => (rig.Live != null && rig.Live.Kind == "stick" && !rig.Live.AnyHot) || (inv.Inv.Selected >= 0 && inv.Inv.Slots[inv.Inv.Selected].Id == "stick" && !inv.Inv.Slots[inv.Inv.Selected].Empty);
        void Shave(Keyboard kb)
        {
            bool held = kb != null && kb[ShaveKey].isPressed && !inv.PackShown && StickInHand && rig.Dragged == null;
            if (!held)
            {
                if (shaving && ShaveK < 1f) { ShaveStops++; rig.Say("stopped shaving: the stick is whole", settings.wordS); }
                shaving = false; ShaveK = 0f; return;
            }
            if (!shaving) { shaving = true; ShaveK = 0f; ShaveSound(0.45f); }
            ShaveK += Time.deltaTime / Mathf.Max(0.05f, settings.shaveHoldS);
            chipT -= Time.deltaTime; if (chipT <= 0f) { chipT = 0.07f; Chip(); }
            if (ShaveK < 1f) return;
            // done: one stick used up, the kindling in
            WoodPiece st = null; float wet = 0.1f;
            if (rig.Live != null && rig.Live.Kind == "stick") { st = rig.Live; rig.PutAway(st); rig.W.Pieces.Remove(st); }
            else st = inv.TakeOne("stick") as WoodPiece;
            if (st != null) wet = st.Wet;
            int laid = 0; float kcm = 1f, klen = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == "twig") { kcm = kd.cm; klen = kd.len; }
            for (int i = 0; i < settings.shaveKindling; i++)
            {
                var at = Me + one.Valley.Player.transform.forward * 0.7f + one.Valley.Player.transform.right * (0.15f * (i - 1)) + Vector3.up * 0.2f;
                var d = one.Valley.Player.transform.right * (klen * 0.5f);
                var tw = rig.W.MakeOf("twig", kcm, klen, wet, at - d, at + d);
                if (inv.Inv.Add("kindling", tw) < 0) { rig.W.Pieces.Add(tw); rig.PlaceAt(tw, at, one.Valley.Player.transform.right); laid++; }
                KindlingMade++;
            }
            Shaves++; ShaveSound(0.7f); LoopSound.Play(LoopSound.Shave, Hand());
            rig.Say(laid > 0 ? $"the stick shaved into {settings.shaveKindling} kindling ({laid} at your feet: the pack is full)" : $"the stick shaved into {settings.shaveKindling} kindling ({inv.Inv.CountOf("kindling")} in the pack)", settings.wordS);
            ShaveK = 0f; shaving = StickInHand;
            if (shaving) ShaveSound(0.45f); // still holding with another stick: the next one starts
        }
        void ShaveSound(float vol)
        {
            string id = Resources.Load<AudioClip>("Sfx/shave") || Resources.Load<AudioClip>("Sfx/shave_01") ? "shave" : settings.shaveFallbackSfx;
            Sfx.Play(id, Hand(), vol, id == "shave" ? 1f : 1.35f);
        }
        void Chip()
        {
            if (!chipMat) chipMat = Mat("Shaving (BUILD-PLAY-1)", new Color(0.86f, 0.76f, 0.58f));
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; c.name = "Shaving"; Destroy(c.GetComponent<Collider>()); c.GetComponent<Renderer>().sharedMaterial = chipMat;
            c.position = Hand(); c.localScale = new Vector3(0.035f, 0.004f, 0.02f); c.rotation = Random.rotation;
            var f = one.Valley.Player.transform; chips.Add((c, f.forward * Random.Range(0.2f, 0.6f) + f.right * Random.Range(-0.4f, 0.4f) + Vector3.up * Random.Range(0.3f, 0.9f), Time.time + 0.9f));
        }
        void Chips()
        {
            for (int i = chips.Count - 1; i >= 0; i--)
            {
                var (t, v, until) = chips[i]; if (!t || Time.time > until) { if (t) Destroy(t.gameObject); chips.RemoveAt(i); continue; }
                v += Vector3.down * 9.8f * Time.deltaTime; t.position += v * Time.deltaTime; t.Rotate(400f * Time.deltaTime, 230f * Time.deltaTime, 0f); chips[i] = (t, v, until);
            }
        }

        // ---------------- each frame: the end mark and the hint ----------------
        void Update()
        {
            if (!Ready()) return;
            var kb = Keyboard.current;
            Shave(kb); Chips(); JoinBundles();
            EndAimed = null; Hint = "";
            if (craft && craft.AxeInHand && !Opening)
            {
                var p = axe ? axe.OnPiece : null; if (p == null) p = rig.Aimed;
                if (Splittable(p))
                {
                    Along(p, rig.AimPoint, out float d, out bool nearA);
                    if (d <= settings.splitEndM) { EndAimed = p; EndAt = rig.AimPoint; int left = StrikesOf(p) - Progress(p); Hint = Progress(p) > 0 ? $"strike the end: SPLIT into {SticksOf(p)} sticks" : $"strike the end: SPLIT into {SticksOf(p)} sticks ({left} strike{(left == 1 ? "" : "s")})"; }
                    else Hint = "strike: cut across (aim at an END to split it)";
                }
            }
            else if (StickInHand && !inv.PackShown) Hint = $"hold {settings.shaveKey}: shave into {settings.shaveKindling} kindling";
        }
        // ---------------- the split guide (the director 12-18: no ring at the end; a thin line along the log where it will split,
        // in the cut guide's own materials; WoodAxe's cut-across guide on that log is hidden while the end is aimed). DEBT (Lead 12-18):
        // WoodAxe's aim materials and its piece marks are read by reflection; replace with an accessor at the merge.
        public bool LineShown { get; private set; }
        Transform line, lineX; Material lineMat, lineXMat; bool reflTried;
        System.Reflection.FieldInfo fMarks, fAimMat, fAimX, fRoot;
        void Reflect()
        {
            if (reflTried) return; reflTried = true; var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            fMarks = typeof(WoodAxe).GetField("pieceMarks", bf); fAimMat = typeof(WoodAxe).GetField("aimMat", bf); fAimX = typeof(WoodAxe).GetField("aimXray", bf);
            var mt = typeof(WoodAxe).GetNestedType("Mark", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public); fRoot = mt?.GetField("Root");
            if (fMarks == null || fAimMat == null || fRoot == null) Debug.LogWarning("BUILDPLAY split line: WoodAxe's marks were not found by reflection (the debt: give WoodAxe an accessor)");
        }
        void HideAxeMark(WoodPiece p)
        {
            if (!axe || fMarks == null || fRoot == null) return;
            if (fMarks.GetValue(axe) is System.Collections.IDictionary d && d.Contains(p.Id) && fRoot.GetValue(d[p.Id]) is Transform t && t) t.gameObject.SetActive(false);
        }
        Transform Bar(string n, Material m) { var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = n; Destroy(t.GetComponent<Collider>()); var r = t.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return t; }
        void SplitLine()
        {
            LineShown = false;
            if (EndAimed == null) { if (line) { line.gameObject.SetActive(false); lineX.gameObject.SetActive(false); } return; }
            Reflect(); var p = EndAimed; HideAxeMark(p);
            if (!line)
            {
                lineMat = axe && fAimMat != null ? fAimMat.GetValue(axe) as Material : null; lineXMat = axe && fAimX != null ? fAimX.GetValue(axe) as Material : null;
                if (!lineMat) lineMat = Mat("Split guide (BUILD-PLAY-1)", new Color(1f, 0.85f, 0.3f)); if (!lineXMat) lineXMat = lineMat;
                line = Bar("Split guide (BUILD-PLAY-1)", lineMat); lineX = Bar("Split guide, seen through (BUILD-PLAY-1)", lineXMat);
            }
            Along(p, EndAt, out _, out bool nearA); var e0 = nearA ? p.A : p.B; var dir = ((nearA ? p.B : p.A) - e0).normalized;
            float len = p.Len, w = (axe ? axe.aimWidthM : 0.045f) * 0.45f, up = WoodFireRig.VisR(p) + (axe ? axe.aimOffM : 0.015f) * 0.3f;
            var rot = Quaternion.LookRotation(dir, Mathf.Abs(dir.y) > 0.95f ? Vector3.forward : Vector3.up);
            foreach (var t in new[] { line, lineX }) { t.gameObject.SetActive(true); t.position = e0 + dir * (len * 0.5f) + Vector3.up * up; t.rotation = rot; t.localScale = new Vector3(w, 0.004f, len * 0.98f); }
            LineShown = true;
        }

        // ---------------- the kindling handful (the director 12-18): a small bundle of rods drawn round each kindling item, on the
        // ground and in the hand, while it is cold (burning, the rig's own wood look takes it: the glow and the char)
        readonly Dictionary<int, Transform> bundles = new Dictionary<int, Transform>(); readonly HashSet<int> seenB = new HashSet<int>();
        Mesh bundleMesh; Material bundleMat;
        Mesh BundleMesh()
        {
            // 1 + 8 rods round a unit radius bundle along z (-0.5..0.5 m, each a little longer or shorter); the outer ring covers r = 1
            var v = new List<Vector3>(); var tri = new List<int>(); var rnd = new System.Random(7);
            void Rod(Vector2 c, float r, float z0, float z1)
            {
                int b = v.Count, n = 6;
                for (int k = 0; k < n; k++) { float a = k * Mathf.PI * 2f / n; var o = new Vector3(c.x + Mathf.Cos(a) * r, c.y + Mathf.Sin(a) * r, 0f); v.Add(o + Vector3.forward * z0); v.Add(o + Vector3.forward * z1); }
                for (int k = 0; k < n; k++) { int a = b + 2 * k, c2 = b + 2 * ((k + 1) % n); tri.AddRange(new[] { a, c2, a + 1, c2, c2 + 1, a + 1 }); }
                int e0 = v.Count; v.Add(new Vector3(c.x, c.y, z0)); int e1 = v.Count; v.Add(new Vector3(c.x, c.y, z1));
                for (int k = 0; k < n; k++) { int a = b + 2 * k, c2 = b + 2 * ((k + 1) % n); tri.AddRange(new[] { e0, c2, a, e1, a + 1, c2 + 1 }); }
            }
            float J() => (float)rnd.NextDouble();
            Rod(Vector2.zero, 0.45f, -0.5f, 0.5f);
            for (int i = 0; i < 8; i++) { float a = (i + 0.3f * J()) * Mathf.PI * 2f / 8f; Rod(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.8f, 0.4f, -0.5f + 0.06f * J() - 0.03f, 0.5f - 0.06f * J() + 0.03f); }
            var m = new Mesh { name = "kindling bundle (BUILD-PLAY-1)" }; m.SetVertices(v); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
        void Bundles()
        {
            seenB.Clear();
            foreach (var p in rig.W.Pieces)
            {
                if ((p.Kind != "twig" && !BundleN.ContainsKey(p.Id)) || p.AnyHot || p.AllAsh) continue;
                if (!bundles.TryGetValue(p.Id, out var t) || !t)
                {
                    if (!bundleMesh) bundleMesh = BundleMesh(); if (!bundleMat) bundleMat = Mat("Kindling bundle (BUILD-PLAY-1)", new Color(0.66f, 0.55f, 0.4f));
                    var go = new GameObject("Kindling bundle " + p.Id); go.AddComponent<MeshFilter>().sharedMesh = bundleMesh; go.AddComponent<MeshRenderer>().sharedMaterial = bundleMat; t = go.transform; bundles[p.Id] = t;
                }
                seenB.Add(p.Id); var ax = p.B - p.A; float r = WoodFireRig.VisR(p);
                t.SetPositionAndRotation(p.Mid, Quaternion.LookRotation(ax.sqrMagnitude > 1e-8f ? ax : Vector3.forward, Mathf.Abs(ax.normalized.y) > 0.95f ? Vector3.forward : Vector3.up));
                t.localScale = new Vector3(r, r, Mathf.Max(0.05f, ax.magnitude));
            }
            if (bundles.Count > seenB.Count) { var drop = new List<int>(); foreach (var kv in bundles) if (!seenB.Contains(kv.Key)) drop.Add(kv.Key); foreach (var id in drop) { if (bundles[id]) Destroy(bundles[id].gameObject); bundles.Remove(id); } }
        }
        public int BundlesShown => bundles.Count;
        void LateUpdate() { if (!Ready()) return; SplitLine(); Bundles(); }

        // ---------------- the stick bundle in the fire (BUILD-PLAY-1 note 4, the director 12-18; measured first: 50 loose sticks
        // burning = 150 burning segments, the fire model 15 ms a step and 50 bodies). Loose sticks lying in a burning hearth become ONE
        // piece: a stick's thickness (so it catches, flames and burns down like a stick), its segments carrying the sum of their kg,
        // water and snow (the fire's power is the sum: Kw goes with the kg at one thickness), the hottest state of what went in.
        // Each join makes the piece anew (a fresh body with the bundle's radius). Out of the fire it stays a bundle (it lies as one).
        public readonly Dictionary<int, int> BundleN = new Dictionary<int, int>(); // piece id -> sticks in it
        public int BundleOf(WoodPiece p) => p != null && BundleN.TryGetValue(p.Id, out int n) ? n : p != null && p.Kind == "stick" ? 1 : 0;
        public int Bundled; float bundleT;
        readonly List<WoodPiece> inHearth = new List<WoodPiece>();
        bool Loose(WoodPiece p) => p.Kind == "stick" && !p.Held && !p.Carried && !p.Fixed && p != rig.Dragged && p != rig.Live && !p.AllAsh && !rig.Hands.Contains(p);
        void JoinBundles()
        {
            if (!settings.stickBundles || (bundleT -= Time.deltaTime) > 0f) return; bundleT = 0.25f;
            foreach (var g in rig.W.Groups)
            {
                if (g.Held || g.Burning == 0) continue;
                float reach = Mathf.Max(settings.bundleHearthM, g.Radius); inHearth.Clear();
                foreach (var p in rig.W.Pieces) if (Loose(p)) { var d = p.Mid - g.At; if (new Vector2(d.x, d.z).magnitude <= reach && Mathf.Abs(d.y) < 1f) inHearth.Add(p); }
                int keep = Mathf.Max(1, settings.bundlesPerFire); if (inHearth.Count <= keep) continue;
                // the pieces shared out over `keep` bundles (the biggest first, each to the lightest bundle): the bundles feed each other
                inHearth.Sort((a, b) => BundleOf(b).CompareTo(BundleOf(a)));
                var buckets = new List<List<WoodPiece>>(); var sums = new List<int>();
                foreach (var p in inHearth)
                {
                    if (buckets.Count < keep) { buckets.Add(new List<WoodPiece> { p }); sums.Add(BundleOf(p)); continue; }
                    int lo = 0; for (int b = 1; b < sums.Count; b++) if (sums[b] < sums[lo]) lo = b; buckets[lo].Add(p); sums[lo] += BundleOf(p);
                }
                int joined = 0; foreach (var bk in buckets) if (bk.Count > 1) { Join(bk); joined += bk.Count - 1; }
                Bundled += joined; Debug.Log($"BUILDPLAY bundle: {inHearth.Count} pieces in the fire -> {buckets.Count} bundles of {string.Join(", ", sums)} sticks");
                return; // the groups list changes with the pieces: one join a tick
            }
        }
        void Join(List<WoodPiece> parts)
        {
            WoodPiece host = parts[0]; int n = 0; float kg = 0f, kg0 = 0f, water = 0f, snow = 0f, heat = 0f; var st = SegState.Cold; bool canCatch = false;
            foreach (var p in parts)
            {
                n += BundleOf(p);
                foreach (var sg in p.S) { kg += sg.Kg; kg0 += sg.Kg0; water += sg.Water; snow += sg.SnowKg; if (sg.S != SegState.Ash) { heat = Mathf.Max(heat, sg.Heat); canCatch |= sg.CanCatch; if (Hotter(sg.S, st)) st = sg.S; } }
            }
            // the new piece: the host's place and length, a stick's thickness, the sum spread over its segments
            var np = rig.W.MakeOf("stick", host.Cm, host.Len, 0f, host.A, host.B); int k = np.S.Length;
            for (int i = 0; i < k; i++) { var s = np.S[i]; s.Kg = kg / k; s.Kg0 = Mathf.Max(kg0, kg) / k; s.Water = water / k; s.SnowKg = snow / k; s.Heat = heat; s.CanCatch = canCatch; s.S = st; if (st == SegState.Burning) s.Charred = true; np.S[i] = s; }
            foreach (var p in parts) { rig.W.Pieces.Remove(p); BundleN.Remove(p.Id); }
            rig.W.Pieces.Add(np); BundleN[np.Id] = n;
            var dir = host.B - host.A; dir.y = 0f; rig.PlaceAt(np, host.Mid, dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.forward);
        }
        static bool Hotter(SegState a, SegState b) => Rank(a) > Rank(b);
        static int Rank(SegState s) => s == SegState.Burning ? 2 : s == SegState.Ember ? 1 : 0;
        static Material Mat(string name, Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); return m; }
        void OnDestroy() { foreach (var c in cracks.Values) if (c) Destroy(c.gameObject); foreach (var ch in chips) if (ch.t) Destroy(ch.t.gameObject); if (line) Destroy(line.gameObject); if (lineX) Destroy(lineX.gameObject); foreach (var b in bundles.Values) if (b) Destroy(b.gameObject); if (bundleMesh) Destroy(bundleMesh); }
    }
}
