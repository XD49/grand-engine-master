using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild co-op +3 (the engine split): the engine's local half. It runs on the player's PC at frame rate:
    //  - the rev game: the gas, the needle (Rev), the release and its grade (gear-shift window), the bog after a short shift
    //  - the tells: core glow and light, the intake rims, the sockets, the rumble, the relic's heat
    //  - the show: the beam after a ship, ember shards, flying bars, the shift kicks and fire bursts
    // It reads the sim engine (EngineCore) and sends its results as commands (Cmds.Shift: the grade and the rev at the release).
    // It never writes the sim. The sim tells it what happened through the engine's events (Ignited, ShiftLanded, Shipped, RunEnded,
    // BarMade). Later a client runs this same view against the host's engine.
    public class EngineView : View
    {
        public EngineCore E => ((EngineDock)b).E; // plain-data base: the view's building is the engine's dock
        public override bool Always => true; // C1-3 part 3: the rev game lives here, so the central pass never skips it

        // ---- the look (made by EngineCore.Make and its relic/outline builders) ----
        public Material coreMat;
        public Light coreLight;
        public Transform core;
        public readonly List<Renderer> socketVis = new List<Renderer>();
        public BlastRing ring;
        public readonly Renderer[] rims = new Renderer[4];
        public Vector3 coreSize = EngineCore.CoreSize, fireAt;
        public RelicSide[] Relic;
        public EngineFire fire;
        int shownSides = -1, shownSockets = -1;

        // ---- the rev game ----
        public bool Revving { get; private set; }
        public float Rev { get; private set; }
        // true from the catch until the first Q of the burn: the needle sits at the heat's idle (never 0) and Q takes it from there
        public bool IdleHold { get; private set; }
        float revThr, bogT;
        public float Throttle => revThr;
        public float StepPop { get; private set; }
        public float ShiftPop { get; private set; }
        static float SpoolRevMult => Knobs.Get("spool_rev_mult", 1f);

        protected override void Build()
        {
            var e = E;
            e.Ignited += OnIgnited;
            e.ShiftLanded += OnShiftLanded;
            e.Shipped += OnShipped;
            e.RunEnded += OnRunEnded; e.Stalled += OnRunEnded;
            e.BarMade += OnBarMade;
        }

        // the gear the revs are in now: the sim's gear, plus a release still on its way to the sim
        int Gear => Mathf.Min(E.Gear + (Cmds.IsPending(CmdKind.Shift) ? 1 : 0), DraftOne.Gears);

        // v6.6 gear shift: hold the gas to rev, release inside the window to shift.
        // Rev Bench (2026-12-02): the revs are continuous like the lab's EN.x. Gas climbs from wherever the needle is now
        // (no reset), a shift drops it by the gear ratio and it climbs again while the gas is still held, off the gas it falls.
        public void BeginRev(bool quiet)
        {
            var e = E;
            if (e.State != EngineState.Burning || Revving) return;
            int cost = e.PushCostNow;
            if (e.Count < cost) { if (!quiet) e.Flash?.Invoke($"NEED {cost} FUEL TO PUSH", new Color(1f, 0.6f, 0.3f)); return; }
            Revving = true;
            EngineCore.RevStarted?.Invoke(e);
        }

        // the release: graded here (the player sees it at once), sent to the sim as one Shift command
        public void ReleaseRev()
        {
            if (!Revving) return;
            Revving = false;
            var e = E;
            if (e.State != EngineState.Burning) return;
            float rev = Rev;
            int r = Tune.Grade(rev, e.WinCenter, e.WinHalf, e.WinHalf * EngineTree.PerfectFrac);
            Telemetry.Log("shift", "result", Tune.ShiftName[r], "rev", rev, "win_lo", e.WinLo, "win_hi", e.WinHi, "heat", e.Heat, "in_red", e.InRed);
            EngineCore.RevGraded?.Invoke(e, r, rev);
            GearDropRev(r);
            if (DraftOne.On) ShiftSounds.Shift(r); // Draft 1: the shift sounds on the release, like the lab
            Cmds.Shift(r, rev); // the sim lands it now, or at the spool end if a spool is still running
        }

        // Draft 1 left-hand keys: let go of the gas (Q) without shifting (E). Nothing is spent; the revs fall back.
        public void CancelRev()
        {
            if (!Revving) return;
            Revving = false; // the revs fall back from here (no snap to zero)
            Telemetry.Log("rev_cancel");
        }

        // lab resolveShift: rpm x gearDrop into the next gear; in top gear x 0.8
        void GearDropRev(int r)
        {
            int gear = Gear; // the gear being left
            if (gear >= DraftOne.Gears) Rev = Mathf.Max(0f, Rev * 0.8f);
            else { var p = EngineCore.RevPreset; float rpm = p.idle + Rev * (p.red - p.idle); Rev = Mathf.Max(0f, (rpm * DraftOne.GearDrop - p.idle) / (p.red - p.idle)); }
            if (r == 0) bogT = Knobs.Get("rev_bog_s", 0.35f);
        }

        protected override void Draw(float dt)
        {
            if (beamAt >= 0f && Time.time >= beamAt) FireBeam();
            StepPop = Mathf.MoveTowards(StepPop, 0, dt * 2.5f);
            ShiftPop = Mathf.MoveTowards(ShiftPop, 0, dt * 1.2f);
            Tail();
        }

        // The needle moves in Update, as it did in EngineCore.Update before the split: in LateUpdate the keys (and the bot)
        // read a needle one frame old and every release lands a frame late (the split's first check: 6 over-revs, not ~1).
        void Update()
        {
            var e = E; if (e == null) return;
            float dt = Time.deltaTime;
            if (e.State == EngineState.Burning)
            {
                // Playtest 1 item 7: the lab's natural curve (studio.html soundTick): the needle climbs fast, then slows toward redline.
                // Every frame of the burn (lab: EN.x is continuous): on the gas it climbs, off it falls.
                bool gas = Revving;
                if (IdleHold && !gas) Rev = e.HeatRevRaw(e.Heat); // playtest 3 + A1: the needle sits on the heat's rpm (0 when cold) and follows it down
                else
                {
                    IdleHold = false;
                    revThr += ((gas ? 1f : 0f) - revThr) * Mathf.Min(1f, dt * 9f / DraftOne.Weight);
                    if (bogT > 0f) bogT -= dt;
                    int gear = Gear; // mid-spool (or with a shift queued) the rev is already in the next gear
                    float up = DraftOne.RevSpeed * RevCurve.K * RevCurve.Torque(Rev) * revThr / (1f + DraftOne.GearSlow * (gear - 1)) * (e.Spooling ? SpoolRevMult : 1f) * (bogT > 0f ? 0.35f : 1f);
                    float down = (1f - revThr) * (0.35f + 1.1f * Rev) * 0.9f / DraftOne.Weight;
                    Rev = Mathf.Max(Mathf.Min(0f, Rev), Rev + (up - down) * dt); // A1: from below the idle mark it climbs, never drops further
                    if (Rev >= 1f) { Rev = 1f; if (gas) ReleaseRev(); }
                    // A1: off the gas the revs fall back onto the heat's rpm and ride it down as it cools (to 0 at heat 0)
                    if (!gas && EngineCore.IdleRpm > 0f && !e.Spooling && Rev <= e.HeatRevRaw(e.Heat)) { IdleHold = true; Rev = e.HeatRevRaw(e.Heat); }
                }
            }
        }

        // ---- what the sim tells us ----
        void OnIgnited(EngineCore e)
        {
            ShiftSounds.ResetRun();
            Revving = false; IdleHold = EngineCore.IdleRpm > 0f;
            Rev = IdleHold ? e.HeatRevRaw(e.Heat) : EngineCore.CatchRev; // A1: no clamp, a cold start begins at 0 rpm
            revThr = 0.6f; bogT = 0f;
            IsoCamera.Kick(0.4f); Sfx.Ignite();
        }

        // the spool landed: each result feels different (sound, shake, fire). Chained shifts (UI rule 9): perfect 0.08, clean 0,
        // good shifts capped at 0.15 a second; a MISS (short or over-rev) stays big, outside the cap.
        void OnShiftLanded(EngineCore e, int sr)
        {
            ShiftPop = 1f; StepPop = 1f;
            if (!DraftOne.On) Sfx.Shift(sr, e.PerfectStreak);
            if (sr == 2) { GoodKick(0.08f); fire.Burst(8 + 2 * Mathf.Min(e.PerfectStreak, 8), new Color(1f, 0.85f, 0.3f)); }
            else if (sr == 1) { }
            else { IsoCamera.Kick(0.35f + 0.04f * e.Pushes); fire.Burst(6, new Color(1f, 0.25f, 0.15f)); }
        }

        void OnShipped(EngineCore e, int embers, bool flameOut)
        {
            ShiftSounds.ResetRun(); // Draft 1: shipping ends the combo and the perfect run
            if (beamAt >= 0f) FireBeam(); // a beam still waiting from the last ship goes now
            beamEmbers = embers;
            Sfx.Ship();
            beamAt = Time.time + Knobs.Get("ship_beam_delay_s", 1.6f);
            if (beamAt <= Time.time) FireBeam();
        }

        void OnRunEnded(EngineCore e) { Revving = false; IdleHold = false; Rev = 0f; }

        void OnBarMade(OreType bar)
        {
            var e = E;
            if (Layout.TraysOn && Layout.HasShelf) { var zs = e.ShelfZones(); BarDrop.Fountain(bar); BarDrop.Drop(bar, zs.Length > 0 ? zs[zs.Length - 1] : 1); } // spec: VFX fountain + the bar drops from its zone's mouth
            else BarFly(bar); // old trays (greybox_model 0 / no shelf): the old throw
            Sfx.Bar();
        }

        // ---- the beam: F camera v2, it fires ship_beam_delay_s after the ship (the spin-up beat) ----
        float beamAt = -1f; int beamEmbers;
        public float BeamIn => beamAt < 0f ? -1f : Mathf.Max(0f, beamAt - Time.time);
        void FireBeam()
        {
            beamAt = -1f;
            // on the grey box the beam rises from the Core (FireAt), where the B2 shot aims; elsewhere from the old south spot
            var root = Layout.Outline ? transform.TransformPoint(fireAt) : new Vector3(0, 18f, -EngineCore.R + 4f);
            if (beamEmbers > 0) EmberBurst(beamEmbers, root);
            beamEmbers = 0;
            var pod = Prim.Shape(PrimitiveType.Cube, "CargoPod", null, new Vector3(2f, 3f, 2f), root, new Color(0.91f, 0.87f, 0.78f));
            pod.AddComponent<Rise>();
        }

        // Ember shards fly out of the crown when you ship from the red.
        static void EmberBurst(int n, Vector3 at)
        {
            for (int i = 0; i < Mathf.Min(n, 24); i++)
            {
                var g = Prim.Shape(PrimitiveType.Sphere, "Ember", null, Vector3.one * 0.35f, at, new Color(1f, 0.45f, 0.1f), true);
                var m = Prim.Emissive(new Color(1f, 0.45f, 0.1f)); m.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.15f) * 3f);
                g.GetComponent<Renderer>().sharedMaterial = m;
                g.layer = Layers.Debris;
                var rb = g.AddComponent<Rigidbody>();
                rb.linearVelocity = Random.insideUnitSphere * 7f + Vector3.up * 10f;
                Object.Destroy(g, 4f);
            }
        }

        // v7.4 C: each smelted bar pops out of the south face and tumbles to the ground (show the scale).
        int flying;
        void BarFly(OreType bar)
        {
            if (flying > 40) return;
            var g = Prim.Shape(PrimitiveType.Cube, "BarFly", null, new Vector3(0.7f, 0.3f, 0.35f), new Vector3(Random.Range(-5f, 5f), 7f, -EngineCore.R + 0.5f), Ore.Color(bar), true);
            var m = Prim.Emissive(Ore.Color(bar)); m.SetColor("_EmissionColor", Ore.Color(bar) * 1.6f);
            g.GetComponent<Renderer>().sharedMaterial = m;
            g.layer = Layers.Debris;
            var rb = g.AddComponent<Rigidbody>();
            rb.linearVelocity = new Vector3(Random.Range(-2f, 2f), Random.Range(5f, 8f), Random.Range(-6f, -3.5f));
            rb.angularVelocity = Random.insideUnitSphere * 8f;
            flying++;
            g.AddComponent<FlyDone>().done = () => flying--;
            Object.Destroy(g, 2.6f);
        }
        class FlyDone : MonoBehaviour { public System.Action done; void OnDestroy() { done?.Invoke(); } }

        // good-shift shake budget: at most 0.15 in any second
        float kickWinT = -9f, kickWinSum;
        void GoodKick(float k)
        {
            if (Time.time - kickWinT > 1f) { kickWinT = Time.time; kickWinSum = 0f; }
            k = Mathf.Min(k, 0.15f - kickWinSum);
            if (k <= 0f) return;
            kickWinSum += k; IsoCamera.Kick(k);
        }

        // ---- the tells ----
        void Tail()
        {
            var e = E;
            if (EngineCore.SidesOpen != shownSides) { shownSides = EngineCore.SidesOpen; for (int i = 0; i < 4; i++) if (rims[i]) rims[i].sharedMaterial = Prim.Mat(EngineCore.SideColor(i)); }
            if (e.Sockets != shownSockets)
            {
                if (shownSockets >= 0 && e.Sockets > shownSockets) IsoCamera.Kick(0.15f); // a charge socketed
                shownSockets = e.Sockets;
                for (int i = 0; i < socketVis.Count; i++)
                    socketVis[i].sharedMaterial = Prim.Mat(i < e.Sockets ? new Color(0.8f, 0.35f, 1f) : new Color(0.15f, 0.12f, 0.18f));
            }
            bool running = e.Running;
            fire.SetTier(running ? e.FireTier : e.Smelting ? 1 : 0);
            ring.Show(e.Sockets > 0 && e.State != EngineState.Report, e.BlastRadius, running);

            // Tells: light, glow and shake follow the same honest ratio.
            float r = Mathf.Clamp(e.Tell, 0f, 1.2f);
            float flicker = running ? 1f + 0.08f * r * Mathf.Sin(Time.time * (6f + 30f * r)) : 1f;
            var hot = r < 0.6f
                ? Color.Lerp(new Color(0.7f, 0.1f, 0.02f), new Color(1f, 0.38f, 0.06f), r / 0.6f)
                : Color.Lerp(new Color(1f, 0.38f, 0.06f), new Color(1f, 0.9f, 0.7f), Mathf.Pow((r - 0.6f) / 0.45f, 1.5f));
            float glow = (running ? 0.25f + 3.2f * Mathf.Pow(r, 3f) : 0.04f + 0.8f * Mathf.Pow(r, 2f)) * flicker * (1f + 0.15f * GameState.Tolerance);
            coreMat.SetColor("_EmissionColor", hot * glow);
            coreLight.intensity = (running ? 1.5f + 25f * Mathf.Pow(r, 3f) : 0.3f) * flicker;
            coreLight.color = hot;
            // Playtest 1 item 12: the relic shows the heat on its stacks (bright) and pipes (a dull red until it runs hot)
            if (Relic != null) RelicBuild.SetHeat(hot * glow * 1.4f, hot * Mathf.Max(0f, glow - 0.2f) * 0.6f);
            if (running) IsoCamera.Rumble(0.03f + Mathf.Pow(Mathf.Max(0, r - 0.45f), 2f) * 1.1f); // item 12: a light rumble the whole burn, growing with heat
            core.localScale = coreSize * (1f + (running ? 0.03f * r * Mathf.Sin(Time.time * (10f + 40f * r)) : 0f) + 0.04f * StepPop);
        }
    }
}
