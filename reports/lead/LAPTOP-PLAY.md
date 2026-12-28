1. Get the latest: stop Play, close Unity, be online, then paste this in PowerShell: `cd "D:\Game Dev\GE-play"; git fetch origin survival/sleeper-1; git checkout -f --detach origin/survival/sleeper-1`
2. It worked when you see "HEAD is now at". A note about "4 files that should have been pointers" is harmless. Play logs stay; any setting you changed in the project goes back to ours. If you see "fatal", just play the version you have.
3. Open it: Unity Hub, project `D:\Game Dev\GE-play\GrandEngine` (if it is not listed: Add, Add project from disk). The first opening after a fetch takes longer.
4. Start the world: in Unity's top menu pick GE, then Play the sleeper world (not the round Play button). The first black screen takes about 50 seconds.
5. In the game Alt+R restarts (about 42 seconds of black). To stop: Esc, then the Play button at the top of Unity.
