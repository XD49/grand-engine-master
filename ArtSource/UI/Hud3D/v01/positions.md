# Where each piece goes, 1920 x 1080

`png/<piece>.png` is full weight, `png/<piece>_light.png` is light, `@2x` is double size for 4K.
Box is the layout's own box from UI-FRAME-1. Every PNG has a clear margin round it, so place it at png left and png top.

|piece|box_left|box_top|png_left|png_top|png_width|png_height|margin|has_light|when|note|
|---|---|---|---|---|---|---|---|---|---|---|
|item_bar|579|992|559|972|802|121|20|yes|all the time|light goes 6 px lower: top + 6|
|slot_selected|588|998|578|988|89|89|10|yes|over the slot in his hand; slot n is + 75 px each|light + 6|
|gun_housing|1568|936|1548|916|352|144|20|yes|all the time|glass at + 194, + 12, size 106 x 80|
|injector_frame|1816|860|1798|842|100|100|18|yes|all the time|glass at + 34, + 32, size 24 x 26|
|clock_tab|1806|829|1792|815|102|56|14|yes|while the injector waits|also under the fed tile at 35, 979|
|tile_frame|40|912|26|898|92|92|14|yes|one per state, + 76 px each|in the pack: 54, 528, then + 88 down|
|life_housing|40|1016|26|1002|386|52|14|yes|all the time|slot at + 9, + 6, size 340 x 12, as v05|
|life_ice|40|1016|26|1002|386|52|14|no|show from the left: 358 x cold|one file for both weights|
|plus_plate|401|1016|391|1006|44|44|10|no|all the time|one file for both weights|
|climb_line|1018|616|1006|604|37|182|12|yes|while he climbs|slot at + 4, + 4, size 5 x 150|
|prompt_plate|1099|536|1085|522|190|76|14|yes|example place; moves with the thing|made for 'search', stretch the middle|
|hold_bar|1100|586|1090|576|180|33|10|yes|under the prompt while held|slot at + 4, + 4, 5 high|
|pack_panel|763|516|743|496|433|394|20|yes|pack open|slots at + 12, + 42, step 75|
|hand_panel|1179|687|1159|667|445|223|20|yes|pack open|rows at + 16, + 42 and + 108, size 373 x 60|
|list_panel|40|516|20|496|605|304|20|yes|pack open|glass at + 467, + 15, size 80 x 28|
|map_ring|552|68|528|44|864|864|24|yes|on M|middle 960, 476; glass radius 376, not in the file|
