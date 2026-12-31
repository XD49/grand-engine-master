using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Place
{
    // PLACE-4's start: one more of the land's makers, behind the crash's own, so the wreck lies and has given the forest its answer. With place.fill off it returns at once.
    static class PlaceLandStart
    {
        const float WreckM = 60f, HullM = 5f, FireM = 10f, SleeperM = 15f; // home's stand-ins (31 Dec): round the wake place; thaw sites off hull parts, off the wreck's fires, off a sleeper
        static readonly System.Action<TerrainGen, Vector3> maker = Land; static NightScene night; static WoodFireRig fire;
        // BeforeSceneLoad, and at the list's end each time: the crash puts itself there at SubsystemRegistration, also on a restart
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { LandStamps.Makers.Remove(maker); LandStamps.Makers.Add(maker); }
        static void Land(TerrainGen g, Vector3 site)
        {
            PlaceLand.Drop(g); if (!PlaceSwitch.Fill) return; var l = CrashLayout.Current; bool lies = l != null && l.Ok && l.WakePut != null; var wake = lies ? l.Stand : new Vector2(site.x, site.z); var puts = lies ? l.Puts.ToArray() : new CrashLayout.Put[0]; var fires = new List<Vector2>(); if (lies) foreach (var f in l.Fires) fires.Add(f.At);
            bool Gone(PlaceFill f, Vector2 p)
            {
                if ((p - wake).sqrMagnitude < WreckM * WreckM) return true; foreach (var q in puts) if (q.Inside(p, f.FootM + HullM)) return true; foreach (var q in fires) if ((q - p).sqrMagnitude < (f.FootM + FireM) * (f.FootM + FireM)) return true; return false;
            }
            PlaceLand.Never = Never; PlaceLand.Planted = Planted; PlaceLand.Busy = Busy; PlaceLand.Remake = Remake; PlaceLand.Make(g, wake, new Dictionary<string, System.Func<float, float, bool>> { ["forest"] = PlaceShadow.Forest(g) }, Gone);
        }
        // the sleepers are chosen after the land is made, and the wreck's own trees are planted later still, so both are asked here and not in the land
        static bool Never(string kind, Vector2 p, float roomM)
        {
            if (kind != "sleeper" && TableReader.Get("thaw_sites").Has(kind)) foreach (var s in CrashWatchSleepers.Spots) if ((new Vector2(s.At.x, s.At.z) - p).sqrMagnitude < SleeperM * SleeperM) return true;
            if (Night && night.Fall != null) foreach (var t in night.Fall.Trees) if ((new Vector2(t.At.x, t.At.z) - p).sqrMagnitude < roomM * roomM) return true; return false; // the deadfall's list and not the axe's: a tree he fells stays on it, so no thing appears where it stood
        }
        static NightScene Night => night ? night : night = Object.FindAnyObjectByType<NightScene>();
        // until they stand and the sleepers are chosen, no call is answered
        static bool Planted()
        {
            var l = CrashLayout.Current; bool lies = l != null && l.Ok; var c = lies ? Object.FindAnyObjectByType<CrashWatchRig>() : null; return (!Night || night.Fall != null) && (!lies || c && (c.HullNightLaid || c.HullNightGivenUp) && (!c.S.sleepersOn || CrashWatchSleepers.Picked));
        }
        static bool Busy(Vector2 p, float roomM) { if (!fire) fire = Object.FindAnyObjectByType<WoodFireRig>(); if (fire && fire.W != null) foreach (var w in fire.W.Pieces) if ((new Vector2(w.Mid.x, w.Mid.z) - p).sqrMagnitude < roomM * roomM) return true; return Built(p, roomM); } // a fire place, a log pile, his wood
        static GE.Survival.Loop.Grid.GridBuild grid; static float gridAt = -1f;
        static bool Built(Vector2 p, float roomM) // his leaning roofs, and his floors, walls and stairs
        {
            foreach (var b in GE.Survival.FireScene.Build.BuildRig.All) foreach (var t in b.Built) if ((new Vector2(t.Origin.x, t.Origin.z) - p).sqrMagnitude < (roomM + 3f) * (roomM + 3f)) return true;
            if (!grid && Time.unscaledTime > gridAt) { gridAt = Time.unscaledTime + 5f; grid = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); }
            if (grid) foreach (var s in grid.Slabs) if ((new Vector2(s.At.x, s.At.z) - p).sqrMagnitude < (s.R + roomM) * (s.R + roomM)) return true; return false;
        }
        // the loaded world has other places than the one that stood here: only the tiles of the forest where that is so are made again
        static void Remake(System.Func<Rect, bool> changed)
        {
            int n = DeadForestView.I ? DeadForestView.I.Remake(changed) : 0, back = 0; var f = PlaceLand.Gen.Valley.Forest;
            // an untouched tree the axe holds near him, where this world has none: it is called far, so the forest takes it back by its own rule within 0.1 s, and the new tile does not have it
            var axe = Object.FindAnyObjectByType<WoodAxe>(); if (axe && GE.Survival.Camp.ForestWood.I) foreach (var s in GE.Survival.Camp.ForestWood.I.Standing) if (s.Go && axe.Trees.Count > 0 && axe.Trees[0] != s && !s.Falling && s.Swings == 0 && f.KeepFree(s.At.x, s.At.z)) { s.At += new Vector3(1000f, 0f, 0f); back++; }
            Debug.Log($"PLACE-4: {n} tiles of the forest are made again, {back} trees near him go back to it");
        }
    }
}
