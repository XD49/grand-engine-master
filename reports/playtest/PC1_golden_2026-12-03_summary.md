# PC1 golden set, 2026-12-03, night/engine-draft1-unity @ 6640284, default knobs (seed 2)

Bench: A strikes 149, bars 163, first bar 18.27 s; B 1850 out = 3.083/s (steady 3.159); C 325; D 936/936. Run with the fbc9b85 copy of factory_bench.cs (the newer one needs sim-split code and does not compile here).

## bot 20 x10
```
PC1_2026-12-03_16-59_bot20.txt stage=2 shipped=3020 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=11 ships=9 flameouts=2 meltdowns=0 bars_forged=128 sh_short=4 sh_clean=23 sh_perfect=11 sh_over=4 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=1
PC1_2026-12-03_17-03_bot20.txt stage=2 shipped=2820 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=11 ships=8 flameouts=3 meltdowns=0 bars_forged=128 sh_short=6 sh_clean=18 sh_perfect=13 sh_over=6 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=1
PC1_2026-12-03_17-08_bot20.txt stage=2 shipped=4130 quota=6000 research=2 labs=0 engine_level=3 nodes=3 cores=1 burns=13 ships=9 flameouts=4 meltdowns=0 bars_forged=164 sh_short=6 sh_clean=19 sh_perfect=16 sh_over=7 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=1
PC1_2026-12-03_17-12_bot20.txt stage=2 shipped=4820 quota=6000 research=3 labs=0 engine_level=4 nodes=4 cores=2 burns=13 ships=4 flameouts=9 meltdowns=0 bars_forged=167 sh_short=4 sh_clean=24 sh_perfect=19 sh_over=4 built_count=4 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=0
PC1_2026-12-03_17-17_bot20.txt stage=2 shipped=3510 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=10 ships=9 flameouts=1 meltdowns=0 bars_forged=145 sh_short=4 sh_clean=18 sh_perfect=15 sh_over=4 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=0 lost=1 destroyed=1
PC1_2026-12-03_17-21_bot20.txt stage=2 shipped=2710 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=11 ships=8 flameouts=2 meltdowns=1 bars_forged=130 sh_short=2 sh_clean=29 sh_perfect=8 sh_over=6 built_count=5 place_fails=0 teleports=0 integrity=76 first_raid_min=12.0 raids=1 held=0 lost=1 destroyed=2
PC1_2026-12-03_17-26_bot20.txt stage=2 shipped=3660 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=12 ships=10 flameouts=2 meltdowns=0 bars_forged=148 sh_short=4 sh_clean=25 sh_perfect=13 sh_over=4 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=1
PC1_2026-12-03_17-31_bot20.txt stage=2 shipped=2850 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=11 ships=9 flameouts=2 meltdowns=0 bars_forged=128 sh_short=5 sh_clean=22 sh_perfect=10 sh_over=5 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=1 lost=0 destroyed=0
PC1_2026-12-03_17-35_bot20.txt stage=2 shipped=3190 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=12 ships=8 flameouts=4 meltdowns=0 bars_forged=140 sh_short=3 sh_clean=22 sh_perfect=16 sh_over=5 built_count=5 place_fails=0 teleports=0 integrity=100 first_raid_min=12.0 raids=1 held=0 lost=1 destroyed=1
PC1_2026-12-03_17-40_bot20.txt stage=2 shipped=2990 quota=6000 research=3 labs=0 engine_level=3 nodes=3 cores=1 burns=12 ships=8 flameouts=3 meltdowns=1 bars_forged=139 sh_short=7 sh_clean=15 sh_perfect=15 sh_over=8 built_count=5 place_fails=0 teleports=0 integrity=78 first_raid_min=12.0 raids=1 held=0 lost=1 destroyed=0

GOLDEN RANGE (min..max over 10 runs)
  stage: 2..2
  shipped: 2710..4820
  quota: 6000..6000
  research: 2..3
  labs: 0..0
  engine_level: 3..4
  nodes: 3..4
  cores: 1..2
  burns: 10..13
  ships: 4..10
  flameouts: 1..9
  meltdowns: 0..1
  bars_forged: 128..167
  sh_short: 2..7
  sh_clean: 15..29
  sh_perfect: 8..19
  sh_over: 4..8
  built_count: 4..5
  place_fails: 0..0
  teleports: 0..0
  integrity: 76..100
  first_raid_min: 12.0..12.0
  raids: 1..1
  held: 0..1
  lost: 0..1
  destroyed: 0..2

TELEMETRY events per run (min..max)
  batch_add: 10..13
  batch_done: 10..13
  bot: 171..174
  building_destroyed: 0..2
  charge_collected: 0..2
  charge_found: 8..18
  chest_take: 10..36
  craft_done: 19..27
  craft_queue: 19..27
  deep_surge: 0..2
  engine_cold: 0..1
  engine_level: 3..4
  engine_node: 3..4
  enter_red: 6..11
  flameout: 1..9
  front: 1..1
  front_near: 1..1
  gleaner_escape: 1..8
  gleaner_kill: 2..9
  heat_r: 1..1
  hunter_dash: 3..3
  hunter_kill: 3..3
  hunter_pounce: 0..2
  hunter_tell: 2..3
  ignite: 10..13
  ignite_heat: 10..13
  knocker_charge: 0..2
  knocker_tell: 1..3
  luck_bank: 10..13
  meltdown: 0..1
  milestone: 0..1
  mine_strike: 232..299
  mode: 2..2
  mood: 3..3
  omen: 0..1
  omen_offer: 0..1
  place: 21..24
  push: 41..51
  raid: 1..1
  raid_end: 1..1
  raid_group: 6..6
  raid_warning: 1..1
  reload: 8..11
  research: 2..3
  research_queue: 3..4
  research_start: 3..3
  resonance: 10..13
  reward_pick: 1..1
  shift: 44..53
  ship: 4..10
  snapshot: 0..7
  stage_end: 1..1
  stage_luck: 1..1
  stage_start: 1..1
  strain: 119..119
  surge: 1..7
  window_put: 25..30
  wrecked_by_gleaner: 0..2
```
## bot 60 x5
```
PC1_2026-12-03_17-44_bot60.txt stage=3 shipped=17230 quota=18000 research=6 labs=1 engine_level=6 nodes=6 cores=3 burns=29 ships=26 flameouts=2 meltdowns=1 bars_forged=437 sh_short=6 sh_clean=53 sh_perfect=37 sh_over=13 built_count=6 place_fails=1 teleports=21 integrity=106 first_raid_min=12.0 raids=3 held=1 lost=1 destroyed=2
PC1_2026-12-03_17-57_bot60.txt stage=3 shipped=16500 quota=18000 research=7 labs=1 engine_level=6 nodes=6 cores=3 burns=29 ships=27 flameouts=1 meltdowns=1 bars_forged=426 sh_short=7 sh_clean=52 sh_perfect=43 sh_over=11 built_count=6 place_fails=1 teleports=20 integrity=102 first_raid_min=12.0 raids=3 held=3 lost=0 destroyed=3
PC1_2026-12-03_18-09_bot60.txt stage=3 shipped=17840 quota=18000 research=7 labs=1 engine_level=6 nodes=6 cores=3 burns=26 ships=26 flameouts=0 meltdowns=0 bars_forged=438 sh_short=10 sh_clean=55 sh_perfect=31 sh_over=14 built_count=6 place_fails=1 teleports=22 integrity=125 first_raid_min=12.0 raids=3 held=0 lost=3 destroyed=5
PC1_2026-12-03_18-22_bot60.txt stage=3 shipped=15040 quota=18000 research=6 labs=1 engine_level=6 nodes=6 cores=3 burns=26 ships=26 flameouts=0 meltdowns=0 bars_forged=404 sh_short=6 sh_clean=44 sh_perfect=38 sh_over=13 built_count=6 place_fails=1 teleports=23 integrity=124 first_raid_min=12.0 raids=3 held=1 lost=1 destroyed=2
PC1_2026-12-03_18-34_bot60.txt stage=3 shipped=12540 quota=18000 research=6 labs=1 engine_level=6 nodes=6 cores=3 burns=25 ships=25 flameouts=0 meltdowns=0 bars_forged=374 sh_short=7 sh_clean=40 sh_perfect=36 sh_over=9 built_count=6 place_fails=1 teleports=24 integrity=125 first_raid_min=12.0 raids=2 held=1 lost=1 destroyed=1

GOLDEN RANGE (min..max over 5 runs)
  stage: 3..3
  shipped: 12540..17840
  quota: 18000..18000
  research: 6..7
  labs: 1..1
  engine_level: 6..6
  nodes: 6..6
  cores: 3..3
  burns: 25..29
  ships: 25..27
  flameouts: 0..2
  meltdowns: 0..1
  bars_forged: 374..438
  sh_short: 6..10
  sh_clean: 40..55
  sh_perfect: 31..43
  sh_over: 9..14
  built_count: 6..6
  place_fails: 1..1
  teleports: 20..24
  integrity: 102..125
  first_raid_min: 12.0..12.0
  raids: 2..3
  held: 0..3
  lost: 0..3
  destroyed: 1..5

TELEMETRY events per run (min..max)
  batch_add: 25..28
  batch_done: 25..28
  bot: 492..497
  building_destroyed: 2..5
  charge_collected: 0..1
  charge_found: 23..39
  chest_take: 62..85
  craft_done: 61..63
  craft_queue: 61..63
  deep_surge: 0..1
  downed: 0..1
  engine_cold: 2..5
  engine_level: 6..6
  engine_node: 6..6
  enter_red: 22..25
  flameout: 0..2
  front: 2..3
  front_near: 2..3
  gleaner_escape: 7..23
  gleaner_kill: 19..30
  heat_r: 2..2
  hunter_dash: 6..10
  hunter_kill: 6..10
  hunter_pounce: 0..5
  hunter_tell: 6..11
  ignite: 25..29
  ignite_heat: 25..29
  knocker_charge: 5..9
  knocker_tell: 5..11
  luck_bank: 25..28
  meltdown: 0..1
  milestone: 2..2
  mine_strike: 413..584
  mode: 7..12
  mood: 6..9
  nest_made: 1..1
  nest_spawn: 1..1
  nest_spotted: 1..1
  nest_stroke: 1..1
  omen: 0..2
  omen_offer: 0..2
  place: 25..25
  push: 92..113
  raid: 2..3
  raid_end: 2..3
  raid_group: 10..17
  raid_warning: 2..3
  raider_hit: 0..4
  reload: 21..32
  research: 6..7
  research_queue: 7..8
  research_start: 6..7
  resonance: 25..28
  reward_pick: 2..2
  shift: 102..128
  ship: 25..27
  snapshot: 0..15
  stage_end: 2..2
  stage_luck: 2..2
  stage_start: 2..2
  strain: 358..359
  strike_call: 1..1
  strike_hit: 1..1
  stroke_unlock: 1..1
  surge: 5..17
  tier: 1..1
  window_put: 56..64
  wrecked_by_gleaner: 2..5
```
