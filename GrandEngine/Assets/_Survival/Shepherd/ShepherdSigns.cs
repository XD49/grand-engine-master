using System;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum ShepherdForm { Walking, Waking }
    /// <summary>Core: the core blazes up and bursts, it is lost. Body: it goes down, the core is kept</summary>
    public enum DeathWay { None, Core, Body }
    /// <summary>ModuleBroken: Part says which (shepherd_arm_drive, shepherd_walk_drive). BodyStage 1 to 3. CoreStage 1 cracked, 2 badly cracked, 3 about to go. DiesByCore, then CoreBursts, then Wreck. DiesByBody, then Wreck. CriticalHit: each round that goes into the small port on the bare head (Part shepherd_head)</summary>
    public enum ShepherdSignKind { ModuleBroken, BodyStage, CoreStage, DiesByCore, CoreBursts, DiesByBody, Wreck, CriticalHit }
    /// <summary>Something on it changed that is to be seen. Shepherd: its lasting id. At: where it stands</summary>
    public struct ShepherdSign { public int Shepherd, Stage; public ShepherdSignKind Kind; public string Part; public Vector3 At; }

    // WHAT A VIEW OF A SHEPHERD HANGS ON (the Lead's order of 2 Jan; Art 2 designs the looks on the real model). World state: every machine shows the same.
    // Shows tells each change once. The rest is what is true now, for one that comes late or is loaded from a save: read it, do not count events.
    public interface IShepherdSigns
    {
        int Id { get; }
        ShepherdForm Form { get; }
        event Action<ShepherdSign> Shows;
        /// <summary>0 whole to 3</summary>
        int BodyStage { get; }
        /// <summary>0 whole, 1 cracked, 2 badly cracked, 3 about to go</summary>
        int CoreStage { get; }
        /// <summary>The core's light: 1 whole, rising to shepherd.core_bright as its health goes; 0 once it is lost</summary>
        float CoreBright { get; }
        DeathWay Death { get; }
        /// <summary>Seconds since it died; until its core bursts (0 = it has, or it will not); until its body is a wreck; it is one</summary>
        float DeathT { get; } float BurstLeft { get; } float WreckIn { get; } bool Wrecked { get; }
    }
}
