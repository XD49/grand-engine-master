using System.Collections.Generic;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Items
{
    // FIRE-ROCKS-1: the cobbles for the fire ring (FireScene.FireRocks asks; FireScene cannot see Items). Only with fire.rocks on.
    public sealed partial class ItemsRig
    {
        public const string FireRockId = "cobble";
        static void HookFireRocks(ItemsRig r) { FireRocks.Find = r.FireRocksFind; FireRocks.Lay = r.FireRocksLay; FireRocks.Unlay = r.FireRocksUnlay; FireRocks.Lies = t => t is ItemThing th && th; }
        static void UnhookFireRocks(ItemsRig r)
        {
            if (FireRocks.Find != null && ReferenceEquals(FireRocks.Find.Target, r)) { FireRocks.Find = null; FireRocks.Lay = null; FireRocks.Unlay = null; FireRocks.Lies = null; }
        }
        void FireRocksFind(Vector3 c, float r, List<FireRocks.Stone> into)
        {
            if (!this || Table == null) return; int row = Table.rows.FindIndex(x => x.id == FireRockId); if (row < 0) return;
            var size = Table.rows[row].Size; float r2 = r * r;
            foreach (var th in Near(new Vector2(c.x, c.z)))
            {
                if (!th || th.Row != row) continue; var at = th.transform.position; float dx = at.x - c.x, dz = at.z - c.z; if (dx * dx + dz * dz > r2) continue;
                into.Add(new FireRocks.Stone { At = at, Yaw = th.transform.eulerAngles.y, Size = size, Thing = th, Kg = th.MassKg, Key = string.IsNullOrEmpty(th.Key) ? null : th.Key });
            }
        }
        int fireRocksLaid;
        object FireRocksLay(Vector3 ground, float yaw)
        {
            if (!this || Table == null) return null; int row = Table.rows.FindIndex(x => x.id == FireRockId); if (row < 0) return null;
            ground.y += Table.rows[row].Size.y * 0.35f; // as LoopInventory.PutStone sets one
            return SetByHand(FireRockId, ground, yaw, 300000 + ++fireRocksLaid);
        }
        void FireRocksUnlay(object t)
        {
            if (!(t is ItemThing th) || !th) return; ByHand.Remove(th); Things--; Destroy(th.gameObject);
        }
    }
}
