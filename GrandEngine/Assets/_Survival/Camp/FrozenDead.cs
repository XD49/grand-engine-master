using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Camp
{
    // FROZEN-1 (director 12-18 via the Lead): a cold start; the first clothes come from frozen dead soldiers. The whole world is
    // coldShiftC colder (day and night); clothes give clothesC back at all hours. Dead soldiers lie where a cause put them (never an
    // even scatter): one in sight of the start, groups round dead fire rings, loose lines along a low route by the water, a few in the
    // lee of boulders or banks. Aim at one, hold F: the snow is brushed off, 1-2 cloth scraps go to the pack, it reads as searched.
    // At the built bench, F with scrapsForClothes scraps makes the clothes, worn at once (a wrap on the body, "clothes +4" on the
    // feels-like line). A death loses them with everything else. Grey box: the mannequin baked lying or sitting; numbers are guesses.
    [System.Serializable]
    public sealed class FrozenSettings
    {
        [Tooltip("Off: FREE-DAY-1's warm day, no dead, no clothes")] public bool on = true;
        [Tooltip("The whole world's air, day and night, moved by this, deg C (the cold start). PLAY-FIX 12-19 (director): -6.5, so the unclothed flat day by the camp feels about -6 (was -4: -3.5)")] public float coldShiftC = -6.5f;
        [Tooltip("Clothes worn: feels-like + this at all hours, deg C. PLAY-FIX 12-19 (director): +6 (was +4), so the clothed flat day is about 0")] public float clothesC = 6f;
        [Tooltip("Scraps the bench takes for the clothes")] public int scrapsForClothes = 3;
        [Tooltip("CLOTHES-CRAFT-1 (Systems' price, not yet seen by the director): scraps without the dead man's coat worn. Crash world only; elsewhere there is no coat and the price above stands")] public int scrapsNoCoat = 6;
        [Tooltip("Scraps one dead soldier gives (min, max)")] public Vector2Int scrapsPerBody = new Vector2Int(1, 2);
        [Tooltip("Hold F this long on a dead soldier to search it, s")] public float searchHoldS = 1.5f;
        [Tooltip("Search reach from the body, m, and the aim cone, deg")] public float reachM = 2.4f, aimDeg = 20f;
        [Tooltip("Places within this of the start, m")] public float withinM = 600f;
        [Tooltip("(a) the one in sight of the start: distance, m (min, max)")] public Vector2 nearM = new Vector2(25f, 40f);
        [Tooltip("(b) groups round a dead fire ring: places, bodies each (min, max)")] public int fireGroups = 3; public Vector2Int groupSize = new Vector2Int(3, 5);
        [Tooltip("(c) loose lines along a low route by the water: places, bodies each (min, max), spacing, m")] public int routes = 2; public Vector2Int routeSize = new Vector2Int(4, 8); public Vector2 routeStepM = new Vector2(12f, 22f);
        [Tooltip("(d) in the lee of a boulder or a bank: places, bodies each (min, max)")] public int leePlaces = 6; public Vector2Int leeSize = new Vector2Int(1, 3);
        [Tooltip("Places keep at least this apart, m")] public float placeGapM = 50f;
        [Tooltip("Grey box: the marker (a rifle stuck upright) height, m")] public float markerM = 1.6f;
    }

    public sealed class FrozenDead : MonoBehaviour
    {
        public CampSettings settings;
        public static FrozenDead I { get; private set; }
        public static bool ClothesOn { get; private set; }
        // WORN-BY-HAND-1: the clothes and the coat are things; worn or in the pack counts as having the clothes, and the bench takes a coat from the pack only
        public const string ClothesId = "clothes", CoatId = "coat";
        public static bool HasClothes => WearRule.ByHand ? WearRule.Has(ClothesId) : ClothesOn;
        public static bool CoatForBench => WearRule.ByHand ? WearRule.Carries(CoatId) : CoatC > 0f;
        /// <summary>Degrees a dead man's coat gives (the crash world's row)</summary>
        public static System.Func<float> CoatWarmC = () => 0f;
        FrozenSettings S => settings.frozen;

        public sealed class Body { public Transform Root, Cap; public Renderer Look; public Vector3 At; public bool Searched; public int Scraps, Begun; /* LOOK-AT-1: holds of F begun on him */ public string Cause; }
        public readonly List<Body> Bodies = new List<Body>();
        public readonly List<(string cause, Vector3 at, int n)> Places = new List<(string, Vector3, int)>();
        public int Searches { get; private set; }
        public int ClothesMade { get; private set; }
        public Body Aimed { get; private set; }
        public float SearchT { get; private set; }

        CampRig camp; NightScene ns; WoodFireRig rig; OneRig one; TerrainOne T; GE.Survival.Loop.LoopInventory inv;
        Transform root, wrap; int laidFor = -1; float bankT0; Material dark, searched, snowMat, stone, charred; Mesh lieMesh, sitMesh; System.Random rnd;

        // CW-20 (Lead's grant 12-23), used by CrashWatch only; all empty = this file as it was. Finds: what a search of this body gives and
        // whether nothing is left (null: the cloth below). CoatC: a dead man's coat worn, deg C (0: none; the made clothes count instead,
        // never both; lost where the clothes are lost). SearchMove: see Searching.
        public delegate bool FindsFn(Body b, out int got, out string say);
        public static FindsFn Finds; public static float CoatC; public static System.Action<Vector3, float, float> SearchMove;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Finds = null; CoatC = 0f; SearchMove = null; ClothesOn = false; BenchElsewhere = false; }
        // THE one place for the search movement (Coder 5's MixBody.Act), for the soldiers and the wreck alike: the thing, how long the
        // search takes, how far it is (0 to 1 each frame: Act at 0, then ActShare; below 0 = he let go: ActStop)
        public static void Searching(Vector3 at, float seconds, float share) => SearchMove?.Invoke(at, seconds, share);
        bool needUp, moving; float quietTill;

        void Awake() { I = this; GE.Survival.Loop.WornGear.Device(new WarmWear()); }
        void OnDestroy()
        {
            GE.Survival.Loop.LoopInventory.HoldAnswers.Remove(SearchAnswers); GE.Survival.Loop.LoopInventory.CrossHas.Remove(OnCross); if (I == this) I = null; ClothesOn = false; CoatC = 0f; GE.Survival.Snow.SnowRig.ClothesC = 0f; NightScene.ColdShiftC = 0f;
            GE.Survival.Loop.LoopCraft.BenchHook = null; GE.Survival.Loop.LoopCraft.BenchLine = null;
        }
        bool OnCross(Ray ray, float pad) => Aimed != null && !Aimed.Searched && GE.Survival.Loop.LoopInventory.Passes(ray, Aimed.At + Vector3.up * 0.3f, 0.35f + pad); // CORE-F-1b: the crosshair on the soldier: F searches him
        bool SearchAnswers() => Aimed != null && !Aimed.Searched && !needUp; // SOLDIER-WORD-1 (Lead 12-27): the same held F searches him: the bag does not say "nothing under the crosshair" over it
        void Start()
        {
            if (!GE.Survival.Loop.LoopInventory.HoldAnswers.Contains(SearchAnswers)) GE.Survival.Loop.LoopInventory.HoldAnswers.Add(SearchAnswers);
            if (!GE.Survival.Loop.LoopInventory.CrossHas.Contains(OnCross)) GE.Survival.Loop.LoopInventory.CrossHas.Add(OnCross);
            // LOOK-AT-1: every soldier in reach is offered to the one arbiter of F; whom a hold searches is asked there (Search)
            FPick.Register(this, to => { if (!one || one.Valley == null || !one.Valley.Player) return; var me = one.Valley.Player.transform.position; foreach (var b in Bodies) if (!b.Searched && b.Root && b.Root.gameObject.activeInHierarchy && (b.At - me).sqrMagnitude <= S.reachM * S.reachM) to.Add(new FPick.Offer { Kind = "frozen_soldier", What = b, Root = b.Root }); });
            FPick.Lays["frozen_soldier"] = at => { Add(at, Vector3.forward, false, "laid for the check", 0f); var b = Bodies[Bodies.Count - 1]; return new FPick.Laid { What = b, LookAt = () => b.At + Vector3.up * 0.3f, State = () => $"{b.Searched} {b.Begun}", Away = () => { Bodies.Remove(b); if (Aimed == b) { Aimed = null; SearchT = 0f; } if (b.Root) Destroy(b.Root.gameObject); } }; };
            camp = GetComponent<CampRig>(); ns = GetComponent<NightScene>(); rig = GetComponent<WoodFireRig>(); bankT0 = Time.time;
            if (ns) ns.Respawned += () => { if (!WearRule.ByHand) SetClothes(false); }; // FREE-DAY-1: a death loses everything carried; the clothes too
        }

        void Update()
        {
            if (!settings || settings.frozen == null) return;
            bool on = S.on;
            NightScene.ColdShiftC = on ? S.coldShiftC : 0f;
            GE.Survival.Snow.SnowRig.ClothesC = !on ? 0f : ClothesOn ? S.clothesC : CoatC;
            GE.Survival.Loop.LoopCraft.BenchHook = on && !BenchElsewhere && !GE.Survival.Inventory.OneWindow.On ? MakeClothes /* WINDOW-ROWS-1: with the one window the clothes are its row (crash_clothes), F at the bench opens it */ : (System.Func<bool>)null;
            GE.Survival.Loop.LoopCraft.BenchLine = on && !BenchElsewhere ? BenchLine : (System.Func<string>)null;
            if (!on) { if (root) Destroy(root.gameObject); laidFor = -1; return; }
            if (!one) { one = FindAnyObjectByType<OneRig>(); T = FindAnyObjectByType<TerrainOne>(); }
            if (!inv) inv = GetComponent<GE.Survival.Loop.LoopInventory>() ?? FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
            if (!one || !T || !T.Ready || T.Ground == null || !camp || !ns || !ns.Done || one.Valley == null || !one.Valley.Player) return;
            var wsh = GetComponent<WindShelter>(); bool bankWait = wsh && settings.wind != null && settings.wind.on && settings.wind.startBank && !wsh.Bank && Time.time - bankT0 < 30f; // the bank first (the near one keeps off it)
            if (camp.StonesLaid != laidFor && camp.StonesLaid > 0 && !bankWait) { laidFor = camp.StonesLaid; Lay(); onGround.Clear(); Grounded = 0; groundT = -9f; }
            OnTheirGround(); Search(); Wrap();
        }

        // SOLDIERS-GROUND (Lead's grant 12-23, 12-24): Lay runs when only the ground near the start is loaded, and the height asked further
        // out is that of the loaded edge: far soldiers hung up to 109 m in the air. Which places and what they hold stay as they were. A
        // thing whose ground is not loaded yet is not there; it is placed on the snow's top, once, when its ground comes (digging later is his)
        readonly HashSet<Transform> onGround = new HashSet<Transform>(); float groundT = -9f; public int Grounded { get; private set; } public int Waiting => root ? root.childCount - onGround.Count : 0;
        void OnTheirGround()
        {
            if (!root || Time.time - groundT < 0.25f || onGround.Count >= root.childCount) return; groundT = Time.time; var g = T.Ground;
            foreach (Transform c in root)
            {
                if (onGround.Contains(c)) continue; var p = c.position; bool there = g.Contains(p.x, p.z); if (c.gameObject.activeSelf != there) c.gameObject.SetActive(there); if (!there) continue;
                onGround.Add(c); float d = g.SurfaceHeight(p.x, p.z) - p.y; if (Mathf.Abs(d) < 0.3f) continue; Grounded++; c.position = p + Vector3.up * d; foreach (var b in Bodies) if (b.Root == c) b.At += Vector3.up * d;
            }
        }

        // ---------------- search ----------------
        void Search()
        {
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return;
            var me = one.Valley.Player.transform.position; Body best = null; float bestA = S.aimDeg;
            foreach (var b in Bodies)
            {
                if (b.Searched || (b.At - me).sqrMagnitude > S.reachM * S.reachM) continue;
                float a = Vector3.Angle(cam.transform.forward, b.At + Vector3.up * 0.3f - cam.transform.position); if (a < bestA) { bestA = a; best = b; }
            }
            if (FPick.On) best = FPick.Wins(this) ? FPick.What as Body : null; // LOOK-AT-1: the arbiter's pick, not this part's own
            bool hold = FPick.Held(this); if (!hold) needUp = false; else if (GE.Survival.Loop.LoopInventory.CoreOwnsF) needUp = true; if (needUp) hold = false;
            if (moving && (best != Aimed || best == null || !hold)) { moving = false; Searching(Aimed != null ? Aimed.At : me, S.searchHoldS, -1f); }
            if (best != Aimed) SearchT = 0f;
            Aimed = best; if (best == null) return;
            if (!hold) { SearchT = 0f; if (rig && Time.time >= quietTill) rig.Say(GE.Survival.Core.FKey.CoreOwns ? GE.Survival.Core.FKey.CoreWord : "a frozen soldier: hold F to search", 0.3f); return; } // CORE-WORDS-1
            Searching(best.At, S.searchHoldS, Mathf.Clamp01(SearchT / Mathf.Max(0.01f, S.searchHoldS))); if (!moving) best.Begun++; moving = true;
            SearchT += Time.deltaTime; if (rig) rig.Say("searching...", 0.3f);
            if (SearchT >= S.searchHoldS) { Searching(best.At, S.searchHoldS, 1f); SearchBody(best); }
        }
        public int SearchBody(Body b)
        {
            if (b == null || b.Searched) return 0; GE.Survival.Loop.LoopInventory.FActedFrame = Time.frameCount; GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, b);
            if (Finds != null)
            {
                SearchT = 0f; needUp = true; moving = false; bool empty = Finds(b, out int n, out string say); Sfx.Play("pickup_rustle", b.At, 1f, 0.8f); if (rig) rig.Say(say, 4f); quietTill = Time.time + 3f;
                if (empty) { b.Searched = true; Searches++; if (b.Cap) b.Cap.gameObject.SetActive(false); if (b.Look) b.Look.sharedMaterial = searched; PlayLog.Note($"corpse searched at {b.At.x:0},{b.At.z:0}"); }
                return n; // what did not fit stays on the body, and it can be searched again
            }
            b.Searched = true; SearchT = 0f; Searches++;
            if (b.Cap) b.Cap.gameObject.SetActive(false); if (b.Look) b.Look.sharedMaterial = searched;
            int got = 0; for (int i = 0; i < b.Scraps; i++) if (inv && inv.Inv != null && inv.Inv.Add("scrap", "scrap") >= 0) got++;
            Sfx.Play("pickup_rustle", b.At, 1f, 0.8f);
            if (rig) rig.Say(got > 0 ? $"cloth scrap x{got} (the bench makes clothes of {S.scrapsForClothes})" : "no room in the pack for the cloth", 4f);
            PlayLog.Note($"corpse searched at {b.At.x:0},{b.At.z:0}");
            return got;
        }

        // ---------------- clothes ----------------
        // what the bench takes now: fewer scraps with the dead man's coat on him (crash world only: no other world has a coat)
        /// <summary>CRAFT-SLICE-1: another bench makes the clothes (the crash world's, with its own list and cost): a bench built by hand does not</summary>
        public static bool BenchElsewhere;
        public int ClothPrice => Finds != null && !CoatForBench ? S.scrapsNoCoat : S.scrapsForClothes;
        public int ClothHave => inv && inv.Inv != null ? inv.Inv.CountOf("scrap") : 0;
        // after a find of cloth: what it is for and how much is still missing (the line the crash world's own search had lost)
        public string ClothHint() => HasClothes ? "" : ClothHave >= ClothPrice ? " (enough for warm clothes: a bench makes them)" : $" (warm clothes: {ClothHave} / {ClothPrice})";
        string BenchLine()
        {
            if (HasClothes) return ClothesOn ? "CLOTHES   worn\n\n" : "CLOTHES   in the pack\n\n";
            int c = ClothHave, k = ClothPrice; string coat = k != S.scrapsForClothes ? $", or {S.scrapsForClothes} with a coat {(WearRule.ByHand ? "in the pack" : "worn")}" : "";
            return c >= k ? $"CLOTHES   cloth scrap {c} / {k}   READY: F here makes them\n\n" : $"CLOTHES   cloth scrap {c} / {k}{coat} (from the dead)\n\n";
        }
        public bool MakeClothes()
        {
            if (HasClothes || !inv || inv.Inv == null || inv.Inv.CountOf("scrap") < ClothPrice) return false;
            bool byHand = WearRule.ByHand, coat = byHand && CoatForBench;
            for (int i = 0, k = ClothPrice; i < k; i++) inv.TakeOne("scrap");
            if (coat) inv.TakeOne(CoatId);
            string said = byHand ? WearRule.Made(ClothesId, "warm clothes") : $"made clothes from the scraps: worn (+{S.clothesC:0} warmer)";
            if (!byHand) SetClothes(true);
            ClothesMade++;
            Sfx.Play("pickup_rustle", one.Valley.Player.transform.position, 1f, 0.7f);
            if (rig) rig.Say(said, 4f);
            PlayLog.Note("clothes made");
            return true;
        }
        /// <summary>PACK-SAVE-1: a body the save knows as searched: shut for good, shown as searched, not counted as a search of this run</summary>
        public void SearchedFromSave(Body b) { if (b == null || b.Searched) return; b.Searched = true; if (b.Cap) b.Cap.gameObject.SetActive(false); if (b.Look) b.Look.sharedMaterial = searched; }
        public void SetClothes(bool on) { ClothesOn = on; if (!on) CoatC = 0f; if (!on && wrap) { Destroy(wrap.gameObject); wrap = null; } }
        // a grey-box wrap round the chest while worn (rebuilt if the body changes)
        void Wrap()
        {
            if (!ClothesOn && CoatC <= 0f) { if (wrap) { Destroy(wrap.gameObject); wrap = null; } return; }
            if (wrap) return;
            var an = one.Valley.Player.GetComponentInChildren<Animator>(); var chest = an && an.isHuman ? (an.GetBoneTransform(HumanBodyBones.Chest) ?? an.GetBoneTransform(HumanBodyBones.Spine)) : null;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name = "clothes (FROZEN-1)"; Destroy(go.GetComponent<Collider>());
            go.GetComponent<MeshRenderer>().sharedMaterial = Mat(new Color(0.30f, 0.26f, 0.21f));
            if (chest) { go.transform.SetParent(chest, false); go.transform.localPosition = Vector3.zero; go.transform.rotation = one.Valley.Player.transform.rotation; go.transform.localScale = Vector3.one; go.transform.localScale = new Vector3(0.40f / chest.lossyScale.x, 0.22f / chest.lossyScale.y, 0.30f / chest.lossyScale.z); }
            else { go.transform.SetParent(one.Valley.Player.transform, false); go.transform.localPosition = Vector3.up * 1.25f; go.transform.localScale = new Vector3(0.40f, 0.22f, 0.30f); }
            wrap = go.transform;
        }

        // ---------------- the places ----------------
        float H(float x, float z) => T.Ground.SurfaceHeight(x, z);
        bool Wet(float x, float z) => T.Gen.WaterLevel(x, z) > T.Gen.Height(x, z) + 0.05f;
        bool NearWater(Vector3 p, float r) => T.Gen.Valley != null && T.Gen.Valley.WaterWithin(p.x, p.z, r);
        float Slope(float x, float z) { float dx = T.Gen.Height(x + 1f, z) - T.Gen.Height(x - 1f, z), dz = T.Gen.Height(x, z + 1f) - T.Gen.Height(x, z - 1f); return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) * 0.5f) * Mathf.Rad2Deg; }
        float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        int R(Vector2Int v) => rnd.Next(v.x, v.y + 1);
        Vector3 Dir(float deg) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0f, Mathf.Cos(deg * Mathf.Deg2Rad));
        bool Free(Vector3 p) { foreach (var q in Places) if ((new Vector2(p.x - q.at.x, p.z - q.at.z)).sqrMagnitude < S.placeGapM * S.placeGapM) return false; return true; }
        bool Dry(Vector3 p, float maxDeg) => !Wet(p.x, p.z) && !NearWater(p, 4f) && Slope(p.x, p.z) <= maxDeg && Inside(p);
        bool Inside(Vector3 p) { var o = ns.Camp; return new Vector2(p.x - o.x, p.z - o.z).magnitude <= S.withinM; }
        bool Seen(Vector3 eye, Vector3 at)
        {
            var d = at - eye; float n = d.magnitude; for (float s = 1f; s < n - 0.5f; s += 1f) { var q = eye + d * (s / n); if (H(q.x, q.z) > q.y) return false; }
            // the start's rock bank blocks it too (only the bank: the camp's own wood, stones and the player do not count)
            foreach (var h in Physics.RaycastAll(eye, d / n, n, ~0, QueryTriggerInteraction.Ignore)) if (h.collider && h.collider.transform.root.name.StartsWith("start rock bank")) return false;
            return true;
        }

        // the searched look: clearly lighter than the dark unsearched (cloth torn off, frost brushed)
        void Lay()
        {
            if (root) Destroy(root.gameObject); Bodies.Clear(); Places.Clear();
            root = new GameObject("frozen dead (FROZEN-1)").transform; rnd = new System.Random(9137 + laidFor * 31);
            if (!dark) { dark = Mat(new Color(0.11f, 0.11f, 0.12f)); searched = Mat(new Color(0.42f, 0.36f, 0.28f)); snowMat = Mat(new Color(0.86f, 0.88f, 0.92f)); stone = Mat(new Color(0.25f, 0.25f, 0.26f)); charred = Mat(new Color(0.05f, 0.04f, 0.04f)); }
            if (!lieMesh) { lieMesh = Bake(false); sitMesh = Bake(true); }
            var start = one.Valley.Player.transform; var c = ns.Camp;
            var wind = one.Snow != null ? new Vector3(one.Snow.WindToward.x, 0f, one.Snow.WindToward.y).normalized : Vector3.forward; if (wind.sqrMagnitude < 0.5f) wind = Vector3.forward;
            // (a) one in sight of the start: away from the rock bank first, then to the sides; never behind the bank
            var eye = start.position + Vector3.up * 1.6f; float yaw0 = Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 90f; bool near = false; // to the side: the bank lies along the wind line from the start
            // away from the start's rock bank when there is one (the bank is the thing that must never hide it)
            var ws = GetComponent<WindShelter>(); if (ws && ws.Bank) { var away = start.position - ws.Bank.position; away.y = 0f; if (away.sqrMagnitude > 0.01f) yaw0 = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg; }
            for (int k = 0; k < 40 && !near; k++)
            {
                float a = yaw0 + (k % 2 == 0 ? 1f : -1f) * (k / 2) * 9f; if (Mathf.Abs(Mathf.DeltaAngle(a, yaw0)) > 100f) continue; float m = R(S.nearM.x, S.nearM.y); var p = start.position + Dir(a) * m; p.y = H(p.x, p.z);
                if (!Dry(p, 22f) || !Seen(eye, p + Vector3.up * 0.9f)) continue;
                Places.Add(("near", p, 1)); Add(p, Dir(a + 100f), false, "near", 0.12f); near = true;
            }
            // never none: if no spot passed (steep or wet all round), the first dry one downwind, unseen or not
            for (int k = 0; k < 40 && !near; k++)
            {
                float a = yaw0 + (k % 2 == 0 ? 1f : -1f) * (k / 2) * 9f; var p = start.position + Dir(a) * S.nearM.x; p.y = H(p.x, p.z);
                if (Wet(p.x, p.z)) continue; Places.Add(("near", p, 1)); Add(p, Dir(a + 100f), false, "near", 0.12f); near = true; Debug.Log("FROZEN-1 near one: no spot in sight passed; laid downwind anyway");
            }
            // (b) groups round a dead fire ring
            for (int g = 0, tries = 0; g < S.fireGroups && tries < 300; tries++)
            {
                var p = c + Dir(R(0f, 360f)) * R(80f, S.withinM - 30f); p.y = H(p.x, p.z);
                if (!Dry(p, 9f) || NearWater(p, 10f) || !Free(p)) continue;
                int n = R(S.groupSize); Places.Add(("fire ring", p, n)); Ring(p);
                float a0 = R(0f, 360f); for (int i = 0; i < n; i++) { float a = a0 + i * 360f / n + R(-20f, 20f); var q = p + Dir(a) * R(1.4f, 1.9f); q.y = H(q.x, q.z); Add(q, -Dir(a), i % 3 != 2, "fire ring", 0f); }
                g++;
            }
            // (c) loose lines along a low route: start by the water on the valley floor, walk along it
            for (int r = 0, tries = 0; r < S.routes && tries < 400; tries++)
            {
                var p = c + Dir(R(0f, 360f)) * R(100f, S.withinM - 120f); p.y = H(p.x, p.z);
                if (!NearWater(p, 18f) || !Dry(p, 12f) || !Free(p)) continue;
                int n = R(S.routeSize); var pts = new List<Vector3> { p }; float heading = R(0f, 360f);
                for (int i = 1; i < n; i++)
                {
                    bool ok = false; var last = pts[pts.Count - 1];
                    foreach (float turn in new[] { 0f, 20f, -20f, 40f, -40f, 65f, -65f })
                    {
                        var q = last + Dir(heading + turn) * R(S.routeStepM.x, S.routeStepM.y); q.y = H(q.x, q.z);
                        if (!NearWater(q, 25f) || !Dry(q, 15f)) continue;
                        pts.Add(q); heading += turn; ok = true; break;
                    }
                    if (!ok) break;
                }
                if (pts.Count < S.routeSize.x) continue;
                Places.Add(("low route", p, pts.Count));
                for (int i = 0; i < pts.Count; i++) { var along = i + 1 < pts.Count ? pts[i + 1] - pts[i] : pts[i] - pts[i - 1]; along.y = 0f; Add(pts[i], along.normalized, false, "low route", 0.12f); }
                r++;
            }
            // (d) in the lee of a boulder (those laid near) or a bank (ground at least 0.8 m higher just upwind)
            var leeAt = new List<Vector3>();
            foreach (var th in FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None)) if (th && th.Id == "boulder" && th.gameObject.activeInHierarchy) { var q = th.transform.position + wind * (1.4f * SizeLook.Rock); q.y = H(q.x, q.z); if (Dry(q, 20f) && (q - c).magnitude > 40f) leeAt.Add(q); }
            for (int tries = 0; tries < 600 && leeAt.Count < S.leePlaces * 3; tries++)
            {
                var q = c + Dir(R(0f, 360f)) * R(50f, S.withinM - 20f); q.y = H(q.x, q.z); var up = q - wind * 3f;
                if (H(up.x, up.z) - q.y >= 0.8f && Dry(q, 20f)) leeAt.Add(q);
            }
            int lee = 0; foreach (var q in leeAt)
            {
                if (lee >= S.leePlaces) break; if (!Free(q)) continue;
                int n = R(S.leeSize); Places.Add(("lee", q, n)); lee++;
                for (int i = 0; i < n; i++) { var side = Vector3.Cross(Vector3.up, wind); var b = q + side * (i - (n - 1) * 0.5f) * 0.9f; b.y = H(b.x, b.z); Add(b, side, i % 2 == 1, "lee", 0.12f); }
            }
            Debug.Log($"FROZEN-1 laid {Bodies.Count} dead in {Places.Count} places: " + string.Join("; ", Places.ConvertAll(x => $"{x.cause} x{x.n} at {(new Vector2(x.at.x - c.x, x.at.z - c.z)).magnitude:0} m")));
        }

        // one dead soldier: the baked mannequin lying (on its back, rolled) or sitting, half under the snow, a snow cap on it, the marker
        void Add(Vector3 at, Vector3 facing, bool sit, string cause, float extraSink)
        {
            facing.y = 0f; if (facing.sqrMagnitude < 0.01f) facing = Vector3.forward; facing.Normalize();
            var b = new Body { At = at, Cause = cause, Scraps = R(S.scrapsPerBody) };
            var go = new GameObject("dead soldier"); go.transform.SetParent(root, false); b.Root = go.transform;
            var mesh = sit ? sitMesh : lieMesh;
            var rot = Quaternion.LookRotation(facing, Vector3.up) * (sit ? Quaternion.identity : Quaternion.Euler(-90f, 0f, R(-70f, 70f)));
            float sink = sit ? 0.4f : 0.1f + extraSink;
            var bodyGo = new GameObject("body"); bodyGo.transform.SetParent(go.transform, false); bodyGo.transform.rotation = rot;
            if (mesh) { bodyGo.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = bodyGo.AddComponent<MeshRenderer>(); mr.sharedMaterial = dark; b.Look = mr; }
            else { var cap = GameObject.CreatePrimitive(PrimitiveType.Capsule); Destroy(cap.GetComponent<Collider>()); cap.transform.SetParent(bodyGo.transform, false); cap.transform.localPosition = Vector3.up * 0.9f; cap.transform.localScale = new Vector3(0.45f, 0.9f, 0.3f); cap.GetComponent<MeshRenderer>().sharedMaterial = dark; b.Look = cap.GetComponent<MeshRenderer>(); }
            var wb = b.Look.bounds; go.transform.position = at; float minY = b.Look.bounds.min.y; bodyGo.transform.position += Vector3.up * (at.y - minY - sink);
            wb = b.Look.bounds;
            var snow = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(snow.GetComponent<Collider>()); snow.name = "snow on it"; snow.transform.SetParent(go.transform, true);
            snow.transform.position = new Vector3(wb.center.x, wb.max.y - wb.size.y * 0.25f, wb.center.z); snow.transform.rotation = Quaternion.LookRotation(facing);
            snow.transform.localScale = new Vector3(Mathf.Max(0.5f, Mathf.Min(wb.size.x, wb.size.z) * 0.9f), Mathf.Max(0.18f, wb.size.y * 0.45f), Mathf.Max(0.6f, Mathf.Max(wb.size.x, wb.size.z) * 0.85f));
            snow.GetComponent<MeshRenderer>().sharedMaterial = snowMat; b.Cap = snow.transform;
            // the marker: a rifle stuck upright beside it, a silhouette above the snow
            var side = Vector3.Cross(Vector3.up, facing); var mAt = at + side * 0.7f + facing * R(-0.4f, 0.4f); mAt.y = H(mAt.x, mAt.z);
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(pole.GetComponent<Collider>()); pole.name = "marker"; pole.transform.SetParent(go.transform, true);
            pole.transform.position = mAt + Vector3.up * (S.markerM * 0.5f - 0.15f); pole.transform.rotation = Quaternion.Euler(R(-12f, 12f), R(0f, 360f), R(-12f, 12f)); pole.transform.localScale = new Vector3(0.06f, S.markerM * 0.5f, 0.06f);
            pole.GetComponent<MeshRenderer>().sharedMaterial = dark;
            var stock = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(stock.GetComponent<Collider>()); stock.transform.SetParent(pole.transform, false); stock.transform.localPosition = new Vector3(0f, 0.75f, 0f); stock.transform.localScale = new Vector3(2.2f, 0.18f, 1.2f); stock.GetComponent<MeshRenderer>().sharedMaterial = dark;
            Bodies.Add(b);
        }
        void Ring(Vector3 p)
        {
            for (int i = 0; i < 8; i++)
            {
                var q = p + Dir(i * 45f) * 0.55f; q.y = H(q.x, q.z);
                var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(s.GetComponent<Collider>()); s.transform.SetParent(root, false); s.transform.position = q; s.transform.localScale = new Vector3(0.22f, 0.14f, 0.2f); s.GetComponent<MeshRenderer>().sharedMaterial = stone;
            }
            for (int i = 0; i < 2; i++)
            {
                var l = GameObject.CreatePrimitive(PrimitiveType.Capsule); Destroy(l.GetComponent<Collider>()); l.transform.SetParent(root, false); l.transform.position = p + Vector3.up * 0.04f; l.transform.rotation = Quaternion.Euler(90f, i * 70f + 20f, 0f); l.transform.localScale = new Vector3(0.07f, 0.3f, 0.07f); l.GetComponent<MeshRenderer>().sharedMaterial = charred;
            }
        }

        // the mannequin baked once per pose into a plain mesh (sitting: thighs forward, knees down, a slumped back and head)
        Mesh Bake(bool sit)
        {
            var pan = one.Valley.Player.GetComponentInChildren<Animator>(); GameObject prefab = pan ? pan.gameObject : null; // the player's own (plain grey) body, copied
            if (!prefab) return null;
            var go = Instantiate(prefab, new Vector3(0f, -500f, 0f), Quaternion.identity); go.transform.localScale = prefab.transform.lossyScale;
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false;
            var an = go.GetComponentInChildren<Animator>(); if (an) an.enabled = false;
            if (sit && an && an.isHuman)
            {
                var right = go.transform.right;
                void Turn(HumanBodyBones hb, float deg) { var t = an.GetBoneTransform(hb); if (t) t.Rotate(right, deg, Space.World); }
                Turn(HumanBodyBones.LeftUpperLeg, -85f); Turn(HumanBodyBones.RightUpperLeg, -85f); Turn(HumanBodyBones.LeftLowerLeg, 85f); Turn(HumanBodyBones.RightLowerLeg, 85f);
                Turn(HumanBodyBones.Spine, 18f); Turn(HumanBodyBones.Head, 30f); Turn(HumanBodyBones.LeftUpperArm, 0f);
            }
            var smr = go.GetComponentInChildren<SkinnedMeshRenderer>(); Mesh m = null;
            if (smr)
            {
                var baked = new Mesh(); smr.BakeMesh(baked, true);
                var v = baked.vertices; var toRoot = go.transform.worldToLocalMatrix * Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
                for (int i = 0; i < v.Length; i++) v[i] = toRoot.MultiplyPoint3x4(v[i]);
                m = new Mesh { name = sit ? "dead sitting" : "dead lying", indexFormat = baked.indexFormat }; m.vertices = v; m.triangles = baked.triangles; m.RecalculateNormals(); m.RecalculateBounds(); Destroy(baked);
            }
            Destroy(go);
            return m;
        }
        static Material Mat(Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.08f); return m; }
    }
}
