using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;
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
            view.Hands.Add(new InventoryView.Handmade { Name = "Axe", Icon = hud.look.ThingPicture("axe") });
            view.Hands.Add(new InventoryView.Handmade { Name = "Bench", Icon = hud.look.ThingPicture("bench") });
            bag.Pack = this;
        }

        void LateUpdate()
        {
            Find();
            if (bag.Inv == null) return;
            if (!view) MakePack();
            hud.Hidden = loop && loop.RunOver;
            hud.StillCam = LoopInventory.StillMode ? LoopInventory.StillCam ? LoopInventory.StillCam : Eye : null;
            // the one key for test text and test keys; it starts off
            if (Keyboard.current != null && Keyboard.current.f12Key.wasPressedThisFrame) OldHud.ShowTests = !OldHud.ShowTests;
            OldHud.Help = OldHud.ShowTests && fire && fire.FullHelp;
            Pack();
            Life();
            Air();
            Watcher();
            Breath();
            Gun();
            Prompt();
            FireWords();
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
                view.Aside = OldHud.Tests ? $"{kg:0.0} / {carry.limitKg:0} kg" : $"{kg:0.0} kg"; // ONE-WORLD-1 (Coder 3, the Lead 12-25): the limit is a stand-in number, shown only with the test switch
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

        void Watcher()
        {
            var g = GazeRig.I;
            if (!g || !g.Ready) return;
            var s = hud.State;
            s.Wanted = g.Wanted / 100f;
            s.LockedOn = g.State == GazeState.Locked;
            s.Blind = g.State == GazeState.Blind;
        }
        // what the fire he looks at says of the night, beside its flames
        void FireWords()
        {
            if (!fire || !fire.Ready || fire.LastFire == null || fire.LastWords == "") return;
            var eye = Eye;
            if (!eye) return;
            var s = hud.State;
            s.FireWords = fire.LastWords;
            s.FireWordsAt = OnScreen(fire.LastFire.At + eye.transform.right * fire.LastFire.Radius);
        }
        // null: behind the camera, or there is none
        Vector2? OnScreen(Vector3 at)
        {
            var eye = Eye;
            if (!eye) return null;
            var v = eye.WorldToScreenPoint(at);
            return v.z > 0.1f ? new Vector2(v.x, v.y) : (Vector2?)null;
        }

        // one prompt: what the next press does, the nearest claim first
        void Prompt()
        {
            var s = hud.State;
            if (GE.Survival.CrashWatch.CrashWatchDeath.Down) return; // ONE-WORLD-1 (Coder 3, the Lead 12-25): no prompt beside the death line
            // first of all: F takes the rifle by reach alone, whatever he aims at
            if (patrol && patrol.RifleInReach())
            {
                Say(s, "F", "take the rifle");
                s.PromptAt = OnScreen(patrol.RifleAt + Vector3.up * 0.2f);
                return;
            }
            foreach (var z in SwarmSleeper.All)
            {
                if (!z || !z.Aimed || z.Taken) continue;
                Say(s, "F", "hold to take the core", z.TakeHold > 0f ? Mathf.Clamp01(z.TakeHold / Mathf.Max(0.1f, z.settings.takeHoldS)) : HudState.None);
                s.PromptAt = OnScreen(z.CorePos);
                return;
            }
            if (grid && grid.BuildWord != "")
            {
                Say(s, grid.AimOk ? "LMB" : null, grid.BuildWord);
                return;
            }
            // a press takes the case at once: before the two holds
            var ammo = patrol && patrol.Armed ? patrol.CaseInReach() : null;
            if (ammo != null)
            {
                Say(s, "F", "take the ammo case");
                s.PromptAt = OnScreen(ammo.At + Vector3.up * 0.2f);
                return;
            }
            if (search && search.Aimed != null)
            {
                Say(s, "F", search.SearchWord, search.SearchShare);
                s.PromptAt = OnScreen(search.Aimed.At + Vector3.up * 0.4f);
                return;
            }
            var dead = FrozenDead.I;
            if (dead && dead.Aimed != null)
            {
                Say(s, "F", dead.SearchT > 0f ? "searching" : "hold to search", dead.SearchShare);
                s.PromptAt = OnScreen(dead.Aimed.At + Vector3.up * 0.3f);
                return;
            }
            if (LetGoShown())
            {
                Say(s, "Q", "let go");
                s.PromptAt = OnScreen(fire.DragEnd);
                return;
            }
            if (loop && loop.TreeLine != "")
            {
                // the old line ends in its key: here the key has its own place
                int at = loop.TreeLine.IndexOf("   hold left mouse", System.StringComparison.Ordinal);
                Say(s, at < 0 ? null : "LMB", at < 0 ? loop.TreeLine : "hold: " + loop.TreeLine.Substring(0, at));
                if (loop.Working != null) s.PromptAt = OnScreen(loop.Working.At + Vector3.up * 1.3f);
                return;
            }
            if (!fire || !fire.Ready) return;
            if (CraftAsk.Verb && (CraftAsk.Word == ClothesTeach.LayWord || CraftAsk.Word == ClothesTeach.MakeWord))
            {
                Act(s);
                return;
            }
            bool drags = fire.Dragged != null;
            if (!drags && bag.BundleAimed(out var bundle))
            {
                Say(s, "F", "take the bundle");
                if (bundle.Go) s.PromptAt = OnScreen(bundle.Go.position);
                return;
            }
            var a = fire.Aimed;
            // a stone or the like is on the ground: it is what F takes when no wood is aimed at
            var thing = a == null && !drags ? bag.ItemAimed(out _) : null;
            if (thing)
            {
                Say(s, "F", "take " + bag.ShownName(thing.Id).ToLowerInvariant());
                s.PromptAt = OnScreen(thing.transform.position);
                return;
            }
            var match = fire.Matches > 0 ? fire.MatchPick : null;
            if (match != null)
            {
                Say(s, "C", $"match to the {match.Name}, {WoodFireRig.State(match)}");
                s.PromptAt = OnScreen((match.A + match.B) * 0.5f);
                return;
            }
            if (CraftAsk.Verb && CraftAsk.Word == ClothesTeach.DragWord)
            {
                Act(s);
                return;
            }
            // no plate without a key that acts
            if (!bag.TakesWood(a))
            {
                Carried(s);
                return;
            }
            Say(s, "F", $"take {a.Name}, {WoodFireRig.State(a)}");
            s.PromptAt = OnScreen((a.A + a.B) * 0.5f);
        }
        void Act(HudState s)
        {
            Say(s, CraftAsk.Key, CraftAsk.Word);
            s.PromptAt = OnScreen(CraftAsk.VerbAt);
        }
        // a tree he drags: the key that lets go of it, for the first seconds, after an F that did nothing, and by a bench that wants it
        bool LetGoShown()
        {
            var tree = fire && fire.Ready ? fire.Dragged : null;
            if (tree != dragged) dragT = Time.time + 4f;
            dragged = tree;
            if (tree == null) return false;
            if (Time.time < dragT || Time.time - bag.DragFAt < 4f) return true;
            var bench = craft && !craft.PlacingBench ? craft.TheBench : null;
            if (bench == null || bench.Built || FrozenDead.ClothesOn) return false;
            var to = tree.Mid - bench.At;
            to.y = 0f;
            return to.magnitude < 5f;
        }
        WoodPiece dragged;
        float dragT;
        // wood in his arms: the key that lets go of it, while he stands at a fire, and for the first seconds after a take
        void Carried(HudState s)
        {
            int n = fire.Hands.Count;
            if (n > carried) carriedT = Time.time + 4f;
            carried = n;
            if (n == 0) return;
            bool atFire = fire.LastFire != null;
            if (!atFire && Time.time > carriedT) return;
            Say(s, "Q", atFire ? n > 1 ? "lay on the fire, hold for all" : "lay on the fire" : n > 1 ? "set down, hold for all" : "set down");
            if (atFire) s.PromptAt = OnScreen(fire.LastFire.At + Vector3.up * 0.1f);
        }
        int carried;
        float carriedT;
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
            // the building keys come with the help (H): only the cost stands here
            if (m == "" && grid) m = OldHud.Help ? grid.BuildLine : Cost(grid.BuildLine);
            if (m == "" && craft) m = craft.Hint;
            if (m == "" && OldHud.Help && patrol && patrol.Armed && patrol.Gun && !patrol.Gun.enabled) m = "the same number key again: hands empty, the rifle out";
            if (m == "" && OldHud.Help && fire && fire.Hands.Count > 0) m = "in the arms: " + fire.ArmWords() + (fire.Hands.Count > 1 ? "     Q down, hold Q all" : "     Q down");
            s.Message = m;
        }
        string built, cost = "";
        // what stands before the first wide gap
        string Cost(string line)
        {
            if (line == built) return cost;
            built = line;
            int gap = line.IndexOf("     ", System.StringComparison.Ordinal);
            cost = gap < 0 ? line : line.Substring(0, gap);
            return cost;
        }

        // ---- LoopInventory's gates ask for these ----
        public RectTransform HandRt(int i) => view ? view.HandRt(i) : null;
        public RectTransform ListRt => view ? view.ListRt : null;
        public float WearShown(int i) => view ? view.WearShown(i) : -1f;
        public float BarHalfPx => view ? view.BarWidePx * 0.5f * 720f / Screen.height : 0f;
    }
}
