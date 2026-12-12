using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    // CUT-1b (Lead 12-13): what a building ghost still needs, so the axe can guide the cut. Coder 4's ghost (LEAN-TO 1) implements
    // ICutGuide and adds itself to FireScene.WoodAxe.Guides on enable (removes on disable). Needed fills the open slots of the ghosts
    // within radiusM of `near`: a piece this long (m), at least this thick at its thin end (cm). Nothing filled = nothing needed.
    public struct NeededPiece { public float LenM, MinCm; public NeededPiece(float lenM, float minCm) { LenM = lenM; MinCm = minCm; } }
    public interface ICutGuide { void Needed(Vector3 near, float radiusM, List<NeededPiece> into); }
}
