using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Food;
using GE.Survival.Items;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.EatSheetRows))]
[assembly: TablesFrom(typeof(GE.Survival.Loop.EatTables))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B (the first biome's items, approved 31 Dec): eating in the real game. The rules are Food/FoodRules, which until now
    // only the food playground ran. What can be eaten, what it gives and what it leaves is a row of Tables/foods.csv, never a name here.
    // The food in his hand, the left mouse, standing still. Cold meals only: stamina and health, no warmth. Hot meals come with cooking.
    // The rules' healing by warmth is off here: the cold's own rule (Cold.HealthRate) already does that in the game.
    // Behind item.eat, off: this object does not exist and the left mouse is as before.
    [Serializable]
    public sealed class EatSettings
    {
        public float eatS = 3f;
        public float hurtWaitS = 5f;
        // slower than this he stands still, m/s
        public float stillMs = 0.3f;
    }

    static class EatSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<EatSettings>(() => new[] { LoopEat.S });
            SheetRows.H<EatSettings>("item.eat_s", s => s.eatS, (s, v) => s.eatS = v);
            SheetRows.H<EatSettings>("item.eat_hurt_wait_s", s => s.hurtWaitS, (s, v) => s.hurtWaitS = v);
            SheetRows.SwStatic("item.eat", () => LoopEat.On, v => LoopEat.On = v);
        }
    }

    // foods: one row a food, by its id in things.csv. leaves: the thing left when it is eaten (empty: nothing)
    static class EatTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("foods")
                .Text("name", 30)
                .Number("stamina_s", 0f, 20f)
                .Number("health_s", 0f, 10f)
                .Number("lasts_s", 1f, 3600f)
                .OptionalText("leaves", 40)
                .OptionalText("note", 200));
        }
    }

    // the table as the food rules want it (tested alone)
    public sealed class Meals
    {
        readonly List<TableRow> rows = new List<TableRow>();
        public readonly FoodSettings Rules;

        public Meals(Table table, EatSettings set)
        {
            var kinds = new List<FoodKind>();
            foreach (var r in table.Rows)
            {
                rows.Add(r);
                kinds.Add(new FoodKind
                {
                    id = r.Id,
                    name = r.Text("name"),
                    coldStamina = r.Number("stamina_s"),
                    coldS = r.Number("lasts_s"),
                });
            }
            Rules = new FoodSettings
            {
                foods = kinds.ToArray(),
                // the rules know one rate for every food: 1 here, and the body takes the row's share of it
                fedHealth = 1f,
                warmPerDeg = 0f,
                eatS = set.eatS,
                hurtWaitS = set.hurtWaitS,
            };
        }

        public int Of(string id) => id == null ? -1 : rows.FindIndex(r => r.Id == id);
        public string Name(int food) => Rules.foods[food].name;
        public float HealthS(int food) => food < 0 ? 0f : rows[food].Number("health_s");
        public string Leaves(int food) => rows[food].Has("leaves") ? rows[food].Text("leaves") : null;
    }

    // a fall in health the cold does not explain is a hurt (a bite, a knock, a burn, a drop)
    public sealed class HurtWatch
    {
        const float Slack = 0.01f;

        float last = float.NaN;
        float lastDt;

        public bool Look(float health, float coldPerS, float dt)
        {
            // the cold's own step may be this frame's or the one before
            float cold = Mathf.Max(0f, -coldPerS) * Mathf.Max(dt, lastDt);
            bool hurt = !float.IsNaN(last) && last - health > cold + Slack;
            last = health;
            lastDt = dt;
            return hurt;
        }

        public void Forget() => last = float.NaN;
    }

    [DefaultExecutionOrder(-540)]
    public sealed class LoopEat : MonoBehaviour, IFoodBody
    {
        public static readonly EatSettings S = new EatSettings();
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
        public static LoopEat I { get; private set; }

        public FoodRules Rules { get; private set; }
        public Meals Menu { get; private set; }
        public int Eaten { get; private set; }

        LoopInventory bag;
        WoodFireRig rig;
        ColdBody body;
        OneRig one;
        Walker walker;
        readonly HurtWatch watch = new HurtWatch();
        // the bar place he eats from
        int place = -1;
        Func<bool> mine;
        Func<bool> before;
        bool gateEat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Eating", typeof(LoopEat)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            mine = () => true;
            Menu = new Meals(TableReader.Get("foods"), S);
            Rules = new FoodRules(Menu.Rules, this);
            Rules.Ate += Done;
            Rules.BrokenOff += Broken;
        }

        void OnDestroy()
        {
            GiveMouse();
            if (I == this) I = null;
        }

        bool Ready()
        {
            if (!bag)
            {
                bag = FindAnyObjectByType<LoopInventory>();
                if (!bag) return false;
                rig = bag.GetComponent<WoodFireRig>();
                body = bag.GetComponent<ColdBody>();
                one = FindAnyObjectByType<OneRig>();
                walker = null;
                Rules.Reset();
                watch.Forget();
            }
            if (!bag.Ready || !body || one == null) return false;
            if (!walker) walker = one.Valley.Player.GetComponent<Walker>();
            return walker;
        }

        /// <summary>The food in his hand, or -1</summary>
        public int InHand
        {
            get
            {
                if (!bag || bag.Inv == null || bag.Inv.Selected < 0) return -1;
                if (rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return -1;
                return Menu.Of(bag.Inv.SelectedSlot.Id);
            }
        }

        void Update()
        {
            GiveMouse();
            if (!Ready()) return;
            if (body.Dying)
            {
                Rules.Reset();
                watch.Forget();
                return;
            }
            if (watch.Look(body.Health, body.HealthRateNow, Time.deltaTime)) Rules.Hurt();
            int food = InHand;
            bool free = Mouse.current != null && Cursor.lockState == CursorLockMode.Locked && !bag.PackShown;
            bool pressed = gateEat || free && Mouse.current.leftButton.wasPressedThisFrame;
            gateEat = false;
            if (food >= 0 && !MouseElsewhere())
            {
                TakeMouse();
                if (pressed && !Rules.Eating) Begin(food);
            }
            Rules.Step(Time.deltaTime);
        }

        void LateUpdate() => GiveMouse();

        /// <summary>A test's press of the left mouse</summary>
        public void Press() => gateEat = true;

        // the gun, or a piece he is building with
        static bool MouseElsewhere()
        {
            if (LoopRig.HandsTaken != null && LoopRig.HandsTaken()) return true;
            return LoopGun.TriggerTaken != null && LoopGun.TriggerTaken();
        }

        // no fist while food is in the hand. Taken and given back within the frame, so the one who had it keeps it
        void TakeMouse()
        {
            before = LoopRig.HandsTaken;
            LoopRig.HandsTaken = mine;
        }

        void GiveMouse()
        {
            if (LoopRig.HandsTaken == mine) LoopRig.HandsTaken = before;
            before = null;
        }

        Vector3 Mouth => walker.transform.position + Vector3.up * 1.5f;

        void Begin(int food)
        {
            if (!Rules.Eat(food, false, out string why))
            {
                rig.Say(why);
                LoopSound.Play(LoopSound.Refused, Mouth);
                return;
            }
            place = bag.Inv.Selected;
            rig.Say($"eating the {Menu.Name(food)}", S.eatS);
            Sfx.Play("cloth_pack_open", Mouth, 0.5f);
        }

        void Broken(string why)
        {
            rig.Say($"stopped eating: {why}");
            LoopSound.Play(LoopSound.Refused, Mouth);
        }

        void Done(int food, bool hot)
        {
            bag.Inv.TakeFrom(place);
            Eaten++;
            string left = Menu.Leaves(food);
            if (left != null) Leave(bag, one, left);
            Sfx.Play("effort_breath", Mouth, 0.5f);
            rig.Say($"ate the {Menu.Name(food)}: strength and health come back for {Rules.Left:0} s");
        }

        static int laid;

        // what is left goes in the pack; with no room it lies at his feet
        public static void Leave(LoopInventory bag, OneRig one, string id)
        {
            if (bag.Inv.Add(id, id) >= 0) return;
            var items = FindAnyObjectByType<ItemsRig>();
            if (!items || items.Table == null || items.Table.Row(id) == null) return;
            var man = one.Valley.Player.transform;
            var at = man.position + man.forward * 0.6f;
            at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
            items.SetByHand(id, at, 0f, 200000 + ++laid);
        }

        // ---- the body the rules work on ----
        public float FeltC => body.FeltNow;
        public float Warmth => body.Warmth / 100f;
        public float Health => body.Health;
        public float HealthMax => 100f;
        public void AddHealth(float v)
        {
            if (body.Hold) return;
            body.Health = Mathf.Min(HealthMax, body.Health + v * Menu.HealthS(Rules.Meal));
        }
        public void AddStamina(float v)
        {
            var legs = one.Move ? one.Move.PlayerBody : null;
            if (legs) legs.Stamina = Mathf.Max(legs.Stamina, Mathf.Min(legs.Top, legs.Stamina + v));
        }
        public bool CanEat => walker.Grounded && walker.Speed < S.stillMs && InHand >= 0 && (!Rules.Eating || bag.Inv.Selected == place && InHand == Rules.EatFood);
        public bool CanInject => false;
    }
}
