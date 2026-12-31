namespace GE.Survival.Core
{
    // FOUNDATION-1 (the director 1 Jan: "the fire should just stay on top of the foundation"): a solid top that a build lays over
    // the land (a stone block). Whoever puts a thing DOWN on the land asks On: the land's height, or the top over it where one stands.
    // Over is set by the builder only while a build of blocks stands (grid.foundation on); null otherwise: On is the land, as before.
    public static class SolidTop
    {
        /// <summary>The height of a solid top at (x, z), or a very low number where there is none</summary>
        public static System.Func<float, float, float> Over;
        public static float On(float x, float z, float land) { var o = Over; if (o == null) return land; float t = o(x, z); return t > land ? t : land; }
    }
}
