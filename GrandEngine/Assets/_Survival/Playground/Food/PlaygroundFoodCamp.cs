using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Food;
using UnityEngine;

namespace GE.Survival.Playground
{
    // FOOD-1: the test place, 16 m behind where Play begins: food and injectors on the ground, a real fire (WoodFire and its FireView),
    // a post that bites, and a roofed corner. It is made when the food switch goes on and is gone when it goes off.
    public sealed class PlaygroundFoodCamp : MonoBehaviour
    {
        public const float Z = -19f, DummyX = 7f, RoofX = -7f, RoofHalf = 1.6f, RoofH = 2.5f;
        /// <summary>He is at the fire from this near its middle, m</summary>
        public const float AtFireM = 2.6f;
        /// <summary>A taken thing lies there again after this long, s: a test place does not run out</summary>
        public const float AgainS = 10f;
        const int BesideFire = 3;

        /// <summary>A thing on the ground: a food by its number, or -1 for an injector</summary>
        public sealed class Thing
        {
            public int Food;
            public Vector3 At;
            public GameObject Go;
            public float GoneT;
            public bool There => GoneT <= 0f;
            /// <summary>The same thing as the pack knows it: F takes it</summary>
            public PlaygroundPack.Lying Lying;
        }
        /// <summary>A food set down by the fire</summary>
        public sealed class Set
        {
            public int Food;
            public float Heat;
            public GameObject Go;
            public int Place;
            public bool Hot => FoodHeat.IsHot(Heat);
        }
        public readonly List<Thing> Things = new List<Thing>();
        public readonly List<Set> Heating = new List<Set>();
        public WoodFire Fire { get; private set; }
        public bool Burning { get; private set; }
        public Vector3 FireAt { get; private set; }
        public Vector3 DummyAt { get; private set; }
        public Vector3 RoofAt { get; private set; }
        public float FireKw
        {
            get
            {
                float k = 0f;
                foreach (var g in Fire.Groups) k += g.Kw;
                return k;
            }
        }

        FoodSettings s;
        FireSceneSettings fireLook;
        FireView view;
        System.Func<float, float, float> ground;
        readonly List<Material> mats = new List<Material>();
        Material[] foodMat;
        Material injMat, metal, wood, post, bite, charred;
        Renderer jaw;
        AudioSource crackle;
        float biteT, snapT;

        Material Mat(string n, Color c, float smooth = 0.1f)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            mats.Add(m);
            return m;
        }
        GameObject Part(Transform parent, PrimitiveType type, string n, Vector3 at, Vector3 size, Material m, bool solid = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = n;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            if (!solid) DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        public void Build(FoodSettings settings, FireSceneSettings look, float laneX, System.Func<float, float, float> groundY)
        {
            s = settings;
            fireLook = look;
            ground = groundY;
            foodMat = new[] { Mat("food tin", new Color(0.55f, 0.57f, 0.6f), 0.5f), Mat("food bar", new Color(0.5f, 0.33f, 0.16f)), Mat("food officer", new Color(0.2f, 0.27f, 0.16f)) };
            injMat = Mat("injector", new Color(0.85f, 0.88f, 0.9f), 0.5f);
            metal = Mat("camp roof", new Color(0.3f, 0.32f, 0.35f));
            wood = Mat("camp post", new Color(0.33f, 0.25f, 0.17f));
            post = Mat("biting post", new Color(0.23f, 0.23f, 0.25f));
            bite = Mat("biting post jaw", new Color(0.55f, 0.1f, 0.08f));
            charred = Mat("camp fire wood", new Color(0.05f, 0.045f, 0.04f));
            Vector3 On(float x, float z) => new Vector3(x, ground(x, z), z);

            for (int k = 0; k < 11; k++)
            {
                int food = k < 3 ? 0 : k < 6 ? 1 : k < 8 ? 2 : -1;
                var t = new Thing { Food = food, At = On(laneX - 3f + 0.6f * k, Z + 3.2f) };
                t.Go = Body(food, t.At);
                Things.Add(t);
            }
            MakeFire(On(laneX, Z));
            DummyAt = On(laneX + DummyX, Z);
            var d = new GameObject("biting post").transform;
            d.SetParent(transform, false);
            d.position = DummyAt;
            Part(d, PrimitiveType.Cylinder, "post", new Vector3(0f, 0.8f, 0f), new Vector3(0.35f, 0.8f, 0.35f), post, true);
            jaw = Part(d, PrimitiveType.Cube, "jaw", new Vector3(0f, 1.35f, 0f), new Vector3(0.5f, 0.22f, 0.5f), bite).GetComponent<Renderer>();

            RoofAt = On(laneX + RoofX, Z);
            var r = new GameObject("roofed corner").transform;
            r.SetParent(transform, false);
            r.position = RoofAt;
            Part(r, PrimitiveType.Cube, "roof", new Vector3(0f, RoofH + 0.06f, 0f), new Vector3(RoofHalf * 2f + 0.3f, 0.12f, RoofHalf * 2f + 0.3f), metal, true);
            Part(r, PrimitiveType.Cube, "back wall", new Vector3(-RoofHalf, RoofH * 0.5f, 0f), new Vector3(0.12f, RoofH, RoofHalf * 2f), metal, true);
            foreach (float z in new[] { -RoofHalf, RoofHalf }) Part(r, PrimitiveType.Cube, "post", new Vector3(RoofHalf, RoofH * 0.5f, z), new Vector3(0.12f, RoofH, 0.12f), wood, true);
        }
        /// <summary>A food, or with -1 an injector, standing on that point</summary>
        public GameObject Body(int food, Vector3 at)
        {
            var t = new GameObject(food < 0 ? "injector" : s.foods[food].name).transform;
            t.SetParent(transform, false);
            t.position = at;
            if (food == 0) Part(t, PrimitiveType.Cylinder, "tin", new Vector3(0f, 0.07f, 0f), new Vector3(0.12f, 0.07f, 0.12f), foodMat[0]);
            else if (food == 1) Part(t, PrimitiveType.Cube, "bar", new Vector3(0f, 0.025f, 0f), new Vector3(0.2f, 0.05f, 0.09f), foodMat[1]);
            else if (food == 2) Part(t, PrimitiveType.Cube, "box", new Vector3(0f, 0.06f, 0f), new Vector3(0.26f, 0.12f, 0.18f), foodMat[2]);
            else
            {
                var tube = Part(t, PrimitiveType.Cylinder, "tube", new Vector3(0f, 0.03f, 0f), new Vector3(0.05f, 0.11f, 0.05f), injMat);
                tube.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
            return t.gameObject;
        }

        // ---- the fire: the real wood fire, kept fed ----
        void MakeFire(Vector3 at)
        {
            FireAt = at;
            Fire = new WoodFire(new WoodFireSettings { warmPool = true });
            void Lay(string kind, float len, Vector3 mid, float deg)
            {
                var h = Quaternion.Euler(0f, deg, 0f) * Vector3.forward * len * 0.5f;
                var p = Fire.Make(kind, 0.12f, at + mid - h, at + mid + h);
                Fire.Pieces.Add(p);
                var go = Part(transform, PrimitiveType.Cylinder, "fire wood", Vector3.zero, new Vector3(p.R * 2f, len * 0.5f, p.R * 2f), charred);
                go.transform.position = p.Mid;
                go.transform.rotation = Quaternion.FromToRotation(Vector3.up, p.B - p.A);
            }
            Lay("log", 0.45f, new Vector3(-0.09f, 0.06f, 0f), 0f);
            Lay("log", 0.45f, new Vector3(0.09f, 0.06f, 0f), 0f);
            for (int k = 0; k < 4; k++) Lay("stick", 0.7f, new Vector3(0f, 0.13f + 0.02f * k, 0f), 25f + 45f * k);
            if (fireLook) view = FireView.Make(transform, fireLook, "Food camp fire");
            else Debug.LogWarning("FOOD-1: no fire look (Resources/PlaygroundFoodRefs)");
            Keep(true);
        }
        void Keep(bool burn)
        {
            Burning = burn;
            foreach (var p in Fire.Pieces)
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i];
                    g.S = burn ? SegState.Burning : SegState.Cold;
                    g.Heat = burn ? 1f : 0f;
                    g.Kg = g.Kg0;
                    g.Water = 0f;
                    g.Charred = true;
                    p.S[i] = g;
                }
        }
        /// <summary>What the fire gives a body there, degrees: as the wood fire's rig has it, with its cap</summary>
        public float FireC(Vector3 feet) => FireRig.FeltCap(Fire.FeltC(feet + Vector3.up * 1.2f), fireLook ? fireLook.feltFireMaxC : 35f);
        public bool AtFire(Vector3 feet) => Flat(feet - FireAt) <= AtFireM;
        public bool UnderRoof(Vector3 feet)
        {
            var d = feet - RoofAt;
            return Mathf.Abs(d.x) <= RoofHalf && Mathf.Abs(d.z) <= RoofHalf && d.y < RoofH;
        }
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

        public void Step(bool burn, float dt)
        {
            foreach (var t in Things)
            {
                if (t.There) continue;
                t.GoneT -= dt;
                if (!t.There) continue;
                t.Go.SetActive(true);
                Back?.Invoke(t);
            }
            Keep(burn);
            Fire.Step(dt, Vector2.right, 0f);
            WoodGroup big = null;
            foreach (var g in Fire.Groups)
                if (big == null || g.Kw > big.Kw) big = g;
            bool lit = burn && big != null;
            if (view)
            {
                if (view.gameObject.activeSelf != lit) view.gameObject.SetActive(lit);
                if (lit)
                {
                    WoodFlames.FeetOf(Fire, big, view);
                    view.Show(WoodFireRig.LookOf(big), big.Kw, 0, 0f, big.WoodKg, FireAt, Vector2.right, 0f, dt, big.Burning, Fading.None, 0f);
                }
            }
            if (!crackle) crackle = Sfx.Loop("fire_small_loop", "food camp fire");
            Sfx.SetLoop(crackle, lit ? 0.6f : 0f, FireAt);
            foreach (var h in Heating) h.Heat = FoodHeat.Step(s, h.Heat, burn, dt);
            snapT = Mathf.Max(0f, snapT - dt);
            jaw.transform.localPosition = new Vector3(0f, 1.35f - 0.35f * snapT / 0.2f, 0f);
        }

        /// <summary>A taken thing lies there again</summary>
        public System.Action<Thing> Back;
        public void Take(Thing t)
        {
            t.GoneT = AgainS;
            t.Go.SetActive(false);
        }
        public bool Room => Heating.Count < BesideFire;
        /// <summary>Where the next one is set down: on his side of the fire, close to the flames</summary>
        public Vector3 NextAt(out int place)
        {
            int free = 0;
            while (Heating.Exists(h => h.Place == free)) free++;
            place = free;
            var at = FireAt + Quaternion.Euler(0f, (free - 1) * 35f, 0f) * Vector3.forward * 0.62f;
            at.y = ground(at.x, at.z);
            return at;
        }
        public bool SetDown(int food)
        {
            if (!Room) return false;
            var at = NextAt(out int place);
            Heating.Add(new Set { Food = food, Place = place, Go = Body(food, at) });
            return true;
        }
        public void TakeBack(Set h)
        {
            Heating.Remove(h);
            Destroy(h.Go);
        }
        public Set HotOne => Heating.Find(h => h.Hot);

        /// <summary>The post: true when it bites now</summary>
        public bool Bites(Vector3 feet, float reach, float every, float dt)
        {
            biteT = Mathf.Max(0f, biteT - dt);
            if (biteT > 0f || Flat(feet - DummyAt) > reach) return false;
            biteT = every;
            snapT = 0.2f;
            Sfx.Play("bite", DummyAt + Vector3.up);
            return true;
        }
        void OnDestroy()
        {
            if (crackle) Sfx.SetLoop(crackle, 0f, FireAt);
            foreach (var m in mats) Destroy(m);
        }
    }
}
