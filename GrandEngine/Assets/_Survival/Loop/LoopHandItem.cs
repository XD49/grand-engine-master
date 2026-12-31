using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.HandItemSheetRows))]
[assembly: TablesFrom(typeof(GE.Survival.Loop.HandItemTables))]

namespace GE.Survival.Loop
{
    // EAT-HANDS-1: what he eats is in his hand and goes to his mouth; the tin he fills is in his hand and goes toward the fire.
    // Shows only: the time, the food and the embers are LoopEat's and LoopEmbers'. The arm is MixBody's (ANIM-FOOD-1: the eating clip and the
    // reach to the ground), led by those two clocks. A body that can not move now (a climb, a dive) gives no movement and the rule goes on.
    // What has a look in the hand is a row of Tables/hand_looks.csv, by its id in things.csv; no row: an empty hand, as before.
    // Behind item.in_hand, off: this object does not exist.
    static class HandItemSheetRows
    {
        static void Rows() => SheetRows.SwStatic("item.in_hand", () => LoopHandItem.On, v => LoopHandItem.On = v);
    }

    // shape: can (stands along the fist) or lump (a few round ones). inside_grey: the can's open top. glow: 0 none, 1 hot embers
    static class HandItemTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("hand_looks")
                .OptionalWord("shape", "can", "lump")
                .Number("across_m", 0.005f, 0.4f)
                .Number("high_m", 0.005f, 0.4f)
                .Number("grey", 0f, 1f)
                .Number("inside_grey", 0f, 1f)
                .Number("glow", 0f, 1f)
                .OptionalText("note", 200));
        }
    }

    public sealed class LoopHandItem : MonoBehaviour
    {
        // the filling: how far in front of him his hand goes and how high over his feet, m; the share of the filling at which it is there
        const float FillAheadM = 0.7f, FillUpM = 0.35f, FillThere = 0.4f;
        // from the middle of the palm toward the fingers, where a fist closes, m (the hand point's own x runs to the wrist)
        const float FingersM = 0.045f;
        static readonly Color Ember = new Color(1f, 0.3f, 0.06f);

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
        public static LoopHandItem I { get; private set; }

        /// <summary>The thing seen in his hand now, or null</summary>
        public string Shown => item && item.transform.childCount > 0 ? shown : null;
        public Vector3 At => item ? item.transform.position : Vector3.zero;
        public MixBody Body => mix;

        LoopInventory bag;
        WoodFireRig rig;
        MixBody mix;
        GameObject item;
        string shown;
        bool eating;
        bool filling;
        readonly List<Material> mats = new List<Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Item in hand", typeof(LoopHandItem)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake() => I = this;

        void OnDestroy()
        {
            Clear();
            if (I == this) I = null;
        }

        bool Ready()
        {
            if (!bag)
            {
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return false;
                rig = bag.GetComponent<WoodFireRig>();
            }
            if (!mix) mix = FindAnyObjectByType<MixBody>();
            return bag.Ready && mix && mix.ActHand;
        }

        void Update()
        {
            if (!Ready())
            {
                Clear();
                return;
            }
            Show(InHand());
            Eat();
            Fill();
        }

        // the bar's thing, while his hands are free to show it
        string InHand()
        {
            if (bag.Inv.Selected < 0 || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return null;
            if (mix.Dead || mix.Climbing || mix.ClimbExiting || mix.HandsLayerW > 0.05f) return null;
            var slot = bag.Inv.SelectedSlot;
            return slot.Empty ? null : slot.Id;
        }

        void Show(string id)
        {
            if (id == shown && (item || id == null)) return;
            Clear();
            shown = id;
            if (id == null) return;
            var row = TableReader.Get("hand_looks")[id];
            // looked up once a thing: an id without a row keeps its name, so it is not asked again each frame
            item = new GameObject($"in hand: {id}");
            item.transform.SetParent(mix.ActHand, false);
            if (row == null) return;
            float across = row.Number("across_m"), high = row.Number("high_m");
            var body = Coat(row.Number("grey"), 0f);
            if (row.Text("shape") == "lump")
            {
                for (int i = 0; i < 3; i++) Part(PrimitiveType.Sphere, Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * across * 0.55f, new Vector3(across, high, across), body);
            }
            else
            {
                // along the fist, its open end on the thumb's side
                item.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Part(PrimitiveType.Cylinder, Vector3.zero, new Vector3(across, high * 0.5f, across), body);
                Part(PrimitiveType.Cylinder, Vector3.up * high * 0.5f, new Vector3(across * 0.88f, 0.001f, across * 0.88f), Coat(row.Number("inside_grey"), row.Number("glow")));
            }
            // the body's bones may carry a scale; the row is in metres
            float s = mix.ActHand.lossyScale.x;
            if (s < 1e-4f) return;
            item.transform.localScale = Vector3.one / s;
            item.transform.localPosition = Vector3.left * (FingersM / s);
        }

        void Part(PrimitiveType type, Vector3 at, Vector3 size, Material coat)
        {
            var g = GameObject.CreatePrimitive(type);
            Destroy(g.GetComponent<Collider>());
            g.layer = mix.gameObject.layer;
            g.transform.SetParent(item.transform, false);
            g.transform.localPosition = at;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = coat;
        }

        Material Coat(float grey, float glow)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Item in hand" };
            m.SetColor("_BaseColor", new Color(grey, grey, grey));
            m.SetFloat("_Smoothness", 0.25f);
            if (glow > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Ember * (2f * glow));
            }
            mats.Add(m);
            return m;
        }

        void Clear()
        {
            if (item) Destroy(item);
            foreach (var m in mats) Destroy(m);
            mats.Clear();
            item = null;
            shown = null;
        }

        void Eat()
        {
            var food = LoopEat.I ? LoopEat.I.Rules : null;
            bool now = food != null && food.Eating;
            if (now && !eating) mix.Act(ArmAct.Eat, LoopEat.S.eatS);
            if (now && mix.Acting == ArmAct.Eat) mix.ActShare(food.EatShare);
            // eaten: the movement ends by itself a moment later. Broken off: the arm comes down at once
            if (!now && eating && food != null && !food.Fed && mix.Acting == ArmAct.Eat) mix.ActStop();
            eating = now;
        }

        void Fill()
        {
            float share = LoopEmbers.I ? LoopEmbers.I.FillShare : -1f;
            bool now = share >= 0f;
            if (now && !filling)
            {
                var ahead = Vector3.ProjectOnPlane(Camera.main ? Camera.main.transform.forward : mix.transform.forward, Vector3.up).normalized;
                mix.Act(ArmAct.PickUp, LoopEmbers.S.fillS, mix.transform.position + ahead * FillAheadM + Vector3.up * FillUpM);
            }
            // down to the fire and held there until the tin is full
            if (now && mix.Acting == ArmAct.PickUp) mix.ActShare(mix.Settings.act.touchAt * Mathf.Min(1f, share / FillThere));
            if (!now && filling && mix.Acting == ArmAct.PickUp) mix.ActStop();
            filling = now;
        }
    }
}
