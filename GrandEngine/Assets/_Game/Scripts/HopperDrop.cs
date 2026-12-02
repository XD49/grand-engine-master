using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Grey box v08 hoppers (LD note "Grey box v08 FBX for the Coder"): each item fed into the engine shows as a chunk that enters at
    // the nearest HopperMouth_<fuel|ore>_<side> of its kind (coal = fuel, the rest = ore) and falls into its HopperThroat, where it
    // vanishes. One ParticleSystem, ballistic: each chunk's lifetime is its flight time, so it dies at the throat. Visual only.
    public static class HopperDrop
    {
        struct Hop { public Vector3 mouth, throat; public bool fuel; }
        static List<Hop> hops; static int builtFrame = -1;
        static ParticleSystem ps;

        static void Build()
        {
            hops = new List<Hop>(); builtFrame = Time.frameCount;
            for (int s = 0; s < 4; s++)
            {
                var face = GameObject.Find(LayoutModels.Trays + "_" + "NESW"[s]); if (!face) continue;
                var all = face.GetComponentsInChildren<Transform>(true);
                foreach (var m in all)
                {
                    if (!m.name.StartsWith("HopperMouth_")) continue;
                    string key = m.name.Substring("HopperMouth_".Length).Split('.')[0];
                    foreach (var t in all)
                        if (t.name.StartsWith("HopperThroat_" + key)) { hops.Add(new Hop { mouth = m.position, throat = t.position, fuel = key.StartsWith("fuel") }); break; }
                }
            }
        }

        // from: where the item comes from (a belt or inserter cell, or the engineer's hand)
        public static void In(OreType t, Vector3 from)
        {
            if (Knobs.GetI("hopper_drop_on", 1) != 1) return;
            if (hops == null || hops.Count == 0 && builtFrame != Time.frameCount) Build();
            bool fuel = t == OreType.Coal; Hop best = default; float bd = float.MaxValue;
            foreach (var h in hops)
            {
                if (h.fuel != fuel) continue;
                float d = (new Vector2(h.mouth.x, h.mouth.z) - new Vector2(from.x, from.z)).sqrMagnitude;
                if (d < bd) { bd = d; best = h; }
            }
            if (bd == float.MaxValue) return;
            if (!ps) Make();
            // start on the rim towards the feeder, land in the throat after T seconds under gravity
            var dir = new Vector3(from.x - best.mouth.x, 0, from.z - best.mouth.z); dir = dir.sqrMagnitude > 1e-4f ? dir.normalized : Vector3.zero;
            var p0 = best.mouth + dir * 0.6f + new Vector3(Random.Range(-0.2f, 0.2f), 0.15f, Random.Range(-0.2f, 0.2f));
            var p1 = best.throat + new Vector3(Random.Range(-0.15f, 0.15f), 0.05f, Random.Range(-0.15f, 0.15f));
            float T = Knobs.Get("hopper_drop_time", 0.45f) * Random.Range(0.85f, 1.15f);
            var g = Physics.gravity;
            var em = new ParticleSystem.EmitParams
            {
                position = p0,
                velocity = (p1 - p0) / T - 0.5f * g * T,
                startLifetime = T,
                startSize = Knobs.Get("hopper_drop_size", 0.2f) * Random.Range(0.8f, 1.2f),
                startColor = Ore.Color(t),
                rotation3D = new Vector3(Random.Range(0, 360f), Random.Range(0, 360f), Random.Range(0, 360f)),
            };
            ps.Emit(em, 1);
        }

        static void Make()
        {
            var go = new GameObject("HopperDrop");
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false; main.loop = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1f; main.maxParticles = Knobs.GetI("hopper_drop_max", 200); main.startRotation3D = true;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.separateAxes = true;
            rot.x = new ParticleSystem.MinMaxCurve(-6f, 6f); rot.y = new ParticleSystem.MinMaxCurve(-6f, 6f); rot.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); r.mesh = cube.GetComponent<MeshFilter>().sharedMesh; Object.Destroy(cube);
            var sh = Shader.Find("Universal Render Pipeline/Particles/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Particles/Unlit");
            r.sharedMaterial = new Material(sh ? sh : Prim.Emissive(Color.white).shader);
            ps.Play();
        }
    }
}
