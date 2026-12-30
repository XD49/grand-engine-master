using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.EmbersSheetRows))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: embers carried in an empty food tin. The empty tin in the hand, F held on a fire with flames or embers: the tin
    // fills, as a stick lights there. In the pack it warms him by HotCarry until the embers are out, then it is an empty tin again.
    // Behind item.embers_tin, off: this object does not exist and nothing below runs.
    // The fire loses nothing for it (stand-in: taking wood out of a fire is the fire's own code).
    [Serializable]
    public sealed class EmbersSettings
    {
        public float fillS = 1.5f;
        // from his body to the embers, m
        public float reachM = 1.8f;
    }

    static class EmbersSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<EmbersSettings>(() => new[] { LoopEmbers.S });
            SheetRows.H<EmbersSettings>("item.embers_fill_s", s => s.fillS, (s, v) => s.fillS = v);
            SheetRows.H<EmbersSettings>("item.hot_pack_share", s => HotCarry.PackShare, (s, v) => HotCarry.PackShare = v);
            SheetRows.SwStatic("item.embers_tin", () => LoopEmbers.On, v => LoopEmbers.On = v);
        }
    }

    [DefaultExecutionOrder(-541)]
    public sealed class LoopEmbers : MonoBehaviour
    {
        public static readonly EmbersSettings S = new EmbersSettings();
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
        public static LoopEmbers I { get; private set; }

        public int Filled { get; private set; }
        public int WentOut { get; private set; }
        /// <summary>The degrees his hot things add to what he feels now</summary>
        public float WarmC { get; private set; }

        List<HotKind> kinds;
        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        SnowRig snow;
        Transform man;
        readonly List<HotThing> gone = new List<HotThing>();
        float heldS = -1f;
        // F must come up before it fills again
        bool spent;
        bool gateHold;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Embers", typeof(LoopEmbers)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            kinds = HotKind.Read(TableReader.Get("hot_carry"));
            foreach (var k in kinds)
            {
                if (!k.Heat.Known) Debug.LogWarning($"HOT-CARRY: {k.Id} has no heat: the row {k.Material} of Tables/materials.csv is missing or has no density, holds_heat and loses_heat. It can not be filled");
            }
        }

        void OnDestroy()
        {
            WarmC = 0f;
            if (I == this) I = null;
        }

        bool Ready()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (one && one.Snow && one.Snow != snow && one.Snow.ExtraHeat != null) JoinHeat(one.Snow);
            if (!bag)
            {
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return false;
                rig = bag.GetComponent<WoodFireRig>();
                ClaimF();
            }
            if (!bag.Ready || !one || !snow || rig.W == null) return false;
            man = one.Valley.Player.transform;
            return true;
        }

        // Once a world, over the fires' own heat. Camp/WindShelter goes over this one in its turn: with that switch on, turn this one on
        // before play, not in the middle of it, or the wind is counted twice for the fires
        void JoinHeat(SnowRig s)
        {
            snow = s;
            var fires = s.ExtraHeat;
            s.ExtraHeat = chest => fires(chest) + AtHim(chest);
        }

        // his own chest only: a raider beside him is not warmed by what is in his pack
        float AtHim(Vector3 chest)
        {
            if (!this || !man || WarmC <= 0f) return 0f;
            var d = chest - man.position;
            return d.x * d.x + d.z * d.z < 0.04f && Mathf.Abs(d.y) < 2.5f ? WarmC : 0f;
        }

        // While he can fill, F is not the bag's. The hook stays in its chain for good; it answers no once this object is gone
        void ClaimF()
        {
            var before = LoopInventory.FClaimed;
            LoopInventory.FClaimed = () => before != null && before() || this && (heldS >= 0f || spent || CanFill(out _, out _));
        }

        void Update()
        {
            if (!Ready()) return;
            double now = one.Valley.Ground.PlayTime;
            float air = snow.AirC;
            HotCarry.Cool(bag.Inv, air, now, gone);
            foreach (var t in gone) GoOut(t);
            WarmC = HotCarry.FeltC(bag.Inv, air, rig.W.Set.feltCPerKw);
            Fill(now);
        }

        void GoOut(HotThing t)
        {
            bag.Inv.Remove(t);
            LoopEat.Leave(bag, one, t.Kind.Cold);
            WentOut++;
            rig.Say($"the {t.Kind.Name} is out: nothing hot in it now");
        }

        /// <summary>A test holds F</summary>
        public void Hold(bool down) => gateHold = down;

        void Fill(double now)
        {
            var kb = Keyboard.current;
            bool down = gateHold || kb != null && kb.fKey.isPressed && !bag.PackShown;
            if (!down)
            {
                if (heldS >= 0f) rig.Say("let go before the tin was full");
                heldS = -1f;
                spent = false;
                return;
            }
            if (spent) return;
            if (!CanFill(out var kind, out var hot))
            {
                heldS = -1f;
                return;
            }
            if (heldS < 0f)
            {
                heldS = 0f;
                rig.Say("filling it with embers...", S.fillS);
            }
            heldS += Time.deltaTime;
            if (heldS < S.fillS) return;
            heldS = -1f;
            spent = true;
            Take(kind, hot, now);
        }

        void Take(HotKind kind, HotThing hot, double now)
        {
            if (hot != null)
            {
                hot.Refill(now);
            }
            else
            {
                int place = bag.Inv.Selected;
                var tin = bag.Inv.TakeFrom(place);
                if (bag.Inv.Add(kind.Id, new HotThing(kind, kind.StartC, now)) < 0)
                {
                    bag.Inv.Add(kind.FilledFrom, tin);
                    rig.Say("no room in the pack for it");
                    LoopSound.Play(LoopSound.Refused, man.position + Vector3.up);
                    return;
                }
            }
            Filled++;
            GE.Survival.Core.FKey.ActedFrame = Time.frameCount;
            LoopSound.Play(LoopSound.PickUp, man.position + Vector3.up);
            rig.Say($"the {kind.Name}: it warms you from the pack until the embers are out");
        }

        // What is in his hand can take embers, and he aims at some within reach. hot: it is a tin with embers in it already
        bool CanFill(out HotKind kind, out HotThing hot)
        {
            kind = null;
            hot = null;
            if (!bag || !bag.Ready || !man || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return false;
            var slot = bag.Inv.SelectedSlot;
            if (slot.Empty) return false;
            foreach (var k in kinds)
            {
                if (!k.Heat.Known || k.FilledFrom == null) continue;
                if (slot.Id == k.FilledFrom) kind = k;
                if (slot.Id == k.Id && slot.Things[slot.Count - 1] is HotThing t)
                {
                    kind = k;
                    hot = t;
                }
            }
            return kind != null && EmbersAimed();
        }

        bool EmbersAimed()
        {
            foreach (var pit in rig.W.Pits.Pits)
            {
                float r = pit.R + rig.PitPullM;
                if (!pit.Live || !rig.AimedAtPit(pit.At, r)) continue;
                foreach (var p in rig.W.Pieces)
                {
                    if (p.Held || p.Carried || !p.AnyHot) continue;
                    if (Flat(p.Mid, pit.At) <= r + 0.5f && Flat(p.Mid, new Vector2(man.position.x, man.position.z)) <= S.reachM) return true;
                }
            }
            return false;
        }

        static float Flat(Vector3 a, Vector2 b) => Vector2.Distance(new Vector2(a.x, a.z), b);
    }
}
