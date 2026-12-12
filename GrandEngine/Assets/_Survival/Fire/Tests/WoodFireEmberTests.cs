using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // SHELTER-PREP 2: a fire over the throw threshold throws its embers downwind (a 30 deg cone), only 1 m to the sides and upwind,
    // and in calm air only 1 m all round. The threshold is set near 0 here so a small lay throws (the rule under test is the direction)
    public class WoodFireEmberTests
    {
        const float Dt = 0.1f;
        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f); var p = f.Make(kind, 0.1f, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static bool Can(WoodPiece p) { foreach (var s in p.S) if (s.CanCatch) return true; return false; }
        // a burning lay at 0; branches lying across the wind, `gap` m (surface to surface, about) away on each side
        static (WoodPiece down, WoodPiece up, WoodPiece side) Ring(float wind, float gap)
        {
            var f = new WoodFire(new WoodFireSettings { throwP = 0.01f });
            for (int k = 0; k < 4; k++) Lay(f, "log", new Vector3((k % 2 - 0.5f) * 0.18f, 0.06f + 0.1f * (k / 2), 0f), (k / 2) % 2 == 0 ? 0f : 90f);
            foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
            float d = 0.3f + gap; // the lay's half width plus the gap, to the branch's middle line
            var down = Lay(f, "branch", new Vector3(d, 0.03f, 0f), 0f); var up = Lay(f, "branch", new Vector3(-d, 0.03f, 0f), 0f); var side = Lay(f, "branch", new Vector3(0f, 0.03f, d + 0.3f), 90f);
            for (int k = 0; k < 12; k++) f.Step(Dt, Vector2.right, wind);
            return (down, up, side);
        }

        [Test]
        public void InWindEmbersLandDownwindOnly()
        {
            var (down, up, side) = Ring(10f, 1.5f);
            Assert.IsTrue(Can(down), "1.5 m downwind of a throwing fire: embers reach it");
            Assert.IsFalse(Can(up), "1.5 m upwind: no embers");
            Assert.IsFalse(Can(side), "1.5 m to the side: no embers");
        }

        [Test]
        public void CloseByEmbersFallOnEverySide()
        {
            var (down, up, side) = Ring(10f, 0.6f);
            Assert.IsTrue(Can(down) && Can(up) && Can(side), "within 1 m embers fall on every side, upwind too");
        }

        [Test]
        public void InCalmAirEmbersFallAllRoundButShort()
        {
            var (down, up, side) = Ring(0f, 1.5f);
            Assert.IsFalse(Can(down) || Can(up) || Can(side), "calm: nothing 1.5 m off on any side");
            (down, up, side) = Ring(0f, 0.6f);
            Assert.IsTrue(Can(down) && Can(up) && Can(side), "calm: 0.6 m off on every side");
        }
    }
}
