using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 step 3, the hook part: the pieces of OTHER files in the hammer (Loop/BuildExtras.cs, home's). Behind grid.frame; with
    // the switch off the list is never read.
    //   - Every IBuildExtra in BuildExtras.All is offered after the builder's own pieces: on the wheel and in the menu, in the column
    //     of its row's family in pieces.csv (no row, or no family: "camp"). An owner is in the list only while its own switch is on.
    //   - One that stands where he aims (IBuildExtraAt): the builder aims (the ground, a floor of his, any solid floor under the
    //     crosshair such as the hull's), turns it with R (a quarter turn; it faces the way he looks), draws its box as the ghost
    //     (Size), asks OkAt every frame, calls SetAt on the left mouse and says BuildExtras.SayPlaced after a set that worked.
    //   - One that aims by its own rule (IBuildExtra alone, the hearth): Ok every frame, Set on the left mouse; no ghost and no
    //     SayPlaced from here (the builder has no foot or yaw for it: its owner says it).
    //   - The right mouse, whatever piece is held: first the extras are asked (BackAt with what is under the crosshair for the first
    //     kind, Back for the second); the first that says "one of mine" ends it. Else the builder's own take down, as before.
    //   - The builder tests for IBuildExtraAt FIRST and calls only OkAt, SetAt, BackAt on those (the owner's rule).
    //   - What it costs, its body, its save, the machines' map: the owner's.
    public sealed partial class GridBuild
    {
        IBuildExtra extra; int extraTurn; Vector3 extraFoot; float extraYaw; Transform ghostExtra;
        public IBuildExtra HeldExtra => Holding == Piece.Extra ? extra : null;
        public Vector3 ExtraFoot => extraFoot; public float ExtraYaw => extraYaw; public bool ExtraGhost => ghostExtra && ghostExtra.gameObject.activeSelf;
        public int ExtrasSet, ExtrasBack, ExtraRefusals; public string LastExtraWhy = "";

        /// <summary>The menu column of another file's piece: its row's family in pieces.csv; without one: camp</summary>
        public static string FamilyOf(IBuildExtra x) { var r = x != null ? PieceRow(x.Id) : null; string f = r != null ? r.Text("family") : ""; return string.IsNullOrEmpty(f) || System.Array.IndexOf(MenuFamilies, f) < 0 ? "camp" : f; }
        public List<IBuildExtra> MenuExtras(string family) { var l = new List<IBuildExtra>(); if (FrameOn) foreach (var x in BuildExtras.All) if (x != null && FamilyOf(x) == family) l.Add(x); return l; }
        public void HoldExtra(IBuildExtra x) { if (x == null || !BuildExtras.All.Contains(x)) return; Holding = Piece.Extra; extra = x; extraTurn = 0; stairTurn = 0; }
        string HeldName => Holding == Piece.Extra ? (extra != null ? extra.Name : "") : Holding == Piece.Beam && aimBLen == 1 ? "BEAM 1 M" /* BEAM-1: the short beam the aim fell back to */ : Name(Holding);
        string HeldCost => Holding == Piece.Extra ? (extra != null ? extra.Cost : "") : Cost(Holding);
        string HeldPay => Holding == Piece.Extra ? (extra != null ? extra.Cost : "") : PayLine(Holding);
        bool HeldTurns => Holding == Piece.Stair || IsFramePiece(Holding) && aimTurns /* BEAM-1 fault 7; walk 2: only where R works */ || (Holding == Piece.Extra && extra is IBuildExtraAt);

        // the wheel: the builder's pieces in today's order, then the others' in the list's order
        void StepWithExtras(int by)
        {
            var xs = BuildExtras.All; int n = HammerOrder.Length + xs.Count;
            int i = Holding == Piece.Extra ? HammerOrder.Length + Mathf.Max(0, xs.IndexOf(extra)) : Mathf.Max(0, System.Array.IndexOf(HammerOrder, Holding));
            i = ((i + by) % n + n) % n;
            if (i < HammerOrder.Length) { Holding = HammerOrder[i]; extra = null; } else { Holding = Piece.Extra; extra = xs[i - HammerOrder.Length]; extraTurn = 0; }
            stairTurn = 0; SayPiece(); Sfx.Play("pickup_rustle", Me, 0.25f, 1.3f);
        }
        // its owner's switch went off (it left the list) while it was held: back to a piece of the builder's
        void ExtraStillThere() { if (Holding == Piece.Extra && (extra == null || !BuildExtras.All.Contains(extra))) { extra = null; Holding = Slabs.Count == 0 ? Piece.Slab : Piece.Wall; SayPiece(); } }

        // what the crosshair rests on: the nearer of the land and a solid that can be stood on (a floor, the hull's floor)
        bool ExtraPoint(Ray ray, out Vector3 at, out Collider hit)
        {
            at = default; hit = null; float lo = 0f, hi = -1f, step = 0.25f;
            for (float d = 0.5f; d < 40f; d += step) { var q = ray.GetPoint(d); if (q.y <= G(q.x, q.z)) { hi = d; lo = d - step; break; } }
            if (hi >= 0f) for (int k = 0; k < 6; k++) { float m = (lo + hi) * 0.5f; var q = ray.GetPoint(m); if (q.y > G(q.x, q.z)) lo = m; else hi = m; }
            float best = hi >= 0f ? hi : float.MaxValue; var pl = one.Valley.Player.transform;
            foreach (var h in Physics.RaycastAll(ray, Mathf.Min(best, 40f), ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.distance >= best || h.normal.y < 0.6f || h.collider.transform.IsChildOf(pl) || (root && h.collider.transform.IsChildOf(ghost))) continue;
                best = h.distance; hit = h.collider;
            }
            if (best == float.MaxValue) return false;
            at = ray.GetPoint(best); return true;
        }
        Collider UnderCrosshair(Ray ray)
        {
            Collider c = null; float best = reachM + 6f; var pl = one.Valley.Player.transform;
            var keep = rig && rig.Hold ? rig.Hold.KeepOut : null; // JOINT-16: his body keep-out (the hold rig's capsule round him) and what he holds are his, as for the torch
            foreach (var h in Physics.RaycastAll(ray, best, ~0, QueryTriggerInteraction.Ignore)) { if (h.distance >= best || h.collider.transform.IsChildOf(pl) || h.collider == keep || h.collider.GetComponentInParent<GE.Survival.Hold.HoldPiece>()) continue; best = h.distance; c = h.collider; }
            return c;
        }
        Ray AimRayNow() { var cam = one.Valley.Camera; return cam ? cam.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward); }

        // Aim() for a held piece of another file
        void ExtraAim()
        {
            if (extra is IBuildExtraAt at)
            {
                if (!ExtraPoint(AimRayNow(), out extraFoot, out _)) { aimWhy = "aim at the ground or a floor"; return; }
                aimAt = extraFoot; aimHas = true; extraYaw = Mathf.Repeat(CamYaw() + extraTurn * 90f, 360f);
                if (Vector3.Distance(Flat(extraFoot), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return; }
                aimOk = at.OkAt(extraFoot, extraYaw, out string why); aimWhy = aimOk ? "" : (string.IsNullOrEmpty(why) ? "it cannot stand here" : why);
            }
            else if (extra != null) { aimOk = extra.Ok(out string why); aimWhy = aimOk ? "" : (string.IsNullOrEmpty(why) ? "not here" : why); }
        }
        void ExtraGhostTick()
        {
            bool show = FrameOn && Holding == Piece.Extra && aimHas && extra is IBuildExtraAt && !menuOpen;
            if (!show) { if (ghostExtra) ghostExtra.gameObject.SetActive(false); return; }
            if (!ghostExtra)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "ghost of another file's piece"; Destroy(g.GetComponent<Collider>());
                ghostExtra = g.transform; ghostExtra.SetParent(root, false);
            }
            var size = ((IBuildExtraAt)extra).Size; size = new Vector3(Mathf.Max(0.05f, size.x), Mathf.Max(0.05f, size.y), Mathf.Max(0.05f, size.z));
            ghostExtra.gameObject.SetActive(true); ghostExtra.localScale = size;
            ghostExtra.SetPositionAndRotation(extraFoot + Vector3.up * (size.y * 0.5f), Quaternion.Euler(0f, extraYaw, 0f));
            ghostExtra.GetComponent<MeshRenderer>().sharedMaterial = aimOk ? ghostOk : ghostNo;
        }
        // the left mouse with a piece of another file held
        void ExtraLeft()
        {
            if (extra == null) return; string why;
            if (extra is IBuildExtraAt at)
            {
                if (!aimHas || !aimOk) { ExtraRefusals++; LastExtraWhy = aimWhy; Say($"{extra.Name}: {aimWhy}"); return; }
                at.SetAt(extraFoot, extraYaw, out why);
                if (!string.IsNullOrEmpty(why)) { ExtraRefusals++; LastExtraWhy = why; Say($"{extra.Name}: {why}"); return; }
                ExtrasSet++; LastExtraWhy = ""; BuildExtras.SayPlaced(extra.Id, extraFoot, extraYaw); Say($"{extra.Name} set"); return;
            }
            extra.Set(out why);
            if (!string.IsNullOrEmpty(why)) { ExtraRefusals++; LastExtraWhy = why; Say($"{extra.Name}: {why}"); return; }
            ExtrasSet++; LastExtraWhy = ""; Say($"{extra.Name} set");
        }
        // the right mouse: is it one of another file's pieces? true = it was theirs (taken back, or refused with their word)
        bool ExtraRight()
        {
            var xs = BuildExtras.All; if (xs.Count == 0) return false; Collider c = null; bool looked = false;
            for (int i = 0; i < xs.Count; i++)
            {
                var x = xs[i]; if (x == null) continue; bool mine; string why;
                if (x is IBuildExtraAt at) { if (!looked) { c = UnderCrosshair(AimRayNow()); looked = true; } if (!c) continue; mine = at.BackAt(c, out why); }
                else mine = x.Back(out why);
                if (!mine) continue;
                if (string.IsNullOrEmpty(why)) { ExtrasBack++; LastExtraWhy = ""; Say($"{x.Name} taken back"); } else { ExtraRefusals++; LastExtraWhy = why; Say($"{x.Name}: {why}"); }
                return true;
            }
            return false;
        }
    }
}
