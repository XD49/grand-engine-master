# Weapon-mod simulator: tables

Made by tables.py from the saved runs. Power = kills per busy second on the swarm scenarios, damage per second on the big enemy (S4). 'x bare' = power / the bare frame's power on the same scenario.

Builds: as-played fixed 1008, as-played sequence 14077 (766 on full seeds), DRAFT 1 fixed 1008, DRAFT 1 extended 32352 (2252 on full seeds).

## 1. As played (fixed order)

### Bare frames

| frame | skill | S1 power | S2 power | S3 power | S4 power | S5 power | S1 bites | S2 bites | S3 bites | S4 bites | S5 bites | S4 kill s | S1 shots |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | s60 | 0.86 | 1.35 | 1.06 | 32.34 | 0.83 | 32.2 | 37.2 | 12.2 | 0.0 | 65.1 | 31 | 28 |
| pistol | s90 | 1.17 | 1.50 | 1.31 | 34.11 | 1.10 | 29.4 | 28.2 | 10.2 | 0.0 | 46.9 | 30 | 28 |
| launcher | s60 | 1.05 | 3.61 | 3.08 | 7.58 | 0.64 | 30.6 | 0.1 | 0.6 | 0.0 | 77.9 | 135 | 3 |
| launcher | s90 | 1.46 | 5.78 | 3.31 | 7.85 | 0.66 | 26.9 | 0.0 | 0.3 | 0.0 | 76.8 | 130 | 4 |
| axe | s60 | 0.11 | 0.16 | 0.13 | 13.61 | 0.27 | 39.0 | 109.9 | 19.0 | 0.0 | 102.8 | 92 | 1 |
| axe | s90 | 0.12 | 0.17 | 0.13 | 13.61 | 0.31 | 38.9 | 109.4 | 19.0 | 0.0 | 100.1 | 92 | 1 |

### Top five per frame and scenario, 60% skill

| frame | scenario | rank | build | power | x bare | +- | kills/shot | shots | reloads | bites | down | effects max |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 1 | bounce4+burst+area | 2.06 | 2.40 | 0.24 | 0.68 | 27 | 1.4 | 21.4 | 1.00 | 11 |
| pistol | S1 | 2 | bounce3+burst+area2 | 2.01 | 2.35 | 0.26 | 0.67 | 27 | 1.2 | 21.9 | 1.00 | 9 |
| pistol | S1 | 3 | bounce5+burst | 1.93 | 2.25 | 0.26 | 0.63 | 28 | 1.5 | 22.6 | 1.00 | 13 |
| pistol | S1 | 4 | bounce4+burst | 1.91 | 2.23 | 0.27 | 0.62 | 28 | 1.7 | 22.8 | 1.00 | 11 |
| pistol | S1 | 5 | pierce+bounce4+burst | 1.91 | 2.23 | 0.29 | 0.62 | 28 | 1.7 | 22.8 | 1.00 | 21 |
| pistol | S2 | 1 | spread+pierce+bounce2+burst+area | 11.30 | 8.35 | 0.94 | 3.64 | 33 | 9.0 | 0.0 | 0.00 | 39 |
| pistol | S2 | 2 | pierce+bounce2+burst3 | 10.77 | 7.96 | 0.68 | 3.43 | 35 | 9.0 | 0.0 | 0.00 | 13 |
| pistol | S2 | 3 | spread+pierce+bounce+burst3 | 10.40 | 7.68 | 0.70 | 3.28 | 37 | 9.0 | 0.0 | 0.00 | 27 |
| pistol | S2 | 4 | spread+pierce+bounce2+burst2 | 10.38 | 7.67 | 1.29 | 3.22 | 37 | 9.0 | 0.0 | 0.00 | 39 |
| pistol | S2 | 5 | spread+pierce2+bounce+burst+area | 10.00 | 7.39 | 1.28 | 3.08 | 39 | 9.0 | 0.0 | 0.00 | 31 |
| pistol | S3 | 1 | spread+bounce3+burst+area | 4.03 | 3.82 | 0.73 | 1.29 | 16 | 1.0 | 0.0 | 0.00 | 27 |
| pistol | S3 | 2 | bounce5+burst | 4.03 | 3.82 | 0.73 | 1.28 | 16 | 1.0 | 0.0 | 0.00 | 13 |
| pistol | S3 | 3 | spread+bounce4+burst | 3.95 | 3.74 | 0.71 | 1.29 | 16 | 0.9 | 0.0 | 0.00 | 33 |
| pistol | S3 | 4 | spread+bounce3+burst | 3.89 | 3.69 | 0.65 | 1.26 | 16 | 1.0 | 0.0 | 0.00 | 27 |
| pistol | S3 | 5 | spread+pierce+bounce3+burst | 3.89 | 3.69 | 0.65 | 1.26 | 16 | 1.0 | 0.0 | 0.00 | 27 |
| pistol | S4 | 1 | spread | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 2 | spread+pierce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 3 | spread+bounce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 4 | spread+pierce2 | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 5 | spread+pierce+bounce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S5 | 1 | spread+pierce+bounce2+burst+area | 1.86 | 2.24 | 0.02 | 0.74 | 164 | 11.0 | 0.7 | 0.00 | 27 |
| pistol | S5 | 2 | spread+bounce3+burst+area | 1.85 | 2.22 | 0.02 | 0.72 | 166 | 11.2 | 0.8 | 0.00 | 27 |
| pistol | S5 | 3 | spread+pierce+bounce3+burst | 1.84 | 2.22 | 0.02 | 0.72 | 166 | 11.3 | 0.8 | 0.00 | 35 |
| pistol | S5 | 4 | spread+bounce2+burst+area | 1.83 | 2.20 | 0.02 | 0.72 | 168 | 11.6 | 0.8 | 0.00 | 21 |
| pistol | S5 | 5 | spread+pierce2+bounce3 | 1.83 | 2.20 | 0.03 | 0.72 | 167 | 11.3 | 1.0 | 0.00 | 21 |
| launcher | S1 | 1 | spread+bounce2+area3 | 4.07 | 3.89 | 0.78 | 11.61 | 3 | 3.0 | 5.2 | 0.08 | 19 |
| launcher | S1 | 2 | spread+bounce4+area | 3.82 | 3.65 | 0.67 | 11.14 | 3 | 3.0 | 6.6 | 0.17 | 39 |
| launcher | S1 | 3 | spread+bounce3+area2 | 3.75 | 3.58 | 0.84 | 10.78 | 3 | 3.0 | 7.7 | 0.17 | 27 |
| launcher | S1 | 4 | spread+bounce+area3 | 3.75 | 3.58 | 0.97 | 10.67 | 3 | 3.0 | 8.0 | 0.42 | 12 |
| launcher | S1 | 5 | spread+bounce+burst+area3 | 3.62 | 3.46 | 1.06 | 10.36 | 3 | 3.0 | 8.9 | 0.42 | 30 |
| launcher | S2 | 1 | spread+bounce2+area | 7.03 | 1.95 | 0.52 | 11.16 | 11 | 10.8 | 0.0 | 0.00 | 18 |
| launcher | S2 | 2 | spread+bounce3+area | 7.03 | 1.95 | 0.52 | 11.16 | 11 | 10.8 | 0.0 | 0.00 | 18 |
| launcher | S2 | 3 | spread+bounce4+area | 7.03 | 1.95 | 0.52 | 11.16 | 11 | 10.8 | 0.0 | 0.00 | 18 |
| launcher | S2 | 4 | spread+pierce+bounce2+area | 7.00 | 1.94 | 0.51 | 11.16 | 11 | 10.8 | 0.0 | 0.00 | 18 |
| launcher | S2 | 5 | spread+pierce+bounce3+area | 7.00 | 1.94 | 0.51 | 11.16 | 11 | 10.8 | 0.0 | 0.00 | 18 |
| launcher | S3 | 1 | spread2+bounce2+area2 | 6.05 | 1.96 | 1.46 | 11.43 | 2 | 1.8 | 0.0 | 0.00 | 30 |
| launcher | S3 | 2 | spread+bounce+burst+area3 | 5.79 | 1.88 | 1.82 | 10.00 | 2 | 2.0 | 0.0 | 0.00 | 30 |
| launcher | S3 | 3 | spread+burst+area4 | 5.60 | 1.82 | 0.19 | 10.00 | 2 | 2.0 | 0.0 | 0.00 | 15 |
| launcher | S3 | 4 | spread2+bounce3+burst | 5.48 | 1.78 | 1.38 | 10.91 | 2 | 1.8 | 0.0 | 0.00 | 100 |
| launcher | S3 | 5 | spread+bounce3+burst+area | 5.37 | 1.74 | 1.64 | 10.43 | 2 | 1.9 | 0.0 | 0.00 | 60 |
| launcher | S4 | 1 | spread+bounce+burst3 | 44.62 | 5.88 | 1.50 | 0.10 | 10 | 10.1 | 0.0 | 0.92 | 66 |
| launcher | S4 | 2 | spread+bounce2+burst3 | 44.62 | 5.88 | 1.50 | 0.10 | 10 | 10.1 | 0.0 | 0.92 | 66 |
| launcher | S4 | 3 | spread+bounce+burst4 | 44.44 | 5.86 | 2.96 | 0.10 | 10 | 10.2 | 0.0 | 0.92 | 84 |
| launcher | S4 | 4 | spread+pierce+bounce+burst3 | 42.59 | 5.62 | 2.74 | 0.10 | 10 | 10.5 | 0.0 | 0.92 | 67 |
| launcher | S4 | 5 | spread+bounce+burst2 | 41.26 | 5.44 | 2.00 | 0.09 | 11 | 10.8 | 0.0 | 1.00 | 48 |
| launcher | S5 | 1 | spread+bounce4+burst | 1.43 | 2.22 | 0.09 | 4.54 | 21 | 21.0 | 25.7 | 1.00 | 84 |
| launcher | S5 | 2 | spread+bounce3+burst | 1.42 | 2.22 | 0.10 | 4.54 | 21 | 21.0 | 25.7 | 1.00 | 61 |
| launcher | S5 | 3 | spread+bounce3+burst2 | 1.41 | 2.20 | 0.09 | 4.52 | 21 | 21.0 | 26.1 | 1.00 | 99 |
| launcher | S5 | 4 | spread+bounce5 | 1.41 | 2.20 | 0.07 | 4.51 | 21 | 21.0 | 26.2 | 1.00 | 39 |
| launcher | S5 | 5 | spread+bounce4 | 1.41 | 2.19 | 0.07 | 4.50 | 21 | 21.0 | 26.5 | 1.00 | 30 |
| axe | S1 | 1 | pierce2+burst+area3 | 2.05 | 18.59 | 1.20 | 9.65 | 2 | 0.0 | 21.5 | 0.83 | 54 |
| axe | S1 | 2 | pierce+burst+area3 | 2.05 | 18.59 | 1.20 | 9.65 | 2 | 0.0 | 21.5 | 0.83 | 54 |
| axe | S1 | 3 | pierce+bounce+burst+area3 | 2.04 | 18.50 | 1.29 | 9.61 | 2 | 0.0 | 21.6 | 0.67 | 62 |
| axe | S1 | 4 | burst+area3 | 2.04 | 18.48 | 1.20 | 9.61 | 2 | 0.0 | 21.6 | 0.83 | 54 |
| axe | S1 | 5 | bounce+burst+area3 | 1.99 | 18.05 | 1.22 | 9.39 | 2 | 0.0 | 22.0 | 0.67 | 60 |
| axe | S2 | 1 | pierce2+burst+area3 | 1.81 | 11.01 | 0.07 | 5.47 | 20 | 0.0 | 10.7 | 0.00 | 24 |
| axe | S2 | 2 | pierce4+burst+area | 1.74 | 10.53 | 0.25 | 8.41 | 12 | 0.0 | 15.6 | 0.25 | 24 |
| axe | S2 | 3 | pierce+burst+area3 | 1.70 | 10.32 | 0.13 | 5.15 | 20 | 0.0 | 16.9 | 0.00 | 24 |
| axe | S2 | 4 | pierce3+burst+area | 1.69 | 10.27 | 0.26 | 8.21 | 12 | 0.0 | 18.1 | 0.25 | 24 |
| axe | S2 | 5 | pierce3+burst+area2 | 1.69 | 10.26 | 0.06 | 6.02 | 17 | 0.0 | 19.6 | 0.08 | 24 |
| axe | S3 | 1 | pierce+burst+area4 | 3.34 | 24.84 | 0.44 | 7.74 | 3 | 0.0 | 0.0 | 0.00 | 40 |
| axe | S3 | 2 | burst+area4 | 3.19 | 23.68 | 0.37 | 7.27 | 3 | 0.0 | 0.0 | 0.00 | 40 |
| axe | S3 | 3 | burst+area3 | 3.17 | 23.56 | 0.09 | 9.96 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S3 | 4 | bounce+burst+area3 | 3.17 | 23.56 | 0.09 | 9.96 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S3 | 5 | burst2+area3 | 3.17 | 23.56 | 0.09 | 9.96 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S4 | 1 | bounce | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 2 | pierce2 | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 3 | pierce+bounce | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 4 | bounce2 | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 5 | pierce3 | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S5 | 1 | bounce5+burst | 0.49 | 1.83 | 0.06 | 1.02 | 33 | 0.0 | 87.8 | 1.00 | 12 |
| axe | S5 | 2 | pierce+bounce4+burst | 0.49 | 1.82 | 0.05 | 1.01 | 33 | 0.0 | 88.0 | 1.00 | 12 |
| axe | S5 | 3 | pierce4+burst | 0.47 | 1.73 | 0.06 | 0.95 | 33 | 0.0 | 89.8 | 1.00 | 10 |
| axe | S5 | 4 | pierce5+burst | 0.47 | 1.73 | 0.06 | 0.95 | 33 | 0.0 | 89.8 | 1.00 | 10 |
| axe | S5 | 5 | bounce4+burst | 0.46 | 1.72 | 0.05 | 0.95 | 33 | 0.0 | 89.8 | 1.00 | 10 |

### Runaways (over x4 bare on some scenario), 60% skill

| frame | builds over x4 bare | of | worst five (x bare, scenario) |
|---|---|---|---|
| pistol | 133 | 336 | spread+pierce+bounce2+burst+area x8.4 S2; pierce+bounce2+burst3 x8.0 S2; spread+pierce+bounce+burst3 x7.7 S2; spread+pierce+bounce2+burst2 x7.7 S2; spread+pierce2+bounce+burst+area x7.4 S2 |
| launcher | 47 | 462 | spread+bounce+burst3 x5.9 S4; spread+bounce2+burst3 x5.9 S4; spread+bounce+burst4 x5.9 S4; spread+pierce+bounce+burst3 x5.6 S4; spread+bounce+burst2 x5.4 S4 |
| axe | 85 | 210 | pierce+burst+area4 x24.8 S3; burst+area4 x23.7 S3; burst+area3 x23.6 S3; bounce+burst+area3 x23.6 S3; burst2+area3 x23.6 S3 |

### The targets, before and after

| set | frame | top x bare (build, scenario) | six-mod top | six-mod median | top-3 on big AND a swarm | mods in no top-10 | dead mods | dominated | best siege build: down share, bites |
|---|---|---|---|---|---|---|---|---|---|
| as played | pistol | 8.35 (spread+pierce+bounce2+burst+area, S2) | 8.35 | 3.64 | - | - | - | - | spread+pierce+bounce2+burst+area: 0.00, 0.7 |
| as played | launcher | 5.88 (spread+bounce+burst3, S4) | 5.88 | 2.03 | - | - | - | - | spread+bounce4+burst: 1.00, 25.7 |
| as played | axe | 24.84 (pierce+burst+area4, S3) | 24.84 | 4.75 | - | - | - | - | bounce5+burst: 1.00, 87.8 |
| DRAFT 1 | pistol | 4.03 (pierce2+bounce3+burst, S2) | 4.03 | 2.37 | - | - | - | - | spread+pierce3+bounce2: 0.00, 2.6 |
| DRAFT 1 | launcher | 3.74 (spread+bounce2+area3, S1) | 3.74 | 1.28 | - | - | - | - | spread+bounce5: 1.00, 29.5 |
| DRAFT 1 | axe | 3.14 (area5, S3) | 2.38 | 0.50 | - | - | - | - | area: 1.00, 68.8 |

### What each mod is worth, as played

Best gain = the most one copy of the mod ever adds (power with it / power of the same build without it), over all builds and scenarios.

| frame | mod | best gain | in build | on | top-10 on |
|---|---|---|---|---|---|
| pistol | area | x1.55 | spread+pierce+bounce2+burst+area | S2 | S1 S2 S3 S5 |
| pistol | bounce | x8.23 | spread4+bounce+burst | S5 | S1 S2 S3 S4 S5 |
| pistol | burst | x7.35 | spread4+burst | S2 | S1 S2 S3 S5 |
| pistol | pierce | x4.80 | spread3+pierce+burst2 | S5 | S1 S2 S3 S4 S5 |
| pistol | spread | x3.38 | spread+burst4 | S5 | S2 S3 S4 S5 |
| launcher | area | x2.76 | spread2+area4 | S5 | S1 S2 S3 |
| launcher | bounce | x10.07 | spread4+bounce+area | S5 | S1 S2 S3 S4 S5 |
| launcher | burst | x4.71 | spread4+burst+area | S5 | S1 S3 S4 S5 |
| launcher | pierce | x2.59 | pierce+area2 | S5 | S1 S2 S3 S4 S5 |
| launcher | spread | x17.88 | spread+area5 | S1 | S1 S2 S3 S4 S5 |
| axe | area | x40.27 | pierce2+burst2+area | S1 | S1 S2 S3 |
| axe | bounce | x12.00 | bounce+burst | S5 | S1 S2 S3 S4 S5 |
| axe | burst | x248.30 | pierce3+burst+area | S2 | S1 S2 S3 S5 |
| axe | pierce | x26.32 | pierce+burst | S5 | S1 S2 S3 S4 S5 |

### Skill: 60% against 90%, as played

Best 'x bare' per scenario at each skill level, and the bare frame's own gain from skill.

| frame | scenario | bare power 60% | bare power 90% | top x bare 60% | top x bare 90% | same top build? |
|---|---|---|---|---|---|---|
| pistol | S1 | 0.86 | 1.17 | 2.40 bounce4+burst+area | 2.48 bounce4+burst+area | yes |
| pistol | S2 | 1.35 | 1.50 | 8.35 spread+pierce+bounce2+burst+area | 9.63 pierce+bounce2+burst3 | no |
| pistol | S3 | 1.06 | 1.31 | 3.82 spread+bounce3+burst+area | 3.38 bounce4+burst+area | no |
| pistol | S4 | 32.34 | 34.11 | 1.48 spread | 1.50 spread | yes |
| pistol | S5 | 0.83 | 1.10 | 2.24 spread+pierce+bounce2+burst+area | 1.86 pierce+bounce2+burst+area2 | no |
| launcher | S1 | 1.05 | 1.46 | 3.89 spread+bounce2+area3 | 2.57 spread+bounce3+area2 | no |
| launcher | S2 | 3.61 | 5.78 | 1.95 spread+bounce2+area | 1.74 spread+pierce+bounce+area | no |
| launcher | S3 | 3.08 | 3.31 | 1.96 spread2+bounce2+area2 | 2.11 spread+bounce+burst+area3 | no |
| launcher | S4 | 7.58 | 7.85 | 5.88 spread+bounce+burst3 | 5.84 spread+bounce+burst4 | no |
| launcher | S5 | 0.64 | 0.66 | 2.22 spread+bounce4+burst | 2.16 spread+bounce4 | no |
| axe | S1 | 0.11 | 0.12 | 18.59 pierce2+burst+area3 | 27.69 burst+area5 | no |
| axe | S2 | 0.16 | 0.17 | 11.01 pierce2+burst+area3 | 9.36 pierce2+burst+area3 | yes |
| axe | S3 | 0.13 | 0.13 | 24.84 pierce+burst+area4 | 24.13 burst+area3 | no |
| axe | S4 | 13.61 | 13.61 | 1.00 bounce | 1.00 bounce | yes |
| axe | S5 | 0.27 | 0.31 | 1.83 bounce5+burst | 1.80 bounce5+burst | yes |

### Ammo, as played

The build with the most kills per shot on each swarm scenario, and what it costs in speed. Stock at the start: 6 magazines of 14 (84 rounds), 8 shells.

| frame | scenario | most kills/shot | build | its x bare | shots | ran dry (s) | bare kills/shot | bare shots |
|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 0.68 | bounce4+burst+area | 2.40 | 27 | 0.0 | 0.28 | 28 |
| pistol | S2 | 3.64 | spread+pierce+bounce2+burst+area | 8.35 | 33 | 0.0 | 0.46 | 182 |
| pistol | S3 | 1.29 | spread+bounce4+burst | 3.74 | 16 | 0.0 | 0.33 | 24 |
| pistol | S5 | 0.74 | spread+pierce+bounce2+burst+area | 2.24 | 164 | 0.0 | 0.32 | 174 |
| launcher | S1 | 11.61 | spread+bounce2+area3 | 3.89 | 3 | 0.0 | 2.90 | 3 |
| launcher | S2 | 11.43 | spread+pierce+bounce3+burst | 1.85 | 10 | 0.0 | 6.85 | 18 |
| launcher | S3 | 11.43 | spread2+bounce2+area2 | 1.96 | 2 | 0.0 | 6.47 | 3 |
| launcher | S5 | 4.54 | spread+bounce3+burst | 2.22 | 21 | 5.7 | 2.05 | 21 |

## 2. Fixed order against slot sequence (as played numbers)

### Best build per scenario, 60% skill

| set | frame | S1 | S2 | S3 | S4 | S5 |
|---|---|---|---|---|---|---|
| fixed | pistol | x2.40 bounce4+burst+area | x8.35 spread+pierce+bounce2+burst+area | x3.82 spread+bounce3+burst+area | x1.48 spread | x2.24 spread+pierce+bounce2+burst+area |
| fixed | launcher | x3.89 spread+bounce2+area3 | x1.95 spread+bounce2+area | x1.96 spread2+bounce2+area2 | x5.88 spread+bounce+burst3 | x2.22 spread+bounce4+burst |
| fixed | axe | x18.59 pierce2+burst+area3 | x11.01 pierce2+burst+area3 | x24.84 pierce+burst+area4 | x1.00 bounce | x1.83 bounce5+burst |
| sequence | pistol | x4.49 burst>bounce>spread>spread>spread>area | x9.64 burst>burst>pierce>spread>spread>area | x5.94 burst>spread>bounce>spread>spread>area | x1.47 spread>bounce>burst | x2.23 spread>bounce>burst>burst>spread>area |
| sequence | launcher | x5.47 spread>bounce>spread>spread>spread>spread | x2.21 spread>pierce>burst>spread>area>area | x3.04 spread>spread>spread>pierce>spread>spread | x5.94 burst>burst>burst>spread>bounce | x2.34 spread>pierce>spread>bounce>burst>bounce |
| sequence | axe | x20.88 burst>pierce>pierce>area>area>area | x11.03 burst>pierce>pierce>area>area>area | x25.37 burst>pierce>area>area>area>area | x1.00 bounce>pierce | x1.88 burst>bounce>bounce>bounce>pierce>pierce |

### Sequence mode runaways (full-seed builds only)

| frame | builds over x4 bare | of | worst five (x bare, scenario) |
|---|---|---|---|
| pistol | 210 | 266 | burst>burst>pierce>spread>spread>area x9.6 S2; burst>burst>burst>pierce>spread>spread x9.3 S2; burst>burst>burst>spread>bounce>spread x8.7 S2; burst>bounce>spread>spread>area>area x8.6 S2; burst>burst>bounce>spread>bounce>area x8.6 S2 |
| launcher | 168 | 288 | burst>burst>burst>spread>bounce x5.9 S4; burst>burst>burst>spread>bounce>spread x5.9 S4; burst>burst>burst>spread>bounce>pierce x5.9 S4; burst>burst>burst>spread>bounce>bounce x5.9 S4; burst>burst>burst>spread>bounce>burst x5.9 S4 |
| axe | 138 | 212 | burst>pierce>area>area>area>area x25.4 S3; burst>area>area>area>area x24.0 S3; burst>area>area>area x23.5 S3; burst>bounce>area>area>area x23.5 S3; burst>burst>area>area>area x23.5 S3 |

### Spread of build power, fixed against sequence

Count of builds by their best 'x bare' over the five scenarios.

| set | frame | builds | <0.5 | 0.5-1 | 1-1.5 | 1.5-2 | 2-3 | 3-4 | 4-6 | 6-10 | >10 | median | 90th pct | top |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| fixed, all builds | pistol | 336 | 4 | 9 | 15 | 31 | 84 | 60 | 102 | 31 | 0 | 3.46 | 5.91 | 8.35 |
| fixed, all builds | launcher | 462 | 10 | 21 | 121 | 86 | 120 | 57 | 47 | 0 | 0 | 1.97 | 4.01 | 5.88 |
| fixed, all builds | axe | 210 | 46 | 36 | 33 | 0 | 7 | 1 | 8 | 5 | 74 | 1.06 | 19.95 | 24.84 |
| sequence, all orders (stage-1 seeds) | pistol | 5949 | 4 | 9 | 17 | 641 | 1684 | 1816 | 1594 | 184 | 0 | 3.29 | 5.07 | 9.64 |
| sequence, all orders (stage-1 seeds) | launcher | 6492 | 10 | 17 | 443 | 1325 | 2555 | 1139 | 1003 | 0 | 0 | 2.52 | 4.34 | 5.94 |
| sequence, all orders (stage-1 seeds) | axe | 1636 | 89 | 176 | 471 | 41 | 291 | 99 | 118 | 94 | 257 | 2.01 | 12.60 | 25.37 |
| fixed, six-mod | pistol | 154 | 3 | 6 | 4 | 9 | 39 | 26 | 45 | 22 | 0 | 3.64 | 6.67 | 8.35 |
| fixed, six-mod | launcher | 210 | 8 | 11 | 46 | 40 | 52 | 30 | 23 | 0 | 0 | 2.03 | 4.01 | 5.88 |
| fixed, six-mod | axe | 84 | 22 | 10 | 8 | 0 | 1 | 0 | 5 | 2 | 36 | 4.75 | 22.37 | 24.84 |
| sequence, six-mod (stage-1 seeds) | pistol | 4498 | 3 | 6 | 8 | 441 | 1256 | 1367 | 1256 | 161 | 0 | 3.33 | 5.16 | 9.64 |
| sequence, six-mod (stage-1 seeds) | launcher | 4862 | 8 | 10 | 261 | 920 | 1895 | 926 | 842 | 0 | 0 | 2.59 | 4.43 | 5.94 |
| sequence, six-mod (stage-1 seeds) | axe | 1093 | 57 | 108 | 285 | 29 | 211 | 68 | 81 | 70 | 184 | 2.01 | 12.70 | 25.37 |

### Sequence mode: how much the slot order changes one set of mods

For every set of mods with two or more orders: power of its best order / power of its worst order, on the scenario where the set is strongest (stage-1 seeds).

| frame | sets with 2+ orders | median best/worst | 90th pct | sets where order changes power by 1.5x or more | example (best order vs worst order) |
|---|---|---|---|---|---|
| pistol | 261 | 1.64 | 2.36 | 162 (62%) | spread>bounce>burst>burst>area>area vs burst>burst>bounce>spread>area>area on S4: x2.36 |
| launcher | 336 | 2.28 | 4.43 | 253 (75%) | spread>pierce>burst>bounce>bounce>bounce vs bounce>bounce>bounce>burst>pierce>spread on S4: x4.43 |
| axe | 140 | 1.27 | 1.98 | 56 (40%) | pierce>pierce>pierce>burst>burst>burst vs burst>burst>burst>pierce>pierce>pierce on S4: x1.98 |

### Sequence mode: top five per frame and scenario, 60% skill

| frame | scenario | rank | build | power | x bare | +- | kills/shot | shots | reloads | bites | down | effects max |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 1 | burst>bounce>spread>spread>spread>area | 3.77 | 4.49 | 0.40 | 1.26 | 26 | 1.0 | 6.7 | 0.10 | 69 |
| pistol | S1 | 2 | burst>bounce>spread>spread>bounce>area | 3.76 | 4.47 | 0.42 | 1.26 | 26 | 1.0 | 6.9 | 0.00 | 47 |
| pistol | S1 | 3 | burst>bounce>spread>spread>area>area | 3.66 | 4.36 | 0.48 | 1.24 | 26 | 1.0 | 7.8 | 0.20 | 29 |
| pistol | S1 | 4 | bounce>burst>spread>spread>bounce>area | 3.57 | 4.25 | 0.36 | 1.20 | 26 | 1.0 | 8.3 | 0.10 | 46 |
| pistol | S1 | 5 | bounce>spread>burst>spread>bounce>area | 3.46 | 4.12 | 0.38 | 1.17 | 26 | 1.0 | 9.1 | 0.10 | 45 |
| pistol | S2 | 1 | burst>burst>pierce>spread>spread>area | 13.01 | 9.64 | 0.85 | 4.41 | 27 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S2 | 2 | burst>burst>burst>pierce>spread>spread | 12.55 | 9.30 | 0.92 | 4.20 | 29 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S2 | 3 | burst>burst>burst>spread>bounce>spread | 11.68 | 8.65 | 0.68 | 3.82 | 31 | 9.0 | 0.0 | 0.00 | 33 |
| pistol | S2 | 4 | burst>bounce>spread>spread>area>area | 11.58 | 8.58 | 0.50 | 3.79 | 32 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S2 | 5 | burst>burst>bounce>spread>bounce>area | 11.57 | 8.57 | 0.49 | 3.79 | 32 | 9.0 | 0.0 | 0.00 | 17 |
| pistol | S3 | 1 | burst>spread>bounce>spread>spread>area | 6.01 | 5.94 | 0.47 | 1.65 | 12 | 0.1 | 0.0 | 0.00 | 59 |
| pistol | S3 | 2 | burst>spread>bounce>spread>spread>spread | 5.96 | 5.89 | 1.04 | 1.67 | 12 | 0.3 | 0.0 | 0.00 | 83 |
| pistol | S3 | 3 | spread>bounce>spread>spread>burst>bounce | 5.71 | 5.65 | 0.64 | 1.57 | 13 | 0.4 | 0.0 | 0.00 | 104 |
| pistol | S3 | 4 | burst>spread>bounce>spread>spread>bounce | 5.70 | 5.64 | 0.78 | 1.60 | 12 | 0.2 | 0.0 | 0.00 | 83 |
| pistol | S3 | 5 | burst>spread>bounce>spread>bounce>spread | 5.62 | 5.56 | 0.26 | 1.55 | 13 | 0.2 | 0.0 | 0.00 | 71 |
| pistol | S4 | 1 | spread>bounce>burst | 47.75 | 1.47 | 0.99 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 2 | spread | 47.75 | 1.47 | 0.99 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 3 | spread>pierce | 47.75 | 1.47 | 0.99 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 4 | spread>bounce | 47.75 | 1.47 | 0.99 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 5 | spread>bounce>pierce | 47.75 | 1.47 | 0.99 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S5 | 1 | spread>bounce>burst>burst>spread>area | 1.84 | 2.23 | 0.02 | 0.72 | 166 | 11.2 | 0.6 | 0.00 | 30 |
| pistol | S5 | 2 | spread>bounce>spread>burst>bounce>area | 1.84 | 2.23 | 0.02 | 0.72 | 167 | 11.1 | 0.6 | 0.00 | 45 |
| pistol | S5 | 3 | spread>bounce>spread>burst>spread>area | 1.84 | 2.23 | 0.02 | 0.72 | 167 | 11.1 | 0.6 | 0.00 | 45 |
| pistol | S5 | 4 | spread>bounce>spread>burst>pierce>spread | 1.84 | 2.23 | 0.02 | 0.72 | 167 | 11.2 | 0.6 | 0.00 | 51 |
| pistol | S5 | 5 | spread>bounce>burst>spread>area>area | 1.84 | 2.23 | 0.02 | 0.72 | 167 | 11.3 | 0.6 | 0.00 | 30 |
| launcher | S1 | 1 | spread>bounce>spread>spread>spread>spread | 5.65 | 5.47 | 0.52 | 14.25 | 3 | 2.8 | 0.1 | 0.00 | 1105 |
| launcher | S1 | 2 | pierce>spread>spread>spread>spread>spread | 5.52 | 5.35 | 0.60 | 14.25 | 3 | 2.8 | 0.1 | 0.00 | 756 |
| launcher | S1 | 3 | pierce>spread>spread>spread>bounce>spread | 5.47 | 5.30 | 0.44 | 14.29 | 3 | 2.8 | 0.0 | 0.00 | 297 |
| launcher | S1 | 4 | spread>pierce>spread>spread>spread>spread | 5.45 | 5.29 | 0.43 | 13.76 | 3 | 2.9 | 0.1 | 0.00 | 858 |
| launcher | S1 | 5 | spread>bounce>spread>spread>spread>area | 5.41 | 5.25 | 0.39 | 13.79 | 3 | 2.9 | 0.0 | 0.00 | 404 |
| launcher | S2 | 1 | spread>pierce>burst>spread>area>area | 7.92 | 2.21 | 0.76 | 11.65 | 10 | 10.3 | 0.0 | 0.00 | 60 |
| launcher | S2 | 2 | spread>pierce>pierce>burst>spread>area | 7.70 | 2.14 | 0.71 | 11.43 | 10 | 10.5 | 0.0 | 0.00 | 62 |
| launcher | S2 | 3 | spread>pierce>burst>spread>area | 7.68 | 2.14 | 0.71 | 11.43 | 10 | 10.5 | 0.0 | 0.00 | 61 |
| launcher | S2 | 4 | spread>pierce>burst>spread>pierce>area | 7.68 | 2.14 | 0.71 | 11.43 | 10 | 10.5 | 0.0 | 0.00 | 61 |
| launcher | S2 | 5 | spread>pierce>burst>pierce>spread>area | 7.68 | 2.14 | 0.71 | 11.43 | 10 | 10.5 | 0.0 | 0.00 | 61 |
| launcher | S3 | 1 | spread>spread>spread>pierce>spread>spread | 9.42 | 3.04 | 2.29 | 16.67 | 1 | 1.2 | 0.0 | 0.00 | 167 |
| launcher | S3 | 2 | spread>spread>pierce>spread>spread>burst | 9.38 | 3.02 | 2.28 | 16.67 | 1 | 1.2 | 0.0 | 0.00 | 109 |
| launcher | S3 | 3 | spread>spread>pierce>spread>spread | 9.37 | 3.02 | 2.30 | 16.67 | 1 | 1.2 | 0.0 | 0.00 | 109 |
| launcher | S3 | 4 | spread>spread>pierce>spread>spread>spread | 9.36 | 3.02 | 2.31 | 16.67 | 1 | 1.2 | 0.0 | 0.00 | 144 |
| launcher | S3 | 5 | spread>pierce>spread>spread>area>area | 9.25 | 2.98 | 2.41 | 16.67 | 1 | 1.2 | 0.0 | 0.00 | 40 |
| launcher | S4 | 1 | burst>burst>burst>spread>bounce | 44.79 | 5.94 | 1.60 | 0.10 | 10 | 10.0 | 0.0 | 0.90 | 66 |
| launcher | S4 | 2 | burst>burst>burst>spread>bounce>spread | 44.79 | 5.94 | 1.60 | 0.10 | 10 | 10.0 | 0.0 | 0.90 | 66 |
| launcher | S4 | 3 | burst>burst>burst>spread>bounce>pierce | 44.79 | 5.94 | 1.60 | 0.10 | 10 | 10.0 | 0.0 | 0.90 | 66 |
| launcher | S4 | 4 | burst>burst>burst>spread>bounce>bounce | 44.79 | 5.94 | 1.60 | 0.10 | 10 | 10.0 | 0.0 | 0.90 | 66 |
| launcher | S4 | 5 | burst>burst>burst>spread>bounce>burst | 44.79 | 5.94 | 1.60 | 0.10 | 10 | 10.0 | 0.0 | 0.90 | 66 |
| launcher | S5 | 1 | spread>pierce>spread>bounce>burst>bounce | 1.49 | 2.34 | 0.09 | 4.72 | 21 | 21.0 | 21.9 | 1.00 | 122 |
| launcher | S5 | 2 | spread>bounce>burst>bounce>spread>spread | 1.48 | 2.33 | 0.06 | 4.72 | 21 | 21.0 | 21.9 | 1.00 | 171 |
| launcher | S5 | 3 | spread>bounce>bounce>spread>burst>spread | 1.48 | 2.33 | 0.10 | 4.71 | 21 | 21.0 | 22.1 | 1.00 | 150 |
| launcher | S5 | 4 | spread>pierce>spread>spread>bounce>burst | 1.48 | 2.32 | 0.11 | 4.71 | 21 | 21.0 | 22.1 | 1.00 | 106 |
| launcher | S5 | 5 | burst>spread>pierce>spread>spread>spread | 1.47 | 2.32 | 0.09 | 4.69 | 21 | 21.0 | 22.6 | 1.00 | 279 |
| axe | S1 | 1 | burst>pierce>pierce>area>area>area | 2.30 | 20.88 | 1.11 | 10.40 | 2 | 0.0 | 19.2 | 0.80 | 54 |
| axe | S1 | 2 | burst>pierce>area>area>area | 2.30 | 20.87 | 1.11 | 10.40 | 2 | 0.0 | 19.2 | 0.80 | 54 |
| axe | S1 | 3 | burst>pierce>burst>area>area>area | 2.30 | 20.87 | 1.11 | 10.40 | 2 | 0.0 | 19.2 | 0.80 | 54 |
| axe | S1 | 4 | burst>area>area>area | 2.30 | 20.87 | 1.10 | 10.40 | 2 | 0.0 | 19.2 | 0.80 | 52 |
| axe | S1 | 5 | burst>bounce>area>area>area | 2.26 | 20.48 | 1.12 | 10.20 | 2 | 0.0 | 19.6 | 0.60 | 60 |
| axe | S2 | 1 | burst>pierce>pierce>area>area>area | 1.82 | 11.03 | 0.07 | 5.50 | 20 | 0.0 | 10.1 | 0.00 | 24 |
| axe | S2 | 2 | burst>pierce>area>area>area | 1.73 | 10.45 | 0.12 | 5.22 | 20 | 0.0 | 15.6 | 0.00 | 24 |
| axe | S2 | 3 | burst>pierce>burst>area>area>area | 1.73 | 10.45 | 0.12 | 5.22 | 20 | 0.0 | 15.6 | 0.00 | 24 |
| axe | S2 | 4 | burst>pierce>pierce>pierce>pierce>area | 1.69 | 10.23 | 0.25 | 8.21 | 12 | 0.0 | 18.2 | 0.30 | 24 |
| axe | S2 | 5 | burst>pierce>pierce>pierce>area>area | 1.67 | 10.13 | 0.05 | 5.89 | 17 | 0.0 | 20.5 | 0.10 | 24 |
| axe | S3 | 1 | burst>pierce>area>area>area>area | 3.42 | 25.37 | 0.44 | 8.00 | 2 | 0.0 | 0.0 | 0.00 | 40 |
| axe | S3 | 2 | burst>area>area>area>area | 3.24 | 23.98 | 0.40 | 7.41 | 3 | 0.0 | 0.0 | 0.00 | 40 |
| axe | S3 | 3 | burst>area>area>area | 3.17 | 23.52 | 0.09 | 9.95 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S3 | 4 | burst>bounce>area>area>area | 3.17 | 23.52 | 0.09 | 9.95 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S3 | 5 | burst>burst>area>area>area | 3.17 | 23.52 | 0.09 | 9.95 | 2 | 0.0 | 0.1 | 0.00 | 40 |
| axe | S4 | 1 | bounce>pierce | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 2 | pierce>burst | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 3 | bounce>bounce | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 4 | bounce>burst | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 5 | pierce>pierce>pierce | 13.61 | 1.00 | 0.00 | 0.02 | 50 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S5 | 1 | burst>bounce>bounce>bounce>pierce>pierce | 0.51 | 1.88 | 0.08 | 1.04 | 33 | 0.0 | 86.9 | 1.00 | 12 |
| axe | S5 | 2 | burst>bounce>bounce>bounce>bounce>pierce | 0.50 | 1.84 | 0.07 | 1.02 | 33 | 0.0 | 87.5 | 1.00 | 12 |
| axe | S5 | 3 | burst>bounce>bounce>bounce>bounce>bounce | 0.49 | 1.82 | 0.07 | 1.01 | 33 | 0.0 | 87.9 | 1.00 | 12 |
| axe | S5 | 4 | burst>pierce>bounce>bounce>pierce>pierce | 0.48 | 1.79 | 0.05 | 0.98 | 33 | 0.0 | 88.5 | 1.00 | 12 |
| axe | S5 | 5 | burst>bounce>bounce>bounce>pierce>bounce | 0.48 | 1.79 | 0.07 | 0.99 | 33 | 0.0 | 88.5 | 1.00 | 12 |

## 3. DRAFT 1 (five mods, fixed order)

### Bare frames, DRAFT 1

| frame | skill | S1 power | S2 power | S3 power | S4 power | S5 power | S1 bites | S2 bites | S3 bites | S4 bites | S5 bites | S4 kill s | S1 shots |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | s60 | 0.86 | 1.35 | 1.06 | 32.34 | 0.83 | 32.2 | 37.2 | 12.2 | 0.0 | 65.1 | 31 | 28 |
| pistol | s90 | 1.17 | 1.50 | 1.31 | 34.11 | 1.10 | 29.4 | 28.2 | 10.2 | 0.0 | 46.9 | 30 | 28 |
| launcher | s60 | 1.05 | 3.61 | 3.08 | 7.58 | 0.64 | 30.6 | 0.1 | 0.6 | 0.0 | 77.9 | 135 | 3 |
| launcher | s90 | 1.46 | 5.78 | 3.31 | 7.85 | 0.66 | 26.9 | 0.0 | 0.3 | 0.0 | 76.8 | 130 | 4 |
| axe | s60 | 0.42 | 0.74 | 0.92 | 20.20 | 0.52 | 36.2 | 74.8 | 13.2 | 0.0 | 85.8 | 68 | 1 |
| axe | s90 | 0.35 | 0.50 | 0.63 | 20.20 | 0.61 | 36.8 | 89.4 | 15.3 | 0.0 | 79.8 | 68 | 1 |

### DRAFT 1: top five per frame and scenario, 60% skill

| frame | scenario | rank | build | power | x bare | +- | kills/shot | shots | reloads | bites | down | effects max |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 1 | bounce3+burst+area2 | 1.45 | 1.69 | 0.27 | 0.47 | 28 | 1.9 | 26.9 | 1.00 | 9 |
| pistol | S1 | 2 | bounce2+burst+area2 | 1.40 | 1.64 | 0.23 | 0.45 | 28 | 2.0 | 27.3 | 1.00 | 7 |
| pistol | S1 | 3 | pierce+bounce2+burst+area2 | 1.40 | 1.64 | 0.23 | 0.45 | 28 | 2.0 | 27.3 | 1.00 | 7 |
| pistol | S1 | 4 | bounce4+burst+area | 1.38 | 1.61 | 0.25 | 0.45 | 28 | 1.8 | 27.5 | 1.00 | 11 |
| pistol | S1 | 5 | bounce5+burst | 1.38 | 1.61 | 0.26 | 0.45 | 28 | 1.8 | 27.5 | 1.00 | 13 |
| pistol | S2 | 1 | pierce2+bounce3+burst | 5.45 | 4.03 | 0.43 | 1.53 | 78 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S2 | 2 | pierce2+bounce2+burst+area | 5.45 | 4.03 | 0.31 | 1.53 | 78 | 9.0 | 0.0 | 0.00 | 19 |
| pistol | S2 | 3 | pierce3+bounce2+burst | 5.43 | 4.01 | 0.32 | 1.53 | 79 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S2 | 4 | pierce2+bounce2+burst | 5.40 | 3.99 | 0.35 | 1.51 | 79 | 9.0 | 0.0 | 0.00 | 19 |
| pistol | S2 | 5 | pierce+bounce2+burst | 5.39 | 3.98 | 0.28 | 1.51 | 79 | 9.0 | 0.0 | 0.00 | 13 |
| pistol | S3 | 1 | spread+bounce4+burst | 3.13 | 2.97 | 0.14 | 1.02 | 20 | 1.0 | 0.0 | 0.00 | 33 |
| pistol | S3 | 2 | spread+bounce3+burst | 3.10 | 2.94 | 0.14 | 1.01 | 20 | 1.0 | 0.0 | 0.00 | 27 |
| pistol | S3 | 3 | spread+pierce+bounce3+burst | 3.10 | 2.94 | 0.13 | 1.01 | 20 | 1.0 | 0.0 | 0.00 | 35 |
| pistol | S3 | 4 | pierce+bounce4+burst | 3.05 | 2.89 | 0.22 | 0.98 | 20 | 1.0 | 0.0 | 0.00 | 21 |
| pistol | S3 | 5 | spread+pierce+bounce2+burst | 3.05 | 2.89 | 0.10 | 0.98 | 20 | 1.0 | 0.0 | 0.00 | 33 |
| pistol | S4 | 1 | spread | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 2 | spread+pierce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 3 | spread+bounce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 4 | spread+pierce2 | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 5 | spread+pierce+bounce | 47.79 | 1.48 | 0.93 | 0.02 | 66 | 4.0 | 0.0 | 0.00 | 6 |
| pistol | S5 | 1 | spread+pierce3+bounce2 | 1.80 | 2.16 | 0.04 | 0.71 | 167 | 11.4 | 2.6 | 0.00 | 21 |
| pistol | S5 | 2 | spread+pierce2+bounce2 | 1.80 | 2.16 | 0.04 | 0.71 | 167 | 11.4 | 2.6 | 0.00 | 21 |
| pistol | S5 | 3 | spread+pierce2+bounce2+burst | 1.80 | 2.16 | 0.04 | 0.71 | 167 | 11.5 | 2.7 | 0.00 | 33 |
| pistol | S5 | 4 | spread+pierce+bounce2 | 1.79 | 2.15 | 0.05 | 0.71 | 167 | 11.5 | 2.8 | 0.00 | 21 |
| pistol | S5 | 5 | spread+pierce+bounce3+burst | 1.78 | 2.14 | 0.03 | 0.70 | 168 | 11.8 | 2.8 | 0.00 | 35 |
| launcher | S1 | 1 | spread+bounce2+area3 | 3.91 | 3.74 | 0.84 | 11.17 | 3 | 3.0 | 6.5 | 0.17 | 19 |
| launcher | S1 | 2 | spread+bounce+area3 | 3.67 | 3.50 | 0.90 | 10.58 | 3 | 3.0 | 8.2 | 0.42 | 12 |
| launcher | S1 | 3 | spread+pierce+bounce+area3 | 3.46 | 3.31 | 1.14 | 9.59 | 3 | 3.1 | 10.4 | 0.58 | 14 |
| launcher | S1 | 4 | spread2+bounce+area3 | 3.32 | 3.17 | 0.88 | 9.69 | 3 | 3.0 | 10.9 | 0.58 | 20 |
| launcher | S1 | 5 | spread+bounce3+area2 | 3.31 | 3.17 | 0.83 | 9.69 | 3 | 3.0 | 10.9 | 0.50 | 27 |
| launcher | S2 | 1 | spread+bounce3 | 6.26 | 1.73 | 0.65 | 10.43 | 12 | 11.5 | 0.0 | 0.00 | 24 |
| launcher | S2 | 2 | spread+bounce4 | 6.26 | 1.73 | 0.65 | 10.43 | 12 | 11.5 | 0.0 | 0.00 | 26 |
| launcher | S2 | 3 | spread+bounce5 | 6.26 | 1.73 | 0.65 | 10.43 | 12 | 11.5 | 0.0 | 0.00 | 26 |
| launcher | S2 | 4 | spread+pierce+bounce3 | 6.21 | 1.72 | 0.61 | 10.43 | 12 | 11.5 | 0.0 | 0.00 | 24 |
| launcher | S2 | 5 | spread+pierce+bounce4 | 6.21 | 1.72 | 0.61 | 10.43 | 12 | 11.5 | 0.0 | 0.00 | 26 |
| launcher | S3 | 1 | spread2+bounce2+area2 | 5.57 | 1.81 | 1.07 | 10.43 | 2 | 1.9 | 0.0 | 0.00 | 30 |
| launcher | S3 | 2 | spread+area3 | 5.35 | 1.74 | 0.89 | 9.23 | 2 | 2.2 | 0.0 | 0.00 | 6 |
| launcher | S3 | 3 | spread2+area3 | 5.35 | 1.74 | 0.89 | 9.23 | 2 | 2.2 | 0.0 | 0.00 | 10 |
| launcher | S3 | 4 | spread+pierce+area3 | 5.35 | 1.74 | 0.89 | 9.23 | 2 | 2.2 | 0.0 | 0.00 | 9 |
| launcher | S3 | 5 | spread+pierce2+area3 | 5.35 | 1.74 | 0.89 | 9.23 | 2 | 2.2 | 0.0 | 0.00 | 9 |
| launcher | S4 | 1 | spread+pierce+bounce | 19.14 | 2.52 | 1.34 | 0.05 | 19 | 19.3 | 0.0 | 1.00 | 15 |
| launcher | S4 | 2 | spread+pierce2+bounce | 19.14 | 2.52 | 1.34 | 0.05 | 19 | 19.3 | 0.0 | 1.00 | 15 |
| launcher | S4 | 3 | spread+pierce+bounce2 | 19.14 | 2.52 | 1.34 | 0.05 | 19 | 19.3 | 0.0 | 1.00 | 15 |
| launcher | S4 | 4 | spread+pierce3+bounce | 19.14 | 2.52 | 1.34 | 0.05 | 19 | 19.3 | 0.0 | 1.00 | 15 |
| launcher | S4 | 5 | spread+pierce2+bounce2 | 19.14 | 2.52 | 1.34 | 0.05 | 19 | 19.3 | 0.0 | 1.00 | 15 |
| launcher | S5 | 1 | spread+bounce5 | 1.36 | 2.12 | 0.06 | 4.36 | 21 | 21.0 | 29.5 | 1.00 | 45 |
| launcher | S5 | 2 | spread+bounce4 | 1.35 | 2.11 | 0.06 | 4.34 | 21 | 21.0 | 29.9 | 1.00 | 33 |
| launcher | S5 | 3 | spread+pierce+bounce4 | 1.34 | 2.09 | 0.09 | 4.29 | 21 | 21.0 | 31.0 | 1.00 | 33 |
| launcher | S5 | 4 | spread+bounce3 | 1.34 | 2.08 | 0.06 | 4.28 | 21 | 21.0 | 31.1 | 1.00 | 24 |
| launcher | S5 | 5 | spread2+bounce4 | 1.33 | 2.07 | 0.07 | 4.25 | 21 | 21.0 | 31.7 | 1.00 | 54 |
| axe | S1 | 1 | area3 | 1.23 | 2.90 | 0.77 | 5.78 | 2 | 0.0 | 28.9 | 1.00 | 27 |
| axe | S1 | 2 | area5 | 1.07 | 2.53 | 0.91 | 2.45 | 4 | 0.0 | 30.4 | 0.92 | 34 |
| axe | S1 | 3 | pierce+area3 | 1.01 | 2.40 | 0.65 | 4.78 | 2 | 0.0 | 30.8 | 1.00 | 27 |
| axe | S1 | 4 | pierce2+area3 | 1.00 | 2.38 | 0.64 | 4.74 | 2 | 0.0 | 30.9 | 1.00 | 27 |
| axe | S1 | 5 | pierce3+area3 | 1.00 | 2.38 | 0.64 | 4.74 | 2 | 0.0 | 30.9 | 1.00 | 27 |
| axe | S2 | 1 | area5 | 1.38 | 1.87 | 0.14 | 2.09 | 40 | 0.0 | 36.3 | 0.67 | 12 |
| axe | S2 | 2 | pierce4+burst | 1.38 | 1.87 | 0.12 | 8.35 | 10 | 0.0 | 35.8 | 0.25 | 24 |
| axe | S2 | 3 | pierce4+bounce+burst | 1.36 | 1.84 | 0.11 | 8.22 | 10 | 0.0 | 37.1 | 0.50 | 24 |
| axe | S2 | 4 | pierce3+bounce+burst | 1.36 | 1.84 | 0.12 | 8.21 | 10 | 0.0 | 37.2 | 0.50 | 24 |
| axe | S2 | 5 | pierce3+burst | 1.35 | 1.82 | 0.13 | 8.16 | 10 | 0.0 | 37.8 | 0.42 | 24 |
| axe | S3 | 1 | area5 | 2.89 | 3.14 | 0.27 | 4.75 | 4 | 0.0 | 1.0 | 0.00 | 20 |
| axe | S3 | 2 | pierce4+burst | 1.87 | 2.03 | 0.35 | 13.83 | 1 | 0.0 | 6.2 | 0.00 | 38 |
| axe | S3 | 3 | pierce5+burst | 1.87 | 2.03 | 0.35 | 13.83 | 1 | 0.0 | 6.2 | 0.00 | 38 |
| axe | S3 | 4 | pierce3+burst | 1.85 | 2.01 | 0.39 | 13.67 | 1 | 0.0 | 6.3 | 0.00 | 38 |
| axe | S3 | 5 | area3 | 1.83 | 1.99 | 0.23 | 6.79 | 2 | 0.0 | 6.4 | 0.00 | 20 |
| axe | S4 | 1 | bounce | 20.20 | 1.00 | 0.00 | 0.03 | 34 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 2 | pierce2 | 20.20 | 1.00 | 0.00 | 0.03 | 34 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 3 | pierce+bounce | 20.20 | 1.00 | 0.00 | 0.03 | 34 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 4 | bounce2 | 20.20 | 1.00 | 0.00 | 0.03 | 34 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 5 | pierce3 | 20.20 | 1.00 | 0.00 | 0.03 | 34 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S5 | 1 | area | 0.78 | 1.49 | 0.10 | 1.52 | 34 | 0.0 | 68.8 | 1.00 | 5 |
| axe | S5 | 2 | pierce3+burst | 0.70 | 1.33 | 0.06 | 1.53 | 31 | 0.0 | 74.2 | 1.00 | 10 |
| axe | S5 | 3 | pierce4+burst | 0.70 | 1.33 | 0.06 | 1.53 | 31 | 0.0 | 74.2 | 1.00 | 10 |
| axe | S5 | 4 | pierce5+burst | 0.70 | 1.33 | 0.06 | 1.53 | 31 | 0.0 | 74.2 | 1.00 | 10 |
| axe | S5 | 5 | pierce2+burst | 0.69 | 1.31 | 0.06 | 1.50 | 31 | 0.0 | 75.0 | 1.00 | 10 |

### DRAFT 1 runaways

| frame | builds over x4 bare | of | worst five (x bare, scenario) |
|---|---|---|---|
| pistol | 3 | 336 | pierce2+bounce3+burst x4.0 S2; pierce2+bounce2+burst+area x4.0 S2; pierce3+bounce2+burst x4.0 S2 |
| launcher | 0 | 462 |  |
| axe | 0 | 210 |  |

### Spread of build power, before and after

Count of builds by their best 'x bare' over the five scenarios.

| set | frame | builds | <0.5 | 0.5-1 | 1-1.5 | 1.5-2 | 2-3 | 3-4 | 4-6 | 6-10 | >10 | median | 90th pct | top |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| as played, all | pistol | 336 | 4 | 9 | 15 | 31 | 84 | 60 | 102 | 31 | 0 | 3.46 | 5.91 | 8.35 |
| as played, all | launcher | 462 | 10 | 21 | 121 | 86 | 120 | 57 | 47 | 0 | 0 | 1.97 | 4.01 | 5.88 |
| as played, all | axe | 210 | 46 | 36 | 33 | 0 | 7 | 1 | 8 | 5 | 74 | 1.06 | 19.95 | 24.84 |
| DRAFT 1, all | pistol | 336 | 6 | 14 | 26 | 69 | 117 | 101 | 3 | 0 | 0 | 2.40 | 3.57 | 4.03 |
| DRAFT 1, all | launcher | 462 | 15 | 72 | 196 | 109 | 64 | 6 | 0 | 0 | 0 | 1.31 | 2.15 | 3.74 |
| DRAFT 1, all | axe | 210 | 80 | 47 | 52 | 21 | 9 | 1 | 0 | 0 | 0 | 0.73 | 1.72 | 3.14 |
| as played, six-mod | pistol | 154 | 3 | 6 | 4 | 9 | 39 | 26 | 45 | 22 | 0 | 3.64 | 6.67 | 8.35 |
| as played, six-mod | launcher | 210 | 8 | 11 | 46 | 40 | 52 | 30 | 23 | 0 | 0 | 2.03 | 4.01 | 5.88 |
| as played, six-mod | axe | 84 | 22 | 10 | 8 | 0 | 1 | 0 | 5 | 2 | 36 | 4.75 | 22.37 | 24.84 |
| DRAFT 1, six-mod | pistol | 154 | 5 | 9 | 12 | 33 | 51 | 41 | 3 | 0 | 0 | 2.37 | 3.62 | 4.03 |
| DRAFT 1, six-mod | launcher | 210 | 12 | 36 | 83 | 44 | 30 | 5 | 0 | 0 | 0 | 1.28 | 2.21 | 3.74 |
| DRAFT 1, six-mod | axe | 84 | 42 | 20 | 13 | 7 | 2 | 0 | 0 | 0 | 0 | 0.50 | 1.58 | 2.38 |

### What each mod is worth, DRAFT 1

Best gain = the most one copy of the mod ever adds (power with it / power of the same build without it), over all builds and scenarios.

| frame | mod | best gain | in build | on | top-10 on |
|---|---|---|---|---|---|
| pistol | area | x1.41 | burst+area | S2 | S1 S2 S5 |
| pistol | bounce | x3.63 | spread4+bounce | S3 | S1 S2 S3 S4 S5 |
| pistol | burst | x2.25 | bounce2+burst | S2 | S1 S2 S3 S5 |
| pistol | pierce | x3.21 | pierce+burst4 | S5 | S1 S2 S3 S4 S5 |
| pistol | spread | x2.38 | spread+burst2+area2 | S5 | S2 S3 S4 S5 |
| launcher | area | x2.78 | spread+burst+area4 | S5 | S1 S3 |
| launcher | bounce | x9.00 | spread4+bounce+area | S5 | S1 S2 S3 S4 S5 |
| launcher | burst | x2.00 | pierce+burst+area3 | S1 | S1 S2 S3 S5 |
| launcher | pierce | x3.26 | pierce+burst5 | S5 | S1 S2 S3 S4 S5 |
| launcher | spread | x18.49 | spread+burst+area4 | S2 | S1 S2 S3 S4 S5 |
| axe | area | x41.27 | bounce+area3 | S1 | S1 S2 S3 S5 |
| axe | bounce | x4.33 | bounce+area2 | S5 | S2 S3 S4 S5 |
| axe | burst | x2.26 | pierce4+bounce+burst | S2 | S1 S2 S3 S5 |
| axe | pierce | x5.79 | pierce+bounce+burst+area2 | S3 | S1 S2 S3 S4 S5 |

### Skill: 60% against 90%, DRAFT 1

Best 'x bare' per scenario at each skill level, and the bare frame's own gain from skill.

| frame | scenario | bare power 60% | bare power 90% | top x bare 60% | top x bare 90% | same top build? |
|---|---|---|---|---|---|---|
| pistol | S1 | 0.86 | 1.17 | 1.69 bounce3+burst+area2 | 1.76 bounce3+burst+area2 | yes |
| pistol | S2 | 1.35 | 1.50 | 4.03 pierce2+bounce3+burst | 4.59 pierce2+bounce2+burst+area | no |
| pistol | S3 | 1.06 | 1.31 | 2.97 spread+bounce4+burst | 2.55 bounce5+burst | no |
| pistol | S4 | 32.34 | 34.11 | 1.48 spread | 1.50 spread | yes |
| pistol | S5 | 0.83 | 1.10 | 2.16 spread+pierce2+bounce2+burst | 1.70 pierce+bounce2+burst+area | no |
| launcher | S1 | 1.05 | 1.46 | 3.74 spread+bounce2+area3 | 2.45 spread+bounce2+area3 | yes |
| launcher | S2 | 3.61 | 5.78 | 1.73 spread+bounce3 | 1.68 spread+bounce+area2 | no |
| launcher | S3 | 3.08 | 3.31 | 1.81 spread2+bounce2+area2 | 1.80 spread+burst+area3 | no |
| launcher | S4 | 7.58 | 7.85 | 2.52 spread+pierce+bounce | 2.49 spread+pierce+bounce | yes |
| launcher | S5 | 0.64 | 0.66 | 2.12 spread+bounce5 | 2.11 spread+bounce5 | yes |
| axe | S1 | 0.42 | 0.35 | 2.90 area3 | 7.94 area5 | no |
| axe | S2 | 0.74 | 0.50 | 1.87 area5 | 2.38 pierce4+burst | no |
| axe | S3 | 0.92 | 0.63 | 3.14 area5 | 4.90 area5 | yes |
| axe | S4 | 20.20 | 20.20 | 1.00 bounce | 1.00 bounce | yes |
| axe | S5 | 0.52 | 0.61 | 1.49 area | 1.55 pierce3+burst | no |

### Ammo, DRAFT 1

The build with the most kills per shot on each swarm scenario, and what it costs in speed. Stock at the start: 6 magazines of 14 (84 rounds), 8 shells.

| frame | scenario | most kills/shot | build | its x bare | shots | ran dry (s) | bare kills/shot | bare shots |
|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 0.47 | bounce3+burst+area2 | 1.69 | 28 | 0.0 | 0.28 | 28 |
| pistol | S2 | 1.53 | pierce2+bounce3+burst | 4.03 | 78 | 0.0 | 0.46 | 182 |
| pistol | S3 | 1.02 | spread+bounce4+burst | 2.97 | 20 | 0.0 | 0.33 | 24 |
| pistol | S5 | 0.71 | spread+pierce3+bounce2 | 2.16 | 167 | 0.0 | 0.32 | 174 |
| launcher | S1 | 11.17 | spread+bounce2+area3 | 3.74 | 3 | 0.0 | 2.90 | 3 |
| launcher | S2 | 10.51 | spread2+bounce3+burst | 1.65 | 11 | 0.0 | 6.85 | 18 |
| launcher | S3 | 10.43 | spread2+bounce2+area2 | 1.81 | 2 | 0.0 | 6.47 | 3 |
| launcher | S5 | 4.36 | spread+bounce5 | 2.12 | 21 | 6.3 | 2.05 | 21 |

## 4. DRAFT 1 + the ten candidate mods (fixed order, copies capped)

### Extended list: top five per frame and scenario, 60% skill (full-seed builds)

| frame | scenario | rank | build | power | x bare | +- | kills/shot | shots | reloads | bites | down | effects max |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| pistol | S1 | 1 | bounce2+burst+area+kill_blast+point_blank | 2.05 | 2.49 | 0.27 | 0.77 | 24 | 1.0 | 21.6 | 1.00 | 16 |
| pistol | S1 | 2 | bounce2+burst+point_blank+cull+frenzy | 1.99 | 2.42 | 0.21 | 0.75 | 24 | 1.0 | 22.0 | 1.00 | 7 |
| pistol | S1 | 3 | bounce2+burst+area+point_blank+frenzy | 1.96 | 2.38 | 0.29 | 0.67 | 26 | 1.0 | 22.3 | 1.00 | 7 |
| pistol | S1 | 4 | bounce+burst+area+kill_blast+point_blank+cull | 1.93 | 2.35 | 0.67 | 0.78 | 22 | 1.0 | 22.6 | 0.89 | 23 |
| pistol | S1 | 5 | bounce2+burst+area2+point_blank | 1.90 | 2.31 | 0.23 | 0.62 | 27 | 1.4 | 22.9 | 1.00 | 7 |
| pistol | S2 | 1 | pierce+bounce+burst+kill_blast+long_shot+cull | 13.42 | 9.92 | 0.94 | 5.24 | 23 | 9.0 | 0.0 | 0.00 | 21 |
| pistol | S2 | 2 | pierce+bounce+burst+kill_blast+rapid+long_shot | 13.18 | 9.74 | 1.28 | 4.20 | 29 | 9.0 | 0.0 | 0.00 | 21 |
| pistol | S2 | 3 | pierce+burst+kill_blast+rapid+long_shot+cull | 12.84 | 9.49 | 1.72 | 4.27 | 28 | 9.0 | 0.0 | 0.00 | 17 |
| pistol | S2 | 4 | bounce+burst+kill_blast+fork+long_shot+cull | 12.70 | 9.39 | 0.69 | 5.32 | 23 | 9.0 | 0.0 | 0.00 | 23 |
| pistol | S2 | 5 | pierce2+bounce+burst+kill_blast+long_shot | 12.65 | 9.35 | 1.27 | 4.58 | 26 | 9.0 | 0.0 | 0.00 | 25 |
| pistol | S3 | 1 | bounce2+burst+kill_blast+long_shot+cull | 4.28 | 4.26 | 0.93 | 1.45 | 14 | 0.4 | 0.3 | 0.00 | 12 |
| pistol | S3 | 2 | spread+bounce+burst+kill_blast+heavy+rapid | 4.17 | 4.15 | 0.30 | 1.73 | 12 | 0.0 | 0.0 | 0.00 | 17 |
| pistol | S3 | 3 | spread+bounce+burst+kill_blast+heavy+long_shot | 4.10 | 4.09 | 0.53 | 2.07 | 10 | 0.0 | 0.0 | 0.00 | 20 |
| pistol | S3 | 4 | spread+bounce+burst+kill_blast+long_shot+cull | 4.09 | 4.07 | 0.65 | 1.45 | 14 | 0.3 | 0.0 | 0.00 | 19 |
| pistol | S3 | 5 | spread+bounce+burst+heavy+long_shot+frenzy | 4.04 | 4.03 | 0.50 | 1.59 | 13 | 0.1 | 0.0 | 0.00 | 15 |
| pistol | S4 | 1 | spread+heavy+rapid+long_shot+cull | 106.23 | 3.27 | 6.15 | 0.04 | 23 | 1.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 2 | spread+pierce+heavy+rapid+long_shot+cull | 106.23 | 3.27 | 6.15 | 0.04 | 23 | 1.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 3 | spread+bounce+heavy+rapid+long_shot+cull | 106.23 | 3.27 | 6.15 | 0.04 | 23 | 1.0 | 0.0 | 0.00 | 6 |
| pistol | S4 | 4 | spread+heavy+rapid+long_shot | 95.46 | 2.94 | 9.77 | 0.04 | 27 | 1.4 | 0.0 | 0.00 | 6 |
| pistol | S4 | 5 | spread+pierce+heavy+rapid+long_shot | 95.46 | 2.94 | 9.77 | 0.04 | 27 | 1.4 | 0.0 | 0.00 | 6 |
| pistol | S5 | 1 | bounce2+burst+area+point_blank | 1.84 | 2.23 | 0.02 | 0.72 | 166 | 11.2 | 1.0 | 0.00 | 7 |
| pistol | S5 | 2 | bounce2+burst+point_blank | 1.84 | 2.23 | 0.02 | 0.72 | 166 | 11.1 | 1.1 | 0.00 | 7 |
| pistol | S5 | 3 | spread+bounce2+burst+point_blank | 1.83 | 2.22 | 0.02 | 0.72 | 167 | 11.2 | 1.1 | 0.00 | 21 |
| pistol | S5 | 4 | spread+bounce2+burst+area+point_blank | 1.83 | 2.22 | 0.03 | 0.72 | 167 | 11.3 | 1.1 | 0.00 | 21 |
| pistol | S5 | 5 | bounce2+burst+focus+point_blank | 1.84 | 2.23 | 0.02 | 0.72 | 165 | 11.1 | 1.2 | 0.00 | 7 |
| launcher | S1 | 1 | spread+bounce2+area2+kill_blast | 4.86 | 4.53 | 0.64 | 12.93 | 3 | 3.0 | 1.2 | 0.00 | 50 |
| launcher | S1 | 2 | spread+bounce+area2+rapid+point_blank | 4.76 | 4.44 | 0.61 | 9.58 | 4 | 4.0 | 1.7 | 0.11 | 12 |
| launcher | S1 | 3 | spread+bounce2+area2+rapid | 4.58 | 4.27 | 0.69 | 9.33 | 4 | 4.0 | 2.7 | 0.11 | 18 |
| launcher | S1 | 4 | spread+bounce+area2+kill_blast+cull | 4.55 | 4.24 | 0.58 | 12.22 | 3 | 3.0 | 3.3 | 0.00 | 45 |
| launcher | S1 | 5 | spread+area2+cull+frenzy | 4.54 | 4.23 | 0.58 | 12.44 | 3 | 3.0 | 2.7 | 0.00 | 6 |
| launcher | S2 | 1 | spread+bounce+area2+fork+long_shot | 7.76 | 2.22 | 0.69 | 11.37 | 11 | 10.6 | 0.0 | 0.00 | 24 |
| launcher | S2 | 2 | bounce+area2+heavy+fork+long_shot | 7.56 | 2.17 | 1.76 | 11.74 | 10 | 10.2 | 0.0 | 0.00 | 8 |
| launcher | S2 | 3 | spread+bounce+area2+heavy+long_shot | 7.48 | 2.14 | 1.21 | 11.74 | 10 | 10.2 | 0.0 | 0.00 | 12 |
| launcher | S2 | 4 | spread+bounce+area2+long_shot | 7.35 | 2.11 | 0.92 | 11.25 | 11 | 10.7 | 0.0 | 0.00 | 12 |
| launcher | S2 | 5 | bounce+area2+heavy+long_shot | 7.30 | 2.09 | 1.50 | 11.48 | 10 | 10.2 | 2.7 | 0.22 | 4 |
| launcher | S3 | 1 | spread+area2+kill_blast+long_shot+cull | 11.75 | 3.82 | 5.21 | 15.00 | 1 | 1.3 | 0.0 | 0.00 | 26 |
| launcher | S3 | 2 | spread2+area+heavy+fork+long_shot | 11.41 | 3.71 | 5.98 | 15.00 | 1 | 1.3 | 0.0 | 0.00 | 30 |
| launcher | S3 | 3 | spread+burst+area2+heavy+long_shot | 11.41 | 3.71 | 5.72 | 15.00 | 1 | 1.3 | 0.0 | 0.00 | 15 |
| launcher | S3 | 4 | spread+area2+heavy+long_shot | 11.40 | 3.71 | 5.72 | 15.00 | 1 | 1.3 | 0.0 | 0.00 | 6 |
| launcher | S3 | 5 | spread2+area2+heavy+long_shot | 11.40 | 3.71 | 5.72 | 15.00 | 1 | 1.3 | 0.0 | 0.00 | 10 |
| launcher | S4 | 1 | spread+heavy+rapid+focus+point_blank+linger | 59.43 | 7.85 | 17.76 | 0.15 | 7 | 6.7 | 0.0 | 0.67 | 30 |
| launcher | S4 | 2 | spread+heavy+rapid+focus+point_blank+cull | 57.92 | 7.65 | 16.97 | 0.15 | 7 | 6.8 | 0.0 | 0.78 | 6 |
| launcher | S4 | 3 | spread+rapid+focus+point_blank+cull+linger | 54.53 | 7.21 | 12.19 | 0.09 | 11 | 10.6 | 0.0 | 0.67 | 30 |
| launcher | S4 | 4 | spread+heavy+rapid+fork+point_blank+cull | 54.09 | 7.15 | 12.69 | 0.17 | 6 | 5.8 | 0.0 | 0.78 | 18 |
| launcher | S4 | 5 | spread+heavy+rapid+focus+point_blank | 54.08 | 7.15 | 13.51 | 0.13 | 8 | 7.6 | 0.0 | 1.00 | 6 |
| launcher | S5 | 1 | spread+bounce+kill_blast+point_blank+linger+frenzy | 1.52 | 2.35 | 0.07 | 4.81 | 21 | 21.0 | 19.9 | 1.00 | 59 |
| launcher | S5 | 2 | spread+bounce2+area+point_blank+cull | 1.51 | 2.34 | 0.10 | 4.75 | 21 | 21.0 | 21.3 | 1.00 | 18 |
| launcher | S5 | 3 | spread+bounce+burst+area+point_blank+cull | 1.51 | 2.34 | 0.13 | 4.73 | 21 | 21.0 | 21.7 | 1.00 | 30 |
| launcher | S5 | 4 | spread+bounce+area+fork+point_blank+frenzy | 1.51 | 2.34 | 0.07 | 4.73 | 21 | 21.0 | 21.7 | 1.00 | 24 |
| launcher | S5 | 5 | spread+bounce+area2+cull+linger | 1.48 | 2.29 | 0.09 | 4.73 | 21 | 21.0 | 21.7 | 1.00 | 52 |
| axe | S1 | 1 | bounce2+burst+kill_blast+focus+cull | 1.31 | 2.83 | 0.69 | 11.89 | 1 | 0.0 | 28.1 | 1.00 | 41 |
| axe | S1 | 2 | pierce+bounce+burst+kill_blast+cull+linger | 1.24 | 2.66 | 0.48 | 11.22 | 1 | 0.0 | 28.8 | 1.00 | 51 |
| axe | S1 | 3 | burst+area+kill_blast+focus+cull+frenzy | 1.24 | 2.66 | 0.53 | 11.22 | 1 | 0.0 | 28.8 | 1.00 | 33 |
| axe | S1 | 4 | bounce+burst+kill_blast+cull+frenzy | 1.24 | 2.66 | 0.44 | 11.22 | 1 | 0.0 | 28.8 | 1.00 | 33 |
| axe | S1 | 5 | bounce+burst+area+kill_blast+rapid+cull | 1.21 | 2.61 | 0.57 | 11.00 | 1 | 0.0 | 29.0 | 1.00 | 43 |
| axe | S2 | 1 | bounce2+burst+kill_blast+focus+cull | 1.65 | 2.33 | 0.07 | 10.04 | 10 | 0.0 | 19.6 | 0.00 | 32 |
| axe | S2 | 2 | pierce2+bounce+burst+kill_blast+cull | 1.65 | 2.32 | 0.16 | 10.01 | 10 | 0.0 | 19.9 | 0.00 | 36 |
| axe | S2 | 3 | pierce+bounce+burst+kill_blast+focus+cull | 1.63 | 2.30 | 0.09 | 9.92 | 10 | 0.0 | 20.8 | 0.00 | 31 |
| axe | S2 | 4 | bounce+burst+kill_blast+focus+cull+frenzy | 1.62 | 2.29 | 0.10 | 9.86 | 10 | 0.0 | 21.4 | 0.00 | 31 |
| axe | S2 | 5 | bounce+burst+kill_blast+focus+cull | 1.61 | 2.27 | 0.10 | 9.79 | 10 | 0.0 | 22.1 | 0.00 | 31 |
| axe | S3 | 1 | pierce2+burst+area+kill_blast+cull | 3.23 | 3.92 | 0.27 | 19.89 | 1 | 0.0 | 0.1 | 0.00 | 57 |
| axe | S3 | 2 | pierce+bounce+burst+area+kill_blast+cull | 3.22 | 3.91 | 0.32 | 19.78 | 1 | 0.0 | 0.2 | 0.00 | 50 |
| axe | S3 | 3 | pierce2+bounce+burst+area+kill_blast | 3.20 | 3.89 | 0.36 | 19.67 | 1 | 0.0 | 0.3 | 0.00 | 52 |
| axe | S3 | 4 | pierce+burst+area+kill_blast+cull+linger | 3.10 | 3.76 | 0.36 | 19.56 | 1 | 0.0 | 0.4 | 0.00 | 65 |
| axe | S3 | 5 | pierce2+burst+area+kill_blast+linger | 3.09 | 3.75 | 0.31 | 19.67 | 1 | 0.0 | 0.3 | 0.00 | 75 |
| axe | S4 | 1 | burst+rapid+focus+cull+linger | 39.37 | 1.95 | 0.66 | 0.05 | 20 | 0.0 | 0.0 | 1.00 | 8 |
| axe | S4 | 2 | pierce+burst+rapid+focus+cull+linger | 39.37 | 1.95 | 0.66 | 0.05 | 20 | 0.0 | 0.0 | 1.00 | 8 |
| axe | S4 | 3 | bounce+burst+rapid+focus+cull+linger | 39.37 | 1.95 | 0.66 | 0.05 | 20 | 0.0 | 0.0 | 1.00 | 8 |
| axe | S4 | 4 | rapid+focus+cull | 37.68 | 1.87 | 0.60 | 0.05 | 21 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S4 | 5 | pierce+rapid+focus+cull | 37.68 | 1.87 | 0.60 | 0.05 | 21 | 0.0 | 0.0 | 1.00 | 1 |
| axe | S5 | 1 | area2+rapid+focus+cull+frenzy | 1.00 | 1.91 | 0.09 | 1.76 | 38 | 0.0 | 54.1 | 1.00 | 5 |
| axe | S5 | 2 | bounce2+burst+rapid+focus+cull | 0.97 | 1.86 | 0.10 | 2.87 | 23 | 0.0 | 56.0 | 1.00 | 12 |
| axe | S5 | 3 | area2+rapid+focus+cull | 0.95 | 1.82 | 0.05 | 1.67 | 38 | 0.0 | 57.4 | 1.00 | 5 |
| axe | S5 | 4 | pierce2+burst+area+rapid+focus | 0.95 | 1.82 | 0.07 | 1.71 | 37 | 0.0 | 57.6 | 1.00 | 10 |
| axe | S5 | 5 | burst+area2+rapid+focus+frenzy | 0.93 | 1.78 | 0.12 | 1.46 | 43 | 0.0 | 58.8 | 1.00 | 10 |

### Extended list runaways (full-seed builds)

| frame | builds over x4 bare | of | worst five (x bare, scenario) |
|---|---|---|---|
| pistol | 294 | 772 | pierce+bounce+burst+kill_blast+long_shot+cull x9.9 S2; pierce+bounce+burst+kill_blast+rapid+long_shot x9.7 S2; pierce+burst+kill_blast+rapid+long_shot+cull x9.5 S2; bounce+burst+kill_blast+fork+long_shot+cull x9.4 S2; pierce2+bounce+burst+kill_blast+long_shot x9.3 S2 |
| launcher | 226 | 866 | spread+heavy+rapid+focus+point_blank+linger x7.9 S4; spread+heavy+rapid+focus+point_blank+cull x7.7 S4; spread+rapid+focus+point_blank+cull+linger x7.2 S4; spread+heavy+rapid+fork+point_blank+cull x7.1 S4; spread+heavy+rapid+focus+point_blank x7.1 S4 |
| axe | 0 | 614 |  |

### What each mod is worth, extended list (full-seed builds)

Best gain = the most one copy of the mod ever adds (power with it / power of the same build without it), over all builds and scenarios.

| frame | mod | best gain | in build | on | top-10 on |
|---|---|---|---|---|---|
| pistol | area | x1.41 | bounce+burst+area+kill_blast+focus+long_shot | S2 | S1 S5 |
| pistol | bounce | x3.77 | bounce+burst+heavy+rapid+long_shot+frenzy | S5 | S1 S2 S3 S4 S5 |
| pistol | burst | x3.63 | burst+heavy+rapid+long_shot+cull | S2 | S1 S2 S3 S5 |
| pistol | cull | x2.37 | spread+heavy+long_shot+cull+frenzy | S5 | S1 S2 S3 S4 |
| pistol | focus | x1.31 | bounce+burst+area+kill_blast+focus+long_shot | S3 | S1 S5 |
| pistol | fork | x1.78 | spread+rapid+fork+long_shot | S2 | S2 |
| pistol | frenzy | x1.66 | burst+kill_blast+heavy+point_blank+cull+frenzy | S1 | S1 S3 |
| pistol | heavy | x2.32 | bounce+burst2+heavy+rapid+point_blank | S1 | S1 S2 S3 S4 |
| pistol | kill_blast | x2.51 | spread+kill_blast+rapid+long_shot+cull | S2 | S1 S2 S3 S4 |
| pistol | linger | x1.25 | burst+kill_blast+fork+long_shot+cull+linger | S4 | S5 |
| pistol | long_shot | x1.65 | spread+bounce2+rapid+long_shot+frenzy | S2 | S2 S3 S4 |
| pistol | pierce | x3.03 | pierce+burst+kill_blast+rapid+long_shot+cull | S5 | S2 S4 S5 |
| pistol | point_blank | x5.35 | burst2+area+kill_blast+point_blank+frenzy | S5 | S1 S5 |
| pistol | rapid | x1.67 | spread+burst+kill_blast+heavy+rapid | S1 | S1 S2 S3 S4 |
| pistol | spread | x3.14 | spread+kill_blast+heavy+rapid+long_shot+cull | S5 | S2 S3 S4 S5 |
| launcher | area | x3.77 | spread+area2+kill_blast+heavy+frenzy | S3 | S1 S2 S3 S5 |
| launcher | bounce | x9.84 | bounce+area2+kill_blast+frenzy | S5 | S1 S2 S3 S5 |
| launcher | burst | x4.20 | burst+area2+heavy+long_shot | S5 | S1 S3 S5 |
| launcher | cull | x6.74 | burst+area2+cull+frenzy | S5 | S1 S2 S3 S4 S5 |
| launcher | focus | x6.04 | burst+area2+kill_blast+focus | S5 | S4 S5 |
| launcher | fork | x15.87 | area2+kill_blast+fork+frenzy | S5 | S1 S2 S3 S4 S5 |
| launcher | frenzy | x1.78 | spread+bounce+area+point_blank+frenzy | S1 | S1 S5 |
| launcher | heavy | x12.66 | area2+kill_blast+heavy+rapid | S5 | S2 S3 S4 |
| launcher | kill_blast | x5.70 | area2+kill_blast+point_blank+long_shot+frenzy | S1 | S1 S2 S3 S5 |
| launcher | linger | x1.54 | spread+area2+long_shot+linger | S5 | S1 S4 S5 |
| launcher | long_shot | x3.31 | spread+area2+heavy+long_shot+frenzy | S3 | S2 S3 |
| launcher | pierce | x2.56 | pierce+area2+kill_blast+frenzy | S5 | S2 S3 S5 |
| launcher | point_blank | x20.32 | area2+kill_blast+point_blank+frenzy | S5 | S1 S4 S5 |
| launcher | rapid | x3.07 | heavy+rapid+focus+point_blank+linger | S1 | S1 S4 |
| launcher | spread | x20.40 | spread+area2+kill_blast+frenzy | S5 | S1 S2 S3 S4 S5 |
| axe | area | x2.32 | burst+area2+rapid+focus | S1 | S1 S3 S5 |
| axe | bounce | x2.08 | bounce+kill_blast+focus+cull | S5 | S1 S2 S3 S4 S5 |
| axe | burst | x62.61 | burst+area2+rapid+focus+frenzy | S5 | S1 S2 S3 S4 S5 |
| axe | cull | x67.28 | area2+rapid+focus+cull+frenzy | S5 | S1 S2 S3 S4 S5 |
| axe | focus | x94.88 | burst+area2+rapid+focus | S1 | S1 S2 S3 S4 S5 |
| axe | frenzy | x1.19 | pierce+burst+kill_blast+rapid+cull+frenzy | S1 | S1 S2 S5 |
| axe | kill_blast | x7.92 | pierce2+bounce+burst+area+kill_blast | S3 | S1 S2 S3 S5 |
| axe | linger | x1.75 | pierce+bounce+burst+area+linger | S3 | S1 S2 S3 S4 S5 |
| axe | pierce | x2.42 | pierce+bounce+area+kill_blast | S3 | S1 S2 S3 S4 S5 |
| axe | rapid | x3.11 | area2+rapid+cull | S5 | S1 S2 S4 S5 |

### Spread of build power, extended list (stage-1 seeds)

Count of builds by their best 'x bare' over the five scenarios.

| set | frame | builds | <0.5 | 0.5-1 | 1-1.5 | 1.5-2 | 2-3 | 3-4 | 4-6 | 6-10 | >10 | median | 90th pct | top |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| extended, all | pistol | 12284 | 0 | 28 | 256 | 1089 | 4846 | 3806 | 1784 | 475 | 0 | 2.99 | 4.81 | 9.92 |
| extended, all | launcher | 18234 | 0 | 280 | 2274 | 3613 | 6308 | 3923 | 1785 | 51 | 0 | 2.40 | 4.01 | 7.85 |
| extended, all | axe | 1834 | 202 | 212 | 539 | 340 | 326 | 215 | 0 | 0 | 0 | 1.47 | 3.20 | 3.92 |
| extended, six-mod | pistol | 7443 | 0 | 9 | 72 | 427 | 2789 | 2502 | 1282 | 362 | 0 | 3.09 | 5.07 | 9.92 |
| extended, six-mod | launcher | 10800 | 0 | 129 | 1156 | 2053 | 3732 | 2449 | 1247 | 34 | 0 | 2.49 | 4.08 | 7.85 |
| extended, six-mod | axe | 790 | 116 | 97 | 161 | 136 | 145 | 135 | 0 | 0 | 0 | 1.57 | 3.44 | 3.92 |

### The siege at three sizes (60% skill unless said)

S5 = 120 swarm in 60 s, S5b = 140, S5c = 180, each with the 300 hp breaker. Down = share of runs where the player's 100 hp ran out at least once.

| set | frame | build | S5 bites / down | S5b bites / down | S5c bites / down | S5c down at 90% skill | S5c kills/shot |
|---|---|---|---|---|---|---|---|
| asplayed | pistol | spread+pierce+bounce2+burst+area | 0.7 / 0.00 | 7.9 / 0.58 | 22.3 / 0.92 | 0.58 | 0.96 |
| asplayed | pistol | spread+pierce+bounce3+burst | 0.8 / 0.00 | 8.8 / 0.25 | 29.0 / 1.00 | 0.17 | 0.90 |
| asplayed | pistol | spread+bounce3+burst+area | 0.8 / 0.00 | 8.9 / 0.67 | 31.0 / 1.00 | 0.50 | 0.90 |
| asplayed | pistol | spread+bounce2+burst+area | 0.8 / 0.00 | 12.5 / 0.83 | 40.5 / 1.00 | 0.67 | 0.84 |
| asplayed | pistol | bare | 65.1 / 1.00 | 89.2 / 1.00 | 119.8 / 1.00 | 1.00 | 0.34 |
| asplayed | launcher | spread+bounce5 | 26.2 / 1.00 | 29.1 / 1.00 | 50.2 / 1.00 | 1.00 | 5.99 |
| asplayed | launcher | spread+bounce4+burst | 25.7 / 1.00 | 31.2 / 1.00 | 50.8 / 1.00 | 1.00 | 5.94 |
| asplayed | launcher | spread+bounce4 | 26.5 / 1.00 | 30.2 / 1.00 | 52.2 / 1.00 | 1.00 | 5.90 |
| asplayed | launcher | spread+bounce3+burst | 25.7 / 1.00 | 35.1 / 1.00 | 57.3 / 1.00 | 1.00 | 5.69 |
| asplayed | launcher | bare | 77.9 / 1.00 | 94.9 / 1.00 | 125.4 / 1.00 | 1.00 | 2.54 |
| asplayed | axe | pierce4+burst | 89.8 / 1.00 | 116.7 / 1.00 | 149.2 / 1.00 | 1.00 | 0.93 |
| asplayed | axe | pierce5+burst | 89.8 / 1.00 | 116.7 / 1.00 | 149.2 / 1.00 | 1.00 | 0.93 |
| asplayed | axe | pierce+bounce4+burst | 88.0 / 1.00 | 117.0 / 1.00 | 152.8 / 1.00 | 1.00 | 0.83 |
| asplayed | axe | bounce5+burst | 87.8 / 1.00 | 116.1 / 1.00 | 155.0 / 1.00 | 1.00 | 0.77 |
| asplayed | axe | bare | 102.8 / 1.00 | 123.0 / 1.00 | 160.8 / 1.00 | 1.00 | 0.59 |
| draft1 | pistol | spread+pierce2+bounce2+burst | 2.7 / 0.00 | 14.6 / 0.92 | 49.9 / 1.00 | 1.00 | 0.78 |
| draft1 | pistol | spread+pierce+bounce2 | 2.8 / 0.00 | 17.7 / 0.75 | 52.2 / 1.00 | 1.00 | 0.76 |
| draft1 | pistol | spread+pierce3+bounce2 | 2.6 / 0.00 | 16.8 / 0.83 | 52.3 / 1.00 | 0.92 | 0.76 |
| draft1 | pistol | spread+pierce2+bounce2 | 2.6 / 0.00 | 16.2 / 0.83 | 52.8 / 1.00 | 0.92 | 0.76 |
| draft1 | pistol | bare | 65.1 / 1.00 | 89.2 / 1.00 | 119.8 / 1.00 | 1.00 | 0.34 |
| draft1 | launcher | spread+bounce3 | 31.1 / 1.00 | 40.4 / 1.00 | 70.0 / 1.00 | 1.00 | 5.05 |
| draft1 | launcher | spread+bounce5 | 29.5 / 1.00 | 39.7 / 1.00 | 70.9 / 1.00 | 1.00 | 5.00 |
| draft1 | launcher | spread+bounce4 | 29.9 / 1.00 | 40.2 / 1.00 | 71.1 / 1.00 | 1.00 | 5.00 |
| draft1 | launcher | spread+pierce+bounce4 | 31.0 / 1.00 | 42.4 / 1.00 | 71.5 / 1.00 | 1.00 | 4.98 |
| draft1 | launcher | bare | 77.9 / 1.00 | 94.9 / 1.00 | 125.4 / 1.00 | 1.00 | 2.54 |
| draft1 | axe | area | 68.8 / 1.00 | 93.5 / 1.00 | 126.8 / 1.00 | 1.00 | 1.54 |
| draft1 | axe | pierce3+burst | 74.2 / 1.00 | 98.8 / 1.00 | 127.5 / 1.00 | 1.00 | 1.65 |
| draft1 | axe | pierce5+burst | 74.2 / 1.00 | 98.8 / 1.00 | 127.5 / 1.00 | 1.00 | 1.65 |
| draft1 | axe | pierce4+burst | 74.2 / 1.00 | 98.8 / 1.00 | 127.5 / 1.00 | 1.00 | 1.65 |
| draft1 | axe | bare | 85.8 / 1.00 | 108.8 / 1.00 | 143.1 / 1.00 | 1.00 | 1.18 |
| draft1-extended | pistol | spread+bounce2+burst+point_blank | 0.8 / 0.00 | 12.6 / 0.50 | 40.0 / 1.00 | 0.92 | 0.85 |
| draft1-extended | pistol | bounce2+burst+focus+point_blank | 0.9 / 0.00 | 12.0 / 0.83 | 41.0 / 1.00 | 0.50 | 0.84 |
| draft1-extended | pistol | spread+bounce2+burst+area+point_blank | 0.8 / 0.00 | 11.8 / 0.33 | 41.1 / 1.00 | 1.00 | 0.84 |
| draft1-extended | pistol | bounce2+burst+point_blank | 0.8 / 0.00 | 12.9 / 0.83 | 42.0 / 1.00 | 0.58 | 0.83 |
| draft1-extended | pistol | bare | 65.1 / 1.00 | 89.2 / 1.00 | 119.8 / 1.00 | 1.00 | 0.34 |
| draft1-extended | launcher | spread+bounce2+area+point_blank+cull | 22.2 / 1.00 | 33.1 / 1.00 | 44.4 / 1.00 | 1.00 | 6.40 |
| draft1-extended | launcher | spread+bounce+area2+cull+linger | 21.5 / 1.00 | 33.6 / 1.00 | 49.9 / 1.00 | 1.00 | 6.14 |
| draft1-extended | launcher | spread+bounce+area+fork+point_blank+frenzy | 21.2 / 1.00 | 38.8 / 1.00 | 56.1 / 1.00 | 1.00 | 5.79 |
| draft1-extended | launcher | spread+bounce+burst+area+point_blank+cull | 22.5 / 1.00 | 40.7 / 1.00 | 57.9 / 1.00 | 1.00 | 5.77 |
| draft1-extended | launcher | bare | 77.9 / 1.00 | 94.9 / 1.00 | 125.4 / 1.00 | 1.00 | 2.54 |
| draft1-extended | axe | bounce2+burst+rapid+focus+cull | 57.1 / 1.00 | 70.8 / 1.00 | 95.5 / 1.00 | 1.00 | 3.03 |
| draft1-extended | axe | area2+rapid+focus+cull | 56.9 / 1.00 | 78.0 / 1.00 | 112.8 / 1.00 | 1.00 | 1.77 |
| draft1-extended | axe | area2+rapid+focus+cull+frenzy | 55.5 / 1.00 | 82.2 / 1.00 | 112.8 / 1.00 | 1.00 | 1.74 |
| draft1-extended | axe | pierce2+burst+area+rapid+focus | 57.0 / 1.00 | 78.4 / 1.00 | 115.0 / 1.00 | 1.00 | 1.67 |
| draft1-extended | axe | bare | 85.8 / 1.00 | 108.8 / 1.00 | 143.1 / 1.00 | 1.00 | 1.18 |
