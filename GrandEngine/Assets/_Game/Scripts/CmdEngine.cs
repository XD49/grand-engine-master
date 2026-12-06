using UnityEngine;

namespace GrandEngine
{
    // Rebuild co-op +3 (the engine split): the engine's commands. The player's keys (Engineer, Hud) and the local rev game (EngineView)
    // send them; the sim checks each one against the engine's state when it applies it (the next sim step). The rev game itself stays
    // local: only its result (the grade of a release) reaches the sim, as one Shift command.
    public static partial class Cmds
    {
        // ---- senders (a second press while one is still on its way is dropped: it would only be refused) ----
        public static void Ignite(int player = 0) { if (!IsPending(CmdKind.Ignite)) Send(new Cmd { kind = CmdKind.Ignite, player = player }); }
        // grade: 0 short, 1 clean, 2 perfect, 3 over-rev; rev = the needle at the release (telemetry and later the host's check)
        public static void Shift(int grade, float rev, int player = 0) => Send(new Cmd { kind = CmdKind.Shift, player = player, a = grade, f = rev });
        public static void ShipBurn(int player = 0) { if (!IsPending(CmdKind.Ship)) Send(new Cmd { kind = CmdKind.Ship, player = player }); }
        public static void Vent(int player = 0) { if (!IsPending(CmdKind.Vent)) Send(new Cmd { kind = CmdKind.Vent, player = player }); }
        public static void Socket(int player = 0) { if (!IsPending(CmdKind.Socket)) Send(new Cmd { kind = CmdKind.Socket, player = player }); }
        public static void CloseReport(int player = 0) { if (!IsPending(CmdKind.CloseReport)) Send(new Cmd { kind = CmdKind.CloseReport, player = player }); }
        public static void Crank(int player = 0) => Send(new Cmd { kind = CmdKind.Crank, player = player }); // every tap counts (no pending check)
        public static void FireArm(int armId, int player = 0) { if (!IsPending(CmdKind.FireArm)) Send(new Cmd { kind = CmdKind.FireArm, player = player, id = armId }); }

        // ---- applied by the sim ----
        static CmdResult ApplyEngine(Cmd c)
        {
            var e = EngineCore.I;
            if (e == null) return No("no engine");
            if (!EngineCore.SmelterOn) return No("the Engine does not smelt"); // M1 v2 C1-1: no ignite, crank, shift or ship
            switch (c.kind)
            {
                case CmdKind.Ignite:
                    if (!e.CanIgnite) return No(e.IgniteBlock != "" ? e.IgniteBlock : "can't ignite now");
                    e.Ignite();
                    return e.Running ? Done() : No("it didn't catch");
                case CmdKind.Shift:
                    return e.ApplyShift(c.a) ? Done() : No("not burning");
                case CmdKind.Ship:
                    if (e.State != EngineState.Burning) return No("not burning");
                    e.Ship(); return Done();
                case CmdKind.Crank:
                    return e.CrankTap() ? Done() : No("nothing to crank");
                case CmdKind.Vent:
                    if (!e.Running || e.VentsLeft <= 0) return No("no vent left");
                    e.Vent(); return Done();
                case CmdKind.Socket:
                {
                    var en = Who(c.player);
                    if (en != null && !e.InReach(en.transform.position)) return No("too far from the engine");
                    if (GameState.Catalysts <= 0 || !e.CanSocket) return No("can't socket a charge now");
                    GameState.Catalysts--; e.InsertCatalyst();
                    Telemetry.Log("charge_socket", "sockets", e.Sockets, "left", GameState.Catalysts);
                    return Done();
                }
                case CmdKind.CloseReport:
                    if (e.State != EngineState.Report) return No("no report open");
                    e.CloseReport(); return Done();
                case CmdKind.FireArm:
                {
                    if (!e.Running) return No("not burning");
                    if (!(Grid.Get(c.id) is ComboArm arm) || arm.wrecked || !arm.Ready) return No("the arm isn't loaded");
                    return e.FireArm(arm.Unload()) ? Done() : No("not burning");
                }
            }
            return No("unknown engine command");
        }
    }
}
