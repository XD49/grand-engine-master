using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: cools the hot things he carries and lets him feel them (HotCarry has the rule). It exists only while somebody needs
    // it (HotCarry.Need): a hot thing's switch or the heater's. With nobody, what he feels is as before.
    [DefaultExecutionOrder(-542)]
    public sealed class LoopHot : MonoBehaviour
    {
        public static LoopHot I { get; private set; }

        public int WentOut { get; private set; }
        /// <summary>The degrees his hot things add to what he feels now</summary>
        public float WarmC { get; private set; }

        LoopInventory bag;
        WoodFireRig rig;
        OneRig one;
        SnowRig snow;
        Transform man;
        readonly List<HotThing> gone = new List<HotThing>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        internal static void Match()
        {
            if (HotCarry.On && !I) DontDestroyOnLoad(new GameObject("Hot things", typeof(LoopHot)));
            if (!HotCarry.On && I) Destroy(I.gameObject);
        }

        void Awake() => I = this;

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

        void Update()
        {
            if (!Ready()) return;
            double now = one.Valley.Ground.PlayTime;
            float air = snow.AirC;
            HotCarry.Cool(bag.Inv, air, now, gone);
            foreach (var t in gone) GoOut(t);
            HotCarry.CoolHeater(air, now);
            WarmC = HotCarry.FeltC(bag.Inv, air, rig.W.Set.feltCPerKw);
        }

        void GoOut(HotThing t)
        {
            bag.Inv.Remove(t);
            LoopEat.Leave(bag, one, t.Kind.Cold);
            WentOut++;
            rig.Say(t.Kind.FilledFrom == null ? $"the {t.Kind.Name} has cooled: an ordinary one now" : $"the {t.Kind.Name} is out: nothing hot in it now");
        }
    }
}
