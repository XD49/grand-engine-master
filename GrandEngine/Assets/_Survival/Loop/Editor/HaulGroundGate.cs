using System.Collections;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // HAUL-WEIGHT-1, the ground's part: the same loaded sledge pulled by its rope over flat land, uphill, downhill and through loose snow,
    // on the lanes of the playground's course (packed snow at 0 and 20 degrees, 45 cm of loose snow). What the load counts for is worked out here again from the
    // land under the sledge and compared with what the game put on him.
    public static partial class LoopTools
    {
        public static void HaulGroundGate() => GateGo(HaulGroundRun(), PlaygroundTools.ScenePath, () =>
        {
            GateInput.StopToTurn = true;
            System.Environment.SetEnvironmentVariable(HaulYard.OffKey, "on");
            PlaygroundTools.MakeScene();
        });

        const float HgLine = 16f;
        sealed class HgPlace
        {
            public Vector3 From;
            public Vector3 Dir;
            public float Slope;
            public float Loose;
        }
        // a lane of the playground's course by its name; up: from its foot, else from above
        static HgPlace HgLane(string name, bool up = true)
        {
            var l = new PlaygroundCourse().Lanes.Find(q => q.Name == name);
            return new HgPlace { From = new Vector3(l.X, 0f, up ? 6f : 24f), Dir = up ? Vector3.forward : Vector3.back, Slope = up ? l.Deg : -l.Deg, Loose = l.SnowM };
        }

        static float hgKg;
        static float hgWant;
        static float hgUp;
        static float hgLoose;
        static float hgShare;
        static float hgSpeed;
        static bool hgHeld;
        static IEnumerator HgPull(LoopHaul h, string what, HgPlace p, int lumps)
        {
            var g = O.Valley.Ground;
            var pl = O.Valley.Player;
            var body = pl.GetComponent<MoveBody>();
            float yaw = Mathf.Atan2(p.Dir.x, p.Dir.z) * Mathf.Rad2Deg;
            var at = p.From;
            at.y = g.SurfaceHeight(at.x, at.z);
            h.ClearSledge();
            O.Move.Place(at, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Seconds(1.5f);
            var back = p.From - p.Dir * 2.4f;
            back.y = g.SurfaceHeight(back.x, back.z);
            h.MakeSledge(back, yaw);
            var side = Vector3.Cross(Vector3.up, p.Dir);
            for (int i = 0; i < lumps; i++)
            {
                var lump = HwPut("ore", 20f, 0.24f, back + side * 1.2f);
                yield return null;
                if (!h.LoadPiece(lump, out var no)) Debug.Log($"LOOPC {what}: a lump was refused: {no}");
            }
            yield return HwAtSledge(h, true);
            h.SledgeWord(out var key, out var word, out _);
            Debug.Log($"LOOPC {what}: at the sledge {h.TheSledge.At} he stands {pl.transform.position}, note {pl.MoveNote}, the prompt '{key} {word}'");
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(h.Roped, $"{what}: the rope in his hand, {h.LoadKg:0} kg on the sledge");
            var far = p.From + p.Dir * (HgLine + 6f);
            far.y = g.SurfaceHeight(far.x, far.z) + 1.4f;
            yield return GateInput.LookAt(O.Valley.Camera, far, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(2.5f);
            var held = HandStart(h, null);
            var rules = HaulRules.Live;
            float all = h.settings.sledgeKg + h.LoadKg;
            float kg = 0f;
            float want = 0f;
            float up = 0f;
            float loose = 0f;
            float share = 0f;
            float speed = 0f;
            int n = 0;
            float end = Time.time + 4f;
            while (Time.time < end)
            {
                var s = h.TheSledge.At;
                var way = Flat(pl.transform.position - s).normalized;
                float rise = g.SurfaceHeight(s.x + way.x * 0.75f, s.z + way.z * 0.75f) - g.SurfaceHeight(s.x - way.x * 0.75f, s.z - way.z * 0.75f);
                float sin = Mathf.Max(0f, rise / Mathf.Sqrt(rise * rise + 2.25f));
                float deep = h.LooseUnder(s);
                want += all * (rules.sledgeShare + rules.sledgeLoose * deep + sin);
                kg += h.PullKg;
                up += sin;
                loose += deep;
                share += body.LoadShare;
                speed += Flat(pl.FlatVelocity).magnitude / Mathf.Max(0.01f, body.SnowShare * body.WindShare);
                n++;
                yield return null;
            }
            HandEnd(held, what);
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.8f);
            hgHeld = h.Roped;
            Debug.Log($"LOOPC {what}: he went from {at} to {pl.transform.position}, the sledge from {back} to {h.TheSledge.At}, land under it {g.SurfaceHeight(h.TheSledge.At.x, h.TheSledge.At.z):0.00}");
            hgKg = kg / n;
            hgWant = want / n;
            hgUp = up / n;
            hgLoose = loose / n;
            hgShare = share / n;
            hgSpeed = speed / n;
            Debug.Log($"LOOPC {what}: slope {p.Slope:0.0} deg, loose snow under the sledge {hgLoose * 100f:0} cm; {all:0} kg count for {hgKg:0.0} kg (worked out {hgWant:0.0}); load share {hgShare:0.000}, {hgSpeed:0.00} m/s with snow and wind taken out");
            Check(hgHeld && Mathf.Abs(hgKg - hgWant) < 0.05f * hgWant + 0.5f, $"{what}: what counts on him is the rule's: {hgKg:0.0} kg, worked out from the land {hgWant:0.0} kg");
            yield return GateInput.Tap(Key.Q);
            yield return Frames(4);
        }

        // a stem dragged by its end up the same line: it lies behind him, along the way he goes
        static IEnumerator HgDrag(LoopHaul h, string what, HgPlace p)
        {
            var g = O.Valley.Ground;
            var pl = O.Valley.Player;
            var body = pl.GetComponent<MoveBody>();
            var rig = W;
            float yaw = Mathf.Atan2(p.Dir.x, p.Dir.z) * Mathf.Rad2Deg;
            h.ClearSledge();
            var mid = p.From - p.Dir * 2.2f;
            mid.y = g.SurfaceHeight(mid.x, mid.z) + 0.2f;
            var stem = rig.W.MakeOf("trunk", 26f, 3.2f, 0f, mid - p.Dir * 1.6f, mid + p.Dir * 1.6f);
            rig.W.Pieces.Add(stem);
            rig.PlaceAt(stem, mid, p.Dir);
            var at = p.From + Vector3.Cross(Vector3.up, p.Dir) * 0.9f - p.Dir * 0.8f;
            at.y = g.SurfaceHeight(at.x, at.z);
            O.Move.Place(at, yaw);
            yield return Seconds(2f);
            var near = Vector3.Dot(stem.B - stem.A, p.Dir) > 0f ? stem.B : stem.A;
            var tip = stem.Mid + (near - stem.Mid) * 0.85f;
            yield return Aim(tip);
            yield return Frames(3);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(rig.Dragged == stem, $"{what}: a stem of {stem.Kg:0} kg in his hand by its end");
            var far = p.From + p.Dir * (HgLine + 6f);
            far.y = g.SurfaceHeight(far.x, far.z) + 1.4f;
            yield return GateInput.LookAt(O.Valley.Camera, far, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(3.5f);
            var held = HandStart(h, stem);
            var rules = HaulRules.Live;
            float kg = 0f;
            float want = 0f;
            float share = 0f;
            float speed = 0f;
            float deg = 0f;
            int n = 0;
            float end = Time.time + 4f;
            while (Time.time < end)
            {
                var s = stem.Mid;
                var way = Flat(pl.FlatVelocity).normalized;
                float rise = g.SurfaceHeight(s.x + way.x * 0.75f, s.z + way.z * 0.75f) - g.SurfaceHeight(s.x - way.x * 0.75f, s.z - way.z * 0.75f);
                float sin = Mathf.Max(0f, rise / Mathf.Sqrt(rise * rise + 2.25f));
                want += stem.Kg * (rules.dragShare + rules.dragLoose * h.LooseUnder(s) + sin);
                kg += h.DragKgNow;
                deg += Mathf.Asin(sin) * Mathf.Rad2Deg;
                share += body.LoadShare;
                speed += Flat(pl.FlatVelocity).magnitude / Mathf.Max(0.01f, body.SnowShare * body.WindShare);
                n++;
                yield return null;
            }
            HandEnd(held, what);
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.8f);
            hgKg = kg / n;
            hgWant = want / n;
            hgShare = share / n;
            hgSpeed = speed / n;
            Debug.Log($"LOOPC {what}: he went from {at} to {pl.transform.position}, the stem lies at {stem.Mid}, land under it {g.SurfaceHeight(stem.Mid.x, stem.Mid.z):0.00}, {deg / n:0.0} deg under it on average");
            Debug.Log($"LOOPC {what}: a {stem.Kg:0} kg stem counts for {hgKg:0.0} kg (worked out {hgWant:0.0}); load share {hgShare:0.000}, {hgSpeed:0.00} m/s with snow and wind taken out");
            Check(rig.Dragged == stem && Mathf.Abs(hgKg - hgWant) < 0.05f * hgWant + 0.5f, $"{what}: what counts on him is the rule's: {hgKg:0.0} kg, worked out from the land {hgWant:0.0} kg");
            yield return GateInput.Tap(Key.Q);
            yield return Seconds(1f);
            Check(rig.Dragged == null, $"{what}: Q lets the stem go");
            var let = stem.Mid;
            yield return Seconds(3f);
            Debug.Log($"LOOPC {what}: let go, the stem moved {(stem.Mid - let).magnitude:0.00} m in 3 s");
            rig.W.Pieces.Remove(stem);
            yield return Frames(4);
        }

        // the same line without a load
        static IEnumerator HgEmpty(string what, HgPlace p)
        {
            var g = O.Valley.Ground;
            var pl = O.Valley.Player;
            var body = pl.GetComponent<MoveBody>();
            var at = p.From;
            at.y = g.SurfaceHeight(at.x, at.z);
            O.Move.Place(at, Mathf.Atan2(p.Dir.x, p.Dir.z) * Mathf.Rad2Deg);
            yield return Seconds(1.5f);
            var far = p.From + p.Dir * (HgLine + 6f);
            far.y = g.SurfaceHeight(far.x, far.z) + 1.4f;
            yield return GateInput.LookAt(O.Valley.Camera, far, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(2.5f);
            float speed = 0f;
            int n = 0;
            float end = Time.time + 4f;
            while (Time.time < end)
            {
                speed += Flat(pl.FlatVelocity).magnitude / Mathf.Max(0.01f, body.SnowShare * body.WindShare);
                n++;
                yield return null;
            }
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.8f);
            hgSpeed = speed / n;
            Debug.Log($"LOOPC {what}, no load: {hgSpeed:0.00} m/s with snow and wind taken out, load share {body.LoadShare:0.000}");
        }

        static IEnumerator HaulGroundRun()
        {
            HaulYard yard = null;
            PlaygroundWorld pw = null;
            float t = Time.time;
            while (Time.time - t < 120f)
            {
                pw = Object.FindAnyObjectByType<PlaygroundWorld>();
                yard = Object.FindAnyObjectByType<HaulYard>();
                if (W != null && W.Ready && I != null && I.Inv != null && pw && pw.Started && pw.Relaid >= 3 && yard && yard.Laid && Time.time - t > 6f) break;
                yield return null;
            }
            Check(yard && yard.Laid, "the haul yard is up");
            if (!yard || !yard.Laid)
            {
                Done();
                yield break;
            }
            HwPumpOn();
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin();
            yield return Frames(2);
            yield return GateInput.Click();
            yield return Seconds(0.5f);
            var h = W.GetComponent<LoopHaul>();
            var flat = HgLane("0 packed");
            // from the flat before the ramp: on 20 degrees a sledge nobody holds slides off by itself
            var hill = HgLane("20 packed");
            hill.From.z = 1f;
            var deep = HgLane("0 deep 45");
            yield return HgEmpty("flat", flat);
            float flatEmpty = hgSpeed;
            yield return HgPull(h, "flat", flat, 5);
            float flatSpeed = hgSpeed;
            float flatKg = hgKg;
            float flatShare = hgShare;
            float flatLoose = hgLoose;
            // on the same 10 degrees up, down below, so the two can be compared
            yield return HgPull(h, "gentle slope", HgLane("10 packed"), 5);
            float gentleKg = hgKg;
            yield return HgPull(h, "uphill", hill, 5);
            float upKg = hgKg;
            float upSpeed = hgSpeed;
            float upShare = hgShare;
            yield return HgEmpty("uphill", hill);
            Check(upSpeed / hgSpeed < flatSpeed / flatEmpty - 0.03f, $"the load costs more of his speed uphill (x{upSpeed / hgSpeed:0.00} of the unloaded walk) than on the flat (x{flatSpeed / flatEmpty:0.00})");
            Check(hgUp > 0.08f && upKg > gentleKg && gentleKg > flatKg * 1.5f && upShare < flatShare - 0.02f, $"uphill the same load counts for {upKg:0.0} kg, on the flat {flatKg:0.0}: load share {upShare:0.000} against {flatShare:0.000}");
            var down = HgLane("10 packed", false);
            yield return HgPull(h, "downhill", down, 5);
            Check(hgKg < gentleKg * 0.6f && hgKg > 0f, $"downhill it counts for {hgKg:0.0} kg: far less than up, and it never pushes him");
            yield return HgPull(h, "loose snow", deep, 5);
            Check(hgLoose > flatLoose + 0.05f && hgKg > flatKg * 1.1f && hgShare < flatShare, $"in {hgLoose * 100f:0} cm of loose snow it counts for {hgKg:0.0} kg, in {flatLoose * 100f:0} cm {flatKg:0.0}");
            // ===== dragging, on the flat, 10 and 20 degrees =====
            var ten = HgLane("10 packed");
            ten.From.z = 1f;
            yield return HgDrag(h, "dragging on the flat", flat);
            float dragFlat = hgKg;
            float dragFlatSpeed = hgSpeed;
            yield return HgDrag(h, "dragging up 10 degrees", ten);
            float dragTen = hgKg;
            float dragTenSpeed = hgSpeed;
            yield return HgDrag(h, "dragging up 20 degrees", hill);
            Check(dragTen > dragFlat * 1.1f && hgKg > dragTen && dragTenSpeed < dragFlatSpeed && hgSpeed < dragTenSpeed, $"dragging: steeper counts more ({dragFlat:0.0}, {dragTen:0.0}, {hgKg:0.0} kg) and is slower ({dragFlatSpeed:0.00}, {dragTenSpeed:0.00}, {hgSpeed:0.00} m/s)");
            yield return HgEmpty("10 degrees", ten);
            Time.captureFramerate = 0;
            Done();
        }
    }
}
