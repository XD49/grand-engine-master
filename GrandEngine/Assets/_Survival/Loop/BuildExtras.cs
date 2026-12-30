using System.Collections.Generic;

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: a piece the build mode offers after its own, without knowing what it is. It aims, costs and stands by its own rule
    public interface IBuildExtra
    {
        string Name { get; }
        string Cost { get; }
        /// <summary>It can be set where he aims; else why not</summary>
        bool Ok(out string why);
        /// <summary>Set it where he aims and take what it costs. why: empty when it was set</summary>
        void Set(out string why);
        /// <summary>The right mouse: true when one of these was under the crosshair. why: empty when it was taken back</summary>
        bool Back(out string why);
    }

    public static class BuildExtras
    {
        public static readonly List<IBuildExtra> All = new List<IBuildExtra>();
    }
}
