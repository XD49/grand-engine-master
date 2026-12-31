using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop.Grid;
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
    // What it costs is its row in Tables/pieces.csv (40 kg of rock), counted and taken by the one build pay (Grid/BuildPay): the pack
    // first, then what lies near and on the sledge. Not kept in a save (nor are the slabs and walls today).
    [Serializable]
    public sealed class HearthSettings
    {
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
            SheetRows.H<HearthSettings>("item.hearth_stones", s => s.stones, (s, v) => s.stones = v);
            SheetRows.SwStatic("item.hearth", () => LoopHearth.On, v => LoopHearth.On = v);
        }
    }

    // the ring as numbers, no scene in it (tested alone)
    public static class HearthRule
    {
        /// <summary>The hand rocks he gets back for the weight he paid: never more weight than he gave</summary>
        public static int Back(float paidKg, float eachKg) => eachKg <= 0f ? 0 : Mathf.FloorToInt(paidKg / eachKg + 1e-3f);

        /// <summary>acrossM: how deep a stone is, so that the ring stands round the fire and not in it</summary>
        public static float Radius(HearthSettings s, float fireR, float acrossM) => Mathf.Clamp(fireR + Mathf.Max(s.gapM, acrossM * 0.5f), s.leastR, s.mostR);

        /// <summary>How much larger than the hand rock one stone is drawn: it weighs more, so it is that much bigger each way</summary>
        public static float Larger(float kg, float handKg) => Mathf.Pow(Mathf.Max(0.01f, kg) / Mathf.Max(0.01f, handKg), 1f / 3f);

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
            // the weight of rock that went into it
            public float PaidKg;
            public Transform Root;
            public readonly List<FireRocks.Stone> Stones = new List<FireRocks.Stone>();
        }

        public readonly List<Hearth> All = new List<Hearth>();

        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        ItemsRig items;
        int made;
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
            // PACK-SAVE-1: the hearths' block of the save (save.carried off: nothing)
            StandSave.Hearths(this, at => { if (!one) one = FindAnyObjectByType<OneRig>(); return one && one.Valley != null && one.Valley.Ground != null && one.Valley.Ground.Contains(at.x, at.z); });
            mine = Find;
            mineLies = o => o is Transform t ? t : looseLies != null && looseLies(o);
        }

        void OnDestroy()
        {
            BuildExtras.All.Remove(this);
            Clear();
            if (FireRocks.Find == mine) FireRocks.Find = loose;
            if (FireRocks.Lies == mineLies) FireRocks.Lies = looseLies;
            if (I == this) I = null;
        }

        void Clear()
        {
            foreach (var h in All)
            {
                if (h.Root) Destroy(h.Root.gameObject);
                BuildExtras.SayGone(PieceId, h.At);
            }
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
                items = FindAnyObjectByType<ItemsRig>();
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
        // a hand rock, by the table the pay counts with
        static float EachKg => Mathf.Max(0.1f, GridBuild.KgOfOne(RockId));
        int Stones => Mathf.Max(3, Mathf.RoundToInt(S.stones));
        /// <summary>The weight its row asks for</summary>
        public float NeedKg
        {
            get
            {
                float kg = 0f;
                foreach (var p in Parts) kg += p.Kg;
                return kg;
            }
        }
        float StoneKg => NeedKg / Stones;
        ItemRule RockRow => items && items.Table != null ? items.Table.Row(RockId) : null;
        // the hand rock as it is drawn on the land now, times what a hearth stone weighs more
        Vector3 StoneSize => Vector3.Scale(RockRow.Size, DropLook.Of(RockRow)) * HearthRule.Larger(StoneKg, EachKg);
        static List<BuildPay.Part> Parts => BuildPay.CostOf(PieceId);
        // all of it he has, in the pack and near
        static float HasKg(List<BuildPay.Part> parts)
        {
            float kg = 0f;
            foreach (var p in parts)
            {
                BuildPay.Have(p, out float own, out float near);
                kg += own + near;
            }
            return kg;
        }
        public string Cost => BuildPay.Line(Parts);

        public const string PieceId = "hearth";
        string IBuildExtra.Id => PieceId;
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
            if (!bag || !bag.Ready || rig.W == null || RockRow == null) return false;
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
            r = HearthRule.Radius(S, best.Radius, StoneSize.z);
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

        /// <summary>Builds it at the fire he aims at and takes what its row asks</summary>
        public Hearth Build(out string why)
        {
            if (!Aim(out var at, out float r, out why)) return null;
            var parts = Parts;
            if (parts.Count == 0)
            {
                // a row gone from the sheet must not make it free
                why = "the hearth has no cost row";
                return null;
            }
            float had = HasKg(parts);
            if (!BuildPay.Take(parts, out why)) return null;
            var h = Set(at, r);
            // whole rocks only: the last one may weigh more than was still owed
            h.PaidKg = had - HasKg(parts);
            // it aims by its own rule, so the builder has no foot for it: the hearth says it itself
            BuildExtras.SayPlaced(PieceId, h.At, 0f);
            Sfx.Play("stone_drop_snow", h.At, 0.8f);
            Sfx.Play("stone_clack", h.At, 0.6f, 0.8f);
            rig.Say($"the hearth is built: {h.PaidKg:0} kg of stone round the fire");
            return h;
        }

        /// <summary>Lays the ring, paid or not (tests)</summary>
        public Hearth Set(Vector3 at, float r)
        {
            int n = Stones;
            float each = StoneKg;
            var size = StoneSize;
            var h = new Hearth { At = at, R = r, Root = new GameObject("stone hearth").transform };
            made++;
            for (int i = 0; i < n; i++)
            {
                var p = HearthRule.At(at, r, i, n);
                float land = one.Valley.Ground.SurfaceHeight(p.x, p.z); p.y = (SolidTop.Find(p, at.y + 1.2f, land, out float onTop) ? onTop : land) + size.y * 0.35f; // FOUNDATION-1: on the solid top there (a stone block), by the one rule
                // no two alike: a few degrees, the same every time
                float yaw = 360f * i / n + (i * 37 % 17 - 8);
                var g = Rock(p, yaw, i, size, h.Root);
                h.Stones.Add(new FireRocks.Stone { At = p, Yaw = yaw, Size = size, Thing = g, Kg = each, Key = $"hearth:{made}:{i}" });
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
            int back = HearthRule.Back(h.PaidKg, EachKg);
            int got = 0;
            while (got < back && bag.Inv.Add(RockId, RockId) >= 0) got++;
            if (got < back)
            {
                while (got-- > 0) bag.TakeOne(RockId);
                why = "no room in the pack for its rocks";
                return false;
            }
            All.Remove(h);
            Destroy(h.Root.gameObject);
            BuildExtras.SayGone(PieceId, h.At);
            Sfx.Play("stone_clack", h.At, 0.6f);
            return true;
        }

        // the hand rock's own shape and material (ItemShapes), larger: the ring is made of the rocks he carried. It is the hearth's now:
        // no thing to pick up and no box for F
        Transform Rock(Vector3 middle, float yaw, int i, Vector3 size, Transform root)
        {
            var row = RockRow;
            var g = ItemShapes.Make(row, new PlacedItem { Id = RockId, Yaw = yaw, Member = i }, middle.y, middle);
            foreach (var box in g.GetComponents<Collider>()) DestroyImmediate(box);
            DestroyImmediate(g.GetComponent<ItemThing>());
            g.name = "hearth stone";
            var t = g.transform;
            t.localScale = new Vector3(size.x / row.Size.x, size.y / row.Size.y, size.z / row.Size.z);
            t.SetParent(root, true);
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>())
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                // the shape's middle lies over the thing's own point: put it where the ring wants it
                t.position += middle - r.transform.position;
            }
            return t;
        }

        static float Flat(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }
}
