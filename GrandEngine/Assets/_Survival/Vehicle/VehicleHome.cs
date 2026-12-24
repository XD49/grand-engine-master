using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-2: the playground's stand-in home: a ring of posts round the start, where modules can be changed
    public sealed partial class VehicleHost
    {
        public const float HomeMinM = 5f, HomeMaxM = 60f;
        public HomeArea Home { get; private set; }
        public VehicleModules Modules { get; private set; }
        Transform ring;
        void MakeHome()
        {
            var at = Course.Start(Course.Lanes[0]);
            Home = new HomeArea { Name = "home (stand-in)", At = at, RadiusM = Mathf.Clamp(Presets.HomeM, HomeMinM, HomeMaxM) };
            HomeAreas.Add(Home);
            Ring();
        }
        public void SetHome(float radius)
        {
            Home.RadiusM = Mathf.Clamp(radius, HomeMinM, HomeMaxM);
            Presets.HomeM = Home.RadiusM;
            Ring();
            Touch();
        }
        void Ring()
        {
            if (ring) Destroy(ring.gameObject);
            ring = new GameObject("Home ring").transform;
            ring.SetParent(world, false);
            if (!homeMat) homeMat = Lit("home post", 0.75f);
            int n = Mathf.Max(8, Mathf.RoundToInt(Home.RadiusM * 2f * Mathf.PI / 4f));
            for (int k = 0; k < n; k++)
            {
                var p = Home.At + Quaternion.Euler(0f, 360f * k / n, 0f) * Vector3.forward * Home.RadiusM;
                if (!Inside.Contains(new Vector2(p.x, p.z))) continue;
                var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(g.GetComponent<Collider>()); // only a mark: he drives through it
                g.name = "home post";
                g.transform.SetParent(ring, false);
                g.transform.position = new Vector3(p.x, Ground.SurfaceHeight(p.x, p.z) + 0.5f, p.z);
                g.transform.localScale = new Vector3(0.08f, 0.5f, 0.08f);
                g.GetComponent<Renderer>().sharedMaterial = homeMat;
            }
        }
        Material homeMat;

        /// <summary>Changes a module, or says why not</summary>
        public bool Swap(int slot, string name)
        {
            bool ok = Modules.TrySwap(slot, name, out var why);
            Say(why);
            if (!ok) return false;
            look.Build(Car, kit);
            Touch();
            return true;
        }
        /// <summary>Changes how many slots it has, or says why not</summary>
        public bool SetSlots(int n)
        {
            if (!Modules.Open(out var why))
            {
                Say(why);
                return false;
            }
            Spec.slots = Mathf.Clamp(n, 0, VehicleModules.MostSlots);
            Changed(true);
            return true;
        }
        void ModuleRows()
        {
            Title("Modules (changed only at home)");
            bool open = Modules.Open(out var why);
            GUILayout.Label(why);
            GUILayout.BeginHorizontal();
            GUILayout.Label($"free slots: {Spec.slots}", GUILayout.Width(100f));
            // how many slots it has is the test's choice, not his in the game; but fewer slots take a module out, so it is locked away from home too
            GUI.enabled = open;
            for (int k = 0; k <= VehicleModules.MostSlots; k++) if (GUILayout.Toggle(Spec.slots == k, k.ToString(), GUI.skin.button, GUILayout.Width(40f)) && Spec.slots != k) SetSlots(k);
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            for (int k = 0; k < Spec.slots; k++)
            {
                var has = Modules.In(k);
                var kind = VehicleModules.Of(has);
                GUI.enabled = open;
                if (GUILayout.Button($"slot {k + 1}: {(has == "" ? "empty" : has)}{(open ? "   (click: the next one)" : "   LOCKED")}")) Swap(k, Modules.After(k));
                GUI.enabled = true;
                if (kind != null) GUILayout.Label($"     gives {kind.Gives}; takes {kind.Takes}{(kind.Works ? "" : ". DOES NOTHING YET")}");
            }
            GUILayout.Label($"Home reaches this far from the start, m:  {Home.RadiusM:0}");
            float to = GUILayout.HorizontalSlider(Home.RadiusM, HomeMinM, HomeMaxM);
            if (!Mathf.Approximately(to, Home.RadiusM)) SetHome(to);
        }
    }
}
