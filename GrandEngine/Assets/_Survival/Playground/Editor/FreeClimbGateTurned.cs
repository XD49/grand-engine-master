using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B36: the view is his alone on a climb (ANIM-6). What a key held on does when he has looked away: over the top, and at the foot
    public static partial class FreeClimbGate
    {
        // every change of what he is doing, with the time and the height
        static readonly List<string> turnedLog = new List<string>();
        static string turnedWas;
        static float turnedT;

        static void TurnedStep()
        {
            turnedT += Time.deltaTime;
            string now = F.OnWall ? "wall" : H.Mix.Climbing || H.Mix.ClimbExiting ? "own climb" : H.Player.Grounded ? "feet" : "air";
            if (now == turnedWas) return;
            turnedWas = now;
            turnedLog.Add($"{turnedT:0.0} s {now} {H.Player.transform.position.y:0.0} m");
        }

        static void TurnedBegin()
        {
            turnedLog.Clear();
            turnedWas = "";
            turnedT = 0f;
        }

        // W up, the view swung round on the way, W held on
        static IEnumerator TurnedUp(string nm, Vector3 foot, float top, bool gear)
        {
            yield return Put(foot, Vector3.forward, gear);
            TurnedBegin();
            float yaw = H.Camera.Yaw;
            float to = yaw + 180f;
            Mv(0f, 1f);
            if (!gear) Tap(Key.Space);
            bool began = false;
            bool wasTop = false;
            float low = 99f;
            float topT = 0f;
            yield return Go(22f, () =>
            {
                TurnedStep();
                began |= F.OnWall || H.Mix.Climbing;
                if (began && turnedT > 0.6f) H.Camera.Yaw = yaw = Mathf.MoveTowards(yaw, to, 400f * Time.deltaTime);
                float y = H.Player.transform.position.y;
                if (OnFeet && y > top - 0.25f) wasTop = true;
                if (!wasTop) return false;
                topT += Time.deltaTime;
                low = Mathf.Min(low, y);
                return topT > 5f;
            });
            Mv(0f, 0f);
            Vector3 end = H.Player.transform.position;
            float off = Mathf.Abs(Mathf.DeltaAngle(H.Camera.Yaw, to));
            bool back = wasTop && low < top - 0.5f;
            Log($"   {nm}: {(wasTop ? "on top" : "NEVER ON TOP")}, 5 s later at the lowest {low:0.0} of {top:0.0} m, ends {end.z - foot.z:0.0} m in from where he began, the view {off:0} deg off away, {F.TopNote} | {string.Join(", ", turnedLog)}");
            if (!wasTop) Fail($"{nm}: never on top");
            // the key let go once: S (away from the edge) and then W (over it) must answer again
            if (wasTop && !back)
            {
                yield return Go(0.4f);
                Mv(0f, -1f);
                float z0 = H.Player.transform.position.z;
                yield return Go(0.8f);
                float inward = H.Player.transform.position.z - z0;
                Mv(0f, 0f);
                yield return Go(0.3f);
                Mv(0f, 1f);
                int tops = F.FromTops;
                yield return Go(3f, () => F.OnWall || H.Mix.Climbing || H.Player.transform.position.y < top - 0.5f);
                Mv(0f, 0f);
                bool over = F.FromTops != tops || H.Mix.Climbing || H.Player.transform.position.y < top - 0.5f;
                Log($"   {nm}: the key let go: S takes him {inward:0.0} m in, W again {(over ? "takes him over the edge" : "DOES NOTHING")}");
                if (inward < 0.5f || !over) Fail($"{nm}: stuck at the edge after the key was let go (S {inward:0.0} m, W {(over ? "over" : "nothing")})");
            }
            if (back) Fail($"{nm}: W held on took him back over the edge ({top:0.0} to {low:0.0} m)");
            yield return Go(0.5f);
        }

        // over the edge, then S with the view out: down, and he stays down
        static IEnumerator TurnedDown(string nm, Vector3 edge)
        {
            yield return OverEdge(edge, Vector3.back, 0.9f, true);
            TurnedBegin();
            Mv(0f, 0f);
            yield return Go(0.5f, () => { TurnedStep(); return false; });
            Mv(0f, -1f);
            bool foot = false;
            float high = 0f;
            float footT = 0f;
            yield return Go(16f, () =>
            {
                TurnedStep();
                float y = H.Player.transform.position.y;
                if (OnFeet && y < 0.3f) foot = true;
                if (!foot) return false;
                footT += Time.deltaTime;
                high = Mathf.Max(high, y);
                return footT > 5f;
            });
            Mv(0f, 0f);
            Log($"   {nm}: {(foot ? "at the foot" : "NEVER AT THE FOOT")}, 5 s later at the highest {high:0.0} m | {string.Join(", ", turnedLog)}");
            if (!foot) Fail($"{nm}: never at the foot");
            if (high > 0.5f) Fail($"{nm}: S held on took him up the wall again ({high:0.0} m)");
            yield return Go(0.5f);
        }

        static IEnumerator Turned(IReadOnlyList<PlaygroundFreeClimb.Face> fc)
        {
            Log("-- the view turned away on the climb, the key held on (part turned)");
            PlaygroundYard.Block At(float h) => PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
            foreach (int i in new[] { 1, 4 }) yield return TurnedUp($"gear, {fc[i].Name}, W, looks away", fc[i].Foot + Vector3.back * 0.9f, 6f, true);
            foreach (float h in new[] { 2.4f, 3.2f })
            {
                var b = At(h);
                yield return TurnedUp($"gear, block {h:0.0} m, W, looks away", new Vector3(b.X, 0f, b.ZFront - 0.9f), h, true);
                yield return TurnedDown($"gear, block {h:0.0} m, over the edge, S", new Vector3(b.X, b.H, b.ZFront));
            }
            foreach (float h in new[] { 1.4f, 2.2f })
            {
                var b = At(h);
                yield return TurnedUp($"no gear, block {h:0.0} m, W, looks away", new Vector3(b.X, 0f, b.ZFront - 0.6f), h, false);
            }
        }
    }
}
