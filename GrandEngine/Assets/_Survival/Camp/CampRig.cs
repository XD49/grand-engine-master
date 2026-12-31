using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // CAMP-B (Lead 12-17): the camp round home on the river land (Survival_Loop).
    //   the land side: the bearing from home with the most dry, walkable ground; the wind is set to blow from it toward the water, so the
    //     night's own lay (he faces upwind, the fire ahead, the dead stand behind it) lands on the land side, never across the water;
    //   the burnt patch (WoodAxe.Standing.Burnt) just past the fire; the thin dead trees = the night's snags at 30-60 m (a per-run copy of
    //     its settings); one big tree 120-150 m out; stones within ~40 m of home set by hand through ItemsRig; the first frame's camera higher.
    // Per-run copies of the night's and the loop's settings (never the assets): the night's snags at the camp's distances, the loop's own
    // burnt patch off (this places it).
    [DefaultExecutionOrder(-100)]
    public sealed class CampRig : MonoBehaviour
    {
        public CampSettings settings;

        OneRig one; TerrainOne T; NightScene ns; WoodFireRig rig; LoopRig loop; WoodAxe axe; ItemsRig items;
        TerrainGen landFor; WoodAxe.Standing plantedFor;
        public Vector3 LandDir { get; private set; } = Vector3.forward;
        public float LandReachM { get; private set; }
        public readonly List<WoodAxe.Standing> Burnt = new List<WoodAxe.Standing>();
        public WoodAxe.Standing Big => Bigs.Count > 0 ? Bigs[0] : null;
        public readonly List<WoodAxe.Standing> Bigs = new List<WoodAxe.Standing>();
        public readonly List<ItemThing> Stones = new List<ItemThing>();
        public WoodPiece Lying { get; private set; } // TIER-0: the thin dead tree lying whole by the fire
        public int Planted { get; private set; }
        public int StonesLaid { get; private set; } // PULL-1: the expedition lays its boulders after (ClearByHand clears them)
        LoopCraft craft; bool stonesDue;

        void Awake()
        {
            ns = GetComponent<NightScene>(); loop = GetComponent<LoopRig>(); rig = GetComponent<WoodFireRig>(); var T0 = FindAnyObjectByType<TerrainOne>();
            if (!settings) { Debug.LogError("CAMP: CampSettings missing"); enabled = false; return; }
            if (rig) rig.Fire.fuelLastsMul = settings.fuelLastsMul; // WOOD-PLENTY-1 (director 12-17)
            if (!GetComponent<PitScorch>()) gameObject.AddComponent<PitScorch>().settings = settings;
            if (!GetComponent<WindShelter>()) gameObject.AddComponent<WindShelter>().settings = settings; // WIND-1
            if (!GetComponent<FrozenDead>()) gameObject.AddComponent<FrozenDead>().settings = settings; // FROZEN-1
            // PLAIN-BODY: the body is chosen in ColdMannequin.Start (after every Awake): set its name here
            if (settings.plainBody) foreach (var mq in FindObjectsByType<ColdMannequin>(FindObjectsSortMode.None)) mq.body = settings.plainBodyName;
            if (!GetComponent<PostWall>()) gameObject.AddComponent<PostWall>(); // POST-WALL-1 (Lead 12-17): B wall mode, E sets a post
            if (!GetComponent<LoopSfx>()) gameObject.AddComponent<LoopSfx>(); // SFX-1 (Lead 12-17): placeholder sounds
            if (settings.expedition && !GetComponent<Expedition>()) gameObject.AddComponent<Expedition>().settings = settings; // PULL-1 (Lead 12-17)
            // FREE-DAY-1 (Lead 12-17): a death loses what he carried (LoopSettings.dropOnDeath off: lost, not dropped), matches given back
            if (ns) ns.Respawned += () => { var inv = GetComponent<GE.Survival.Loop.LoopInventory>() ?? FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); if (inv && !(loop && loop.settings && loop.settings.dropOnDeath)) inv.LoseAllOnDeath(); };
            if (PlayLog.Human && !GetComponent<PlayLog>()) gameObject.AddComponent<PlayLog>(); // PLAYLOG-1 + PAUSE-1 (Lead 12-17): human play only
            if (!GetComponent<DayFog>()) gameObject.AddComponent<DayFog>(); // FOG-DAY 2 (director 12-17): the near fade + the drifting tail
            if (ns && ns.settings) { ns.settings = Instantiate(ns.settings); ns.settings.snagM = (float[])settings.thinDeadM.Clone(); ns.settings.deadfall.snagPieces *= Mathf.Max(1, settings.piecesMul); ns.settings.deadfall.standPieces *= Mathf.Max(1, settings.piecesMul); if (T0 && T0.Settings && T0.Settings.dayFogOn) ns.settings.fog = Vector2.zero; } // FOG-DAY: the land's day sight, not the night scene's 3-27 m
            if (loop && loop.settings)
            {
                loop.settings = Instantiate(loop.settings); loop.settings.burntCount = 0; loop.settings.streamStandIn = false; // the stones are this camp's, on the real bank
                var inv = GetComponent<LoopInventory>(); if (inv) inv.settings = loop.settings;
                craft = GetComponent<LoopCraft>(); if (craft) { craft.settings = loop.settings; craft.Replanted += _ => stonesDue = true; } // start and each R: lay them again
            }
        }

        void Update()
        {
            if (!one) { one = FindAnyObjectByType<OneRig>(); T = FindAnyObjectByType<TerrainOne>(); }
            if (!one || !T || T.Gen == null || !one.Snow) return;
            if (landFor != T.Gen) { landFor = T.Gen; Land(); plantedFor = null; }
            // until the camp stands for this land, the wind blows from the land side (the night lays on it); after that the wind is free
            if (plantedFor == null) one.Snow.WindDeg = Mathf.Repeat(Mathf.Atan2(LandDir.x, LandDir.z) * Mathf.Rad2Deg + 180f, 360f);
        }

        // OPEN-SPEED (Lead 12-17): the hidden ids go to ItemsRig.Hide once: their rows are skipped when a cell is made (no search each second)
        bool hideSet;
        void HideItems()
        {
            if (hideSet || settings.hideItemIds == null || settings.hideItemIds.Length == 0) return;
            if (!items) items = FindAnyObjectByType<ItemsRig>(); if (!items) return;
            items.Hide(settings.hideItemIds); hideSet = true;
        }

        // SIZE-C boulders (Lead 12-17): a x2.5 boulder (6 m) streamed in by Items must not land on the camp: any within the fire's clearance
        // (4 m + its half width), on the lying tree or on a camp tree is not drawn. A cheap physics look once a second round the camp
        float boulderLookT; readonly Collider[] boulderHits = new Collider[32];
        void KeepBouldersOff()
        {
            if (!items || ns == null || !ns.Done || Time.time < boulderLookT) return; boulderLookT = Time.time + 1f;
            var c = ns.Camp; int n = Physics.OverlapSphereNonAlloc(c, 4f + 3.2f + (Lying != null ? Vector3.Distance(Lying.A, Lying.B) + 3f : 0f), boulderHits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                var th = boulderHits[i] ? boulderHits[i].GetComponentInParent<ItemThing>() : null; if (!th || th.Id != "boulder" || !th.gameObject.activeSelf) continue;
                var f = new Vector2(th.transform.position.x, th.transform.position.z); float rr = 1.25f * GE.Survival.Core.SizeLook.Rock;
                bool bad = Vector2.Distance(f, new Vector2(c.x, c.z)) < 4f + rr || (Lying != null && DistSeg(f, Lying.A, Lying.B) < rr + 0.8f);
                if (!bad && axe) foreach (var t in axe.Trees) if (Vector2.Distance(f, new Vector2(t.At.x, t.At.z)) < rr + WoodAxe.TrunkR(t) + 0.3f) { bad = true; break; }
                if (bad) { th.gameObject.SetActive(false); BouldersKept++; }
            }
        }
        public int BouldersKept { get; private set; }
        void LateUpdate()
        {
            HideItems(); KeepBouldersOff();
            if (!ns || !ns.Done || !rig || rig.W == null) return;
            rig.PitPullM = settings.pitPullM; // CATCH-3: the lying tree's end let go over the pit slides onto the hot wood
            if (!axe) axe = GetComponent<WoodAxe>(); if (!axe || axe.Trees.Count == 0) return;
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            if (LoopRig.NewForest(axe, ref plantedFor)) { Plant(); Planted++; if (!craft) stonesDue = true; } // a new forest (start or restart), not its first tree falling
            if (stonesDue && plantedFor != null) { stonesDue = false; LayStones(); }
        }

        bool Wet(float x, float z) => T.Gen.WaterLevel(x, z) > T.Gen.Height(x, z) + 0.05f;
        float H(float x, float z) => T.Gen.Height(x, z);
        bool Steep(Vector3 a, Vector3 b) { float d = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)); return d > 0.01f && Mathf.Atan2(Mathf.Abs(H(b.x, b.z) - H(a.x, a.z)), d) * Mathf.Rad2Deg > settings.landSteepDeg; }
        // dry and walkable from home to `to` (no water crossed, no step steeper than landSteepDeg), and `clear` m from any water there
        // SIZE-C: a scaled rock keeps off the camp, the lying tree, the stones already laid and the planted trees (its half width rr + a gap)
        bool RockRoom(Vector3 at, float rr)
        {
            var f = new Vector2(at.x, at.z);
            var camp = ns.Camp; if (Vector2.Distance(f, new Vector2(camp.x, camp.z)) < 4f + rr) return false;
            if (Lying != null && DistSeg(f, Lying.A, Lying.B) < rr + 0.8f) return false;
            foreach (var s in Stones) if (s && Vector2.Distance(f, new Vector2(s.transform.position.x, s.transform.position.z)) < rr + 0.6f * s.transform.localScale.x + 0.5f) return false;
            if (axe) foreach (var t in axe.Trees) if (Vector2.Distance(f, new Vector2(t.At.x, t.At.z)) < rr + WoodAxe.TrunkR(t) + 0.5f) return false;
            return true;
        }
        public bool Reachable(Vector3 to, float clear) => Reachable(HomeAt, to, clear);
        public bool Reachable(Vector3 home, Vector3 to, float clear)
        {
            float len = Vector2.Distance(new Vector2(home.x, home.z), new Vector2(to.x, to.z)); int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f));
            var prev = home;
            for (int i = 1; i <= n; i++) { var p = Vector3.Lerp(home, to, i / (float)n); if (Wet(p.x, p.z) || Steep(prev, p)) return false; prev = p; }
            for (int a = 0; a < 8 && clear > 0f; a++) { float r = a * Mathf.PI / 4f; if (Wet(to.x + Mathf.Sin(r) * clear, to.z + Mathf.Cos(r) * clear)) return false; }
            return true;
        }
        /// <summary>BOX-LOOT-1: every place he can walk to from here within so many metres, on dry ground and no steeper than Reachable allows, round what stands in the way; how long the walk is, m, or -1</summary>
        public System.Func<Vector3, float> WalksFrom(Vector3 from, float within)
        {
            const float Step = 2f; int r = Mathf.CeilToInt(within / Step), n = 2 * r + 1; var far = new float[n * n]; for (int i = 0; i < far.Length; i++) far[i] = -1f;
            Vector3 At(int i, int j) { float x = from.x + (i - r) * Step, z = from.z + (j - r) * Step; return new Vector3(x, 0f, z); }
            var todo = new Queue<int>(); far[r * n + r] = 0f; todo.Enqueue(r * n + r);
            while (todo.Count > 0)
            {
                int c = todo.Dequeue(), ci = c % n, cj = c / n; var p = At(ci, cj);
                for (int k = 0; k < 9; k++)
                {
                    int di = k % 3 - 1, dj = k / 3 - 1, i = ci + di, j = cj + dj; if ((di == 0 && dj == 0) || i < 0 || j < 0 || i >= n || j >= n) continue;
                    float d = far[c] + Step * (di != 0 && dj != 0 ? 1.4142f : 1f); int q = j * n + i; if (far[q] >= 0f && far[q] <= d + 0.01f) continue;
                    var o = At(i, j); if (!T.Ground.Contains(o.x, o.z) || Wet(o.x, o.z) || Steep(p, o)) continue; far[q] = d; todo.Enqueue(q);
                }
            }
            return to => { int i = Mathf.RoundToInt((to.x - from.x) / Step) + r, j = Mathf.RoundToInt((to.z - from.z) / Step) + r; return i < 0 || j < 0 || i >= n || j >= n ? -1f : far[j * n + i]; };
        }
        public Vector3 HomeAt => ns && ns.Done ? ns.StartAt : Vector3.zero;

        // the land side: per bearing the dry, walkable run out from home (to landLookM); the best run, smoothed over its neighbours
        public static float[] LandReach(TerrainGen g, Vector3 site, CampSettings settings)
        {
            int nb = Mathf.Max(8, settings.bearings); var reach = new float[nb];
            for (int b = 0; b < nb; b++)
            {
                float a = b * 2f * Mathf.PI / nb; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var o = site; var prev = o; float r = 0f;
                for (float m = 2f; m <= settings.landLookM; m += 2f) { var p = o + d * m; float hp = g.BareHeight(p.x, p.z); if (g.WaterLevel(p.x, p.z) > hp + 0.05f || Mathf.Atan2(Mathf.Abs(hp - g.BareHeight(prev.x, prev.z)), 2f) * Mathf.Rad2Deg > settings.landSteepDeg) break; r = m; prev = p; } // CRASH-REBUILD-1: the wind reads the BARE land, so a landmark cut into the land never turns it
                reach[b] = r;
            }
            return reach;
        }
        void Land()
        {
            var reach = LandReach(T.Gen, T.StartSite, settings); int nb = reach.Length; // PULL-1: round the start site
            int best = LandSide.Best(T.Gen, reach);
            float ab = best * 2f * Mathf.PI / nb; LandDir = new Vector3(Mathf.Sin(ab), 0f, Mathf.Cos(ab)); LandReachM = reach[best];
            Debug.Log($"CAMP land side: bearing {ab * Mathf.Rad2Deg:0} deg, dry and walkable {LandReachM:0} m out (of {settings.landLookM:0})");
        }

        void Plant()
        {
            var rng = new System.Random(T.Seed * 131 + 5); float R() => (float)rng.NextDouble();
            var camp = ns.Camp; var up = ns.Upwind.sqrMagnitude > 0.5f ? ns.Upwind.normalized : LandDir;
            Vector3 OnGround(Vector3 p) { p.y = H(p.x, p.z); return p; }
            // the burnt patch, just past the fire
            Burnt.Clear(); var ls = loop ? loop.settings : null;
            float butt = ls ? ls.burntButtCm : 9f, top = ls ? ls.burntTopCm : 4f, h = ls ? ls.burntH : 3.5f;
            for (int i = 0; i < settings.burntCount; i++)
            {
                float u = settings.burntCount > 1 ? i / (settings.burntCount - 1f) : 0.5f;
                for (int tr = 0; tr < 20; tr++)
                {
                    float deg = Mathf.Lerp(-settings.burntSpreadDeg, settings.burntSpreadDeg, u) + (R() - 0.5f) * (tr == 0 ? 10f : 40f);
                    var at = OnGround(camp + Quaternion.Euler(0f, deg, 0f) * up * Mathf.Lerp(settings.burntFromM, settings.burntToM, R()));
                    bool near = false; foreach (var o in Burnt) if (Vector2.Distance(new Vector2(o.At.x, o.At.z), new Vector2(at.x, at.z)) < 1.5f) near = true;
                    if (near || !Reachable(at, 1f)) continue;
                    var t = axe.PlantAt(at, butt, top, h, "burnt"); t.Burnt = true; Burnt.Add(t); break;
                }
            }
            // the big trees (director 12-17): one at each distance of bigAtM from the fire, the way the burnt arc goes (upwind), on
            // ground walked to from home with no water or steep step crossed, clear of the burnt trees and the thin dead ones
            Bigs.Clear();
            foreach (float dist in settings.bigAtM)
            {
                for (int tr = 0; tr < 80; tr++)
                {
                    float deg = (R() * 2f - 1f) * settings.bigSpreadDeg * (tr < 40 ? 1f : 2f);
                    var at = OnGround(camp + Quaternion.Euler(0f, deg, 0f) * up * (dist + (R() * 2f - 1f) * settings.bigBandM));
                    bool near = false; var a2 = new Vector2(at.x, at.z);
                    foreach (var o in Burnt) if (Vector2.Distance(new Vector2(o.At.x, o.At.z), a2) < settings.bigClearM) near = true;
                    foreach (var o in Bigs) if (Vector2.Distance(new Vector2(o.At.x, o.At.z), a2) < settings.bigClearM) near = true;
                    foreach (var o in ns.Snags) if (Vector2.Distance(new Vector2(o.At.x, o.At.z), a2) < settings.bigClearM) near = true;
                    if (near || !Reachable(at, 2f)) continue;
                    Bigs.Add(axe.PlantAt(at, settings.bigButtCm, settings.bigTopCm, settings.bigH, "big tree")); break;
                }
            }
            // TIER-0 (director 12-17): one thin dead tree lying whole on the snow lyingFromM-lyingToM from the fire, across the line out
            // (every point of it in the band), clear of the pit, the burnt trees and water: the first act is a haul. The felled-tree piece
            // of Night1 as it is (one "trunk" piece, the snag's size)
            if (Lying != null) { rig.W.Pieces.Remove(Lying); Lying = null; }
            if (settings.lyingTree && rig)
            {
                var sn = ns.Snags.Count > 0 ? ns.Snags[0] : null; float bc = sn != null ? sn.ButtCm : settings.lyingButtCm, tc = sn != null ? sn.TopCm : settings.lyingTopCm;
                float len = Mathf.Min(sn != null ? sn.H : settings.lyingLenM, 2f * Mathf.Sqrt(Mathf.Max(0f, settings.lyingToM * settings.lyingToM - settings.lyingFromM * settings.lyingFromM)) - 0.2f);
                float mid = Mathf.Max(settings.lyingFromM + 0.3f, Mathf.Sqrt(Mathf.Max(0f, settings.lyingToM * settings.lyingToM - len * len * 0.25f)) - 0.2f);
                foreach (float deg in new[] { 90f, -90f, 120f, -120f, 150f, -150f, 180f, 60f, -60f })
                {
                    var outw = Quaternion.Euler(0f, deg, 0f) * up; var across = Vector3.Cross(Vector3.up, outw).normalized;
                    var m = OnGround(camp + outw * mid); var a = OnGround(m - across * len * 0.5f); var b = OnGround(m + across * len * 0.5f);
                    bool ok = Reachable(a, 1f) && Reachable(b, 1f) && Reachable(m, 1f);
                    foreach (var o in Burnt) { var f = new Vector2(o.At.x, o.At.z); if (DistSeg(f, a, b) < settings.lyingClearM) ok = false; }
                    if (!ok) continue;
                    var cut = axe.Cut; float kg = WoodCut.FrustumKg(cut, bc, tc, len), cm = WoodCut.EqCm(cut, kg, len);
                    var p = rig.W.MakeOf("trunk", cm, len, rig.startWet, a, b); rig.W.Pieces.Add(p); rig.PlaceAt(p, m, across); Lying = p;
                    Debug.Log($"CAMP lying tree: {bc:0}/{tc:0} cm x {len:0.0} m ({kg:0} kg, as {cm:0} cm), {Vector2.Distance(new Vector2(m.x, m.z), new Vector2(camp.x, camp.z)):0.0} m from the fire at {deg:0} deg off upwind");
                    break;
                }
                if (Lying == null) Debug.LogWarning("CAMP lying tree: no place found");
            }
            // the first frame: the camera a little higher, looking down at the fire
            if (Planted == 0 && one.Valley.Camera) one.Valley.Camera.Pitch = settings.startPitchDeg;
            // the start view (Lead 12-17): to one side of the camera -> fire line, ~2.5 m from it, facing upwind: the fire beside his body
            // on screen, the burnt patch behind it. Only right after a lay (he is still by the start point), never mid-play
            var pl = one.Valley.Player.transform;
            if (one.Move && Vector2.Distance(new Vector2(pl.position.x, pl.position.z), new Vector2(ns.StartAt.x, ns.StartAt.z)) < 1.5f)
            {
                var side = Vector3.Cross(Vector3.up, up).normalized;
                var st = OnGround(camp - up * settings.startBackM - side * settings.startSideM); float yaw = Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg;
                one.Move.Place(st, yaw); if (one.Valley.Camera) { one.Valley.Camera.Yaw = yaw; one.Valley.Camera.Pitch = settings.startPitchDeg; }
            }
            Debug.Log($"CAMP planted: land side {Mathf.Atan2(LandDir.x, LandDir.z) * Mathf.Rad2Deg:0} deg, burnt {Burnt.Count}/{settings.burntCount}, big trees {Bigs.Count}/{settings.bigAtM.Length} at {string.Join(", ", Bigs.ConvertAll(b => $"{Vector2.Distance(new Vector2(camp.x, camp.z), new Vector2(b.At.x, b.At.z)):0} m"))} from the fire");
        }

        static float DistSeg(Vector2 p, Vector3 a3, Vector3 b3) { var a = new Vector2(a3.x, a3.z); var ab = new Vector2(b3.x, b3.z) - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return Vector2.Distance(p, a + ab * t); }
        // the stones by home: the same places each time (seeded), so an edge rock keeps its key and its flakes come back on R
        void LayStones()
        {
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            var rng = new System.Random(T.Seed * 977 + 3); float R() => (float)rng.NextDouble(); var camp = ns.Camp;
            Vector3 OnGround(Vector3 p) { p.y = H(p.x, p.z); return p; }
            Stones.Clear();
            if (items)
            {
                items.ClearByHand();
                for (int k = 0; k < settings.cobbles + settings.edgeRocks + settings.reedTufts; k++)
                {
                    string id = k < settings.edgeRocks ? settings.edgeRockId : k < settings.edgeRocks + settings.cobbles ? settings.cobbleId : settings.reedsId;
                    for (int tr = 0; tr < 60; tr++)
                    {
                        float a = R() * 360f; bool cob = id == settings.cobbleId; int ci = k - settings.edgeRocks; // TIER-0: the cobbles by the fire
                        float r = cob ? (ci == 0 ? Mathf.Lerp(settings.firstCobbleFromM, settings.firstCobbleToM, R()) : Mathf.Lerp(settings.firstCobbleToM + 1f, settings.cobblesNearM, R())) : Mathf.Lerp(settings.stonesFromM, settings.stonesToM, R());
                        var at = OnGround((cob ? camp : HomeAt) + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r);
                        if ((!cob && Vector2.Distance(new Vector2(at.x, at.z), new Vector2(camp.x, camp.z)) < 4f) || !Reachable(at, cob ? 0.5f : settings.stonesDryM)) continue;
                        if (cob && Lying != null && DistSeg(new Vector2(at.x, at.z), Lying.A, Lying.B) < 0.6f) continue;
                        bool rock = id == settings.edgeRockId; float rk = GE.Survival.Core.SizeLook.Rock, rr = 0.6f * rk; // SIZE-C: an edge rock's half width, scaled
                        if (rock && rk != 1f && !RockRoom(at, rr)) continue;
                        var th = items.SetByHand(id, at, R() * 360f, k); if (th) Stones.Add(th); break; // ItemShapes scales the rock (d87bdc4c)
                    }
                }
            }
            Debug.Log($"CAMP stones: {Stones.Count} laid by home"); StonesLaid++;
        }
    }
}
