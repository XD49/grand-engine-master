using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // HAUL-WEIGHT-1: what the haul rule needs of the wood rig. The loaded and the far-off pieces are data; they are drawn
    // by the same one batch as the wood that lies about (WoodDraw), so there is one look and one draw path.
    public sealed partial class WoodFireRig
    {
        /// <summary>On: what he drags counts as weight in LoopHaul's one rule, so the rig adds no load and no slowing of its own for it</summary>
        [System.NonSerialized] public bool OneRule;
        /// <summary>Set by the hands' own script: where the middle of the end he drags is to be (the piece, its far end)</summary>
        [System.NonSerialized] public System.Func<WoodPiece, Vector3, Vector3?> DragHold;
        [Tooltip("The end comes to his hand at this speed, m/s")] public float dragToHandMS = 1.5f;
        WoodPiece handDrag;
        Vector3 handOff;
        /// <summary>The one rule's drag: the end in his hand at the hand's height, the far end on the ground, towed</summary>
        bool DragByHand(Vector3 bodyAt)
        {
            var p = Dragged;
            if (!OneRule || DragHold == null || p == null || p.AllAsh || !W.Pieces.Contains(p)) return false;
            var grip = dragByA ? p.A : p.B;
            var far = dragByA ? p.B : p.A;
            var asked = DragHold(p, far);
            if (asked == null) return false;
            if (handDrag != p)
            {
                handDrag = p;
                handOff = grip - bodyAt;
            }
            handOff = Vector3.MoveTowards(handOff, asked.Value - bodyAt, dragToHandMS * Time.deltaTime);
            float r = VisR(p);
            var to = bodyAt + handOff;
            float low = bound.SurfaceHeight(to.x, to.z) + r;
            to.y = Mathf.Clamp(to.y, low, low + p.Len * 0.6f);
            var back = Flat(far - to);
            back = back.sqrMagnitude > 1e-6f ? back.normalized : -Flat(one.Valley.Player.transform.forward).normalized;
            // the far end is where the piece's length meets the ground on that line
            var end = far;
            for (int i = 0; i < 4; i++)
            {
                float dy = to.y - end.y;
                float flat = Mathf.Sqrt(Mathf.Max(0.01f, p.Len * p.Len - dy * dy));
                end = new Vector3(to.x, 0f, to.z) + back * flat;
                end.y = bound.SurfaceHeight(end.x, end.z) + r;
            }
            if (dragByA)
            {
                p.A = to;
                p.B = end;
            }
            else
            {
                p.A = end;
                p.B = to;
            }
            p.Layout();
            return true;
        }
        const string StoneModel = "CrashWatch/CoverRock_Low_A";
        static readonly Color RockCol = new Color(0.33f, 0.34f, 0.36f);
        static readonly Color OreCol = new Color(0.40f, 0.22f, 0.13f);
        static readonly Color MetalCol = new Color(0.22f, 0.23f, 0.25f);
        Material stoneMat;
        Mesh stoneMesh;
        Matrix4x4 stoneFit = Matrix4x4.identity;

        /// <summary>The rock's shape: a stand-in, the crash site's low cover rock (a cube where a project has none)</summary>
        public static Mesh StoneShape()
        {
            var go = Resources.Load<GameObject>(StoneModel);
            var mf = go ? go.GetComponentInChildren<MeshFilter>() : null;
            return mf ? mf.sharedMesh : null;
        }
        WoodDraw.Kind StoneKind()
        {
            if (!stoneMesh)
            {
                stoneMesh = StoneShape();
                if (!stoneMesh) stoneMesh = cubeMesh;
                var b = stoneMesh.bounds;
                // the model drawn into a box of one metre round its middle
                stoneFit = Matrix4x4.Scale(new Vector3(1f / b.size.x, 1f / b.size.y, 1f / b.size.z)) * Matrix4x4.Translate(-b.center);
            }
            if (!stoneMat)
            {
                stoneMat = new Material(woodMat) { name = "hauled stone" };
                stoneMat.SetFloat("_Smoothness", 0.25f);
            }
            return new WoodDraw.Kind { Mesh = stoneMesh, Mat = stoneMat };
        }

        // CHARCOAL-LOOK-1: the same broken shape, its own look
        Material lumpMat;
        WoodDraw.Kind LumpKind()
        {
            if (!lumpMat) lumpMat = CharcoalLook.Mat(woodMat);
            return new WoodDraw.Kind { Mesh = stoneMesh, Mat = lumpMat };
        }
        void DrawLump(int slot, WoodPiece p, int i, Matrix4x4 m, Color col, Color em)
        {
            var axis = p.B - p.A;
            var dir = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.right;
            draw.Set(slot, CharcoalLook.Draw, m * CharcoalLook.Pose(p, p.S[i].At, dir, VisR(p, i), axis.magnitude / p.S.Length, stoneFit), col, em);
        }
        // a lump has no sawn ends: their two places hold the dark where it touches the ground. None on a lump that lies on another
        void DrawContact(int slot, WoodPiece p, float r)
        {
            var at = p.S[0].At;
            float y = bound.SurfaceHeight(at.x, at.z);
            if (p.Held || p.AllAsh || CharcoalLook.S.contact <= 1f || at.y - r > y + 0.04f)
            {
                draw.Hide(slot);
                draw.Hide(slot + 1);
                return;
            }
            const float d = 0.12f;
            float overX = bound.SurfaceHeight(at.x + d, at.z) - bound.SurfaceHeight(at.x - d, at.z);
            float overZ = bound.SurfaceHeight(at.x, at.z + d) - bound.SurfaceHeight(at.x, at.z - d);
            var up = new Vector3(-overX, 2f * d, -overZ).normalized;
            var axis = p.B - p.A;
            for (int k = 0; k < 2; k++)
            {
                var m = CharcoalLook.Contact(p, new Vector3(at.x, y, at.z), up, axis, r, axis.magnitude, k, stoneFit);
                draw.Set(slot + k, CharcoalLook.Draw, m, CharcoalLook.ContactTint(k), Color.black);
            }
        }
        // the instanced drawing switched off: the same shape as an object of its own
        void ShowLump(Transform tr, WoodPiece p, int i)
        {
            var axis = p.B - p.A;
            var dir = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.right;
            var m = CharcoalLook.Pose(p, p.S[i].At, dir, VisR(p, i), axis.magnitude / p.S.Length, stoneFit);
            tr.GetComponent<MeshFilter>().sharedMesh = stoneMesh;
            tr.GetComponent<Renderer>().sharedMaterial = lumpMat;
            tr.SetPositionAndRotation(m.GetColumn(3), m.rotation);
            tr.localScale = m.lossyScale;
        }

        /// <summary>Out of the hands or let go of the drag, without setting it down; the next in the arms comes up</summary>
        public void LeaveHands(WoodPiece p)
        {
            if (p == null) return;
            if (p == Dragged)
            {
                LetGoDragged();
                return;
            }
            if (p == Live)
            {
                PutAway(p);
                NextUp();
                return;
            }
            Hands.Remove(p);
            p.Held = false;
        }

        // ---------------- pieces that are data only ----------------
        /// <summary>Its body goes at once: a body still settling writes the piece's ends once more before the next Sync</summary>
        public void DropBody(WoodPiece p)
        {
            bodies?.Drop(p);
        }
        /// <summary>Changes when the batch is made anew: slots taken from the old one are void</summary>
        public object DrawKey => draw;
        /// <summary>The batch draws, or there is no picture at all (a run without a graphics card)</summary>
        public bool CanDrawData => Instanced || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        public int SlotsOf(WoodPiece p) => SlotN(p);
        public int TakeSlots(WoodPiece p) => Instanced ? draw.Alloc(SlotN(p)) : -1;
        public void GiveSlots(int at, int n)
        {
            if (at >= 0 && Instanced) draw.Free(at, n);
        }
        public void DrawNow()
        {
            if (Instanced) draw.End();
        }

        /// <summary>Pieces whose drawn thickness was changed: each lies again where it lay, with a body of the new size, the lowest first.
        /// What he holds, what is built and what burns is left as it is</summary>
        public void RestAgain(System.Predicate<WoodPiece> which)
        {
            var again = new List<WoodPiece>();
            foreach (var p in W.Pieces)
                if (which(p) && !p.Held && !p.Carried && !p.Fixed && !p.AnyHot && !p.AllAsh && p != Dragged) again.Add(p);
            again.Sort((a, b) => a.Mid.y.CompareTo(b.Mid.y));
            foreach (var p in again)
            {
                if (twin.TryGetValue(p, out var t))
                {
                    Hold.Remove(t);
                    twin.Remove(p);
                }
                PlaceAt(p, p.Mid, p.B - p.A);
            }
        }

        /// <summary>How thick the body is that his hands take hold of, cm (0: it has none)</summary>
        public float GrabCm(WoodPiece p)
        {
            return twin.TryGetValue(p, out var t) ? t.RadiusM * 200f : 0f;
        }

        /// <summary>One piece drawn as it lies between its ends, moved by m (cold pieces: no glow)</summary>
        public void DrawPiece(int sl, WoodPiece p, Matrix4x4 m)
        {
            if (sl < 0 || !Instanced) return;
            var axis = p.B - p.A;
            var dir = axis.sqrMagnitude > 1e-8f ? axis.normalized : Vector3.right;
            if (p.Stone)
            {
                var turn = Quaternion.FromToRotation(Vector3.forward, dir) * Quaternion.Euler(0f, 0f, p.Id * 97f);
                float w = p.Cm * 0.01f;
                var col = p.Kind == "ore" ? OreCol : p.Kind == "metal" || p.Kind == "plate" || p.Kind == "glow_scrap" ? MetalCol : RockCol;
                col *= 0.9f + 0.2f * Mathf.Repeat(p.Id * 0.618f, 1f);
                draw.Set(sl, 2, m * Matrix4x4.TRS(p.Mid, turn, new Vector3(w, w, p.Len)) * stoneFit, col, Color.black);
                return;
            }
            var rot = Quaternion.FromToRotation(Vector3.up, dir);
            int n = p.S.Length;
            float segLen = axis.magnitude / n;
            for (int i = 0; i < n; i++)
            {
                var s = p.S[i];
                float r = VisR(p, i);
                var col = ColdCol(p, i);
                if (CharcoalLook.Is(p)) DrawLump(sl + i, p, i, m, CharcoalLook.Tint(p, s), Color.black);
                else draw.Set(sl + i, 0, m * Matrix4x4.TRS(s.At, rot, new Vector3(r * 2f, segLen * 0.5f * (s.S == SegState.Ash ? 0.6f : 1f), r * 2f)), col, Color.black);
                draw.Hide(sl + n + 2 + i);
            }
            for (int k = 0; k < 2; k++)
            {
                int i = k == 0 ? 0 : n - 1;
                var s = p.S[i];
                if (p.Cm < 5f || p.Kind == "trunk" || CharcoalLook.Is(p) || s.S == SegState.Ash)
                {
                    draw.Hide(sl + n + k);
                    continue;
                }
                float r = VisR(p, i) * 1.94f;
                var at = k == 0 ? p.A - dir * 0.004f : p.B + dir * 0.004f;
                draw.Set(sl + n + k, 0, m * Matrix4x4.TRS(at, rot, new Vector3(r, 0.004f, r)), s.Charred ? ColdCol(p, i) : Grain, Color.black);
            }
        }
        // the colours ShowWood gives a cold piece
        static Color ColdCol(WoodPiece p, int i)
        {
            var s = p.S[i];
            if (s.S == SegState.Ash) return Ash;
            if (s.Charred && p.Kind == "charcoal") return Char;
            if (s.Charred) return Color.Lerp(Color.Lerp(Char, Crust, 0.15f + 0.7f * Mathf.Repeat(p.Id * 0.618f + i * 0.377f, 1f)), Char, Mathf.Clamp01(s.Wet / 0.5f) * 0.2f);
            return Color.Lerp(DryPale, Dry * 0.55f, Mathf.Clamp01((s.Wet - 0.1f) / 0.3f));
        }
    }
}
