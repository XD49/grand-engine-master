using System;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE ONE WORLD'S LAND UNDER THE SHEPHERD AND ITS ROLLERS: snow, slope, water, ice and wind by the calls every machine and the player use already
    // (SwarmGround, his mover's rules, FireWind). Nothing here is the Shepherd's own rule: only its shares and limits, rows of numbers.csv.
    public sealed class LandFeel : IWalkLand
    {
        readonly IGroundHost host; readonly WorldFeel feel; readonly SwarmGround ground; readonly ShepherdNumbers n;
        public StaffMarks Marks; public int Presses { get; private set; } public float WindMs { get; private set; }
        public LandFeel(IGroundHost groundHost, WorldFeel worldFeel, ShepherdNumbers numbers) { host = groundHost; feel = worldFeel; n = numbers; ground = new SwarmGround(groundHost); }
        GroundFeet Big => new GroundFeet { SnowShare = n.snowShare, SlopeShare = n.slopeShare, Stretch = true, WaterCloseM = n.waterM, PackShare = n.pressShare };
        GroundFeet Small => new GroundFeet { SnowShare = n.rollerSnowShare, SlopeShare = n.rollerSlopeShare, Stretch = true };

        public float Ground(Vector3 at, float over) => feel.Ground(at, over);
        public float Bare(Vector3 at) => host.Ground.SurfaceHeight(at.x, at.z);
        public bool Room(Vector3 feet, float r, float low, float high) => feel.Room(feet, r, low, high);
        public bool Closed(Vector3 at)
        {
            var g = host.Ground; if (!g.Contains(at.x, at.z) || ground.WaterCloses(at.x, at.z, Big)) return true; // off the land, or too deep
            g.Nearest(at.x, at.z, out int i, out int j); return g.HasWater(i, j) && g.IceAt(i, j) < n.iceLeastM && g.WaterAt(i, j) - g.GroundAt(i, j) > n.waterM; // ice that would not bear it, over deep water
        }
        float Wind(Vector3 at, Vector3 dir, float share)
        {
            var mb = ground.Mover; var w = FireWind.At(at); WindMs = w.ms; if (!mb || !mb.Settings) return 1f; return MoveRules.Less(MoveRules.WindShare(mb.Settings.windLoad, MoveRules.Headwind(w.toward * w.ms, dir)), share);
        }
        // its two feet walk two lanes: a trail it trod before is easier, his narrow one is not
        public float Share(Vector3 at, Vector3 dir)
        {
            var side = new Vector3(dir.z, 0f, -dir.x) * 0.65f; var f = Big; return 0.5f * (ground.Speed(at.x + side.x, at.z + side.z, dir.x, dir.z, 1f, f) + ground.Speed(at.x - side.x, at.z - side.z, dir.x, dir.z, 1f, f)) * Wind(at, dir, n.windShare);
        }
        public float RollerShare(Vector3 at, Vector3 dir) => ground.Speed(at.x, at.z, dir.x, dir.z, 1f, Small) * Wind(at, dir, n.rollerWindShare);
        /// <summary>A foot came down from heel to toe: the one snow layer is pressed there, drawn by his own prints</summary>
        public void Tread(Vector3 heel, Vector3 toe, int who) { if (Solid(heel)) return; if (ground.Press(heel, toe, n.footHalfM, Big, who) > 0) Presses++; }
        public SnowPrints Prints => ground.Mover ? ground.Mover.Prints : null; /// <summary>A scene says which solids were built (floors, walls); the rest is rock</summary>
        public Func<Collider, bool> Built; readonly RaycastHit[] hits = new RaycastHit[16];
        /// <summary>How deep the dragged staff sinks: into loose snow only</summary>
        public float Sink(Vector3 at) => Solid(at) || Iced(at) ? 0f : Mathf.Min(n.staffFurrowM, host.Ground.LooseDepth(at.x, at.z));
        bool Iced(Vector3 at) { var g = host.Ground; if (!g.Contains(at.x, at.z)) return false; g.Nearest(at.x, at.z, out int i, out int j); return g.Kind(at.x, at.z) == GroundKind.Ice || g.HasWater(i, j) && g.IceAt(i, j) > 0f; }
        /// <summary>What lies under the staff's end</summary>
        public DragOn Under(Vector3 at)
        {
            if (Solid(at)) { int k = Physics.RaycastNonAlloc(at + Vector3.up * 0.5f, Vector3.down, hits, 1.2f, FightBits.World, QueryTriggerInteraction.Ignore); if (Built != null) for (int i = 0; i < k; i++) if (Built(hits[i].collider)) return DragOn.Floor; return DragOn.Rock; }
            if (Iced(at)) return DragOn.Ice; if (host.Ground.LooseDepth(at.x, at.z) > 0.03f) return DragOn.Snow; return host.Ground.Kind(at.x, at.z) == GroundKind.Rock ? DragOn.Rock : DragOn.Soil;
        }
        bool Solid(Vector3 at) => feel.Ground(at + Vector3.up, 0.5f) > host.Ground.SurfaceHeight(at.x, at.z) + 0.1f; // on a rock or a floor there is no snow to press
        /// <summary>Plain snow or soil a roller can come up through: no rock, no ice, no water, nothing built on it</summary>
        public bool Opens(Vector3 at)
        {
            var g = host.Ground; if (!g.Contains(at.x, at.z)) return false; var k = g.Kind(at.x, at.z); if (k == GroundKind.Rock || k == GroundKind.Ice) return false; g.Nearest(at.x, at.z, out int i, out int j); return !g.HasWater(i, j) && feel.Open(at);
        }
        /// <summary>How its body leans into the wind, degrees about the world's axes</summary>
        public Vector3 Lean(Vector3 at) { var w = FireWind.At(at); return new Vector3(-w.toward.y, 0f, w.toward.x) * (n.leanDeg * Mathf.Clamp01(w.ms / 20f)); }
    }
}
