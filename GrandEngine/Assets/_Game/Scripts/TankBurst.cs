using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // K1 kill reward, visual only (Locked gm-kill-reward; reports/Mechanist - Playtest 1 engine and rewards v0.md, section 3).
    // Siphons and Knockers carry a tank of stolen fuel. Killed, it bursts: a pillar of flame, and the ore they stole sprays
    // out as glowing nuggets that land by the spill (the spill is still what you pick up). A Gusher is the full tank:
    // a taller pillar and a fountain. The tank is armoured: no weak spot, it only bursts at death, no chain blast.
    public class TankBurst : MonoBehaviour
    {
        static Material tankMat, fuelMat, flameMat;
        readonly List<Transform> nug = new List<Transform>();
        readonly List<Vector3> vel = new List<Vector3>();
        readonly List<Material> nugMat = new List<Material>();
        readonly List<Color> nugCol = new List<Color>();
        Transform pillar; Light l; Material pm; float t, life, h;

        public static void AddTank(Transform body, bool big)
        {
            if (!tankMat) tankMat = Prim.Mat(new Color(0.32f, 0.3f, 0.28f), 0.5f, 0.6f);
            if (!fuelMat) { fuelMat = Prim.Emissive(new Color(1f, 0.5f, 0.12f)); fuelMat.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.1f) * 2.5f); }
            float s = big ? 1.7f : 1f;
            float y = big ? 1.55f : 0.95f, z = big ? -0.75f : -0.42f;
            var tank = Prim.Shape(PrimitiveType.Cylinder, "Tank", body, new Vector3(0.36f * s, 0.26f * s, 0.36f * s), new Vector3(0, y, z), Color.white);
            tank.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            tank.GetComponent<Renderer>().sharedMaterial = tankMat;
            // the fuel window: a glowing band round the middle
            var band = Prim.Shape(PrimitiveType.Cylinder, "Fuel", body, new Vector3(0.38f * s, 0.06f * s, 0.38f * s), new Vector3(0, y, z), Color.white);
            band.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            band.GetComponent<Renderer>().sharedMaterial = fuelMat;
            foreach (var c in tank.GetComponents<Collider>()) Object.Destroy(c);
            foreach (var c in band.GetComponents<Collider>()) Object.Destroy(c);
        }

        public static void Make(Vector3 at, List<OreType> ore, bool big, bool gusher)
        {
            if (!flameMat) flameMat = Prim.Emissive(new Color(1f, 0.55f, 0.15f));
            var go = new GameObject("TankBurst"); go.transform.position = new Vector3(at.x, 0, at.z);
            var b = go.AddComponent<TankBurst>();
            b.h = gusher ? 9f : big ? 5.5f : 3.5f; b.life = gusher ? 1.6f : 0.9f;
            b.pm = new Material(flameMat); b.pm.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.12f) * 6f);
            b.pillar = Prim.Shape(PrimitiveType.Cylinder, "Flame", go.transform, new Vector3(0.6f, 0.01f, 0.6f), Vector3.zero, Color.white).transform;
            b.pillar.GetComponent<Renderer>().sharedMaterial = b.pm;
            b.pillar.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            foreach (var c in b.pillar.GetComponents<Collider>()) Object.Destroy(c);
            b.l = new GameObject("Light").AddComponent<Light>(); b.l.transform.SetParent(go.transform, false); b.l.transform.localPosition = Vector3.up * 1.5f;
            b.l.type = LightType.Point; b.l.color = new Color(1f, 0.55f, 0.2f); b.l.range = b.h * 2f; b.l.intensity = 25f;
            // the nuggets: one per stolen ore (up to 16), plus a few fuel sparks; a Gusher throws them high
            int n = Mathf.Min(16, ore.Count);
            for (int i = 0; i < n + (big ? 6 : 3); i++)
            {
                bool fuel = i >= n;
                var col = fuel ? new Color(1f, 0.6f, 0.15f) : Ore.Color(ore[i]);
                var m = Prim.Emissive(col); m.SetColor("_EmissionColor", Color.Lerp(col, new Color(1f, 0.5f, 0.1f), 0.5f) * 4f);
                var g = Prim.Shape(PrimitiveType.Cube, "Nugget", go.transform, Vector3.one * (fuel ? 0.1f : 0.18f), Vector3.up * 0.8f, Color.white);
                g.GetComponent<Renderer>().sharedMaterial = m;
                foreach (var c in g.GetComponents<Collider>()) Object.Destroy(c);
                var d = Random.insideUnitCircle.normalized * Random.Range(1.5f, gusher ? 4f : 3f);
                b.nug.Add(g.transform); b.nugMat.Add(m); b.nugCol.Add(col);
                b.vel.Add(new Vector3(d.x, Random.Range(gusher ? 9f : 4f, gusher ? 14f : 7f), d.y));
            }
            IsoCamera.Kick(gusher ? 0.25f : big ? 0.12f : 0.05f);
        }

        void Update()
        {
            float dt = Time.deltaTime; t += dt;
            // the pillar: up fast, hangs, thins out
            float up = Mathf.Clamp01(t / 0.12f), k = Mathf.Clamp01(1f - (t - 0.15f) / life);
            float hh = h * up;
            pillar.localScale = new Vector3(0.7f * (0.3f + 0.7f * k), Mathf.Max(0.01f, hh * 0.5f), 0.7f * (0.3f + 0.7f * k));
            pillar.localPosition = new Vector3(0, hh * 0.5f, 0);
            pm.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.12f) * 6f * k);
            l.intensity = 25f * k;
            if (k <= 0f && pillar.gameObject.activeSelf) pillar.gameObject.SetActive(false);
            // nuggets: arc out, land, cool from glowing to plain ore
            for (int i = 0; i < nug.Count; i++)
            {
                var p = nug[i].localPosition;
                if (p.y > 0.09f || vel[i].y > 0f)
                {
                    vel[i] += Vector3.down * 22f * dt;
                    p += vel[i] * dt;
                    if (p.y <= 0.09f) { p.y = 0.09f; vel[i] = Vector3.zero; }
                    nug[i].localPosition = p;
                    nug[i].Rotate(400f * dt, 300f * dt, 0);
                }
                float cool = Mathf.Clamp01((t - 0.6f) / 1.5f);
                nugMat[i].SetColor("_EmissionColor", Color.Lerp(nugCol[i], new Color(1f, 0.5f, 0.1f), 0.5f) * 4f * (1f - cool));
            }
            if (t > 3f) Destroy(gameObject);
        }
    }
}
