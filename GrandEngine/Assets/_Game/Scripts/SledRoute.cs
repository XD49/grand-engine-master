using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // SLED-2 (director-approved 12-09, the "hooked sledge" rule; behind ring1_sled_window like SLED-1):
    //  A. a MADE item (a bench or hand craft, the smelter's output taken by the player) goes to the sack if it fits, else onto the
    //     sledge hooked to you, else into the nearest chest within ring1_route_chest_m (a parked, unhooked sledge counts as just
    //     another chest: nearest wins), else it waits in the maker (the craft holds at the head of the queue, the bars stay in the
    //     smelter) until there is room. Nothing is dropped. A short flash shows where it went.
    //  B. MATERIALS for a craft: the sack, then the hooked sledge, then the chests by the bench (INV-1) (Craft.Inventory / Inv1.TakeForCraft).
    //  C. BUILD FROM THE SLEDGE: machines on a sledge hooked to you, or parked within inv1_sledge_m, count in the build bar and
    //     placing one takes it off (Inv1.OnSledge / UseBuilt). Big machines stay sledge-only (INV-1).
    public static class SledRoute
    {
        public static bool On => SledWin.On;
        static readonly KnobF kChestM = new KnobF("ring1_route_chest_m", 4f);
        public static float ChestM => Mathf.Max(0.5f, kChestM.V);
        public enum Where { None = 0, Sack = 1, Sledge = 2, Chest = 3 }
        public struct Spot { public Where w; public Sledge.Sled s; public Chest ch; }

        static float D2(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.sqrMagnitude; }
        public static Sledge.Sled Hooked(Engineer en) => en ? Sledge.HookedTo(en.id) : null;
        static bool Big(OreType t) => Ore.IsBuild(t) && Inv1.On && Inv1.IsBig(Ore.KindOf(t));

        // t fits in the sack (a small machine: its stock slots; a big machine never does under INV-1)
        public static bool SackFits(Engineer en, OreType t)
        {
            if (!en) return false;
            if (Ore.IsBuild(t)) return !Big(t) && Inv1.Fits(Ore.KindOf(t), 1, en);
            return Pack.Room(t, en, 0, null) > 0;
        }
        public static bool SledFits(Sledge.Sled s, OreType t) => s != null && Sledge.All.Contains(s) && (Big(t) ? Inv1.BigRoom(s) : Sledge.HasRoom(s, t));

        // where one t would go now (Where.None: nowhere, it waits)
        public static Spot Find(Engineer en, OreType t)
        {
            if (SackFits(en, t)) return new Spot { w = Where.Sack };
            if (!On || !en) return default;
            var h = Hooked(en); if (SledFits(h, t)) return new Spot { w = Where.Sledge, s = h };
            var p = en.transform.position; float best = ChestM * ChestM; var sp = default(Spot);
            foreach (var c in Chest.All)
            {
                if (c == null || !c.Alive || c.wrecked || !Cmds.PutFits(c, t)) continue;
                float d = D2(c.Centre, p); if (d <= best) { best = d; sp = new Spot { w = Where.Chest, ch = c }; }
            }
            foreach (var s in Sledge.All)
            {
                if (s.hookedBy >= 0 || !SledFits(s, t)) continue;
                float d = D2(s.pos, p); if (d <= best) { best = d; sp = new Spot { w = Where.Sledge, s = s }; }
            }
            return sp;
        }

        // put one t where Find says; false = nowhere (the caller keeps it)
        public static bool Give(Engineer en, OreType t)
        {
            if (!en) return false;
            var sp = Find(en, t);
            switch (sp.w)
            {
                case Where.Sack: if (Ore.IsBuild(t)) GameState.Stock[(int)Ore.KindOf(t)]++; else en.Add(t); break;
                case Where.Sledge: sp.s.load.Add(t); Sledge.Version++; break;
                case Where.Chest: if (!Cmds.PutOne(sp.ch, t, Via.Window)) return false; break;
                default: Note(en, t, Where.None); return false;
            }
            Note(en, t, sp.w);
            if (sp.w != Where.Sack) Telemetry.Log("route", "item", t.ToString(), "to", sp.w.ToString());
            return true;
        }

        // the flash the HUD shows (HudSledge.RouteFlash): what went where, when (local player only)
        public static float FlashS = 1.6f; // how long the HUD shows it (stills hold it longer)
        public static OreType LastT; public static Where LastW; public static float LastAt = -99f; public static int Count;
        static void Note(Engineer en, OreType t, Where w)
        {
            if (en != Engineer.I) return;
            if (w == Where.None && LastW == Where.None && Time.unscaledTime - LastAt < 1.5f) return; // a waiting craft retries each frame: one flash
            LastT = t; LastW = w; LastAt = Time.unscaledTime; Count++;
        }

        // A: what a finished craft hands out (its items, a small machine as its item, and the inner steps' surplus)
        public static List<OreType> Outs(Craft.Job q)
        {
            var l = new List<OreType>();
            for (int k = 0; k < q.r.amount; k++) l.Add(q.r.building ? Ore.OfKind(q.r.kind) : q.r.item);
            if (q.surplus != null) l.AddRange(q.surplus);
            return l;
        }
        // B: one t from the hooked sledge for a craft
        public static bool TakeFromHooked(Engineer en, OreType t)
        {
            if (!On) return false;
            var h = Hooked(en); if (h == null) return false;
            int i = h.load.LastIndexOf(t); if (i < 0) return false;
            h.load.RemoveAt(i); Sledge.Version++; return true;
        }
        // C: a sledge whose machines you can place: hooked to the local player (SLED-2), or parked within m of p (INV-1)
        public static bool BuildsFrom(Sledge.Sled s, Vector3 p, float m)
        {
            if (D2(s.pos, p) <= m * m) return true;
            return On && Engineer.I && s.hookedBy == Engineer.I.id;
        }
    }
}
