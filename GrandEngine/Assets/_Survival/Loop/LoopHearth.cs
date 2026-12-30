using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.HearthSheetRows))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: a stone hearth, a ring of heavy stones built round a fire. It is no rule of its own: each of its stones is told to
    // Fire's rocks (FireRocks.Find) with its real weight, and the one heat rule does the rest. A heavier stone holds more heat and loses it
    // slower, so the hearth stays warm longer than a ring of cobbles. The loose ring is not touched.
    // It needs fire.rocks and fire.hot_stones on: without them its stones are only stones.
    // Behind item.hearth, off: this object does not exist and Find is ItemsRig's own.
    // It is paid by the weight of the rocks, not by their count. Not kept in a save (nor are the slabs and walls today).
    [Serializable]
    public sealed class HearthSettings
    {
        // rock it takes, kg
        public float kg = 40f;
        public float stones = 8f;
        // from the flames to the ring's middle line, m: near enough to touch them
        public float gapM = 0.12f;
        public float leastR = 0.45f;
        public float mostR = 1.1f;
        public float reachM = 3.5f;
    }

    static class HearthSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<HearthSettings>(() => new[] { LoopHearth.S });
            SheetRows.H<HearthSettings>("item.hearth_kg", s => s.kg, (s, v) => s.kg = v);
            SheetRows.H<HearthSettings>("item.hearth_stones", s => s.stones, (s, v) => s.stones = v);
            SheetRows.SwStatic("item.hearth", () => LoopHearth.On, v => LoopHearth.On = v);
        }
    }

    // the ring as numbers, no scene in it (tested alone)
    public static class HearthRule
    {
        /// <summary>The pieces of rock of this weight each it takes</summary>
        public static int Pieces(float kg, float eachKg) => eachKg <= 0f ? 0 : Mathf.CeilToInt(kg / eachKg - 1e-3f);

        public static float Radius(HearthSettings s, float fireR) => Mathf.Clamp(fireR + s.gapM, s.leastR, s.mostR);

        /// <summary>One stone's size, m: wide along the ring, of its weight and density</summary>
        public static Vector3 Size(float kg, float kgM3)
        {
            // 1.5 : 1 : 1.1 (along, high, across)
            float a = Mathf.Pow(kg / Mathf.Max(1f, kgM3) / (1.5f * 1f * 1.1f), 1f / 3f);
            return new Vector3(1.5f * a, a, 1.1f * a);
        }

        public static Vector3 At(Vector3 middle, float r, int i, int n)
        {
            float t = Mathf.PI * 2f * i / Mathf.Max(1, n);
            return middle + new Vector3(Mathf.Sin(t) * r, 0f, Mathf.Cos(t) * r);
        }
    }

    [DefaultExecutionOrder(-539)]
    public sealed class LoopHearth : MonoBehaviour, IBuildExtra
    {
        public const string RockId = "cobble";

        public static readonly HearthSettings S = new HearthSettings();
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                if (Application.isPlaying) Match();
            }
        }
        public static LoopHearth I { get; private set; }

        public sealed class Hearth
        {
            public Vector3 At;
            public float R;
            public int Paid;
            public Transform Root;
            public readonly List<FireRocks.Stone> Stones = new List<FireRocks.Stone>();
        }

        public readonly List<Hearth> All = new List<Hearth>();

        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        int made;
        Material rock;
        Action<Vector3, float, List<FireRocks.Stone>> loose;
        Action<Vector3, float, List<FireRocks.Stone>> mine;
        Func<object, bool> looseLies;
        Func<object, bool> mineLies;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Hearths", typeof(LoopHearth)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            BuildExtras.All.Add(this);
            mine = Find;
            mineLies = o => o is Transform t ? t : looseLies != null && looseLies(o);
        }

        void OnDestroy()
        {
            BuildExtras.All.Remove(this);
            Clear();
            if (FireRocks.Find == mine) FireRocks.Find = loose;
            if (FireRocks.Lies == mineLies) FireRocks.Lies = looseLies;
            if (rock) Destroy(rock);
            if (I == this) I = null;
        }

        void Clear()
        {
            foreach (var h in All) if (h.Root) Destroy(h.Root.gameObject);
            All.Clear();
        }

        void Update()
        {
            if (!bag)
            {
                // a new world: the old one's hearths went with it
                Clear();
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return;
                rig = bag.GetComponent<WoodFireRig>();
                one = FindAnyObjectByType<OneRig>();
            }
            // ItemsRig sets both anew when it starts
            if (FireRocks.Find != mine)
            {
                loose = FireRocks.Find;
                FireRocks.Find = mine;
            }
            if (FireRocks.Lies != mineLies)
            {
                looseLies = FireRocks.Lies;
                FireRocks.Lies = mineLies;
            }
        }

        // the loose cobbles first, as before, then the hearths' stones
        void Find(Vector3 c, float r, List<FireRocks.Stone> into)
        {
            loose?.Invoke(c, r, into);
            foreach (var h in All)
            {
                float dx = h.At.x - c.x;
                float dz = h.At.z - c.z;
                if (h.Root && dx * dx + dz * dz <= r * r) into.AddRange(h.Stones);
            }
        }

        // ---------------- the build mode's side ----------------
        static float EachKg => Mathf.Max(0.1f, HaulStock.HandRockKg);
        public int Need => HearthRule.Pieces(S.kg, EachKg);
        float PackKg => bag && bag.Ready ? bag.Inv.CountOf(RockId) * EachKg : 0f;
        float HaveKg => PackKg + (bag && bag.Ready ? HaulStock.KgNear("rock", one.Valley.Player.transform.position, S.reachM) : 0f);
        public string Cost => $"{S.kg:0} kg of rock, you have {HaveKg:0} kg in the pack and by you";

        string IBuildExtra.Name => "STONE HEARTH";
        bool IBuildExtra.Ok(out string why) => Aim(out _, out _, out why);
        void IBuildExtra.Set(out string why) => Build(out why);
        bool IBuildExtra.Back(out string why)
        {
            why = "";
            var h = Aimed();
            return h != null && (TakeBack(h, out why) || why != "");
        }

        /// <summary>The fire he aims at that can take a hearth. why: what is wrong, in words</summary>
        public bool Aim(out Vector3 at, out float r, out string why)
        {
            at = default;
            r = 0f;
            why = "aim at a fire";
            if (!bag || !bag.Ready || rig.W == null) return false;
            var me = one.Valley.Player.transform.position;
            WoodGroup best = null;
            float bestM = float.MaxValue;
            foreach (var g in rig.W.Groups)
            {
                if (g.Held || g.Burning <= 0 || !rig.AimedAtPit(new Vector2(g.At.x, g.At.z), g.Radius + 0.6f)) continue;
                float m = Flat(g.At, me);
                if (m >= bestM) continue;
                bestM = m;
                best = g;
            }
            if (best == null) return false;
            at = best.At;
            r = HearthRule.Radius(S, best.Radius);
            if (bestM > S.reachM)
            {
                why = "too far from the fire";
                return false;
            }
            foreach (var h in All)
            {
                if (Flat(h.At, at) > h.R + r) continue;
                why = "a hearth is there";
                return false;
            }
            why = "";
            return true;
        }

        /// <summary>Builds it at the fire he aims at and takes the rocks from the pack</summary>
        public Hearth Build(out string why)
        {
            if (!Aim(out var at, out float r, out why)) return null;
            int need = Need;
            int packed = Mathf.Min(need, bag.Inv.CountOf(RockId));
            float rest = S.kg - packed * EachKg;
            // the pack's rocks first, the rest from the ground and the sledge beside him: all of it or nothing
            if (rest > 0.01f && HaulStock.TakeKg("rock", rest, one.Valley.Player.transform.position, S.reachM) <= 0f)
            {
                why = $"the hearth needs {Cost}";
                return null;
            }
            for (int i = 0; i < packed; i++) bag.TakeOne(RockId);
            var h = Set(at, r);
            h.Paid = need;
            Sfx.Play("stone_drop_snow", h.At, 0.8f);
            Sfx.Play("stone_clack", h.At, 0.6f, 0.8f);
            rig.Say($"the hearth is built: {S.kg:0} kg of stone round the fire");
            return h;
        }

        /// <summary>Lays the ring, paid or not (tests)</summary>
        public Hearth Set(Vector3 at, float r)
        {
            int n = Mathf.Max(3, Mathf.RoundToInt(S.stones));
            float each = S.kg / n;
            var size = HearthRule.Size(each, Mathf.Max(1f, HeatRule.Of("rock").KgM3));
            var h = new Hearth { At = at, R = r, Root = new GameObject("stone hearth").transform };
            made++;
            for (int i = 0; i < n; i++)
            {
                var p = HearthRule.At(at, r, i, n);
                p.y = one.Valley.Ground.SurfaceHeight(p.x, p.z) + size.y * 0.35f;
                // no two alike: a few degrees, the same every time
                float yaw = 360f * i / n + (i * 37 % 17 - 8);
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                g.name = "hearth stone";
                g.transform.SetParent(h.Root, false);
                g.transform.SetPositionAndRotation(p, Quaternion.Euler(i * 23 % 11 - 5, yaw, i * 29 % 13 - 6));
                g.transform.localScale = size;
                Dress(g.GetComponent<MeshRenderer>());
                h.Stones.Add(new FireRocks.Stone { At = p, Yaw = yaw, Size = size, Thing = g.transform, Kg = each, Key = $"hearth:{made}:{i}" });
            }
            All.Add(h);
            return h;
        }

        /// <summary>The hearth under the crosshair, or null</summary>
        public Hearth Aimed()
        {
            foreach (var h in All)
            {
                if (h.Root && Flat(h.At, one.Valley.Player.transform.position) <= S.reachM + h.R && rig.AimedAtPit(new Vector2(h.At.x, h.At.z), h.R + 0.2f)) return h;
            }
            return null;
        }

        /// <summary>Takes it down: the rocks back in the pack. No room for all of them: it stays</summary>
        public bool TakeBack(Hearth h, out string why)
        {
            why = "";
            int got = 0;
            while (got < h.Paid && bag.Inv.Add(RockId, RockId) >= 0) got++;
            if (got < h.Paid)
            {
                while (got-- > 0) bag.TakeOne(RockId);
                why = "no room in the pack for its rocks";
                return false;
            }
            All.Remove(h);
            Destroy(h.Root.gameObject);
            Sfx.Play("stone_clack", h.At, 0.6f);
            return true;
        }

        // stand-in look: plain grey stone
        void Dress(MeshRenderer r)
        {
            if (!rock)
            {
                rock = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "hearth stone (stand-in)" };
                rock.SetColor("_BaseColor", new Color(0.3f, 0.3f, 0.31f));
                rock.SetFloat("_Smoothness", 0.1f);
            }
            r.sharedMaterial = rock;
        }

        static float Flat(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }
}
