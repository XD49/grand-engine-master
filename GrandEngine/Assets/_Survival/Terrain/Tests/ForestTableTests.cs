using System.IO;
using GE.Survival.Core;
using NUnit.Framework;

namespace GE.Survival.Terrain.Tests
{
    // FOREST-ROCKS-1: the real forests.csv must load clean against its columns; a refused table means no forest stands at all
    // (the 12-30 run of 09f1bb833: six new columns in the file, none in the spec, every 12 km start without a forest).
    // Parsed directly, not through TableReader.Get, which would fall back on this PC's last good copy and hide the refusal.
    public sealed class ForestTableTests
    {
        [Test] public void TheRealForestTableLoadsWithItsLitterCaps()
        {
            var path = Path.Combine(UnityEngine.Application.streamingAssetsPath, "Tables", "forests.csv");
            var t = TableReader.Parse(TableReader.Spec("forests"), File.ReadAllText(path), "forests.csv");
            Assert.That(t.Refused, Is.False, t.Why + " " + string.Join("; ", t.Faults));
            var r = t["dead_tree"]; Assert.That(r, Is.Not.Null, "the dead_tree row");
            Assert.That(r.Has("litter_cap_area") && r.Has("litter_cap_tree") && r.Has("litter_area_m"), "the caps are set");
            Assert.That(r.Number("litter_cap_area"), Is.EqualTo(3f)); Assert.That(r.Number("litter_cap_tree"), Is.EqualTo(2f)); // PLAY-FIX-1 (4), the director 31 Dec after his play: "too many stick under the tree / half it" (it was 3; the rate 0.7 is 0.35)
        }
    }
}
