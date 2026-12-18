using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm
{
    // SWARM-1b: the swarm playground's own bits. A row of gnawable wall cells south of the start; debug keys behind Alt to send
    // waves at you (Alt+1 a clump, Alt+2 a line, Alt+3 a wave of three clumps and two lines, Alt+0 clears); a small line of numbers.
    public sealed class SwarmPlay : MonoBehaviour
    {
        public bool wallRow = true; public float wallZ = -16f, wallHalfX = 20f;
        public float sendM = 45f;
        SwarmRig rig; SwarmLife life; bool built;

        void Update()
        {
            if (!rig) { rig = GetComponent<SwarmRig>(); life = GetComponent<SwarmLife>(); }
            if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            if (!built) { built = true; if (wallRow) Walls(); }
            var kb = Keyboard.current; if (kb == null || !(kb.leftAltKey.isPressed || kb.rightAltKey.isPressed)) return;
            if (kb.digit1Key.wasPressedThisFrame) Send(SwarmRig.Shape.Clump, 12, 0f);
            if (kb.digit2Key.wasPressedThisFrame) Send(SwarmRig.Shape.Line, 10, 0f);
            if (kb.digit3Key.wasPressedThisFrame) Wave();
            if (kb.digit0Key.wasPressedThisFrame) rig.Clear();
        }
        Vector3 Ahead(float offDeg, float m)
        {
            var cam = rig.Host.Camera ? rig.Host.Camera.transform : rig.Host.Player.transform; var f = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            if (f.sqrMagnitude < 1e-4f) f = Vector3.forward; f = Quaternion.Euler(0f, offDeg, 0f) * f; return rig.Host.Player.transform.position + f * m;
        }
        public int Send(SwarmRig.Shape s, int n, float offDeg, float m = -1f)
        {
            var at = Ahead(offDeg, m > 0f ? m : sendM); return rig.SpawnGroup(at, rig.Host.Player.transform.position - at, n, s);
        }
        public void Wave() { Send(SwarmRig.Shape.Clump, 10, -25f); Send(SwarmRig.Shape.Clump, 8, 20f, sendM + 10f); Send(SwarmRig.Shape.Clump, 12, 0f, sendM + 22f); Send(SwarmRig.Shape.Line, 9, -8f, sendM + 6f); Send(SwarmRig.Shape.Line, 9, 12f, sendM + 16f); }

        void Walls()
        {
            var g = rig.Host.Ground; var root = new GameObject("wall row (SWARM-1b test)").transform; root.SetParent(transform, false);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor", new Color(0.36f, 0.30f, 0.23f)); mat.SetFloat("_Smoothness", 0.1f);
            for (float x = -wallHalfX + 0.5f; x < wallHalfX; x += 1f)
            {
                if (!g.Contains(x, wallZ)) continue; float y = g.SurfaceHeight(x, wallZ);
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = $"wall cell {x:0}"; go.transform.SetParent(root, false);
                go.transform.position = new Vector3(x, y + 0.7f, wallZ); go.transform.localScale = new Vector3(0.96f, 1.4f, 0.3f);
                go.GetComponent<MeshRenderer>().sharedMaterial = mat; go.AddComponent<SwarmWallCell>();
            }
        }

        GUIStyle st;
        void OnGUI()
        {
            if (!rig) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            string l = $"Alt+1 clump   Alt+2 line   Alt+3 wave   Alt+0 clear      alive {rig.Alive}   killed {rig.Kills}";
            if (life) l += $"   bites {life.Bites}   drags {life.Drags}   scrap {life.ScrapsTaken}";
            GUI.color = new Color(1f, 1f, 1f, 0.75f); GUI.Label(new Rect(16f, Screen.height - 34f, Screen.width - 32f, 26f), l, st); GUI.color = Color.white;
        }
    }

    // one gnawable wall cell for the playground (Coder 2's real walls implement IBreakCell the same way)
    public sealed class SwarmWallCell : MonoBehaviour, IBreakCell
    {
        public float hp = 30f; float hp0; Bounds b; bool down; Vector3 home; float shakeT = -9f;
        public bool Blocking => !down;
        public Bounds Bounds => b;
        // the collider's bounds lag a just-moved transform until physics syncs
        void OnEnable() { var c = GetComponent<Collider>(); if (c) Physics.SyncTransforms(); b = c ? c.bounds : new Bounds(transform.position, transform.lossyScale); home = transform.position; hp0 = hp; BreakCells.Register(this); }
        void OnDisable() => BreakCells.Unregister(this);
        public void Damage(float d)
        {
            if (down) return; hp -= d; shakeT = Time.time;
            if (hp > 0f) return;
            down = true; var c = GetComponent<Collider>(); if (c) c.enabled = false;
            transform.position = home + Vector3.down * 0.45f; transform.rotation = Quaternion.Euler(75f * (Random.value < 0.5f ? 1f : -1f), Random.Range(-10f, 10f), 0f);
            Sfx.Play("wall_smash_wood", home, 0.9f, Random.Range(0.9f, 1.1f));
            BreakCells.Changed();
        }
        void Update()
        {
            if (down) return; float k = Mathf.Clamp01(1f - (Time.time - shakeT) / 0.15f);
            transform.position = home + (k > 0f ? Random.insideUnitSphere * 0.03f * k : Vector3.zero);
        }
        public float Left => hp0 > 0f ? hp / hp0 : 0f;
    }
}
