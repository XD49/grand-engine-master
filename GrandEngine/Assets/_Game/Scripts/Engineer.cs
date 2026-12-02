using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The small engineer: an echo the relic prints. WASD to walk; hold E for the nearest hand job:
    // (wrecks nearby repair themselves) feed the engine > collect catalysts > unjam a belt > empty a drill > mine.
    public class Engineer : MonoBehaviour
    {
        public static Engineer I;
        public static Vector3 PodPos => new Vector3(0, 0, -EngineCore.Half - 4.5f); // just off the south edge (any engine size)
        public readonly List<OreType> carry = new List<OreType>();
        readonly List<GameObject> stack = new List<GameObject>();
        CharacterController cc;
        Transform body, backpack;
        float actT, mineProgress, vy, repairT;
        public float deadT;
        // v8 slice 2: the Diver can be hurt. Down at 0: the carry spills, a drop pod brings you back.
        public float hp = Fight.DiverHp;
        float hurtT = 99f; bool podSent;
        public float HurtAgo => hurtT;
        Vector3 knock; // Build A item 8: a Knocker's charge shoves you
        float dashT, dashCd; Vector3 dashDir; // #36: Space in Fight mode: a quick sidestep dash
        public float DashCooldown => dashCd;
        public void Knock(Vector3 v) { v.y = 0; knock = v; }
        public void Hurt(float d)
        {
            if (Dead || d <= 0) return;
            hp -= d; hurtT = 0;
            IsoCamera.Kick(0.1f + d * 0.01f); Sfx.Hurt();
            if (hp <= 0) Down();
        }
        void Down()
        {
            bool first = Fight.Downs == 0 && Knobs.GetI("first_down_soft", 1) == 1; // #36: the first down ever: no spill, a short wait (the lesson)
            var spill = new List<OreType>();
            if (!first) { spill.AddRange(carry); while (carry.Count > 0) RemoveTop(); }
            if (spill.Count > 0) Spill.MakeMixed(transform.position, spill);
            deadT = first ? Knobs.Get("first_down_s", 4f) : Fight.DownTime; hp = 0;
            body.gameObject.SetActive(false);
            cc.enabled = false;
            mineProgress = 0;
            Telemetry.Log("downed", "spilled", spill.Count);
            EngineCore.I?.Flash?.Invoke(spill.Count > 0 ? $"YOU WENT DOWN   {spill.Count} items spilled where you fell" : "YOU WENT DOWN", new Color(1f, 0.3f, 0.25f));
            Fight.OnDowned();
        }
        bool holding;
        bool qRev, eLatch; // Engine Draft 1 left hand: Q gas, E shift (E does not also interact while it shifts)
        public bool HoldingIgnite => holding;
        public float ShipHold { get; private set; }
        public bool Dead => deadT > 0;
        int lastSwing;
        public string Hint { get; private set; } = "";
        public float MineProgress => mineProgress;
        public Chest NearChest; // v7.1: the HUD shows its panel
        public bool Full => false; // v7.1: carry as much as you like
        // During a burn at the engine, 1-6 feed one item of that kind from your stack, in the order you press them.
        public bool FeedMode => !Dead && EngineCore.I && EngineCore.I.Running && EngineCore.I.InReach(transform.position);
        public static readonly K[] FeedKeys = { K.N1, K.N2, K.N3, K.N4, K.N5, K.N6 };
        public bool FeedIndex(int i) { var eng = EngineCore.I; if (!FeedMode || i < 0 || i >= carry.Count) return false; if (!eng.HandFeed(carry[i])) return false; RemoveAt(i); return true; }
        // Your hand during a burn: every stoking rack's items first, then your own stack.
        public struct Card { public OreType t; public Rack rack; public int idx; }
        public List<Card> Cards()
        {
            var l = new List<Card>();
            foreach (var r in Rack.All) if (!r.wrecked) for (int i = 0; i < r.items.Count; i++) l.Add(new Card { t = r.items[i], rack = r, idx = i });
            for (int i = 0; i < carry.Count; i++) l.Add(new Card { t = carry[i], idx = i });
            return l;
        }
        public bool FeedCard(Card c)
        {
            var eng = EngineCore.I;
            if (!FeedMode) return false;
            if (c.rack == null) return FeedIndex(c.idx);
            if (c.idx >= c.rack.items.Count || !eng.HandFeed(c.rack.items[c.idx])) return false;
            c.rack.TakeAt(c.idx);
            return true;
        }
        public int CountOf(OreType t) { int n = 0; foreach (var c in carry) if (c == t) n++; return n; }

        public static Engineer Make(Vector3 pos)
        {
            var root = new GameObject("Engineer");
            root.layer = Layers.Player;
            root.transform.position = pos;
            var e = root.AddComponent<Engineer>();
            I = e;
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

        public void Die()
        {
            if (Dead) return;
            deadT = Tune.RespawnTime;
            while (carry.Count > 0) RemoveTop(); // what you carried burns with you
            Fight.OnDowned(); // v8: a breach fails if you go down
            body.gameObject.SetActive(false);
            cc.enabled = false;
            mineProgress = 0;
        }

        void Respawn()
        {
            transform.position = PodPos;
            cc.enabled = true;
            hp = Fight.DiverHp; podSent = false;
            body.gameObject.SetActive(true);
            IsoCamera.Kick(0.2f);
        }

        void Update()
        {
            if (Dead)
            {
                deadT -= Time.deltaTime;
                Hint = $"Drop pod on its way... {Mathf.CeilToInt(deadT)}";
                if (!podSent && deadT <= 0.6f) { podSent = true; DropPod.Make(PodPos, 0.6f); }
                if (deadT <= 0) { deadT = 0; Respawn(); }
                return;
            }
            if (Shift.I && Shift.I.Modal) return;
            if (Hud.Typing) return;
            hurtT += Time.deltaTime;
            if (hurtT > Fight.RegenDelay) hp = Mathf.Min(Fight.DiverHp, hp + Fight.RegenRate * Time.deltaTime);
            dashCd -= Time.deltaTime; dashT -= Time.deltaTime;
            RevLockTick();
            if (Fight.On && !RevLock && In.Down(K.Overdrive) && dashCd <= 0f && !(EngineCore.I && EngineCore.I.State == EngineState.Report)) Dash();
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
            if (In.Down(K.Overdrive) && eng.State == EngineState.Report) eng.CloseReport();
            // Engine Draft 1 left hand: hold Q for gas, press E to shift; let go of Q without E and the revs just fall back
            if (!Fight.On && eng.Running)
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
                if (eng.State == EngineState.Report) eng.CloseReport();
                else if ((eng.State == EngineState.Idle && near && eng.CanIgnite) || eng.Running) { holding = true; ShipHold = 0; }
                else if (eng.State == EngineState.Idle && near && eng.IgniteBlock != "") eng.Flash?.Invoke(eng.IgniteBlock, new Color(1f, 0.6f, 0.3f)); // bug 6: say why
            }
            if (holding)
            {
                bool idle = eng.State == EngineState.Idle;
                if (!In.Held(K.Ignite) || eng.State == EngineState.Report || (idle && !near)) { holding = false; ShipHold = 0; }
                else
                {
                    ShipHold += Time.deltaTime / Tune.ShipHold;
                    if (ShipHold >= 1f)
                    {
                        if (idle) { eng.Ignite(); holding = false; ShipHold = 0; if (Fight.On && eng.Running) Fight.ToEngine(); if (eng.Running && !Fight.On) revLockBurn = true; } // item 6: igniting from third person drops into the burn view, where Q/E rev and shift
                        else if (eng.State == EngineState.Burning) { eng.Ship(); holding = false; ShipHold = 0; }
                        else ShipHold = 1f; // still spooling: ships the moment the push settles
                    }
                }
            }
            if (In.Down(K.Vent)) eng.Vent();
            if (Tune.Combos && !Fight.On && In.RightDown && eng.Running) // Draft 1: Q is the gas now, so the combo arm fires on right-click (key to be chosen later)
            {
                var arm = ComboArm.NextReady();
                if (arm != null) eng.FireArm(arm.Unload());
                else eng.Flash?.Invoke(ComboArm.All.Count == 0 ? "NO COMBO ARM: CRAFT ONE (TAB), PLACE IT AGAINST THE ENGINE" : "NO ARM IS LOADED YET", new Color(0.7f, 0.7f, 0.7f));
            }
            if (FeedMode)
                for (int i = 0; i < FeedKeys.Length; i++)
                    if (In.Down(FeedKeys[i]))
                    {
                        var t = Combo.Basic[i];
                        var cards = Cards();
                        int ci = cards.FindIndex(c => c.t == t);
                        if (ci < 0) eng.Flash?.Invoke($"NO {Ore.Name(t).ToUpper()} IN YOUR HAND", new Color(0.7f, 0.7f, 0.7f));
                        else FeedCard(cards[ci]);
                    }
            if (In.Down(K.Catalyst) && eng.InReach(transform.position) && GameState.Catalysts > 0 && eng.CanSocket) { GameState.Catalysts--; eng.InsertCatalyst(); Telemetry.Log("charge_socket", "sockets", eng.Sockets, "left", GameState.Catalysts); }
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
                if (!e || Fight.On || BotPlayer.I != null) return false;
                bool cam = IsoCamera.I && IsoCamera.I.Relic != IsoCamera.RelicPhase.Off;
                return cam || (revLockBurn && (e.Running || e.State == EngineState.Report));
            }
        }
        static void RevLockTick()
        {
            var e = EngineCore.I;
            if (!e || (e.State == EngineState.Idle && !(IsoCamera.I && IsoCamera.I.Relic != IsoCamera.RelicPhase.Off))) revLockBurn = false;
        }

        void Move()
        {
            var m = RevLock ? Vector2.zero : In.Move();
            float yaw = Fight.Blend > 0.5f ? Fight.Yaw : IsoCamera.I ? IsoCamera.I.Yaw : 45f;
            var fwd = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            var right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            var dir = fwd * m.y + right * m.x;
            const float slow = 1f; // v7.1: a heavy stack no longer slows you
            vy = cc.isGrounded ? -1f : vy - 20f * Time.deltaTime;
            float run = In.Held(K.Run) ? Fight.RunMult : 1f;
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
            if (wreck && repairT >= Tune.RepairTick)
            {
                repairT = 0; wreck.Repair(); IsoCamera.Kick(0.03f);
                wreck = NearestWreck(p, Tune.RepairAura);
            }
            else if (!wreck && repairT >= Tune.RepairTick) // raid addendum B: scratches mend free as you walk past
            {
                foreach (var b in Grid.all)
                {
                    if (b.wrecked || b.hp < 0 || b is EngineCore) continue;
                    var v = b.Centre - p; v.y = 0; float r = Tune.RepairAura + (b.size.x - 1) * 0.5f;
                    if (v.sqrMagnitude < r * r) { b.hp = -1; repairT = 0; break; }
                }
            }
            var pile = Spill.Nearest(p, Surges.PileReach);
            var forge = NearestOf<Forge>(p, 1.8f, f => f.Catalysts > 0);
            var chargeDrill = NearestOf<Drill>(p, 2.4f, d => d.charges > 0);
            var jam = Full ? null : NearestOf<BeltTile>(p, 1.3f, b => b.items.Count > 0 && b.stalled > 0.8f);
            var drill = Full ? null : NearestOf<Drill>(p, 2.2f, d => d.buffer.Count > 0);
            var dep = Deposit.Nearest(p, 2.2f);
            if (dep && dep.drill != null) dep = null;

            // v7.1: hold E at the engine loads coal (fuel) and raw ore (to smelt). Bars and parts stay with you.
            int oreIdx = -1; bool oreHeld = false;
            for (int i = carry.Count - 1; i >= 0; i--) if (Ore.Raw(carry[i]) || carry[i] == OreType.Coal) { oreHeld = true; if (atEngine && eng.HandAccepts(carry[i])) { oreIdx = i; break; } }
            var chest = NearestOf<Chest>(p, 1.4f, c => true);
            NearChest = chest;
            bool takeOut = atEngine && (!Layout.MouthsOn || Layout.NearMouth(p, Layout.HandReach, false)) && eng.output.Count > 0 && !Full && !eng.Running;
            if (sealHere) Hint = Fight.CanBreach ? $"Hold E: Pry open the {Fight.SideName(sideHere)} seal" : $"The seal can be pried again in {Fight.BreachCool:0}s"; // #41 (the going-down warning is a one-time hint)
            else if (wreck) Hint = "Repairing... walk past wrecks to fix them";
            else if (pile) Hint = $"Hold E: gather the spill ({pile.ore.Count} {Ore.Name(pile.ore[0]).ToLower()})";
            else if (chest) Hint = carry.Count > 0 ? $"Hold E: store what this chest accepts ({chest.items.Count} inside).   Click the chest to open it" : $"Chest: {chest.items.Count} inside. Click the chest to open it";
            else if (takeOut) Hint = $"Hold E: take the forged bars ({eng.output.Count} waiting)";
            else if (atEngine && eng.Running) Hint = oreIdx >= 0 ? (Tune.Combos ? "Click cards to feed in order   (hold E feeds your ore)" : "Click a card to feed it   (hold E feeds your ore)") : (Tune.Combos ? "Click cards to feed in order" : "Click a card to feed it");
            else if (atEngine && oreIdx >= 0) Hint = eng.State == EngineState.Report ? "Engine is cooling" : "Hold E: load coal (fuel) and ore (smelts into bars x the multiplier when you ship)" + (eng.CanIgnite ? "   " + HF + ": ignite" : eng.LoadNeed);
            else if (atEngine && oreHeld && !eng.Running && eng.State != EngineState.Report) Hint = eng.TrayFull ? $"The bar tray is full ({eng.output.Count}): take bars out before loading more ore" : eng.HopperFull ? $"The ore hopper is full ({eng.ForgeIn}/{GameState.Hopper}): ignite and ship to smelt it" : "The chamber is full of coal" + (eng.CanIgnite ? "   Hold F: ignite" : eng.LoadNeed);
            else if (atEngine && eng.Count == 0 && eng.ForgeIn > 0 && eng.State == EngineState.Idle) Hint = "The engine needs coal to ignite: mine coal and load it";
            else if (atEngine && eng.CanSocket && GameState.Catalysts > 0) Hint = $"C: socket a charge ({GameState.Catalysts} carried, {eng.Sockets}/{Tech.SocketCap} in)" + (eng.CanIgnite ? "   Hold F: ignite" : eng.LoadNeed);
            else if (atEngine && eng.CanIgnite) Hint = eng.Smelting ? HF + ": ignite again (the next batch queues, the engine stays hot)" : eng.Warm ? HF + $": ignite within {eng.CoolIn:0}s to keep the engine hot" : HF + ": ignite the engine";
            else if (atEngine && eng.State == EngineState.Idle && eng.QueueFull && eng.Count > 0) Hint = $"Smelting queue full ({eng.queue.Count}/{GameState.QueueCap + EngineTree.QueueBonus}): ignite when a batch finishes ({eng.queue[0].Left:0}s)";
            else if (forge) Hint = $"Hold E: collect charges ({forge.Catalysts})";
            else if (chargeDrill) Hint = "Hold E: take the charge this drill found";
            else if (jam) Hint = jam.FeedsMachine ? $"Belts can't feed machines or the engine: put an inserter ({Quick.KeyFor(BKind.Inserter)}) between.   Hold E: take ore" : "Hold E: take ore off the jammed belt";
            else if (drill) Hint = $"Hold E: empty drill ({drill.buffer.Count})";
            else if (dep && !Tutorial.CanMine) Hint = "Hand mining opens after your first burn";
            else if (dep) Hint = Full ? "Stack full: carry it to the engine" : $"Hold E: mine {Ore.Name(dep.type).ToLower()}" + (Tech.Unlocked[(int)BKind.Drill] ? $"   ({(dep.Big ? "big drill" : "drill")} [{Quick.KeyFor(dep.Big ? BKind.BigDrill : BKind.Drill)}] here: {dep.PerMinute(dep.Big ? Tune.BigDrillMult : 1f):0}/min)" : "");
            else if (Deposit.NearestFrozen(p, 2.2f)) Hint = "This vein is frozen: E can't mine it until the heat reaches it";
            else if (Full) Hint = "Stack full: carry it to the engine";
            else if (GameState.Stock[(int)BKind.Arm] > 0 && ComboArm.All.Count == 0) Hint = $"You have a combo arm: press {Quick.KeyFor(BKind.Arm)} and place it right against the engine";
            else if (GameState.Stock[(int)BKind.Rack] > 0 && Rack.All.Count == 0) Hint = $"You have a stoking rack: press {Quick.KeyFor(BKind.Rack)} and place it next to the engine";
            else if (Tech.Active == null && Tech.AnyAffordable()) Hint = Lab.Working > 0 ? "Parts for research are ready (you or the labs): press T" : "You carry the parts for research: press T";
            else Hint = "";

            if (eLatch) { if (!In.Held(K.Interact)) eLatch = false; mineProgress = 0; actT = 0; return; }
            if (!In.Held(K.Interact)) { mineProgress = 0; actT = 0; return; }
            actT += Time.deltaTime;

            if (sealHere && Fight.CanBreach)
            {
                mineProgress = actT / Fight.BreachHold;
                if (actT >= Fight.BreachHold) { actT = 0; mineProgress = 0; Fight.StartBreach(sideHere); }
                return;
            }
            if (pile)
            {
                if (actT >= Tune.PickupInterval * 0.3f) { actT = 0; Add(pile.TakeOne()); Sfx.Klink(1f + 0.02f * pile.ore.Count, false); Tutorial.Ev("pickup"); }
                return;
            }
            if (chest)
            {
                if (actT >= Tune.PickupInterval * 0.5f) { actT = 0; for (int k = 0; k < 4; k++) { int j = carry.FindLastIndex(x => chest.Accepts(x)); if (j < 0) break; chest.Take(carry[j], chest.origin); RemoveAt(j); } }
                return;
            }
            if (takeOut)
            {
                if (actT >= Tune.PickupInterval * 0.5f) { actT = 0; Add(eng.output[0]); eng.output.RemoveAt(0); Tutorial.Ev("bars_taken"); }
                return;
            }
            if (atEngine && oreIdx >= 0)
            {
                if (actT >= Tune.HandFeedInterval) { actT = 0; var fed = carry[oreIdx]; if (eng.HandFeed(fed)) { RemoveAt(oreIdx); Tutorial.Ev("hand_in", fed.ToString()); } }
                return;
            }
            if (forge)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; int got = forge.Collect(); GameState.Catalysts += got; if (got > 0) Telemetry.Log("charge_found", "source", "forge", "n", got); }
                return;
            }
            if (chargeDrill)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; int got = chargeDrill.TakeCharges(); GameState.Catalysts += got; Telemetry.Log("charge_collected", "source", "drill", "n", got); }
                return;
            }
            if (jam)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Add(jam.TakeFront()); }
                return;
            }
            if (drill)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Add(drill.buffer.Dequeue()); }
                return;
            }
            if (dep && !Full && Tutorial.CanMine) // tutorial: hand mining opens with the first ship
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
                    for (int g = 0; g < got; g++) { Add(dep.type); Tutorial.Ev("mined", dep.type.ToString()); }
                    IsoCamera.Kick(got > 1 ? 0.14f : 0.08f); Sfx.Pick();
                    Telemetry.HandMined++;
                    // v6.4: a rare find. Aurite veins hide them more often.
                    if (Random.value < (dep.type == OreType.Aurite ? Tune.ChargeAuriteOdds : Tune.ChargeHandOdds))
                    {
                        GameState.Catalysts++;
                        eng?.Flash?.Invoke("YOU FOUND A CHARGE  (C at the engine)", new Color(0.8f, 0.45f, 1f));
                        IsoCamera.Kick(0.2f);
                        Telemetry.Log("charge_found", "source", "hand", "vein", dep.type.ToString());
                    }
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

        public void Add(OreType t)
        {
            carry.Add(t);
            var c = Prim.Shape(PrimitiveType.Cube, "Carried", backpack, new Vector3(0.5f, 0.5f, 1f), Vector3.zero, Ore.Color(t));
            int i = stack.Count;
            c.transform.localPosition = StackPos(i);
            c.SetActive(i < 18);
            stack.Add(c);
        }

        static Vector3 StackPos(int j) => new Vector3((j % 3 - 1) * 0.52f, 0.6f + 0.52f * (j / 3), 0f);

        public void RemoveAt(int i)
        {
            carry.RemoveAt(i);
            Destroy(stack[i]);
            stack.RemoveAt(i);
            for (int j = 0; j < stack.Count; j++) { stack[j].transform.localPosition = StackPos(j); stack[j].SetActive(j < 18); }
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
            Destroy(stack[stack.Count - 1]);
            stack.RemoveAt(stack.Count - 1);
        }
    }
}
