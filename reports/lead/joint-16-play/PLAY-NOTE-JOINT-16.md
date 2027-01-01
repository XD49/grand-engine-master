# Play note: joint-16 (276ea3144), 1 January 2027

## Turn it on
1. The project must stand on joint-16 (276ea3144).
2. Look in the `GrandEngine` folder, the one that holds `Assets`. If a `my-switches.csv` is there, rename it.
3. Copy the new `my-switches.csv` (59 rows) into that folder.
4. Open the project in Unity. Menu **GE > Play the sleeper world**.
5. If it asks "continue the last save" or "new world", press **N**. Old saves miss his box, his carried things and the searched soldiers.
6. Click once in the picture. The camera then has the mouse.

If a row is refused, only that switch stays off. The Console then says "MY-SWITCHES refused: line N".

If Unity ever asks to "delete all window layouts", press **Quit**, not Continue. Continue removes your saved layouts.

## The keys that changed
- **E** opens the pack. The line in the window says "I or Esc: close"; E closes it.
- **Everything you pick up or make goes into the pack**, never on the bar. Press E, drag it to the bar, press its number. The same number puts it away.
- **Tab** changes between work and fight.
- **The rifle hangs on your back after F.** Press Tab, then 1. R reloads from the pack.
- **The mouse wheel** only steps through the bar. Z and X change a tool's size.
- **Alt+F5** saves. Nothing saves by itself.

## The first hour
1. You wake in the hull beside a fire. The rifle lies about 3 m away, under a grey light with its name. F takes it.
2. You have 3 matches and no axe. An axe is one stick and one stone: pick them up, press E, click "Stone axe", drag it to the bar.
3. A fire: pick up kindling with F, drag it to the bar, and press Q four times at one spot. Put the matches in hand, look at the kindling, and hold the left mouse for a second. No line tells you about the mouse; it only names C.
4. A new fire gives only thick grey smoke for about 15 seconds. Then the flame comes. Wait for it.
5. Felling a tree: axe in hand, stand close, hold the left mouse. A thin one takes 4 blows.
6. The bench is now a hammer piece, 4 sticks. Warm clothes are a coat plus cloth, no metal.
7. Machines can come into the hull through its open side and bite you there.
8. Patrols search after shots and fires. They circle with lights, attack when they are sure, then leave.

## What to judge
- **The first night asks nothing of you.** In the office's run nobody fed the hull fire and the warmth stayed at 100 till morning. Your rule was that the fire needs a bit of tending the first night. Nothing was changed.
- The walk with straighter legs in loose snow. Nobody has judged it in play yet.

## Known, do not report
- A short stop, about 0.4 s, within 90 m of a sleeping machine, and again when you leave it.
- A full pack refuses a new thing, even when the bar has room.
- After "continue": sleeping machines stand frozen again with their core, and a core lying on the snow is gone.
- A machine can walk through a felled trunk, or stand inside you when it bites.
- In the window: the figure is an empty box "him", some things are words and not pictures, and building is not in it.

## What the home check showed (1 January)
- Editor window, his menu line, his 59 rows, new world, seed 1: 20 of 20 steps pass. Every click was a real Windows click.
- Built game, the same walk: 20 of 20 pass, 0 errors. No other Unity ran.
- Frame time in the built game at 1920 x 1080: about 89 pictures a second while walking, 50 in the slowest moments.
- The walk stayed near the crash in the first night. No fight, no blizzard and no sleeping machine was measured.
- Given by the check: one stick and one stone for the axe, and health and warmth were kept up.
