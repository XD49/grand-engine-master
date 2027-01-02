using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Rig
{
    // SUIT-IN-1 (switch body.suit, OFF): one body drawn with the suit, the gloves, the feet, the head cover and the goggles in place of the
    // grey mannequin. The skeleton, the clips and everything that reads the bones stay as they are: each piece is a skinned mesh hung on
    // the mannequin's own bones by name. His colours are laid into his own copy of each colour map, so the stock lit material, the
    // camera's close-up fade and the deferred pass all show them without knowing of a tint.
    public sealed class BodyLook : MonoBehaviour
    {
        sealed class Hung { public BodyLookSet.Piece P; public SkinnedMeshRenderer R; public Material M, Lens; public Texture2D Own; public Vector3 Tint = Vector3.one * -1f; }

        public int PlayerId { get; private set; }
        public PlayerLook Look => Players.PartsOf(PlayerId).Of<PlayerLook>();
        /// <summary>Times a colour map was laid anew</summary>
        public int Painted { get; private set; }
        /// <summary>Where his head light sits, for checks</summary>
        public LampSeat Seat => seat;

        BodyLookSet set; SkinnedMeshRenderer grey; SkinnedMeshRenderer[] greys; bool[] greyWas; int seen = -1; LampSeat seat; readonly List<Hung> all = new List<Hung>();

        /// <summary>Call it once the body stands. Null, and the body stays as it was: the switch is off, or a part is missing (said in the log)</summary>
        public static BodyLook Begin(int playerId, GameObject body, HeadLamp lamp = null)
        {
            if (!BodyLookSettings.Live.on || !body) return null;
            if (body.TryGetComponent<BodyLook>(out var has)) return has;
            var set = Resources.Load<BodyLookSet>(BodyLookSet.ResourceName); var grey = body.GetComponentInChildren<SkinnedMeshRenderer>();
            if (!set || !grey) { Debug.LogError($"BODYLOOK: {(set ? "the body has no skinned mesh" : "no BodyLookSet asset")}; he stays as he was"); return null; }
            var look = body.AddComponent<BodyLook>(); look.PlayerId = playerId; look.set = set; look.grey = grey;
            look.greys = body.GetComponentsInChildren<SkinnedMeshRenderer>(true); look.greyWas = System.Array.ConvertAll(look.greys, r => r.enabled); // the grey body is many meshes, one for each zone
            string why = look.Hang();
            if (why != "") { Debug.LogError($"BODYLOOK: {why}; he stays as he was"); look.Drop(); Destroy(look); return null; }
            foreach (var r in look.greys) r.enabled = false;
            var light = System.Array.Find(set.pieces, p => p.slot == BodyLookSet.Slot.Lamp); if (light != null && lamp) look.seat = new LampSeat(lamp, light);
            look.Refresh(); return look;
        }

        string Hang()
        {
            var bones = new Dictionary<string, Transform>(); foreach (var t in transform.GetComponentsInChildren<Transform>(true)) bones[t.name] = t;
            foreach (var p in set.pieces)
            {
                SkinnedMeshRenderer from = null; if (p.model) foreach (var r in p.model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r.name == p.mesh) from = r;
                if (!from) return $"{p.id} has no mesh {p.mesh}";
                var mine = new Transform[from.bones.Length]; for (int i = 0; i < mine.Length; i++) if (!bones.TryGetValue(from.bones[i].name, out mine[i])) return $"{p.id}: his skeleton has no bone {from.bones[i].name}";
                var go = new GameObject(p.mesh) { layer = grey.gameObject.layer }; go.transform.SetParent(transform, false);
                var to = go.AddComponent<SkinnedMeshRenderer>(); to.sharedMesh = from.sharedMesh; to.bones = mine; to.rootBone = grey.rootBone; to.localBounds = grey.localBounds; to.updateWhenOffscreen = grey.updateWhenOffscreen;
                to.shadowCastingMode = grey.shadowCastingMode; to.receiveShadows = grey.receiveShadows; to.renderingLayerMask = grey.renderingLayerMask;
                var h = new Hung { P = p, R = to, M = p.material ? p.material : grey.sharedMaterial }; all.Add(h);
                if (p.tint != BodyLookSet.Tint.None)
                {
                    h.M = new Material(p.material) { name = $"{p.material.name} (player {PlayerId})" };
                    h.Own = new Texture2D(p.albedo.width, p.albedo.height, TextureFormat.RGBA32, true, false) { name = $"{p.albedo.name} (player {PlayerId})", wrapMode = p.albedo.wrapMode, filterMode = p.albedo.filterMode, anisoLevel = p.albedo.anisoLevel };
                    h.M.SetTexture("_BaseMap", h.Own);
                }
                if (p.lens)
                {
                    h.Lens = new Material(p.lens) { name = $"{p.lens.name} (player {PlayerId})" }; h.Lens.EnableKeyword("_EMISSION"); // his own: it glows with his light
                    to.sharedMaterials = new[] { h.M, h.Lens }; to.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // the lamp must not shade its own light
                }
                else if (p.second) to.sharedMaterials = new[] { h.M, p.second };
                else to.sharedMaterial = h.M;
            }
            return "";
        }

        void Update() => Refresh();

        void Refresh()
        {
            var look = Look; if (seat != null) look.Lamp = seat.Worn ? seat.Id : "";
            if (seen != look.Version)
            {
                seen = look.Version;
                foreach (var h in all) h.R.gameObject.SetActive(set.Shown(h.P, look));
            }
            if (seat != null) foreach (var h in all) if (h.Lens && h.R.gameObject.activeSelf) h.Lens.SetColor("_EmissionColor", seat.Glow);
            Vector3 suit = look.SuitNow(BodyLookSettings.Live), cap = look.CapNow(BodyLookSettings.Live);
            foreach (var h in all)
            {
                if (!h.Own || !h.R.gameObject.activeSelf) continue;
                var t = h.P.tint == BodyLookSet.Tint.Suit ? suit : cap; if (t == h.Tint) continue;
                h.Tint = t; h.Own.SetPixels32(TintRule.All(h.P.albedo.GetPixels32(), h.P.mask.GetPixels32(), t)); h.Own.Apply(true); Painted++;
            }
        }

        /// <summary>The piece with this id as it hangs on him; null: none. For checks</summary>
        public SkinnedMeshRenderer Hangs(string id) { foreach (var h in all) if (h.P.id == id) return h.R; return null; }
        /// <summary>Meshes of the grey mannequin still drawn, for checks: 0 while he has the look</summary>
        public int GreyDrawn { get { int n = 0; foreach (var r in greys) if (r && r.enabled && r.gameObject.activeInHierarchy) n++; return n; } }
        /// <summary>The ids drawn now, for checks</summary>
        public string Drawn() { var l = new List<string>(); foreach (var h in all) if (h.R && h.R.gameObject.activeInHierarchy && h.R.enabled) l.Add(h.P.id); return string.Join(" ", l); }

        void Drop()
        {
            foreach (var h in all) { if (h.R) Destroy(h.R.gameObject); if (h.Own) { Destroy(h.Own); Destroy(h.M); } if (h.Lens) Destroy(h.Lens); }
            seat?.Undo(); seat = null;
            all.Clear(); if (greys != null) for (int i = 0; i < greys.Length; i++) if (greys[i]) greys[i].enabled = greyWas[i];
        }
        void OnDestroy() => Drop();
    }
}
