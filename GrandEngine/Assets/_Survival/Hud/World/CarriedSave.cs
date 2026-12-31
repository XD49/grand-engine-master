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
    // A thing that is not in this world (its switch off) writes no block, and a block whose thing is not here is left alone.
    public static class CarriedSave
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SaveParts.Add(SaveParts.Player, "lamp", w => { var k = Lamp().Keep(); w.Write(k.worn); w.Write(k.on); w.Write(k.cell.kind ?? ""); w.Write(k.cell.charge); },
                r => { var k = new GE.Survival.Rig.HeadLamp.Kept { worn = r.ReadBoolean(), on = r.ReadBoolean() }; k.cell.kind = r.ReadString(); k.cell.charge = r.ReadSingle(); Lamp().Put(k); });
            SaveParts.Add(SaveParts.Player, "shoes", w => w.Write(Shoes().Worn), r => { var s = Shoes(); if (r.ReadBoolean()) s.Wear(); else s.TakeOff(); });
            SaveParts.Add(SaveParts.Player, "clothes", w => { Need(GE.Survival.Camp.FrozenDead.I, "the clothes"); w.Write(GE.Survival.Camp.FrozenDead.ClothesOn); w.Write(GE.Survival.Camp.FrozenDead.CoatC); },
                r => { var f = Need(GE.Survival.Camp.FrozenDead.I, "the clothes"); bool on = r.ReadBoolean(); float coat = r.ReadSingle(); f.SetClothes(on); GE.Survival.Camp.FrozenDead.CoatC = coat; });
            SaveParts.Add(SaveParts.Player, "heater", w => w.Write(Need(Heater.I, "the heater").Worn), r => Need(Heater.I, "the heater").WornFromSave(r.ReadBoolean()));
            SaveParts.Add(SaveParts.Player, "rifle", w => { var p = Need(CrashWatchPatrol.I, "the rifle"); w.Write(p.HasRifle); w.Write(p.Gun ? p.Gun.Frames[3].Mag : 0); w.Write(p.Gun ? p.Gun.RifleMags : 0); },
                r => { var p = Need(CrashWatchPatrol.I, "the rifle"); bool has = r.ReadBoolean(); int inMag = r.ReadInt32(), spare = r.ReadInt32(); p.RifleFromSave(has, inMag, spare); });
            SaveParts.Add(SaveParts.Player, "body", w => { var c = Need(Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(), "his body"); w.Write(c.Warmth); w.Write(c.Health); },
                r => { var c = Need(Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(), "his body"); c.Warmth = r.ReadSingle(); c.Health = r.ReadSingle(); });
        }
        static GE.Survival.Rig.HeadLamp Lamp() => Need(GE.Survival.Rig.HeadLamp.I, "the head light");
        static GE.Survival.Rig.Snowshoes Shoes() => Need(GE.Survival.Rig.Snowshoes.I, "the snowshoes");
        // not in this world: the block is not written (SaveParts says so in the log and goes on), or not put back
        static T Need<T>(T o, string what) where T : Object { if (!o) throw new InvalidDataException(what + ": not in this world"); return o; }
    }
}
