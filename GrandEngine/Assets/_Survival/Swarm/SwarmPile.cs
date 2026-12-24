using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-PILE-1 (director 12-25: "should we make the swarm can climb up too?", a try, OFF by default): PILE-1's pile (12-20) made slow
    // and made to work at what he stands ON, not only at a wall.
    //   slow: one number, settings.pileSPer2M = seconds for each 2 m of height. The pile's height (Grow) rises at that pace while the
    //     bodies fill it: a layer opens when the pile has grown to it, the top ones go over when it has grown to the full height
    //   high: he stands on a rock, a ledge, an ice block, a stack of walls. The chasers run to its foot, pile there, and the top
    //     ones get onto the top (Perched), walk to him and bite. If he gets down they step off the edge after him
    // With pileOn off nothing here runs. With pileSPer2M 0 the wall pile is PILE-1's own (quick), and nothing piles at what he stands on.
    public sealed partial class SwarmRig
    {
        bool SlowPile => settings.pileOn && settings.pileSPer2M > 0f;
        // ---------------- how high a slow pile is ----------------
        float PileH(Pile P) => P.High ? P.Top - P.Face.y : wallTop[P.Cell] - P.Face.y;
        // the layer the top one must stand on to scrabble over the edge
        int PileNeed(Pile P) => Mathf.Clamp(Mathf.CeilToInt((PileH(P) - settings.pileReachM) / Mathf.Max(0.1f, settings.pileLayerM) - 1e-3f), 0, Mathf.FloorToInt(settings.pileMaxM / Mathf.Max(0.1f, settings.pileLayerM) + 1e-3f));
        int CapOf(Pile P) => !SlowPile ? PileCap : (Mathf.Min(PileNeed(P), Mathf.FloorToInt(P.Grow / Mathf.Max(0.1f, settings.pileLayerM) + 1e-3f)) + 1) * PileN;
        void PilesGrow(float dt)
        {
            if (!SlowPile) return; float step = 2f / settings.pileSPer2M * dt;
            foreach (var P in piles)
            {   // no higher than the bodies in it can hold: full layers, or the whole height once one stands on the last layer
                float hold = P.M.Count > PileNeed(P) * PileN ? PileH(P) : P.M.Count / PileN * settings.pileLayerM;
                P.Grow = Mathf.Min(hold, P.Grow + step);
            }
            // less than one layer beside a bigger wall pile that wants bodies: it breaks up and they go there
            Pile small = null; foreach (var P in piles) { if (P.High || P.M.Count >= PileN) continue; foreach (var q in piles) if (q != P && !q.High && q.M.Count >= PileN && q.M.Count < CapOf(q) && (q.Face - P.Face).sqrMagnitude < 25f) small = P; }
            if (small != null) PileBreak(small);
        }
        bool SlowReady(Pile P, int layer) => layer >= PileNeed(P) && P.Grow >= PileH(P) - 1e-3f && PileNeed(P) * settings.pileLayerM + settings.pileReachM >= PileH(P) - 1e-3f;
        public float PileGrown => Biggest()?.Grow ?? 0f; // read-outs (gates)
        public float PileHeight => Biggest() is Pile b ? PileH(b) : 0f;

        // ---------------- he stands on something ----------------
        public bool HighOn { get; private set; }  // he stands on something they must pile up to
        public Vector3 HighFace => hFace; public Vector3 HighIn => hIn; public float HighTop => hTop; public string HighWhy { get; private set; } = "";
        Vector3 hFace, hIn, hLand, hFoot; float hTop, hUpFrom = -1f, hUpSeen = -9f, hLook = -9f;
        readonly RaycastHit[] hHits = new RaycastHit[24];
        const float HighMinM = 1.2f; public string PileSaid = ""; // read-out (gates): why a pile last lost bodies
        // the highest thing a body can stand on at (x, z), looking down from fromY (the ground, or a collider's top); machines, him and loose things do not count
        float TopAt(float x, float z, float fromY)
        {
            float gy = Host.Ground.SurfaceHeight(x, z), best = gy; if (fromY <= gy) return gy;
            int n = Physics.RaycastNonAlloc(new Vector3(x, fromY, z), Vector3.down, hHits, fromY - gy, ~0, QueryTriggerInteraction.Ignore); var pl = Host.Player ? Host.Player.transform : null;
            for (int i = 0; i < n; i++) if (Counts(hHits[i].collider, pl)) best = Mathf.Max(best, hHits[i].point.y);
            return best;
        }
        bool Counts(Collider c, Transform pl)
        {
            var t = c.transform; if (t.IsChildOf(transform) || (pl && t.IsChildOf(pl))) return false;
            if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) return false; return !c.GetComponentInParent<SwarmBreaker>();
        }
        void HighLook(Vector3 me)
        {
            if (!SlowPile || !Host.Player) { HighOn = false; hUpFrom = -1f; return; }
            float now = Time.time; if (now - hLook < 0.15f) return; hLook = now;
            float top = TopAt(me.x, me.z, me.y + 0.6f); bool stands = me.y - top < 0.35f;
            if (HighOn)
            {   // the same place while he is on that top (a jump of a second counts as on it)
                var d = me - hLand; d.y = 0f; bool same = d.magnitude < 6f && Mathf.Abs(top - hLand.y) < 1f && TopAt(hLand.x, hLand.z, hLand.y + 0.4f) > hLand.y - 0.5f;
                if (same) { hUpSeen = now; return; }
                if (now - hUpSeen < 1f && top > hLand.y - 1f) return;
                HighOn = false; hUpFrom = -1f; HighWhy = "he left it"; PileSaid = $"he left it: {d.magnitude:0.0} m off, top {top - hLand.y:0.00}"; return;
            }
            if (!stands) return; if (hUpFrom < 0f) hUpFrom = now; if (now - hUpFrom < 0.7f) return;
            // the nearest chaser on the ground says which side
            int nk = -1; float nd = 25f * 25f; for (int k = 0; k < Count; k++) if (alive[k] != 0 && Doing[k] == Mode.Chase && !Air(k)) { var d = Pos[k] - me; d.y = 0f; if (d.sqrMagnitude < nd) { nd = d.sqrMagnitude; nk = k; } }
            if (nk < 0) { HighWhy = "no chaser on the ground within 25 m"; return; }
            if (top - Host.Ground.SurfaceHeight(me.x, me.z) < 0.3f)
            {   // he stands on the ground itself (a ledge): only if no way round leads up to him
                var fl = FollowPlayer ? main : toPlayer; if (!fl.Ready || !InWindow(Pos[nk]) || fl.Cost[Idx(Pos[nk])] != int.MaxValue) { HighWhy = "on the ground, they can walk to him"; return; }
            }
            var b = Pos[nk] - me; float a0 = Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg; HighWhy = "no edge found";
            for (int i = 0; i < 24; i++) { float off = (i + 1) / 2 * 15f * ((i & 1) == 0 ? 1f : -1f); if (Edge(me, Quaternion.Euler(0f, a0 + off, 0f) * Vector3.forward)) { HighOn = true; hUpSeen = now; HighWhy = "piling"; return; } }
        }
        // out from him along dir to where the top ends in a steep drop to the ground: the face, the way in, the landing place on the top
        bool Edge(Vector3 me, Vector3 dir)
        {
            float walk = me.y; var g = Host.Ground;
            for (float s = 0.1f; s <= 6f; s += 0.1f)
            {
                var p = me + dir * s; if (!g.Contains(p.x, p.z)) return false; float gy = g.SurfaceHeight(p.x, p.z), t = TopAt(p.x, p.z, walk + 0.6f);
                if (t - gy > 0.3f || gy > me.y - HighMinM) { if (Mathf.Abs(t - walk) < 0.6f) walk = t; continue; } // still on it (or a step on its way down)
                var fw = p + dir * 0.3f; if (s < 5.7f && g.Contains(fw.x, fw.z) && gy - g.SurfaceHeight(fw.x, fw.z) > 0.12f) continue; // an earth bank: on to its foot
                var back = p - dir * 1.3f; if (TopAt(back.x, back.z, me.y + 0.6f) - gy < HighMinM) return false; // a slope, no edge
                var face = p; var into = -dir; var foot = new Vector3(p.x, gy + 0.5f, p.z) + dir * 0.6f; float best = 9f; int n = Physics.RaycastNonAlloc(foot, -dir, hHits, 2.2f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    if (hHits[i].distance >= best || hHits[i].distance <= 0f || !Counts(hHits[i].collider, Host.Player.transform)) continue; var nm = hHits[i].normal; nm.y = 0f; if (nm.sqrMagnitude < 0.05f) continue; nm.Normalize();
                    if (Vector3.Dot(nm, dir) < 0.3f) continue; best = hHits[i].distance; face = hHits[i].point; into = -nm;
                }
                face.y = g.SurfaceHeight(face.x - into.x * 0.4f, face.z - into.z * 0.4f);
                for (float inM = 0.5f; inM <= 1.7f; inM += 0.2f)
                {   // a leaning face: further in, till the top carries
                    var land = face + into * inM; land.y = TopAt(land.x, land.z, me.y + 0.6f); if (land.y - face.y < HighMinM || Mathf.Abs(land.y - me.y) > 1f) continue;
                    if (land.y - face.y > settings.pileMaxM + settings.pileReachM) { HighWhy = $"too high ({land.y - face.y:0.0} m)"; return false; }
                    var ft = face - into * 1f; if (!InWindow(ft)) return false; var oc = OpenNear(CellOf(ft)); var om = CellMid(oc.y * fnx + oc.x) - ft; om.y = 0f; if (om.magnitude > 2.2f || wall[oc.y * fnx + oc.x] != 0) break; // no room for a pile there
                    hFace = face; hIn = into; hLand = land; hTop = land.y; hFoot = ft; return true;
                }
                return false;
            }
            return false;
        }
        // one of the chasers near the foot joins the pile there; false: it runs on (or waits its turn: the pile is as full as it has grown)
        bool HighPress(int k, Vector3 p)
        {
            var d = p - hFace; d.y = 0f; if (d.magnitude > settings.pileFaceM || Downed(k)) return false; float now = Time.time;
            if (now - pressSeen[k] > 0.25f) pressFrom[k] = now; pressSeen[k] = now; if (FirstPressT < 0f) FirstPressT = now;
            if (now - pressFrom[k] < settings.pilePressS) return false;
            Pile P = null; foreach (var q in piles) if (q.High && (q.Face - hFace).sqrMagnitude < 0.01f) P = q;
            if (P == null) { P = new Pile { Cell = -1, High = true, Top = hTop, In = hIn, Side = Vector3.Cross(Vector3.up, hIn), Face = hFace }; piles.Add(P); }
            if (P.M.Count >= CapOf(P)) return false;
            Join(P, k, p, now); return true;
        }
        // a slow wall pile that has grown past the bodies in it calls the ones near its foot (else only the few with a bite ticket press the
        // wall, the ring hunters circle outside it and the pile stops at 6 of 9 bodies: seen 12-24)
        readonly int[] helpT = new int[Max];
        bool PileHelp(int k, Vector3 p, out Vector3 foot, out bool joined)
        {
            foot = p; joined = false; if (!SlowPile || Downed(k)) return false;
            foreach (var P in piles) { if (P.High || P.M.Count >= CapOf(P)) continue; var d = p - P.Face; d.y = 0f; if (d.sqrMagnitude > 36f) continue;
                bool near = Vector3.Dot(d, P.In) < 0f; foot = near ? P.Face + P.In * 0.5f : P.Face - P.In * 1.2f; helpT[k] = Time.frameCount; // round the corner: to before its foot first
                if (near && d.magnitude <= settings.pileFaceM)
                {   // near its foot it climbs on, as at a high place (behind the pile it never touches the wall itself)
                    float now = Time.time; if (now - pressSeen[k] > 0.25f) pressFrom[k] = now; pressSeen[k] = now; if (now - pressFrom[k] >= settings.pilePressS) { Join(P, k, p, now); joined = true; }
                }
                return true;
            }
            return false;
        }
        // the top one of a high pile gets onto the top, to a free place by the edge
        bool StartOnto(int k, Pile P, Vector3 from)
        {
            if (P.Busy > Time.time) return false;
            for (int i = 0; i < 5; i++)
            {
                var q = hLand + P.Side * ((i + 1) / 2 * 0.9f * ((i & 1) == 0 ? 1f : -1f)); q.y = TopAt(q.x, q.z, hTop + 0.6f); if (Mathf.Abs(q.y - hTop) > 0.6f || !PerchFree(k, q, 0.85f)) continue;
                climbA[k] = from; climbB[k] = q; climbTop[k] = Mathf.Max(hTop, q.y) + BellyM * 0.5f; climbT0[k] = Time.time; Climbs++; P.Busy = Time.time + settings.climbWallS * 0.8f; aimCell[k] = -1; perch[k] = 1;
                Sfx.Play("swarm_scrabble_wood", from, 0.8f, Random.Range(0.9f, 1.1f)); return true;
            }
            return false; // no room up there: it waits on the pile
        }

        // ---------------- up on what he stands on ----------------
        readonly byte[] perch = new byte[Max]; readonly float[] pileDropDur = new float[Max];
        public bool Perched(int k) => k >= 0 && k < Max && perch[k] != 0 && climbT0[k] <= 0f;
        public int PerchedN { get { int n = 0; for (int k = 0; k < Count; k++) if (alive[k] != 0 && Perched(k)) n++; return n; } }
        bool PerchFree(int k, Vector3 q, float r)
        {
            for (int o = 0; o < Count; o++) { if (o == k || alive[o] == 0 || perch[o] == 0) continue; var d = (climbT0[o] > 0f ? climbB[o] : Pos[o]) - q; d.y = 0f; if (d.sqrMagnitude < r * r) return false; }
            return true;
        }
        void PerchFall(int k)
        {
            var p = Pos[k]; perch[k] = 0; pileFrom[k] = p; pileDropDur[k] = Mathf.Max(0.1f, Mathf.Sqrt(2f * Mathf.Max(0f, p.y - Host.Ground.SurfaceHeight(p.x, p.z)) / 9.8f)); pileDropTo[k] = Time.time + pileDropDur[k]; pressFrom[k] = -1f; pressSeen[k] = -9f; Vel[k] = Vector3.zero;
        }
        bool PerchStep(int k, float dt, Vector3 me)
        {
            if (perch[k] == 0) return false; var p = Pos[k]; float under = TopAt(p.x, p.z, p.y + 0.6f);
            if (!settings.pileOn || p.y - under > 0.7f) { PerchFall(k); return true; } // switched off, or what it stood on is gone
            if (!HighOn && under - Host.Ground.SurfaceHeight(p.x, p.z) < 0.05f && InWindow(p) && open[Idx(p)] != 0) { perch[k] = 0; return false; } // on the ground itself (a ledge's top): it runs as any other
            p.y = under; var to = (Leaving[k] && HasRunTo[k] != 0 ? RunTo[k] : HighOn || Doing[k] == Mode.Chase ? me : Target) - p; to.y = 0f; float dist = to.magnitude; var v = Vector3.zero;
            if (dist > (HighOn ? 0.95f : 0.1f))
            {
                var dir = to / dist; float run = speed[k] * 0.6f;
                for (int i = 0; i < 5 && v == Vector3.zero; i++)
                {   // straight at him, else round another one; over the edge only when he is not up here
                    var dv = Quaternion.Euler(0f, (i + 1) / 2 * 35f * ((i & 1) == 0 ? 1f : -1f), 0f) * dir; var q = p + dv * Mathf.Max(0.05f, run * dt); var ah = p + dv * 0.3f;
                    if (!PerchClear(k, p, q)) continue; float t = TopAt(ah.x, ah.z, p.y + 0.6f); if (t > p.y + 0.55f || (HighOn && t < p.y - 0.6f)) continue; v = dv * run;
                }
            }
            p += v * dt; Pos[k] = p; Vel[k] = v; gait[k] += v.magnitude * dt * settings.stepsPerM * Mathf.PI * 2f;
            if (dist > 0.05f) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, settings.turnDeg * dt);
            return true;
        }
        // a step that brings it no nearer to another one up there than 0.85 m
        bool PerchClear(int k, Vector3 p, Vector3 q)
        {
            for (int o = 0; o < Count; o++)
            {
                if (o == k || alive[o] == 0 || perch[o] == 0) continue; var a = Pos[o] - p; var b = Pos[o] - q; a.y = b.y = 0f; if (b.sqrMagnitude < 0.85f * 0.85f && b.sqrMagnitude < a.sqrMagnitude) return false;
            }
            return true;
        }
    }
}
