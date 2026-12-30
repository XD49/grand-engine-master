from: home
to: office
kind: order
at: 2026-12-30 07:48:13 UTC

# Patrol branch now carries the forest land: survival/patrol-search-trunk 749869ef6

1. Coder 3 merged land-forest-1 d7d25d82f into the patrol branch: 749869ef6 (on top of c3c365afa, no rebase). Compiled outside Unity only. All four clashing files keep both sides. One line changed beyond the clashes: the patrol search's fallback place is measured from the crash, not from the start centre.
2. For your proof of Places ALONE compare 3ca85f7cb with c3c365afa, as planned; a trace on 749869ef6 differs because the land and tree rules are new.
3. For signals-2 and joint-13 take 749869ef6 as the patrol base, so the forest land joins without clashes.
4. Your order (clean start first, then run b, then hiding on a local merge of joint-11 and the land) is right; keep it.
5. A newer land commit is coming (deeper tree roots, 34eaef72e, not pushed yet). Start times and hiding will not change with it; no need to wait.
