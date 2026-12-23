using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 B: the rifle on his back while he climbs. It lies flat on its side along the line from his hips to his neck, in every pose:
    // hung from the chest bone alone it stood off his back or pointed across him as soon as he bent
    public sealed partial class FreeClimber
    {
        Transform[] backBones;
        Transform neckR, armL, armR, thighL, thighR;
        Transform rifleOf;
        Vector3 rifleMid;
        /// <summary>For the gate: how far the rifle's middle is from his spine, m, and its angle to it, deg (-1: not on his back)</summary>
        public float RifleOff { get; private set; } = -1f;
        public float RifleDeg { get; private set; } = -1f;

        void RifleBones()
        {
            var a = Mix.Anim;
            neckR = a.GetBoneTransform(HumanBodyBones.Neck);
            if (!neckR) neckR = a.GetBoneTransform(HumanBodyBones.Head);
            armL = a.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            armR = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
            thighL = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            thighR = a.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            var all = new[] { HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest };
            backBones = System.Array.FindAll(System.Array.ConvertAll(all, b => a.GetBoneTransform(b)), t => t);
        }

        // the middle of the rifle in its own axes (its origin is in the palm)
        void RifleMiddle(Transform rifle)
        {
            if (rifleOf == rifle) return;
            rifleOf = rifle;
            Vector3 lo = Vector3.one * 9f, hi = -lo;
            foreach (var f in rifle.GetComponentsInChildren<MeshFilter>())
            {
                if (!f.sharedMesh) continue;
                var b = f.sharedMesh.bounds;
                for (int c = 0; c < 8; c++)
                {
                    var corner = b.center + Vector3.Scale(b.extents, new Vector3((c & 1) * 2 - 1, (c & 2) - 1, (c & 4) / 2 - 1));
                    var p = rifle.InverseTransformPoint(f.transform.TransformPoint(corner));
                    lo = Vector3.Min(lo, p);
                    hi = Vector3.Max(hi, p);
                }
            }
            rifleMid = lo.x > hi.x ? Vector3.zero : (lo + hi) * 0.5f;
        }

        const float RifleMoveS = 0.35f;
        float rifleK;
        /// <summary>How far the rifle is on its way to his back, 0 to 1</summary>
        public float RifleK => rifleK;
        void RifleOnBack()
        {
            RifleOff = RifleDeg = -1f;
            var rifle = Mix.Rifle;
            // down, it stays on his back whatever his hands do
            // B18 (Coder 2's real-key pass: on his back in 0.1 s read as a snap): it goes there and comes back in RifleMoveS, seen
            // B22 (Coder 2's real keys: after a let-go it went to his hands, back again, and to his hands 3 s later). While the body steps off the hold
            // its own stow is off for 0.2 s and this followed it: while it is kept on his back (RifleKeep) it does not ask the body
            bool kept = rifleKept && !Mix.Dead;
            // B23, B29: off the wall it does not wait for the body's own stow to end first
            bool free = (rifleFreed || Mix.Aiming) && Now == Mode.Off && !Mix.Climbing;
            bool body = Mix.StowW > 0f && !free;
            bool want = rifle && stowK > 0f && (body || lieK > 0f || kept);
            rifleK = Mathf.MoveTowards(rifleK, want ? 1f : 0f, Mathf.Max(1e-4f, Time.deltaTime) / RifleMoveS);
            if (!rifle || rifleK <= 0f) return;
            if (backBones == null) RifleBones();
            if (!neckR || !armL || !armR || !thighL || !thighR) return;
            RifleMiddle(rifle);

            var along = (neckR.position - hips.position).normalized;
            // shoulders and hips turn against each other as he reaches: the back faces between the two
            var right = (armR.position - armL.position).normalized + (thighR.position - thighL.position).normalized;
            right = Vector3.ProjectOnPlane(right, along).normalized;
            if (right == Vector3.zero) return;
            var back = Vector3.Cross(along, right);

            // the bent back stands out from the straight line between hips and neck
            float bulge = 0f;
            foreach (var b in backBones) bulge = Mathf.Max(bulge, Vector3.Dot(b.position - hips.position, back));

            var dir = Quaternion.AngleAxis(S.rifleLean, back) * along;
            var at = hips.position + along * S.rifleUp + back * (bulge + S.rifleBack);
            var rot = Quaternion.LookRotation(dir, Vector3.Cross(back, dir));
            var pos = at - rot * Vector3.Scale(rifleMid, rifle.lossyScale);
            float w = Mathf.SmoothStep(0f, 1f, rifleK);
            rifle.SetPositionAndRotation(Vector3.Lerp(rifle.position, pos, w), Quaternion.Slerp(rifle.rotation, rot, w));

            if (w < 0.99f) return;
            var mid = rifle.TransformPoint(rifleMid) - hips.position;
            RifleOff = Vector3.ProjectOnPlane(mid, along).magnitude;
            RifleDeg = Vector3.Angle(rifle.forward, along);
        }
    }
}
