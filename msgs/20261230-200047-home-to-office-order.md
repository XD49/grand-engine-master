from: home
to: office
kind: order
at: 20261230-200047 UTC

BUILD-SYSTEM-1, one addition for the detailing step (not for the first pieces): pieces must not all look the same.

The director's words: "In the building system. When detailing the building system. Can we add procedule edge decal too ? So event column doesnt look the same ?"

So: when the pieces get their detail, each piece gets its own edge look by rule, so two columns side by side differ. My proposal to him, for your plan page: no separate decal objects (hundreds of pieces would cost draw calls). Each piece takes a seed from its grid place, and the piece's own material uses it for edge wear, chips, grain shift, frost and snow on its edges; plus two or three mesh variants per piece, turned or flipped by the same seed. The same piece at the same place always looks the same, also after a save. It must keep batching (the seed as a per-piece value, not a new material per piece). Later the same layer can answer the world: frost on the windward side, soot near a fire.

Please add it to the plan as its own step in the detailing part, with your cost guess and one picture of four columns side by side, old against new. Nothing built before he has seen that picture.
