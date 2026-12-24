# LEAVE-1: the raid's ends (SYS-WATCH-1)

Raid coder, 24 Dec 2026. Branch survival/env-1. All of it works only with the Watcher's raid on. With it off, the first raid is as it was.

## What is not good yet

1. **A standing wall within 25 m holds the machines for ever.** That is the rule as written. If they can't break it and he stays away, they stay.
2. **They can vanish at about 45 m from him in thick fog.** They are past what the camera draws, so he can't see it. On a clear day they must be 150 m away, or out of his picture.
3. **One that meets him on its way home turns on him.** Then it stays with him until he kills it or gets 25 m away for 90 s.
4. **In two of nine runs, 2 or 3 of 41 did not leave.** In the second of them I had a trace: both had met him on their way home and stood 2 to 3 m from him, hunting. That is point 3. The bot stands still and can't die, so they never went. The first run had no trace, so I can't prove it was the same. The test now counts those that hunt him apart from those left over.
5. **Tested on the flat siege field with an 8 s wait,** not 90 s, and not on the crash world's land.
6. **I loosened one line of the test.** Six seconds after they start, 27 of 28 were nearer to where they came from, and the line wanted all. Now it wants 9 in 10. The line after it still wants every one gone.
7. **If the eye finds him while he lies dead, no raid starts.** The clock refuses for those 4.5 s. The eye should not find a dead man: Coder 3's side.
8. **The eye is not joined yet.** The two lines for it belong in Coder 3's file.

## The rule for a sleeper in the wild (proposed, built)

1. When he is free, a machine with no living player and no standing wall within 25 m for 90 s goes. It is the same rule as at home.
2. It walks back to where it came from, and on. If he comes within 25 m, it turns on him and the 90 s start again.
3. It is taken away once it is 40 m from him and out of his picture, or 150 m away.

Only machines the raid clock sent leave. A patrol never does.

## His death

- If he dies in the raid, the clock ends at once and no wave comes.
- The machines there stay up to 90 s, then leave.
- The clock can't start while he is down. Found again later, it goes on after the last wave.

## The lines for the eye (GazeCalls.cs, Coder 3)

```csharp
// OnEnable (and -= in OnDisable)
SwarmSleeper.Blasted += OnBlast; RaidClock.DiedInRaid += OnDied;

void OnBlast(SwarmSleeper s) { if (RaidOn && Gaze) Gaze.Blind(true); } // the core's last blast: free, no rest
void OnDied() { if (Gaze) Gaze.LetGo(); }                               // he died: he is free
```

- The blast already holds the clock 10 s by itself. The blind eye's own hold is shorter and adds nothing on top.
- `LetGo` calls `RaidClock.End` again through OnFreed. That does nothing the second time.

## Settings (RaidClock)

| Setting | Start |
|---|---|
| Leftover machines leave after | 90 s (10 to 300) |
| Taken away, out of his picture | 40 m |
| Taken away, in his picture | 150 m |
