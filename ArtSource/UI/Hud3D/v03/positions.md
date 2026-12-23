# Where each picture goes, 1920 x 1080

`png/<piece>.png`, and `@2x` for 4K. Box is the metal; the picture is bigger by its margin on each side.
Boxes are the UI Designer's `reports/ui/ui-grid-1/positions.json`, but the pack is 150 px taller: six rows, slot tops 555 + 75 per row, title strip 513 to 549. Texts are there too.
Layers of a tube, bottom to top: block, liquid, glass, frost.

|piece|box_left|box_top|png_left|png_top|png_width|png_height|margin|when|note|
|---|---|---|---|---|---|---|---|---|---|
|item_bar|582|1005|558|981|804|123|24|always|bottom centre|
|slot_selected|588|1011|578|1001|89|89|10|over the slot in his hand|+75 px for each slot|
|life_block|0|1005|-24|981|342|123|24|always|bottom left|
|liquid_life|12|1019.5|6|1014|255|28|6|life above 25 %|cut to 243 x life. The last 9 px of the picture are the round end: keep them as a cap|
|liquid_life_low|12|1019.5|6|1014|255|28|6|life 25 % or less|same|
|glass_life|12|1017|6|1011|255|33|6|always|over the liquid|
|liquid_warmth|12|1049.5|6|1044|255|28|6|warmth above 25 %|cut to 243 x warmth, same cap|
|liquid_warmth_low|12|1049.5|6|1044|255|28|6|warmth 25 % or less|same|
|glass_warmth|12|1047|6|1041|255|33|6|always|over the liquid|
|frost|12|1047|4|1039|259|37|8|warmth below 98 %|over the glass. Clear up to 7 px after the level, then fades in over 20 px. Also on the life tube (top 1017) at zero warmth|
|gun_block|1626|1005|1602|981|342|123|24|gun in hand|bottom right|
|tile_a|0|930|-14|916|97|97|14|first state|bottom left|
|tile_b|75|930|61|916|97|97|14|second state|bottom left. A fourth state uses this one again, at 225|
|tile_c|150|930|136|916|97|97|14|third state|bottom left|
|injector_tile|1851|930|1837|916|97|97|14|always|bottom right|
|injector_feet|1851|930|1837|916|97|97|14|gun in hand|bottom right. Under injector_tile. Hide it together with gun_block|
|clock_tab|1851|894|1837|880|97|58|14|injector waits|bottom right. The fed clock is the same picture at 0, 894|
|pack_panel|582|615|558|591|804|432|24|pack open|bottom centre|
|list_panel|0|774|-24|750|492|273|24|pack open|bottom left|
|map_ring|552|93|528|69|864|864|24|on M|middle. File is in ../v02/png|
|climb_line|1029|630|1017|618|36|168|12|climbing|option A. Example place|
|stamina_hand|1025|623|1013|611|44|182|12|climbing|option B. Liquid and glass top 633, 138 high, filled from below, round end at the top|
|stamina_bar|813|975|799|961|322|52|14|climbing|option C. Liquid and glass left 827, 266 long|
|prompt_plate|1113|555|1099|541|199|76|14|near a thing|example place|
|hold_bar|1113|609|1103|599|191|35|10|holding the key|example place|
