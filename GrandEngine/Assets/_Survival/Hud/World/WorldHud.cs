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
            // PLAY-FIX-1: while one of these is open the screen has the mouse (CursorGate): a click in it never locks the cursor for the camera
            GE.Survival.Core.CursorGate.ScreenHasMouse = () => (w && ((w.bag && w.bag.PackShown) || (w.craft && w.craft.ListShown) || (CraftSlice.I && CraftSlice.I.ListOpen) || (w.grid && w.grid.MenuOpen))) || global::GE.Survival.Hud.World.StartAsk.Holding; // PACK-SAVE-1: the question at the start is one of them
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

        bool barHidden;

        void Pack()
        {
            bool oneWin = GE.Survival.Inventory.OneWindow.On; // PACK-WINDOW-1 step 4: with the switch on the one window opens instead of the old pack; off: as before
            if (view.Open != (bag.PackShown && !oneWin)) view.Show(bag.PackShown && !oneWin);
            if (oneWin) Window(); else if (win) { if (win.Open) win.Show(false); if (win.Queue.Jobs.Count > 0) win.Queue.CancelAll(bag.Inv, make); } // switch off: what was queued goes back
            // MODES-1: no bar in weapon mode. The pack and a list are in the same view: while one is open all of it shows
            LoopModes.HasWeapon = patrol && patrol.HasRifle;
            bool barShown = !LoopModes.WeaponOut || bag.PackShown || bag.ListText != "";
            if (GE.Survival.Inventory.OneWindow.On && LoopModes.Active) hud.State.Mode = LoopModes.WeaponOut ? "FIGHT" : "WORK"; // PACK-WINDOW-1: the mode sign, the window's switch only
            // only what this hid comes back: with the switch off nothing here touches the view
            if (barShown == barHidden)
            {
                barHidden = !barShown;
                view.Visible(barShown);
            }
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
            if (oneWin && win && win.Open) return; // the window reads its own clicks (Window)
            if (m == null || !bag.PackShown && view.List == "") return;
            if (HudBatteries.Over(m.position.ReadValue())) return;
            if (m.leftButton.wasPressedThisFrame) view.Press(m.position.ReadValue(), false);
            else if (m.rightButton.wasPressedThisFrame) view.Press(m.position.ReadValue(), true);
        }

        // PACK-WINDOW-1 step 4: the one window, play.one_window only. E opens it (LoopModes.PackKey; I before PLAY-FIX-1), Esc closes it; the bar stays below
        OneWindowView win; WindowMake make; float feltC = float.NaN;
        int bitesSeen = -1;
        // every bite of a machine so far: the raid's and the patrol's (its own SwarmLife), each counted once
        static int MachineBites()
        {
            var raid = GE.Survival.Swarm.SwarmLife.I; var pat = GE.Survival.CrashWatch.CrashWatchPatrol.I; var life = pat ? pat.Life : null;
            return (raid ? raid.Bites : 0) + (life && life != raid ? life.Bites : 0);
        }
        void Window()
        {
            if (!win)
            {
                win = hud.ShowWindow(bag.Inv);
                win.NameOf = bag.ShownName; win.Moving = bag.HandBack; win.DropOut = bag.DropOut;
                win.AboutOf = id => carry ? $"{carry.KgOf(id):0.##} kg each; {bag.Inv.StackOf(id)} to a place" : "";
                win.WornByFlag = g => { if (bag.Worn != null) return null; /* WORN-BY-HAND-1: what he wears lies in its place as a thing */ var h = win.HoldsToday(g); return h == "clothes" && GE.Survival.Camp.FrozenDead.ClothesOn ? "clothes" : h == "head_lamp" && GE.Survival.Rig.HeadLamp.I && GE.Survival.Rig.HeadLamp.I.Worn ? "head_lamp" : h == "rifle" && patrol && patrol.HasRifle ? "rifle" : null; };
                win.ChargeOf = g => win.Charged(g) && (win.WornByFlag(g) == "head_lamp" || bag.Worn != null && bag.Worn.InPlace(g) == "head_lamp") && GE.Survival.Rig.HeadLamp.I ? GE.Survival.Rig.HeadLamp.I.Share : -1f; // the worn lamp's own cell (ShareOf is a pack thing's: 0 for any device)
                win.Refused += why => Debug.Log("PACK-WINDOW-1: " + why);
                make = new WindowMake(bag, () => Him ? Him.transform : null); win.World = make; win.HeldBack = make.HeldBack; win.ReachNow = () => make.Ask(win.Book);
                win.Queue.Done = j => make.Give(j);
            }
            win.Queue.Tick(make.Ask(win.Book), Time.deltaTime); // the queue runs with the window shut too, and waits out of the station's reach
            var kb = Keyboard.current;
            if (bag.PackShown && kb != null && kb.escapeKey.wasPressedThisFrame) { bag.PackShown = false; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
            if (win.Open != bag.PackShown) win.Show(bag.PackShown);
            int bites = MachineBites(); if (win.Open && bitesSeen >= 0 && bites > bitesSeen) win.Flash(); bitesSeen = bites; // PACK-FLASH-1: a machine bit him, the window stays open and flashes
            if (!win.Open) return;
            win.WearClick = bag.Worn != null ? bag.Worn.CanWear : (System.Func<int, bool>)null; // WORN-BY-HAND-1
            win.Weight = carry ? $"weight {kg:0.0} / {carry.limitKg:0} kg" : ""; // pack and bar; worn gear has no weight today (a note for us, not for him)
            win.WeightLoud = carry && kg > carry.limitKg + 0.001f;
            var snow = one != null ? one.Snow : null; if (snow && !float.IsNaN(snow.ShownFeltC)) feltC = snow.ShownFeltC;
            win.FeelsLike = float.IsNaN(feltC) ? "" : $"feels like {feltC:0} \u00b0C";
            int cells = bag.Inv.CountOf("power_cell");
            win.GearLine = $"warmth from gear: {(GE.Survival.Camp.FrozenDead.ClothesOn ? "warm clothes on" : "none")}    spare cells: {cells}";
            if (bag.Worn != null) win.GearLine = $"warmth from gear: {bag.Worn.Warm(bag.ShownName)}    spare cells: {cells}"; // WORN-BY-HAND-1
            var m = Mouse.current; if (m == null) return;
            win.Tick(new OneWindowView.Pointer { At = m.position.ReadValue(), LeftDown = m.leftButton.wasPressedThisFrame, LeftUp = m.leftButton.wasReleasedThisFrame, RightDown = m.rightButton.wasPressedThisFrame,
                Shift = kb != null && kb.shiftKey.isPressed, Ctrl = kb != null && kb.ctrlKey.isPressed });
        }

        /// <summary>The small flame by the warmth bar is lit</summary>
        public bool WarmthRises => rising;
        bool rising;

        void Life()
        {
            var s = hud.State;
            if (cold)
            {
                s.Life = cold.Health / 100f;
                s.Warmth = cold.Warmth / 100f;
                s.Warming = cold.HeatNow > 0.5f;
                // the small flame: a fire warms him and his warmth goes up by it. On and off a little apart, so it does not flicker near 0
                rising = s.Warming && cold.Warmth < 100f && cold.RateNow > (rising ? 0f : 0.05f);
                s.Rising = rising;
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
                s.WindHereMs = snow.ShownHereMs; // PLAY-FIX-1 (4): the wind where he stands, shown in knots under the ring
                var eye = Eye;
                // told is where it blows to; shown is where it comes from
                if (eye) s.WindFromDeg = Mathf.DeltaAngle(eye.transform.eulerAngles.y, snow.WindDeg + 180f);
                body.HeatC = snow.Now.HeatC;
                // a good torch in the hand lights the sign in any wind; it goes out as the flame sinks near the hand
                if (LoopTorch.I) body.HeatC = Mathf.Max(body.HeatC, top.heatedOnC * LoopTorch.I.WarmShare);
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
            s.Aim = !gun.PanelOpen && !LoopModes.Changing;
            if (LoopModes.WeaponOut) s.Injectors = bag.Inv.CountOf("injector");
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
            var s = hud.State;
            // nothing beside the death line
            if (CrashWatchDeath.Down) return;
            if (!fire || !fire.Ready) return;
            var eye = Eye;
            if (!eye) return;
            // gear.heater_2: a stone he looks at says how hot it is, before the fire it lies in
            string stone = LoopHotStone.I ? LoopHotStone.I.WarmWords(out var stoneAt) : Nothing(out stoneAt);
            if (stone != "")
            {
                s.FireWords = stone;
                // a stone in the fire: where the fire's own words stand, clear of the wood on it
                var g = fire.LastFire;
                bool inFire = g != null && new Vector2(stoneAt.x - g.At.x, stoneAt.z - g.At.z).magnitude < g.Radius;
                s.FireWordsAt = OnScreen(inFire ? g.At + eye.transform.right * g.Radius : stoneAt);
                return;
            }
            if (fire.LastFire == null || fire.LastWords == "")
            {
                LoadWords(s, eye);
                return;
            }
            s.FireWords = fire.LastWords;
            s.FireWordsAt = OnScreen(fire.LastFire.At + eye.transform.right * fire.LastFire.Radius);
        }
        static string Nothing(out Vector3 at)
        {
            at = default;
            return "";
        }
        // HAUL-WEIGHT-1: "5 logs · 35 kg" on the same small plate (a fire's words come first): beside the pile or the sledge he
        // looks at; low in the middle, over the message line, for what he carries
        void LoadWords(HudState s, Camera eye)
        {
            if (!haul || !haul.On || CrashWatchDeath.Down) return;
            s.FireWords = haul.LoadWords(out var at, out bool carried);
            if (s.FireWords == "") return;
            s.FireWordsAt = carried ? new Vector2(eye.pixelWidth * 0.5f - 90f * eye.pixelHeight / 1080f, eye.pixelHeight * 0.17f) : OnScreen(at);
        }
        // null: behind the camera, or there is none
        // PLAY-FIX-6 (5): a long piece's prompt sits at its end nearer the middle of the picture (a little way in from the tip); a short one's (under 0.9 m) at its middle as before
        Vector2? EndNearCross(Vector3 A, Vector3 B)
        {
            var eye = Eye; var mid = OnScreen((A + B) * 0.5f); if (!eye || (B - A).magnitude < 0.9f) return mid;
            var d = (B - A) * 0.1f; var pa = OnScreen(A + d); var pb = OnScreen(B - d); if (!pa.HasValue || !pb.HasValue) return pa ?? pb ?? mid;
            var c = new Vector2(eye.pixelWidth, eye.pixelHeight) * 0.5f; return (pa.Value - c).sqrMagnitude <= (pb.Value - c).sqrMagnitude ? pa : pb;
        }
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
            if (LookHealth.Now(out var harmedAt, out float harmedLeft)) hud.ThingHealth(harmedLeft, OnScreen(harmedAt)); // TREE-HARM: one bar for every harmed thing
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
                Say(s, "F", z.HoldUsed ? "let go, then hold to take the core" : "hold to take the core", z.TakeHold > 0f ? Mathf.Clamp01(z.TakeHold / Mathf.Max(0.1f, z.settings.takeHoldS)) : HudState.None);
                s.PromptAt = OnScreen(z.CorePos);
                return;
            }
            if (grid && grid.BuildWord != "")
            {
                Say(s, grid.AimOk ? "LMB" : null, grid.BuildWord);
                return;
            }
            if (search && search.Aimed != null)
            {
                Say(s, "F", search.SearchWord, search.SearchShare);
                s.PromptAt = OnScreen(search.Aimed.At + Vector3.up * 0.4f);
                return;
            }
            var ammo = patrol && patrol.Armed ? patrol.CaseInReach() : null;
            if (ammo != null)
            {
                Say(s, "F", "take the ammo case");
                s.PromptAt = OnScreen(ammo.At + Vector3.up * 0.2f);
                return;
            }
            if (loop && LoopRig.Bar && loop.TreeLine != "" && !(FPick.On && FPick.What != null) && loop.Thin(loop.Working)) { Say(s, "LMB", "hold: " + LoopRig.TreeWord(loop.Working)); s.PromptAt = OnScreen(loop.Working.At + Vector3.up * 1.3f); return; } // TREE-HARM: the bar in place of the numbers
            // LOOK-AT-1 (look.aim_outline): when the arbiter has a thing for F, the sign is that thing's: key, outline and words name the same
            // thing. So the tree's line gives way (a thick tree behind a stone at a fire read "too strong for bare hands" over the stone's sign).
            if (loop && loop.TreeLine != "" && !(FPick.On && FPick.What != null))
            {
                // the old line ends in its key: here the key has its own place
                int at = loop.TreeLine.IndexOf("   hold left mouse", System.StringComparison.Ordinal);
                Say(s, at < 0 ? null : "LMB", at < 0 ? loop.TreeLine : "hold: " + loop.TreeLine.Substring(0, at));
                if (loop.Working != null) s.PromptAt = OnScreen(loop.Working.At + Vector3.up * 1.3f);
                return;
            }
            if (!fire || !fire.Ready) return;
            // HAUL-WEIGHT-1: what the next press does at the sledge
            if (haul && haul.SledgeWord(out var sledgeKey, out var sledgeWord, out var sledgeAt))
            {
                Say(s, sledgeKey, sledgeWord);
                s.PromptAt = OnScreen(sledgeAt);
                return;
            }
            if (bag.BundleAimed(out var bundle))
            {
                Say(s, "F", "take the bundle");
                if (bundle.Go) s.PromptAt = OnScreen(bundle.Go.position);
                return;
            }
            // WOOD-SPLIT-1: the axe in the hand, a log under the crosshair: what the next strike does, and that the end is where it splits
            var split = LogSplit.I;
            if (split && split.Word != "" && !(FPick.On && FPick.What != null && !(FPick.What is WoodPiece)))
            {
                Say(s, split.Acts ? "LMB" : null, split.Word + (fire.CanTake(fire.Aimed, out _) ? "   (F: carry it)" : ""));
                s.PromptAt = OnScreen(split.WordAt);
                return;
            }
            var a = fire.Aimed;
            // a stone or the like is on the ground: it is what F takes when no wood is aimed at
            var thing = a == null || LoopHotStone.I && LoopHotStone.I.First ? bag.ItemAimed(out _) : null;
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
            if (a == null)
            {
                Carried(s);
                return;
            }
            string what = a.Stone ? a.Name : $"{a.Name}, {WoodFireRig.State(a)}";
            // a cold lump needs no more words
            bool coal = CharcoalLook.Is(a) && !a.AnyHot;
            if (coal) what = a.Name;
            if (!coal && haul && haul.On && HaulStock.Material(a) != null) what += ", " + HaulRules.Kg(ArmfulSettings.KgOf(a));
            bool take = fire.Dragged == null && (bag.OneHand(a, out _) && bag.Inv.HasRoom(LoopInventory.IdOf(a)) || fire.CanTake(a, out _)); // ONE-WORLD-1 (the Lead 12-26): no take prompt while he drags a tree; F only answers "Q lets the tree go" then
            Say(s, take ? "F" : null, take ? "take " + what : what);
            s.PromptAt = EndNearCross(a.A, a.B); // PLAY-FIX-6 (5; the director 12-28): at the end he looks at, not at the middle
        }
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
            if (m == "" && OldHud.Help && !LoopModes.Active && patrol && patrol.Armed && patrol.Gun && !patrol.Gun.enabled) m = "the same number key again: hands empty, the rifle out";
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
