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
    // E takes a thing up, or sets a food down by the fire. Z eats. X uses an injector. Q picks the food.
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
        /// <summary>The foods he carries, by kind</summary>
        public int[] Pack { get; private set; }
        public int Chosen { get; private set; }
        public string Note { get; private set; } = "";
        public int Bites { get; private set; }
        public int Deaths { get; private set; }
        public bool Dead => deadT > 0f;

        const float DeadS = 3f, NoteS = 2.5f;
        PlaygroundFreeClimb climb;
        readonly LifeBar bar = new LifeBar();
        readonly WalkOnly slow = new WalkOnly();
        PlaygroundFoodCamp.Set eatingHot;
        float healthWas, noteT, deadT;
        bool held;

        void Awake()
        {
            Host = GetComponent<PlaygroundHost>();
            Pack = new int[Settings.foods.Length];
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

        void TurnOn()
        {
            var refs = Resources.Load<PlaygroundFoodRefs>("PlaygroundFoodRefs");
            int lane = Mathf.Max(0, Host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane));
            FireView.Eye = Host.Camera.Cam;
            Camp = new GameObject("Food camp (FOOD-1)").AddComponent<PlaygroundFoodCamp>();
            Camp.transform.SetParent(transform, false);
            Camp.Build(Settings, refs ? refs.fire : null, Host.Course.Lanes[lane].X, (x, z) => Host.Course.Data.SurfaceHeight(x, z));
            Man = new PlaygroundFoodMan(Host, climb);
            Rules = new FoodRules(Settings, Man);
            Rules.Ate += (food, hot) =>
            {
                if (hot && eatingHot != null) Camp.TakeBack(eatingHot);
                else Pack[food]--;
                eatingHot = null;
                Sfx.Play2D("pickup_rustle", 0.6f);
                Say($"ate the {Settings.foods[food].name}, {(hot ? "hot" : "cold")}");
            };
            Rules.Injected += () => Sfx.Play2D("effort_breath");
            Rules.BrokenOff += why =>
            {
                eatingHot = null;
                Say($"broken off ({why}): nothing used");
            };
            healthWas = climb.Health;
        }
        void TurnOff()
        {
            Hold(false);
            if (Dead) Rise();
            Destroy(Camp.gameObject);
            Camp = null;
            Rules = null;
            Man = null;
            eatingHot = null;
            System.Array.Clear(Pack, 0, Pack.Length);
            Hud.Clear();
            Note = "";
        }

        void Update()
        {
            if (!Host || !Host.Ready || !Host.Player || !Host.Mix) return;
            if (!climb) climb = GetComponent<PlaygroundFreeClimb>();
            if (!climb || !climb.Climb || !Host.Body) return;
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

            // a fall or a knock took health since the last frame (what the cold takes is this class's own and is no hurt)
            if (climb.Health < healthWas - 0.01f) Rules.Hurt();
            if (!Dead && Camp.Bites(feet, Place.BiteReach, Place.BiteEvery, dt))
            {
                Bites++;
                Man.AddHealth(-Place.Bite);
                Rules.Hurt();
            }
            if (!Dead && Host.Input.enabled) Keys(feet);
            Rules.Step(dt);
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
            System.Array.Clear(Pack, 0, Pack.Length);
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
            if (kb.qKey.wasPressedThisFrame) Next();
            if (kb.eKey.wasPressedThisFrame) Take(feet);
            if (kb.zKey.wasPressedThisFrame) Eat(feet);
            if (kb.xKey.wasPressedThisFrame)
            {
                if (Rules.Inject(out string why)) Sfx.Play2D("reload_end");
                else Say(why);
            }
        }
        void Next()
        {
            for (int i = 1; i <= Pack.Length; i++)
            {
                int k = (Chosen + i) % Pack.Length;
                if (Pack[k] <= 0) continue;
                Chosen = k;
                break;
            }
            Say(Pack[Chosen] > 0 ? Settings.foods[Chosen].name : "no food");
        }
        void Take(Vector3 feet)
        {
            if (Rules.Eating || Rules.Injecting) return;
            var t = Camp.Near(feet);
            if (t != null)
            {
                if (t.Food < 0 && !Rules.TakeInjector())
                {
                    Say($"he carries {Settings.injCarry:0} at most");
                    return;
                }
                if (t.Food >= 0)
                {
                    Pack[t.Food]++;
                    if (Pack[Chosen] <= 0) Chosen = t.Food;
                }
                Camp.Take(t);
                Sfx.Play2D("pickup_rustle");
                Say("took " + Name(t.Food));
                return;
            }
            if (!Camp.AtFire(feet)) return;
            if (Pack[Chosen] <= 0) Next();
            if (Pack[Chosen] <= 0) return;
            if (!Camp.SetDown(Chosen))
            {
                Say("no more room by the fire");
                return;
            }
            Pack[Chosen]--;
            Sfx.Play("cant_thud", Camp.FireAt, 0.5f);
            Say($"the {Settings.foods[Chosen].name} is by the fire");
        }
        void Eat(Vector3 feet)
        {
            var hot = Camp.AtFire(feet) ? Camp.HotOne : null;
            if (hot == null && Pack[Chosen] <= 0)
            {
                Next();
                if (Pack[Chosen] <= 0) return;
            }
            if (!Rules.Eat(hot != null ? hot.Food : Chosen, hot != null, out string why))
            {
                Say(why);
                return;
            }
            eatingHot = hot;
            Sfx.Play2D("cloth_pack_open");
        }
        string Name(int food) => food < 0 ? "injector" : Settings.foods[food].name;

        /// <summary>What a key would do here; empty: nothing</summary>
        public string Hint(Vector3 feet)
        {
            if (Dead) return "";
            if (Rules.Eating) return $"eating the {Settings.foods[Rules.EatFood].name}  {Rules.EatShare * 100f:0} %";
            if (Rules.Injecting) return $"injector  {Rules.InjectShare * 100f:0} %";
            var t = Camp.Near(feet);
            if (t != null) return "E  take " + Name(t.Food);
            if (!Camp.AtFire(feet)) return "";
            var hot = Camp.HotOne;
            string s = hot != null ? $"Z  eat the {Settings.foods[hot.Food].name}, hot" : "";
            if (hot == null && Camp.Heating.Count > 0)
            {
                float most = 0f;
                foreach (var h in Camp.Heating) most = Mathf.Max(most, h.Heat);
                s = $"heating  {most * 100f:0} %";
            }
            if (Pack[Chosen] > 0) s += (s == "" ? "" : "      ") + $"E  set the {Settings.foods[Chosen].name} by the fire";
            return s;
        }

        /// <summary>Tab's panels are open and the mouse is free</summary>
        bool PanelShown => Host.ShowReadout && Cursor.lockState != CursorLockMode.Locked;
        /// <summary>The left edge of the climb's own panel, screen px (as PlaygroundFreeClimb draws it)</summary>
        public static float ClimbPanelX => Mathf.Max(640f, Screen.width - 580f) + 10f;

        void Show(Vector3 feet, float dt)
        {
            var gun = Host.Mix.RifleOn && !Man.OnWall && !Dead;
            bool hurt = climb.Health < 99.5f, wait = Rules.Wait > 0f || Rules.FlowShare > 0f;
            Hud.Numbers = Place.Numbers;
            // the climb panel's key help lies along the bottom of the screen while Tab shows it
            Hud.LiftPx = Host.ShowReadout ? 106f : 0f;
            Hud.InjLeftPx = PanelShown ? Screen.width - ClimbPanelX : 0f;
            Hud.Bright = Mathf.Lerp(0.8f, 1f, Mathf.Max(FireView.WoodDay(), Mathf.Clamp01(Man.FireC / 10f)));
            Hud.Step(new FoodHud.State
            {
                FedHot = Rules.FedHot,
                FedCold = Rules.Fed && !Rules.Hot,
                Heated = Man.FireC >= 1f,
                Sheltered = Camp.UnderRoof(feet),
                Left = Rules.Left,
                Total = Rules.Total,
                Injector = gun || hurt || wait,
                Injectors = Rules.Injectors,
                Flow = Rules.FlowShare,
                Wait = Rules.Wait,
            }, dt);
        }

        // ---- drawn ----
        void OnGUI()
        {
            if (!Host || !Host.Ready) return;
            if (Camp && Event.current.type == EventType.Repaint)
            {
                float u = Screen.height / 1080f;
                Hud.Draw();
                // the life bar as UI-STATE-1 has it: 40 from the left, its housing's top at 1016, one px of the drawing = one px at 1080
                bar.Draw(FoodHud.RowX * u, (1016f + LifeBar.H + LifeBar.Spike) * u - Hud.LiftPx, u / LifeBar.UnitFor(1f), Man.Health / 100f, Man.Warmth, true);
                float mid = Screen.width / u * 0.5f;
                string hint = Hint(Host.Player.transform.position);
                if (hint != "") Hud.Text(hint, mid, 830f, 22f, Color.white, 1f, u);
                if (Note != "") Hud.Text(Note, mid, 796f, 20f, new Color(0.8f, 0.85f, 0.9f), Mathf.Clamp01(noteT / 0.3f), u);
            }
            if (PanelShown) Panel();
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
            for (int i = 0; i < Pack.Length; i++) pack += $"{(i == Chosen ? ">" : "")}{Settings.foods[i].name} {Pack[i]}   ";
            if (Rules != null)
                GUI.Label(new Rect(10f, 28f, PanelW - 30f, 22f), $"E take / set by the fire   Z eat   X injector   Q food:  {pack}", small);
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
