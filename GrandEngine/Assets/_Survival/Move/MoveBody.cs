using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // The rules on one mover (player, tall walker, box): plugged into its Walker as Rules. Reads the loose snow under the feet,
    // the ground kind, the slope along the way and the fall line; sets the speed to reach, how fast, stamina; packs the path.
    public sealed class MoveBody : MonoBehaviour, IWalkRules, IStamina
    {
        public MoveSettings Settings;
        public MoverSpec Spec;
        public MovePack Pack;
        public SnowPrints Prints; // S0-MOVE-3: draws the trench as a cut (fine layer); optional
        [System.NonSerialized] public bool FootPrintsOnly; // HARD-1 C10 (Night1): no drawn trench under the body; the feet press their own prints
        public GroundData Data;
        public int Id;
        public System.Func<float> Clock; // game time for the packing (the rig's)

        [Header("Read only")]
        public float Stamina = 100f;
        public bool Exhausted;
        public float Plough; // S0-MOVE-4: 0 stepping over .. 1 ploughing through the snow (for ANIM's gait too)
        public float Loose, Packed, Ratio, Effort, SlopeDeg, FallDeg, SpeedShare, Sunk, SinkShare = 1f;
        public float SnowShare = 1f, WindShare = 1f, LoadShare = 1f, Headwind, WadeShare = 1f;
        /// <summary>PLAY-FIX-4: how the snow holds him with all of its loss (SnowShare at a loss share of 1): a dive's length reads this, so it stays as it was</summary>
        public float SnowHold { get; private set; } = 1f;
        public bool WindNoRun, LoadNoRun; // MOVE-LOAD: the run cutoffs, held until the wind or the load drops back (hysteresis) // MOVE-LOAD: the three factors (the HUD)
        public GroundKind Kind;
        public bool Snowshoes, SnowshoesHelp; // PLAY-1 bench key G: on, and helping on this slope
        public float GearKPa, TrackMul = 1f; // FOREST-ITEMS-A: what he wears on his feet: its ground pressure (0 = none: he sinks as today) and how much wider a trail it packs
        public bool OnIce, Refused, Scramble, Sliding, Sprinting, Hands; // PLAY-1: Hands = on hands on steep rock or loose snow
        public float StaminaSpent; // since the last reset (the checks)

        public void ResetStamina() { lastY = float.NaN; Stamina = Settings ? Settings.stamina.max : 100f; Exhausted = false; StaminaSpent = 0f; workHold = 0f; refillWait = 0f; Top = Stamina; }

        // ---- STAM-1: IStamina ----
        public float Top = 100f;          // the most it refills to now (the cold's cap)
        public bool NearFire;             // the refill runs faster (read only)
        float fallTop = float.NaN, fallGround = float.NaN; Vector3 fallLastP = new Vector3(float.NaN, 0f, 0f);
        /* FALL-1: a drop landed: the drop, m; the loose snow under the landing, m; the hurt by the fall rules */
        public event System.Action<float, float, float> Fell; public float LastDropM { get; private set; } public float LastFallHurt { get; private set; } public int Falls { get; private set; } /// <summary>falls the water took (the gate reads it)</summary>
        public int WaterFalls { get; private set; }
        float workHold, warmth = 100f, refillWait, lastY = float.NaN; // STAM-2: the refill delay left
        float IStamina.Value => Stamina;
        float IStamina.Max => Settings ? Settings.stamina.max : 100f;
        float IStamina.Top => Top;
        bool IStamina.Exhausted => Exhausted;
        public float SlopeCost(float deg) => Settings && Spec != null ? MoveRules.SlopeCost(Settings.stamina, Settings.slope, Spec, deg / Stretch) : 0f;
        // SLOPE-50: the player's slope rules read the angle divided by this (1 = the old rules; other movers always 1)
        public float Stretch => Settings && Spec != null && Spec == Settings.player && Settings.slope.walkCapDeg > 0f && Spec.refuseUpDeg > 1f ? Settings.slope.walkCapDeg / Spec.refuseUpDeg : 1f;
        public void Swing(float seconds)
        {
            if (!Settings || Spec == null || !Spec.usesStamina) return;
            float before = Stamina; Stamina = Mathf.Max(0f, Stamina - Settings.stamina.swingCost); StaminaSpent += before - Stamina;
            if (Stamina <= 0f) Exhausted = true;
            workHold = Mathf.Max(workHold, seconds); refillWait = Settings.stamina.refillDelayS; // STAM-2: the delay runs from the swing's end (workHold keeps it set)
        }
        public float SwingTimeMul => Exhausted && Settings ? Mathf.Max(1f, Settings.stamina.exhaustedSwingTimeMul) : 1f;
        public float Warmth { set => warmth = value; }

        // WATER-1: what the slope rules read. Deep open water beside him is the water's top, not the bed: flat ice by a hole is flat (it read as a
        // steep fall 1 m from the edge, and he slid in), and the way up from the water's edge is no climb from the bed. Never higher than his feet: from a hollow lower than the lake its top read as a wall (seed 2). Shallow water: the bed, as before
        Walker slopeW; System.Func<float, float, float> slopeH;
        float SlopeAt(float x, float z)
        {
            float y = slopeW.SupportHeight(x, z); if (!slopeW.CanSwim || !(slopeW.Ground is IWaterGround g)) return y;
            float d = g.WaterDepth(x, z), knee = WaterSettings.Live.knee * slopeW.Settings.height; if (d <= knee * 0.5f || !g.WaterLevel(x, z, out float l)) return y;
            return Mathf.Lerp(y, Mathf.Max(y, Mathf.Min(l, slopeW.transform.position.y)), Mathf.InverseLerp(knee * 0.5f, knee, d));
        }

        public void Step(Walker w, Vector3 wantDir, bool sprintAsked, float dt, ref WalkStep st)
        {
            if (!Settings || Data == null || Spec == null) return;
            var gs = Settings.ground; var ss = Settings.slope; var p = w.transform.position;
            FallStep(w, p);
            if (w.Swimming)
            {   // WATER-1: he floats: no slope, snow, prints or fall under him; the walker gives the swim's own speed. Step A: stamina stands still
                fallTop = fallGround = float.NaN; lastY = p.y; Loose = Packed = Ratio = Plough = Effort = SlopeDeg = FallDeg = Sunk = 0f; workHold = Mathf.Max(0f, workHold - dt);
                Refused = Scramble = Sliding = Sprinting = Hands = OnIce = false; st.Sprinting = false; w.SnowHere = 0f; w.MoveNote = "swimming"; return;
            }
            bool wading = w.CanSwim && w.Settings != null && w.WaterHere > w.Settings.wadeFreeDepth, deepWade = wading && w.WaterHere > WaterSettings.Live.knee * w.Settings.height;
            Data.Nearest(p.x, p.z, out int i, out int j); Kind = Data.KindAt(i, j);
            // slope along the asked-for way (or the way we already go)
            var dir = wantDir.sqrMagnitude > 0.01f ? wantDir.normalized : (w.FlatVelocity.sqrMagnitude > 0.01f ? w.FlatVelocity.normalized : w.transform.forward);
            // the snow you push into is where the next step goes, past the track you are pressing now (your own pass this moment
            // does not help you: breaking trail is wading the untouched snow ahead); standing, it is the snow where you stand
            bool going = wantDir.sqrMagnitude > 0.01f || w.FlatVelocity.sqrMagnitude > 0.01f;
            float lead = Spec.radius * Spec.trackShare + gs.stepAhead;
            float here, next;
            if (gs.footprintRead) // S0-MOVE-4: the average under the footprint, so brushing a trench wall costs only the share in it
            {
                here = FootLoose(p, dir);
                next = going ? FootLoose(p + dir * lead, dir) : here;
            }
            else
            {
                here = Pack != null ? Pack.LooseDepth(p.x, p.z) : Data.SnowDepth(p.x, p.z);
                next = !going ? here : Pack != null ? Pack.LooseDepth(p.x + dir.x * lead, p.z + dir.z * lead) : Data.SnowDepth(p.x + dir.x * lead, p.z + dir.z * lead);
            }
            SinkShare = GearKPa > 0f ? MoveRules.SinkShare(Settings.bearing, GearKPa) : MoveRules.SinkShare(Settings.bearing, Spec); w.SinkShare = SinkShare;
            Loose = Mathf.Max(here, next) * SinkShare; // what the body pushes through: all of it for walkers and wheels, a skin for a sledge
            if (wading) Loose = 0f; // WATER-1: in open water only the water slows him, not snow read off the ice beside it
            Packed = Pack != null ? Pack.PackedDepth(p.x, p.z) : 0f;
            Ratio = Loose / Mathf.Max(0.05f, Spec.leg);
            var c0 = Settings.climb; SnowshoesHelp = Snowshoes && c0 != null && Mathf.Abs(SlopeDeg) <= c0.snowshoeSlopeMaxDeg; // PLAY-1 bench: SlopeDeg of the last step
            bool isPlayer = Spec == Settings.player;
            var g = MoveRules.Ground(gs, Spec, SnowshoesHelp ? Loose * c0.snowshoeDepthMul : Loose, Kind, isPlayer ? gs.snowLossShare : 1f); OnIce = g.Ice; Plough = g.Plough;
            // heights are what the feet stand on: the firm support when the walker sinks (a drift edge is not a slope), else the surface
            slopeW = w; System.Func<float, float, float> H = slopeH ??= SlopeAt;
            float ahead = H(p.x + dir.x * ss.probe, p.z + dir.z * ss.probe), behind = H(p.x - dir.x * ss.probe, p.z - dir.z * ss.probe);
            SlopeDeg = Mathf.Atan2(ahead - behind, 2f * ss.probe) * Mathf.Rad2Deg;
            // PLAY-1: refuse and hands read the steeper of the centred and the forward probe (the centred one straddles a slope's
            // foot: it read 41 deg at the foot of a 60 ramp, so the controller stopped you there, not the rules)
            float steep = Mathf.Max(SlopeDeg, Mathf.Atan2(ahead - H(p.x, p.z), ss.probe) * Mathf.Rad2Deg);
            float k = Stretch; MoveRules.Slope(ss, Spec, steep / k, out float slopeSpeed, out float slopeEffort, out Refused, out Scramble);
            var cl = Settings.climb;
            if (isPlayer && ss.walkCapDeg > 0f) { float lim = Mathf.Max(ss.walkCapDeg, cl.handsToDeg) + 5f; if (w.MinSlopeLimitDeg != lim) { w.MinSlopeLimitDeg = lim; w.ApplyBody(); } } // the controller follows the live hands top
            bool handsGround = isPlayer && (Loose >= gs.bareUnder ? Kind != GroundKind.Ice : Kind == GroundKind.Rock);
            Hands = MoveRules.Hands(cl, steep, handsGround, Spec.walkSpeed, out float handsShare, out bool handsRefused);
            if (Hands) { Refused = false; Scramble = false; slopeSpeed = MoveRules.HandsMapShare(handsShare, steep); slopeEffort = 1f; } // ANIM-2e: the share is along the slope, the walker's speed is over the map
            else if (handsRefused) { Refused = true; Scramble = false; slopeSpeed = 0f; }
            // STEP-OVER-1: where the climb begins above 42 deg, he walks loose snow and rock up to there at the scramble's speed (packed snow and ice as before)
            if (handsGround && !Hands && !handsRefused && steep >= 42f && steep < cl.handsFromDeg)
            {
                Refused = false;
                Scramble = true;
                slopeSpeed = ss.scrambleSpeed;
            }
            if (deepWade) { Refused = Hands = Scramble = false; slopeSpeed = slopeEffort = 1f; } // WATER-1: past the knee the water bears him: a steep bed does not hold him fast
            if (isPlayer && Exhausted && steep > 10f) slopeSpeed *= cl.exhaustedUpShare;

            // MOVE-LOAD: the wind along the way you go and what you carry multiply with the snow
            var wl = Settings.windLoad; float kg = w.CarriedKg;
            // BIOME-1 wade: open water slows like deep snow (the walker's wade numbers); no run in it past the free depth
            WadeShare = w.WaterHere > 0f && w.Settings != null ? Walker.SnowSlow(w.WaterHere, w.Settings.wadeFreeDepth, w.Settings.wadeDeepDepth, w.Settings.wadeFactor) : 1f;
            Headwind = MoveRules.Headwind(w.Wind, dir); SnowShare = g.Speed * WadeShare; SnowHold = g.SpeedAll * WadeShare; WindShare = MoveRules.WindShare(wl, Headwind); LoadShare = MoveRules.LoadShare(wl, kg); if (isPlayer) LoadShare = MoveRules.Less(LoadShare, wl.lossShare); // PLAY-FIX-4
            float share = MoveRules.Combine(wl, SnowShare, WindShare, LoadShare);
            w.MoveNote = $"snow x{SnowShare:0.00}  wind x{WindShare:0.00}  load x{LoadShare:0.00}";
            WindNoRun = MoveRules.Blocked(WindNoRun, Headwind, wl.noRunHeadwindMs, wl.runBackHeadwindMs, true);
            LoadNoRun = MoveRules.Blocked(LoadNoRun, kg, wl.noRunKg, wl.runBackKg, false);
            bool wantsSprint = sprintAsked && Spec.canSprint && g.CanRun && WadeShare > 0.99f && !Exhausted && !Scramble && !Hands && !Refused && !WindNoRun && !LoadNoRun; // PLAY-1: no run (zoom, drain) on hands or refused
            float top = (wantsSprint ? Spec.sprintSpeed : Spec.walkSpeed) * (isPlayer ? cl.walkSpeedMul : 1f) * share * slopeSpeed * (Exhausted ? Settings.stamina.exhaustedSpeed : 1f) * w.TestSpeedX;
            if (w.TestTopSpeed > 0f) top = Mathf.Min(top, w.TestTopSpeed); // WALK-15 gate cap (test only)
            var target = wantDir * top;
            if (Refused) // no way up: keep only the part of the move across the slope
            {
                float q = ss.probe; var n = new Vector3(H(p.x - q, p.z) - H(p.x + q, p.z), 2f * q, H(p.x, p.z - q) - H(p.x, p.z + q)).normalized; var up = -new Vector3(n.x, 0f, n.z); if (up.sqrMagnitude > 1e-6f) { up.Normalize(); float u = Vector3.Dot(target, up); if (u > 0f) target -= up * u; }
            }

            // the fall line: slide when it is too steep for this ground
            float fp = ss.fallProbe;
            var nn = new Vector3(H(p.x - fp, p.z) - H(p.x + fp, p.z), 2f * fp, H(p.x, p.z - fp) - H(p.x, p.z + fp)).normalized; FallDeg = Mathf.Acos(Mathf.Clamp01(nn.y)) * Mathf.Rad2Deg;
            float slideFrom = MoveRules.SlideFrom(ss, Kind, Loose, gs.bareUnder);
            if (!(Kind == GroundKind.Ice && Loose < gs.bareUnder)) slideFrom *= k;
            // SLOPE-50b (director 12-16): snow = walkable, so on snow the slide starts at the walk cap itself (deep loose snow holds longer still)
            if (k != 1f && Loose >= gs.bareUnder) slideFrom = Mathf.Max(slideFrom, ss.walkCapDeg + ss.slideHoldPer10cm * Loose * 10f);
            if (handsGround && cl.handsFromDeg > 0f) slideFrom = Mathf.Max(slideFrom, cl.handsToDeg); // PLAY-1: hands hold you up to the hands top
            Sliding = FallDeg >= slideFrom && w.Grounded && !deepWade;
            float rate;
            if (Sliding)
            {
                var down = new Vector3(nn.x, 0f, nn.z).normalized;
                float sv = Mathf.Min(ss.slideTop, Vector3.Dot(w.FlatVelocity, down) + ss.slideAccel * Mathf.Sin(FallDeg * Mathf.Deg2Rad) * 1.5f);
                target = down * Mathf.Max(sv, 0.5f) + target * ss.slideControl;
                rate = ss.slideAccel * Mathf.Sin(FallDeg * Mathf.Deg2Rad);
            }
            else
            {
                float accel = g.Ice ? gs.iceAccelTime : g.Deep ? gs.deepAccelTime : gs.accelTime;
                bool stopping = target.sqrMagnitude < w.FlatVelocity.sqrMagnitude * 0.5f;
                if (g.Ice && stopping) accel = gs.iceStopTime;
                rate = Mathf.Max(Spec.walkSpeed, Spec.sprintSpeed) * w.TestSpeedX / Mathf.Max(0.02f, accel);
            }
            st.Target = target; st.Rate = rate; st.Sprinting = wantsSprint && wantDir.sqrMagnitude > 0.01f;
            if (g.Ice) st.TurnDeg = gs.iceTurnDeg;
            Sprinting = st.Sprinting;

            // effort: by ground and slope, scaled by how much of the way we are actually moving; standing = rest
            float speedNow = w.FlatVelocity.magnitude, nominal = Mathf.Max(0.05f, Spec.walkSpeed * share * slopeSpeed);
            bool moving = speedNow > (Hands ? 0.05f : 0.15f) && !Sliding; // ANIM-2e: on his hands at 47 deg and over he goes under 0.15 m/s over the map
            // STAM-1: the walk's effort pays by the metre; the run pays by the second on top (Effort keeps the x3 for the HUD and the gait)
            float walkEffort = moving ? g.Effort * slopeEffort * Mathf.Clamp(speedNow / nominal, 0.3f, 1f) : 0f;
            Effort = walkEffort * (Sprinting ? Settings.stamina.sprintEffort : 1f);
            if (Sliding) Effort = 0.5f;
            SpeedShare = share * slopeSpeed;
            if (Spec.usesStamina)
            {
                var sr = Settings.stamina; float before = Stamina;
                Top = sr.max * MoveRules.TopShare(sr, warmth);
                NearFire = w.Env.Fed && w.Env.HeatC >= sr.fireRefillFromC;
                // PLAY-1: the height cost, for metres actually gained. A ratchet: the mark follows you down at once, and only a rise of
                // 5 cm over it is charged, so standing still or crossing level (controller and snow jitter) costs nothing and refills
                if (float.IsNaN(lastY) || Mathf.Abs(p.y - lastY) > 2f || Sliding || !w.Grounded) lastY = p.y; // a teleport or a slide is not a climb
                float climb = 0f;
                if (p.y < lastY) lastY = p.y;
                else if (p.y > lastY + 0.05f) { climb = MoveRules.ClimbCost(cl, p.y - lastY, steep, Hands); lastY = p.y; }
                if (!Hands && moving && w.Grounded && speedNow > 0.01f) { var dn = new Vector3(nn.x, 0f, nn.z); if (dn.sqrMagnitude > 1e-6f) climb += MoveRules.HandsOffUpCost(cl, speedNow * dt, FallDeg, Vector3.Dot(w.FlatVelocity / speedNow, dn.normalized), handsGround); } // ANIM-2e: down and across on hands ground
                float refillMul = Hands && !moving ? cl.handsRestRegen : 1f; // holding still on hands refills at a share
                Stamina = MoveRules.StaminaStep(sr, Stamina, Top, walkEffort, moving, Sprinting && moving, speedNow * dt, kg, workHold > 0f, NearFire, dt, ref Exhausted, ref refillWait, climb, refillMul);
                workHold = Mathf.Max(0f, workHold - dt);
                if (Stamina < before) StaminaSpent += before - Stamina;
            }
            w.SnowHere = Loose; w.SpeedFactor = SpeedShare; Sunk = w.SunkDepth;

            // pack the path under us
            if (Pack != null && speedNow > 0.05f && w.Grounded) // an exhausted crawl in thigh snow is ~0.1 m/s and still packs
                Pack.Pass(Settings.pack, Id, p.x, p.z, Spec.radius * Spec.trackShare * TrackMul, Clock != null ? Clock() : Time.time, SinkShare);
            // the drawn cut: down to where the body stands, as wide as the packed track
            if (Prints && Prints.Data != null && w.Grounded && speedNow > 0.05f && !FootPrintsOnly)
                Prints.PressDisc(p.x, p.z, Spec.radius * Spec.trackShare * TrackMul, w.SupportHeight(p.x, p.z));
        }

        // ---- S0-MOVE-4: the loose snow under a footprint ----
        public const int FootAcross = 7, FootAlong = 3;
        // the average loose snow over the footprint centred at c, facing f (FootAcross x FootAlong points over the feet's width and length)
        public float FootLoose(Vector3 c, Vector3 f)
        {
            f.y = 0f; if (f.sqrMagnitude < 1e-6f) f = Vector3.forward; f.Normalize();
            var side = new Vector3(f.z, 0f, -f.x);
            float hw = Spec.FootHalfWidth, hl = Spec.FootHalfLength, sum = 0f;
            for (int a = 0; a < FootAlong; a++) for (int k = 0; k < FootAcross; k++)
            {
                float u = (k / (FootAcross - 1f) * 2f - 1f) * hw, v = (a / (FootAlong - 1f) * 2f - 1f) * hl;
                sum += LooseUnder(c.x + side.x * u + f.x * v, c.z + side.z * u + f.z * v);
            }
            return sum / (FootAcross * FootAlong);
        }

        // the loose snow at one point of a footprint. The 0.5 m grid alone blurs a trail's edge over a whole cell (a point 10 cm
        // off a trail's centre already read 20% of the deep snow beside it). Where the fine layer (0.1 m) knows the ground was
        // trodden, the point reads the trail: the loose snow of the packed grid points around it. Where it was not, the point
        // reads the snow as if no trail were there (each grid point's loose snow plus what packing took from it), so the wall
        // starts where it is drawn.
        /* FALL-1: the highest point since the feet left the ground; on landing the drop goes out through Fell. A teleport (3 m in a
           frame) or a dive or a climb (MoveAct busy) is not a fall */
        int heldSeen;
        void FallStep(Walker w, Vector3 p)
        {
            bool jump = !float.IsNaN(fallLastP.x) && (p - fallLastP).sqrMagnitude > 9f; fallLastP = p;
            bool hung = w.HeldFrames != heldSeen; heldSeen = w.HeldFrames;
            if (jump || MoveAct.Busy || hung /* he hangs on an edge: a let-go falls from there, not from the top of the jump */) { fallTop = fallGround = float.NaN; return; }
            // FALL-1b (Coder 2's gate: a 2 m floor read 1.85): the drop starts at the last height he stood at, not at his first frame in the
            // air (the walker's push down onto the ground has already taken him ~0.12 m lower by then)
            if (!w.Grounded) { float top0 = float.IsNaN(fallGround) ? p.y : Mathf.Max(p.y, fallGround); fallTop = float.IsNaN(fallTop) ? top0 : Mathf.Max(fallTop, p.y); return; }
            fallGround = p.y;
            if (float.IsNaN(fallTop)) return;
            // WATER-1: water deeper than his waist takes the fall: no landing, no hurt (he fell 4 m to the bed off thin ice)
            // only when he is in it: what stands over the water, or the ice's own top, is hard ground (Checker, note 4)
            if (w.CanSwim && (w.Swimming || w.Ground is IWaterGround wg && wg.WaterDepth(p.x, p.z) > WaterSettings.Live.waist * w.Settings.height && wg.WaterLevel(p.x, p.z, out float top1) && p.y < top1 - 0.05f)) { fallTop = float.NaN; WaterFalls++; return; }
            float drop = fallTop - p.y; fallTop = float.NaN; if (drop < 0.5f || Settings == null) return;
            float loose = LooseUnder(p.x, p.z), hurt = Settings.fall.Hurt(drop, loose);
            LastDropM = drop; LastFallHurt = hurt; Falls++; Fell?.Invoke(drop, loose, hurt);
        }
        public float LooseUnder(float x, float z)
        {
            if (Pack == null) return Data.SnowDepth(x, z);
            var g = Pack.Ground;
            if (!Prints || Prints.Data == null || !g.NearestPoint(x, z, out int ni, out int nj)) return Pack.LooseDepth(x, z);
            float cell = g.PointCell; var at = g.PointPosition(ni, nj);
            int i0 = x < at.x ? ni - 1 : ni, j0 = z < at.y ? nj - 1 : nj;
            var o = g.PointPosition(i0, j0);
            float tx = Mathf.Clamp01((x - o.x) / cell), tz = Mathf.Clamp01((z - o.y) / cell);
            bool trodden = Prints.PressDepth(x, z) > TroddenOver;
            float sum = 0f, wsum = 0f, untouched = 0f, inv = 1f / Mathf.Max(0.05f, Settings.pack.density);
            for (int dj = 0; dj <= 1; dj++) for (int di = 0; di <= 1; di++)
            {
                float wgt = (di == 0 ? 1f - tx : tx) * (dj == 0 ? 1f - tz : tz);
                // CRUSTWALK: only packing by walking is a trail; the generated crust is firm ground (not trodden-down loose snow)
                float loose = g.PointLoose(i0 + di, j0 + dj), packed = g.PointPressed(i0 + di, j0 + dj);
                untouched += wgt * (loose + packed * inv);
                if (packed > 0.001f) { sum += wgt * loose; wsum += wgt; }
            }
            if (!trodden) return untouched;
            return wsum > 1e-4f ? sum / wsum : Pack.LooseDepth(x, z); // trodden but not packed on the grid (a print only): the grid as it is
        }
        const float TroddenOver = 0.01f; // a fine point pressed deeper than this is trail
    }
}
