using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-2 (the director, 12-24): modules are changed only at home. There is one door, TrySwap; outside a home area it is locked and says why. The names are SYS-VEHICLE-1's, section 4.
    // Only the heater does something so far (machines notice the engine from its own, longer distance). The others are names in a slot until their numbers are decided.
    public sealed class VehicleModules
    {
        public sealed class Kind { public string Name, Gives, Takes; public bool Works; }
        public const string Heater = "heater";
        public const int MostSlots = 4;
        public static readonly Kind[] Kinds =
        {
            new Kind { Name = Heater, Gives = "warmth for everyone aboard (not built yet)", Takes = "machines notice the engine from further", Works = true },
            new Kind { Name = "cargo rack", Gives = "4 logs or crates", Takes = "weight" },
            new Kind { Name = "gun mount", Gives = "holds any gun", Takes = "a slot, weight" },
            new Kind { Name = "plating", Gives = "health", Takes = "weight" },
            new Kind { Name = "light", Gives = "sees the ground at night", Takes = "machines see it too" },
            new Kind { Name = "winch", Gives = "pulls it up one steep bank", Takes = "slow, and he must stand still" },
        };
        public static Kind Of(string name) => System.Array.Find(Kinds, k => k.Name == name);

        readonly VehicleBody body;
        public VehicleModules(VehicleBody b) { body = b; }
        VehicleSpec S => body.S;
        /// <summary>What is in this slot, "" = empty</summary>
        public string In(int slot) => slot >= 0 && slot < S.modules.Count ? S.modules[slot] ?? "" : "";
        public static bool Has(VehicleSpec s, string name) { for (int k = 0; k < Mathf.Min(s.slots, s.modules.Count); k++) if (s.modules[k] == name) return true; return false; }

        /// <summary>Can he change modules here and now? If not, why</summary>
        public bool Open(out string why)
        {
            if (!HomeAreas.Inside(body.transform.position, out var home, out float to))
            {
                why = home == null ? "LOCKED: modules are changed only at home, and there is no home yet" : $"LOCKED: modules are changed only at home. {home.Name} is {Mathf.Max(1f, to):0} m away";
                return false;
            }
            if (body.Rb.linearVelocity.magnitude > 0.5f) { why = "LOCKED while it moves: stop first"; return false; }
            why = $"at {home.Name}: free to change";
            return true;
        }
        /// <summary>The only way to change a module. name "" = take it out</summary>
        public bool TrySwap(int slot, string name, out string why)
        {
            if (slot < 0 || slot >= S.slots) { why = "it has no such slot"; return false; }
            if (!Open(out why)) return false;
            name ??= "";
            if (name != "" && Of(name) == null) { why = $"there is no module \"{name}\""; return false; }
            if (name != "" && name != In(slot) && Has(S, name)) { why = $"it already has a {name}"; return false; }
            while (S.modules.Count < S.slots) S.modules.Add("");
            S.modules[slot] = name;
            why = name == "" ? $"slot {slot + 1} is empty" : $"{name} in slot {slot + 1}";
            return true;
        }
        /// <summary>The next one this slot can take: every module it does not carry yet, then empty</summary>
        public string After(int slot)
        {
            int at = System.Array.FindIndex(Kinds, k => k.Name == In(slot));
            for (int k = at + 1; k < Kinds.Length; k++) if (!Has(S, Kinds[k].Name)) return Kinds[k].Name;
            return "";
        }
    }
}
