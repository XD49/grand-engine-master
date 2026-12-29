using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1 (the director, 29 Dec): "hauling is also all link to weight and speed". The numbers of the one rule.
    // The switch is byWeight. Off (the play world): hauling is as he played it. On (the playground): the rule below.
    // Every number here is a stand-in of mine, not play-tested. Their rows are haul.* in Balance/numbers.csv.
    [Serializable]
    public sealed class HaulRules
    {
        [Tooltip("The switch. Off: hauling as it was before HAUL-WEIGHT-1")] public bool byWeight;
        [Header("What a piece weighs, kg in a cubic metre")]
        public float woodKgM3 = 500f;
        public float rockKgM3 = 2600f;
        public float oreKgM3 = 4000f;
        public float metalKgM3 = 7800f;
        public float plankKgM3 = 500f;
        public float plateKgM3 = 7800f;
        [Header("What a way of carrying takes of the weight (the hands take all of it)")]
        [Tooltip("The hands and arms hold this much, kg; a heavier piece is dragged")] public float handsKg = 40f;
        [Tooltip("The pack: this share of its weight counts")] public float packShare = 0.25f;
        [Tooltip("Dragging a piece by its end: this share of its weight counts")] public float dragShare = 0.35f;
        [Tooltip("...and this much more for each metre of loose snow under it")] public float dragLoose = 0.6f;
        [Tooltip("The sledge: this share of the weight on it (and its own) counts")] public float sledgeShare = 0.1f;
        [Tooltip("...and this much more for each metre of loose snow under it")] public float sledgeLoose = 0.3f;
        [Tooltip("The sledge holds this much, kg")] public float sledgeKg = 300f;
        [Header("The one curve past 50 kg: his speed, times (up to 50 kg it is the Move rules' own)")]
        public float speedAt100 = 0.3f;
        public float speedAt200 = 0.15f;
        [Header("Pieces far off become data")]
        [Tooltip("Cold pieces at rest farther than this from him have no body and are not looked at, m (0: never; the crash world keeps 0, its fallen wood counts its own pieces)")] public float parkM;

        [Header("The camera while a rope or a log is in his hand (off until the director has judged it)")]
        [Tooltip("The switch of its own. Off: the camera as it is")] public bool camera;
        [Tooltip("This much further back, m")] public float cameraBack = 7.2f;
        [Tooltip("This much higher, m")] public float cameraUp = 0.5f;
        [Tooltip("Looking this much further down, deg")] public float cameraDown = 4f;
        [Tooltip("In and out over this time, s")] public float cameraS = 0.8f;

        [Header("Looking back at the load while a key is held (off until the director has judged it)")]
        [Tooltip("The switch of its own")] public bool lookBack;
        [Tooltip("The picture is taken from this far in front of him, m")] public float lookFront = 3f;
        [Tooltip("...this far to his right, m")] public float lookSide = 2.2f;
        [Tooltip("...and this high over his feet, m")] public float lookUp = 2.4f;
        [Tooltip("Round and back over this time, s")] public float lookS = 0.35f;

        [Header("SMALL-DROPS-LOOK-1: how fat the small things that lie about are drawn (the look only)")]
        [Tooltip("0: as he played it, 1: fat, 2: fatter")] public float dropStep;
        public float stick1 = 1.6f;
        public float stick2 = 2.2f;
        public float kindling1 = 1.6f;
        public float kindling2 = 2.2f;
        public float stone1 = 1.15f;
        public float stone2 = 1.35f;

        /// <summary>The one set in use (the crash world's sheet and the playground write into it)</summary>
        public static HaulRules Live { get; private set; } = new HaulRules();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Live = new HaulRules();

        public sealed class Row
        {
            public string Name;
            public Func<HaulRules, float> Get;
            public Action<HaulRules, float> Set;
        }
        static Row R(string name, Func<HaulRules, float> get, Action<HaulRules, float> set) => new Row { Name = name, Get = get, Set = set };
        /// <summary>The names in the sheet and their homes: one list for the crash world and the playground</summary>
        public static readonly Row[] Rows =
        {
            R("haul.by_weight", r => r.byWeight ? 1f : 0f, (r, v) => r.byWeight = v > 0.5f),
            R("haul.wood_kg_m3", r => r.woodKgM3, (r, v) => r.woodKgM3 = v),
            R("haul.rock_kg_m3", r => r.rockKgM3, (r, v) => r.rockKgM3 = v),
            R("haul.ore_kg_m3", r => r.oreKgM3, (r, v) => r.oreKgM3 = v),
            R("haul.metal_kg_m3", r => r.metalKgM3, (r, v) => r.metalKgM3 = v),
            R("haul.plank_kg_m3", r => r.plankKgM3, (r, v) => r.plankKgM3 = v),
            R("haul.plate_kg_m3", r => r.plateKgM3, (r, v) => r.plateKgM3 = v),
            R("haul.hands_kg", r => r.handsKg, (r, v) => r.handsKg = v),
            R("haul.pack_share", r => r.packShare, (r, v) => r.packShare = v),
            R("haul.drag_share", r => r.dragShare, (r, v) => r.dragShare = v),
            R("haul.drag_loose_per_m", r => r.dragLoose, (r, v) => r.dragLoose = v),
            R("haul.sledge_share", r => r.sledgeShare, (r, v) => r.sledgeShare = v),
            R("haul.sledge_loose_per_m", r => r.sledgeLoose, (r, v) => r.sledgeLoose = v),
            R("haul.sledge_limit_kg", r => r.sledgeKg, (r, v) => r.sledgeKg = v),
            R("haul.speed_at_100kg", r => r.speedAt100, (r, v) => r.speedAt100 = v),
            R("haul.speed_at_200kg", r => r.speedAt200, (r, v) => r.speedAt200 = v),
            R("haul.park_m", r => r.parkM, (r, v) => r.parkM = v),
            R("haul.camera", r => r.camera ? 1f : 0f, (r, v) => r.camera = v > 0.5f),
            R("haul.camera_back_m", r => r.cameraBack, (r, v) => r.cameraBack = v),
            R("haul.camera_up_m", r => r.cameraUp, (r, v) => r.cameraUp = v),
            R("haul.camera_down_deg", r => r.cameraDown, (r, v) => r.cameraDown = v),
            R("haul.camera_s", r => r.cameraS, (r, v) => r.cameraS = v),
            R("haul.look_back", r => r.lookBack ? 1f : 0f, (r, v) => r.lookBack = v > 0.5f),
            R("haul.look_front_m", r => r.lookFront, (r, v) => r.lookFront = v),
            R("haul.look_side_m", r => r.lookSide, (r, v) => r.lookSide = v),
            R("haul.look_up_m", r => r.lookUp, (r, v) => r.lookUp = v),
            R("haul.look_s", r => r.lookS, (r, v) => r.lookS = v),
            R("drops.step", r => r.dropStep, (r, v) => r.dropStep = v),
            R("drops.stick_1", r => r.stick1, (r, v) => r.stick1 = v),
            R("drops.stick_2", r => r.stick2, (r, v) => r.stick2 = v),
            R("drops.kindling_1", r => r.kindling1, (r, v) => r.kindling1 = v),
            R("drops.kindling_2", r => r.kindling2, (r, v) => r.kindling2 = v),
            R("drops.stone_1", r => r.stone1, (r, v) => r.stone1 = v),
            R("drops.stone_2", r => r.stone2, (r, v) => r.stone2 = v),
        };
        /// <summary>The haul rows of the sheet's text written into these rules; how many were found</summary>
        public int Read(string csv)
        {
            int n = 0;
            foreach (var line in csv.Split('\n'))
            {
                if (!line.StartsWith("haul.", StringComparison.Ordinal) && !line.StartsWith("drops.", StringComparison.Ordinal)) continue;
                var c = line.Split(',');
                var row = Array.Find(Rows, r => r.Name == c[0].Trim());
                if (row == null || c.Length < 2) continue;
                if (!float.TryParse(c[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) continue;
                row.Set(this, v);
                n++;
            }
            return n;
        }

        /// <summary>What a load on the ground counts for on him, kg: its weight x (its share + the loose snow under it + the uphill part)</summary>
        public static float Pulled(float kg, float share, float loosePerM, float looseM, float slopeDeg)
        {
            float up = Mathf.Max(0f, Mathf.Sin(slopeDeg * Mathf.Deg2Rad));
            return kg * (share + loosePerM * Mathf.Max(0f, looseM) + up);
        }
        /// <summary>The Move rules' load curve carried on past its last point</summary>
        public Vector2[] Carried(Vector2[] own)
        {
            var l = new List<Vector2>(own);
            float x = l.Count > 0 ? l[l.Count - 1].x : 0f;
            float y = l.Count > 0 ? l[l.Count - 1].y : 1f;
            if (x < 100f) l.Add(new Vector2(100f, Mathf.Min(y, speedAt100)));
            if (x < 200f) l.Add(new Vector2(200f, Mathf.Min(y, Mathf.Min(speedAt100, speedAt200))));
            return l.ToArray();
        }

        /// <summary>"5 logs, 2 rocks · 61 kg, 12 sticks": the bulk pieces with the weight of all of them, then the counted things,
        /// which never show a weight (the director, 29 Dec)</summary>
        public static string Words(IReadOnlyList<(string name, int n)> bulk, float kg, IReadOnlyList<(string name, int n)> counted)
        {
            string s = Counts(bulk);
            if (s.Length > 0) s += " · " + Kg(kg);
            string c = Counts(counted);
            return s.Length > 0 && c.Length > 0 ? s + ", " + c : s + c;
        }
        static string Counts(IReadOnlyList<(string name, int n)> kinds)
        {
            string s = "";
            foreach (var (name, n) in kinds) s += (s.Length > 0 ? ", " : "") + n + " " + (n == 1 ? name : Many(name));
            return s;
        }
        static string Many(string name) => name == "kindling" || name == "metal" || name == "ore" ? name : name + "s";
        public static string Kg(float kg) => kg < 9.95f ? kg.ToString("0.#", CultureInfo.InvariantCulture) + " kg" : Mathf.RoundToInt(kg).ToString(CultureInfo.InvariantCulture) + " kg";
    }
}
