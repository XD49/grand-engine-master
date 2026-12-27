using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Hud;
using UnityEngine;

namespace GE.Survival.Playground
{
    // HUD-1 step 2 (ONE-1): the one HUD in the playground. It reads the pack, the climb and the food test and fills HudState.
    [DefaultExecutionOrder(29000)]
    public sealed class PlaygroundHud : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (!h || h.GetComponent<PlaygroundHud>()) return;
            if (FindAnyObjectByType<GE.Survival.Loop.LoopInventory>()) return; // ONE-PLAYGROUND-1 piece 2: the world's pack is here, so the world's HUD (WorldHud) is the one HUD; this one stays off (kept for PG_BARE=1)
            var hud = GameHud.Get();
            if (!hud) return;
            var p = h.gameObject.AddComponent<PlaygroundHud>();
            p.host = h;
            p.Hud = hud;
            OldHud.Off = true;
        }

        public GameHud Hud { get; private set; }
        PlaygroundHost host;
        PlaygroundPack pack;
        PlaygroundFreeClimb climb;
        PlaygroundFood food;
        FreeClimbLine line;
        readonly HudBody body = new HudBody();
        readonly HudGround ground = new HudGround();

        void OnDisable() => OldHud.Off = false;

        void LateUpdate()
        {
            if (!host.Ready) return;
            if (!pack) pack = GetComponent<PlaygroundPack>();
            if (!climb) climb = GetComponent<PlaygroundFreeClimb>();
            if (!food) food = GetComponent<PlaygroundFood>();
            if (!line && climb) line = climb.Line;
            // the climb panel's key help lies along the bottom of the screen
            Hud.LiftPx = host.ShowReadout ? 106f : 0f;
            var s = Hud.State;
            bool camp = food && food.Camp != null;
            if (camp) Food(s);
            else if (climb) s.Life = climb.Health / 100f;
            if (!Climb(s)) Breath(s);
            if (host.Mix && host.Mix.RifleOn && !(camp && (food.Man.OnWall || food.Dead)))
            {
                // the playground's rifle has no rounds
                s.Gun = "RIFLE";
                s.Aim = host.Mix.Aiming;
            }
            body.TooHeavy = pack && pack.On && pack.TooHeavy;
            if (Hud.look.top) body.Tell(s, Hud.look.top, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            Words(s, camp);
        }
        void Breath(HudState s)
        {
            var b = host.Body;
            if (!b || !b.Settings || !host.Camera || food && food.Dead) return;
            var r = b.Settings.stamina;
            float max = Mathf.Max(1f, r.max);
            ground.Tell(s, Hud.look, host.Camera.Cam, host.Player.transform.position + Vector3.up * Hud.look.hipsUp, b.Stamina / max, b.Top / max, b.Exhausted, r.recoverAt / max, Time.deltaTime);
        }
        void Food(HudState s)
        {
            var r = food.Rules;
            var man = food.Man;
            s.Life = man.Health / 100f;
            s.Warmth = man.Warmth;
            s.Healing = r.WarmHeal + r.FoodHeal + r.InjectorHeal > 0f && man.Health < 100f;
            s.Warming = man.FireC >= 1f;
            s.Felt = r.FeltC;
            body.HeatC = man.FireC;
            body.Blocked = food.Camp.UnderRoof(host.Player.transform.position) ? 1f : 0f;
            body.Warmth = man.Warmth;
            if (r.Fed)
            {
                s.Sign(r.Hot ? HudSigns.FedHot : HudSigns.FedCold, r.Left, r.Total);
            }
            bool gun = host.Mix.RifleOn && !man.OnWall && !food.Dead;
            if (!gun && !(climb && climb.Health < 99.5f) && r.Wait <= 0f && r.FlowShare <= 0f) return;
            s.Injectors = r.Injectors;
            s.InjectorWaitS = r.Wait > 0f ? r.Wait : HudState.None;
        }
        bool Climb(HudState s)
        {
            if (!line || !line.Climb || !line.Climb.Cam) return false;
            if (!line.Place(line.Climb.Cam.Cam, Screen.width, Screen.height, out var back, out _, out _, out _)) return false;
            s.Climb = line.Share;
            s.ClimbAt = new Vector2(back.center.x, Screen.height - back.center.y);
            return true;
        }
        void Words(HudState s, bool camp)
        {
            string hint = camp ? food.Hint(host.Player.transform.position) : "";
            float hold = HudState.None;
            if (camp && food.Rules.Eating) hold = food.Rules.EatShare;
            if (camp && food.Rules.Injecting) hold = food.Rules.InjectShare;
            if (hint == "" && pack && pack.On) hint = pack.Hint;
            // the first of its things only: the plate holds one
            int two = hint.IndexOf("      ", System.StringComparison.Ordinal);
            if (two > 0) hint = hint.Substring(0, two) + (hint.Contains("hold F") ? "  (hold: all)" : "");
            s.Prompt(hint, hold);
            string note = pack && pack.On ? pack.Note : "";
            if (note == "" && camp) note = food.Note;
            if (note != "")
            {
                s.Message = note;
                return;
            }
            if (!pack || !pack.TooHeavy) return;
            s.Message = pack.HeavyLine;
            s.MessageLoud = true;
        }
    }
}
