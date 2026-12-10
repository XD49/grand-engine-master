using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // The rules on one mover (player, tall walker, box): plugged into its Walker as Rules. Reads the loose snow under the feet,
    // the ground kind, the slope along the way and the fall line; sets the speed to reach, how fast, stamina; packs the path.
    public sealed class MoveBody : MonoBehaviour, IWalkRules
    {
        public MoveSettings Settings;
        public MoverSpec Spec;
        public MovePack Pack;
        public GroundData Data;
        public int Id;
        public System.Func<float> Clock; // game time for the packing (the rig's)

        [Header("Read only")]
        public float Stamina = 100f;
        public bool Exhausted;
        public float Loose, Packed, Ratio, Effort, SlopeDeg, FallDeg, SpeedShare;
        public GroundKind Kind;
        public bool OnIce, Refused, Scramble, Sliding, Sprinting;
        public float StaminaSpent; // since the last reset (the checks)

        public void ResetStamina() { Stamina = Settings ? Settings.stamina.max : 100f; Exhausted = false; StaminaSpent = 0f; }

        public void Step(Walker w, Vector3 wantDir, bool sprintAsked, float dt, ref WalkStep st)
        {
            if (!Settings || Data == null || Spec == null) return;
            var gs = Settings.ground; var ss = Settings.slope; var p = w.transform.position;
            Data.Nearest(p.x, p.z, out int i, out int j); Kind = Data.KindAt(i, j);
            Loose = Pack != null ? Pack.LooseDepth(p.x, p.z) : Data.SnowDepth(p.x, p.z);
            Packed = Pack != null ? Pack.PackedDepth(p.x, p.z) : 0f;
            Ratio = Loose / Mathf.Max(0.05f, Spec.leg);
            var g = MoveRules.Ground(gs, Spec, Loose, Kind); OnIce = g.Ice;

            // slope along the asked-for way (or the way we already go)
            var dir = wantDir.sqrMagnitude > 0.01f ? wantDir.normalized : (w.FlatVelocity.sqrMagnitude > 0.01f ? w.FlatVelocity.normalized : w.transform.forward);
            float ahead = Data.SurfaceHeight(p.x + dir.x * ss.probe, p.z + dir.z * ss.probe), behind = Data.SurfaceHeight(p.x - dir.x * ss.probe, p.z - dir.z * ss.probe);
            SlopeDeg = Mathf.Atan2(ahead - behind, 2f * ss.probe) * Mathf.Rad2Deg;
            MoveRules.Slope(ss, Spec, SlopeDeg, out float slopeSpeed, out float slopeEffort, out Refused, out Scramble);

            bool wantsSprint = sprintAsked && Spec.canSprint && g.CanRun && !Exhausted && !Scramble;
            float top = (wantsSprint ? Spec.sprintSpeed : Spec.walkSpeed) * g.Speed * slopeSpeed * (Exhausted ? Settings.stamina.exhaustedSpeed : 1f);
            var target = wantDir * top;
            if (Refused) // no way up: keep only the part of the move across the slope
            {
                var n = Data.SurfaceNormal(p.x, p.z); var up = -new Vector3(n.x, 0f, n.z); if (up.sqrMagnitude > 1e-6f) { up.Normalize(); float u = Vector3.Dot(target, up); if (u > 0f) target -= up * u; }
            }

            // the fall line: slide when it is too steep for this ground
            float fp = ss.fallProbe;
            var nn = new Vector3(Data.SurfaceHeight(p.x - fp, p.z) - Data.SurfaceHeight(p.x + fp, p.z), 2f * fp, Data.SurfaceHeight(p.x, p.z - fp) - Data.SurfaceHeight(p.x, p.z + fp)).normalized; FallDeg = Mathf.Acos(Mathf.Clamp01(nn.y)) * Mathf.Rad2Deg;
            float slideFrom = MoveRules.SlideFrom(ss, Kind, Loose, gs.bareUnder);
            Sliding = FallDeg >= slideFrom && w.Grounded;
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
                rate = Mathf.Max(Spec.walkSpeed, Spec.sprintSpeed) / Mathf.Max(0.02f, accel);
            }
            st.Target = target; st.Rate = rate; st.Sprinting = wantsSprint && wantDir.sqrMagnitude > 0.01f;
            if (g.Ice) st.TurnDeg = gs.iceTurnDeg;
            Sprinting = st.Sprinting;

            // effort: by ground and slope, scaled by how much of the way we are actually moving; standing = rest
            float speedNow = w.FlatVelocity.magnitude, nominal = Mathf.Max(0.05f, Spec.walkSpeed * g.Speed * slopeSpeed);
            bool moving = speedNow > 0.15f && !Sliding;
            Effort = moving ? g.Effort * slopeEffort * Mathf.Clamp(speedNow / nominal, 0.3f, 1f) * (Sprinting ? Settings.stamina.sprintEffort : 1f) : 0f;
            if (Sliding) Effort = 0.5f;
            SpeedShare = g.Speed * slopeSpeed;
            if (Spec.usesStamina)
            {
                float before = Stamina;
                Stamina = MoveRules.Stamina(Settings.stamina, Stamina, Effort, moving, dt, ref Exhausted);
                if (Stamina < before) StaminaSpent += before - Stamina;
            }
            w.SnowHere = Loose; w.SpeedFactor = SpeedShare;

            // pack the path under us
            if (Pack != null && speedNow > 0.2f && w.Grounded)
                Pack.Pass(Settings.pack, Id, p.x, p.z, Spec.radius * Spec.trackShare, Clock != null ? Clock() : Time.time);
        }
    }
}
