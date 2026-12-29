using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-FAT-STICKS-1 (the Lead 29 Dec): a fire saved with fire.fat_sticks on and loaded with it off, and the other way round.
    // Neither may throw or light anything by itself. The save holds each segment's wood as it was; the thickness is worked out from
    // the kind under the switch of the moment. Cold, whole pieces then take the fuel of the switch of the moment (FireThickAgain, which
    // the loop calls when the switch or the drops rows change); burning pieces keep the wood they have.
    public class FatSticksSaveTests
    {
        static void On() { WoodFire.FatSticksOn = true; WoodFire.FireKHook = kind => kind == "stick" || kind == "twig" ? 1.6f : 1f; }
        static void Off() { WoodFire.FatSticksOn = false; }
        [TearDown] public void End() { WoodFire.FatSticksOn = false; WoodFire.FireKHook = null; }

        static float Kg(WoodPiece p) { float k = 0f; foreach (var s in p.S) k += s.Kg; return k; }
        static int Burning(WoodPiece p) { int n = 0; foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) n++; return n; }

        // a cold stick, a cold kindling and a split log lying 2 m apart from each other, and one burning stick 2 m from all of them
        static WoodFireRig.FrozenPage Page(WoodFire w)
        {
            var f = new WoodFireRig.FrozenPage { FrozenAt = 100.0, ClockT = 300f };
            f.Pieces.Add(w.MakeOf("stick", 2f, 0.7f, 0.1f, new Vector3(0f, 0.05f, 0f), new Vector3(0.7f, 0.05f, 0f)));
            f.Pieces.Add(w.MakeOf("twig", 1f, 0.5f, 0.1f, new Vector3(0f, 0.05f, 2f), new Vector3(0.5f, 0.05f, 2f)));
            f.Pieces.Add(w.MakeOf("log", 10f, 0.45f, 0.1f, new Vector3(0f, 0.05f, 4f), new Vector3(0.45f, 0.05f, 4f)));
            var lit = w.MakeOf("stick", 2f, 0.7f, 0.1f, new Vector3(4f, 0.05f, 0f), new Vector3(4.7f, 0.05f, 0f));
            for (int i = 0; i < lit.S.Length; i++) { lit.S[i].S = SegState.Burning; lit.S[i].Heat = 1f; lit.S[i].Charred = true; lit.S[i].Rate = 1f; lit.S[i].Kw = 1f; }
            f.Pieces.Add(lit);
            return f;
        }
        static WoodFireRig.FrozenPage Load(WoodFire w, float[] saved)
        {
            var go = new GameObject("fat sticks save"); go.SetActive(false);
            try { var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w); return rig.Decode(saved); }
            finally { Object.DestroyImmediate(go); }
        }

        void SaveThenLoad(bool savedOn)
        {
            if (savedOn) On(); else Off();
            var w0 = new WoodFire(new WoodFireSettings()); var page = Page(w0); var saved = WoodFireRig.Encode(page);
            var kgSaved = new float[page.Pieces.Count]; for (int i = 0; i < kgSaved.Length; i++) kgSaved[i] = Kg(page.Pieces[i]);
            if (savedOn) Off(); else On();
            var w = new WoodFire(new WoodFireSettings()); var got = Load(w, saved);
            Assert.AreEqual(page.Pieces.Count, got.Pieces.Count, "every piece comes back");
            for (int i = 0; i < kgSaved.Length; i++) Assert.AreEqual(kgSaved[i], Kg(got.Pieces[i]), 1e-5f, $"piece {i} comes back with the wood it was saved with");
            foreach (var p in got.Pieces) w.Pieces.Add(p);
            w.FireThickAgain();
            float k2 = savedOn ? 1f / 2.56f : 2.56f;
            Assert.AreEqual(kgSaved[0] * k2, Kg(got.Pieces[0]), kgSaved[0] * 1e-3f, "the cold stick takes the fuel of the switch it is loaded under");
            Assert.AreEqual(kgSaved[1] * k2, Kg(got.Pieces[1]), kgSaved[1] * 1e-3f, "the cold kindling too");
            Assert.AreEqual(kgSaved[2], Kg(got.Pieces[2]), 1e-5f, "a split log never changes");
            Assert.AreEqual(kgSaved[3], Kg(got.Pieces[3]), 1e-5f, "the burning stick keeps the wood it was saved with");
            for (int s = 0; s < 600; s++) w.Step(0.1f, Vector2.right, 0f);
            for (int i = 0; i < 3; i++) Assert.AreEqual(0, Burning(got.Pieces[i]), $"cold piece {i} does not light by itself in a minute");
        }

        [Test] public void SavedOnLoadedOff() => SaveThenLoad(true);
        [Test] public void SavedOffLoadedOn() => SaveThenLoad(false);
    }
}
