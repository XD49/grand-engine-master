# Retention and Reward Design in Free-to-Play Mobile and Live-Service Games

Research notes, compiled 2026-11-28. Revenue figures are third-party estimates (AppMagic, Sensor Tower) unless noted. They cover IAP through the app stores only, so ad revenue, webshop/D2C income and Chinese Android are excluded. Treat them as directional, not audited.

---

## Q1. What is each genre's core loop and where are the reward moments? (with metrics)

### Takeaway
Every successful genre stacks a short core loop (pull, match, spin, merge) under a meta layer (collection, building, ranks) and a live-ops calendar of events and passes. The reward moments are the reveal of a randomized outcome, crossing a progress threshold, and social validation. Retention across the market is falling. The median mobile game keeps under 1% of players at D30, while the top 1% keep 13-15%, so reward-loop design is what separates the long-tail titles from the ones that last.

### Cited Findings

**Cross-genre retention benchmarks**
- GameAnalytics 2026 benchmarks (16,262 mobile games with at least 1,000 MAU, all genres pooled). D1 is just above 30% for the top 25%, ~40% for the top 10% and 64-68% for the top 1%. D7 is just under 4% at the median, 6-7% for the top 25%, 11-12% for the top 10% and above 25% (sometimes ~28%) for the top 1%. D30 is 0.69-0.79% at the median, 1.6-1.8% for the top 25% and 13-15% for the top 1%. Mobile D1 retention fell in 2025 versus 2024 — [GameDevReports summary of GameAnalytics 2026](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game)
- Same report, playtime: top-25% mobile titles get 22-24 min of daily play per user, the top 10% get 40-42 min and the top 1% exceed 94 min. Sessions per day are 5.3-5.7 for the top 25%, ~9.6 for the top 10% and ~14 for the top 1%. Weekend days each take ~15.9% of weekly playtime, against 13-14% for each weekday — [GameDevReports/GameAnalytics](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game)
- GameAnalytics 2025 report: median D1 is about 22% and median D7 about 4%. The top 10% reach ~40% D1 and ~12% D7, and the "40/20/10" rule of thumb is described as out of date — [GameDevReports: GameAnalytics 2025](https://gamedevreports.substack.com/p/gameanalytics-mobile-gaming-benchmarks); [GameAnalytics 2025 PDF](https://investgame.net/wp-content/uploads/2025/02/2025-GameAnalytics-Mobile-Gaming-Benchmarks.pdf)
- Genre-level D1/D7/D30, attributed to Mistplay (indicative only, because the primary page was not verified): match 32.7/14.0/7.2%, puzzle 31.9/12.2/5.4%, RPG 30.5/9.9/3.5%, simulation 30.1/8.7/3.0%, strategy 25.4/8.1/3.1%, hyper-casual 29.3/5.9/1.4% — [Segwise](https://segwise.ai/blog/mobile-gaming-app-user-retention-strategies)
- Hyper-casual benchmark range: D1 20-30%, D7 5-10%, D30 under 2% — [Juego Studio](https://www.juegostudio.com/blog/how-to-increase-user-retention-and-increase-your-games-lifetime)
- Further 2026 benchmark decks: [InvestGame retention benchmarks 2026 PDF](https://investgame.net/wp-content/uploads/2026/01/2026-01-20-Mobile_retention_benchmarks_2026.pdf); [2026 mobile/PC benchmarks PDF](https://investgame.net/wp-content/uploads/2026/01/2026-01-27-2026-mobile-pc-benchmarks_compressed.pdf)

**2025 top-grossing context (AppMagic via Mobilegamer.biz)**
- Honor of Kings $1.68bn, Last War $1.57bn, Roblox ~$1.5bn, Whiteout Survival >$1.4bn (up from $936m), Royal Match $1.37bn, Monopoly Go $1.36bn in IAP only (excluding webshop; down from $1.43bn), Candy Crush Saga just over $1bn (its first time past $1bn; $980m in 2024), Coin Master ~$650m (down from $697m), Gossip Harbor $550m, Clash Royale $453m, Honkai: Star Rail $423m (down from $562m), Genshin Impact $335m (down from $465m), Brawl Stars $271m (down from $626m), Clash of Clans $254m (down from $323m), Royal Kingdom $246m — [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/)
- Strategy (4X) revenue grew while RPG revenue fell in H1 2025 — [PocketGamer.biz](https://www.pocketgamer.biz/strategy-games-surge-as-rpg-revenue-tumbles-h1-2025s-top-genres-revealed)

**Gacha (Genshin, HSR, FGO, Pokémon TCG Pocket)**
- Genshin pity: on character banners, soft pity begins around pull 74 and hard pity is a guaranteed 5-star at 90. The soft-pity start is community-derived, because HoYoverse never published it. Weapon banners have soft pity at ~63-64 and hard pity at 80 — [HoYoLab guide](https://www.hoyolab.com/article/39798396); [Sportskeeda](https://sportskeeda.com/esports/how-weapon-banner-pity-work-genshin-impact)
- Version 5.0 added "Capturing Radiance" to character banners. It reduces the sting of repeatedly losing the 50/50 and does not change hard pity. Secondary sources disagree on the exact mechanic — [Game8](https://game8.co/games/Genshin-Impact/archives/468191); [Buffget](https://buffget.com/news/genshin-impact-60-capturing-radiance-5050-guide)
- Genshin at five years: ~$6.4bn lifetime on mobile, but annual spending is down 42% — [PocketGamer.biz](https://www.pocketgamer.biz/genshin-impact-celebrates-five-years-and-64bn-on-mobile-but-annual-spend-is-down-42)
- Gacha revenue swings with the banner calendar. Genshin fell ~73% in February 2025 after a January Archon banner [Sportskeeda](https://www.sportskeeda.com/esports/genshin-impact-reportedly-faces-massive-revenue-drop-february-2025). HSR went from $92.45m in July 2025 to $28.45m in August [ixbt.games](https://ixbt.games/en/news/2025/09/02/nazvany-samye-pribylnye-gaca-igry-avgusta-2025-doxod-honkai-star-rail-obvalilsia-u-zzz-i-genshin.html), and from $58.1m in April 2026 to $37.8m in May while Genshin and ZZZ grew [ixbt.games](https://ixbt.games/en/news/2026/06/02/nazvany-samye-pribylnye-gaca-igry-maia-2026-u-genshin-impact-podrosli-doxody-a-u-hsr-upali.html)
- Pokémon TCG Pocket (a lightweight "gacha-as-pack-opening" design): $180m and 60m downloads in its first 6 weeks [Fortune](https://dc.fortune.com/asia/2024/12/18/pokemon-hit-app-60-million-downloads-180-million-revenue-6-weeks/), over $1bn in just over 200 days [PocketGamer.biz](https://www.pocketgamer.biz/pokmon-tcg-pocket-surpasses-1bn-in-just-over-200-days/), and 100m downloads [Sensor Tower](https://sensortower.com/blog/pokemon-tcg-pocket-100-million-downloads). At its first anniversary it had ~$1.2bn+ lifetime with Japan at ~37% of revenue [Sensor Tower JP](https://sensortower.com/ja/blog/pokemon-tcg-pocket-1st-anniversary-JP); [Dengeki Online](https://dengekionline.com/article/202601/63632). Gamereactor reports >$1.3bn [Gamereactor](https://www.gamereactor.eu/pokemon-trading-card-game-pocket-generated-well-over-1-billion-in-its-first-year-since-launch-1626543/); the gross vs net difference is unresolved.
- TCG Pocket peaked at $94m in March 2025 and was at ~$40m in a typical month by late 2025 [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/). Store spending fell 68% in year two, though the game stayed in the top 30 grossing [PocketGamer.biz](https://www.pocketgamer.biz/pokmon-trading-card-game-pocket-celebrates-second-anniversary/); a separate report puts the drop at 50%+ as players declined [Express Tribune](https://tribune.com.pk/story/2570608/pokemon-tcg-pocket-revenue-drops-over-50-as-global-player-base-declines-for-fifth-time-in-6-months). New reward-reveal tiers still lift spending: the first shiny cards set off a 265% spending surge — [PocketGamer.biz](https://www.pocketgamer.biz/pokmon-tcg-pockets-first-shiny-cards-trigger-265-spending-surge)

**Loot boxes and card packs (EA FC Ultimate Team, Marvel Snap, Hearthstone)**
- EA FY2026 total net revenue was $7.531bn (+0.9% YoY) [IconEra](https://icon-era.com/statistics/?p=5710). The claim that Ultimate Team made ~$1.4bn in FY26 comes from a weaker source and is unverified. Ultimate Team made $1.62bn in FY2021 — [Front Office Sports](https://frontofficesports.com/electronic-arts-pockets-1-6b-from-ultimate-team)
- Marvel Snap: ~$218m lifetime IAP, ~$60m in 2024 and ~$26m in 2025 (AppMagic via Udonis), a steep decline — [Udonis](https://www.blog.udonis.co/statistics/marvel-snap)
- Hearthstone: no reliable 2025-26 revenue figure was found.

**Battle passes and streaks (Fortnite, Duolingo)**
- Fortnite unified pass XP across Battle Royale, LEGO and Music passes (Dec 2024): XP from any mode counts toward every pass owned, and the separate pass currencies were retired — [Digital Trends](https://www.digitaltrends.com/gaming/fornite-new-battle-pass-explained/); [Dexerto](https://dexerto.com/fortnite/fortnite-reveals-huge-battle-pass-change-that-makes-every-mode-worth-playing-2965697)
- Fortnite Crew costs $11.99/month and includes the battle pass plus 1,000 V-Bucks, so the pass moved toward a subscription — [Digital Trends](https://www.digitaltrends.com/gaming/fornite-new-battle-pass-explained/). Epic said future pass items may later return to the shop after 18+ months, weakening permanent exclusivity — [TechRadar](https://techradar.com/gaming/consoles-pc/epic-games-announces-new-changes-to-fortnites-battle-pass-item-exclusivity); [Insider Gaming](https://insider-gaming.com/fortnites-future-battle-pass-items-may-no-longer-remain-exclusive)
- Claimed ~89% Fortnite pass adoption among active players. This comes from a weak aggregator and is unverified — [ShaneTheGamer](https://www.shanethegamer.com/research/battle-pass-statistics/)
- Duolingo (first-party data): learners who reach a 7-day streak are 3.6x more likely to finish their course — [Duolingo blog](https://blog.duolingo.com/how-duolingo-streak-builds-habit). Learners with a 7-day streak are 2.4x more likely to return the next day — [Duolingo blog](https://blog.duolingo.com/duolingo-streak-research/). Separating the streak from the daily goal raised D14 retention by 3.3%, and a milestone animation raised D7 retention by 1.7% — [Duolingo blog](https://blog.duolingo.com/improving-the-streak). Streak Freeze lets learners equip up to two freezes — [Duolingo blog](https://blog.duolingo.com/improving-the-streak). The streak feature is credited with record DAUs — [Business of Apps](https://www.businessofapps.com/news/duolingos-streak-feature-drives-record-17-million-daus); [Sensor Tower](https://sensortower.com/blog/duolingo-streak-feature-app-engagement-growth); [Lenny's Newsletter](https://www.lennysnewsletter.com/p/behind-the-product-duolingo-streaks); a mechanic breakdown is at [Deconstructor of Fun Duolingo site](https://duolingo.deconstructoroffun.com/mechanics/streaks)

**Idle and incremental**
- In idle games, prestige resets push players toward more active play and reduce how much elapsed time alone drives progression. In offline-limited designs they speed progression up instead — [Game Developer: Math of Idle Games pt III](https://gamedeveloper.com/design/the-math-of-idle-games-part-iii)
- Gold & Goblins (an idle title earning $100m over 5 years) uses limited-time events as a second progression layer. A player stuck in the core loop can switch to an event and get fast progress again — [PocketGamer.biz](https://www.pocketgamer.biz/deconstructing-a-100m-idle-game-what-5-years-of-gold-and-goblins-reveals-about-live-ops-and-retention/)
- Realm Grinder's trophy system keeps repeat playthroughs fresh after months of play — [GameAnalytics](https://www.gameanalytics.com/blog/exploring-motivation-people-play-games-years). Idle games are said to retain well because of free rewards, but this is a vendor claim — [GameAnalytics](https://www.gameanalytics.com/blog/how-to-keep-players-engaged-and-coming-back-to-your-idle-game)
- Square-root prestige curves give large early jumps and diminishing later gains, which creates a difficulty curve without explicit level design. This is a practitioner opinion — [DEV Community](https://dev.to/aguier/i-built-7-idle-games-in-30-days-what-i-learned-about-incremental-design-5d3f)

**Match-3, casual and casual-casino (Candy Crush, Royal Match, Monopoly Go, Coin Master)**
- Royal Match had $974.8m and Candy Crush $776.9m in H1 2025 — [PocketGamer.biz](https://www.pocketgamer.biz/royal-kingdom-surpasses-300m-in-first-year-beating-royal-match). Royal Kingdom passed $300m in its first year, faster than Royal Match — [PocketGamer.biz](https://www.pocketgamer.biz/royal-kingdom-surpasses-300m-in-first-year-beating-royal-match). Royal Match first overtook Candy Crush in 2023 — [Appfigures](https://app.appfigures.com/resources/insights/20230804?f=4)
- Monopoly Go passed $6bn in lifetime IAP in 1,275 days, the fastest game ever to reach that mark — [Sensor Tower](https://sensortower.com/blog/monopoly-go-app-revenue-milestone); [PocketGamer.biz](https://www.pocketgamer.biz/scopelys-monopoly-go-fastest-mobile-game-to-hit-6-billion). Scopely credits real-time events, gifting, sticker trading, Partner Events and Tycoon Racers, and claims "70% of players return every single day" (a company claim) — [Scopely](https://www.scopely.com/en/news/sensor-tower-scopelys-monopoly-go-hit-6-billion-revenue-milestone-in-2025-in-record-time). Hasbro's H1 2025 royalties were reported as $83m — [WN Hub](https://wnhub.io/news/investment/item-48355)
- Coin Master core loop: spin a slot machine for coins, attacks and raids, then spend coins to build villages. Attacks (3 hammers) send the player into another player's village, and raids let them dig for coins. Pets help steal more and drive mid-to-long-term monetization — [GameAnalytics deconstruction](https://gameanalytics.com/?p=9898). Coin Master has $3.5bn+ lifetime spending, and the US, UK and Germany provide >85% of net revenue — [Wikipedia](https://Www.wikipedia.org/wiki/Coin_Master)

**Hypercasual and short-form**
- Block Blast was the #1 casual download of 2025 with ~368m installs (AppMagic) — [MAF](https://maf.ad/en/blog/top-mobile-games-2025/); [PocketGamer.biz most-downloaded 2025](https://www.pocketgamer.biz/the-most-downloaded-mobile-games-of-2025). The game is ad-funded, with interstitials between levels and rewarded ads for revives. Estimated ad income is ~$17.5m/month (unverified analyst estimate), and lifetime IAP is only ~$66k — [Udonis](https://www.blog.udonis.co/statistics/block-blast); [MAF](https://maf.ad/en/blog/block-blast/)
- Merge games such as Gossip Harbor reached the top grossing chart at $550m in 2025 — [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/)

**Social and strategy**
- Last War and Whiteout Survival (4X, alliance-based) both grew sharply in 2025, while Clash of Clans fell to $254m — [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/)

### Inferences
- Revenue in the gacha model is spiky because spending is triggered by banners. Monthly revenue moves 50-75% depending on whether a top-tier character is on the banner, so the "reward moment" is planned at the content calendar level as well as in each pull.
- Pokémon TCG Pocket shows that a stripped-down gacha (daily free packs on a timer, a pack-tearing reveal animation, collection completion) can launch massively. It also shows that collection-only retention decays fast without a deep competitive or social layer: spending fell 50-68% in year two.
- The highest-grossing casual games (Monopoly Go, Coin Master) combine slot-machine variable rewards with a social layer (raids, attacks, partner events, sticker trading). The social layer creates obligation and revenge motives that pure match-3 lacks. Match-3 leaders (Royal Match, Candy Crush) instead rely on level difficulty spikes and the purchase of extra moves.
- Hypercasual games like Block Blast reach huge audiences but monetize almost entirely through ads, with weak D30 retention (under 2%). The genre's "reward moment" is the line-clear or combo, and the rewarded ad for a revive is its main monetization point.

### Gaps
- No verified genre-level D1/D7/D30 for gacha, 4X or idle from a primary source. The GameAnalytics 2026 data pools all genres.
- No 2025-26 revenue for Fate/Grand Order, Hearthstone, EA FC Mobile or Egg Inc. AdVenture Capitalist and Melvor Idle have no public revenue data.
- No sourced figures for FGO's 330-summon "spark" guarantee or HSR's pity specifics were found in this pass. Practitioner knowledge suggests HSR mirrors Genshin's 90/50-50 structure, but this is unverified here.
- Among Us engagement data and Clash of Clans clan-participation retention lift were not found.
- Universal Paperclips and Cookie Clicker have no published retention metrics. They are premium or browser titles, discussed in design literature rather than in metrics reports.

---

## Q2. Which retention systems are used and how effective are they?

### Takeaway
The strongest first-party evidence comes from Duolingo-style streaks, with 3.6x course completion and measurable gains in D7 and D14 retention. Pity systems, energy, appointment timers and collection completion are universal, but their effects are mostly inferred from revenue patterns rather than published A/B data. Social obligation layers (alliances, partner events, raids) correlate with the strongest-growing genres in 2025 (4X, Monopoly Go).

### Cited Findings
- **Streaks**: the 7-day streak means 3.6x course completion and 2.4x next-day return. Milestone animations add +1.7% to D7. Separating the streak from the goal added +3.3% to D14 — [Duolingo blog](https://blog.duolingo.com/how-duolingo-streak-builds-habit); [Duolingo research](https://blog.duolingo.com/duolingo-streak-research/); [Improving the streak](https://blog.duolingo.com/improving-the-streak)
- Streak Freeze retention lifts quoted online (10% or 21% churn reduction) are unsourced and contradict each other — [Gitnux](https://gitnux.org/duolingo-user-statistics/) (low quality)
- **Pity and guarantee**: hard pity at 90 pulls, a 50/50 for the featured unit and carry-over guarantees. Capturing Radiance (v5.0) was added to blunt repeated 50/50 losses, a sign that the developer tuned to reduce "loss" frustration — [Game8](https://game8.co/games/Genshin-Impact/archives/468191)
- **Limited-time events as a second progression layer** (idle): these re-engage stalled players — [PocketGamer.biz Gold & Goblins](https://www.pocketgamer.biz/deconstructing-a-100m-idle-game-what-5-years-of-gold-and-goblins-reveals-about-live-ops-and-retention/)
- **Social events and trading** (Monopoly Go): Partner Events, Tycoon Racers, gifting and sticker albums are credited by Scopely for virality and "70% daily return" (company claim) — [Scopely](https://www.scopely.com/en/news/sensor-tower-scopelys-monopoly-go-hit-6-billion-revenue-milestone-in-2025-in-record-time)
- **Two-way PvP social** (Coin Master): attacks and raids drive two-way engagement, because players come back to rebuild or take revenge — [GameAnalytics](https://gameanalytics.com/?p=9898)
- **New reward tiers** (TCG Pocket): adding shiny rarity produced a 265% spending spike — [PocketGamer.biz](https://www.pocketgamer.biz/pokmon-tcg-pockets-first-shiny-cards-trigger-265-spending-surge)
- **Weekly rhythm**: weekend days get ~15.9% of mobile playtime each versus 13-14% for weekdays, which supports scheduling events on weekends — [GameDevReports/GameAnalytics](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game)
- **Battle pass**: unified, cross-mode XP (Fortnite) is a response to pass friction. Later return of items to the shop weakens FOMO exclusivity — [Digital Trends](https://www.digitaltrends.com/gaming/fornite-new-battle-pass-explained/); [TechRadar](https://techradar.com/gaming/consoles-pc/epic-games-announces-new-changes-to-fortnites-battle-pass-item-exclusivity)

### Inferences
- Systems that remove punishment (Streak Freeze, Capturing Radiance, unified pass XP, removing trade tokens) appear to be the 2024-26 design trend. Studios keep the habit loop but soften loss aversion to cut churn from "broken streak" or "lost 50/50" moments.
- Energy systems and near-miss level design (match-3) remain standard. Their specific effect is not publicly quantified, so treat it as industry consensus rather than measured fact.
- Collection completion is powerful for launch spikes (TCG Pocket), but it decays without fresh tiers. Each new rarity tier gives a temporary spike.

### Gaps
- No public A/B data on energy-system effects, near-miss level design in Candy Crush or Royal Match, or appointment timers.
- No sourced data on clan or guild membership retention lift (Clash of Clans, 4X). This is widely asserted but not found here.
- No quantified effect of pull animations on spending was found. Academic work exists but was not retrieved in this pass.

---

## Q3. What are the known criticisms and which have triggered regulation or backlash?

### Takeaway
Regulators are moving from the debate over whether loot boxes count as gambling to consumer-protection and child-safety framing. The FTC's $20m HoYoverse settlement (Jan 2025) and Brazil's under-18 paid loot box ban (in force March 2026) are the landmark actions. Austria's Supreme Court ruled in early 2026 that FC packs are not gambling. Player backlash most often hits friction-based monetization in trading and passes.

### Cited Findings
- **FTC v. Cognosphere/HoYoverse (Jan 2025)**: a $20m penalty for COPPA violations. The company must not sell loot boxes to under-16s without parental consent, and must delete data from under-13s. The FTC alleged that players were deceived about 5-star odds and real costs, partly through obfuscating virtual currencies. HoYoverse disputed the allegations but settled — [FTC business blog](https://ftc.gov/business-guidance/blog/2025/01/level-tips-businesses-ftcs-settlement-genshin-impact-developer-hoyoverse); [Bloomberg](https://www.bloomberg.com/news/articles/2025-01-17/genshin-impact-video-game-maker-to-pay-20-million-in-ftc-case); [PC Gamer](https://www.pcgamer.com/games/rpg/ftc-says-genshin-impact-deceived-children-and-orders-its-publisher-to-pay-a-usd20-million-fine-and-stop-selling-loot-boxes-to-kids); [ESRB analysis](https://esrb.org/privacy-certified-blog/a-kids-privacy-adventure-exploring-the-ftcs-privacy-and-lootbox-case-against-genshin-impact)
- **Brazil Law 15,211/2025 (Digital ECA)**: bans paid loot boxes in games accessible to minors. It was signed in September 2025 and took effect March 2026, with fines up to 10% of revenue and possible suspension — [PocketGamer.biz](https://www.pocketgamer.biz/brazil-bans-loot-boxes-for-under-18s-in-online-child-safety-measure); [PC Gamer](https://www.pcgamer.com/gaming-industry/brazils-president-has-signed-a-ban-on-selling-loot-boxes-to-minors-as-part-of-a-larger-online-child-safety-law); [IAPP](https://iapp.org/news/a/brazil-s-digital-eca-rethinking-monetization-and-design-in-games); [Digital Policy Alert](https://digitalpolicyalert.org/event/33580-bill-on-protection-of-children-and-adolescents-in-digital-environments-including-obligations-for-electronic-games-law-no-15211-enters-into-force)
- **Austria**: the Supreme Court ruled in Feb 2026 that FC Ultimate Team packs are not gambling (secondary report) — [Gamepressure](https://www.gamepressure.com/newsroom/another-country-takes-on-loot-boxes-in-games-to-protect-underage/z286a3)
- **Belgium and South Korea**: EA removed paid FUT packs in Belgium after it classed them as gambling. A secondary source also mentions probability-disclosure compliance in South Korea; the claim that packs were "locked entirely" there is unverified — [Niche Gamer](https://nichegamer.com/loot-boxes-gacha-and-the-line-games-keep-trying-not-to-cross/)
- The EU leans toward consumer-protection handling of loot boxes rather than gambling law (secondary) — [Niche Gamer](https://nichegamer.com/loot-boxes-gacha-and-the-line-games-keep-trying-not-to-cross/)
- **TCG Pocket trading backlash (early 2025)**: trades required burning duplicate rare cards for Trade Tokens, and only some rarities could be traded. A Change.org petition followed. DeNA/TPC gave away 1,000 tokens and then announced that Trade Tokens would be removed entirely — [Automaton](https://automaton-media.com/en/news/pokemon-tcg-pockets-trading-feature-requires-you-to-sacrifice-a-bunch-of-rare-cards-before-you-can-even-trade-disappointing-players/); [GamesRadar](https://www.gamesradar.com/games/pokemon/after-backlash-over-pokemon-tcg-pockets-titular-feature-you-know-trading-devs-say-theyre-working-on-improvements-and-multiple-ways-to-obtain-trade-tokens); [Pokémon official update](https://pokemon.com/uk/pokemon-news/update-from-the-pokemon-trading-card-game-pocket-development-team); [VGC](https://videogameschronicle.com/news/pokemon-tcg-pockets-trading-feature-is-changing-after-fan-backlash); [Change.org](https://www.change.org/p/concerning-pokémon-tcg-pocket-s-trading-mechanic)
- **Battle pass price backlash**: Apex Legends' pass price change led to a review-bombing boycott on Steam — [Kotaku](https://kotaku.com/apex-legends-battle-pass-price-boycott-steam-reviews-1851582840). Fortnite's V-Bucks changes drew criticism — [Hotspawn](https://www.hotspawn.com/fortnite/news/fortnite-v-bucks-changes)
- **Coin Master** has a 17+ App Store rating because of simulated gambling content — [App Store](https://apps.apple.com/gb/app/coin-master/id406889139?uo=4)

### Inferences
- The FTC case targets hidden cost (multi-currency conversion) and misrepresented odds, not randomness itself. Designs that clearly show cost-per-pull in real money and pity progress are the lowest-risk direction.
- Brazil's law, with fines up to 10% of revenue, makes age gating or no-paid-random-rewards modes a near-term requirement for any global F2P release. Expect more jurisdictions to adopt child-safety framing, which sidesteps the gambling-definition fight that Austria's ruling shows is still unsettled.

### Gaps
- Status of the UK, Netherlands, Australia (classification rules effective 2024) and EU Digital Fairness Act developments in late 2026 was not verified in this pass.
- No court-approval confirmation for the FTC settlement was retrieved, though it was a stipulated order.
- Academic papers (for example Zendle and Close on the link between loot boxes and problem gambling) were not retrieved in this pass.

---

## Q4. Which systems feel saturated or fatigued in 2025-2026?

### Takeaway
There is evidence of fatigue in battle passes (long grinds, several overlapping passes), legacy gacha (HoYoverse's older titles down 25-42% YoY), collection-only card games (TCG Pocket down 50-68% in year two, Marvel Snap down ~57% in 2025) and older casual leaders (slight declines for Royal Match, Monopoly Go and Coin Master). Growth moved to 4X alliance games, Roblox and ad-funded puzzle hits. Much of the fatigue evidence is player sentiment and commentary rather than surveys.

### Cited Findings
- Genshin fell from $465m to $335m and HSR from $562m to $423m between 2024 and 2025, while Whiteout Survival rose from $936m to >$1.4bn and Last War from $1.1bn to $1.57bn — [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/)
- Genshin's annual spending is down 42% at five years — [PocketGamer.biz](https://www.pocketgamer.biz/genshin-impact-celebrates-five-years-and-64bn-on-mobile-but-annual-spend-is-down-42)
- TCG Pocket spending fell 68% in year two — [PocketGamer.biz](https://www.pocketgamer.biz/pokmon-trading-card-game-pocket-celebrates-second-anniversary/)
- Marvel Snap made ~$60m in 2024 and ~$26m in 2025 — [Udonis](https://www.blog.udonis.co/statistics/marvel-snap)
- Brawl Stars fell from $626m to $271m — [Mobilegamer.biz](https://mobilegamer.biz/the-top-grossing-mobile-games-of-2025/)
- Battle pass grind complaints: The Finals pass takes 100+ hours to finish [GamesRadar](https://gamesradar.com/the-finals-battle-pass-takes-more-than-100-hours-to-finish-and-players-are-urging-the-dev-not-to-make-it-such-a-huge-time-sink-in-the-future). Battlefield 6 players say "I'm old, don't have time to grind" [Gamepressure](https://www.gamepressure.com/newsroom/im-old-dont-have-time-to-grind-bf6-players-are-getting-tired-of-t/z989e3); [EA forums](https://forums.ea.com/discussions/battlefield-6-general-discussion-en/i-wont-be-buying-the-next-battle-pass/13134569). A columnist writes that battle passes are making them play less — [PCWorld](https://www.pcworld.com/article/398614/battle-passes-are-making-me-play-games-less-not-more.html). On general live-service fatigue: [GamesRadar](https://gamesradar.com/live-service-game-fatigue-is-real-but-can-it-be-fixed/); [Club386](https://www.club386.com/why-live-service-fatigue-growing-gamers/)
- Unsourced claims to treat with caution: "68% of players burned out by battle passes" [IDC Games](https://idcgames.com/en/blog/battle-pass-burnout-is-the-magic-over); "players juggle 4-6 simultaneous passes" [Nexairi](https://nexairi-mentis.pages.dev/article/Technology/live-service-fatigue-2026)
- Commentary that the loot box era is "quietly ending" (opinion, Sept 2026) — [PowerUp Gaming](https://powerupgaming.co.uk/2026/09/24/the-loot-box-era-is-quietly-ending-and-your-favourite-games-are-already-changing-shape/); and that battle passes are fading in 2026 (opinion) — [XboxPlay](https://xboxplay.games/game-economy/why-quotbattle-passes-quot-are-fading-away-and-whats-replacing-them-in-2026-71579)
- Mobile D1 retention fell again in 2025, which points to harder acquisition and more competition for attention — [GameDevReports/GameAnalytics](https://gamedevreports.substack.com/p/gameanalytics-mobile-and-pc-game)

### Inferences
- The saturation pattern is "time-tax" systems in which several games each demand daily attention (dailies, passes, streaks). Players appear to be consolidating into one or two "main" games, which helps 4X alliance games and Roblox and hurts secondary gacha or card titles.
- Developers are responding by softening loss aversion (Fortnite's unified XP, items returning after 18+ months, the removal of TCG Pocket's trade tokens, Capturing Radiance). That suggests hard FOMO and punitive friction now cost more in churn than they earn.
- The RPG and gacha decline may reflect HoYoverse cannibalizing itself (ZZZ, newer titles) as much as genre fatigue. No source directly attributes it to "gacha fatigue".

### Gaps
- No named, methodologically sound 2025-26 player survey on battle pass or daily-quest fatigue was found. Newzoo, Circana and Ampere would be the places to look.
- No 2025-26 data on merge-game or hypercasual saturation (for example, CPI inflation for the hypercasual model) was retrieved.
- No data on idle-game genre health in 2025-26.
