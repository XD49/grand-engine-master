using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.WalkPlay
{
    // WALK-PLAY: the feel numbers the game does not have yet, all at the game's behaviour when at their start value.
    [System.Serializable]
    public sealed class WalkFeel
    {
        public float stopTimeS = -1f;   // < 0: as the game (the same time as to reach speed)
        public float bobCm = 0f, swayCm = 0f, lagS = 0f; // camera: none in the game
        public float stepM = 0.75f, stepVol = 0.35f;     // LoopSfx: one footstep per 0.75 m at 0.35
        public float breathEveryS = 3.5f, tiredAt = 25f, breathVol = 0.5f, loadKg = 0f;
    }

    // the player's rules: MoveBody as the game has it, then the stop time (an IWalkRules around it; nothing in Move changes)
    public sealed class WalkPlayRules : IWalkRules
    {
        public MoveBody Inner; public WalkFeel Feel;
        public void Step(Walker w, Vector3 wantDir, bool sprintAsked, float dt, ref WalkStep st)
        {
            Inner.Step(w, wantDir, sprintAsked, dt, ref st);
            if (Feel == null || Feel.stopTimeS < 0f || Inner.Sliding || Inner.OnIce || Inner.Spec == null) return;
            bool stopping = st.Target.sqrMagnitude < w.FlatVelocity.sqrMagnitude * 0.5f;
            if (stopping) st.Rate = Mathf.Max(Inner.Spec.walkSpeed, Inner.Spec.sprintSpeed) * w.TestSpeedX / Mathf.Max(0.02f, Feel.stopTimeS);
        }
    }

    // camera bob and lag, after FollowCamera (and its CAM-CLIP) has placed the camera this frame
    [DefaultExecutionOrder(60)]
    public sealed class WalkPlayCam : MonoBehaviour
    {
        public WalkFeel Feel; public Walker Player; public System.Func<float> StepPhase;
        Vector3 lagged; bool have;
        void LateUpdate()
        {
            if (Feel == null || !Player) return;
            var t = transform; var p = t.position;
            if (Feel.lagS > 0f && have) { float a = 1f - Mathf.Exp(-Time.deltaTime / Feel.lagS); p = Vector3.Lerp(lagged, p, a); }
            lagged = p; have = true;
            float ph = StepPhase != null ? StepPhase() : 0f, moving = Mathf.Clamp01(Player.Speed / 0.6f);
            // one dip per step, one sway per stride (two steps)
            p += Vector3.up * (-Feel.bobCm * 0.01f * Mathf.Abs(Mathf.Sin(ph * Mathf.PI)) * moving);
            p += t.right * (Feel.swayCm * 0.01f * Mathf.Sin(ph * Mathf.PI * 0.5f) * moving);
            t.position = p;
        }
    }

    // what the feet and the lungs say: a footstep per step length by the snow under the foot, breath when tired or loaded
    public sealed class WalkPlaySound : MonoBehaviour
    {
        public WalkFeel Feel; public Walker Player; public MoveBody Body; public SnowPrints Prints;
        public float Walked { get; private set; } // m on the ground since Play (the step phase reads it)
        public string LastStep = "-"; public int Steps; public string LastBreath = "-";
        float sinceStep, breathT; Vector3 last; bool have;
        static readonly System.Collections.Generic.Dictionary<string, bool> has = new();
        public static bool Has(string id)
        {
            if (has.TryGetValue(id, out bool b)) return b;
            b = Resources.Load<AudioClip>("Sfx/" + id + "_01") || Resources.Load<AudioClip>("Sfx/" + id);
            return has[id] = b;
        }
        public float Phase => Feel != null && Feel.stepM > 0.05f ? sinceStep / Feel.stepM : 0f;

        // the snow the foot meets: ice, crust (wind-packed, no loose), packed (a trodden trail), deep (past the knee share), snow
        public string Under()
        {
            if (!Body) return "snow";
            if (Body.OnIce) return "ice";
            // a trail is snow pressed before this step: read where the next foot lands, past the print being made now
            var f = Player.transform.forward; f.y = 0f; var p = Player.transform.position + f.normalized * 0.7f; // past the 0.44 m track disc pressed now
            bool trail = Prints && Prints.Data != null && Prints.PressDepth(p.x, p.z) > 0.01f;
            if (Body.Loose < 0.03f) return trail ? "packed" : "crust";
            if (trail && Body.Loose < 0.12f) return "packed";
            return Body.Ratio >= 0.3f ? "deep" : "snow";
        }

        void Update()
        {
            if (Feel == null || !Player || !Body) return;
            var p = Player.transform.position;
            if (have && Player.enabled && Player.Grounded && !Body.Sliding)
            {
                var d = p - last; d.y = 0f; float m = d.magnitude;
                if (m < 2f) { Walked += m; sinceStep += m; }
                if (sinceStep >= Feel.stepM) { sinceStep -= Feel.stepM; Step(p); }
            }
            last = p; have = true;
            Player.SetLoad(this, Feel.loadKg);
            Breathe(p);
        }

        void Step(Vector3 p)
        {
            string kind = Under(), id = "footstep_" + kind; float vol = Feel.stepVol, pitch = 1f;
            if (!Has(id)) // placeholders until the recordings: pitch and volume on the one snow step
            {
                id = "footstep_snow";
                switch (kind) { case "crust": pitch = 1.18f; vol *= 0.9f; break; case "ice": pitch = 1.35f; vol *= 0.7f; break; case "packed": pitch = 1.08f; break; case "deep": pitch = 0.82f; vol *= 1.2f; break; }
            }
            if (Body.Sprinting) vol *= 1.25f;
            Sfx.Play(id, p, vol, pitch); LastStep = kind + (id == "footstep_" + kind ? "" : " (snow, pitched)"); Steps++;
        }

        // breath: heavy when the stamina is low or spent; the effort breath when loaded (over the free kg), climbing or ploughing
        void Breathe(Vector3 p)
        {
            breathT -= Time.deltaTime; if (breathT > 0f) return;
            float stam = Body.Stamina, max = Body.Settings ? Body.Settings.stamina.max : 100f;
            bool moving = Player.Speed > 0.3f;
            string id = null;
            if (Body.Exhausted || stam <= max * Feel.tiredAt / 100f) id = "heavy_breathing";
            else if (moving && (Player.CarriedKg > 10f || Body.SlopeDeg > 12f || Body.Plough > 0.5f || Body.Sprinting)) id = Has("effort_breath") ? "effort_breath" : "cold_breath";
            if (id == null) { breathT = 0.5f; return; }
            Sfx.Play2D(id, Feel.breathVol); LastBreath = id; breathT = Mathf.Max(0.8f, Feel.breathEveryS * (id == "heavy_breathing" ? 1f : 1.3f));
        }
    }
}
