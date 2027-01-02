using System.Collections;
using System.Collections.Generic;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // The office's tip afadeacc5 (the Lead 2 Jan 2027): right mouse on a floor that lies on a beam takes the floor; the beam's bare end,
    // its side and its underside still take the beam. Every line is a real right mouse hold; what went is read from the piece itself.
    // Called from RunBeamSide. FORCED: he is put on the floor he stands on; the high row is built by call; a piece that was taken is
    // put back by call before the next click.
    public static partial class HudGate
    {
        static int brFloorOk, brFloorAll, brBeamOk, brBeamAll;

        // his own view, without the ghost and without machines
        static IEnumerator BrShot(string name)
        {
            foreach (var pat in Object.FindObjectsByType<GE.Survival.CrashWatch.CrashWatchPatrol>(FindObjectsSortMode.None))
                TakeOut(pat);
            yield return Frames(2);
            bwDue.Add(() => BwNoGhost(() => BwWrite(name, O.Valley.Camera.transform.position, O.Valley.Camera.transform.rotation)));
            while (bwDue.Count > 0)
                yield return null;
        }

        static GridBeam BrBeamAt(Vector2Int k, int a)
        {
            foreach (var b in fdG.BeamsOf(bwS))
                if (b && !b.Brace && !b.Falling && b.A == a && (b.K0 == k || b.K1 == k))
                    return b;
            return null;
        }

        // one hold of the right mouse at a point; the floor at fk or the beam under it must go, and nothing else
        static IEnumerator BrClick(string what, Vector2 stand, Vector3 look, float up, Vector2Int fk, int a, int lv, bool wantFloor, string shot = "")
        {
            var g = fdG;
            if (!g.FloorAt(bwS, fk, lv))
                g.SetFloor(bwS, fk, lv, g.BaseY(bwS, fk, lv));
            yield return Frames(3);
            var fl = g.FloorAt(bwS, fk, lv);
            var bm = BrBeamAt(fk, a);
            bsOff = false;
            if (up >= 0f)
                yield return BsUp(stand, look, up);
            else
                yield return BwGo(stand, look, 0.1f);
            if (!fl || !bm || bsOff)
            {
                Say(false, $"{what}: the floor, the beam or his footing is missing ({(bool)fl}, {(bool)bm}, off {bsOff})");
                bsWords.Clear();
                yield break;
            }
            var (k0, d, len) = (bm.K0, bm.D, bm.Len);
            var before = BwCount();
            if (shot != "")
                yield return BrShot(shot + "_before");
            yield return RightFor(0, 0.8);
            yield return Frames(6);
            bool floorGone = !fl;
            bool beamGone = !bm;
            var after = BwCount();
            bool one = before.beams - after.beams + before.floors - after.floors == 1 && before.walls == after.walls && before.blocks == after.blocks;
            bool ok = one && floorGone == wantFloor && beamGone != wantFloor;
            if (wantFloor)
            {
                brFloorAll++;
                brFloorOk += ok ? 1 : 0;
            }
            else
            {
                brBeamAll++;
                brBeamOk += ok ? 1 : 0;
            }
            Say(ok, $"REAL CLICK {what}: wanted the {(wantFloor ? "FLOOR" : "BEAM")}; the floor {(floorGone ? "went" : "stands")}, the beam {(beamGone ? "went" : "stands")}; {before} -> {after}; he reads '{g.LastLine}'");
            if (shot != "")
                yield return BrShot(shot + "_after");
            if (beamGone)
                g.SetBeam(bwS, k0, a, d, lv, len);
            yield return Frames(3);
        }

        // the low row of RunBeamSide: floors at r 2 on the beam and on both sides of it; the beam's end (r 3) is bare
        static IEnumerator BrLow(string name, Vector2Int o, int a, int lv, float top)
        {
            Vector2 Put(float r, float q) => (Vector2)o + (a == 0 ? new Vector2(r, q) : new Vector2(q, r));
            Vector3 P(float r, float q, float y) => BwAt(Put(r, q), y);
            var fk = o + (a == 0 ? V2(2, 0) : V2(0, 2));
            string pic = a == 0 ? "5_floor_taken" : "";
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BrClick($"{name}, on the floors, the floor's middle", Put(2f, 1.2f), P(2f, 0f, top), top, fk, a, lv, true, pic);
            yield return BrClick($"{name}, on the floors, the middle, other side", Put(2f, -1.2f), P(2f, 0f, top), top, fk, a, lv, true);
            yield return BrClick($"{name}, on the floors, over the beam, 30 cm along", Put(2f, 1.2f), P(2.3f, 0f, top), top, fk, a, lv, true);
            yield return BrClick($"{name}, on the floors, over the beam, 30 cm back", Put(2f, -1.2f), P(1.7f, 0f, top), top, fk, a, lv, true);
            yield return BrClick($"{name}, on the floors, 5 cm from the floor's end", Put(2f, 1.2f), P(2.45f, 0f, top), top, fk, a, lv, true);
            yield return BrClick($"{name}, on the floors, the beam's bare end, its top", Put(2f, 1.2f), P(3.2f, 0f, top), top, fk, a, lv, false, a == 0 ? "6_bare_end_taken" : "");
            yield return BrClick($"{name}, on the floors, the bare beam 10 cm past the floor", Put(2f, 1.2f), P(2.6f, 0f, top), top, fk, a, lv, false);
            yield return BrClick($"{name}, from the snow, the bare end's face", Put(5.5f, 0.3f), P(3.5f, 0f, top - 0.11f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, from the snow, the bare end's side", Put(3.2f, 3f), P(3.2f, 0.11f, top - 0.14f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, from the snow, the bare end's side, other side", Put(3.2f, -3f), P(3.2f, -0.11f, top - 0.14f), -1f, fk, a, lv, false);
        }

        // a row over his head with one floor on it: the beam from below
        static IEnumerator BrHigh(bool block, Vector3 site, Vector2Int o, int a)
        {
            string name = a == 0 ? "high row along x" : "high row along z";
            Log($"--- {name}: right mouse from the snow under it");
            yield return BsBuild(block, site);
            if (bwS == null)
                yield break;
            var g = fdG;
            Vector2 Put(float r, float q) => (Vector2)o + (a == 0 ? new Vector2(r, q) : new Vector2(q, r));
            Vector3 P(float r, float q, float y) => BwAt(Put(r, q), y);
            var fk = o + (a == 0 ? V2(2, 0) : V2(0, 2));
            var c = g.SetColumn(bwS, o, GridBuild.Piece.ColumnTall);
            if (!c)
            {
                Say(false, $"{name}: the column ({g.LastLine})");
                yield break;
            }
            int lv = c.Level + 2;
            float Top() => g.BaseY(bwS, o, lv) - bwS.Level0;
            for (int i = 0; i < 6 && Top() < 2.95f; i++)
                if (g.SetWall(bwS, o, lv) is GridWall w && w)
                    lv = w.Level + 2;
            g.SetBeam(bwS, o, a, 1, lv, 2);
            g.SetBeam(bwS, fk, a, 1, lv, 2);
            float top = Top();
            yield return Kept(1);
            yield return BwPick(GridBuild.Piece.Floor);
            yield return BwGo(Put(2f, 3f), P(2f, 0f, top), 0.1f);
            Log($"   the row's top is {top:0.0} m up, his eye {O.Valley.Camera.transform.position.y - bwS.Level0:0.0} m; the build {BwCount()}");
            yield return BrClick($"{name}, the beam's side under the floor", Put(2f, 3f), P(2f, 0.11f, top - 0.15f), -1f, fk, a, lv, false, a == 0 ? "7_beam_taken_from_the_side" : "");
            yield return BrClick($"{name}, the beam's side under the floor, other side", Put(2f, -3f), P(2f, -0.11f, top - 0.15f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the beam's underside under the floor", Put(2f, 1.8f), P(2f, 0f, top - 0.21f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the beam's underside, other side", Put(2.3f, -1.8f), P(2.2f, 0f, top - 0.21f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the bare end's underside", Put(3.2f, 1.8f), P(3.2f, 0f, top - 0.21f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the bare end's side", Put(3.2f, 3f), P(3.2f, 0.11f, top - 0.11f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the bare end's face", Put(5.5f, 0.2f), P(3.5f, 0f, top - 0.11f), -1f, fk, a, lv, false);
            yield return BrClick($"{name}, the floor's underside beside the beam", Put(2f, 3f), P(2f, 0.35f, top - 0.08f), -1f, fk, a, lv, true);
            yield return BrClick($"{name}, the floor's edge", Put(2f, 3f), P(2f, 0.5f, top - 0.04f), -1f, fk, a, lv, true);

            // how much of the beam's side under the floor says floor (only the look, no click)
            if (!g.FloorAt(bwS, fk, lv))
                g.SetFloor(bwS, fk, lv, g.BaseY(bwS, fk, lv));
            yield return Frames(3);
            var says = new List<string>();
            foreach (float s in new[] { 1.8f, 3f })
            {
                string line = "";
                for (int cm = 9; cm <= 21; cm++)
                {
                    yield return BwGo(Put(2f, s), P(2f, 0.11f, top - cm * 0.01f), 0.05f);
                    line += g.AimedBeam() ? "B" : "f";
                }
                says.Add($"he stands {s:0.0} m off: {line}");
            }
            Log($"   COUNT {name}: the beam's side from 9 to 21 cm under the top, 1 cm a step (B beam, f floor or nothing): {string.Join("; ", says)}");
        }

        static void BrSum()
        {
            Log($"   SUM of the real clicks: the floor wanted {brFloorOk} of {brFloorAll}; the beam wanted {brBeamOk} of {brBeamAll}");
        }
    }
}
