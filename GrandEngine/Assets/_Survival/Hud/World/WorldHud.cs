using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.Hud
{
    // HUD-1 step 2 (ONE-1): the one HUD in the world's scenes (Survival_Loop with the crash site, SiegePlay, BuildPlay, GridPlay, GunPlay): wherever a LoopInventory is.
    // It reads the world and fills HudState; the pack's rules stay in LoopInventory. It changes nothing but what a click in the pack asks LoopInventory for.
    [DefaultExecutionOrder(29000)]
    public sealed class WorldHud : MonoBehaviour, LoopInventory.IPackScreen
    {
        static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => hooked = false;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!hooked)
            {
                hooked = true;
                SceneManager.sceneLoaded += (s, m) => Attach();
            }
            Attach();
        }
        static void Attach()
        {
            var bag = FindAnyObjectByType<LoopInventory>();
            if (!bag || bag.GetComponent<WorldHud>()) return;
            var hud = GameHud.Get();
            if (!hud) return;
            var w = bag.gameObject.AddComponent<WorldHud>();
            w.bag = bag;
            w.hud = hud;
            w.carry = Resources.Load<CarrySettings>("CarrySettings");
            OldHud.Off = true;
        }

        LoopInventory bag;
        GameHud hud;
        CarrySettings carry;
        InventoryView view;
        LoopRig loop;
        LoopCraft craft;
        LoopHaul haul;
        WoodFireRig fire;
        ColdBody cold;
        OneRig one;
        LoopGun gun;
        GridBuild grid;
        CrashWatchSearch search;
        CrashWatchPatrol patrol;
        float lookT;
        int weighed = -1;
        float kg, lifeWas = -1f, healT;
        readonly HudBody body = new HudBody();
        readonly HudGround ground = new HudGround();
        NightHealth night;

        void OnDisable() => OldHud.Off = false;

        void Find()
        {
            // some of them are made at run time
            if (Time.unscaledTime < lookT) return;
            lookT = Time.unscaledTime + 1f;
            if (!loop) loop = GetComponent<LoopRig>();
            if (!craft) craft = GetComponent<LoopCraft>();
            if (!haul) haul = GetComponent<LoopHaul>();
            if (!fire) fire = GetComponent<WoodFireRig>();
            if (!cold) cold = GetComponent<ColdBody>();
            if (!night) night = FindAnyObjectByType<NightHealth>();
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!gun) gun = FindAnyObjectByType<LoopGun>();
            if (!grid) grid = FindAnyObjectByType<GridBuild>();
            if (!search) search = FindAnyObjectByType<CrashWatchSearch>();
            if (!patrol) patrol = FindAnyObjectByType<CrashWatchPatrol>();
        }

        void MakePack()
        {
            view = hud.ShowPack(bag.Inv);
            view.NameOf = bag.ShownName;
            view.Moving = bag.HandBack;
            view.Dropped += bag.DropOut;
            view.Made += bag.ByHand;
            view.ListClicked += bag.ListClick;
            view.Hands.Add(new InventoryView.Handmade { Name = "Axe" });
            view.Hands.Add(new InventoryView.Handmade { Name = "Bench" });
            bag.Pack = this;
        }

        void LateUpdate()
        {
            Find();
            if (bag.Inv == null) return;
            if (!view) MakePack();
            hud.Hidden = loop && loop.RunOver;
            hud.StillCam = LoopInventory.StillMode ? LoopInventory.StillCam ? LoopInventory.StillCam : Eye : null;
            OldHud.Help = fire && fire.FullHelp;
            Pack();
            Life();
            Air();
            Breath();
            Gun();
            Prompt();
            Message();
        }
        Camera Eye => one != null && one.Valley != null && one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;

        void Pack()
        {
            if (view.Open != bag.PackShown) view.Show(bag.PackShown);
            for (int i = 0; i < view.Hands.Count; i++)
            {
                view.Hands[i].Can = bag.HandCan(i);
                view.Hands[i].Needs = bag.HandNeeds(i);
            }
            view.List = bag.ListText;
            if (carry)
            {
                if (weighed != bag.Inv.Version)
                {
                    weighed = bag.Inv.Version;
                    kg = carry.Weigh(bag.Inv);
                }
                view.Aside = $"{kg:0.0} / {carry.limitKg:0} kg";
                view.AsideLoud = kg > carry.limitKg + 0.001f;
            }
            var m = Mouse.current;
            if (m == null || !bag.PackShown && view.List == "") return;
            if (m.leftButton.wasPressedThisFrame) view.Press(m.position.ReadValue(), false);
            else if (m.rightButton.wasPressedThisFrame) view.Press(m.position.ReadValue(), true);
        }

        void Life()
        {
            var s = hud.State;
            if (cold)
            {
                s.Life = cold.Health / 100f;
                s.Warmth = cold.Warmth / 100f;
                s.Warming = cold.HeatNow > 0.5f;
            }
            // the guns' own damage has its own count: the bar shows whichever is nearer to the end
            if (gun && gun.Ready)
            {
                float hp = gun.Hp / gun.playerHp;
                s.Life = s.Life < 0f ? hp : Mathf.Min(s.Life, hp);
            }
            if (s.Life > lifeWas + 1e-5f && lifeWas >= 0f) healT = Time.time + 0.5f;
            lifeWas = s.Life;
            s.Healing = Time.time < healT;
        }

        // the ring and the signs of his states
        void Air()
        {
            var s = hud.State;
            var snow = one != null ? one.Snow : null;
            var top = hud.look.top;
            if (!top) return;
            if (snow)
            {
                float felt = snow.ShownFeltC;
                if (!float.IsNaN(felt)) s.Felt = felt;
                s.WindMs = snow.ShownOpenMs;
                var eye = Eye;
                // told is where it blows to; shown is where it comes from
                if (eye) s.WindFromDeg = Mathf.DeltaAngle(eye.transform.eulerAngles.y, snow.WindDeg + 180f);
                body.HeatC = snow.Now.HeatC;
                body.Blocked = snow.Now.Shelter;
                if (one.Clock != null) s.Light = Mathf.Clamp01(one.Clock.Light);
            }
            if (cold) body.Warmth = cold.Warmth / 100f;
            var w = Him;
            if (w) body.Wet = w.Wet;
            if (w) body.Burns = w.Env.HurtPerS > 0f;
            if (night && night.BurnPerS > 0f) body.Burns = true;
            body.TooHeavy = carry && kg > carry.limitKg + 0.001f;
            body.Tell(s, top, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }
        Walker Him => one != null && one.Valley != null ? one.Valley.Player : null;

        void Breath()
        {
            var b = one != null && one.Move ? one.Move.PlayerBody : null;
            var w = Him;
            if (!b || !b.Settings || !w) return;
            var r = b.Settings.stamina;
            float max = Mathf.Max(1f, r.max);
            ground.Tell(hud.State, hud.look, Eye, w.transform.position + Vector3.up * hud.look.hipsUp, b.Stamina / max, b.Top / max, b.Exhausted, r.recoverAt / max, Time.deltaTime);
        }

        void Gun()
        {
            var s = hud.State;
            if (!gun || !gun.Ready || !gun.isActiveAndEnabled || gun.FrameNow == GunFrame.Axe) return;
            s.Gun = gun.CurRow.Name.ToUpperInvariant();
            s.Rounds = gun.Cur.Mag;
            s.Magazine = gun.Cur.MagSize;
            if (gun.AmmoOn) s.Spare = gun.FrameNow == GunFrame.Pistol ? gun.Mags : gun.FrameNow == GunFrame.Launcher ? gun.Shells : gun.RifleMags;
            s.Reload = gun.ReloadShare;
            s.Aim = !gun.PanelOpen;
        }

        // one prompt: what the next press does, the nearest claim first
        void Prompt()
        {
            var s = hud.State;
            if (grid && grid.BuildWord != "")
            {
                Say(s, grid.AimOk ? "LMB" : null, grid.BuildWord);
                return;
            }
            if (search && search.Aimed != null)
            {
                Say(s, "F", search.SearchWord, search.SearchShare);
                return;
            }
            if (patrol && patrol.Armed && patrol.CaseInReach() != null)
            {
                Say(s, "F", "take the ammo case");
                return;
            }
            if (loop && loop.TreeLine != "")
            {
                Say(s, null, loop.TreeLine);
                return;
            }
            if (!fire || !fire.Ready) return;
            if (bag.BundleAimed(out _))
            {
                Say(s, "F", "take the bundle");
                return;
            }
            var a = fire.Aimed;
            var match = fire.Matches > 0 ? fire.MatchPick : null;
            if (match != null)
            {
                Say(s, "C", $"match to the {match.Name}, {WoodFireRig.State(match)}");
                return;
            }
            if (a == null) return;
            string what = $"{a.Name}, {WoodFireRig.State(a)}";
            bool take = bag.OneHand(a, out _) && bag.Inv.HasRoom(LoopInventory.IdOf(a)) || fire.CanTake(a, out _);
            Say(s, take ? "F" : null, take ? "take " + what : what);
        }
        static void Say(HudState s, string key, string word, float hold = HudState.None)
        {
            s.PromptKey = key;
            s.PromptWord = word;
            s.PromptHold = hold;
        }

        // one line: what was just said, else what stands
        void Message()
        {
            var s = hud.State;
            string m = fire ? fire.SayNow : "";
            if (m == "" && gun && gun.Ready && gun.isActiveAndEnabled) m = gun.LineNow;
            if (m == "" && grid) m = grid.BuildLine;
            if (m == "" && craft) m = craft.Hint;
            if (m == "" && patrol && patrol.Armed && patrol.Gun && !patrol.Gun.enabled) m = "the same number key again: hands empty, the rifle out";
            if (m == "" && fire && fire.Hands.Count > 0) m = "in the arms: " + fire.ArmWords() + (fire.Hands.Count > 1 ? "     Q down, hold Q all" : "     Q down");
            s.Message = m;
        }

        // ---- LoopInventory's gates ask for these ----
        public RectTransform HandRt(int i) => view ? view.HandRt(i) : null;
        public RectTransform ListRt => view ? view.ListRt : null;
        public float WearShown(int i) => view ? view.WearShown(i) : -1f;
        public float BarHalfPx => view ? view.BarWidePx * 0.5f * 720f / Screen.height : 0f;
    }
}
