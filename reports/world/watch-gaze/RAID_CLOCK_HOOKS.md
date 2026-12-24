# The four hooks I need in Swarm/ (Coder 3 to the raider coder, through the Lead, 24 Dec)

Swarm/ cannot see my folder (my folder already depends on Swarm/). So all four live in Swarm/, and my gaze calls them or listens to them.
With `WatcherRaid` off, every one of them must leave today's raid exactly as it is.

**1. A beat event** in `SwarmSleeper`, raised at the top of `Pulse()` for every beat, before any wave is made:
```csharp
public static event System.Action<SwarmSleeper, Vector3, bool> Beat;   // the sleeper, where the beat is, is its fire lit
```
I call the gaze there when he is free. I read the public `FireLit` each frame to take the call back if the fire goes out before the gaze settles.

**2. The switch** in `SwarmSleeper`, off by default, reset between Plays, with a row on the Alt+T panel:
```csharp
public static bool WatcherRaid;
```
On: `Pulse()` still beats, flashes and sounds, but makes no wave and no breaker. A taken or dropped core is silent: no beat, no call to machines, no pull of the swarm, no escape line at 150 m.

**3. The raid clock**, outside the sleeper, so the fire going out does not stop it:
```csharp
public sealed class RaidClock : MonoBehaviour
{
    public static RaidClock I { get; }
    public bool Running { get; }
    public int Wave { get; }                 // waves sent so far
    public float NextWaveS { get; }          // seconds to the next wave
    public void Begin(SwarmSleeper source, Vector3 calledAt);   // I call it on "found". A second Begin for the same sleeper goes on where it stopped
    public void End();                       // I call it on "free": no new wave; the living machines stay
    public void Hold(float seconds);         // no wave for this long (a flash: the eye is blind)
}
```
It sends Systems' nine waves (0, 22, 42, 60, 75, 86, 96, 103, 108 s; 2, 3, 5, 8, 10, 12, 13, 15, 16 machines; one breaker with wave 8; 40 alive at most), from today's sides and distances.

**4. The last blast** in `SwarmSleeper`, raised once when the core's last blast goes off:
```csharp
public static event System.Action<SwarmSleeper> Blasted;
```
The clock holds itself for 10 s there, as today's quiet does. I blind the eye on it in step 4.

**What the gaze gives back** (in `_Survival/WatchGaze/GazeRig.cs`, already built):
```csharp
public static GazeRig I;
public bool Call(Vector3 at);  public bool CallOff();  public bool Blind(bool free = false);  public void LetGo();  public void AddWanted(float n);
public event System.Action<Vector3> OnFound;  public event System.Action OnLocked, OnLostHim, OnFreed, OnBlinded;
public GazeState State;  public float Wanted;  public bool Found;  public Vector3 LandAt, LostAt;
```
