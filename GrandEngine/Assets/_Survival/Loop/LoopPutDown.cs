using GE.Survival.Core;
using GE.Survival.Items;
using UnityEngine;
[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.OnePutDownSheetRows))]

namespace GE.Survival.Loop
{
    // HAUL-ONE-PUTDOWN-1 (the director 1 Jan), switch haul.one_putdown, OFF by default (off: Q lays a stone as before, at the crosshair, a
    // random turn). On: ONE put-down path for every thing whose row in things.csv has hauled = 1 (today the stone; wood moves onto it after
    // 2 January; planks and ore come by a row). With it in the hand, a ghost of the thing's own shape shows where it will lie, in the colours
    // of wood's set-down ghost, within the same reach; Q lays it exactly there (x, z and turn; it then sits into its snow dent as before).
    // The turn is the way he faces, never a random one (co-op rule 5). Against another thing it rests against it; out of reach there is no
    // ghost and Q says so. Per player: the aim and the ghost live on this player's pack; the laid thing is world state with a lasting id.
    public static class OnePutDown
    {
        public static bool On;
        /// <summary>world state: things laid by this path, for their lasting ids (100000 + n as the stone always had)</summary>
        public static int WorldLaid;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { On = false; WorldLaid = 0; }
        public static bool Hauled(string id) { var r = TableReader.Get("things")?[id]; return r != null && r.Has("hauled") && r.Number("hauled") >= 1f; }
    }
    static class OnePutDownSheetRows
    {
        static void Rows() => SheetRows.SwStatic("haul.one_putdown", () => OnePutDown.On, v => OnePutDown.On = v);
    }

    public sealed partial class LoopInventory
    {
        GameObject hGhost; string hGhostId; Material hGhostMat;
        /// <summary>HAUL-ONE-PUTDOWN-1: where the thing in his hand would lie now (the ghost and Q read this one answer); false: why not</summary>
        public bool HauledPlace(out string id, out Vector3 at, out float yaw, out string why)
        {
            at = default; yaw = 0f; why = ""; id = null;
            if (!items || items.Table == null || Inv == null || Inv.Selected < 0 || rig.Live != null || rig.Hands.Count > 0 || rig.Dragged != null) return false;
            var s = Inv.Slots[Inv.Selected]; if (s.Empty || !OnePutDown.Hauled(s.Id)) return false; id = s.Id;
            string tid = id; int row = items.Table.rows.FindIndex(r => r.id == tid); if (row < 0) { why = $"no shape for a {id}"; return false; }
            var pl = one.Valley.Player.transform; var me = pl.position; var d = rig.AimPoint - me; d.y = 0f;
            float reach = Mathf.Min(rig.pickReachM, settings ? settings.stoneDownM : 2f), near = 0.7f;
            var f = pl.forward; f.y = 0f; yaw = f.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(f.normalized, Vector3.up).eulerAngles.y : 0f;
            if (d.sqrMagnitude < 1e-4f) d = f;
            if (d.magnitude > reach + 0.01f) { why = $"too far to lay the {id} there: come closer"; return false; }
            var size = items.Table.rows[row].Size; var dir = d.normalized; var rot = Quaternion.Euler(0f, yaw, 0f);
            for (float m = Mathf.Max(near, d.magnitude); m >= near - 0.001f; m -= 0.05f)
            {
                var p = me + dir * m; p.y = one.Valley.Ground.SurfaceHeight(p.x, p.z) + size.y * 0.35f;
                if (!Blocked(p, size, rot)) { at = p; return true; }
            }
            why = $"no room to lay the {id} here"; return false;
        }
        readonly Collider[] hHits = new Collider[16];
        bool Blocked(Vector3 p, Vector3 size, Quaternion rot)
        {
            int n = Physics.OverlapBoxNonAlloc(p + Vector3.up * size.y * 0.15f, size * 0.45f, hHits, rot, ~0, QueryTriggerInteraction.Ignore);
            var pl = one.Valley.Player.transform;
            for (int i = 0; i < n; i++) { var c = hHits[i]; if (!c || c.transform.IsChildOf(pl) || (hGhost && c.transform.IsChildOf(hGhost.transform)) || c.GetComponentInParent<ItemThing>() == null && c.attachedRigidbody == null) continue; return true; } // another thing (a stone, a laid item, a body): it rests against it; the ground never blocks
            return false;
        }
        void AimHauled()
        {
            string id = null; Vector3 at = default; float yaw = 0f; bool show = OnePutDown.On && HauledPlace(out id, out at, out yaw, out _);
            if (!show) { if (hGhost) hGhost.SetActive(false); return; }
            if (!hGhost || hGhostId != id)
            {
                if (hGhost) Destroy(hGhost);
                string tid = id; int row = items.Table.rows.FindIndex(r => r.id == tid);
                ItemShapes.Warm(items.Table);
                hGhost = ItemShapes.Make(items.Table.rows[row], new PlacedItem { Row = row, Id = id, At = at, Yaw = yaw, Cx = -999999, Cz = -999999, Member = -1 }, at.y, at);
                hGhost.name = "put-down ghost"; hGhostId = id;
                foreach (var c in hGhost.GetComponentsInChildren<Collider>(true)) Destroy(c);
                foreach (var b in hGhost.GetComponentsInChildren<Rigidbody>(true)) Destroy(b);
                foreach (var t in hGhost.GetComponentsInChildren<ItemThing>(true)) Destroy(t);
                if (!hGhostMat) hGhostMat = GE.Survival.Hold.HoldRig.Ghostly(GE.Survival.Hold.HoldRig.GhostDrop);
                foreach (var r in hGhost.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = hGhostMat; r.sharedMaterials = ms; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
            hGhost.SetActive(true); hGhost.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        }
        public Vector3 HauledGhostAt => hGhost && hGhost.activeSelf ? hGhost.transform.position : Vector3.positiveInfinity;
        public float HauledGhostYaw => hGhost && hGhost.activeSelf ? hGhost.transform.eulerAngles.y : float.NaN;
        public bool HauledGhostShown => hGhost && hGhost.activeSelf;
        /// <summary>HAUL-ONE-PUTDOWN-1: Q with a hauled thing in the hand: the one call. False: no hauled thing in the hand (Q goes on as before)</summary>
        bool LayHauled()
        {
            if (Inv == null || Inv.Selected < 0 || Inv.Slots[Inv.Selected].Empty || !OnePutDown.Hauled(Inv.Slots[Inv.Selected].Id)) return false;
            if (!HauledPlace(out var id, out var at, out float yaw, out var why)) { if (why != "") Say(why); return true; }
            string tid = id; int row = items.Table.rows.FindIndex(r => r.id == tid);
            at.y -= rig.StoneDent(at, items.Table.rows[row].Size, yaw); // it sits in its dent (x, z and the turn are the ghost's)
            Inv.TakeFrom(Inv.Selected); StonesDown++; OnePutDown.WorldLaid++;
            LastStone = items.SetByHand(id, at, yaw, 100000 + OnePutDown.WorldLaid);
            if (hGhost) hGhost.SetActive(false);
            Say($"{id} put down ({Inv.CountOf(id)} left)"); return true;
        }
    }
}
