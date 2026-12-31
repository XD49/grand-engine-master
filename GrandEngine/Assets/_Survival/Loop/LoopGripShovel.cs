using UnityEngine;

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-A 2: both hands on the shovel. Dig2 swings its shovel beside him; here it is laid across his front, so both arms reach the
    // handle, and the hands go to it. The swing's own pitch is kept, so the blade still meets the snow when the scoop is counted.
    public sealed partial class LoopGrip
    {
        // where the handle's end is from his feet, m; how far the handle turns across him, deg; how far down it each hand holds, m
        static readonly Vector3 shovelAt = new Vector3(0.2f, 1.15f, 0.05f);
        const float ShovelTurn = -32f, ShovelRight = 0.02f, ShovelLeft = 0.38f;
        /// <summary>For gates: the further hand from the handle, cm (-1: no shovel in his hands)</summary>
        public float ShovelHandCm { get; private set; } = -1f;

        void ShovelHands()
        {
            ShovelHandCm = -1f;
            if (!ShovelTool.InHand || handW > 0f || !FindShovel() || !shovelT.gameObject.activeSelf) return;
            if (!uaL || !laL || !hL || !uaR || !laR || !hR || one.Dig.OnBack) return;
            var turn = body.rotation * Quaternion.Euler(0f, ShovelTurn, 0f) * shovelT.localRotation;
            shovelT.SetPositionAndRotation(body.TransformPoint(shovelAt), turn);
            var way = shovelT.forward;
            float r = OneHand(uaR, laR, hR, idxR, midR, litR, true, shovelT.position + way * ShovelRight);
            float l = OneHand(uaL, laL, hL, idxL, midL, litL, false, shovelT.position + way * ShovelLeft);
            ShovelHandCm = Mathf.Max(r, l) * 100f;
        }

        float OneHand(Transform ua, Transform la, Transform h, Transform idx, Transform mid, Transform lit, bool right, Vector3 at)
        {
            Frame(la, h, idx, mid, lit, right, out _, out _, out var palm);
            var out1 = ua.position + body.right * (right ? 0.4f : -0.4f) - body.up * 0.5f;
            Reach(ua, la, h, at - (palm - h.position), out1, 1f);
            // the palm moved with the wrist's turn: once more
            Frame(la, h, idx, mid, lit, right, out _, out _, out palm);
            Reach(ua, la, h, at - (palm - h.position), out1, 1f);
            Frame(la, h, idx, mid, lit, right, out _, out _, out palm);
            return DistToLine(palm, shovelT.position, shovelT.forward);
        }

        bool FindShovel()
        {
            if (shovelT) return true;
            var dig = one ? one.Dig : null;
            if (!dig || !dig.Ready) return false;
            if (fShovel == null) fShovel = typeof(GE.Survival.Dig2.Dig2Rig).GetField("shovel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            shovelT = fShovel != null ? fShovel.GetValue(dig) as Transform : null;
            return shovelT;
        }
    }
}
