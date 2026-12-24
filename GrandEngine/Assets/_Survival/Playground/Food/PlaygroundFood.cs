using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Food;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    // FOOD-1 (the director, 12-23): food and healing to try, in the playground only, behind one switch in the Tab panel (off when new, then
    // as he left it). Off: nothing of this is in the world and nothing here touches him.
    // What he carries is in the pack (PlaygroundPack): F takes, Q puts down, 1 to 0 put a food in the hand. E sets that food down by the
    // fire, Z eats it (or the hot one by the fire), X uses an injector from anywhere in the pack.
    // Order 50: after the host has read the mouse (0), before the body reads Mix.Aiming (200).
    [DefaultExecutionOrder(50)]
    public sealed class PlaygroundFood : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (h && !h.GetComponent<PlaygroundFood>()) h.gameObject.AddComponent<PlaygroundFood>();
        }

        public PlaygroundHost Host { get; private set; }
        public readonly FoodSettings Settings = new FoodSettings();
        public readonly PlaygroundFoodPlace Place = new PlaygroundFoodPlace();
        public PlaygroundFoodTune Tune { get; private set; }
        public FoodRules Rules { get; private set; }
        public PlaygroundFoodMan Man { get; private set; }
        public PlaygroundFoodCamp Camp { get; private set; }
        public readonly FoodHud Hud = new FoodHud();
        public PlaygroundPack Pack { get; private set; }
        public const string InjectorId = "injector";
        public string Note { get; private set; } = "";
        public int Bites { get; private set; }
        public int Deaths { get; private set; }
        public bool Dead => deadT > 0f;

        const float DeadS = 3f, NoteS = 2.5f;
        PlaygroundFreeClimb climb;
        readonly LifeBar bar = new LifeBar();
        readonly WalkOnly slow = new WalkOnly();
        PlaygroundFoodCamp.Set eatingHot;
        MixBody mix;
        // the food on its way from his pack to the fire, -1: none; what his left hand shows
        int setting = -1;
        GameObject inHand;
        float healthWas, noteT, deadT;
        bool held;

        void Awake()
        {
            Host = GetComponent<PlaygroundHost>();
            Tune = new PlaygroundFoodTune(Settings, Place);
        }
        void OnDestroy()
        {
            Tune?.End();
        }

        void Say(string s)
        {
            Note = s;
            noteT = NoteS;
        }

        string IdOf(int food) => food < 0 ? InjectorId : Settings.foods[food].id;
        /// <summary>How many of a food he carries; -1: injectors</summary>
        public int Has(int food) => Pack && Pack.Inv != null ? Pack.Inv.CountOf(IdOf(food)) : 0;
        /// <summary>The food in his hand, or -1</summary>
        public int FoodInHand
        {
            get
            {
                string id = Pack.InHand;
                return id == null ? -1 : System.Array.FindIndex(Settings.foods, f => f.id == id);
            }
        }
        bool HasFood
        {
            get
            {
                for (int i = 0; i < Settings.foods.Length; i++)
                    if (Has(i) > 0) return true;
                return false;
            }
        }
        // the kinds, and the camp's things on the ground, as the pack has them
        void IntoPack()
        {
            for (int i = -1; i < Settings.foods.Length; i++)
            {
                int food = i;
                var k = new PlaygroundPack.Kind { Id = IdOf(food), Name = Name(food), Look = () => Camp.Body(food, Vector3.zero) };
                if (food < 0)
                {
                    k.Most = () => Mathf.RoundToInt(Settings.injCarry);
                    k.Icon = Resources.Load<Texture2D>("Food/glyph_injector");
                }
                Pack.Know(k);
            }
            foreach (var t in Camp.Things)
            {
                var thing = t;
                thing.Lying = Pack.Lay(IdOf(thing.Food), new object(), thing.At, thing.Go);
                thing.Lying.Taken = _ =>
                {
                    Camp.Take(thing);
                    Sfx.Play2D("pickup_rustle");
                };
            }
            Camp.Back = t =>
            {
                t.Lying.Things.Add(new object());
                t.Lying.There = true;
            };
        }
        void EmptyHim()
        {
            for (int i = -1; i < Settings.foods.Length; i++)
                while (Pack.Take(IdOf(i)) != null) { }
        }
        // the part goes off: nothing of it stays in the pack or on the ground
        void OutOfPack()
        {
            EmptyHim();
            for (int i = -1; i < Settings.foods.Length; i++)
            {
                string id = IdOf(i);
                foreach (var l in Pack.OnGround.FindAll(x => x.Id == id))
                {
                    Pack.Forget(l);
                    Destroy(l.Go);
                }
                Pack.Kinds.Remove(id);
            }
        }

        void TurnOn()
        {
            var refs = Resources.Load<PlaygroundFoodRefs>("PlaygroundFoodRefs");
            int lane = Mathf.Max(0, Host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane));
            FireView.Eye = Host.Camera.Cam;
            Camp = new GameObject("Food camp (FOOD-1)").AddComponent<PlaygroundFoodCamp>();
            Camp.transform.SetParent(transform, false);
            Camp.Build(Settings, refs ? refs.fire : null, Host.Course.Lanes[lane].X, (x, z) => Host.Course.Data.SurfaceHeight(x, z));
            Man = new PlaygroundFoodMan(Host, climb);
            Rules = new FoodRules(Settings, Man) { InPack = () => Has(-1), OutOfPack = () => Pack.Take(InjectorId) };
            IntoPack();
            mix = Host.Mix;
            mix.ActTouch += Touched;
            Rules.Ate += (food, hot) =>
            {
                if (hot && eatingHot != null) Camp.TakeBack(eatingHot);
                else Pack.Take(IdOf(food));
                eatingHot = null;
                Sfx.Play2D("pickup_rustle", 0.6f);
                Say($"ate the {Settings.foods[food].name}, {(hot ? "hot" : "cold")}");
            };
            Rules.Injected += () => Sfx.Play2D("effort_breath");
            Rules.BrokenOff += why =>
            {
                eatingHot = null;
                if (mix.Acting == ArmAct.Eat || mix.Acting == ArmAct.Inject) mix.ActStop();
                Say($"broken off ({why}): nothing used");
            };
            healthWas = climb.Health;
        }
        void TurnOff()
        {
            Hold(false);
            if (Dead) Rise();
            mix.ActTouch -= Touched;
            mix.ActStop();
            setting = -1;
            if (inHand) Destroy(inHand);
            OutOfPack();
            Pack.View.LeftHigh = 0f;
            Destroy(Camp.gameObject);
            Camp = null;
            Rules = null;
            Man = null;
            eatingHot = null;
            Hud.Clear();
            Note = "";
        }

        void Update()
        {
            if (!Host || !Host.Ready || !Host.Player || !Host.Mix) return;
            if (!climb) climb = GetComponent<PlaygroundFreeClimb>();
            if (!climb || !climb.Climb || !Host.Body) return;
            if (!Pack) Pack = GetComponent<PlaygroundPack>();
            if (!Pack || Pack.Inv == null) return;
            Tune.Step(Time.unscaledDeltaTime);
            if (Place.On != (Camp != null))
            {
                if (Place.On) TurnOn();
                else TurnOff();
            }
            if (!Camp) return;

            float dt = Time.deltaTime;
            var feet = Host.Player.transform.position;
            if (noteT > 0f && (noteT -= dt) <= 0f) Note = "";
            Camp.Step(Place.FireBurns, dt);
            Man.AirC = Place.AirC;
            Man.FireC = Camp.FireC(feet);
            Man.HeavyToo = Place.HeavyToo;

            // a fall or a knock took health since the last frame (what the cold takes is this class's own and is no hurt)
            if (climb.Health < healthWas - 0.01f) Rules.Hurt();
            if (!Dead && Camp.Bites(feet, Place.BiteReach, Place.BiteEvery, dt))
            {
                Bites++;
                Man.AddHealth(-Place.Bite);
                Rules.Hurt();
            }
            if (!Dead && Host.Input.enabled) Keys(feet);
            // put down or dropped in the middle of it
            if (Rules.Eating && !Rules.EatHot && Has(Rules.EatFood) == 0 || Rules.Injecting && Rules.Injectors == 0) Rules.Stop("it is not in the pack any more");
            Rules.Step(dt);
            Arms();
            Man.WarmthStep(Rules.FeltC, dt);
            Life(dt);
            healthWas = climb.Health;
            Hold(Rules.Injecting);
            Show(feet, dt);
        }

        void Life(float dt)
        {
            if (Dead)
            {
                if ((deadT -= dt) <= 0f) Rise();
                return;
            }
            if (Place.StopsAt1)
            {
                if (climb.Health < 1f) climb.AddHealth(1f - climb.Health);
                return;
            }
            if (climb.Health > 0f) return;
            deadT = DeadS;
            Deaths++;
            if (climb.Climb.OnWall) climb.Climb.LetGo("dead");
            Host.Mix.Die(0);
            Say("dead: he begins again at the start");
            noteT = DeadS;
        }
        void Rise()
        {
            deadT = 0f;
            Host.Mix.Revive();
            int lane = Host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane);
            if (lane >= 0) Host.GoToLane(lane, -3f);
            climb.AddHealth(100f);
            Man.SetWarmth(100f);
            Rules.Reset();
            setting = -1;
            EmptyHim();
        }

        // the second an injector takes: he walks, does not aim, and takes hold of nothing
        void Hold(bool on)
        {
            var w = Host.Player;
            if (on) Host.Mix.Aiming = false;
            if (on == held) return;
            held = on;
            if (on)
            {
                slow.Inner = w.Rules;
                w.Rules = slow;
            }
            else if (ReferenceEquals(w.Rules, slow)) w.Rules = slow.Inner;
            climb.Climb.enabled = !on;
        }

        void Keys(Vector3 feet)
        {
            var kb = Keyboard.current;
            if (kb == null) return;
            if (setting >= 0) return;
            if (kb.eKey.wasPressedThisFrame) SetDown(feet);
            if (kb.zKey.wasPressedThisFrame) Eat(feet);
            if (kb.xKey.wasPressedThisFrame)
            {
                if (Rules.Inject(out string why))
                {
                    Sfx.Play2D("reload_end");
                    mix.Act(ArmAct.Inject, Settings.injUseS);
                }
                else Say(why);
            }
        }
        void SetDown(Vector3 feet)
        {
            if (Rules.Eating || Rules.Injecting || !Camp.AtFire(feet) || mix.Acting != ArmAct.None) return;
            int food = FoodInHand;
            if (food < 0)
            {
                if (HasFood) Say(PickOne);
                return;
            }
            if (!Camp.Room)
            {
                Say("no more room by the fire");
                return;
            }
            // his hand sets it down (Touched); with no movement, or too far for his arm, it is there at once
            setting = food;
            if (!mix.Act(ArmAct.SetDown, -1f, Camp.NextAt(out _))) Touched(ArmAct.SetDown);
        }
        string PickOne => "no food in the hand: " + (Host.ShowReadout ? "close the test panel (`), then " : "") + "1 to 0 pick one";
        void Touched(ArmAct kind)
        {
            if (kind != ArmAct.SetDown || setting < 0) return;
            int food = setting;
            setting = -1;
            if (inHand) Destroy(inHand);
            if (!Camp.Room || Pack.Take(IdOf(food)) == null) return;
            Camp.SetDown(food);
            Sfx.Play("cant_thud", Camp.FireAt, 0.5f);
            Say($"the {Name(food)} is by the fire");
        }
        void Eat(Vector3 feet)
        {
            var hot = Camp.AtFire(feet) ? Camp.HotOne : null;
            int food = hot != null ? hot.Food : FoodInHand;
            if (food < 0)
            {
                Say(HasFood ? PickOne : "no food");
                return;
            }
            if (!Rules.Eat(food, hot != null, out string why))
            {
                Say(why);
                return;
            }
            eatingHot = hot;
            Sfx.Play2D("cloth_pack_open");
            mix.Act(ArmAct.Eat, Settings.eatS);
        }

        // the rules' own clock leads his arms; the thing is in his left hand meanwhile
        void Arms()
        {
            var act = mix.Acting;
            if (Rules.Eating && act == ArmAct.Eat) mix.ActShare(Rules.EatShare);
            if (Rules.Injecting && act == ArmAct.Inject) mix.ActShare(Rules.InjectShare);
            // broken off before his hand was there: it is still in the pack
            if (setting >= 0 && act != ArmAct.SetDown) setting = -1;
            if (inHand)
            {
                // the hand takes it away with it, it does not go out in front of his chest
                if (mix.ActW < 0.3f && act == ArmAct.None) Destroy(inHand);
                return;
            }
            bool eat = Rules.Eating && act == ArmAct.Eat, inject = Rules.Injecting && act == ArmAct.Inject;
            if (!eat && !inject && setting < 0) return;
            inHand = Camp.Body(inject ? -1 : eat ? Rules.EatFood : setting, Vector3.zero);
            inHand.name += " (in the hand)";
            var t = inHand.transform;
            t.SetParent(mix.ActHand, false);
            t.localPosition = Vector3.zero;
            t.localRotation = inject ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
            t.localScale = Vector3.one / Mathf.Max(1e-4f, mix.ActHand.lossyScale.x);
        }
        string Name(int food) => food < 0 ? "injector" : Settings.foods[food].name;

        /// <summary>What a key would do here; empty: nothing</summary>
        public string Hint(Vector3 feet)
        {
            if (Dead) return "";
            if (Rules.Eating) return $"eating the {Settings.foods[Rules.EatFood].name}  {Rules.EatShare * 100f:0} %";
            if (Rules.Injecting) return $"injector  {Rules.InjectShare * 100f:0} %";
            if (!Camp.AtFire(feet)) return "";
            var hot = Camp.HotOne;
            string s = hot != null ? $"Z  eat the {Settings.foods[hot.Food].name}, hot" : "";
            if (hot == null && Camp.Heating.Count > 0)
            {
                float most = 0f;
                foreach (var h in Camp.Heating) most = Mathf.Max(most, h.Heat);
                s = $"heating  {most * 100f:0} %";
            }
            int food = FoodInHand;
            if (food >= 0 && Camp.Room) s += (s == "" ? "" : "      ") + $"E  set the {Name(food)} by the fire";
            return s;
        }

        void Show(Vector3 feet, float dt)
        {
            var gun = Host.Mix.RifleOn && !Man.OnWall && !Dead;
            bool hurt = climb.Health < 99.5f, wait = Rules.Wait > 0f || Rules.FlowShare > 0f;
            Hud.Numbers = Place.Numbers;
            // the climb panel's key help lies along the bottom of the screen while Tab shows it
            Hud.LiftPx = Host.ShowReadout ? 106f : 0f;
            Hud.Bright = Mathf.Lerp(0.8f, 1f, Mathf.Max(FireView.WoodDay(), Mathf.Clamp01(Man.FireC / 10f)));
            Hud.Step(new FoodHud.State
            {
                FedHot = Rules.FedHot,
                FedCold = Rules.Fed && !Rules.Hot,
                Heated = Man.FireC >= 1f,
                Sheltered = Camp.UnderRoof(feet),
                Left = Rules.Left,
                Total = Rules.Total,
                MealC = Rules.MealC,
                Injector = gun || hurt || wait,
                Injectors = Rules.Injectors,
                Flow = Rules.FlowShare,
                Wait = Rules.Wait,
            }, dt);
            // the pack keeps the clicks off the list's room
            Pack.View.LeftHigh = Pack.Open ? Hud.ListHigh : 0f;
        }

        // ---- drawn ----
        void OnGUI()
        {
            if (!Host || !Host.Ready) return;
            if (Camp && Event.current.type == EventType.Repaint)
            {
                float u = Screen.height / 1080f;
                Hud.Draw(Pack.Open ? Pack.View.LeftRoom : (Rect?)null);
                // the life bar as UI-STATE-1 has it: 40 from the left, its housing's top at 1016, one px of the drawing = one px at 1080
                bar.Draw(FoodHud.RowX * u, (1016f + LifeBar.H + LifeBar.Spike) * u - Hud.LiftPx, u / LifeBar.UnitFor(1f), Man.Health / 100f, Man.Warmth, true);
                float mid = Screen.width / u * 0.5f;
                string hint = Hint(Host.Player.transform.position);
                if (hint != "" && !Pack.Open) Hud.Text(hint, mid, 830f, 22f, Color.white, 1f, u);
                if (Note != "") Hud.Text(Note, mid, 796f, 20f, new Color(0.8f, 0.85f, 0.9f), Mathf.Clamp01(noteT / 0.3f), u);
            }
            if (Host.ShowReadout && Cursor.lockState != CursorLockMode.Locked) Panel();
        }

        Vector2 scroll;
        GUIStyle small, head;
        const float PanelW = 620f, RowH = 21f;
        void Panel()
        {
            small ??= new GUIStyle(GUI.skin.label) { wordWrap = false, fontSize = 12 };
            head ??= new GUIStyle(GUI.skin.toggle) { fontStyle = FontStyle.Bold, fontSize = 14 };
            // under the host's boxes, over the key help
            float top = 312f, room = Screen.height - 114f - top;
            var on = Tune.Find("on");
            if (!Place.On)
            {
                GUI.Box(new Rect(10f, top, PanelW, 30f), "");
                if (GUI.Toggle(new Rect(20f, top + 5f, PanelW - 20f, 22f), false, " FOOD AND HEALING (off)", head)) on.Set(1f);
                return;
            }
            // two to a row
            float full = 58f + RowH * Mathf.Ceil((Tune.Rows.Count - 1) * 0.5f) + 8f, tall = Mathf.Min(full, Mathf.Max(80f, room));
            GUI.Box(new Rect(10f, top, PanelW, tall), "");
            scroll = GUI.BeginScrollView(new Rect(10f, top, PanelW, tall), scroll, new Rect(0f, 0f, PanelW - 20f, full), false, false);
            if (!GUI.Toggle(new Rect(10f, 5f, 200f, 22f), true, " FOOD AND HEALING", head)) on.Set(0f);
            if (Tune.Changed > 1 && GUI.Button(new Rect(400f, 5f, 190f, 20f), $"all as built ({Tune.Changed - 1} changed)")) Tune.BackToBuilt();
            string pack = "";
            for (int i = 0; i < Settings.foods.Length; i++) pack += $"{Settings.foods[i].name} {Has(i)}   ";
            if (Rules != null)
                GUI.Label(new Rect(10f, 28f, PanelW - 30f, 22f), Pack.On ? $"F take   1 to 0 in the hand   E set by the fire   Z eat   X injector:   {pack}" : "the PACK switch is off: he can take nothing", small);
            if (Rules != null)
                GUI.Label(new Rect(215f, 6f, 190f, 22f), $"feels {Rules.FeltC:+0;-0;0}  heals {Rules.WarmHeal + Rules.FoodHeal + Rules.InjectorHeal:0.00}/s", small);
            for (int i = 1; i < Tune.Rows.Count; i++)
            {
                var r = Tune.Rows[i];
                float x = (i - 1) % 2 == 0 ? 10f : 308f, y = 52f + RowH * ((i - 1) / 2);
                if (r.Toggle)
                {
                    bool was = r.Get() > 0.5f, now = GUI.Toggle(new Rect(x, y, 290f, 20f), was, " " + r.Label);
                    if (now != was) r.Set(now ? 1f : 0f);
                    continue;
                }
                float v = r.Get();
                GUI.Label(new Rect(x, y, 200f, 20f), $"{r.Label}: {v:0.##}", small);
                float set = GUI.HorizontalSlider(new Rect(x + 200f, y + 5f, 88f, 14f), v, r.Lo, r.Hi);
                if (set != v) r.Set(set);
            }
            GUI.EndScrollView();
        }
    }
}
