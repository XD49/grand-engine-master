# Pacing "Middle": research that eats parts, 1.5× slower from tier 2 (Coder spec, for home)
office-Systems, 2026-12-03. **DECIDED by the director:** of-sys-pacing = **Middle**. The director's note: "make research use resource.. and make it slower because it is the player job to make the factory more efficient."
**Numbers are PROPOSED** until bot runs check them. Tags: **[BUILD]** = code; **[NUMBER]** = a knob or CSV value only.

---

## 1. What research eats today (from the build)
- **Parts plus embers, all paid up front.** When a research starts, its whole part list is taken at once (`Tech.Research`, Progress.cs ~160). The lab's stock pays first, then what the Master carries. Embers are paid at the start too.
- **The part list** comes from techs.csv `parts` (it overrides the old `ColParts` in code):

| Column | Parts (today) | Embers | Time (s) |
|---|---|---|---|
| 0 | 1–2 gear + 10–20 iron bar + 0–10 copper bar | 0 | 60 |
| 1 | 6–15 gear + 40–45 iron bar + 22–25 copper bar | 0–1 | 150–180 |
| 2 | 30 gear + 60 iron bar (+ 6 circuit) | 4 | 300 |
| 3 | 20 circuit + 30 gear | 6 | 400 |
| 4 | 8 circuit + 4 cut aurite | 8 | 150 |
| 5 | 3 lens + 6 circuit | 15 | 240 |

- **Labs** (`Lab`): each working lab adds `LabBoost` research speed (0.5, or 0.75 after Lab speed I), up to `lab_cap` 4 labs. Inserters feed labs parts, and labs hold the stock that research pays from.
- **The gap against the director's note:** paying everything up front means a big factory buys a research in one go and then sits idle while it runs. Research speed comes from labs, not from how well the factory flows.

## 2. The change: research eats parts as it runs [BUILD]
- **Doses.** Split each research's part list into `research_doses` equal doses. Round each part up per dose, so 20 circuits in 5 doses is 4 a dose.
  - Dose 1 is taken at the start, with the embers (as today).
  - Dose *k* is taken when progress reaches (*k*−1)/`research_doses`.
- **Waiting.** If the next dose isn't in the labs or the Master's hands, research **pauses** at that point. The research bar shows the missing part, for example "Waiting for parts: 4 coil" (use GM's screen names). It restarts by itself when the parts arrive.
- **Labs pay first, then hands**, the same as today.
- **The queue:** a queued research can start once dose 1 and the embers are there, not the whole list. It's friendlier at the start, stricter in the middle.
- **Cancel:** doses already taken are spent. The rest isn't taken.
- **Telemetry:**
  - `research_wait` (id, seconds paused, missing part), logged when each pause ends;
  - `research_dose` (id, k).
- **Bot:** the bot already keeps parts for its wishlist (`bot_research_window`). It now needs to keep the next dose in a lab, not the whole list.
- **Why:** a factory that can't keep up stalls its research, and a smooth factory keeps research flowing. That's the director's "the player's job is to make the factory more efficient", like science packs in Factorio.

## 3. Slower from tier 2 on [BUILD] + [NUMBER]
- **[BUILD]:** in `Tech.ResearchTime` and the part cost, multiply by the "late" knobs for any tech with `col ≥ research_late_from_col`. The global `research_time` and `research_cost` knobs still apply on top (they stay 1).
  - time = csv time × `research_time` × (col ≥ from ? `research_time_late` : 1)
  - parts = ceil(csv parts × `research_cost` × (col ≥ from ? `research_cost_late` : 1))
- **[NUMBER], new knobs:**

| Knob | Default | What it does |
|---|---|---|
| `research_doses` | 5 | Doses a research's parts are split into (1 = today's up-front pay) |
| `research_late_from_col` | 3 | First column the late multipliers hit (column 3 = tier 2) |
| `research_time_late` | **1.5** | Research time × this from that column on (the Middle card) |
| `research_cost_late` | **1.25** | Part cost × this from that column on, so the factory must make more |

- **The cost is 1.25, not 1.5,** because doses already make the factory the limit. Time 1.5 and cost 1.5 together would slow it twice over, closer to "Slow". The bot tunes it (§5).
- **techs.csv stays as the base values.** The multipliers do the rest, so the tier 3 spec (§6) and tier 4 plan (§3) numbers don't change.

**What it comes to (base → Middle):**

| Column | Time (s) | Parts |
|---|---|---|
| 3 | 400 → **600** | 20 circuit + 30 gear → **25 + 38** |
| 4 | 150 → **225** | 8 circuit + 4 cut aurite → **10 + 5** |
| 5 | 240 → **360** | 3 lens + 6 circuit → **4 + 8** |
| 6 (tier 3) | 300 → **450** | 20 steel bar + 20 circuit + 4 lens → **25 + 25 + 5** |
| 7 | 400 → **600** | 10 tempered steel + 6 steel plate → **13 + 8** |
| 8 | 300 → **450** | 3 heat core + 6 lens → **4 + 8** |
| 9–11 (tier 4) | 300 / 400 / 300 → **450 / 600 / 450** | ×1.25, rounded up |
| Hot casting (col 3) | 400 → **600** | 20 circuit + 30 gear → **25 + 38** |

Columns 0–2 (tier 1) are unchanged, so the first hour keeps its pace.

## 4. Targets [NUMBER]
- **tiers.csv `target_min`:**
  - tier 1: 30, unchanged;
  - tier 2: 105, unchanged;
  - tier 3: **140** (the tier 3 spec §7 said 125; this replaces it);
  - tier 4: **215** (was 330).
- **`tier_pry_min`:** stays `0,0,330` until tier 4 content is built, then `0,0,0` (tier 4 plan §4).
- **Content end:** ~280–300 min after tier 4 (Middle). More tiers come later (see card of-sys-tier4-trains).
- **The call-downs** follow the Middle column (call-down doc §3b).

## 5. Bot check (fold into the P3 re-run when this lands)
| # | Line | Pass | Fail → who |
|---|---|---|---|
| M-1 | Tier 3 minute | 130–150 | out of band → Systems (`research_time_late`, `research_cost_late`) |
| M-2 | Tier 4 minute (once built) | 200–230 | Systems |
| M-3 | New thing every | ≤ 8 min in 60–220 (research, building, threat step or gift) | Systems |
| M-4 | Waiting for parts | 10–35% of research time in hours 2–3: the factory matters, but research doesn't starve | < 10% → raise `research_cost_late`; > 35% → lower it |
| M-5 | Tier 1 unchanged | tier 1 within ±3 min of today | Coder (the late multiplier leaked into columns 0–2) |

- **The P3 checklist's tier 3 band (P3-2, 115–135) moves to 130–150** if this lands in the same build. Its "G-slow" run is replaced by this.
