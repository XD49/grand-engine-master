using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.HotStoneSheetRows))]

namespace GE.Survival.Loop
{
    static class HotStoneSheetRows
    {
        static void Rows() => SheetRows.SwStatic("item.hot_stone", () => LoopHotStone.On, v => LoopHotStone.On = v);
    }

    public static class HotStoneRule
    {
        /// <summary>The hot thing a lying thing becomes when it is taken at this temperature; null: it is taken as it is.
        /// A row that is not filled from something else comes hot this way: its cold thing is what lies there</summary>
        public static HotKind Of(List<HotKind> kinds, string lyingId, float c)
        {
            foreach (var k in kinds)
            {
                if (k.FilledFrom == null && k.Heat.Known && k.Cold == lyingId && c > k.OutC) return k;
            }
            return null;
        }

        // less than this he does not feel, C (stand-in)
        public const float FeltFromC = 0.5f;

        /// <summary>What he is told as he takes it: how hot it is, and whether that is enough to feel from the pack</summary>
        public static string Words(HotKind k, float c, float feltC)
        {
            float about = Mathf.Round(c / 10f) * 10f;
            string how = feltC >= FeltFromC ? "it warms you from the pack" : "too weak to feel from the pack, leave it longer by the fire";
            return $"the {k.Name}, about {about:0} C: {how}";
        }

        /// <summary>gear.heater_2: the same. The degrees are always the full ones, so what a cooler stone has less of is minutes</summary>
        public static string WordsTwo(HotThing t, float airC)
        {
            string now = $"the {t.Kind.Name}, about {Mathf.Round(t.C / 10f) * 10f:0} C";
            if (t.C >= t.Kind.StartC - 1f) now += ", full hot";
            string lasts = $"{Minutes(HotClock.AloneS(t, airC))} in the heater, {Minutes(HotClock.AloneS(t, airC, true))} in the pack";
            return HotClock.Share(t, airC) < HotClockSettings.Live.worth ? $"{now}: hardly worth it, {lasts}" : $"{now}: {lasts}";
        }
        static string Minutes(float s) => s < 60f ? "under a minute" : $"{Mathf.Round(s / 60f):0} min";

        /// <summary>gear.heater_2, the timer: what a stone says while his crosshair is on it. It counts from how fast it warms right now. sourceC and exposure:
        /// the fire it lies by (HotStones.Source); fireS: how long that fire still burns, under 0: not known. null: nothing to say</summary>
        public static string Warming(HotKind k, float kg, float c, float sourceC, float exposure, float airC, float fireS = -1f)
        {
            if (c >= k.StartC - 1f) return $"full heat: +{k.HeaterC:0}\u00b0 for {Minutes(HotClock.AloneS(new HotThing(k, k.StartC, 0.0), airC))} in the heater"; // in this air, as he is told when he takes it
            bool hot = c > k.OutC;
            string cools = hot ? $"cooling: {Minutes(HotClock.AloneS(new HotThing(k, c, 0.0), airC))} of heat left in it" : null;
            if (exposure < NothingE) return cools;
            float to = HeatRule.Settles(k.Heat, sourceC, exposure, airC);
            if (hot && to <= c) return cools;
            // the place is judged by a cold stone, so the words do not turn into a time while the stone warms
            float From(float at) => to <= k.StartC ? float.MaxValue : HeatRule.TimeS(k.Heat, kg, exposure) * Mathf.Log((to - at) / (to - k.StartC));
            float s = From(c);
            if (From(airC) > HotClockSettings.Live.tooFarS) return "too far from the fire: lay it against the burning wood";
            if (fireS >= 0f && fireS < s) return $"the fire dies in {Clock(fireS)}, before full heat: feed it";
            return $"full heat in {Clock(s)}{(exposure < 1f ? ", sooner against the wood" : "")}";
        }
        public static string Clock(float s)
        {
            int all = Mathf.CeilToInt(s);
            return $"{all / 60}:{all % 60:00}";
        }
        // a fire this faint at the stone is not its fire (stand-in)
        const float NothingE = 0.02f;

        /// <summary>The temperature it goes into the pack at: never over the row's start_c, or a stone would beat the embers tin</summary>
        public static float Taken(HotKind k, float c) => Mathf.Min(c, k.StartC);
    }

    // FOREST-ITEMS-B: a stone warmed at a fire (HotStones), taken with F while it is hot. It keeps its temperature in the pack as the
    // embers tin does (HotThing, HotCarry) and is an ordinary stone again once it is cold. Which thing: rows of Tables/hot_carry.csv.
    // Q sets it down as the cold thing it is made of, and the ground's own count (HotStones) goes on from the heat it had.
    // Behind item.hot_stone, off: this object does not exist and a warm stone is taken as a cold one, as before.
    [DefaultExecutionOrder(-541)]
    public sealed class LoopHotStone : MonoBehaviour
    {
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                HotCarry.Need("item.hot_stone", value);
                if (Application.isPlaying) Match();
            }
        }
        public static LoopHotStone I { get; private set; }

        public int Took { get; private set; }
        public int Laid { get; private set; }

        List<HotKind> kinds;
        static int laidHot;
        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        ItemsRig items;

        // between Q's release and the end of that frame: the hot thing whose cold twin is in his hand, for the bag to set down
        HotThing laying;
        int layingFrom;
        int downBefore;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Hot stone", typeof(LoopHotStone)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            kinds = HotKind.Read(TableReader.Get("hot_carry"));
        }

        void OnDestroy()
        {
            if (I == this) I = null;
        }

        bool Ready()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!items) items = FindAnyObjectByType<ItemsRig>();
            if (!bag)
            {
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return false;
                rig = bag.GetComponent<WoodFireRig>();
                FTake.Join(this, () => Aimed(out _, out _, out float cost) ? cost : float.MaxValue);
                // LOOK-AT-1: the hot thing is offered to the one arbiter of F. The pack offers the same thing as a stone: the row "hot_stone" stands
                // above "stone" in f_order.csv, so the tie is this part's
                FPick.Register(this, to => { var t = Aimed(out _, out _, out _); if (t) to.Add(new FPick.Offer { Kind = "hot_stone", What = t, Root = t.transform }); });
                // AIM-OUTLINE-2: a hot stone is this part's, so the pack's hold on a cold stone does not sweep it up with the others
                FPick.Claim(this, o => o is ItemThing t && t && one && one.Snow && HotStones.On && HotStoneRule.Of(kinds, t.Id, LyingC(t, one.Snow.AirC)) != null);
                FPick.Lays["hot_stone"] = at =>
                {
                    var k = kinds.Find(x => x.FilledFrom == null && x.Heat.Known && x.Cold != null);
                    var it = k != null ? items.SetByHand(k.Cold, at, 0f, 940000 + laidHot++) : null;
                    if (it) HotStones.Put(KeyOf(it), it.transform.position, k.StartC, k.Kg, one.Snow.AirC, one.Valley.Ground.PlayTime, it);
                    return new FPick.Laid { What = it, LookAt = () => it ? it.transform.position : at, State = () => it ? "lies" : "taken", Away = () => { if (it) Destroy(it.gameObject); } };
                };
            }
            return bag.Ready && one && items && one.Snow && rig.W != null;
        }

        void Update()
        {
            if (!Ready()) return;
            if (FTake.Pressed(this))
            {
                var thing = Aimed(out var kind, out float c, out _);
                // with the arbiter on the press is for the thing with the outline; if this part would take another now, nothing is taken
                if (thing && (!FPick.On || ReferenceEquals(thing, FPick.What)))
                {
                    WillAct.Did(WillAct.Key.F, this, thing);
                    Take(thing, kind, c);
                }
            }
            if (!bag.PackShown && Keyboard.current != null && Keyboard.current.qKey.wasReleasedThisFrame) LayStart(HotInHand());
        }

        void LateUpdate()
        {
            if (laying != null) LayEnd();
        }

        // the bag knows how to set a cold stone down (LoopInventory.PutStone, later in this frame): it gets one in the hot one's place
        void LayStart(HotThing hot)
        {
            if (hot == null) return;
            layingFrom = bag.Inv.Selected;
            downBefore = bag.StonesDown;
            bag.Inv.Remove(hot);
            int place = bag.Inv.AddAt(layingFrom, hot.Kind.Cold, hot.Kind.Cold); // PACK-FIRST-1: the stone in his hand stays in his hand
            if (place < 0)
            {
                bag.Inv.AddAt(layingFrom, hot.Kind.Id, hot);
                return;
            }
            bag.Inv.Selected = place;
            laying = hot;
        }

        void LayEnd()
        {
            var hot = laying;
            laying = null;
            bag.Inv.Selected = layingFrom;
            var stone = bag.LastStone;
            if (bag.StonesDown == downBefore || !stone)
            {
                // Q did something else (the sledge's rope): it is the hot one again
                bag.TakeOne(hot.Kind.Cold);
                bag.Inv.AddAt(layingFrom, hot.Kind.Id, hot);
                return;
            }
            float air = one.Snow.AirC;
            double now = one.Valley.Ground.PlayTime;
            hot.Cool(air, now);
            HotStones.Put(KeyOf(stone), stone.transform.position, hot.C, hot.Kind.Kg, air, now, stone);
            Laid++;
            if (HotCarry.Two) rig.Say($"the {hot.Kind.Name} is put down, still about {Mathf.Round(hot.C / 10f) * 10f:0} C");
        }

        // a lying thing as HotStones knows it
        static object KeyOf(ItemThing t) => string.IsNullOrEmpty(t.Key) ? t : (object)t.Key;

        /// <summary>The temperature of a thing lying on the ground, by the fire's own count</summary>
        public static float LyingC(ItemThing t, float airC) => HotStones.C(KeyOf(t), airC);

        /// <summary>gear.heater_2: the words of the stone he looks at, while a fire warms it or it is hot; "" none. For the HUD, beside the stone</summary>
        public string WarmWords(out Vector3 at)
        {
            at = default;
            if (!HotCarry.Two || !HotStones.On || !Ready() || bag.PackShown || rig.Dragged != null) return "";
            float air = one.Snow.AirC;
            if (HotStones.Warm == 0) return "";
            var t = Thing(out _, out var kind, out _);
            if (!t || kind == null) return "";
            at = t.transform.position;
            HotStones.Source(rig.W, at, out float source, out float exposure);
            return HotStoneRule.Warming(kind, kind.Kg, LyingC(t, air), source, exposure, air, FireLeftS(at)) ?? "";
        }

        // how long the fire by this place still burns, by the fire's own count (WoodFireLast, the words he reads at a fire); under 0: not counted. The
        // count belongs to the fire he looks at, so it is used only once it was made anew for that one
        Vector3 countedAt;
        int counts = -1;
        float countedS;
        bool counted;
        float FireLeftS(Vector3 at)
        {
            var g = rig.LastFire;
            if (g == null || Flat(g.At - at) > g.Radius + 1f)
            {
                counts = -1;
                return -1f;
            }
            if (counts < 0 || Flat(g.At - countedAt) > 1f)
            {
                countedAt = g.At;
                counts = rig.LastCounts;
                counted = false;
            }
            if (rig.LastCounts != counts)
            {
                counts = rig.LastCounts;
                countedS = Time.time;
                counted = true;
            }
            return counted ? Mathf.Max(0f, rig.LastLeftS - (Time.time - countedS)) : -1f;
        }
        static float Flat(Vector3 d) => new Vector2(d.x, d.z).magnitude;

        /// <summary>gear.heater_2: F takes the ground thing he looks at and not the wood beside it. For the HUD's sign</summary>
        public bool First => HotCarry.Two && Ready() && !bag.PackShown && Thing(out _, out _, out _);

        // The ground thing F takes, or null for the wood. The bag's own rule: the nearer aim. gear.heater_2: a stone with something to say (a fire
        // warms it, or it is hot) also wins over wood when his crosshair is on it, or when he could not take that wood anyway: a burning log lies
        // so near a stone in the fire that a hair decided it (Coder 2's run). kind: what the stone turns into; past: it won over nearer wood
        ItemThing Thing(out float near, out HotKind kind, out bool past)
        {
            kind = null;
            past = false;
            var t = bag.ItemAimed(out near);
            if (!t) return null;
            foreach (var k in kinds) if (k.FilledFrom == null && k.Heat.Known && k.Cold == t.Id) kind = k;
            if (new Aim(one).Wood(rig) > near) return t;
            if (!HotCarry.Two || kind == null || !HotStones.On || HotStones.Warm == 0) return null;
            float air = one.Snow.AirC;
            HotStones.Source(rig.W, t.transform.position, out float source, out float exposure);
            if (HotStoneRule.Warming(kind, kind.Kg, LyingC(t, air), source, exposure, air) == null) return null;
            past = true;
            return OnCrosshair(t) || !CanHave(rig.Aimed) ? t : null;
        }
        bool CanHave(WoodPiece p) => bag.OneHand(p, out _) && bag.Inv.HasRoom(LoopInventory.IdOf(p)) || rig.CanTake(p, out _);
        bool OnCrosshair(ItemThing t)
        {
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            if (!cam) return false;
            var size = items.Table.rows[t.Row].Size;
            var to = t.transform.position - cam.transform.position;
            float wide = Mathf.Atan2(Mathf.Max(size.x, size.y, size.z) * 0.5f, to.magnitude) * Mathf.Rad2Deg;
            return Vector3.Angle(cam.transform.forward, to) <= wide;
        }

        // the thing this takes: a hot one, or one still warming that won over nearer wood (then kind is null, and the bag would take the wood)
        ItemThing Aimed(out HotKind kind, out float c, out float cost)
        {
            kind = null;
            c = 0f;
            cost = float.MaxValue;
            if (!HotStones.On || HotStones.Warm == 0) return null;
            if (!bag || !bag.Ready || !one || !items || items.Table == null || !one.Snow || bag.PackShown || rig.Dragged != null) return null;
            var t = Thing(out float near, out _, out bool past);
            if (!t) return null;
            c = LyingC(t, one.Snow.AirC);
            kind = HotStoneRule.Of(kinds, t.Id, c);
            if (kind == null && !past) return null;
            cost = near;
            return t;
        }

        void Take(ItemThing t, HotKind kind, float c)
        {
            var at = t.transform.position;
            var row = items.Table.rows[t.Row];
            var key = KeyOf(t);
            if (kind == null)
            {
                TakeCold(t, row);
                return;
            }
            var hot = new HotThing(kind, HotStoneRule.Taken(kind, c), one.Valley.Ground.PlayTime);
            if (bag.Inv.Add(kind.Id, hot) < 0)
            {
                rig.Say("no room in the pack for it");
                LoopSound.Play(LoopSound.Refused, at);
                return;
            }
            if (!items.Take(t))
            {
                bag.Inv.Remove(hot);
                return;
            }
            // its heat went with it: the empty place gives none
            HotStones.Taken(key, one.Snow.AirC);
            // the bag holds it, not the land's own count (as LoopInventory.StoreItem)
            items.Pack.Use(ItemsPack.Into(row), Mathf.Max(1, row.count));
            Took++;
            LoopSound.Play(LoopSound.PickUp, at);
            rig.Say(HotCarry.Two ? HotStoneRule.WordsTwo(hot, one.Snow.AirC) : HotStoneRule.Words(kind, hot.C, HotCarry.FromPackC(hot, one.Snow.AirC, rig.W.Set.feltCPerKw)));
        }

        // as LoopInventory.StoreItem: the bag's own way for a rock
        void TakeCold(ItemThing t, ItemRule row)
        {
            string id = t.Id;
            var at = t.transform.position;
            if (!bag.Inv.HasRoom(id))
            {
                rig.Say("no room in the pack for it");
                LoopSound.Play(LoopSound.Refused, at);
                return;
            }
            var key = KeyOf(t);
            if (!items.Take(t)) return;
            bag.Inv.Add(id, id);
            HotStones.Taken(key, one.Snow.AirC);
            items.Pack.Use(ItemsPack.Into(row), Mathf.Max(1, row.count));
            LoopSound.Play(LoopSound.PickUp, at);
            rig.Say($"the {bag.ShownName(id).ToLowerInvariant()}, not hot yet");
        }

        HotThing HotInHand()
        {
            if (bag.Inv.Selected < 0 || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return null;
            var s = bag.Inv.SelectedSlot;
            return !s.Empty && s.Things[s.Count - 1] is HotThing t && t.Kind.FilledFrom == null ? t : null;
        }
    }
}
