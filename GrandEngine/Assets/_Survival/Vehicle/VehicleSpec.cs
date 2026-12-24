using System;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: what a vehicle runs on. It decides where the vehicle touches the ground, which of those places pull, and what is drawn. Every feel number is a slider.
    public enum Runs { Wheels, Tracks, SkisAndTrack, Runners }

    // All the numbers of one vehicle: one preset. The panel makes a slider of every field with a Range, under its Header, so a new number needs no other code.
    // Judged by play, not by what a real machine does (the director, 12-23).
    [Serializable]
    public sealed class VehicleSpec
    {
        /// <summary>Free module slots, 0 to 4, and what is in them ("" = empty). Changed only through VehicleModules</summary>
        public int slots = 2;
        public System.Collections.Generic.List<string> modules = new System.Collections.Generic.List<string>();
        public string name = "new vehicle";
        public string note = "";
        public Runs runs = Runs.SkisAndTrack;
        [Tooltip("Which set of engine sounds: scout, hauler, crawler or truck; empty = by what it runs on")] public string sound = "";

        [Header("Drive")]
        [Tooltip("Mass, kg")] [Range(80f, 8000f)] public float massKg = 320f;
        [Tooltip("Engine force, N: how hard it pulls from a standstill")] [Range(0f, 80000f)] public float engineN = 1800f;
        [Tooltip("Top speed, m/s: the engine has nothing left here (drag stops it sooner)")] [Range(1f, 30f)] public float topMs = 10f;
        [Tooltip("Reverse: this share of the top speed")] [Range(0.05f, 1f)] public float reverse = 0.35f;
        [Tooltip("Brake, as a share of the weight (the grip can be less)")] [Range(0.05f, 1.5f)] public float brake = 0.6f;
        [Tooltip("W let go: how hard it slows by itself, as a share of the weight")] [Range(0f, 0.6f)] public float coast = 0.04f;

        [Header("Engine heat (a running engine draws machines like a fire)")]
        [Tooltip("Hot, machines notice it from this far, m (a small open fire: 14)")] [Range(0f, 120f)] public float noticeM = 40f;
        [Tooltip("The same with a heater in a slot, m")] [Range(0f, 150f)] public float noticeHeaterM = 60f;
        [Tooltip("Running, it is at full heat after this long, s")] [Range(0f, 60f)] public float warmS = 5f;
        [Tooltip("Off, it is cold again after this long, s")] [Range(0f, 180f)] public float coolS = 20f;

        [Header("Sound (nobody has judged these clips yet)")]
        [Tooltip("The engine")] [Range(0f, 1.5f)] public float engineVol = 0.6f;
        [Tooltip("Its track, at top speed")] [Range(0f, 1.5f)] public float trackVol = 0.4f;
        [Tooltip("The towed sledge, at 4 m/s")] [Range(0f, 1.5f)] public float sledgeVol = 0.8f;
        [Tooltip("He hears it from this far, m (machines go by its heat, not its noise)")] [Range(10f, 200f)] public float heardM = 60f;

        [Header("Turning")]
        [Tooltip("Turn rate when slow, deg/s")] [Range(5f, 200f)] public float turnSlow = 75f;
        [Tooltip("Turn rate at top speed, deg/s")] [Range(2f, 150f)] public float turnFast = 45f;
        [Tooltip("Turns on the spot: 0 = only while it rolls (wheels, skis), 1 = fully (tracks)")] [Range(0f, 1f)] public float turnOnSpot = 0f;
        [Tooltip("The steering takes this long to come in, s")] [Range(0f, 1.5f)] public float steerS = 0.25f;
        [Tooltip("It turns about this point: -0.5 = its back, 0 = its middle, 0.5 = its front")] [Range(-0.5f, 0.5f)] public float turnAbout = -0.15f;

        [Header("Grip (1 = it can push as hard as it weighs)")]
        [Tooltip("Pull and brake on snow")] [Range(0.02f, 2f)] public float gripSnow = 0.5f;
        [Tooltip("Pull and brake on ice")] [Range(0.01f, 2f)] public float gripIce = 0.15f;
        [Tooltip("Pull and brake on rock and bare ground")] [Range(0.02f, 2f)] public float gripRock = 0.6f;
        [Tooltip("Sideways on snow: less = it slides through the turn")] [Range(0.02f, 2f)] public float sideSnow = 0.6f;
        [Tooltip("Sideways on ice")] [Range(0.01f, 2f)] public float sideIce = 0.12f;
        [Tooltip("Sideways on rock and bare ground")] [Range(0.02f, 2f)] public float sideRock = 0.7f;

        [Header("Snow")]
        [Tooltip("Sinks into loose snow: 0 = rides on top, 1 = down to the hard ground")] [Range(0f, 1f)] public float sink = 0.35f;
        [Tooltip("Speed lifts it out of the snow: at top speed it sinks this share less")] [Range(0f, 1f)] public float lift = 0.4f;
        [Tooltip("Drag on any ground, as a share of the weight")] [Range(0f, 0.6f)] public float drag = 0.12f;
        [Tooltip("More drag for each metre of loose snow, as a share of the weight")] [Range(0f, 3f)] public float snowDrag = 0.3f;

        [Header("Springs")]
        [Tooltip("Spring: how quick it bounces, times a second (less = softer)")] [Range(0.8f, 4f)] public float springHz = 2f;
        [Tooltip("Damping: 0.2 = keeps bouncing, 1 = dead")] [Range(0.05f, 1f)] public float damping = 0.5f;
        [Tooltip("Travel before it hits the stop, m")] [Range(0.05f, 0.8f)] public float travelM = 0.2f;
        [Tooltip("Centre of weight above the ground, m: higher = tips over sooner")] [Range(0.05f, 2.5f)] public float weightUpM = 0.4f;
        [Tooltip("Keeps itself upright: 0 = pure weight, 1 = hardly ever tips")] [Range(0f, 1f)] public float upright = 0.35f;

        [Header("Size")]
        [Tooltip("Length, m")] [Range(1f, 9f)] public float lengthM = 2.8f;
        [Tooltip("Width, m")] [Range(0.5f, 4.5f)] public float widthM = 1.1f;
        [Tooltip("Height, m")] [Range(0.4f, 4f)] public float heightM = 1.1f;
        [Tooltip("Seat above the ground, m (under a roof it stays low enough for his head)")] [Range(0.1f, 3f)] public float seatM = 0.76f;
        [Tooltip("Belly above the ground, m")] [Range(0.05f, 1.2f)] public float bellyM = 0.25f;

        [Header("Tow (a stand-in sledge, its load is only a weight)")]
        [Tooltip("Hitch length, m")] [Range(0.5f, 5f)] public float hitchM = 1.2f;
        [Tooltip("The towed sledge with its load, kg")] [Range(40f, 5000f)] public float towKg = 200f;

        [Header("Camera")]
        [Tooltip("Behind it, m")] [Range(2f, 20f)] public float camBack = 5.5f;
        [Tooltip("Above the ground, m")] [Range(0.5f, 8f)] public float camUp = 2f;
        [Tooltip("The view widens by this at top speed, deg")] [Range(0f, 30f)] public float camWiden = 10f;
        [Tooltip("How fast it swings in behind: 0 = never, by the mouse only")] [Range(0f, 6f)] public float camSwing = 1.6f;

        public VehicleSpec Copy(string newName = null) { var c = JsonUtility.FromJson<VehicleSpec>(JsonUtility.ToJson(this)); if (newName != null) c.name = newName; return c; }
        public bool Same(VehicleSpec o) => o != null && JsonUtility.ToJson(this) == JsonUtility.ToJson(o);

        /// <summary>The stand-in sledge behind it: the same body on runners, with no engine</summary>
        public VehicleSpec Towed() => new VehicleSpec
        {
            name = "towed sledge", runs = Runs.Runners, massKg = towKg, engineN = 0f, topMs = topMs, brake = 0.05f, coast = 0f,
            gripSnow = 0.5f, gripIce = 0.05f, gripRock = 0.5f, sideSnow = 0.5f, sideIce = 0.12f, sideRock = 0.5f,
            sink = 0.35f, lift = 0.3f, drag = 0.06f, snowDrag = 0.3f, springHz = 2.5f, damping = 0.7f, travelM = 0.15f, weightUpM = 0.25f, upright = 0.5f,
            lengthM = 2.2f, widthM = 1f, heightM = 0.8f, bellyM = 0.2f, turnAbout = 0f
        };
    }
}
