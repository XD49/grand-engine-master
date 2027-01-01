using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CO-OP-BASE-1, step 1: one player, on his own body's object beside the Walker. Never on the world's object.
    public sealed class PlayerHandle : MonoBehaviour
    {
        /// <summary>His seat in this save, fixed while his body stands</summary>
        public int Id { get; private set; }
        public Walker Body { get; private set; }
        /// <summary>His camera and keys; null for a player of another PC</summary>
        public PlayerView View { get; private set; }
        /// <summary>What he asks for this frame. Empty until step 5</summary>
        public PlayerIntent Intent;
        /// <summary>Where a player of another PC aims, as last sent</summary>
        public Ray AimSent;

        public bool IsLocal => Id == Players.LocalId;
        public PlayerParts Parts => Players.PartsOf(Id);
        public Ray Aim => View != null && View.Cam ? View.Cam.AimRay : AimSent;

        internal void Bind(int id, Walker body, PlayerView view)
        {
            Id = id;
            Body = body;
            View = view;
        }

        void OnDestroy() => Players.Gone(this);
    }

    // What one player has, kept under his number: his state lives as long as a static does, not as long as his body.
    public sealed class PlayerParts
    {
        readonly Dictionary<Type, object> data = new Dictionary<Type, object>();
        readonly Dictionary<Type, object> given = new Dictionary<Type, object>();

        public int Id { get; }
        internal PlayerParts(int id) { Id = id; }

        /// <summary>Plain data of his, made at the first ask; never null</summary>
        public T Of<T>() where T : class, new()
        {
            if (data.TryGetValue(typeof(T), out var have))
                return (T)have;
            var made = new T();
            data.Add(typeof(T), made);
            return made;
        }

        /// <summary>A component of his that is made elsewhere. The same type again takes the old one's place</summary>
        public void Give<T>(T part) where T : class => given[typeof(T)] = part;

        /// <summary>The component given before; null: none was, or it is destroyed</summary>
        public T Get<T>() where T : class
        {
            if (!given.TryGetValue(typeof(T), out var have))
                return null;
            if (have is UnityEngine.Object o && !o)
                return null;
            return (T)have;
        }
    }

    // Only the player of this PC has one. The audio listener sits on the camera; the HUD reads Players.Local.
    public sealed class PlayerView
    {
        public FollowCamera Cam;
        public WalkerInput Keys;
    }

    public struct PlayerIntent
    {
        public Vector2 Move;
        public Vector2 Look;
        public bool Sprint;
        public Verb Down;
        public Verb Held;
        public Verb Up;
    }

    [Flags]
    public enum Verb
    {
        None = 0,
        Primary = 1,
        Aim = 2,
        Use = 4,
        Jump = 8,
        Low = 16,
        Reload = 32,
        Drop = 64,
        Pack = 128,
        Mode = 256
    }
}
