using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M0-3 (recode audit, Coder 2's part): the gun and the Power Stroke change the sim only through commands.
    //   Shoot:  the trigger (Fight, the bot) sends where it aims; the host takes the round, spreads, raycasts and deals the damage.
    //   Strike: the rev and its grade stay local (like Shift); the host takes the stored stroke and drops the bolt.
    // The view reacts to the applied command (Cmds.OnResult): tracer, sounds, hit marker, sparks, hit stop; the stroke's shift tone.
    // A Cmd carries no vectors yet, so a shot's or a strike's points wait here under the command's id until the host applies it
    // (networking will put them in the command itself).
    public static partial class Cmds
    {
        struct FightIn { public Vector3 a, b, c; }
        static readonly Dictionary<int, FightIn> fightIn = new Dictionary<int, FightIn>();
        static int fightNo;
        public static int FightPending => fightIn.Count;
        public static void ClearFight() { fightIn.Clear(); }

        // from = where the ray starts, dir = the aim, muzzle = where the tracer starts; bot = count its hit in Fight.BotHits
        public static void Shoot(Vector3 from, Vector3 dir, Vector3 muzzle, int player = 0, bool bot = false)
        {
            int id = ++fightNo; fightIn[id] = new FightIn { a = from, b = dir, c = muzzle };
            Send(new Cmd { kind = CmdKind.Shoot, player = player, id = id, b = bot ? 1 : 0 });
        }

        // at = the aimed ground point, grade = the shift result (0 short, 1 clean, 2 perfect, 3 over-rev)
        public static void Strike(Vector3 at, int grade, int player = 0)
        {
            int id = ++fightNo; fightIn[id] = new FightIn { a = at };
            Send(new Cmd { kind = CmdKind.Strike, player = player, id = id, a = grade });
        }

        static CmdResult ApplyShoot(Cmd c)
        {
            if (!fightIn.TryGetValue(c.id, out var s)) return No("no shot");
            fightIn.Remove(c.id);
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            if (!(s.b.sqrMagnitude > 0.5f) || float.IsNaN(s.a.x)) return No("bad aim");
            if (!Fight.TakeRound()) return No("no round");
            bool hit = Fight.HostShoot(s.a, s.b.normalized, s.c);
            if (hit && c.b == 1) Fight.BotHits++;
            return Done();
        }

        static CmdResult ApplyStrike(Cmd c)
        {
            if (!fightIn.TryGetValue(c.id, out var s)) return No("no strike");
            fightIn.Remove(c.id);
            if (c.a < 0 || c.a > 3) return No("bad grade");
            return StrikeCall.Land(s.a, c.a) ? Done() : No("no stroke ready");
        }

        // the view side: this screen's reaction to an applied shot or strike
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void HookFightView() { OnResult -= FightView; OnResult += FightView; fightIn.Clear(); }
        static void FightView(Cmd c, CmdResult r)
        {
            if (!r.Ok || !Application.isPlaying) return;
            if (c.kind == CmdKind.Shoot) Fight.ShowShot(Fight.LastShot);
            else if (c.kind == CmdKind.Strike) Sfx.Shift(c.a, 0);
        }
    }
}
