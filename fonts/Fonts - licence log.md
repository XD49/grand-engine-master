# Fonts: licence log (UI Designer)

The director approved these fonts on 2026-12-02 (relayed by the Office Lead). Downloaded the same day from Google's official `google/fonts` GitHub repo only. All of them use the **SIL Open Font License 1.1**: free to bundle and embed in a sold game. The licence text must ship with the font files, and a font may not be sold on its own. Each folder holds its `OFL.txt`.

| Font | Use | File | Source URL | Licence | SHA-256 |
|---|---|---|---|---|---|
| Barlow Condensed Regular (400) | text | `fonts/BarlowCondensed/BarlowCondensed-Regular.ttf` | https://raw.githubusercontent.com/google/fonts/main/ofl/barlowcondensed/BarlowCondensed-Regular.ttf | OFL 1.1, © 2017 The Barlow Project Authors | 583cec5d…d5f996 |
| Barlow Condensed SemiBold (600) | text, labels | `fonts/BarlowCondensed/BarlowCondensed-SemiBold.ttf` | …/ofl/barlowcondensed/BarlowCondensed-SemiBold.ttf | same | 7b619d14…99d2d9 |
| Barlow Condensed Bold (700) | numbers, counts | `fonts/BarlowCondensed/BarlowCondensed-Bold.ttf` | …/ofl/barlowcondensed/BarlowCondensed-Bold.ttf | same | e476562e…5b65 |
| Big Shoulders Display, variable (weights 100-900; use **Black = 900**) | L0 moment words | `fonts/BigShouldersDisplay/BigShouldersDisplay[wght].ttf` | https://raw.githubusercontent.com/google/fonts/main/ofl/bigshouldersdisplay/BigShouldersDisplay%5Bwght%5D.ttf | OFL 1.1, © 2019 The Big Shoulders Project Authors | 60e208dc…fb720 |
| Big Shoulders Stencil, variable (axes opsz + wght, 100-900) | H2 stencil plate labels (director OK 2026-12-02, relayed by the Office Lead; downloaded 2026-12-03) | `fonts/BigShouldersStencil/BigShouldersStencil[opsz,wght].ttf` | https://raw.githubusercontent.com/google/fonts/main/ofl/bigshouldersstencil/BigShouldersStencil%5Bopsz,wght%5D.ttf | OFL 1.1, © 2019 The Big Shoulders Project Authors | 758ec880…625f0a |

Licence files: `fonts/BarlowCondensed/OFL.txt`, `fonts/BigShouldersDisplay/OFL.txt`, `fonts/BigShouldersStencil/OFL.txt`.

**Note for the Coder:** Google ships Big Shoulders Display and Big Shoulders Stencil only as variable fonts, with no separate Black file. In Unity, either use the variable font at weight 900, or have a static Black instance cut from it (for example with fontTools `varLib.instancer`). Keep the OFL notes with the instance, and give it a new name only if the glyphs change. The fonts are kept out of `GrandEngine/Assets`; the Coder imports them through the Lead.
