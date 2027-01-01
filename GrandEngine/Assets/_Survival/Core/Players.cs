using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CO-OP-BASE-1, step 1 (reports/coop/PLAYERS-TYPE-1.md, agreed by the office 1 Jan 2027): the one way to say "which player".
    // A player has a number: his seat in this save. The first one is 0. This PC plays the one whose number is SaveParts.Me.
    // His body carries a PlayerHandle. What he has lies in PlayerParts under his number: it is there before his body is.
    // New code that means a player takes a PlayerHandle or a number. It does not ask Valley.Player or find by type
    // (the debt counter in Core/Tests goes red for that).
    public static class Players
    {
        static readonly List<PlayerHandle> all = new List<PlayerHandle>();
        static readonly SortedDictionary<int, PlayerParts> parts = new SortedDictionary<int, PlayerParts>();
        static readonly List<int> ids = new List<int>();

        // also run by CrashWatchRestart, which calls every method with this mark between the old scene and the new one
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            all.Clear();
            parts.Clear();
            ids.Clear();
        }

        /// <summary>Everyone with a body here, lowest number first</summary>
        public static IReadOnlyList<PlayerHandle> All => all;

        public static int LocalId => SaveParts.Me;

        /// <summary>The player this PC plays; null while his body does not stand</summary>
        public static PlayerHandle Local => ById(LocalId);

        /// <summary>What the player of this PC has; never null</summary>
        public static PlayerParts Mine => PartsOf(LocalId);

        /// <summary>Everyone who has parts, lowest number first. The player of this PC is always one of them</summary>
        public static IReadOnlyList<int> Ids
        {
            get
            {
                PartsOf(LocalId);
                return ids;
            }
        }

        /// <summary>The maker a made thing is marked with (Kept/KeptId): 0 is the world, so a player is his number + 1</summary>
        public static int MakerOf(int id) => id + 1;

        /// <summary>Null: this player has no body here</summary>
        public static PlayerHandle ById(int id)
        {
            foreach (var p in all)
                if (p && p.Id == id)
                    return p;
            return null;
        }

        public static PlayerParts PartsOf(int id)
        {
            if (parts.TryGetValue(id, out var have))
                return have;
            var made = new PlayerParts(id);
            parts.Add(id, made);
            ids.Clear();
            ids.AddRange(parts.Keys);
            return made;
        }

        /// <summary>The nearest body, height counted. `who` leaves players out (the fallen, say); equal distance: the lower number</summary>
        public static PlayerHandle Nearest(Vector3 at, Predicate<PlayerHandle> who = null)
        {
            PlayerHandle best = null;
            float least = float.MaxValue;
            foreach (var p in all)
            {
                if (!p || (who != null && !who(p)))
                    continue;
                float d = (p.transform.position - at).sqrMagnitude;
                if (d >= least)
                    continue;
                least = d;
                best = p;
            }
            return best;
        }

        /// <summary>Everyone within `metres`, height counted, into the caller's own list (emptied first)</summary>
        public static void Near(Vector3 at, float metres, List<PlayerHandle> into, Predicate<PlayerHandle> who = null)
        {
            into.Clear();
            foreach (var p in all)
            {
                if (!p || (who != null && !who(p)))
                    continue;
                if ((p.transform.position - at).sqrMagnitude <= metres * metres)
                    into.Add(p);
            }
        }

        /// <summary>Whoever makes a player's body calls this once it stands. No view: he is played on another PC</summary>
        public static PlayerHandle Add(int id, Walker body, PlayerView view)
        {
            var old = ById(id);
            if (old)
            {
                Debug.LogError($"Players: number {id} has a body already ({old.name}); {body.name} takes its place");
                all.Remove(old);
            }
            var p = body.gameObject.AddComponent<PlayerHandle>();
            p.Bind(id, body, view);
            int i = 0;
            while (i < all.Count && all[i].Id < id)
                i++;
            all.Insert(i, p);
            return p;
        }

        internal static void Gone(PlayerHandle p) => all.Remove(p);
    }
}
