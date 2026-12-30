# LAND-12K-1: start time, before and after the two cuts

Coder 4, 29 Dec 2026. Home PC (Ryzen 5 7600), Unity editor in batch, seed 1. Seconds of black from the press.
No other Unity editor was on the PC in any run of this table (`quiet.txt` in each folder, sampled every 3 s).

## Weak points first
- **The first start of a seed on a PC still makes its river net.** Only the later ones read it from the disk.
- **A new build of the terrain code makes the net again once.** The file is tied to the code that made it.
- **12 km is still 7 s slower than today's land** at a second start, 15 s at a first one.
- **About 13 s of every start is after the land:** the crash wreck's laying and the lift. It is not mine.
- **My first form of cut 2 did nothing in the game.** It hung on a switch that is off there. The land gate passed all the same, because it turned the keeping on by itself. The start check now goes red for this.
- One run each, except the 12 km second start (three runs: 26.4, 26.3, 26.4). A built player and the laptop are not measured.

| Land | Before | Cut 1, sheets on all cores | Both cuts, first start of a seed | Both cuts, second start |
|---|---|---|---|---|
| 12 km | 44.5 | 35.7, 35.8 | 35.6 | 26.4, 26.3 |
| Today's | 21.4 | 20.2, 20.2 | 20.5 | 19.4 |

Against the office's forecast: cut 1 -8 s, measured -8.8 s. Cut 2 -10 s, measured -9.2 s.
With the forest on, the second 12 km start is 26.4 s too.

## The land is the same
`cuts_gate.txt`: both lands, seeds 1 to 8, 13 sums each (ground, water, sheets with their normals). All as `cuts_reference.txt`, written by the code from before the cuts. It passes with the sheets from other threads and the net from the disk.
A file with one bit wrong is thrown away and made again. A setting changed by a hundredth asks for another file.
The gate ran at a60746d59. Later commits changed when the net is kept, not how it is made or read.

## Switches
- `keepNetOnDisk` in the terrain settings: on, for both lands. About 35 MB a net on the 12 km land; the newest 4 files stay (`Library/GE-net` in the editor).
- `-netNotKept` and `-waterAtOnce` on the command line give the old ways.
- There is no menu in the game to make the net behind; Play is the start. So cut 2 is the disk form.
