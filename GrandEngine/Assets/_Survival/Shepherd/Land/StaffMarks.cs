using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // WHAT THE GROUND ANSWERS TO THE DRAGGED STAFF (every action answers): in snow a furrow that stays as every print does, snow thrown up and the drag's loop; bare soil a shallow scratch; ice chips and a thin sound, no furrow;
    // rock sparks and knocks, no furrow; a built floor splinters, no furrow. The sounds are stand-ins: Sound hangs its own on Dragging, which names the ground and the speed.
    public sealed class StaffMarks
    {
        readonly LandFeel land; readonly IGroundHost host; readonly ShepherdNumbers n; readonly int id; Vector3 last; bool on; float knockM; AudioSource loop;
        /// <summary>Each frame it drags: over what, where, m/s. The hook for the drag sound of each ground</summary>
        public Action<DragOn, Vector3, float> Dragging; public DragOn Over { get; private set; } public readonly float[] Metres = new float[5]; public int Furrows { get; private set; }
        public StaffMarks(LandFeel feel, IGroundHost groundHost, ShepherdNumbers numbers, int machine) { land = feel; host = groundHost; n = numbers; id = machine; }
        public void Drag(Vector3 at, Vector3 dir, float ms, bool end)
        {
            Over = land.Under(at); Dragging?.Invoke(Over, at, ms); if (loop == null) loop = Sfx.Loop("drag_wood_snow_loop", "shepherd staff " + id); bool soft = Over == DragOn.Snow || Over == DragOn.Soil; if (loop) { loop.pitch = Over == DragOn.Snow ? 0.7f : 0.95f; Sfx.SetLoop(loop, soft ? Mathf.Clamp01(ms / 1.2f) * 0.55f : 0f, at); }
            if (!on || (at - last).sqrMagnitude > 1f) { on = true; last = at; return; } float m = new Vector2(at.x - last.x, at.z - last.z).magnitude; if (m < 0.12f) return; var way = (at - last) / m; way.y = 0f; Metres[(int)Over] += m; knockM += m;
            if (soft)
            {
                var pr = land.Prints; float deep = Over == DragOn.Snow ? land.Sink(at) : 0.03f; if (pr && pr.Data != null && deep > 0.01f) for (float u = 0.12f; u <= m + 0.001f; u += 0.12f) { var p = Vector3.Lerp(last, at, u / m); if (pr.PressSole(p, way, 0.16f, n.staffFurrowHalfM, host.Ground.SurfaceHeight(p.x, p.z) - deep, 0.12f) > 0) Furrows++; }
                if (knockM > 0.3f) { knockM = 0f; if (Over == DragOn.Snow) FightBits.Burst(FightBits.Puff.Snow, at, Vector3.up, 2, 0.9f, 0.05f, 0.6f); }
            }
            else if (knockM > 0.45f)
            {
                knockM = 0f; if (Over == DragOn.Rock) { Sfx.Play("bullet_hit_metal", at, 0.22f, 0.55f); FightBits.Burst(FightBits.Puff.Spark, at, Vector3.up, 4, 1.6f, 0.025f); }
                else if (Over == DragOn.Ice) { Sfx.Play("ice_crack_big", at, 0.12f, 1.9f); FightBits.Burst(FightBits.Puff.Snow, at, Vector3.up, 2, 1f, 0.03f); }
                else { Sfx.Play("cant_thud", at, 0.3f, 0.8f); FightBits.Burst(FightBits.Puff.Wood, at, Vector3.up, 2, 1f, 0.03f); }
            }
            last = at;
        }
        /// <summary>It fell back onto the ground</summary>
        public void Fell(Vector3 at, float ms)
        {
            Over = land.Under(at); float v = Mathf.Clamp01(ms / 5f); bool soft = Over == DragOn.Snow || Over == DragOn.Soil; Sfx.Play(soft ? "stone_drop_snow" : "breaker_hit", at, 0.35f + 0.5f * v, 0.8f); FightBits.Burst(soft ? FightBits.Puff.Snow : FightBits.Puff.Spark, at, Vector3.up, soft ? 14 : 8, 2.2f, soft ? 0.08f : 0.03f, 0.8f); on = false;
        }
        /// <summary>It does not drag now</summary>
        public void Rest() { on = false; if (loop) Sfx.SetLoop(loop, 0f, last); }
    }
}
