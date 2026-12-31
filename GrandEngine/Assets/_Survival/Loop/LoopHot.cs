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
            if (one && one.Snow && one.Snow != snow && one.Snow.ExtraHeat != null)
            {
                snow = one.Snow;
                joined = false;
            }
            if (snow && !joined && !ByWind) JoinHeat(snow);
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

        /// <summary>Camp/WindShelter goes over the felt heat now and gets what is on him by its own hook (Hud/World/HotOnHim): nothing is added here</summary>
        public static bool ByWind;
        bool joined;

        // Once a world, over the fires' own heat, and never over WindShelter's: it would go over this one again and the two would call each other for ever
        void JoinHeat(SnowRig s)
        {
            joined = true;
            var fires = s.ExtraHeat;
            s.ExtraHeat = chest => ByWind ? fires(chest) : fires(chest) + AtHim(chest);
        }

        // his own chest only: a raider beside him is not warmed by what is in his pack
        public float AtHim(Vector3 chest)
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
            bool heated = HotCarry.InHeater.Count > 0;
            HotCarry.CoolHeater(air, now);
            if (HotCarry.Two) Ends(air, heated);
            WarmC = HotCarry.FeltC(bag.Inv, air, rig.W.Set.feltCPerKw);
        }

        // gear.heater_2: nothing fades, so the end is told twice: a while before it, and as it comes
        public int Warned { get; private set; }
        public int Ended { get; private set; }
        bool heaterTold;
        bool packTold;
        void Ends(float air, bool heated)
        {
            bool hot = HotCarry.InHeater.Count > 0;
            bool near = HotCarry.HeaterEnding(air);
            if (near && !heaterTold) Warn($"the heater runs out in {About(HotCarry.HeaterLeftS(air))}");
            heaterTold = near;
            if (heated && !hot) End("the heater is out: no warmth from it now");

            float left = HotCarry.PackLeftS(air);
            bool packNear = left > 0f && left <= HotClockSettings.Live.warnS;
            if (packNear && !packTold) Warn($"the last hot thing in the pack is out in {About(left)}");
            packTold = packNear;
            if (gone.Count > 0 && left <= 0f) End(null);
        }
        static string About(float s) => s >= 55f ? "a minute" : $"{Mathf.Max(5f, Mathf.Ceil(s / 5f) * 5f):0} seconds";
        void Warn(string words)
        {
            Warned++;
            rig.Say(words);
            LoopSound.Play(LoopSound.FireEmbers, man.position);
        }
        void End(string words)
        {
            Ended++;
            if (words != null) rig.Say(words);
            LoopSound.Play(LoopSound.FireDies, man.position);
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
