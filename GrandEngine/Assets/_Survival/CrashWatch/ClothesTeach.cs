using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CLOTHES-CRAFT-1 (Lead 12-24, after the director's sleeper play): the first craft is the clothes that make the day free. This shows
    // him the way in the world, one step at a time, and changes no rule and no number of the cold:
    //   1 a strip of dull ochre cloth lies on each dead crewman who still holds cloth, gone when it is taken
    //   2 with enough cloth, the bench's ghost stands by the hull fire (he may move it: Tab, BENCH)
    //   3 while the ghost wants wood, the nearest dead tree that fits wears the same cloth
    // What he has and still needs goes into Core.CraftAsk for the HUD (Coder 6). The row drawn here is a stand-in, shown only while the
    // test panel (full stop) is open. Ochre, not white (the Watcher's light) and not red (hurt).
    public sealed class ClothesTeach : MonoBehaviour
    {
        public static ClothesTeach I { get; private set; }
        // STAND-IN numbers, mine: how big the marks are and how near the fire the ghost stands. None of them is a balance number
        public static float StripM = 0.5f, TreeTailM = 1.2f, BenchNearM = 3f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; StripM = 0.5f; TreeTailM = 1.2f; BenchNearM = 3f; }

        CrashWatchRig r; CrashWatchSearch se; CrashWatchPanel panel; OneRig one; LoopCraft craft; WoodAxe axe; WoodFireRig fire; Material ochre; bool loaded;
        readonly Dictionary<CrashWatchSearch.Spot, Transform> strips = new Dictionary<CrashWatchSearch.Spot, Transform>();
        public int Strips => strips.Count; public Vector3 OfferedAt { get; private set; } public bool Offered { get; private set; } public string OfferNote { get; private set; } = "";
        public WoodAxe.Standing Tree { get; private set; } Transform treeStrip; Vector3 treeWas; bool hadTree; float treeT = -9f, offerT = -9f, quiet; string mine = "", seen = ""; int last = -1;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; foreach (var t in strips.Values) if (t) Destroy(t.gameObject); if (treeStrip) Destroy(treeStrip.gameObject); if (ochre) Destroy(ochre); CraftAsk.Reset(); }

        void Update()
        {
            if (!r) { r = GetComponent<CrashWatchRig>(); one = FindAnyObjectByType<OneRig>(); craft = FindAnyObjectByType<LoopCraft>(); axe = FindAnyObjectByType<WoodAxe>(); fire = FindAnyObjectByType<WoodFireRig>(); }
            se = CrashWatchSearch.I; var fd = FrozenDead.I;
            if (!r || !se || !se.Laid || !fd || !fd.settings || !fd.settings.frozen.on || !craft || !craft.settings || !axe || !fire || !one || one.Valley == null || !one.Valley.Player) return;
            if (!loaded) { loaded = true; Load(fd); }
            int have = fd.ClothHave, price = fd.ClothPrice; var b = craft.TheBench; bool set = b != null && !craft.PlacingBench;
            Marks();
            bool enough = !FrozenDead.ClothesOn && have >= price;
            if (enough && b == null && !craft.PlacingBench && Time.time - offerT > 1f) { offerT = Time.time; Offer(); b = craft.TheBench; set = b != null; }
            TreeMark(!FrozenDead.ClothesOn && enough && set && !b.Built && !craft.SticksBench, b);
            Fill(fd, have, price, b, set, enough);
        }

        // ---------------- 1: the cloth on the dead ----------------
        Material Ochre() { if (!ochre) { ochre = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "cloth strip (grey-box)" }; ochre.SetColor("_BaseColor", new Color(0.50f, 0.36f, 0.12f)); ochre.SetFloat("_Smoothness", 0.05f); } return ochre; }
        GameObject Box(Transform parent, Vector3 at, Quaternion rot, Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.transform.SetParent(parent, false); g.transform.SetPositionAndRotation(at, rot); g.transform.localScale = size; g.GetComponent<MeshRenderer>().sharedMaterial = Ochre(); return g;
        }
        static bool Cloth(CrashWatchSearch.Spot s) { foreach (var x in s.Left) if (x.word == "cloth" && x.n > 0) return true; return false; }
        void Marks()
        {
            foreach (var s in se.Spots)
            {
                bool want = s.Root && Cloth(s) && !FrozenDead.ClothesOn; strips.TryGetValue(s, out var t);
                if (want && !t) strips[s] = Strip(s); else if (!want && strips.ContainsKey(s)) { if (t) Destroy(t.gameObject); strips.Remove(s); }
            }
        }
        Transform Strip(CrashWatchSearch.Spot s)
        {
            var bd = new Bounds(s.At, Vector3.zero); bool any = false; foreach (var q in s.Look) if (q) { if (any) bd.Encapsulate(q.bounds); else { bd = q.bounds; any = true; } }
            var root = new GameObject("cloth strip (CLOTHES-CRAFT-1)").transform; root.SetParent(s.Root, true); var yaw = Quaternion.Euler(0f, s.Root.eulerAngles.y + 35f, 0f);
            // a folded piece on him and one end hanging down the side towards the open
            var top = new Vector3(bd.center.x, bd.max.y + 0.015f, bd.center.z);
            Box(root, top, yaw, new Vector3(StripM * 0.6f, 0.03f, StripM * 0.45f));
            Box(root, top + yaw * new Vector3(StripM * 0.38f, -StripM * 0.22f, 0f), yaw * Quaternion.Euler(0f, 0f, -68f), new Vector3(StripM * 0.55f, 0.02f, StripM * 0.4f));
            return root;
        }

        // ---------------- 2: the bench's ghost by the fire ----------------
        void Offer()
        {
            var me = one.Valley.Player.transform.position; var f = r.SpawnAt; float fb = 1e9f;
            if (r.HullNightLaid) f = r.HullFireAt; else foreach (var q in r.FirePoints) { float d = Flat(q - r.SpawnAt).magnitude; if (d < fb) { fb = d; f = q; } }
            Vector3 best = Vector3.zero; float bestC = 1e9f, yaw = 0f;
            for (float m = BenchNearM; m <= BenchNearM + 7f; m += 0.5f)
                for (int a = 0; a < 24; a++)
                {
                    var dir = Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward; var p = f + dir * m; p.y = r.GroundY(p.x, p.z); var turn = Quaternion.LookRotation(dir);
                    float c = m + Flat(p - me).magnitude * 0.05f; if (c >= bestC || Mathf.Abs(p.y - r.GroundY(r.SpawnAt.x, r.SpawnAt.z)) > 1.5f) continue;
                    if (Physics.Raycast(p + Vector3.up * 0.4f, Vector3.up, 30f, ~0, QueryTriggerInteraction.Ignore)) continue; // open sky: never inside the hull
                    if (Physics.CheckBox(p + Vector3.up * 0.75f, new Vector3(1.4f, 0.45f, 0.9f), turn, ~0, QueryTriggerInteraction.Ignore)) continue;
                    float lo = 1e9f, hi = -1e9f; foreach (var o in new[] { new Vector3(0.8f, 0f, 0.3f), new Vector3(-0.8f, 0f, 0.3f), new Vector3(0.8f, 0f, -0.3f), new Vector3(-0.8f, 0f, -0.3f) }) { var q = p + turn * o; float h = r.GroundY(q.x, q.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                    if (hi - lo > 0.35f) continue; bool near = false; foreach (var q in r.FirePoints) near |= Flat(q - p).magnitude < 2f; foreach (var s in se.Spots) near |= Flat(s.At - p).magnitude < 1.5f; if (r.HullNightLaid) near |= Flat(r.PileAt - p).magnitude < 1.5f; if (near) continue;
                    best = p; bestC = c; yaw = turn.eulerAngles.y;
                }
            if (bestC > 1e8f) { OfferNote = "no clear open place near the fire"; return; }
            if (!craft.OfferBench(best, yaw)) return;
            Offered = true; OfferedAt = best; OfferNote = $"{Flat(best - f).magnitude:0.0} m from the fire, {Flat(best - r.SpawnAt).magnitude:0.0} m from the wake spot";
            Say($"enough cloth for warm clothes: the bench by the fire needs {craft.BenchNeed} {(craft.SticksBench ? "sticks" : "pieces of thin dead wood")}", 6f);
        }

        // ---------------- 3: the tree that fits ----------------
        void TreeMark(bool want, LoopCraft.Bench b)
        {
            bool stands = Tree != null && Tree.Go && !Tree.Falling && axe.Trees.Contains(Tree);
            if (!want || !stands) { if (Tree != null && want) { treeWas = Tree.At; hadTree = true; } if (treeStrip) Destroy(treeStrip.gameObject); treeStrip = null; Tree = null; }
            craft.GuideAway = want && (Tree != null || hadTree); craft.GuideAt = Tree != null ? Tree.At : treeWas;
            if (!want) { hadTree = false; return; }
            if (Tree != null || Time.time - treeT < 1f) return; treeT = Time.time;
            var cm = craft.settings.benchPieceCm; float len = craft.settings.benchPieceMinLenM;
            if (hadTree) foreach (var p in fire.W.Pieces) if (Flat(p.Mid - treeWas).magnitude < 10f && p.Cm >= cm.x && p.Cm <= cm.y && p.Len >= len && !p.AnyHot) return; // the felled one still has wood for it
            WoodAxe.Standing best = null; float bc = 1e9f;
            foreach (var t in axe.Trees) { if (t == null || t.Falling || t.Burnt || !t.Go || t.ButtCm < cm.x || t.ButtCm > cm.y) continue; float c = Flat(t.At - b.At).magnitude + t.Need * 2f; if (c < bc) { bc = c; best = t; } }
            if (best == null) return; Tree = best;
            treeStrip = new GameObject("cloth on the tree (CLOTHES-CRAFT-1)").transform; float rad = best.ButtCm * 0.005f + 0.02f; var to = Flat(b.At - best.At).normalized; var rot = Quaternion.LookRotation(to); var mid = best.At + Vector3.up * 1.7f;
            Box(treeStrip, mid, rot, new Vector3(rad * 2.6f, 0.22f, rad * 2.6f)); Box(treeStrip, mid + to * (rad * 1.4f) + rot * new Vector3(rad, -TreeTailM * 0.45f, 0f), rot * Quaternion.Euler(-6f, 0f, 5f), new Vector3(0.24f, TreeTailM, 0.02f));
        }

        // ---------------- the values, and the short line where he looks ----------------
        void Say(string s, float sec) { if (fire) { mine = s; fire.Say(s, sec); } }
        void Fill(FrozenDead fd, int have, int price, LoopCraft.Bench b, bool set, bool enough)
        {
            var N = CraftAsk.Needs; N.Clear(); int coat = FrozenDead.CoatC > 0f ? 1 : 0; CraftAsk.Makes = "clothes"; CraftAsk.Done = FrozenDead.ClothesOn;
            CraftAsk.Open = !FrozenDead.ClothesOn && have > 0;
            if (coat > 0 || have < price) N.Add(new CraftAsk.Need { Id = "coat", Have = coat, Want = 1 }); // six cloth do without it: then it is not asked
            N.Add(new CraftAsk.Need { Id = "scrap", Have = have, Want = coat > 0 || have < price ? fd.settings.frozen.scrapsForClothes : price });
            CraftAsk.Bench = set; CraftAsk.BenchBuilt = set && b.Built; CraftAsk.BenchAt = set ? b.At : Vector3.zero;
            CraftAsk.Wood = new CraftAsk.Need { Id = craft.SticksBench ? "stick" : "deadwood", Have = set ? b.Filled : 0, Want = craft.BenchNeed };
            int sum = have + coat * 100 + (set ? b.Filled * 1000 + (b.Built ? 100000 : 0) + 200000 : 0) + (FrozenDead.ClothesOn ? 1000000 : 0); if (sum != last) { last = sum; CraftAsk.ChangedAt = Time.time; }
            // the next step: the nearest dead man with cloth, the tree (or the ghost once wood is about), the built bench
            CraftAsk.Next = false;
            if (CraftAsk.Open)
            {
                if (set && (b.Built || Tree == null)) { CraftAsk.Next = true; CraftAsk.NextAt = b.At; }
                else if (Tree != null) { CraftAsk.Next = true; CraftAsk.NextAt = Tree.At; }
                else { float bd = 1e9f; var me = one.Valley.Player.transform.position; foreach (var s in strips.Keys) { float d = Flat(s.At - me).magnitude; if (d < bd) { bd = d; CraftAsk.Next = true; CraftAsk.NextAt = s.At; } } }
            }
            // the act under his aim
            CraftAsk.Verb = false; CraftAsk.Hold = 0f; string line = "";
            void V(string word, Vector3 at, float hold = 0f) { CraftAsk.Verb = true; CraftAsk.Key = "F"; CraftAsk.Word = word; CraftAsk.VerbAt = at; CraftAsk.Hold = hold; }
            if (se.Aimed != null) { V("search", se.Aimed.At, Mathf.Clamp01(se.HoldT / Mathf.Max(0.01f, r.S.searchHoldS))); if (Cloth(se.Aimed)) CraftAsk.LookedAt = Time.time; }
            else if (fd.Aimed != null) { V("search", fd.Aimed.At + Vector3.up * 0.3f, Mathf.Clamp01(fd.SearchT / Mathf.Max(0.01f, fd.settings.frozen.searchHoldS))); CraftAsk.LookedAt = Time.time; }
            else if (set && !FrozenDead.ClothesOn && !craft.ListShown && craft.BenchAimed())
            {
                CraftAsk.LookedAt = Time.time; var at = b.At + Vector3.up * 0.5f; bool wood = fire.Live != null || fire.Hands.Count > 0;
                if (b.Built) { if (enough) { V("make the warm clothes", at); line = "F: make the warm clothes"; } }
                else { if (wood) V("lay the wood", at); line = $"the bench: {(craft.SticksBench ? "sticks" : "thin dead wood")} {b.Filled} / {craft.BenchNeed}{(wood ? ", F lays it" : "")}"; }
            }
            if (fire.LastSay != seen) { seen = fire.LastSay; if (seen != mine) quiet = Time.time + 2.5f; } // another line (a refusal, a find) stays up first
            if (line.Length > 0 && Time.time > quiet) { Say(line, 0.3f); seen = line; }
        }

        // ---------------- the test panel only ----------------
        static bool Keeps => !Application.isBatchMode && string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("GE_PLAYLOG_TEST")); // a gate never reads or writes the director's own numbers
        void Load(FrozenDead fd) { if (!Keeps) return; var z = fd.settings.frozen; coat0 = z.scrapsForClothes; none0 = z.scrapsNoCoat; z.scrapsForClothes = PlayerPrefs.GetInt("clothes1.coat", coat0); z.scrapsNoCoat = PlayerPrefs.GetInt("clothes1.none", none0); StripM = PlayerPrefs.GetFloat("clothes1.strip", StripM); TreeTailM = PlayerPrefs.GetFloat("clothes1.tail", TreeTailM); BenchNearM = PlayerPrefs.GetFloat("clothes1.bench", BenchNearM); }
        int coat0 = -1, none0; GUIStyle st;
        void OnDisable() { var fd = FrozenDead.I; if (coat0 >= 0 && fd && fd.settings) { fd.settings.frozen.scrapsForClothes = coat0; fd.settings.frozen.scrapsNoCoat = none0; } coat0 = -1; loaded = false; } // the asset goes back as it was
        float Row(ref float y, string name, float v, float lo, float hi, float step, string key, bool whole)
        {
            GUI.Label(new Rect(20f, y, 250f, 24f), name, st); float n = Mathf.Round(GUI.HorizontalSlider(new Rect(275f, y + 8f, 150f, 20f), v, lo, hi) / step) * step; GUI.Label(new Rect(435f, y, 60f, 24f), n.ToString(whole ? "0" : "0.0"), st); y += 26f;
            if (Mathf.Abs(n - v) > 1e-4f && Keeps) { if (whole) PlayerPrefs.SetInt(key, Mathf.RoundToInt(n)); else PlayerPrefs.SetFloat(key, n); }
            return n;
        }
        void OnGUI()
        {
            if (!panel) panel = FindAnyObjectByType<CrashWatchPanel>(); if (!panel || !panel.Open || !loaded || !FrozenDead.I) return;
            if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; var z = FrozenDead.I.settings.frozen; float y = 180f; GUI.Box(new Rect(12f, y - 6f, 500f, 196f), GUIContent.none);
            string row = CraftAsk.Done ? "warm clothes: made" : !CraftAsk.Open ? "warm clothes: no cloth yet" : "warm clothes: " + string.Join("   ", CraftAsk.Needs.ConvertAll(n => $"{n.Id} {n.Have}/{n.Want}")) + (CraftAsk.Bench && !CraftAsk.BenchBuilt ? $"   {CraftAsk.Wood.Id} {CraftAsk.Wood.Have}/{CraftAsk.Wood.Want}" : CraftAsk.BenchBuilt ? "   bench" : "");
            GUI.Label(new Rect(20f, y, 480f, 24f), "STAND-IN  " + row, st); y += 28f;
            z.scrapsForClothes = Mathf.RoundToInt(Row(ref y, "cloth for the clothes, coat worn", z.scrapsForClothes, 1f, 8f, 1f, "clothes1.coat", true)); z.scrapsNoCoat = Mathf.RoundToInt(Row(ref y, "cloth for the clothes, no coat", z.scrapsNoCoat, 1f, 12f, 1f, "clothes1.none", true));
            float s0 = StripM, t0 = TreeTailM; StripM = Row(ref y, "cloth on the dead, m", StripM, 0.1f, 1.5f, 0.1f, "clothes1.strip", false); TreeTailM = Row(ref y, "cloth on the tree, m", TreeTailM, 0.2f, 4f, 0.1f, "clothes1.tail", false); BenchNearM = Row(ref y, "bench ghost from the fire, m", BenchNearM, 2f, 10f, 0.5f, "clothes1.bench", false);
            if (s0 != StripM) { foreach (var t in strips.Values) if (t) Destroy(t.gameObject); strips.Clear(); } if (t0 != TreeTailM) { if (treeStrip) Destroy(treeStrip.gameObject); treeStrip = null; Tree = null; treeT = -9f; hadTree = false; }
        }
    }
}
