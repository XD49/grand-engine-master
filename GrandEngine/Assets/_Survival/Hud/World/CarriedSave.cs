using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Hud.World
{
    // PACK-SAVE-1: the worn and held things' blocks of the save's PLAYER part (Core/SaveParts.cs; switch save.carried, off: nothing
    // of this is written or read). Each block is small and its owner's own words: the head light (worn, on, its cell and charge),
    // the snowshoes, the clothes (made ones worn, a dead man's coat), the heater (worn; what is in it goes with the pack's block),
    // the rifle (in his hands, the rounds in it, its spare magazines), and his body (warmth, health).
    // Each call is told which player it writes or puts back (co-op rule): one player, id 0, today, so the id finds nothing yet.
    // A thing that is not in this world (its switch off) writes no block, and a block whose thing is not here is left alone.
    public static class CarriedSave
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SaveParts.AddPlayer("lamp", (player, w) => { var k = Lamp().Keep(); w.Write(k.worn); w.Write(k.on); w.Write(k.cell.kind ?? ""); w.Write(k.cell.charge); },
                (player, r) => { var k = new GE.Survival.Rig.HeadLamp.Kept { worn = r.ReadBoolean(), on = r.ReadBoolean() }; k.cell.kind = r.ReadString(); k.cell.charge = r.ReadSingle(); Lamp().Put(k); });
            SaveParts.AddPlayer("shoes", (player, w) => w.Write(Shoes().Worn), (player, r) => { var s = Shoes(); if (r.ReadBoolean()) s.Wear(); else s.TakeOff(); });
            SaveParts.AddPlayer("clothes", (player, w) => { Need(GE.Survival.Camp.FrozenDead.I, "the clothes"); w.Write(GE.Survival.Camp.FrozenDead.ClothesOn); w.Write(GE.Survival.Camp.FrozenDead.CoatC); },
                (player, r) => { var f = Need(GE.Survival.Camp.FrozenDead.I, "the clothes"); bool on = r.ReadBoolean(); float coat = r.ReadSingle(); f.SetClothes(on); GE.Survival.Camp.FrozenDead.CoatC = coat; });
            SaveParts.AddPlayer("heater", (player, w) => w.Write(Need(Heater.I, "the heater").Worn), (player, r) => Need(Heater.I, "the heater").WornFromSave(r.ReadBoolean()));
            SaveParts.AddPlayer("rifle", (player, w) => { var p = Need(CrashWatchPatrol.I, "the rifle"); w.Write(p.HasRifle); w.Write(p.Gun ? p.Gun.Frames[3].Mag : 0); w.Write(p.Gun ? p.Gun.RifleMags : 0); },
                (player, r) => { var p = Need(CrashWatchPatrol.I, "the rifle"); bool has = r.ReadBoolean(); int inMag = r.ReadInt32(), spare = r.ReadInt32(); p.RifleFromSave(has, inMag, spare); });
            SaveParts.AddPlayer("body", (player, w) => { var c = Need(Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(), "his body"); w.Write(c.Warmth); w.Write(c.Health); },
                (player, r) => { var c = Need(Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(), "his body"); c.Warmth = r.ReadSingle(); c.Health = r.ReadSingle(); });
        }
        // ---- WORLD part: the frozen dead he has searched (where each lies); a load shuts those again, so a body gives its things once ----
        public static int DeadSaved, DeadShut;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void HookWorld()
        {
            SaveParts.Add(SaveParts.World, "dead", w =>
            {
                var f = Need(GE.Survival.Camp.FrozenDead.I, "the frozen dead"); var done = f.Bodies.FindAll(b => b.Searched);
                w.Write(done.Count); foreach (var b in done) { w.Write(b.At.x); w.Write(b.At.z); DeadSaved++; }
            }, r =>
            {
                var f = Need(GE.Survival.Camp.FrozenDead.I, "the frozen dead"); int n = r.ReadInt32();
                for (int i = 0; i < n; i++)
                {
                    float x = r.ReadSingle(), z = r.ReadSingle();
                    foreach (var b in f.Bodies) if (!b.Searched && Mathf.Abs(b.At.x - x) < 0.5f && Mathf.Abs(b.At.z - z) < 0.5f) { f.SearchedFromSave(b); DeadShut++; break; }
                }
            });
        }
        // ---- WORLD part: the thaw sites (how far each is thawed, emptied or not, what it still holds, when it comes back), in the thaw world's own text ----
        public static int ThawSaved, ThawLoaded;
        static bool ThawByLand => CrashWatchThaw.Fill || GE.Survival.Place.PlaceLand.On;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void HookThaw()
        {
            // JOINT-16 (pack save b1, place.fill on: "the thaw sites: not in this world" on every load): with the places from the land the sites
            // have their saver already (CrashWatchThaw's notes, kept with the places), and the land's load leaves no world for this block to read
            // into. Then this block writes an empty text and reads nothing, also an older save's text; with place.fill off: as before
            SaveParts.Add(SaveParts.World, "thaw", w => { if (ThawByLand) { w.Write(""); ThawSaved = CrashWatchThaw.SiteCount; return; } string text = CrashWatchThaw.SaveText(); if (text == null) throw new InvalidDataException("the thaw sites: not in this world"); w.Write(text); ThawSaved = CrashWatchThaw.SiteCount; },
                r => { string text = r.ReadString(); if (ThawByLand) { ThawLoaded = CrashWatchThaw.SiteCount; return; } if (!CrashWatchThaw.FromSave(text)) throw new InvalidDataException("the thaw sites: not in this world, or the save is another seed's"); ThawLoaded = CrashWatchThaw.SiteCount; });
        }
        static GE.Survival.Rig.HeadLamp Lamp() => Need(GE.Survival.Rig.HeadLamp.I, "the head light");
        static GE.Survival.Rig.Snowshoes Shoes() => Need(GE.Survival.Rig.Snowshoes.I, "the snowshoes");
        // not in this world: the block is not written (SaveParts says so in the log and goes on), or not put back
        static T Need<T>(T o, string what) where T : Object { if (!o) throw new InvalidDataException(what + ": not in this world"); return o; }
    }
}
