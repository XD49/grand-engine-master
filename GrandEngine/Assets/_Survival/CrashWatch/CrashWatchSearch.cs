using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-18 (Lead 12-23): the wreck can be searched. Dead crew, lockers and kit bags at the Level Designer's places: aim at one
    // within reach and hold F (the frozen soldier's 1.5 s). What each holds comes from ONE table, CrashWatchSettings.finds (the ammo
    // cases are rows of the same table; a case is a tap of F and is laid by the patrol). The things only enter the pack: what a
    // tin, a flare or a blanket DOES is not built. CW-20 (12-23): one injector in the wreck and more on the frozen soldiers, all placed by
    // the seed; the coat is worn at once; what does not fit (places, weight, two injectors) stays where it lies. Art's grey models (CrashField v01_grey, approved).
    [DefaultExecutionOrder(-490)] // before the Loop's inventory reads F
    public sealed class CrashWatchSearch : MonoBehaviour
    {
        public static CrashWatchSearch I { get; private set; }
        CrashWatchRig r; CrashWatchSettings S => r.S;
        OneRig one; WoodFireRig fire; LoopInventory inv;
        public sealed class Spot { public CrashWatchSettings.Find Row; public Transform Root; public Vector3 At; public bool Searched; public Renderer[] Look; public List<(string word, int n)> Left = new List<(string, int)>(); public string Got = "", Holds = ""; public float MovedM; public int Begun; /* LOOK-AT-1: holds of F begun on it */ public string Word; /* THAW-1: its own word, else the model's */ }
        public readonly List<Spot> Spots = new List<Spot>();
        public Spot Aimed { get; private set; }
        public float HoldT { get; private set; }
        public int Searches { get; private set; }
        public int MarkersHidden { get; private set; }
        public string LastSaid { get; private set; } = "";
        public string Note { get; private set; } = "";
        Material mat, done; System.Func<bool> fPrev; bool fHooked; int tookAt = -1; int tookFrame { get => tookAt; set { tookAt = value; LoopInventory.FActedFrame = value; } } bool needUp, laid, moving; float beganAt;

        public static void Lay(CrashWatchRig rig)
        {
            var s = rig.GetComponent<CrashWatchSearch>();
            bool want = rig.S && rig.S.searchOn && !CrashWatchPatrol.ProbeOff && rig.CrashLaid;
            if (!want) { if (s) Destroy(s); return; }
            if (!s) s = rig.gameObject.AddComponent<CrashWatchSearch>();
            s.r = rig; s.Begin();
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float G(float x, float z) => r.T.Ground != null && r.T.Ground.Contains(x, z) ? r.T.Ground.SurfaceHeight(x, z) : r.T.Gen.Height(x, z);

        public static string ModelOf(CrashWatchSettings.FindModel m) => m == CrashWatchSettings.FindModel.CrewSlumped ? "CF_Crewman_Slumped" : m == CrashWatchSettings.FindModel.CrewSide ? "CF_Crewman_Side"
            : m == CrashWatchSettings.FindModel.LockerStanding ? "CF_Locker_Standing" : m == CrashWatchSettings.FindModel.LockerDown ? "CF_Locker_Down" : m == CrashWatchSettings.FindModel.KitBag ? "CF_KitBag" : "CF_AmmoCase_Closed";
        public static string WordOf(CrashWatchSettings.FindModel m) => m == CrashWatchSettings.FindModel.CrewSlumped || m == CrashWatchSettings.FindModel.CrewSide ? "a dead crewman"
            : m == CrashWatchSettings.FindModel.LockerStanding || m == CrashWatchSettings.FindModel.LockerDown ? "a locker" : m == CrashWatchSettings.FindModel.KitBag ? "a kit bag" : "an ammo case";
        // "coat", "matches x2, cloth": the table's own words
        public static List<(string word, int n)> Parse(string holds)
        {
            var list = new List<(string, int)>(); if (string.IsNullOrWhiteSpace(holds)) return list;
            foreach (var raw in holds.Split(','))
            {
                string w = raw.Trim().ToLowerInvariant(); if (w.Length == 0) continue; int n = 1; int x = w.LastIndexOf(" x");
                if (x > 0 && int.TryParse(w.Substring(x + 2), out int k)) { n = Mathf.Max(1, k); w = w.Substring(0, x).Trim(); }
                list.Add((w, n));
            }
            return list;
        }
        // CW-20: the pack's own rule beside its places (the weight limit): may one more of this kind go in? Null = no such rule in this world
        public static System.Func<GE.Survival.Inventory.Inventory, string, bool> PackTakes;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; PackTakes = null; }
        static CrashWatchSettings Set => CrashWatchRig.I ? CrashWatchRig.I.S : null;
        static string Name(string w) => w == "bar" ? "ration bar" : w == "officer" ? "officer's ration" : w.Replace('_', ' ');
        public static string WordOf(Spot s) => s.Word ?? WordOf(s.Row.model);
        // gives what fits; what does not fit stays in the list. Words the game knows: magazine (the rifle's spare), matches, cloth (the
        // frozen soldier's cloth scrap). Any other word enters the pack under its own name and does nothing yet
        public static string Give(List<(string word, int n)> left, LoopInventory inv, LoopGun gun, out int got)
        {
            got = 0; var said = new List<string>();
            for (int i = 0; i < left.Count; i++)
            {
                var (w, n) = left[i]; int g = 0;
                if (w == "magazine" || w == "magazines") { var pat = CrashWatchPatrol.I; if (pat) g = pat.AddMags(n, Set ? Set.spareMagsMax : 6); } // ONE-WORLD-1: into the pack; a tap tops it up to the top-up number
                else if (w == "coat" && !WearRule.ByHand && !FrozenDead.ClothesOn && FrozenDead.CoatC <= 0f && FrozenDead.I && Set) { FrozenDead.CoatC = Set.coatC; g = 1; said.Add($"a coat, put on (+{Set.coatC:0} warmer)"); left[i] = (w, n - 1); got++; continue; }
                else if (inv && inv.Inv != null)
                {
                    string id = w == "matches" || w == "match" ? LoopInventory.Match : w == "cloth" ? "scrap" : w;
                    for (int k = 0; k < n; k++) { if (id == "injector" && Set && inv.Inv.CountOf(id) >= Set.injectorsMost) break; if (PackTakes != null && !PackTakes(inv.Inv, id)) break; if (inv.Inv.Add(id, id) < 0) break; g++; }
                }
                if (g > 0 && WearRule.ByHand && WearRow.Of(w) != null) { said.Add($"{Name(w)}: {WearRule.How}"); got += g; }
                else if (g > 0) { said.Add(w == "magazine" || w == "magazines" ? $"{g} rifle magazine{(g == 1 ? "" : "s")}" : g > 1 ? $"{Name(w)} x{g}" : Name(w)); got += g; }
                left[i] = (w, n - g);
            }
            left.RemoveAll(x => x.n <= 0);
            return string.Join(", ", said);
        }

        // why something was left, for the player
        static string Left(List<(string word, int n)> left, LoopInventory inv) => left.Exists(x => x.word != "injector") || !inv || inv.Inv == null || !Set || inv.Inv.CountOf("injector") < Set.injectorsMost ? "no room" : $"you carry {Set.injectorsMost} injectors at most";

        // ---------------- by the seed (CW-20) ----------------
        static uint Hash(int seed, int a, int b, int c) { unchecked { uint h = 2166136261u; foreach (int v in new[] { seed, a, b, c }) { h = (h ^ (uint)v) * 16777619u; h ^= h >> 15; } h *= 2246822519u; h ^= h >> 13; return h; } }
        readonly Dictionary<FrozenDead.Body, List<(string word, int n)>> dead = new Dictionary<FrozenDead.Body, List<(string, int)>>();
        // what a frozen soldier holds: his cloth, and for a set share of all of them an injector or a ration bar. Picked by where he lies, so the order they were laid in does not matter
        public List<(string word, int n)> HeldBy(FrozenDead.Body b)
        {
            if (dead.TryGetValue(b, out var have)) return have;
            dead.Clear(); var all = new List<FrozenDead.Body>(FrozenDead.I.Bodies); int seed = r.T.Seed;
            uint H(FrozenDead.Body x) => Hash(seed, Mathf.RoundToInt(x.At.x * 10f), Mathf.RoundToInt(x.At.z * 10f), 20);
            all.Sort((x, y) => H(x).CompareTo(H(y)));
            int inj = all.Count == 0 || S.soldierInjector <= 0f ? 0 : Mathf.Max(1, Mathf.RoundToInt(all.Count * S.soldierInjector)), bars = Mathf.RoundToInt(all.Count * S.soldierBar);
            for (int i = 0; i < all.Count; i++) { var l = new List<(string, int)>(); if (all[i].Searched) { dead[all[i]] = l; continue; } if (i < inj) l.Add(("injector", 1)); else if (i < inj + bars) l.Add(("bar", 1)); if (all[i].Scraps > 0) l.Add(("cloth", all[i].Scraps)); dead[all[i]] = l; }
            return dead.TryGetValue(b, out have) ? have : new List<(string, int)>();
        }
        bool SoldierFinds(FrozenDead.Body b, out int got, out string say)
        {
            var left = HeldBy(b); string s = Give(left, inv, null, out got);
            say = left.Count == 0 ? $"found: {s}" : got > 0 ? $"found: {s} ({Left(left, inv)}: the rest stays on him)" : $"{Left(left, inv)}: it stays on him"; if (s.Contains("cloth")) say += FrozenDead.I.ClothHint(); return left.Count == 0;
        }

        void Begin()
        {
            Clear(); I = this; one = FindAnyObjectByType<OneRig>(); fire = FindAnyObjectByType<WoodFireRig>(); inv = FindAnyObjectByType<LoopInventory>();
            if (!fHooked) { fHooked = true; fPrev = LoopInventory.FClaimed; LoopInventory.FClaimed = () => (fPrev != null && fPrev()) || !FPick.On && (Aimed != null || tookFrame == Time.frameCount); }
            // LOOK-AT-1: the place he could search is offered to the one arbiter of F; what a press does is asked there (Update)
            FPick.Register(this, to => { if (CrashWatchDeath.Down) return; var s = InAim(); if (s != null) to.Add(new FPick.Offer { Kind = "search_place", What = s, Root = Shown(s) }); });
            FPick.Lays["search_place"] = at => { var s = AddSpot("check", default, at, 0f, ""); return new FPick.Laid { What = s, LookAt = () => s.At, State = () => $"{s.Searched} {s.Left.Count} {s.Begun}", Away = () => { Spots.Remove(s); if (Aimed == s) { Aimed = null; HoldT = 0f; } if (s.Root) Destroy(s.Root.gameObject); } }; };
            if (!LoopInventory.CrossHas.Contains(OnCross)) LoopInventory.CrossHas.Add(OnCross);
            CrashFinds.Begin(r); laid = false; extrasLaid = false; wholeAt = r ? r.ModelWholeN : 0; beganAt = Time.time; if (!WearRule.ByHand) FrozenDead.CoatC = 0f; FrozenDead.CoatWarmC = () => Set ? Set.coatC : 0f; FrozenDead.Finds = SoldierFinds;
            if (!GetComponent<ClothesTeach>()) gameObject.AddComponent<ClothesTeach>(); // CLOTHES-CRAFT-1
            CraftSlice.Lay(r); // CRAFT-SLICE-1
        }
        // laid once the hull night is (its fire, his place and the pile must be known), or after a short wait
        public bool Laid => laid;
        // PLAY-FIX-6 (6; the director 12-28: "More stuffs near hull to loot"): once the wreck stands whole, more places to search within findsNearM of his hull place, by seed. Only kinds that exist
        // (kit bag, locker, crewman) holding only words the game knows. Each lies under open sky (no drawn face of the crash model over it), clear of the fires, his place, the pile and the other
        // places; beside a wreck part where one is near enough
        public bool ExtrasLaid => extrasLaid; bool extrasLaid; int wholeAt; public int FindsNearBefore { get; private set; } public int FindsNearAfter { get; private set; }
        void LayExtras()
        {
            if (!r.LdOk || !r.HullNightLaid || S.findsNearMul <= 1f || S.findsExtraHolds == null || S.findsExtraHolds.Length == 0) return;
            Vector3 hull = r.HullBodyAt; float R = S.findsNearM; int before = 0, cases = 0; foreach (var x in Spots) if (Flat(x.At - hull).magnitude <= R) before++;
            if (S.finds != null) foreach (var row in S.finds) if (row != null && row.model == CrashWatchSettings.FindModel.AmmoCase && Flat(r.Ld(row.at) - hull).magnitude <= R) cases++;
            int add = Mathf.RoundToInt(before * (S.findsNearMul - 1f)), made = 0, sd = r.T.Seed; var rng = new System.Random(sd * 9176 + 66); var sb = new System.Text.StringBuilder();
            var models = new[] { CrashWatchSettings.FindModel.KitBag, CrashWatchSettings.FindModel.LockerDown, CrashWatchSettings.FindModel.KitBag, CrashWatchSettings.FindModel.CrewSide };
            int h0 = rng.Next(S.findsExtraHolds.Length);
            for (int tries = 0; tries < 900 && made < add; tries++)
            {
                float ang = (float)rng.NextDouble() * Mathf.PI * 2f, dist = Mathf.Lerp(5f, R - 1f, Mathf.Sqrt((float)rng.NextDouble())); var q = hull + new Vector3(Mathf.Sin(ang) * dist, 0f, Mathf.Cos(ang) * dist);
                if (!r.OpenSky(q.x, q.z)) continue;
                float m = 1e9f; for (int i = 0; i < r.FirePoints.Count; i++) m = Mathf.Min(m, Flat(r.FirePoints[i] - q).magnitude);
                m = Mathf.Min(m, Flat(r.HullFireAt - q).magnitude, Flat(r.HullBodyAt - q).magnitude, Flat(r.PileAt - q).magnitude); if (m < Mathf.Max(S.findClearM, 1.5f)) continue;
                bool close = false; foreach (var o in Spots) if (Flat(o.At - q).magnitude < 5f) { close = true; break; } if (close) continue;
                float qy = G(q.x, q.z); if (Physics.CheckCapsule(new Vector3(q.x, qy + 0.45f, q.z), new Vector3(q.x, qy + 0.9f, q.z), 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                bool wreck = false; if (r.CrashRoot) foreach (var c in Physics.OverlapSphere(new Vector3(q.x, qy + 0.6f, q.z), 3f, ~0, QueryTriggerInteraction.Ignore)) if (c.transform.IsChildOf(r.CrashRoot)) { wreck = true; break; }
                if (!wreck && tries < 600) continue; // first beside a wreck part; open ground only if too few such spots are free
                var model = models[made % models.Length]; var src = Resources.Load<GameObject>("CrashWatch/" + ModelOf(model)); if (!src) { Debug.LogError("CW-18: model missing: " + ModelOf(model)); break; }
                var row = new CrashWatchSettings.Find { name = $"thrown clear {made + 1}", model = model, at = new Vector2(q.x - r.SpawnAt.x, q.z - r.SpawnAt.z), holds = S.findsExtraHolds[(h0 + made) % S.findsExtraHolds.Length] };
                var root = new GameObject($"Find: {row.name}").transform; root.SetPositionAndRotation(new Vector3(q.x, qy, q.z), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f));
                var go = Instantiate(src, root, false); go.name = ModelOf(model); foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
                var sp = new Spot { Row = row, Root = root, At = root.position + Vector3.up * 0.35f, Look = go.GetComponentsInChildren<Renderer>(true) }; foreach (var mr in sp.Look) mr.sharedMaterial = mat;
                sp.Left.AddRange(Parse(row.holds)); sp.Holds = row.holds; Spots.Add(sp); made++;
                sb.Append($"{(made > 1 ? "; " : "")}{WordOf(model)} with {row.holds} at ({q.x:0.0}, {q.z:0.0}), {dist:0} m from his place{(wreck ? ", beside a wreck part" : ", on open ground")}");
            }
            FindsNearBefore = before; FindsNearAfter = before + made;
            Debug.Log($"CW finds: within {R:0} m of his hull place {before} places to search before (and {cases} ammo cases, unchanged), {before + made} after ({made} of {add} added, all under open sky): [{sb}]");
        }
        void LaySpots()
        {
            laid = true;
            if (!r.LdOk || S.finds == null) { Note = "the plan's points are missing: nothing to search laid"; return; }
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (!mat) mat = new Material(sh) { name = "Crash find (grey-box)", color = new Color(0.36f, 0.37f, 0.38f) };
            if (!done) done = new Material(sh) { name = "Crash find, searched (grey-box)", color = new Color(0.17f, 0.175f, 0.18f) };
            bool byRule = CrashFinds.Active(r); if (byRule) CrashFinds.LayNear(r, "nose"); // WRECK-FINDS-1: the rest once the wreck stands whole (Update)
            else foreach (var row in S.finds)
            {
                if (row == null || row.model == CrashWatchSettings.FindModel.AmmoCase) continue; // the cases: the patrol lays them (a tap of F)
                var src = Resources.Load<GameObject>("CrashWatch/" + ModelOf(row.model)); if (!src) { Debug.LogError("CW-18: model missing: " + ModelOf(row.model)); continue; }
                var p = r.Ld(row.at); var p0 = p;
                // never on a fire, on his place in the hull or on the pile: aside by the least that clears them
                float Near(Vector3 q)
                {
                    float m = 1e9f; for (int i = 0; i < r.FirePoints.Count; i++) m = Mathf.Min(m, Flat(r.FirePoints[i] - q).magnitude);
                    if (r.HullNightLaid) { m = Mathf.Min(m, Flat(r.HullFireAt - q).magnitude, Flat(r.HullBodyAt - q).magnitude, Flat(r.PileAt - q).magnitude); }
                    foreach (var o in Spots) m = Mathf.Min(m, Flat(o.At - q).magnitude + 0.8f);
                    // never inside a wreck part (a wing root, an engine, a crate)
                    float qy = G(q.x, q.z); if (Physics.Raycast(new Vector3(q.x, qy + 1.5f, q.z), Vector3.down, out var qh, 1.6f, ~0, QueryTriggerInteraction.Ignore) && qh.point.y > qy) qy = qh.point.y;
                    if (Physics.CheckCapsule(new Vector3(q.x, qy + 0.45f, q.z), new Vector3(q.x, qy + 0.9f, q.z), 0.3f, ~0, QueryTriggerInteraction.Ignore)) return 0f;
                    return m;
                }
                if (Near(p) < S.findClearM) { bool ok = false; for (float m = 0.5f; m <= 4f && !ok; m += 0.5f) for (int a = 0; a < 12 && !ok; a++) { var q = p0 + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * m; if (Near(q) >= S.findClearM) { p = q; ok = true; } } }
                float y = G(p.x, p.z);
                // inside the hull it lies on the floor, not under it
                if (Physics.Raycast(new Vector3(p.x, y + 1.5f, p.z), Vector3.down, out var hit, 1.6f, ~0, QueryTriggerInteraction.Ignore) && hit.point.y > y) y = hit.point.y;
                var root = new GameObject($"Find: {row.name}").transform; root.SetPositionAndRotation(new Vector3(p.x, y, p.z), Quaternion.Euler(0f, (row.at.x * 53f + row.at.y * 17f) % 360f, 0f));
                var go = Instantiate(src, root, false); go.name = ModelOf(row.model); foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
                var sp = new Spot { Row = row, Root = root, At = root.position + Vector3.up * 0.35f, Look = go.GetComponentsInChildren<Renderer>(true), MovedM = Flat(p - p0).magnitude };
                foreach (var mr in sp.Look) mr.sharedMaterial = mat;
                sp.Left.AddRange(Parse(row.holds)); Spots.Add(sp);
            }
            // the wreck's injectors: which crewmen, the seed says
            var crew = Spots.FindAll(x => x.Row.model == CrashWatchSettings.FindModel.CrewSlumped || x.Row.model == CrashWatchSettings.FindModel.CrewSide); int sd = r.T.Seed;
            crew.Sort((a, b) => Hash(sd, Mathf.RoundToInt(a.Row.at.x * 10f), Mathf.RoundToInt(a.Row.at.y * 10f), 7).CompareTo(Hash(sd, Mathf.RoundToInt(b.Row.at.x * 10f), Mathf.RoundToInt(b.Row.at.y * 10f), 7)));
            for (int i = 0; !byRule && i < crew.Count && i < S.wreckInjectors; i++) crew[i].Left.Add(("injector", 1));
            foreach (var x in Spots) x.Holds = string.Join(", ", x.Left.ConvertAll(q => q.n > 1 ? $"{q.word} x{q.n}" : q.word));
            // the model's own orange markers where a real prop now lies are put away (no double)
            MarkersHidden = 0;
            if (r.CrashRoot) foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>(true))
            {
                var mr = t.GetComponent<Renderer>(); if (!mr || !mr.enabled) continue;
                // the stand-in crew and lockers: the real grey props lie at the plan's places now
                if (t.name.StartsWith("MRK_Crew_") || t.name.EndsWith("Locker")) { mr.enabled = false; MarkersHidden++; }
            }
            Debug.Log($"CW-18 search: {Spots.Count} places to search laid; {MarkersHidden} of the model's markers put away");
        }
        /// <summary>one more place to search (WRECK-FINDS-1), as the typed ones</summary>
        public Spot AddSpot(string name, CrashWatchSettings.FindModel model, Vector3 place, float yaw, string holds)
        {
            var src = Resources.Load<GameObject>("CrashWatch/" + ModelOf(model)); if (!src) { Debug.LogError("CW-18: model missing: " + ModelOf(model)); return null; }
            var row = new CrashWatchSettings.Find { name = name, model = model, at = new Vector2(place.x - r.SpawnAt.x, place.z - r.SpawnAt.z), holds = holds };
            var root = new GameObject($"Find: {name}").transform; root.SetPositionAndRotation(place, Quaternion.Euler(0f, yaw, 0f));
            var go = Instantiate(src, root, false); go.name = ModelOf(model); foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
            var sp = new Spot { Row = row, Root = root, At = place + Vector3.up * 0.35f, Look = go.GetComponentsInChildren<Renderer>(true), Holds = holds }; foreach (var mr in sp.Look) mr.sharedMaterial = mat;
            sp.Left.AddRange(Parse(holds)); Spots.Add(sp); return sp;
        }
        // WRECK-FINDS-1: what lies in sight once the wreck stands whole, the Mid's and the Tail's when the fine ground lies there; one part a frame at the most
        float ruleNext; void RuleTick()
        {
            if (!laid || CrashFinds.Finished || Time.time < ruleNext) return; if (CraftSlice.On && !CraftSlice.I.Laid) return; ruleNext = Time.time + 0.5f;
            foreach (var near in new[] { "nose", "sight", "mid", "tail" }) if (CrashFinds.LayNear(r, near)) return;
        }
        void Clear() { foreach (var s in Spots) if (s.Root) Destroy(s.Root.gameObject); Spots.Clear(); Aimed = null; HoldT = 0f; Searches = 0; }
        bool OnCross(Ray ray, float pad) { var s = InAim(); return s != null && LoopInventory.Passes(ray, s.At, 0.3f + pad); } // CORE-F-1b
        void OnDestroy() { LoopInventory.CrossHas.Remove(OnCross); if (fHooked) { LoopInventory.FClaimed = fPrev; fHooked = false; } if (FrozenDead.Finds == SoldierFinds) FrozenDead.Finds = null; if (moving) { moving = false; FrozenDead.Searching(Aimed != null ? Aimed.At : transform.position, S.searchHoldS, -1f); } Clear(); if (I == this) I = null; }

        // what the outline draws: a thaw site keeps its own object, so its spot has no Root (Clear would destroy it)
        static Transform Shown(Spot s) => s.Root ? s.Root : s.Look != null && s.Look.Length > 0 && s.Look[0] ? s.Look[0].transform.root : null;
        public Spot InAim()
        {
            if (!one || one.Valley == null || !one.Valley.Player) return null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return null;
            var me = one.Valley.Player.transform.position; Spot best = null; float ba = S.searchAimDeg;
            foreach (var s in Spots)
            {
                if (s.Searched || Flat(s.At - me).magnitude > S.searchReachM || Mathf.Abs(s.At.y - me.y) > 2.2f) continue;
                float a = Vector3.Angle(cam.transform.forward, s.At - cam.transform.position); if (a < ba) { ba = a; best = s; }
            }
            return best;
        }
        public string Search(Spot s)
        {
            if (s == null || s.Searched) return "";
            tookFrame = Time.frameCount; HoldT = 0f; needUp = true;
            bool empty = s.Left.Count == 0; string got = Give(s.Left, inv, CrashWatchPatrol.I ? CrashWatchPatrol.I.Gun : null, out int n);
            if (got.Length > 0) s.Got = s.Got.Length > 0 ? s.Got + ", " + got : got;
            if (s.Left.Count == 0) { s.Searched = true; Searches++; foreach (var mr in s.Look) if (mr) mr.sharedMaterial = done; } // seen: it goes dark, searched
            Sfx.Play("pickup_rustle", s.At, 1f, 0.8f);
            LastSaid = empty ? $"{WordOf(s)}: nothing" : s.Left.Count == 0 ? $"found: {got}" : n > 0 ? $"found: {got} ({Left(s.Left, inv)}: the rest stays here)" : $"{Left(s.Left, inv)}: it stays here";
            if (got.Contains("cloth") && FrozenDead.I) LastSaid += FrozenDead.I.ClothHint(); // CLOTHES-CRAFT-1
            if (fire) fire.Say(LastSaid, 4f);
            return got;
        }

        void Update()
        {
            if (!r || !r.CrashLaid || one == null) return;
            if (!laid) { if (S.hullNight && !r.HullNightLaid && !r.HullNightGivenUp && Time.time - beganAt < 40f) return; LaySpots(); if (r.HullNightLaid) r.LayPlugs(); /* 12-25: the gaps read again with the search spots guarded */ }
            if (laid && !extrasLaid && (r.ModelWholeN > wholeAt || Time.time - beganAt > 45f)) { extrasLaid = true; if (!CrashFinds.Active(r)) LayExtras(); }
            if (extrasLaid && CrashFinds.Active(r)) RuleTick();
            if (CrashWatchDeath.Down) { if (moving && Aimed != null) FrozenDead.Searching(Aimed.At, S.searchHoldS, -1f); moving = false; Aimed = null; HoldT = 0f; return; } // no prompt and no search while he lies dead
            var best = FPick.On ? FPick.Wins(this) ? FPick.What as Spot : null : InAim(); bool hold = FPick.Held(this); if (!hold) needUp = false; else if (LoopInventory.CoreOwnsF) needUp = true;
            if (moving && (best != Aimed || !hold || needUp)) { moving = false; if (Aimed != null) FrozenDead.Searching(Aimed.At, S.searchHoldS, -1f); }
            if (best != Aimed) HoldT = 0f; Aimed = best;
            if (Aimed == null || !hold || needUp) { HoldT = 0f; return; }
            FrozenDead.Searching(Aimed.At, S.searchHoldS, Mathf.Clamp01(HoldT / Mathf.Max(0.01f, S.searchHoldS))); if (!moving) Aimed.Begun++; moving = true;
            HoldT += Time.deltaTime; if (HoldT >= S.searchHoldS) { moving = false; FrozenDead.Searching(Aimed.At, S.searchHoldS, 1f); WillAct.Did(WillAct.Key.F, this, Aimed); Search(Aimed); }
        }
        // HUD-1 step 2: for the one HUD
        public string SearchWord => Aimed == null ? "" : HoldT > 0f ? "searching" : $"{WordOf(Aimed)}: hold to search";
        public float SearchShare => Aimed == null ? -1f : Mathf.Clamp01(HoldT / Mathf.Max(0.1f, S.searchHoldS));
        void OnGUI()
        {
            if (Aimed == null || GE.Survival.Core.OldHud.Off) return;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter, fontSize = 15 }; st.normal.textColor = new Color(1f, 1f, 1f, 0.8f);
            GUI.Label(new Rect(0f, Screen.height * 0.5f + 40f, Screen.width, 24f), HoldT > 0f ? "searching..." : $"{WordOf(Aimed)}: hold F to search", st);
            if (HoldT > 0f) { float w = 120f, k = Mathf.Clamp01(HoldT / Mathf.Max(0.1f, S.searchHoldS)); var bar = new Rect((Screen.width - w) * 0.5f, Screen.height * 0.5f + 68f, w, 4f); GUI.color = new Color(1f, 1f, 1f, 0.25f); GUI.DrawTexture(bar, Texture2D.whiteTexture); GUI.color = new Color(1f, 1f, 1f, 0.85f); GUI.DrawTexture(new Rect(bar.x, bar.y, w * k, 4f), Texture2D.whiteTexture); GUI.color = Color.white; }
        }
    }
}
