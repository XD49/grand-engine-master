using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The small engineer: an echo the relic prints. WASD to walk; hold E for the nearest hand job:
    // (wrecks nearby repair themselves) feed the engine > collect catalysts > unjam a belt > empty a drill > mine.
    public class Engineer : MonoBehaviour, IFighter
    {
        public static Engineer I;
        // Smelter (spec v02): the engine stays lit, so you step in and out of the rev view. F at the running engine steps in (Q/E rev,
        // hold F ships); tap F or Esc steps out; a ship glides the camera out to the beam and steps you out by itself. Fight, a raid
        // swoop, walking out of reach or the engine going cold also step you out.
        public static bool Seated;
        static void ShipStepOut(EngineCore e) { if (EngineCore.Continuous) Seated = false; }
        // day 14: BotPlayer is editor-only (#if UNITY_EDITOR), so a player build reads "no bot" here
#if UNITY_EDITOR
        static bool BotOn => BotPlayer.I != null;
#else
        static bool BotOn => false;
#endif
        public static Vector3 PodPos => new Vector3(0, 0, -EngineCore.Half - 4.5f); // just off the south edge (any engine size)
        public readonly List<OreType> carry = new List<OreType>();
        CharacterController cc;
        Transform body, backpack;
        float actT, mineProgress, vy, repairT;
        // v8 slice 2: the Diver can be hurt. Down at 0: the carry spills, a drop pod brings you back.
        // Recode part 2: hp, the down timer and respawn live in the host's PlayerState (Players.cs, ticked in Sim.Step);
        // these forward to it, and this class plays the view half (body, flash, drop pod, back at the pod).
        public int id; // the player this engineer is (0 = host)
        PlayerState P => Players.Get(id);
        public float deadT { get => P.deadT; set => P.deadT = value; }
        public float hp { get => P.hp; set => P.hp = value; }
        bool podSent, shownDead; int seenLife;
        public float HurtAgo => P.hurtT;
        Vector3 knock; // Build A item 8: a Knocker's charge shoves you
        float dashT, dashCd; Vector3 dashDir; // #36: Space in Fight mode: a quick sidestep dash
        public float DashCooldown => dashCd;
        public void Knock(Vector3 v) { v.y = 0; knock = v; }
        // Ring 1 R6a, build rule 2: the player is a fighter on our side; every hit on them comes through Sides.Hit
        Side IFighter.Side => Sides.OfPlayer(id);
        Vector3 IFighter.At => transform.position;
        bool IFighter.Down => Dead || Waking; // W1: a raider by the bunk killed every wake (a death loop)
        public bool Waking => Ring1.On && Sim.Time - Players.Get(id).wokeT < Knobs.Get("ring1_wake_safe_s", 6f);
        bool IFighter.Mobile => true;
        void IFighter.TakeHit(float dmg, Vector3 dir, IFighter by) => Hurt(dmg);
        public void Hurt(float d)
        {
            if (Dead || d <= 0) return;
            Players.Hurt(id, d);
            IsoCamera.Kick(0.1f + d * 0.01f); if (!Feel.FeelCore.MuteOld("hurt")) Sfx.Hurt(); // FEEL-1: the feel layer's thud replaces it
            if (Dead) ShowDown(true);
        }
        // the view half of a down (Players.Down / Die did the rest)
        internal void ShowDown(bool flash)
        {
            if (shownDead) return;
            shownDead = true; podSent = false;
            body.gameObject.SetActive(false);
            cc.enabled = false;
            mineProgress = 0;
            Hud.InvOpen = false; Builder.ClearAim(); // PF-3 review: going down closes the pack and drops the cursor item
            int n = P.spilled;
            if (flash) EngineCore.I?.Flash?.Invoke(n > 0 ? $"YOU WENT DOWN   {n} items spilled where you fell" : "YOU WENT DOWN", new Color(1f, 0.3f, 0.25f));
        }
        public void DropAll() { while (carry.Count > 0) RemoveTop(); }
        bool holding;
        bool qRev, eLatch; // Engine Draft 1 left hand: Q gas, E shift (E does not also interact while it shifts)
        public bool HoldingIgnite => holding;
        public float ShipHold { get; private set; }
        public bool Dead => deadT > 0;
        int lastSwing;
        public string Hint { get; private set; } = "";
        public bool HintPick { get; private set; } // job 2e: the prompt band draws the pick-up icon before the count
        public float MineProgress => mineProgress;
        public int MineFrame = -9, FixFrame = -9; // CHAR-2: the frame the hand last mined / held E on a repair or relight (Ring1Master plays them)
        Ring1Master master; bool masterTried;
        public Chest NearChest; // v7.1: the HUD shows its panel
        public bool Full => !Pack.FreeSlotOf(this); // C4 P2: the pack is full (knob pack_cap, default 40 slots; 0 = no cap)
        public int CountOf(OreType t) { int n = 0; foreach (var c in carry) if (c == t) n++; return n; }

        public static Engineer Make(Vector3 pos)
        {
            var root = new GameObject("Engineer");
            root.layer = Layers.Player;
            root.transform.position = pos;
            var e = root.AddComponent<Engineer>();
            I = e; Seated = false;
            EngineCore.LeverShipped -= ShipStepOut; EngineCore.LeverShipped += ShipStepOut;
            e.cc = root.AddComponent<CharacterController>();
            e.cc.height = 1.8f;
            e.cc.radius = 0.35f;
            e.cc.center = new Vector3(0, 0.9f, 0);
            e.cc.stepOffset = 0.35f;
            e.body = new GameObject("Body").transform;
            e.body.SetParent(root.transform, false);
            Prim.Shape(PrimitiveType.Capsule, "Torso", e.body, new Vector3(0.7f, 0.8f, 0.7f), new Vector3(0, 0.8f, 0), new Color(0.95f, 0.7f, 0.15f));
            Prim.Shape(PrimitiveType.Sphere, "Helmet", e.body, Vector3.one * 0.5f, new Vector3(0, 1.62f, 0), new Color(0.92f, 0.92f, 0.9f));
            Prim.Shape(PrimitiveType.Cube, "Visor", e.body, new Vector3(0.36f, 0.14f, 0.12f), new Vector3(0, 1.62f, 0.22f), new Color(0.25f, 0.8f, 0.85f));
            e.backpack = Prim.Shape(PrimitiveType.Cube, "Pack", e.body, new Vector3(0.5f, 0.5f, 0.25f), new Vector3(0, 1.0f, -0.38f), new Color(0.3f, 0.32f, 0.35f)).transform;
            return e;
        }

        // Rebirth pod: where the relic prints a new engineer.
        public static void MakePod()
        {
            var pod = new GameObject("RebirthPod").transform;
            pod.position = PodPos + new Vector3(0, 0, -1.6f);
            Prim.Box("PodBase", pod, new Vector3(2.2f, 0.3f, 2.2f), Vector3.zero, new Color(0.3f, 0.3f, 0.34f), false);
            var ring = Prim.Shape(PrimitiveType.Cylinder, "PodRing", pod, new Vector3(1.6f, 0.05f, 1.6f), new Vector3(0, 0.36f, 0), Color.white);
            var m = Prim.Emissive(new Color(0.2f, 0.6f, 0.65f));
            m.SetColor("_EmissionColor", new Color(0.25f, 0.82f, 0.85f) * 1.5f);
            ring.GetComponent<Renderer>().sharedMaterial = m;
        }

        public static Vector3 WakePos => Ring1.On ? Ring1.WakePos : PodPos;
        public void Die()
        {
            if (Dead) return;
            Players.Die(id); // what you carried burns with you
            ShowDown(false);
        }

        void Respawn()
        {
            transform.position = P.wakeAt ?? WakePos; // Ring 1 R2: wake at the bunk; START-1b: or where the sim's wake chose (a lit fire)
            cc.enabled = true;
            shownDead = false; podSent = false;
            body.gameObject.SetActive(true);
            IsoCamera.Kick(0.2f);
        }

        void Update()
        {
            if (id == 0) { HandMine.Struck -= OnStruck; HandMine.Struck += OnStruck; } // FEEL-1b: an event now; taken off in OnDestroy. // C1-5b: the host's view plays the sim's strikes (set, not added)
            if (!masterTried && Ring1.On) { masterTried = true; if (Ring1Master.Wanted) master = Ring1Master.Attach(this, body); } // CHAR-2: the masked body
            var p = P; // recode part 2: the host ticks the down timer, respawn and regen (Players.Tick); this follows it
            if (p.life != seenLife || (shownDead && !p.Dead)) { seenLife = p.life; if (shownDead) Respawn(); } // smoke: also when the player was reset while down (Players.Reset puts life back to 0)
            if (p.Dead)
            {
                ShowDown(true);
                Hint = Ring1.On ? "" : $"Drop pod on its way... {Mathf.CeilToInt(p.deadT)}"; // job 2c: ring 1 shows nothing while down
                if (!podSent && p.deadT <= 0.6f) { podSent = true; if (!Ring1.Plain) DropPod.Make(WakePos, 0.6f); } // BASE-0: no drop pod on a plain start
                Frame(null, Vector2Int.one, false); // PF-1 review: no frame while down
                ClearAimTick();
                return;
            }
            if ((Shift.I && Shift.I.Modal) || Hud.Typing) { Frame(null, Vector2Int.one, false); ClearAimTick(); return; }
            dashCd -= Time.deltaTime; dashT -= Time.deltaTime;
            RevLockTick();
            if (Fight.On && !RevLock && !Raider.KnockedDown(id) && In.Down(K.Overdrive) && dashCd <= 0f && !Sledge.Pulling(id) && !(EngineCore.I && EngineCore.I.State == EngineState.Report)) Dash();
            Move();
            Act();
            EngineKeys();
        }

        void EngineKeys()
        {
            var eng = EngineCore.I;
            if (!eng) return;
            bool near = eng.InReach(transform.position);
            if (Layout.IgniteOnDeck && eng.State == EngineState.Idle) near = Layout.AtLever(transform.position); // P2: F ignites only at the lever on the deck
            // Playtest 1 item 5: Space no longer revs (Q/E do); a stray press during a burn does nothing. It only closes the report.
            if (In.Down(K.Overdrive) && eng.State == EngineState.Report) Cmds.CloseReport();
            if (EngineCore.Continuous)
            {
                if (Seated && ((!eng.Running && !Cmds.IsPending(CmdKind.Ignite)) || Fight.On || !near || In.Down(K.Esc))) { Seated = false; revLockBurn = false; } // Esc always steps out
                if (!Seated && qRev) { if (eng.Revving) eng.CancelRev(); qRev = false; }
                if (Seated && eng.MeltCool > 0f && In.Down(K.Gas)) eng.Flash?.Invoke($"IT'S COOLING AFTER THE MELT   no revs for {eng.MeltCool:0}s", new Color(1f, 0.5f, 0.3f));
            }
            // Engine Draft 1 left hand: hold Q for gas, press E to shift; let go of Q without E and the revs just fall back
            if (!Fight.On && eng.Running && (!EngineCore.Continuous || (Seated && !eng.RevBlocked)))
            {
                // the gas is held, not tapped: still held after a shift, the next rev starts at once (lab: EN.gas stays on)
                if (In.Held(K.Gas) && !eng.Revving) { eng.BeginRev(!In.Down(K.Gas)); qRev = eng.Revving; }
                if (qRev && eng.Revving && In.Down(K.ShiftUp)) { eng.ReleaseRev(); qRev = false; eLatch = true; }
                else if (qRev && eng.Revving && !In.Held(K.Gas)) { eng.CancelRev(); qRev = false; }
            }
            if (qRev && !eng.Revving) qRev = false; // over-revved (auto shift) or the burn ended
            // F: hold at the engine to ignite; hold during a burn to ship.
            if (In.Down(K.Ignite))
            {
                if (EngineCore.Continuous && eng.Running) { if (Seated) { holding = true; ShipHold = 0; } else if (near && !Fight.On) Seated = true; } // smelter: F steps in; seated, hold F ships
                else if (eng.State == EngineState.Report) Cmds.CloseReport();
                else if ((eng.State == EngineState.Idle && near && eng.CanIgnite) || eng.Running) { holding = true; ShipHold = 0; }
                else if (eng.State == EngineState.Idle && near && eng.IgniteBlock != "") eng.Flash?.Invoke(eng.IgniteBlock, new Color(1f, 0.6f, 0.3f)); // bug 6: say why
            }
            if (holding)
            {
                bool idle = eng.State == EngineState.Idle;
                if (EngineCore.Continuous && !idle && (!Seated || Fight.On)) { holding = false; ShipHold = 0; }
                else if (!In.Held(K.Ignite) || eng.State == EngineState.Report || (idle && !near)) { if (EngineCore.Continuous && !idle && ShipHold < 1f) Seated = false; holding = false; ShipHold = 0; } // smelter: a short tap steps out
                else
                {
                    ShipHold += Time.deltaTime / Tune.ShipHold;
                    if (ShipHold >= 1f)
                    {
                        if (idle) { bool lit = eng.CanIgnite; Cmds.Ignite(); holding = false; ShipHold = 0; if (Fight.On && lit) Fight.ToEngine(); if (lit && !Fight.On) { if (EngineCore.Continuous) Seated = true; else revLockBurn = true; } } // +3: a command; it lights on the next sim step // item 6: igniting from third person drops into the burn view, where Q/E rev and shift
                        else if (eng.State == EngineState.Burning) { Cmds.ShipBurn(); holding = false; ShipHold = 0; }
                        else ShipHold = 1f; // still spooling: ships the moment the push settles
                    }
                }
            }
            if (In.Down(K.Vent) && eng.Running && IsoCamera.Mode != ViewMode.Build) Cmds.Vent(); // PF-4: V is the heat view in the build view
            if (Tune.Combos && !Fight.On && In.RightDown && eng.Running) // Draft 1: Q is the gas now, so the combo arm fires on right-click (key to be chosen later)
            {
                var arm = ComboArm.NextReady();
                if (arm != null) Cmds.FireArm(arm.id);
                else eng.Flash?.Invoke(ComboArm.All.Count == 0 ? "NO COMBO ARM: CRAFT ONE (TAB), PLACE IT AGAINST THE ENGINE" : "NO ARM IS LOADED YET", new Color(0.7f, 0.7f, 0.7f));
            }
            if (In.Down(K.Catalyst) && eng.InReach(transform.position) && GameState.Catalysts > 0 && eng.CanSocket) Cmds.Socket(); // +3: the sim checks reach and stock again
        }

        const float DashTime = 0.15f;
        void Dash()
        {
            var m = In.Move();
            float yaw = Fight.Blend > 0.5f ? Fight.Yaw : IsoCamera.I ? IsoCamera.I.Yaw : 45f;
            var d = Quaternion.Euler(0, yaw, 0) * new Vector3(m.x, 0, m.y);
            if (d.sqrMagnitude < 0.01f) d = Quaternion.Euler(0, yaw, 0) * Vector3.right; // no direction held: sidestep right
            dashDir = d.normalized; dashT = DashTime; dashCd = Fight.DashCd;
            Sfx.Chip();
            Telemetry.Log("dash");
        }

        // Playtest 2026-12-02 bug 3: no walking for the whole rev. From the F ignite (by the player, not in Fight) until the burn
        // has shipped or died, the report is closed and the F camera is back, the Driver stays put (a move key used to walk off
        // and throw the camera back to iso mid-burn). The bot is exempt: its own script drives it.
        static bool revLockBurn;
        public static bool RevLock
        {
            get
            {
                var e = EngineCore.I;
                if (!e || Fight.On || BotOn) return false;
                bool cam = IsoCamera.I && IsoCamera.I.Relic != IsoCamera.RelicPhase.Off && (!EngineCore.Continuous || Seated || IsoCamera.I.Relic == IsoCamera.RelicPhase.Ship); // smelter: stepping out frees you (the ship glide plays out first)
                return cam || (revLockBurn && (e.Running || e.State == EngineState.Report));
            }
        }
        static void RevLockTick()
        {
            var e = EngineCore.I;
            if (!e || (e.State == EngineState.Idle && !Cmds.IsPending(CmdKind.Ignite) && !(IsoCamera.I && IsoCamera.I.Relic != IsoCamera.RelicPhase.Off))) revLockBurn = false;
        }

        void Move()
        {
            var m = RevLock || Raider.KnockedDown(id) ? Vector2.zero : In.Move(); // Coder 2 Knocker v2 (spec 3.4): no walking while knocked down
            float yaw = Fight.Blend > 0.5f ? Fight.Yaw : IsoCamera.I ? IsoCamera.I.Yaw : 45f;
            var fwd = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            var right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            var dir = fwd * m.y + right * m.x;
            const float slow = 1f; // v7.1: a heavy stack no longer slows you
            vy = cc.isGrounded ? -1f : vy - 20f * Time.deltaTime;
            float run = Sledge.Pulling(id) ? Sledge.SpeedMult : Fight.MoveMult; // R4: pulling the sledge = half speed, no running; else sprint, and x fight_ads_move_mult while aiming (Coder 2, gun spec v01)
            var dash = dashT > 0f ? dashDir * (Fight.DashM / DashTime) : Vector3.zero;
            float spd = Tune.MoveSpeed * run;
            if (Ring1.On && !Sledge.Pulling(id)) // R6a (sheet section 8): run 6 > enemy 5 > walking while shooting 3 m/s
            {
                bool aimWalk = Fight.Aiming || (Fight.On && In.LeftHeld);
                if (Ring1Pace.On) // PLAY-2 item 4: slow walk, Shift runs on stamina (it still drains / comes back while aiming)
                {
                    float paced = Ring1Pace.Step(!aimWalk && In.Held(K.Run) && m.sqrMagnitude > 0.01f, !Heat.WarmAt(transform.position), Time.deltaTime);
                    spd = aimWalk ? Mathf.Min(Knobs.Get("ring1_shoot_walk_speed", 3f), Ring1Pace.Walk) : paced;
                }
                else spd = aimWalk ? Knobs.Get("ring1_shoot_walk_speed", 3f) : In.Held(K.Run) ? Knobs.Get("ring1_run_speed", 6f) : Knobs.Get("ring1_walk_speed", 4.5f);
            }
            if (Ground.On) spd *= Ground.Speed(transform.position, dir); // TERR-1: uphill is slower on ground with hills (ring1_ground_on); after the pace, so it scales walk and run alike
            cc.Move((dir * spd * Mathf.Max(0.6f, slow) + Vector3.up * vy + knock + dash) * Time.deltaTime);
            knock = Vector3.MoveTowards(knock, Vector3.zero, 30f * Time.deltaTime);
            if (Fight.On && (Fight.Aiming || In.LeftHeld))
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.Euler(0, Fight.Yaw, 0), 1f - Mathf.Exp(-20f * Time.deltaTime));
            else if (Fight.On && Knobs.GetI("cam_body_follow_aim", 1) == 1) // FUN-1b (Lead): gun out, the body turns to where the camera aims (95% in cam_body_follow_s)
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.Euler(0, Fight.Yaw, 0), 1f - Mathf.Exp(-3f * Time.deltaTime / Mathf.Max(0.01f, Knobs.Get("cam_body_follow_s", 0.15f))));
            else if (dir.sqrMagnitude > 0.01f)
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-14f * Time.deltaTime));
            body.localPosition = new Vector3(0, dir.sqrMagnitude > 0.01f ? Mathf.Abs(Mathf.Sin(Time.time * 11f)) * 0.06f : 0, 0);
        }

        // C1-3 review (stress 20x: 4.7 ms a frame): the buildings on the tiles round p, in Grid order, in place of a scan of the
        // whole map. `reach` is the farthest a building's centre may be; any building that close has a tile in the box.
        static readonly List<Building> near = new List<Building>();
        static readonly HashSet<Building> nearSet = new HashSet<Building>();
        static readonly System.Comparison<Building> bySeq = (a, b) => a.seq.CompareTo(b.seq);
        public static List<Building> Near(Vector3 p, float reach)
        {
            near.Clear(); nearSet.Clear();
            var c = Grid.ToTile(p); int R = Mathf.CeilToInt(reach) + 2;
            for (int dx = -R; dx <= R; dx++)
                for (int dy = -R; dy <= R; dy++)
                {
                    var b = Grid.At(new Vector2Int(c.x + dx, c.y + dy));
                    if (b != null && nearSet.Add(b)) near.Add(b);
                }
            near.Sort(bySeq); // as Grid.all: the same pick on a tie
            return near;
        }

        static Building NearestWreck(Vector3 p, float range)
        {
            Building best = null; float bd = float.MaxValue;
            foreach (var b in Near(p, range))
            {
                if (!b.wrecked) continue;
                var v = b.Centre - p; v.y = 0;
                float r = range + (b.size.x - 1) * 0.5f;
                if (v.sqrMagnitude < bd && v.sqrMagnitude < r * r) { bd = v.sqrMagnitude; best = b; }
            }
            return best;
        }

        static T NearestOf<T>(Vector3 p, float range, System.Predicate<T> ok) where T : Building
        {
            T best = null; float bd = range * range;
            foreach (var b in Near(p, range))
            {
                if (b.wrecked || !(b is T t) || !ok(t)) continue;
                var v = b.Centre - p; v.y = 0;
                if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = t; }
            }
            return best;
        }

        // P2: off the deck the hint sends you up to the lever
        string HF => !Layout.IgniteOnDeck || Layout.AtLever(transform.position) ? "Hold F" : "Up the stair at the lever, hold F";
        void Act()
        {
            var p = transform.position;
            var eng = EngineCore.I;
            bool atEngine = eng && eng.InReach(p);
            // v8 slice 2: at a sealed side with a breach charge, hold E to start the breach raid
            int sideHere = Fight.SideOfPos(p);
            bool sealHere = atEngine && !EngineCore.SideOpen(sideHere) && Fight.CanBreach;
            // Repair aura: wrecks you walk past fix themselves (no key), as long as you can pay.
            var wreck = NearestWreck(p, Tune.RepairAura);
            repairT += Time.deltaTime;
            if (wreck != null && repairT >= Tune.RepairTick)
            {
                repairT = 0; Cmds.Repair(wreck.id); IsoCamera.Kick(0.03f); // day 10: a command
                wreck = NearestWreck(p, Tune.RepairAura);
            }
            else if (wreck == null && repairT >= Tune.RepairTick) // raid addendum B: scratches mend free as you walk past
            {
                foreach (var b in Near(p, Tune.RepairAura))
                {
                    if (b.wrecked || b.hp < 0 || b is EngineDock) continue;
                    var v = b.Centre - p; v.y = 0; float r = Tune.RepairAura + (b.size.x - 1) * 0.5f;
                    if (v.sqrMagnitude < r * r) { Cmds.Repair(b.id); repairT = 0; break; }
                }
            }
            int areaN = Cmds.AreaItems(p, Cmds.PickRadius); // PF-4 item 5: E picks up every loose and belt item in reach (spills, belts)
            var forge = NearestOf<Forge>(p, 1.8f, f => f.Catalysts > 0);
            // M1 v2 C1-2: on the patches, the ore tile you stand on, else the one you face (none under a building)
            Vector2Int? oreTile = null; OreType oreType = default;
            AimTick();
            if (IsoCamera.Third) // PF-2: third person mines the ore tile under the crosshair (Minecraft), within reach_m (PF-3)
            {
                if (AimTile.HasValue && AimB == null && OrePatches.HasOre(AimTile.Value) && Grid.At(AimTile.Value) == null) { oreTile = AimTile; oreType = OrePatches.At(AimTile.Value, out _).type; }
            }
            else
            {
                var st = Grid.ToTile(p); var ft = Grid.ToTile(p + transform.forward * 0.9f);
                var pt = OrePatches.HasOre(st) && Grid.At(st) == null ? st : OrePatches.HasOre(ft) && Grid.At(ft) == null ? ft : (Vector2Int?)null;
                // PF-3: in the build view the ore tile under the mouse (in reach) wins while right mouse is held, or when you stand on none
                var mo = Builder.MouseOre; if (mo.HasValue && !Builder.MouseOreFar && (In.RightHeld || !pt.HasValue)) pt = mo;
                if (pt.HasValue) { oreTile = pt; oreType = OrePatches.At(pt.Value, out _).type; }
            }
            // PF-2: the building under the crosshair: E opens it, right mouse held picks it up (gun out: right mouse stays aim)
            var aimB = IsoCamera.Third && AimB != null && !(AimB is EngineDock) && !AimB.wrecked ? AimB : null;
            var openB = aimB != null && Hud.Openable(aimB) ? aimB : null;
            var unlit = Ring1Save.AtBed(p) ? null : Ring1Hold.Unlit(p); var ruinAt = unlit == null ? Ring1Hold.NearRuin(p, transform.forward) : null; // R14: hold E to relight or repair
            bool fix = unlit != null ? Ring1Hold.HasCoal(unlit, this) : ruinAt != null && CountOf(OreType.Scrap) >= Ring1Hold.ScrapCostFor(ruinAt);
            if (fix) openB = null; // E is the hold, not the window
            bool sleep = !fix && unlit == null && ruinAt == null && Ring1Save.AtBed(p); // SAVE-1: hold E at the bunk to sleep (the one save)
            if (sleep) openB = null;
            int gSpot = !fix && !sleep ? Gather.Near(p) : -1; bool eat = !fix && !sleep && gSpot < 0 && Gather.CanEat(this); // GATHER-1: a pick-up in reach, or a ration by a lit fire
            if (gSpot >= 0 || eat) openB = null;
            var take = fix || sleep || gSpot >= 0 || eat || sealHere || Hud.WindowOpen ? Ring1Take.What.None : Ring1Take.Offer(this); // TUNE-1: E starts a transfer (ring1_auto_take 0)
            if (take != Ring1Take.What.None) openB = null;
            var sledW = SledWin.On && !fix && !sleep && gSpot < 0 && !eat && !sealHere && !Hud.WindowOpen && take == Ring1Take.What.None && openB == null ? SledWin.Faced(this) : null; // SLED-1: E (or a click) opens the sledge window
            bool freeHands = !Fight.On && !Hud.WindowOpen && FreeLook; // PF-2 review: not in the engine's relic / rev view, not seated
            GunOpenB = Fight.On && openB != null && !Hud.WindowOpen && FreeLook && Fight.ClickOpens(this) ? openB : null; // PLAY3-2: gun out, a click on a building in reach opens it
            bool openHands = freeHands || GunOpenB != null;
            if (Hud.ClosedByE >= Time.frameCount - 1) eLatch = true; // PF-7 item 3: the E that closed a window is not a held E (no chest store)
            // PF-1: the frame on the tile E would mine; PF-3: or on the building you point at (whole), red and "Too far" out of reach
            if (IsoCamera.Third)
            {
                if (aimB != null && (freeHands || GunOpenB != null)) FrameB(aimB, false); // PLAY3-2: gun out, the building a click opens
                else if (FarB != null && freeHands) FrameB(FarB, true);
                else if (oreTile.HasValue && Pack.Room(oreType) > 0) Frame(oreTile, Vector2Int.one, false);
                else if (FarTile.HasValue && freeHands && OrePatches.HasOre(FarTile.Value) && Grid.At(FarTile.Value) == null) Frame(FarTile, Vector2Int.one, true);
                else Frame(null, Vector2Int.one, false);
            }
            else
            {
                var hb = Builder.HoverB; var mo = Builder.MouseOre;
                if (hb != null && !Hud.WindowOpen && !(Builder.I && Builder.I.InHandB)) FrameB(hb, Builder.HoverFar);
                else if (mo.HasValue && !Hud.WindowOpen) Frame(mo, Vector2Int.one, Builder.MouseOreFar || Pack.Room(OrePatches.At(mo.Value, out _).type) <= 0);
                else Frame(null, Vector2Int.one, false);
            }
            var chest = NearestOf<Chest>(p, 1.4f, c => !(c is Campfire)); // START-1b: a campfire is a fire, not a chest (fed by E through Ring1Take)
            var turret = chest == null ? NearestOf<Turret>(p, 2.2f, t => true) : null; // turret placing: hold E loads clips
            if (fix || gSpot >= 0 || eat) { chest = null; turret = null; } // R14: the hold wins over storing in a chest (a stove is one)
            NearChest = chest;
            // plan 5: with the P2 shelf you take bars at the shelf (front or sides), from the nearest zone with bars, lit or not
            int shelfZone = -1; bool shelfOn = Layout.TraysOn && Layout.HasShelf;
            var zs = eng && eng.output.Count > 0 && shelfOn ? eng.ShelfZones() : null;
            bool takeOut = eng && eng.output.Count > 0 && !Full && (shelfOn
                ? Layout.NearShelf(p, z => z < 0 || System.Array.IndexOf(zs, z) >= 0, out shelfZone)
                : atEngine && (!Layout.MouthsOn || Layout.NearMouth(p, Layout.HandReach, false)));
            // PF-4 review: the area pick-up only when no other E target is in reach and no window is open
            bool areaPick = areaN > 0 && chest == null && turret == null && !takeOut && forge == null && !Hud.WindowOpen;
            int areaFits = areaPick ? Cmds.AreaFits(p, Cmds.PickRadius, this) : 0;
            HintPick = false;
            bool sledE = sledW != null && chest == null && turret == null && !takeOut && forge == null && !areaPick && aimB == null; // SLED-1: nothing else wants this E
            if (sealHere) Hint = Fight.CanBreach ? $"Hold E: Pry open the {Fight.SideName(sideHere)} seal" : $"The seal can be pried again in {Fight.BreachCool:0}s"; // #41 (the going-down warning is a one-time hint)
            else if (wreck != null) Hint = "Repairing... walk past wrecks to fix them";
            else if (unlit != null || ruinAt != null) Hint = Ring1Hold.Hint(this, unlit, ruinAt); // R14
            else if (sleep) Hint = Ring1Save.Hint(); // SAVE-1
            else if (gSpot >= 0) Hint = Gather.Hint(gSpot, this); // GATHER-1
            else if (eat) Hint = "Hold E: eat a ration";
            else if (take != Ring1Take.What.None) Hint = Ring1Take.Hint(take, this); // TUNE-1
            else if (sledE) Hint = HudLean.On ? $"E: Sledge {SledWin.CountText(sledW)}" : $"E: Open sledge ({SledWin.CountText(sledW)})"; // SLED-1
            else if (Hopper.NearWithOre(this)) Hint = "Empty sack";
            else if (ClipHint()) Hint = "J: make a clip"; // FUN-1d: under one spare clip with the bars for one in the pockets // PLAY-0b: the one thing you do at the hopper (standing here empties it)
            else if (aimB != null && freeHands && !(Builder.I && Builder.I.InHandB)) Hint = AimHint(aimB, openB != null); // PF-2; PF-3 item 9: not while a building is in hand (its ghost talks)
            else if (IsoCamera.Third && freeHands && (FarB != null || (FarTile.HasValue && OrePatches.HasOre(FarTile.Value)))) Hint = Tune.TooFar; // PF-3
            else if (!IsoCamera.Third && freeHands && !(Builder.I && Builder.I.InHandB) && ((Builder.HoverB != null && Builder.HoverFar) || (Builder.HoverB == null && Builder.MouseOre.HasValue && Builder.MouseOreFar))) Hint = Tune.TooFar; // PF-3: the build view's mouse, the same line
            else if (chest != null) Hint = carry.Count > 0 ? $"Hold E: store what this chest accepts ({chest.items.Count} inside).   Click the chest to open it" : $"Chest: {chest.items.Count} inside. Click the chest to open it";
            else if (turret != null) Hint = turret.Full ? $"Gun turret: full ({turret.rounds}/{Turret.RoundsMax} rounds)" : Turret.TakeHeldClips == null ? $"Gun turret: {turret.rounds}/{Turret.RoundsMax} rounds" : $"Hold E: load clips ({turret.rounds}/{Turret.RoundsMax} rounds)";
            else if (takeOut) Hint = shelfZone >= 0 ? $"Hold E: take {(shelfZone == 0 ? "iron " : shelfZone == 2 ? "copper " : "")}bars ({eng.ShelfCount(shelfZone)} here, {eng.output.Count} on the shelf)" : $"Hold E: take the forged bars ({eng.output.Count} waiting)";
            else if (EngineCore.Continuous && atEngine && eng.Running) Hint = Seated ? "Q + E: charge   Hold F: ship   F / Esc: step out" : "F: step in to rev";
            else if (atEngine && eng.Running) Hint = ""; // plan 4: no card hand
            else if (atEngine && eng.CanSocket && GameState.Catalysts > 0) Hint = $"C: socket a charge ({GameState.Catalysts} carried, {eng.Sockets}/{Tech.SocketCap} in)" + (eng.CanIgnite ? "   Hold F: ignite" : eng.LoadNeed);
            else if (atEngine && eng.CanIgnite) Hint = eng.Smelting ? HF + ": ignite again (the next batch queues, the engine stays hot)" : eng.Warm ? HF + $": ignite within {eng.CoolIn:0}s to keep the engine hot" : HF + ": ignite the engine";
            else if (atEngine && eng.State == EngineState.Idle && eng.QueueFull && eng.Count > 0) Hint = $"Smelting queue full ({eng.queue.Count}/{GameState.QueueCap + EngineTree.QueueBonus}): ignite when a batch finishes ({eng.queue[0].Left:0}s)";
            else if (forge != null) Hint = $"Hold E: collect charges ({forge.Catalysts})";
            else if (areaPick) { HintPick = areaFits > 0; Hint = areaFits > 0 ? $"Hold E: pick up {areaN}" : Pack.FullSlots; } // job 2e: icon + count only // PF-4 item 5 (review: below every other E use)
            else if (oreTile.HasValue && Start1.MineWhy(this) is string noPick) Hint = noPick; // START-1: bare hands cannot break ore
            else if (oreTile.HasValue) Hint = Pack.Room(oreType) <= 0 ? (Inv1.On ? Inv1.Full : Sack.On ? $"Sack full ({Sack.Cap})" : $"Pack full ({Pack.Cap} slots)") : $"Hold right mouse: mine {Ore.Name(oreType).ToLower()} ({OrePatches.Amount(oreTile.Value)} left)"; // M1 v2 C1-2
            else if (Full) Hint = Pack.FullSlots;
            else if (FieldBurner.HintFor(this) is string burnerHint) Hint = burnerHint; // R5
            else if (Sledge.HintFor(this) is string sledgeHint) Hint = sledgeHint; // R4
            else if (SetDown.Prompt(this) is string setHint) Hint = setHint; // SET-1: "3: Stove"
            else Hint = "";

            bool holdingB = Builder.I && Builder.I.InHandB; // PF-3 item 9: a building in hand: left mouse places, R turns the ghost (the Builder)
            if (aimB != null && freeHands && !holdingB && In.Down(K.Rotate) && aimB.CanRotate) Cmds.Send(new Cmd { kind = CmdKind.Rotate, tile = aimB.origin, dir = -1 }); // PF-3: R turns it in place
            if (aimB != null && freeHands && In.RightHeld && Builder.I && !(aimB is Hopper && Hopper.NearWithOre(this, 1e3f))) { Builder.I.HoldRemove(aimB.origin); mineProgress = 0; return; } // PF-2
            if (openB != null && openHands && In.Down(K.Interact) && Hud.ClosedByE != Time.frameCount) { Hud.OpenWindow(openB); eLatch = true; mineProgress = 0; actT = 0; return; } // PF-2
            if (openB != null && openHands && !holdingB && In.LeftDown) { Hud.OpenWindow(openB); mineProgress = 0; actT = 0; return; } // PF-3 item 9: left mouse with nothing to place opens
            if (take != Ring1Take.What.None && In.Down(K.Interact) && Hud.ClosedByE != Time.frameCount) { Ring1Take.Ask(this, take); eLatch = true; mineProgress = 0; actT = 0; return; } // TUNE-1: one press
            if (sledE && In.Down(K.Interact) && Hud.ClosedByE != Time.frameCount) { Hud.OpenSled(sledW); eLatch = true; mineProgress = 0; actT = 0; return; } // SLED-1
            if (sledW != null && sledW.hookedBy < 0 && aimB == null && freeHands && !holdingB && In.LeftDown) { Hud.OpenSled(sledW); mineProgress = 0; actT = 0; return; } // SLED-1: a click on the sledge you face
            bool rightMine = freeHands && In.RightHeld && oreTile.HasValue && (IsoCamera.Third || Builder.MouseOre == oreTile); // PF-2: right mouse held mines too; PF-3: in the build view, the ore tile under the mouse
            if (rightMine && !In.Held(K.Interact)) { if (Pack.Room(oreType) > 0) MineTick(oreTile.Value, In.RightDown && HandMine.Rhythm); return; }
            if (eLatch) { if (!In.Held(K.Interact)) eLatch = false; mineProgress = 0; actT = 0; return; }
            if (!In.Held(K.Interact)) { mineProgress = 0; actT = 0; return; }
            actT += Time.deltaTime;

            if (sealHere && Fight.CanBreach)
            {
                mineProgress = actT / Fight.BreachHold;
                if (actT >= Fight.BreachHold) { actT = 0; mineProgress = 0; Cmds.Send(new Cmd { kind = CmdKind.Breach, a = sideHere }); }
                return;
            }
            if (fix) // R14: the ring fills while E is held; full = one command (the sim checks again)
            {
                float need = unlit != null ? Ring1Hold.RelightS : Ring1Hold.RepairS; FixFrame = Time.frameCount;
                mineProgress = Mathf.Min(1f, actT / need);
                if (actT >= need) { actT = 0; mineProgress = 0; Cmds.Send(unlit != null ? new Cmd { kind = CmdKind.Relight, id = unlit.id } : new Cmd { kind = CmdKind.Rebuild, tile = ruinAt.origin, b = 1 }); }
                return;
            }
            if (sleep && Ring1Save.CanSleep) // SAVE-1: the ring fills, then one command
            {
                mineProgress = Mathf.Min(1f, actT / Ring1Save.SleepS); FixFrame = Time.frameCount;
                if (actT >= Ring1Save.SleepS) { actT = 0; mineProgress = 0; Cmds.Send(new Cmd { kind = CmdKind.Sleep }); if (Ring1Save.FxOn) eLatch = true; } // PLAY-2: let E go before the next sleep
                return;
            }
            if (sleep && Ring1Save.FxOn) { if (In.Down(K.Interact)) Builder.Refuse(Ring1Save.Hint()); return; } // PLAY-2: a raider out there: the loud refusal
            if ((gSpot >= 0 && Gather.Fits(Gather.Spots[gSpot], this)) || eat) // GATHER-1: the ring fills, then one command
            {
                float need = eat ? Gather.EatS : Gather.HoldS(Gather.Spots[gSpot].kind); FixFrame = Time.frameCount;
                mineProgress = Mathf.Min(1f, actT / need);
                if (actT >= need) { actT = 0; mineProgress = 0; Cmds.Send(eat ? new Cmd { kind = CmdKind.Eat } : new Cmd { kind = CmdKind.Gather, id = gSpot }); if (eat) eLatch = true; }
                return;
            }
            if (chest != null)
            {
                if (actT >= Tune.PickupInterval * 0.5f) { actT = 0; if (!Cmds.IsPending(CmdKind.Put)) Cmds.Put(chest.id, null, 4); } // day 10: up to 4 of what it accepts
                return;
            }
            if (turret != null && !turret.Full && Turret.TakeHeldClips != null)
            {
                if (actT >= Tune.PickupInterval * 0.5f) { actT = 0; if (!Cmds.IsPending(CmdKind.FeedTurret)) Cmds.Send(new Cmd { kind = CmdKind.FeedTurret, id = turret.id, b = 1 }); } // one clip per beat
                return;
            }
            if (takeOut)
            {
                if (actT >= Tune.PickupInterval * 0.5f) { actT = 0; if (!Cmds.IsPending(CmdKind.Take)) Cmds.TakeOut(eng.id, null, 1, Via.Hand, shelfZone); } // bars_taken fires when it applies
                return;
            }
            if (forge != null)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Cmds.Collect(forge.id); }
                return;
            }
            if (areaPick) // PF-4 item 5: no hold bar, every step while E is down; only when no other E target is in reach (review)
            {
                if (areaFits > 0 && !Cmds.IsPending(CmdKind.PickArea)) { HookKlink(); Cmds.PickArea(0); }
                return;
            }
            if (oreTile.HasValue && Pack.Room(oreType) > 0) // M1 v2 C1-2: the sim's hand_mine_per_s beat off the tile
                MineTick(oreTile.Value, In.Down(K.Interact) && HandMine.Rhythm); // C1-5b: a fresh press is a timed strike (the sim judges the beat)
        }

        // PF-4 review: the klink plays only when the sim really picked something up
        static float klinkAt; static bool klinkHooked;
        static void HookKlink()
        {
            if (klinkHooked) return;
            klinkHooked = true;
            Cmds.OnResult += (c, r) => { if (c.kind == CmdKind.PickArea && r.n > 0 && Time.time - klinkAt > 0.1f) { klinkAt = Time.time; Sfx.Klink(1f, false); } };
        }
        float holdT; int holdFrame; // R3: the hold to mine
        void MineTick(Vector2Int tile, bool tap)
        {
            if (Start1.MineWhy(this) != null) { mineProgress = 0; return; } // START-1: no pick, no swing
            body.localPosition = new Vector3(0, -Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.12f, 0); // pick swing
            MineFrame = Time.frameCount;
            int swing = Mathf.FloorToInt(Time.time * 14f / Mathf.PI); if (swing != lastSwing) { lastSwing = swing; Sfx.Chip(); }
            mineProgress = HandMine.Credit(id); // the sim's beat (review fix 1): the view only asks when it is full
            if (Ring1.On) // R3: hold for ring1_mine_s; letting go starts again (the sim still keeps the beat)
            {
                if (Time.frameCount - holdFrame > 1) holdT = 0f;
                holdFrame = Time.frameCount; holdT += Time.deltaTime; mineProgress = Mathf.Min(holdT / Sack.MineS, HandMine.Credit(id));
                if (holdT >= Sack.MineS && HandMine.Ready(id) && !Cmds.IsPending(CmdKind.Mine, tile)) { holdT = 0f; Cmds.Mine(tile, 1, id, false); }
                return;
            }
            if ((tap || HandMine.Ready(id)) && !Cmds.IsPending(CmdKind.Mine, tile)) { Cmds.Mine(tile, 1, id, tap); if (!HandMine.Rhythm) { IsoCamera.Kick(0.08f); Sfx.Pick(); } }
        }

        static string BName(Building b) => GameState.BNames[(int)b.kind].Replace(" x2", "").ToLower();
        // PF-2 review: the bare-hands crosshair works only outside the engine's relic view and not while seated at the lever
        public static bool FreeLook => (IsoCamera.I == null || IsoCamera.I.Relic == IsoCamera.RelicPhase.Off) && !Seated;
        // PF-2 review: the aim hint is built once per building, not every frame
        int aimHintId = -1; bool aimHintOpen; string aimHint;
        // FUN-1d (ring1_clip_hint): a player who does not know J runs dry; show it while spare rounds are under one clip and the bars are carried
        public bool ClipHint() => Knobs.GetI("ring1_clip_hint", 1) == 1 && !Fight.Endless && Fight.ClipOpen && Fight.ClipQueue == 0 && Fight.RoundsCarried < Fight.Mag && CountOf(OreType.IronBar) >= Mathf.Max(1, Fight.ClipBars);
        string AimHint(Building b, bool open)
        {
            if (b is Campfire cf) return Campfire.AimHint(cf); // START-1b: the fire says what it is (changes as it burns: not cached)
            if (b.id != aimHintId || open != aimHintOpen) { aimHintId = b.id; aimHintOpen = open; aimHint = (open ? $"Click: open the {BName(b)}   " : "") + (b.CanRotate ? "R: turn   " : "") + $"Hold right mouse: pick up"; } // PF-3 item 9: the new keys
            return aimHint;
        }

        // PF-2: third person aims by the crosshair; PF-3: the ray stops in the first building it passes through below that building's
        // top as seen (Pick), else on the ground. In reach (reach_m, the one reach): AimB / AimTile. Out of reach but within 8 m more:
        // FarB / FarTile (the frame turns red and the hint says "Too far").
        public Building AimB, FarB; public Vector2Int? AimTile, FarTile;
        public Building GunOpenB; // PLAY3-2: with the gun out, the building a left click opens this frame (Fight does not shoot on that click)
        // PF-3 item 9: where the crosshair meets the ground (within reach + 8 m): the held building's ghost goes there in third person
        public static Vector3? CrossGround;
        void ClearAimTick() { AimB = FarB = null; AimTile = FarTile = null; CrossGround = null; } // PF-3 review: also when Update returns before Act
        void AimTick()
        {
            ClearAimTick();
            var cam = Camera.main; if (!IsoCamera.Third || !cam) return;
            if (In.FakeMouseWorld.HasValue) { CrossGround = In.FakeMouseWorld; return; } // tests and the Play check aim with the fake mouse
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            var me = transform.position; float reach = Tune.Reach;
            float t0 = Mathf.Max(0f, Vector3.Dot(me - ray.origin, ray.direction) - 1f);
            var b = Pick.Along(ray, out var g, t0, t0 + reach + 8f);
            if (ray.direction.y < -1e-4f && Vector3.Distance(ray.origin, g) <= t0 + reach + 8f) CrossGround = g;
            if (b != null) { if (Tune.InReach(me, b)) AimB = b; else if (!(b is EngineDock)) FarB = b; return; }
            if (ray.direction.y >= -1e-4f || Vector3.Distance(ray.origin, g) > t0 + reach + 8f) return; // the ground is past the march
            var tile = Grid.ToTile(g);
            if (HandMine.InReach(me, tile)) AimTile = tile; else FarTile = tile;
        }
        // the frame around a building's whole footprint (a splitter's two tiles too)
        void FrameB(Building b, bool far)
        {
            var lo = new Vector2Int(int.MaxValue, int.MaxValue); var hi = new Vector2Int(int.MinValue, int.MinValue);
            foreach (var t in b.Tiles()) { lo = Vector2Int.Min(lo, t); hi = Vector2Int.Max(hi, t); }
            Frame(lo, hi - lo + Vector2Int.one, far);
        }

        // PF-1 (director's first play): a thin glowing frame on the ore tile E mines (the one you stand on, else the one you face).
        // It flares on a strike. View only; hand_mine_mark 0 = off.
        GameObject mark; Material markMat; float markFlash;
        // PF-3: the same frame marks the building you point at (its whole footprint), and turns red out of reach
        static readonly Color FrameOk = new Color(1f, 0.7f, 0.25f), FrameFar = new Color(1f, 0.2f, 0.15f);
        void Frame(Vector2Int? t, Vector2Int size, bool far)
        {
            bool show = t.HasValue && Knobs.GetI("hand_mine_mark", 1) == 1;
            if (!show) { if (mark) mark.SetActive(false); return; }
            if (!mark)
            {
                mark = new GameObject("Mine mark"); markMat = Prim.Emissive(FrameOk);
                for (int i = 0; i < 4; i++)
                {
                    var e = Prim.Box("edge", mark.transform, Vector3.one, Vector3.zero, Color.white, false);
                    e.GetComponent<Renderer>().sharedMaterial = markMat;
                }
            }
            mark.SetActive(true);
            // edges around a size.x by size.y footprint whose origin tile is t
            float hx = size.x * 0.5f - 0.02f, hz = size.y * 0.5f - 0.02f;
            for (int i = 0; i < 4; i++)
            {
                var e = mark.transform.GetChild(i); bool x = i < 2; float sg = i % 2 == 0 ? 1f : -1f;
                e.localScale = x ? new Vector3(size.x, 0.04f, 0.07f) : new Vector3(0.07f, 0.04f, size.y);
                e.localPosition = x ? new Vector3(0f, 0.02f, sg * hz) : new Vector3(sg * hx, 0.02f, 0f);
            }
            var w = Grid.ToWorld(t.Value) + new Vector3((size.x - 1) * 0.5f, 0f, (size.y - 1) * 0.5f); mark.transform.position = new Vector3(w.x, 0.16f, w.z);
            markFlash = Mathf.MoveTowards(markFlash, 0f, Time.deltaTime * 3f);
            float glow = 0.6f + 0.25f * Mathf.Sin(Time.time * 6f) + markFlash * 2.5f;
            markMat.SetColor("_EmissionColor", (far ? FrameFar : FrameOk) * glow);
            markMat.color = far ? FrameFar : FrameOk;
        }
        void OnDestroy() { if (mark) Prim.Kill(mark); HandMine.Struck -= OnStruck; }

        // C1-5b: the sim judged a strike (HandMine.Strike); the view only plays it. Set, not added: play mode skips the domain reload.
        void OnStruck(int player, string kind, int n, Vector2Int tile)
        {
            if (player != id) return;
            markFlash = kind == "offbeat" ? 0f : 1f;
            if (kind == "offbeat") { body.localPosition = new Vector3(0.08f, -0.04f, 0); IsoCamera.Kick(0.03f); Sfx.Deny(); return; }
            var struckOre = OrePatches.At(tile, out _)?.type ?? OreType.Iron;
            if (Ring1.On) { IsoCamera.Kick(0.08f); Sfx.Pick(struckOre == OreType.Coal ? 0.7f : 1f); SackView.Chips(tile, struckOre); return; } // R3 F1: chips; coal strikes duller
            IsoCamera.Kick(kind == "surge" ? 0.45f : 0.08f); Sfx.Pick();
            if (kind == "surge") { SurgeColumn.Make(Grid.ToWorld(tile), Ore.Color(OrePatches.At(tile, out _)?.type ?? OreType.Iron)); Sfx.Surge(false); }
            else if (kind == "twin") Sfx.Klink(1.25f, true);
            else if (kind == "sweet") Sfx.Klink(1f, false);
        }

        // Recode sign-off (office brief 12e item 1): the carry is sim data. C6 (director 4 Dec, C4 P2): no ore cubes on the back any
        // more (only the first 18 were drawn, so it misled); the pack window and the hotbar counts show the real numbers.
        public void Add(OreType t) { if (Ore.IsBuild(t)) GameState.Stock[(int)Ore.KindOf(t)]++; else { carry.Add(t); Ring1Make.OnHeld(t); } } // PF-6 A0: a building item in your hands is stock

        public void RemoveAt(int i)
        {
            carry.RemoveAt(i);
        }

        // v6.6 hand crafting: take n of an item from the stack. False (and nothing taken) if you don't have them.
        public bool Take(OreType t, int n)
        {
            if (CountOf(t) < n) return false;
            for (int k = 0; k < n; k++) RemoveAt(carry.LastIndexOf(t));
            return true;
        }

        void RemoveTop()
        {
            carry.RemoveAt(carry.Count - 1);
        }
    }
}
