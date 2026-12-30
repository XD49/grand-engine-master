using System.Collections.Generic;
using GE.Survival.Core;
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

        /// <summary>The temperature it goes into the pack at: never over the row's start_c, or a stone would beat the embers tin</summary>
        public static float Taken(HotKind k, float c) => Mathf.Min(c, k.StartC);
    }

    // FOREST-ITEMS-B: a stone warmed at a fire (HotStones), taken with F while it is hot. It keeps its temperature in the pack as the
    // embers tin does (HotThing, HotCarry) and is an ordinary stone again once it is cold. Which thing: rows of Tables/hot_carry.csv.
    // It can not be set down while hot: HotStones has no way yet to be given a stone's heat back.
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

        List<HotKind> kinds;
        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        ItemsRig items;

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
            }
            return bag.Ready && one && items && one.Snow && rig.W != null;
        }

        void Update()
        {
            if (!Ready()) return;
            if (FTake.Pressed(this))
            {
                var thing = Aimed(out var kind, out float c, out _);
                Take(thing, kind, c);
            }
            if (HotInHand() && !bag.PackShown && Keyboard.current != null && Keyboard.current.qKey.wasReleasedThisFrame) rig.Say("too hot to set down here: it stays in the pack until it is cold");
        }

        /// <summary>The temperature of a thing lying on the ground, by the fire's own count</summary>
        public static float LyingC(ItemThing t, float airC) => HotStones.C(string.IsNullOrEmpty(t.Key) ? t : (object)t.Key, airC);

        // the thing the bag would take, when it is hot
        ItemThing Aimed(out HotKind kind, out float c, out float cost)
        {
            kind = null;
            c = 0f;
            cost = float.MaxValue;
            if (!HotStones.On || HotStones.Warm == 0) return null;
            if (!bag || !bag.Ready || !one || !items || items.Table == null || !one.Snow || bag.PackShown || rig.Dragged != null) return null;
            var t = bag.ItemAimed(out float near);
            if (!t || new Aim(one).Wood(rig) <= near) return null;
            c = LyingC(t, one.Snow.AirC);
            kind = HotStoneRule.Of(kinds, t.Id, c);
            if (kind == null) return null;
            cost = near;
            return t;
        }

        void Take(ItemThing t, HotKind kind, float c)
        {
            var at = t.transform.position;
            var row = items.Table.rows[t.Row];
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
            // the bag holds it, not the land's own count (as LoopInventory.StoreItem)
            items.Pack.Use(ItemsPack.Into(row), Mathf.Max(1, row.count));
            Took++;
            LoopSound.Play(LoopSound.PickUp, at);
            rig.Say($"the {kind.Name}: it warms you from the pack until it is cold");
        }

        bool HotInHand()
        {
            if (bag.Inv.Selected < 0 || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return false;
            var s = bag.Inv.SelectedSlot;
            return !s.Empty && s.Things[s.Count - 1] is HotThing t && t.Kind.FilledFrom == null;
        }
    }
}
