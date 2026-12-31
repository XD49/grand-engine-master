using System;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.ShovelSheetRows))]
[assembly: TablesFrom(typeof(GE.Survival.Loop.ShovelTables))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-A 2: the shovel. A thing of the work bar: in his hand, a press scoops snow, a hold loads the blade, a release throws it
    // where he looks (Dig2, which has all of that already). Thrown on a fire it puts it out by the fire's own snow rule.
    // Which things dig is Tables/dig_tools.csv, never a name here. Behind gear.shovel, OFF: this object does not exist and the bench has no row.
    // Nothing on it wears or breaks.
    public sealed class ShovelCosts
    {
        public static readonly ShovelCosts Live = new ShovelCosts();
        // the bench's costs, stand-ins for the director to tune
        public float costStick = 2f, costPlate = 1f, plateMetal = 3f;
    }

    static class ShovelSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.shovel", () => ShovelTool.SwitchOn, v => ShovelTool.SwitchOn = v); // off: no shovel is made
            SheetRows.Where<ShovelCosts>(() => new[] { ShovelCosts.Live });
            SheetRows.H<ShovelCosts>("shovel.cost_stick", s => s.costStick, (s, v) => s.costStick = v);
            SheetRows.H<ShovelCosts>("shovel.cost_plate", s => s.costPlate, (s, v) => s.costPlate = v);
            SheetRows.H<ShovelCosts>("plate.cost_metal", s => s.plateMetal, (s, v) => s.plateMetal = v);
        }
    }

    static class ShovelTables
    {
        static void Tables() => TableReader.Define(new TableSpec("dig_tools").OptionalWord("tool", "shovel", "pick").OptionalText("note", 200));
    }

    [DefaultExecutionOrder(9600)] // after LoopCraft (9500), which puts every tool but the axe on his back
    public sealed class ShovelTool : MonoBehaviour
    {
        /// <summary>gear.shovel</summary>
        public static bool SwitchOn;
        public const string ThingId = "shovel", PlateId = "plate";
        /// <summary>A digging tool of the table is in his hands now</summary>
        public static bool InHand { get; private set; }
        /// <summary>Checks only: the left button held (a batch run has no locked mouse)</summary>
        public static bool GateHold;

        LoopInventory inv;
        NightScene night;
        WoodFireRig wood;
        OneRig one;
        bool idleWas;
        string kitHas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Fresh() => InHand = GateHold = false;

        public static void Begin(GameObject on)
        {
            if (SwitchOn && !on.GetComponent<ShovelTool>()) on.AddComponent<ShovelTool>();
        }

        void Start()
        {
            inv = GetComponent<LoopInventory>();
            night = GetComponent<NightScene>();
            wood = GetComponent<WoodFireRig>();
            PlateRow(inv, () => SwitchOn);
            BenchMakes.Add(new BenchMakes.Row
            {
                Id = ThingId,
                Name = "Shovel",
                Gives = "digs snow, and throws it where you look",
                Said = "made a shovel",
                Shown = () => SwitchOn && inv && inv.Inv != null,
                Done = () => inv.Inv.CountOf(ThingId) > 0,
                Blocked = () => inv.Inv.HasRoom(ThingId) ? "" : "no room in the pack",
                Parts = () => new[]
                {
                    new BenchMakes.Part("stick", "sticks", ShovelCosts.Live.costStick),
                    new BenchMakes.Part(PlateId, "metal plate", ShovelCosts.Live.costPlate),
                },
                Made = () => inv.Inv.Add(ThingId, ThingId),
            });
        }

        // a metal plate, beaten out of wreck metal. The heater asks for the same row
        public static void PlateRow(LoopInventory inv, Func<bool> shown)
        {
            BenchMakes.Add(new BenchMakes.Row
            {
                Id = PlateId,
                Name = "Metal plate",
                Gives = "a part for other things",
                Said = "made a metal plate",
                Shown = () => shown() && inv && inv.Inv != null,
                Blocked = () => inv.Inv.HasRoom(PlateId) ? "" : "no room in the pack",
                Parts = () => new[] { new BenchMakes.Part("metal", "wreck metal", ShovelCosts.Live.plateMetal) },
                Made = () => inv.Inv.Add(PlateId, PlateId),
            });
        }

        void OnDestroy() => InHand = false;

        // the table's word for the thing in the chosen place of the bar: null when it is not a digging tool
        string Chosen()
        {
            int at = inv.Inv.Selected;
            if (at < 0 || at >= inv.Inv.Size || inv.Inv.Slots[at].Empty) return null;
            var row = TableReader.Get("dig_tools")[inv.Inv.Slots[at].Id];
            return row != null && row.Has("tool") ? row.Text("tool") : null;
        }

        void Update()
        {
            if (!inv || inv.Inv == null || !night || !night.settings) return;
            if (!one) one = FindAnyObjectByType<OneRig>();
            var dig = one ? one.Dig : null;
            if (!dig) return;
            string word = Chosen();
            bool busy = wood && (wood.Hands.Count > 0 || wood.Dragged != null);
            bool now = word != null && !busy;
            Kit(word);
            if (now)
            {
                var tool = word == "pick" ? Dig2Tool.Pick : Dig2Tool.Shovel;
                if (dig.Tool != tool) dig.SelectTool(tool);
                if (!InHand) idleWas = dig.StowIdle;
                dig.StowIdle = false;
                dig.Stowed = false;
                var mouse = Mouse.current;
                bool press = mouse != null && mouse.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked && !inv.PackShown;
                dig.Hold = (press || GateHold) && !MoveAct.Busy;
            }
            else if (InHand) dig.StowIdle = idleWas;
            InHand = now;
        }

        // the night scene lets a tool be chosen only while it is in its kit; the kit is this run's own copy (LoopCraft does the same for the axe)
        void Kit(string word)
        {
            var kit = night.settings.startKit;
            if (kitHas != null && kitHas != word && inv.Inv.CountOf(ThingId) == 0)
            {
                kit.Remove(kitHas);
                kitHas = null;
            }
            if (word == null || kit.Contains(word)) return;
            kit.Add(word);
            kitHas = word;
        }
    }
}
