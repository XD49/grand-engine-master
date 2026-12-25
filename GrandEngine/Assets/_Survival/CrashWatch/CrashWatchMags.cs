using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // ONE-WORLD-1 (director 12-25, by the Lead): the first gun is the rifle of today, LYING IN THE HULL to be picked up with its first magazine;
    // no gun in his hands at the start. The spare magazines live in the PACK as a stacking item ("magazine"), no separate cap:
    //   the gun's own spare counter (LoopGun.RifleMags) is only a mirror of the pack's count, set by me each frame;
    //   a reload takes one from the pack; no magazine in the pack = no reload;
    //   an ammo case and a sleeper's box give pack items; a tap of F (or standing at the box) tops the pack up to spareMagsMax (6) and stops;
    //   holding F takes more, as far as the pack has room (switch HoldFTakesMore, ON); "no room in the pack" when it is full.
    // Two live numbers: CrashWatchSettings.spareMagsMax (the top-up, 6) and magStack (how many lie in one place of the pack, 6).
    public sealed partial class CrashWatchPatrol
    {
        public const string MagId = "magazine";
        public static bool RifleInHull = true;      // live switch, ON
        public static bool HoldFTakesMore = true;   // live switch, ON
        public static bool ProbeRifleInHand;        // a gate's: FORCED, the rifle in his hands at the start as before
        public const float RifleReachM = 1.6f, HoldAfterS = 0.5f, HoldBeatS = 0.4f;
        public bool HasRifle { get; private set; } public bool RifleLies => rifleLie; public Vector3 RifleAt { get; private set; } public float RifleTakenAtS { get; private set; } = -1f;
        public int PackMags => inv && inv.Inv != null ? inv.Inv.CountOf(MagId) : 0;
        public int MagsUsed { get; private set; } public int MagsNoRoom { get; private set; }
        Transform rifleLie; int mirror = -1; GE.Survival.Inventory.Inventory stackOn; float fDownT = -1f, holdBeatT = -9f;

        // the new body draws its own rifle and keeps it on his back when it is not in his hands (Loop/WorldPlayer): hidden till he takes the one in the hull
        Renderer[] bodyRifle; public bool BodyRifleShown { get; private set; } = true;
        Transform BodyRifleT() { var wp = WorldPlayer.I; var mix = wp && wp.Rig ? wp.Rig.Mix : null; return mix ? mix.Rifle : null; }
        void BodyRifle(bool show)
        {
            var t = BodyRifleT(); if (!t) return; if (bodyRifle == null || bodyRifle.Length == 0 || !bodyRifle[0]) bodyRifle = t.GetComponentsInChildren<Renderer>(true);
            foreach (var rd in bodyRifle) if (rd && rd.enabled != show) rd.enabled = show; BodyRifleShown = show;
        }
        public float RifleLieLongM { get; private set; }
        void StackHook()
        {
            if (!inv || inv.Inv == null || stackOn == inv.Inv) return; stackOn = inv.Inv; var prev = stackOn.StackOf; var set = S;
            stackOn.StackOf = id => id == MagId ? Mathf.Max(1, set.magStack) : prev(id);
        }
        /// <summary>magazines into the pack, one by one, up to `to` in the pack (-1: as far as it has room). Returns how many went in</summary>
        public int AddMags(int n, int to = -1)
        {
            if (!inv || inv.Inv == null) return 0; StackHook(); int g = 0;
            for (int k = 0; k < n; k++)
            {
                if (to >= 0 && inv.Inv.CountOf(MagId) >= to) break;
                if (CrashWatchSearch.PackTakes != null && !CrashWatchSearch.PackTakes(inv.Inv, MagId)) { MagsNoRoom++; break; }
                if (inv.Inv.Add(MagId, MagId) < 0) { MagsNoRoom++; break; }
                g++;
            }
            if (g > 0 && Gun) { mirror = -1; MirrorMags(); }
            return g;
        }
        // the gun's counter follows the pack. It fell since my last look: a reload took one (or a gate handed them over): out of the pack. It rose: someone topped the gun up the old way: into the pack
        void MirrorMags()
        {
            if (!Gun || !inv || inv.Inv == null) return; StackHook();
            if (mirror >= 0 && Gun.RifleMags < mirror) { int used = mirror - Gun.RifleMags; for (int k = 0; k < used; k++) if (inv.Inv.Remove(MagId)) MagsUsed++; }
            else if (mirror >= 0 && Gun.RifleMags > mirror) { int more = Gun.RifleMags - mirror; mirror = -1; for (int k = 0; k < more; k++) if (inv.Inv.Add(MagId, MagId) < 0) break; }
            Gun.rifleSpareMax = 999; Gun.HandOverRifle(); Gun.TopUpRifle(inv.Inv.CountOf(MagId)); mirror = Gun.RifleMags;
        }

        // the rifle on the hull floor, a step from his place, away from the hull fire
        void LayRifle()
        {
            var body = r.HullBodyAt; var away = Flat(body - r.HullFireAt); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; Vector3 best = body + away * 0.9f; float bestD = -1f;
            for (int k = 0; k < 12; k++)
            {
                var q = body + Quaternion.Euler(0f, k * 30f, 0f) * away * 0.9f; float y = r.StandY(q.x, q.z); if (Mathf.Abs(y - body.y) > 0.4f || !r.StandFree(q.x, y, q.z, 1.0f, out _)) continue;
                float d = Flat(q - r.HullFireAt).magnitude; if (d > bestD) { bestD = d; best = new Vector3(q.x, y, q.z); }
            }
            if (bestD < 0f) best.y = body.y;
            var root = new GameObject("Rifle (lying in the hull)").transform; root.position = best + Vector3.up * 0.06f; root.rotation = Quaternion.Euler(0f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg + 70f, 90f);
            var held = BodyRifleT(); if (!held) held = Gun.Held;
            if (held)
            {
                var copy = Instantiate(held.gameObject, root, false); copy.name = "rifle (a copy of the one he holds)"; copy.SetActive(true); copy.transform.localPosition = Vector3.zero; copy.transform.localRotation = Quaternion.identity; copy.transform.localScale = held.lossyScale;
                foreach (var mb in copy.GetComponentsInChildren<MonoBehaviour>(true)) Destroy(mb); foreach (var col in copy.GetComponentsInChildren<Collider>(true)) Destroy(col); foreach (var rd in copy.GetComponentsInChildren<Renderer>(true)) rd.enabled = true;
                // its length along the line from his place to the spot, where the floor is known free (12-25: at 70 degrees half of it lay inside a seat)
                { Transform ba = null, sk = null; foreach (var t in copy.GetComponentsInChildren<Transform>(true)) { if (t.name == "barrel") ba = t; else if (t.name == "stock") sk = t; }
                  var want = Flat(best - body); if (ba && sk && want.sqrMagnitude > 0.01f) { var rdB = ba.GetComponent<Renderer>(); var rdS = sk.GetComponent<Renderer>(); var lon = Flat((rdB ? rdB.bounds.center : ba.position) - (rdS ? rdS.bounds.center : sk.position)); if (lon.sqrMagnitude > 0.0001f) root.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(lon, want, Vector3.up), Vector3.up) * root.rotation; }
                  best = body + want.normalized * 0.6f; best.y = r.StandY(best.x, best.z); }
                var b = new Bounds(root.position, Vector3.zero); bool any = false; foreach (var rd in copy.GetComponentsInChildren<Renderer>()) { if (!any) { b = rd.bounds; any = true; } else b.Encapsulate(rd.bounds); }
                RifleLieLongM = any ? Mathf.Max(b.size.x, b.size.z) : 0f;
                if (any) root.position += new Vector3(best.x - b.center.x, best.y + 0.02f - b.min.y, best.z - b.center.z); // its middle over the spot, its lowest point on the floor
            }
            { var lg = new GameObject("find light (stand-in, teal)"); lg.transform.SetParent(root, true); lg.transform.position = best + Vector3.up * 0.5f; var li = lg.AddComponent<Light>(); li.type = LightType.Point; li.color = BoxGlow; li.intensity = BoxGlowIntensity; li.range = BoxGlowRangeM; li.shadows = LightShadows.None; }
            rifleLie = root; RifleAt = best;
            Debug.Log($"CW rifle: lying in the hull at ({best.x:0.0}, {best.y:0.0}, {best.z:0.0}), {Flat(best - body).magnitude:0.0} m from his hull place, {Flat(best - r.HullFireAt).magnitude:0.0} m from the hull fire; his hands are empty; {Gun.InMag} rounds in its magazine");
        }
        public bool RifleInReach()
        {
            if (!rifleLie || HasRifle || !one || one.Valley == null || !one.Valley.Player) return false; var me = one.Valley.Player.transform.position;
            return Flat(RifleAt - me).magnitude <= RifleReachM && Mathf.Abs(RifleAt.y - me.y) < 2.2f;
        }
        public bool TakeRifle()
        {
            if (!RifleInReach()) return false; tookFrame = Time.frameCount; HasRifle = true; RifleTakenAtS = Time.time - WokeAt; if (rifleLie) Destroy(rifleLie.gameObject); rifleLie = null;
            int spare = AddMags(S.startSpareMags); CrashWatchSheet.RifleGiven(Gun, spare); BodyRifle(true);
            if (inv.Inv.Selected < 0 && !Carrying()) { Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); }
            Say($"took the rifle: {Gun.InMag} rounds in it{(spare > 0 ? $", {spare} magazine{(spare == 1 ? "" : "s")} into the pack" : S.startSpareMags > 0 ? "; no room in the pack for its spare magazine" : "")}");
            GE.Survival.Core.Sfx.Play("pickup_rustle", RifleAt, 1f, 0.9f); GE.Survival.Core.Sfx.Play("reload_end", RifleAt, 0.5f, 0.9f);
            Debug.Log($"CW rifle: picked up {RifleTakenAtS:0} s after waking; {Gun.InMag} in the magazine, {PackMags} magazines in the pack");
            return true;
        }
        // F held on at a case or a box: one more magazine each beat, as far as the pack has room
        void HoldFTick()
        {
            var kb = Keyboard.current; if (kb == null) return;
            if (kb.fKey.wasPressedThisFrame) fDownT = Time.time; if (!kb.fKey.isPressed) { fDownT = -1f; return; }
            if (!HoldFTakesMore || fDownT < 0f || Time.time - fDownT < HoldAfterS || Time.time - holdBeatT < HoldBeatS) return;
            var c = CaseInReach(); SleeperBox box = null; if (c == null) foreach (var b in Boxes) if (b.In && b.Rifle > 0) box = b;
            if (c != null)
            {
                int at = c.Left.FindIndex(x => x.word == "magazine" || x.word == "magazines"); if (at < 0) return; holdBeatT = Time.time; tookFrame = Time.frameCount;
                if (AddMags(1) <= 0) { Say("no room in the pack"); fDownT = -1f; return; }
                var (w, n) = c.Left[at]; if (n <= 1) c.Left.RemoveAt(at); else c.Left[at] = (w, n - 1); c.Mags = Mathf.Max(0, c.Mags - 1);
                Say($"took 1 magazine ({PackMags} in the pack)"); GE.Survival.Core.Sfx.Play("reload_end", c.At, 0.55f);
                if (c.Empty) { if (c.Closed) c.Closed.SetActive(false); if (c.Open) c.Open.SetActive(true); }
            }
            else if (box != null)
            {
                holdBeatT = Time.time; if (AddMags(1) <= 0) { Say("no room in the pack"); fDownT = -1f; return; }
                box.Rifle--; BoxBeats++; Say($"from the box: a rifle magazine ({PackMags} in the pack); it has {box.Rifle} left"); GE.Survival.Core.Sfx.Play("reload_end", box.Root.position + Vector3.up * 0.4f, 0.55f);
                if (box.Rifle == 0) { if (box.Closed) box.Closed.SetActive(false); if (box.Open) box.Open.SetActive(true); }
            }
        }
    }
}
