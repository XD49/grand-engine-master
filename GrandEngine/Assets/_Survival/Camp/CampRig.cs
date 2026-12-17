using System.Collections.Generic;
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
        public int Planted { get; private set; }
        LoopCraft craft; bool stonesDue;

        void Awake()
        {
            ns = GetComponent<NightScene>(); loop = GetComponent<LoopRig>(); rig = GetComponent<WoodFireRig>(); var T0 = FindAnyObjectByType<TerrainOne>();
            if (!settings) { Debug.LogError("CAMP: CampSettings missing"); enabled = false; return; }
            if (!GetComponent<PitScorch>()) gameObject.AddComponent<PitScorch>().settings = settings;
            if (!GetComponent<DayFog>()) gameObject.AddComponent<DayFog>(); // FOG-DAY 2 (director 12-17): the near fade + the drifting tail
            if (ns && ns.settings) { ns.settings = Instantiate(ns.settings); ns.settings.snagM = (float[])settings.thinDeadM.Clone(); if (T0 && T0.Settings && T0.Settings.dayFogOn) ns.settings.fog = Vector2.zero; } // FOG-DAY: the land's day sight, not the night scene's 3-27 m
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

        float hideAt;
        void HideItems()
        {
            if (Time.time < hideAt || settings.hideItemIds == null || settings.hideItemIds.Length == 0) return; hideAt = Time.time + 1f;
            foreach (var it in FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) if (it.gameObject.activeSelf && System.Array.IndexOf(settings.hideItemIds, it.Id) >= 0) it.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            HideItems();
            if (!ns || !ns.Done || !rig || rig.W == null) return;
            if (!axe) axe = GetComponent<WoodAxe>(); if (!axe || axe.Trees.Count == 0) return;
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            if (LoopRig.NewForest(axe, ref plantedFor)) { Plant(); Planted++; if (!craft) stonesDue = true; } // a new forest (start or restart), not its first tree falling
            if (stonesDue && plantedFor != null) { stonesDue = false; LayStones(); }
        }

        bool Wet(float x, float z) => T.Gen.WaterLevel(x, z) > T.Gen.Height(x, z) + 0.05f;
        float H(float x, float z) => T.Gen.Height(x, z);
        bool Steep(Vector3 a, Vector3 b) { float d = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)); return d > 0.01f && Mathf.Atan2(Mathf.Abs(H(b.x, b.z) - H(a.x, a.z)), d) * Mathf.Rad2Deg > settings.landSteepDeg; }
        // dry and walkable from home to `to` (no water crossed, no step steeper than landSteepDeg), and `clear` m from any water there
        public bool Reachable(Vector3 to, float clear)
        {
            var home = HomeAt; float len = Vector2.Distance(new Vector2(home.x, home.z), new Vector2(to.x, to.z)); int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f));
            var prev = home;
            for (int i = 1; i <= n; i++) { var p = Vector3.Lerp(home, to, i / (float)n); if (Wet(p.x, p.z) || Steep(prev, p)) return false; prev = p; }
            for (int a = 0; a < 8 && clear > 0f; a++) { float r = a * Mathf.PI / 4f; if (Wet(to.x + Mathf.Sin(r) * clear, to.z + Mathf.Cos(r) * clear)) return false; }
            return true;
        }
        public Vector3 HomeAt => ns && ns.Done ? ns.StartAt : Vector3.zero;

        // the land side: per bearing the dry, walkable run out from home (to landLookM); the best run, smoothed over its neighbours
        void Land()
        {
            int nb = Mathf.Max(8, settings.bearings); var reach = new float[nb];
            for (int b = 0; b < nb; b++)
            {
                float a = b * 2f * Mathf.PI / nb; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var prev = Vector3.zero; float r = 0f;
                for (float m = 2f; m <= settings.landLookM; m += 2f) { var p = d * m; if (Wet(p.x, p.z) || Steep(prev, p)) break; r = m; prev = p; }
                reach[b] = r;
            }
            int best = 0; float bs = -1f;
            for (int b = 0; b < nb; b++) { float s = reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; if (s > bs) { bs = s; best = b; } }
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
                        float a = R() * 360f; var at = OnGround(HomeAt + Quaternion.Euler(0f, a, 0f) * Vector3.forward * Mathf.Lerp(settings.stonesFromM, settings.stonesToM, R()));
                        if (Vector2.Distance(new Vector2(at.x, at.z), new Vector2(camp.x, camp.z)) < 4f || !Reachable(at, settings.stonesDryM)) continue;
                        var th = items.SetByHand(id, at, R() * 360f, k); if (th) Stones.Add(th); break;
                    }
                }
            }
            Debug.Log($"CAMP stones: {Stones.Count} laid by home");
        }
    }
}
