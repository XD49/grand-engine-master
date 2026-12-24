using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Hud
{
    public enum HudSide { Low, Middle, High }
    // what a part and the one it lies in have to do with each other's being seen
    public enum HudWith { Alone, ShowsIt, HidesWithIt }
    // what the light round him does to a part: nothing, the full of it (metal), a little (glass and what is in it)
    public enum HudInk { Own, Metal, Glass }

    // HUD-1: how every part of the one HUD looks and where it is. The importer (GE/HUD/Positions from the UI Designer's file) fills in the places,
    // and leaves pictures, colours and letters alone. A change here shows at once, in Play too, and stays after Play.
    [CreateAssetMenu(menuName = "GE/Survival/HUD look")]
    public sealed class HudLook : ScriptableObject
    {
        [Serializable]
        public sealed class Part
        {
            public string name;
            [Tooltip("The layer's name in the UI Designer's file; empty: the place is ours")] public string layer;
            [Tooltip("For what fills a part, the layer named is the whole of it: this far in from its left, top, right and bottom, px")] public Vector4 inside;
            [Tooltip("No picture: a plain plate in the colour")] public Texture2D picture;
            [Tooltip("The part this one lies in: it moves with that one and stays with its screen edge. Empty: the screen. After a change here, read the positions again")] public string parent;
            [Tooltip("Alone: seen by its own value. ShowsIt: when this one is seen, so is the one it lies in. HidesWithIt: seen only while that one is")] public HudWith with;
            [Tooltip("Px from the top left of the part it lies in, or of a 1920 x 1080 screen")] public Rect at;
            [Tooltip("The screen edge it stays with: Low = left, High = right")] public HudSide across = HudSide.Middle;
            [Tooltip("The screen edge it stays with: Low = bottom, High = top")] public HudSide up = HudSide.Low;
            public Color color = Color.white;
            [Tooltip("The colour when it warns: stamina under the low mark, the last rounds")] public Color warn = Color.white;
            [Tooltip("Letters, px at 1080; 0: no letters")] public int fontPx;
            public TextAnchor align = TextAnchor.MiddleCenter;
            public bool shown = true;
            [Header("The Artist's rendered piece")]
            [Tooltip("Its picture when it warns; none: the same one in the warning colour")] public Texture2D warnPicture;
            [Tooltip("The picture goes this far past the part's place on every side, px: its shadow and glow")] public float bleed;
            [Tooltip("How the picture follows the value, or the width")] public HudCut cut;
            [Tooltip("The round end of a liquid, px")] public float cap;
            [Tooltip("Stretch: the ends that keep their shape, left and right, px")] public Vector2 ends;
            [Tooltip("What the light round him does to it")] public HudInk ink;
        }
        [Serializable]
        public sealed class Thing
        {
            [Tooltip("The thing's id in the inventory")] public string id;
            public Texture2D picture;
        }
        public Font font;
        [Tooltip("The colour of the line round the letters")] public Color outline = new Color(0.02f, 0.02f, 0.03f, 0.85f);
        [Tooltip("Under this much of the stamina the line warns")] [Range(0f, 1f)] public float climbLow = 0.3f;
        [Tooltip("Under this much life or warmth the liquid warns")] [Range(0f, 1f)] public float lifeLow = 0.25f;
        [Tooltip("The rounds are red at this many or less")] public int roundsFew = 10;
        [Tooltip("And only under this much of the magazine: a pistol's eight are not few")] [Range(0f, 1f)] public float roundsLow = 0.5f;
        [Tooltip("The item bar: one place and from one place to the next, px at 1080")] public float barCell = 69f, barPitch = 75f, barTop = 1011f;
        [Tooltip("The open pack: one place and from one to the next, the top of its plate without the row of handmade things, from there to its first row, the plate's rim at the sides and below, px at 1080")]
        public float packCell = 69f, packPitch = 75f, packTop = 732f, packHead = 48f, packPad = 6f, packFoot = 4f;
        [Tooltip("With the pack open the message's middle is this far over the pack's plate, px at 1080")] public float messageOverPack = 40.5f;
        [Tooltip("The top of the screen: ring, signs, wanted line")] public HudTopLook top;
        [Tooltip("The stamina glass shows on the ground too, whenever the stamina is not full")] public bool groundGlass = true;
        [Tooltip("On the ground the glass' middle is this far beside and over his hips, metres")] public float groundSide = 0.63f, groundUp = 0.26f;
        [Tooltip("His hips over his feet, metres")] public float hipsUp = 0.95f;
        public List<Part> parts = new List<Part>();

        [Header("Pictures of the things he carries")]
        [Tooltip("A thing without a picture is written by its name")] public List<Thing> things = new List<Thing>();
        [Tooltip("The gun in his hand, by its name; without a picture its name is written")] public List<Thing> guns = new List<Thing>();
        [Tooltip("The open pack's panel, and the frame of the place in his hand")] public Texture2D packPicture, slotPicture;
        [Tooltip("They go this far past their places, px")] public float packBleed = 24f, slotBleed = 10f;

        [Header("The light on the metal: day is white")]
        public Color metalNight = new Color(0.72f, 0.75f, 0.80f);
        public Color metalFire = new Color(0.90f, 0.85f, 0.81f), glassNight = new Color(0.92f, 0.92f, 0.92f), glassFire = new Color(1f, 0.95f, 0.92f);
        [Tooltip("It changes over this time, s")] public float lightS = 1.5f;

        [Header("The prompt")]
        [Tooltip("The prompt stands this far right of the thing it is about, and its middle this far over it, px at 1080")] public Vector2 promptBeside = new Vector2(46f, 8f);
        [Tooltip("The words of a fire stand this far right of its stones, and their middle this far over the ground there, px at 1080 (UI-COAL-1: 24 and 28)")] public Vector2 fireWordsBeside = new Vector2(24f, 28f);

        /// <summary>Goes up with every change: GameHud lays itself out again</summary>
        public int Version { get; private set; }
        public void Touch() => Version++;
        void OnValidate() => Touch();
        static Texture2D Find(List<Thing> list, string id)
        {
            foreach (var t in list)
                if (string.Equals(t.id, id, StringComparison.OrdinalIgnoreCase)) return t.picture;
            return null;
        }
        public Texture2D ThingPicture(string id) => Find(things, id);
        public Texture2D GunPicture(string gun) => Find(guns, gun);
        public Part Of(string name) => parts.Find(p => p.name == name);
        public Part Parent(Part p) => string.IsNullOrEmpty(p.parent) || p.parent == p.name ? null : Of(p.parent);
        /// <summary>Where the look has a part, px from the top left of a 1920 x 1080 screen</summary>
        public Rect Full(Part p)
        {
            var r = p.at;
            int deep = 0;
            for (var q = Parent(p); q != null && deep < 8; q = Parent(q), deep++) r.position += q.at.position;
            return r;
        }
    }
}
