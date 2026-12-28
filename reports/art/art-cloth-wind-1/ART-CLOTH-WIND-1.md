# ART-CLOTH-WIND-1: the torn cloth for the wind test

**It uses the older torn cloth, version 1 (`ArtSource/Props/TornCloth/v01`), not the finer version 2.**

- The Lead ruled on 12-24 that version 1 stays for now.
- The wind test is a test of the method, not of the final cloth.
- The director has not seen the test yet, and version 2 gains little close up.
- If the director likes cloth in wind, this mesh is made again from version 2 then, as one job.
- The mesh and its picture must change together, because the tears are in different places in version 2.

## Cons

- The torn edges are rougher than in version 2.
- Version 2 was already on main when I made this mesh, and I did not say that I had used version 1. The Checker found it.
- I did not try it in Unity. Coder 4 did that in the test bench.

## What it is

- File: `ArtSource/Props/TornCloth/wind_v01/fbx/Cloth_Wind_S.fbx`, commit `2522cd962`.
- It is the mast's short torn cloth, with 16 rows where the approved one has 6, so that it can bend.
- It has 476 triangles and hangs 6.39 m deep.
- Red vertex colour is 0 at the tie and 1 at the lowest tip. The wind moves the cloth more where red is higher.
- Green vertex colour gives each torn strip its own number, so the strips need not move together.

The Checker's read is in `reports/qa/cloth-wind-1/CHECK.md`.
