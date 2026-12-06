using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The small engineer: an echo the relic prints. WASD to walk; hold E for the nearest hand job:
    // (wrecks nearby repair themselves) feed the engine > collect catalysts > unjam a belt > empty a drill > mine.
    public class Engineer : MonoBehaviour
    {
        public static Engineer I;
        // Smelter (spec v02): the engine stays lit, so you step in and out of the rev view. F at the running engine steps in (Q/E rev,
        // hold F ships); tap F or Esc steps out; a ship glides the camera out to the beam and steps you out by itself. Fight, a raid
        // swoop, walking out of reach or the engine going cold also step you out.
        public static bool Seated;
        public const string GunAway = "H: PUT THE GUN AWAY"; // audit A3: F at the lever with the gun out
        static void ShipStepOut(EngineCore e) { if (EngineCore.Continuous) Seated = false; }
        // day 14: BotPlayer is editor-only (#if UNITY_EDITOR), so a player build reads "no bot" here
#if UNITY_EDITOR
        static bool BotOn => BotPlayer.I != null;
#else
        static bool BotOn => false;
#endif
        public static Vector3 PodPos => new Vector3(0, 0, -EngineCore.Half - PodOutM(Power.Frozen)); // just off the south edge (any engine size)
        // audit A12: in a full freeze the pod lands inside the ember zone (ember_zone_m from the face), not 4.5 m out in the cold
        public static float PodOutM(bool frozen) => frozen ? Mathf.Min(4.5f, Knobs.Get("ember_zone_m", 4f) - Knobs.Get("pod_ember_in_m", 1.5f)) : 4.5f;
        // audit A11: a drill that stands still (no heat, or wrecked) doesn't keep the hand off its vein
        public static bool HandMinable(Deposit d) => d.drill == null || d.drill.wrecked || d.drill.PowerNow < 0.5f;
        public readonly List<OreType> carry = new List<OreType>();
        CharacterController cc;
        Transform body, backpack;
        float actT, mineProgress, vy, repairT;
        // C4 P3 (D3): E pressed at the engine at eDownT (-1 none); eFed = that press fed something, so letting go is not a tap
        float eDownT = -1f; bool eFed;
        static float TapS => Knobs.Get("tray_tap_s", 0.25f);
        // what a tray takes from the hand: coal and raw ore
        public static bool TrayItem(int id) => Item.IsOre(id) && (Item.OreOf(id) == OreType.Coal || Ore.Raw(Item.OreOf(id)));

        // D3 fast way: hold an ore (or coal) and click at the trays: one stack goes in (a picked stack or half: that many);
        // Shift + click: every one you carry. Third person: standing at the trays is the aim; iso: the click is on the engine.
        void TrayClick(EngineCore eng, bool atEngine)
        {
            int h = Quick.HeldItem;
            if (!eng || !atEngine || Seated || Dead || !TrayItem(h) || !In.LeftDown || Hud.WindowOpen || Hud.OverUI(In.Mouse)) return;
            if (!IsoCamera.Third && !(In.MouseGround(out var mp) && Grid.At(Grid.ToTile(mp)) is EngineDock)) return;
            var t = Item.OreOf(h); int have = CountOf(t);
            if (have <= 0) { Hud.Say($"No {Ore.Name(t).ToLower()} in the pack"); return; }
            bool all = In.ShiftHeld;
            int n = all ? have : Mathf.Min(have, Quick.HeldN > 0 ? Quick.HeldN : Item.StackSize(h));
            if (Cmds.IsPending(CmdKind.Put)) return;
            Cmds.Put(eng.id, t, n, Via.Hand); Quick.TrayPutSent = true; // C4 P3b: HeldN changes when the result comes (Hud.OnCmd)
            Telemetry.Log("tray_insert", "item", t.ToString(), "n", n, "all", all);
        }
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
        public void Hurt(float d)
        {
            if (Dead || d <= 0) return;
            Players.Hurt(id, d);
            IsoCamera.Kick(0.1f + d * 0.01f); Sfx.Hurt();
            if (Dead) ShowDown(true);
        }
        // the view half of a down (Players.Down / Die did the rest)
        internal void ShowDown(bool flash)
        {
            if (shownDead) return;
            shownDead = true; podSent = false;
            if (body) body.gameObject.SetActive(false); // a view call never throws without its view (host-only / headless / edit-mode tests)
            if (cc) cc.enabled = false;
            mineProgress = 0;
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
        public float MineProgress => mineProgress;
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

        // ---- going dark (M1 one page v03 section 6): L toggles the lamp; sprinting relights it (shots, bashes, crafts: Players)
        void LampKeys()
        {
            if (In.Down(K.Lamp)) Cmds.Lamp(!Players.IsDark(id), id);
            else if (Players.IsDark(id) && In.Held(K.Run) && In.Move().sqrMagnitude > 0.25f) Cmds.Lamp(false, id, 1);
        }
        Light lamp;
        void LampView()
        {
            if (Knobs.GetI("lamp_on", 1) == 0) { if (lamp) lamp.enabled = false; return; }
            if (!lamp)
            {
                lamp = new GameObject("Lamp").AddComponent<Light>();
                lamp.transform.SetParent(transform, false); lamp.transform.localPosition = new Vector3(0f, 1.7f, 0.2f);
                lamp.type = LightType.Point; lamp.shadows = LightShadows.None; lamp.color = new Color(1f, 0.86f, 0.62f);
            }
            bool dark = Players.IsDark(id);
            lamp.enabled = !Dead;
            lamp.range = dark ? Knobs.Get("dark_r_m", 4f) : Knobs.Get("lamp_r_m", 12f);
            lamp.intensity = Knobs.Get("lamp_intensity", 1.5f) * (dark ? Knobs.Get("dark_intensity_frac", 0.35f) : 1f);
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

        public void Die()
        {
            if (Dead) return;
            Players.Die(id); // what you carried burns with you
            ShowDown(false);
        }

        void Respawn()
        {
            transform.position = PodPos;
            if (cc) cc.enabled = true;
            shownDead = false; podSent = false;
            if (body) body.gameObject.SetActive(true);
            IsoCamera.Kick(0.2f);
        }

        void Update()
        {
            var p = P; // recode part 2: the host ticks the down timer, respawn and regen (Players.Tick); this follows it
            LampView();
            if (p.life != seenLife) { seenLife = p.life; if (shownDead) Respawn(); }
            if (p.Dead)
            {
                ShowDown(true);
                Hint = $"Drop pod on its way... {Mathf.CeilToInt(p.deadT)}";
                if (!podSent && p.deadT <= 0.6f) { podSent = true; DropPod.Make(PodPos, 0.6f); }
                return;
            }
            if (Shift.I && Shift.I.Modal) return;
            if (Hud.Typing) return;
            dashCd -= Time.deltaTime; dashT -= Time.deltaTime;
            RevLockTick();
            if (Fight.On && !RevLock && !Raider.KnockedDown(id) && In.Down(K.Overdrive) && dashCd <= 0f && !(EngineCore.I && EngineCore.I.State == EngineState.Report)) Dash();
            Move();
            LampKeys();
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
            bool cranked = false;
            if (EngineCore.Continuous)
            {
                bool escOut = Seated && In.Down(K.Esc);
                if (Seated && ((!eng.Running && !Cmds.IsPending(CmdKind.Ignite)) || Fight.On || !near || escOut)) { Seated = false; revLockBurn = false; if (escOut) In.UseEsc(); } // Esc always steps out (audit C4: and does nothing else)
                if (!Seated && qRev) { if (eng.Revving) eng.CancelRev(); qRev = false; }
                // A2: a cold (or dark) engine: every F tap at the lever turns the crank
                if (eng.NeedsCrank && near && In.Down(K.Ignite))
                {
                    cranked = true;
                    if (Fight.On) eng.Flash?.Invoke(GunAway, new Color(1f, 0.6f, 0.3f)); // audit A3: the gun is out, F can't crank
                    else if (eng.ZeroNeed > 0) eng.Flash?.Invoke(eng.IgniteBlock, new Color(1f, 0.6f, 0.3f)); // audit A4: say why a frozen crank is refused
                    else Cmds.Crank();
                }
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
            if (In.Down(K.Ignite) && !cranked)
            {
                if (EngineCore.Continuous && eng.Running) { if (Seated) { holding = true; ShipHold = 0; } else if (near && !Fight.On) Seated = true; else if (near) eng.Flash?.Invoke(GunAway, new Color(1f, 0.6f, 0.3f)); } // smelter: F steps in; seated, hold F ships (audit A3: not with the gun out)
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
            if (In.Down(K.Vent) && eng.Running) Cmds.Vent();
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
            float run = Fight.MoveMult; // sprint, and x fight_ads_move_mult while aiming (Coder 2, gun spec v01)
            var dash = dashT > 0f ? dashDir * (Fight.DashM / DashTime) : Vector3.zero;
            cc.Move((dir * Tune.MoveSpeed * run * Mathf.Max(0.6f, slow) + Vector3.up * vy + knock + dash) * Time.deltaTime);
            knock = Vector3.MoveTowards(knock, Vector3.zero, 30f * Time.deltaTime);
            if (Fight.On && (Fight.Aiming || In.LeftHeld))
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.Euler(0, Fight.Yaw, 0), 1f - Mathf.Exp(-20f * Time.deltaTime));
            else if (dir.sqrMagnitude > 0.01f)
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-14f * Time.deltaTime));
            body.localPosition = new Vector3(0, dir.sqrMagnitude > 0.01f ? Mathf.Abs(Mathf.Sin(Time.time * 11f)) * 0.06f : 0, 0);
        }

        static Building NearestWreck(Vector3 p, float range)
        {
            Building best = null; float bd = float.MaxValue;
            foreach (var b in Grid.all)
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
            foreach (var b in Grid.all)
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
                foreach (var b in Grid.all)
                {
                    if (b.wrecked || b.hp < 0 || b is EngineDock) continue;
                    var v = b.Centre - p; v.y = 0; float r = Tune.RepairAura + (b.size.x - 1) * 0.5f;
                    if (v.sqrMagnitude < r * r) { Cmds.Repair(b.id); repairT = 0; break; }
                }
            }
            var pile = Spill.Nearest(p, Surges.PileReach);
            var forge = NearestOf<Forge>(p, 1.8f, f => f.Catalysts > 0);
            var chargeDrill = NearestOf<Drill>(p, 2.4f, d => d.charges > 0);
            var jam = Full ? null : NearestOf<BeltTile>(p, 1.3f, b => b.stalled > 0.8f && b.Count > 0);
            var drill = Full ? null : NearestOf<Drill>(p, 2.2f, d => d.buffer.Count > 0);
            var dep = Deposit.Nearest(p, 2.2f);
            if (dep && !HandMinable(dep)) dep = null;

            // v7.1: hold E at the engine loads coal (fuel) and raw ore (to smelt). Bars and parts stay with you.
            int oreIdx = -1; bool oreHeld = false;
            for (int i = carry.Count - 1; i >= 0; i--) if (Ore.Raw(carry[i]) || carry[i] == OreType.Coal) { oreHeld = true; if (atEngine && eng.HandAccepts(carry[i])) { oreIdx = i; break; } }
            var chest = NearestOf<Chest>(p, 1.4f, c => true);
            var turret = chest == null ? NearestOf<Turret>(p, 2.2f, t => true) : null; // turret placing: hold E loads clips
            NearChest = chest;
            // plan 5: with the P2 shelf you take bars at the shelf (front or sides), from the nearest zone with bars, lit or not
            int shelfZone = -1; bool shelfOn = Layout.TraysOn && Layout.HasShelf;
            var zs = eng && eng.output.Count > 0 && shelfOn ? eng.ShelfZones() : null;
            bool takeOut = eng && eng.output.Count > 0 && !Full && (shelfOn
                ? Layout.NearShelf(p, z => z < 0 || System.Array.IndexOf(zs, z) >= 0, out shelfZone)
                : atEngine && (!Layout.MouthsOn || Layout.NearMouth(p, Layout.HandReach, false)));
            if (sealHere) Hint = Fight.CanBreach ? $"Hold E: Pry open the {Fight.SideName(sideHere)} seal" : $"The seal can be pried again in {Fight.BreachCool:0}s"; // #41 (the going-down warning is a one-time hint)
            else if (wreck != null) Hint = "Repairing... walk past wrecks to fix them";
            else if (pile) Hint = $"Hold E: gather the spill ({pile.ore.Count} {Ore.Name(pile.ore[0]).ToLower()})";
            else if (chest != null) Hint = carry.Count > 0 ? $"Hold E: store what this chest accepts ({chest.items.Count} inside).   Click the chest to open it" : $"Chest: {chest.items.Count} inside. Click the chest to open it";
            else if (turret != null) Hint = turret.Full ? $"Gun turret: full ({turret.rounds}/{Turret.RoundsMax} rounds)" : Turret.TakeHeldClips == null ? $"Gun turret: {turret.rounds}/{Turret.RoundsMax} rounds" : $"Hold E: load clips ({turret.rounds}/{Turret.RoundsMax} rounds)";
            else if (takeOut) Hint = shelfZone >= 0 ? $"Hold E: take {(shelfZone == 0 ? "iron " : shelfZone == 2 ? "copper " : "")}bars ({eng.ShelfCount(shelfZone)} here, {eng.output.Count} on the shelf)" : $"Hold E: take the forged bars ({eng.output.Count} waiting)";
            else if (EngineCore.Continuous && atEngine && eng.NeedsCrank) Hint = (Layout.IgniteOnDeck && !Layout.AtLever(p) ? "Up the stair to the lever" : eng.ZeroNeed > 0 ? $"Load {eng.ZeroNeed} more coal, then F: Crank" : Fight.On ? "H: put the gun away, then F: Crank" : "F: Crank") + (oreIdx >= 0 ? "   Hold E: feed what you carry" : ""); // lean HUD C4: key cap + one verb
            else if (EngineCore.Continuous && atEngine && eng.Running) Hint = (oreIdx >= 0 ? "Hold E: feed what you carry   " : "") + (Seated ? "Hold Q, press E in the green   Hold F: ship   F / Esc: step out" : "F: step in to rev");
            else if (atEngine && eng.Running) Hint = oreIdx >= 0 ? "Hold E: feed what you carry" : ""; // plan 4: no card hand
            else if (atEngine && oreIdx >= 0) Hint = eng.State == EngineState.Report ? "Engine is cooling" : (EngineCore.Continuous ? "Hold E: load coal (fuel) and ore (it smelts into bars while the engine burns)" : "Hold E: load coal (fuel) and ore (smelts into bars x the multiplier when you ship)") + (eng.CanIgnite ? "   " + HF + ": ignite" : eng.LoadNeed);
            else if (atEngine && oreHeld && !eng.Running && eng.State != EngineState.Report) Hint = eng.HopperFull ? $"The ore hopper is full ({eng.ForgeIn}/{GameState.Hopper}): " + (EngineCore.Continuous ? "light the engine to smelt it" : "ignite and ship to smelt it") : "The chamber is full of coal" + (eng.CanIgnite ? "   " + HF + ": ignite" : eng.LoadNeed);
            else if (atEngine && eng.Count == 0 && eng.ForgeIn > 0 && eng.State == EngineState.Idle) Hint = "The engine needs coal to ignite: mine coal and load it";
            else if (atEngine && eng.CanSocket && GameState.Catalysts > 0) Hint = $"C: socket a charge ({GameState.Catalysts} carried, {eng.Sockets}/{Tech.SocketCap} in)" + (eng.CanIgnite ? "   " + HF + ": ignite" : eng.LoadNeed);
            else if (atEngine && eng.CanIgnite) Hint = eng.Smelting ? HF + ": ignite again (the next batch queues, the engine stays hot)" : eng.Warm ? HF + $": ignite within {eng.CoolIn:0}s to keep the engine hot" : HF + ": ignite the engine";
            else if (atEngine && eng.State == EngineState.Idle && eng.QueueFull && eng.Count > 0) Hint = $"Smelting queue full ({eng.queue.Count}/{GameState.QueueCap + EngineTree.QueueBonus}): ignite when a batch finishes ({eng.queue[0].Left:0}s)";
            else if (forge != null) Hint = $"Hold E: collect charges ({forge.Catalysts})";
            else if (chargeDrill != null) Hint = "Hold E: take the charge this drill found";
            else if (jam != null) Hint = jam.FeedsMachine ? $"Belts can't feed machines or the engine: put an inserter ({Quick.KeyFor(BKind.Inserter)}) between.   Hold E: take ore" : "Hold E: take ore off the jammed belt";
            else if (drill != null) Hint = $"Hold E: empty drill ({drill.buffer.Count})";
            else if (dep && !Tutorial.CanMine) Hint = "Hand mining opens after your first burn";
            else if (dep) Hint = Pack.Room(dep.type) <= 0 ? $"Pack full ({Pack.Cap} slots): carry it to the engine" : $"Hold E: mine {Ore.Name(dep.type).ToLower()}" + (Tech.Unlocked[(int)BKind.Drill] ? $"   ({(dep.Big ? "big drill" : "drill")} [{Quick.KeyFor(dep.Big ? BKind.BigDrill : BKind.Drill)}] here: {dep.PerMinute(dep.Big ? Tune.BigDrillMult : 1f):0}/min)" : "");
            else if (Deposit.NearestFrozen(p, 2.2f)) Hint = "This vein is frozen: E can't mine it until the heat reaches it";
            else if (Full) Hint = $"Pack full ({Pack.Cap} slots): carry it to the engine";
            else if (Quick.InM1(BKind.Arm) && GameState.Stock[(int)BKind.Arm] > 0 && ComboArm.All.Count == 0) Hint = $"You have a combo arm: press {Quick.KeyFor(BKind.Arm)} and place it right against the engine";
            else if (Quick.InM1(BKind.Rack) && GameState.Stock[(int)BKind.Rack] > 0 && Rack.All.Count == 0) Hint = $"You have a stoking rack: press {Quick.KeyFor(BKind.Rack)} and place it next to the engine";
            else if (Tech.Active == null && Tech.AnyAffordable() && Tech.Unlocked[(int)BKind.Lab]) Hint = Lab.Working > 0 ? "Research is ready to start: press T" : "Build a lab and feed it plugs to research: press T";
            else Hint = "";

            // C4 P3 (D3, director 5 Dec): the fast way (an ore in hand + a click at the trays) and the window way (a tap of E at the engine)
            TrayClick(eng, atEngine);
            bool trayTap = atEngine && !Seated && !sealHere && wreck == null && !pile && chest == null && turret == null && !takeOut && !In.FakeHeld.Contains(K.Interact);
            if (trayTap && Hint == "") Hint = "E: open the trays (tap)"; // the window way; the band shows "E" as the key cap
            if (In.Down(K.Interact)) { eDownT = trayTap ? Time.time : -1f; eFed = false; }
            if (eDownT >= 0f && !In.Held(K.Interact))
            {
                if (trayTap && !eFed && Time.time - eDownT < TapS && !Hud.WindowOpen) { Hud.OpenWindow(eng.Dock); Telemetry.Log("tray_window", "via", "tap_e"); }
                eDownT = -1f;
            }

            if (eLatch) { if (!In.Held(K.Interact)) eLatch = false; mineProgress = 0; actT = 0; return; }
            if (!In.Held(K.Interact)) { mineProgress = 0; actT = 0; return; }
            actT += Time.deltaTime;

            if (sealHere && Fight.CanBreach)
            {
                mineProgress = actT / Fight.BreachHold;
                if (actT >= Fight.BreachHold) { actT = 0; mineProgress = 0; Cmds.Send(new Cmd { kind = CmdKind.Breach, a = sideHere }); }
                return;
            }
            if (pile)
            {
                if (actT >= Tune.PickupInterval * 0.3f) { actT = 0; Cmds.PickUp(0, pile.id); Sfx.Klink(1f + 0.02f * pile.ore.Count, false); } // recode sign-off: the sim takes it (pickup fires there)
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
            if (atEngine && oreIdx >= 0)
            {
                if (actT >= Tune.HandFeedInterval && (eFed || eDownT < 0f || Time.time - eDownT >= TapS)) { actT = 0; eFed = true; if (!Cmds.IsPending(CmdKind.Put)) Cmds.Put(eng.id, carry[oreIdx], 1); } // hand_in fires when it applies; C4 P3: the first feed waits out a tap
                return;
            }
            if (forge != null)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Cmds.Collect(forge.id); }
                return;
            }
            if (chargeDrill != null)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Cmds.Collect(chargeDrill.id); }
                return;
            }
            if (jam != null)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Cmds.TakeOut(jam.id, null, 1); }
                return;
            }
            if (drill != null)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Cmds.TakeOut(drill.id, null, 1); }
                return;
            }
            if (dep && Pack.Room(dep.type) > 0 && Tutorial.CanMine) // tutorial: hand mining opens with the first ship
            {
                body.localPosition = new Vector3(0, -Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.12f, 0); // pick swing
                int swing = Mathf.FloorToInt(Time.time * 14f / Mathf.PI); if (swing != lastSwing) { lastSwing = swing; Sfx.Chip(); } // item 11: a chip on every swing
                int got = 0;
                if (Knobs.GetI("mine_rhythm", 1) != 0) got = RhythmStrike(dep);
                else
                {
                    mineProgress += Time.deltaTime / GameState.MineTime;
                    // v8: a pick is a strike too (no drill: twins and a rare surge at your feet)
                    if (mineProgress >= 1f) { mineProgress = 0; got = Surges.StrikeHand(transform.position, dep.type, dep.Rich); }
                }
                if (got > 0)
                {
                    Cmds.Mine(dep.origin, got); // recode sign-off: the sim adds the ore and rolls the charge find (mined fires there)
                    IsoCamera.Kick(got > 1 ? 0.14f : 0.08f); Sfx.Pick();
                }
            }
        }

        // First-10 trial, mine_rhythm (Systems 2026-12-02). Holding E strikes plainly each time the pick is ready (1 ore).
        // A fresh tap within mine_sweet_s of ready is the sweet spot: twin 1 in 6 (2 ore), surge 1 in 30 (mine_surge_n ore + a glint).
        // A late tap is plain. An early tap is off-beat: the pick staggers, ready slips mine_offbeat_s, and the next strike can't roll.
        float readyAt; bool noRoll;
        int RhythmStrike(Deposit dep)
        {
            float now = Time.time, mt = GameState.MineTime;
            bool press = In.Down(K.Interact);
            mineProgress = Mathf.Clamp01(1f - (readyAt - now) / mt);
            if (press && now < readyAt)
            {
                readyAt += Knobs.Get("mine_offbeat_s", 0.2f); noRoll = true;
                body.localPosition = new Vector3(0.08f, -0.04f, 0); IsoCamera.Kick(0.03f);
                Telemetry.Log("mine_strike", "kind", "offbeat");
                return 0;
            }
            if (!press && now < readyAt) return 0;
            int got = 1; string kind = press ? "tap" : "hold";
            if (press && now - readyAt <= Knobs.Get("mine_sweet_s", 0.25f) && !noRoll)
            {
                float r = Random.value, so = Knobs.Get("mine_surge_odds", 1f / 30f), to = Knobs.Get("mine_twin_odds", 1f / 6f);
                kind = "sweet";
                if (r < so)
                {
                    got = Knobs.GetI("mine_surge_n", 5); kind = "surge";
                    SurgeColumn.Make(dep.transform.position, Ore.Color(dep.type)); Sfx.Surge(false); IsoCamera.Kick(0.45f);
                }
                else if (r < so + to) { got = 2; kind = "twin"; Sfx.Klink(1.25f, true); }
                else Sfx.Klink(1f, false);
            }
            else Sfx.Klink(1f, false);
            noRoll = false; readyAt = now + mt;
            Telemetry.Log("mine_strike", "kind", kind, "n", got);
            return got;
        }

        // Recode sign-off (office brief 12e item 1): the carry is sim data. C6 (director 4 Dec, C4 P2): no ore cubes on the back any
        // more (only the first 18 were drawn, so it misled); the pack window and the hotbar counts show the real numbers.
        public void Add(OreType t) { carry.Add(t); }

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
