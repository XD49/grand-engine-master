using System.Collections;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B35 (the director's play of c48cb579a): down a slope to ground he can walk on, and his settings as the built-in ones
    public static partial class FreeClimbGate
    {
        static FreeClimbSettings builtAsset;
        /// <summary>The settings as they are in the asset (F.S is Play's own copy)</summary>
        static FreeClimbSettings Built => builtAsset ? builtAsset : builtAsset = Resources.Load<FreeClimbSettings>("FreeClimbSettings");

        static IEnumerator BuiltIn()
        {
            Log("-- the director's settings are the built-in ones (part built)");
            var T = Object.FindAnyObjectByType<PlaygroundFeelTune>();
            T.BackToBuilt();
            yield return null;
            var s = F.S;
            var act = H.Climber.Act;
            void Is(string nm, float now, float want)
            {
                bool ok = Mathf.Abs(now - want) < 0.0051f;
                Log($"   {nm,-44} {now:0.00}{(ok ? "" : $"  HE SET {want:0.00}")}");
                if (!ok) Fail($"built in: {nm} is {now:0.00}, the director set {want:0.00}");
            }
            float On(bool b) => b ? 1f : 0f;
            Is("warning shake", s.warnShake, 0.22f);
            Is("push-off, m", s.pushFar, 0.7f);
            Is("over the edge into the hold, s", s.topTakeS, 0.37f);
            Is("jump height, m", T.JumpHeight, 0.51f);
            Is("jump air time, s", T.JumpAir, 0.65f);
            Is("jump height in the jump itself, m", act.settings.jumpM, 0.51f);
            Is("jump air time in the jump itself, s", act.settings.jumpAirS, 0.65f);
            Is("a short jump catches the far edge", On(T.GapCatch), 1f);
            Is("stamina line", On(s.lineOn), 1f);
            Is("the old number", On(s.lineOld), 0f);
            Is("line right, m", s.lineSide, 0.63f);
            Is("line up from the hips, m", s.lineUp, -0.26f);
            Is("line length, m", s.lineLong, 0.32f);
            Is("line thickness, px", s.lineThick, 8.19f);
            Is("wall fall (2 = C hands and knees)", s.wallFall, 2f);
            Is("slope tumble (0 = A roll)", s.slopeTumble, 0f);
            Is("get up (1 = B slow)", s.getUp, 1f);
            Is("stamina a second, moving", s.drainMove, 6.5f);
            Is("stamina a second, holding", s.drainHold, 2f);
            Is("lunge", s.lungeCost, 12f);
            Is("catch at no speed", s.catchCost, 8f);
            Is("cold drain", s.coldMul, 1f);
            Is("wind drain", s.windMul, 1f);
            Is("speed up", s.rateUp, 1.25f);
            Is("speed down", s.rateDown, 1.25f);
            Is("speed sideways", s.rateSide, 1.25f);
            Is("slide speed", s.slideSpeed, 2.5f);
            Is("loose snow refused from, m", s.looseSnowMax, 0.2f);
            Is("overhang refused from, deg", s.overhangDeg, 100f);
            Is("climbing instead of the crawl", On(s.slope), 1f);
            Is("walking ends, deg", F.SlopeFrom, 42f);
            Is("bare hands hold up to, deg", s.bareTo, 60f);
            Is("slope stamina, a metre", F.SlopeMetreCost, 0.5f);
            Is("low band speed", s.slopeRate, 1f);
            Is("low band needs the gear", On(s.slopeNeedsGear), 0f);
            Is("packed snow holds him", On(s.slopePacked), 0f);
            Is("out of stamina on a slope he goes down", On(s.tiredTumbles), 1f);
            Is("shown with the fall clips", On(s.fallClips), 1f);
        }

        // out of stamina and pushed off, on the lanes: where does he get up?
        static IEnumerator DownToFoot()
        {
            Log("-- down a slope to ground he can walk on (part down): W held all the way; 'up at' = the ground's angle where the get-up begins");
            foreach (string lane in new[] { "45 rock", "50 rock", "55 rock", "60 rock" })
                foreach (string how in new[] { "tired", "pushed" })
                    yield return DownOne(lane, how, false, 8f, 0, true);
            foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("50 rock", how, true, 8f, 0, true);
            foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("50 rock", how, false, 20f, 0, true);
            foreach (int pick in new[] { 1, 2 })
                foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("50 rock", how, false, 8f, pick, true);
            foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("50 rock", how, false, 8f, 0, false);
            foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("50 deep 45", how, false, 8f, 0, true);
            foreach (string how in new[] { "tired", "pushed" }) yield return DownOne("70 rock", how, true, 8f, 0, true);
        }

        static IEnumerator DownOne(string lane, string how, bool gear, float up, int pick, bool clips)
        {
            string nm = $"{lane}, {how}, {up:0} m up, {(gear ? "gear on" : "bare hands")}, {(clips ? "tumble " + "ABC"[pick] : "no clips")}";
            var pg = Object.FindAnyObjectByType<PlaygroundFreeClimb>();
            F.S.slopeTumble = pick;
            F.S.fallClips = clips;
            Lane(lane, -1.2f, out var at);
            bare = !gear;
            yield return Put(at, Vector3.forward, gear);
            yawFor = 0f;
            float y0 = H.Player.transform.position.y;
            Mv(0f, 1f);
            yield return Go(90f, () =>
            {
                if (H.Body.Stamina < 50f) H.Body.Stamina = 90f;
                return H.Player.transform.position.y - y0 >= up;
            });
            if (!F.OnWall)
            {
                Log($"   {nm}: he does not climb here ({F.Note})");
                if (lane.EndsWith("rock")) Fail($"down: {nm}: no hold");
                bare = false;
                F.S.slopeTumble = Built.slopeTumble;
                F.S.fallClips = Built.fallClips;
                yield break;
            }
            float health = pg.Health, from = H.Player.transform.position.y - y0;
            int tumbles = F.Tumbles, stuck = F.DownStucks, falls = H.Body.Falls;
            if (how == "tired") H.Body.Stamina = 0.01f;
            else
            {
                Mv(0f, -1f);
                yield return null;
                Tap(Key.Space);
            }
            yield return Go(1.5f, () => !F.OnWall);
            Mv(0f, 1f);
            if (up <= 8f) FilmSide(0.12f);
            float t = 0f, downT = 0f, upAt = -1f, standSteep = 0f, fast = 0f, fastFlat = 0f, step = 0f, stoodAt = -1f, paid = 0f;
            bool caught = false;
            string stepAt = "";
            var was = H.Player.transform.position;
            var hipWas = hips.position;
            float hipStep = 0f;
            string hipAt = "";
            float inRock = 0f;
            string inRockAt = "";
            int seen = falls;
            yield return Go(25f, () =>
            {
                float dt = Mathf.Max(1e-4f, Time.deltaTime);
                t += dt;
                var p = H.Player.transform.position;
                sideAt = hips.position;
                float v = (p - was).magnitude / dt;
                float hs = (hips.position - hipWas).magnitude;
                hipWas = hips.position;
                if (hs > hipStep)
                {
                    hipStep = hs;
                    hipAt = $"{t:0.00} s, {F.DownNow}";
                }
                float deep = Mathf.Max(Rec.Deep(hips.position), Rec.Deep(head.position));
                if (deep > inRock)
                {
                    inRock = deep;
                    inRockAt = $"{t:0.00} s, {F.DownNow}, {p.y - y0:0.0} m up";
                }
                if (v * dt > step)
                {
                    step = v * dt;
                    stepAt = $"{t:0.00} s, {p.y - y0:0.0} m up, {F.DownNow}, grounded {H.Player.Grounded}, moved {p - was}";
                }
                was = p;
                if (H.Body.Falls != seen)
                {
                    seen = H.Body.Falls;
                    paid += H.Body.LastFallHurt;
                }
                caught |= F.OnWall;
                if (F.Tumbling)
                {
                    downT += dt;
                    fast = Mathf.Max(fast, F.DownMs);
                }
                if (H.Player.Grounded) fastFlat = Mathf.Max(fastFlat, v);
                if (upAt < 0f && F.DownNow == "GetUp") upAt = Under();
                // on his feet with nothing going on, on ground he cannot walk on
                if (OnFeet && !F.IsDown && !F.Tumbling && Under() >= 42f)
                {
                    standSteep += dt;
                    stoodAt = p.y - y0;
                }
                return caught || (Settled(0.4f) && !F.IsDown && !F.Tumbling);
            });
            side = Vector3.zero;
            float lost = from - (H.Player.transform.position.y - y0), end = Under(), took = t - 0.4f;
            float hurt = health - pg.Health, want = H.Body.Settings.fall.Hurt(lost, 0f);
            Mv(0f, 0f);
            if (up <= 8f) Sheet($"down_{lane.Replace(" ", "")}_{how}{(gear ? "_gear" : "")}{(clips ? "_" + "ABC"[pick] : "_noclips")}", 6, 18);
            Log($"   {nm}: went down {lost:0.0} m in {took:0.0} s, most {fast:0.0} m/s along the ground (seen {fastFlat:0.0}), up at {upAt:0} deg, stands on {end:0} deg; {(F.Tumbles > tumbles ? $"counted {F.LastTumbleM:0.00} m, hurt {F.LastTumbleHurt:0} (+ {paid:0} by falls)" : "NO TUMBLE")}; health {health:0} -> {pg.Health:0}, the rule takes {Mathf.Min(want, health):0}{(standSteep > 0f ? $"; ON HIS FEET ON THE SLOPE {standSteep:0.00} s, {stoodAt:0.0} m up" : "")}{(caught ? "; took hold again" : "")}; the walker's biggest step {step * 100f:0} cm at {stepAt}; his drawn hips' {hipStep * 100f:0} cm at {hipAt}; hips or head in the rock at most {inRock * 100f:0} cm{(inRock > 0f ? $" ({inRockAt})" : "")}{(F.DownStucks > stuck ? "; STUCK" : "")}");
            if (end >= 42f || caught) Fail($"down: {nm}: he ends on {end:0} deg{(caught ? ", holding on again" : "")}");
            if (upAt >= 42f) Fail($"down: {nm}: he gets up on {upAt:0} deg");
            if (standSteep > 0.15f) Fail($"down: {nm}: {standSteep:0.00} s on his feet on the slope");
            if (lost < from - 0.6f) Fail($"down: {nm}: he stopped {from - lost:0.0} m over the foot");
            if (F.DownStucks > stuck) Fail($"down: {nm}: stuck on the way");
            if (fast > 8.05f) Fail($"down: {nm}: {fast:0.0} m/s");
            if (lane.EndsWith("rock") && Mathf.Abs(hurt - Mathf.Min(want, health)) > 9f) Fail($"down: {nm}: hurt {hurt:0}, the rule takes {want:0} for {lost:0.0} m");
            if (hipStep > 0.25f) Fail($"down: {nm}: his body jumps {hipStep * 100f:0} cm in a frame ({hipAt})");
            if (inRock > 0.05f) Fail($"down: {nm}: hips or head {inRock * 100f:0} cm in the rock ({inRockAt})");
            bare = false;
            F.S.slopeTumble = Built.slopeTumble;
            F.S.fallClips = Built.fallClips;
            if (F.OnWall) Tap(Key.LeftCtrl);
            H.Body.ResetStamina();
            yield return Go(0.5f);
        }
    }
}
