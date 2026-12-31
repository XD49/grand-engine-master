using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Loop
{
    // PACK-SAVE-1: the made things that stand, in the save's WORLD part (Core/SaveParts.cs; switch save.carried, off: nothing).
    // The storage boxes (place, turn, and every place inside with its things, written as the pack writes its own) and the stone
    // hearths (middle, radius, the stone weight paid). The work bench and the hammer's pieces are kept with their land page by
    // their own files (CrashWatch/CraftSlice.cs, Loop/Grid/GridSave.cs).
    // A load takes away the boxes and hearths that stand and sets the saved ones. A hearth whose ground is not in yet (it stands far
    // from him) is set when its ground comes in.
    public static class StandSave
    {
        const int Version = 1;
        public static int BoxesSaved, BoxesLoaded, HearthsSaved, HearthsLoaded, HearthsWaiting;

        public static void Boxes(StorageBoxes all)
        {
            SaveParts.Add(SaveParts.World, "boxes", w =>
            {
                w.Write(Version); w.Write(all.All.Count);
                foreach (var b in all.All)
                {
                    var p = b.Root.position; w.Write(p.x); w.Write(p.y); w.Write(p.z); w.Write(b.Root.eulerAngles.y);
                    w.Write(b.Inside.Slots.Length); foreach (var s in b.Inside.Slots) PackSave.SlotOut(w, s.Empty ? null : s.Id, s.Things);
                    BoxesSaved++;
                }
            }, r =>
            {
                int version = r.ReadInt32(); if (version != Version) throw new InvalidDataException($"the boxes' block is version {version}, this build reads {Version}");
                var fire = all.GetComponent<WoodFireRig>(); int n = r.ReadInt32();
                var read = new List<(Vector3 at, float yaw, List<(string id, List<object> things)> slots)>();
                for (int i = 0; i < n; i++)
                {
                    var at = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); float yaw = r.ReadSingle(); int ns = r.ReadInt32();
                    var slots = new List<(string, List<object>)>(); for (int k = 0; k < ns; k++) slots.Add(PackSave.SlotIn(r, fire));
                    read.Add((at, yaw, slots));
                }
                foreach (var b in all.All) if (b.Root) Object.Destroy(b.Root.gameObject); all.All.Clear();
                foreach (var (at, yaw, slots) in read)
                {
                    var b = all.Build(at, yaw);
                    for (int k = 0; k < slots.Count && k < b.Inside.Slots.Length; k++) if (slots[k].id != null) { b.Inside.Slots[k].Id = slots[k].id; b.Inside.Slots[k].Things.AddRange(slots[k].things); }
                    b.Inside.Touch(); BoxesLoaded++;
                }
            });
        }

        public static void Hearths(LoopHearth all, System.Func<Vector3, bool> groundIn)
        {
            SaveParts.Add(SaveParts.World, "hearths", w =>
            {
                w.Write(Version); w.Write(all.All.Count);
                foreach (var h in all.All) { w.Write(h.At.x); w.Write(h.At.y); w.Write(h.At.z); w.Write(h.R); w.Write(h.PaidKg); HearthsSaved++; }
            }, r =>
            {
                int version = r.ReadInt32(); if (version != Version) throw new InvalidDataException($"the hearths' block is version {version}, this build reads {Version}");
                int n = r.ReadInt32(); var read = new List<(Vector3 at, float rad, float paid)>();
                for (int i = 0; i < n; i++) read.Add((new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), r.ReadSingle(), r.ReadSingle()));
                foreach (var h in all.All) { if (h.Root) Object.Destroy(h.Root.gameObject); BuildExtras.SayGone(LoopHearth.PieceId, h.At); } all.All.Clear();
                all.StopAllCoroutines(); HearthsWaiting = 0;
                foreach (var (at, rad, paid) in read)
                {
                    if (groundIn(at)) { all.Set(at, rad).PaidKg = paid; HearthsLoaded++; }
                    else { HearthsWaiting++; all.StartCoroutine(Later(all, groundIn, at, rad, paid)); }
                }
            });
        }
        static IEnumerator Later(LoopHearth all, System.Func<Vector3, bool> groundIn, Vector3 at, float rad, float paid)
        {
            var wait = new WaitForSeconds(1f);
            while (!groundIn(at)) yield return wait;
            all.Set(at, rad).PaidKg = paid; HearthsLoaded++; HearthsWaiting--;
        }
    }
}
