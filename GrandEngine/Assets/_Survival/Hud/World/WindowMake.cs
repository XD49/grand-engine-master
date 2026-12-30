using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Inventory;
using GE.Survival.Inventory.Make;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Hud
{
    // PACK-WINDOW-1 step 5: the game's side of the window's MAKE pane, play.one_window only. It tells Reach what stands in the world (the
    // bench, once built), what lies by it (the crash site's loose metal, cloth and powder), and gives the thing when a make is done, through
    // the game's own calls: the axe into the first free place (as LoopCraft), the head light worn (HeadLamp.Wear), the warm clothes worn
    // (FrozenDead.SetClothes), magazines into the pack (CrashWatchPatrol.AddMags). The window paid at the start; a give that finds no room
    // hands everything back. The bench is not made here: it is built by hand at the hull, as today (building is not in this job).
    public sealed class WindowMake : IWorldNear
    {
        readonly LoopInventory bag;
        readonly System.Func<Transform> him;
        public WindowMake(LoopInventory bag, System.Func<Transform> him) { this.bag = bag; this.him = him; Reach.InPack = id => id == "powder_tin" ? CraftSlice.Powder : id; Reach.PartsOf = PartsNow; }

        // today's rule (FrozenDead.ClothPrice): without the coat worn the warm clothes take the no-coat price; the sheet holds both
        static bool NoCoat { get { var fd = FrozenDead.I; return fd && fd.settings && fd.settings.frozen != null && fd.ClothPrice != fd.settings.frozen.scrapsForClothes; } }
        static System.Collections.Generic.List<Part> PartsNow(Recipe k) => k.PartsNoCoat.Count > 0 && NoCoat ? k.PartsNoCoat : k.Parts;

        // the crash site's three loose kinds, by the row's id
        static int KindOf(string id) => id == CraftSlice.Metal ? 0 : id == CraftSlice.Cloth ? 1 : id == "powder_tin" || id == CraftSlice.Powder ? 2 : -1;
        static readonly string[] Carried = { CraftSlice.Metal, CraftSlice.Cloth, CraftSlice.Powder };

        public IEnumerable<StationAt> Stations()
        {
            var cs = CraftSlice.I;
            if (cs && cs.BenchBuilt) yield return new StationAt { Id = "bench", At = cs.BenchAt };
        }
        public IEnumerable<object> LyingNear(string id, Vector3 at, float r)
        {
            var cs = CraftSlice.I; int kind = KindOf(id); if (!cs || kind < 0) yield break;
            for (int i = 0; i < cs.Pieces.Count; i++) { var p = cs.Pieces[i]; if (!p.Gone && p.Kind == kind && (p.At - at).sqrMagnitude <= r * r) yield return i; }
        }
        public object TakeLying(object piece)
        {
            var cs = CraftSlice.I; if (!cs || !(piece is int i) || i < 0 || i >= cs.Pieces.Count) return null;
            int kind = cs.Pieces[i].Kind; return cs.TakePiece(i) ? Carried[kind] : null; // the pack carries a loose piece as its id, as CraftSlice's own pick-up
        }
        public void DropAtFeet(string id, object thing) => bag.DropThings(new List<object> { thing });

        Vector3 Me { get { var t = him != null ? him() : null; return t ? t.position : Vector3.zero; } } // the walker: WorldPlayer sits on the terrain's root, not on him
        public Reach Ask(MakeBook book) => Reach.Ask(book, bag.Inv, this, Me);

        /// <summary>Why the game holds a recipe back though its parts are there, or ""</summary>
        public string HeldBack(Recipe k)
        {
            switch (k.Maker)
            {
                case "loop_axe": return "";
                case "crash_head_light": { var l = GE.Survival.Rig.HeadLamp.I; return !GE.Survival.Rig.HeadLamp.SwitchOn || !l ? "not in this world" : l.Worn ? "worn already" : ""; }
                case "crash_clothes": return !FrozenDead.I ? "not in this world" : FrozenDead.ClothesOn ? "worn already" : "";
                case "crash_ammo": return CrashWatchPatrol.I ? "" : "not in this world";
                case "crash_bench": return CraftSlice.I && CraftSlice.I.BenchBuilt ? "built already" : "built by hand at the hull, as today";
                default: return "no maker for it yet";
            }
        }

        /// <summary>A make is done: the game gives the thing. False: it could not (everything was handed back)</summary>
        public bool Give(MakeQueue.Job j)
        {
            var k = j.Recipe; bool ok = false; var me = Me;
            switch (k.Maker)
            {
                case "loop_axe":
                    for (int n = 0; n < Mathf.Max(1, k.GivesN); n++) ok = bag.Inv.Add("axe", LoopCraft.NewAxe()) >= 0 || ok;
                    if (ok) { var c = Object.FindAnyObjectByType<LoopCraft>(); if (c) c.AxesMade++; LoopSound.Play(LoopSound.CraftAxe, me); }
                    break;
                case "crash_head_light": { var l = GE.Survival.Rig.HeadLamp.I; if (l && !l.Worn) { l.Wear(); ok = true; } break; }
                case "crash_clothes": if (FrozenDead.I && !FrozenDead.ClothesOn) { FrozenDead.I.SetClothes(true); ok = true; } break;
                case "crash_ammo": ok = CrashWatchPatrol.I && CrashWatchPatrol.I.AddMags(Mathf.Max(1, k.GivesN)) > 0; break;
            }
            if (!ok) { j.Paid.GiveBack(bag.Inv, this); return false; }
            j.Paid.Things.Clear(); // spent
            PlayLog.Note($"{k.Id} made in the window"); return true;
        }
    }
}
