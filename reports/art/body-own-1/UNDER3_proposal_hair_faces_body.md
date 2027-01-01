# UNDER-3 proposal: hair, faces, body shape (Art, 2027-01-01)

Picture: `reports/art/body-own-1/UNDER3_f_hair_proposal.jpg`. This is a proposal; nothing here is built for the game yet.

## (a) Hair: modelled pieces that swap on one head

**Weak points first**
- The pieces are script-built shape blocks. They show the size, silhouette and cost of each style; they are not the final look.
- Seen close, they still read a little like helmets.
- The hairline is a hard mesh edge. Real hair needs a soft, broken edge.
- The beard edge is ragged and patchy.
- The strand texture is procedural. On blond and grey it reads as a wavy pattern.

**What the picture shows**
The same UNDER-3 head (858 tris) with each piece, then one piece in five tints.

| Piece | Extra tris | Notes |
|---|---|---|
| crew cut | 300 | thin shell, the default "shaved for the suit" look |
| side part | 650 | combed over, volume on top |
| slick back | 500 | flat top, fuller at the back |
| messy medium | 900 | clumps, fringe on the forehead, covers the top of the ears |
| long, tied | 588 | slick back + ponytail tube + band; the ponytail needs 2 extra bones or a spring script on the head bone (Coder) |
| beard | 606 | separate piece, can sit under any hair; over budget (aim 350) |

- Tints use one grey hair texture times a colour, the same method as the suit. The five tints are black, dark brown, light brown, blond and grey.
- Every piece is skinned to the head bone only, so it cannot clip the collar. The long piece is the exception.

**To make the real set** (my estimate: about 1.5–2 days for 5 hair pieces + 1 beard)
- Shape each piece by hand from these blocks: big clumps and a parting.
- Add one ring of alpha hair cards along the hairline and the beard edge (about +60–100 tris each). This is what removes the helmet edge.
- Paint one 256 px hair strip texture, grey, with alpha.
- Budget: 300–900 tris per piece. A 4-player co-op crowd is still far under any limit.

## (b) Faces: how many CC0 skins and head shapes

**Licence**
- MakeHuman `LICENSE.md`, section C: the bundled assets (base mesh, targets, modifiers, textures) are "released under CC0 1.0 Universal".
- The program code is AGPL. We take none of it: we only read the data files.
- I will log each skin file in the source log when it is used.

**Skins available** (MakeHuman 1.1 asset server, `download.tuxfamily.org/makehuman/assets/1.1/base/skins/textures/`)
There are 20 plain diffuse skins, plus 2 "special_suit" files I would skip.

| | male | female |
|---|---|---|
| young, light | 3 variants | 3 variants |
| middle-aged, light | 2 variants (we use one now) | 2 variants |
| old, light | 2 variants | 2 variants |
| young, dark | 1 | 1 |
| middle-aged, dark | 1 | 1 |
| old, dark | 1 | 1 |

- There is no East Asian or South Asian skin in this set. For those we would tint a light skin or find another CC0 source.
- Each face costs one 512 px head texture (about 170 KB in the game) and no extra mesh.
- The painter already moves any hm08 skin onto our head.

**Head shapes**
- The hm08 targets are CC0 too: age, weight, muscle, and the African/Asian/Caucasian face blends, plus nose, jaw, cheek, brow and ear sliders.
- Our head builder fits head C onto the MakeHuman head. So a new head shape is a new set of slider values, run through the same script, and gives a new 858-tri head.
- Realistic offer: **6 male + 6 female heads × their matching skins**, so 12 faces.
- The female heads need the female body in (c), because the neck and collar must fit.

**Cost:** about 0.5 day for the first 6 faces once the method is final, then about 1 hour per extra face.

## (c) Body shape when every garment must fit every shape: my frank view

Every body option multiplies the work on every future garment. So the number of body shapes is the most expensive decision on this page.

| Option | Tris | Textures | Work per future garment | Risk |
|---|---|---|---|---|
| **1. Bone-scale sliders** (height, shoulder width, arm/leg length, about ±6%) | 0 | 0 | 0: garments follow the bones | clipping at the extremes; fat/thin is not possible |
| **2. Blend shapes** (heavier, leaner; 2 at most) | 0 | 0 | +0.5 day per garment: a script copies the body's shape onto the garment, then I fix the clips | thick layers (coat over armour) fight at the extremes |
| **3. Second build: a female body** | same as male | its own | +30–40% per garment: the builders are scripts, so a garment is re-run on the second body, not modelled twice | must be decided before the wardrobe grows |

**My position**
- Now: option 1 only. Height and shoulders give each co-op player a different outline for free.
- Before the wardrobe grows past the under-suit and the first coat: decide on option 3 (a female body) yes or no. Later it costs a re-run of every garment.
- Option 2 only if the director wants heavy or lean bodies. I would cap it at one "heavier" shape.
- The Lead's guess (bone sliders + a few blend shapes, or two builds at most) matches this. I would add: two builds rather than many blend shapes.

**Who does what:** the bone scale is read in Unity (Coder). The skeleton stays the frozen Mixamo rig: scaling bones adds no bones.
