using UnityEngine;

namespace GE.Survival.Rig
{
    // His head light while he has the look (Art's HEADLAMP-1, the Lead 2 Jan): the lamp seen is a piece of BodyLookSet, skinned to his head like
    // the goggles. HeadLamp still does all the rest (worn, cell, switch, beams). Here its stand-in mesh is hidden, never changed, and the whole
    // of it is moved so that its light starts at the new lens and points the way that lens points.
    public sealed class LampSeat
    {
        readonly HeadLamp lamp; readonly Transform gear; readonly Vector3 at0; readonly Quaternion turn0; readonly Renderer[] old; readonly Material glows;
        /// <summary>The id of the piece that shows it</summary>
        public readonly string Id;
        public bool Worn => lamp && lamp.Worn;
        /// <summary>The glow of the lens now: what HeadLamp gives its own lens (black while it is off)</summary>
        public Color Glow => glows ? glows.GetColor("_EmissionColor") : Color.black;
        /// <summary>Meshes of the stand-in still drawn, for checks</summary>
        public int OldDrawn { get { int n = 0; foreach (var r in old) if (r && r.enabled && r.gameObject.activeInHierarchy) n++; return n; } }

        /// <summary>This player's own lamp, and the piece it is shown with</summary>
        public LampSeat(HeadLamp lamp, BodyLookSet.Piece piece)
        {
            this.lamp = lamp; Id = piece.id; old = new Renderer[0]; if (!lamp.Lens || !lamp.Head) return;
            gear = lamp.Lens; while (gear.parent && gear.parent != lamp.Head) gear = gear.parent;
            at0 = gear.localPosition; turn0 = gear.localRotation;
            old = gear.GetComponentsInChildren<Renderer>(true); foreach (var r in old) r.enabled = false;
            var own = lamp.Lens.GetComponent<Renderer>(); glows = own ? own.sharedMaterial : null;
            var (at, turn) = Place(turn0, gear.localScale, piece.beamAt, piece.beamWay);
            gear.localRotation = turn; gear.position += lamp.Head.TransformPoint(at) - lamp.Lens.position;
        }

        /// <summary>The place and the turn under the bone. `own` = his axes seen from the bone, `perM` = bone units to a metre</summary>
        public static (Vector3 at, Quaternion turn) Place(Quaternion own, Vector3 perM, Vector3 beamAt, Vector3 beamWay)
            => (Vector3.Scale(own * beamAt, perM), own * Quaternion.LookRotation(beamWay, Vector3.up));

        public void Undo()
        {
            foreach (var r in old) if (r) r.enabled = true;
            if (gear) { gear.localPosition = at0; gear.localRotation = turn0; }
        }
    }
}
