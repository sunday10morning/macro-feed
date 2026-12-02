---
id: "2026-12-02-LOG"
date: "2026-12-02"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.62
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 104.88
us10y_yield: 5.068
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 18.78
move_index: 91.34
sp500_futures: 7413.25
nasdaq_futures: 27401.5
dow_futures: N/A
eu50_index: 6210.59
gold_spot: 3668.5
wti_crude: 86.55
btc_price: 59489.71
net_liquidity: N/A
total_assets: 40
directional_count: 6
supporting_count: 11
conflicted_count: 23
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-11-30]]"
raw: "[[2026-12-02-RAW]]"
week: "[[Macro Week 2026-W49]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-02 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-02 19:35:54 (Kiev), то есть в ходе американской сессии. Значения Last — текущие, а не итоговые закрытия. ⏸ `^N225` (Nikkei 225): последний бар датирован **2026-12-01** (закрытие вторника), а не 2026-12-02. Все цифры по Nikkei в этом логе относятся к 01.12. Для HSI, ASX 200, FRA40, YM=F, US02Y, Bund, Gilt, JGB, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, EUR/GBP, AUD/NZD котировок в дампе нет (N/A). Брокерский слой FRED (Net Liquidity, ставки, кредит), календарь событий и GDELT в дамп не входят.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Рынок на **2 декабря 2026 года** (срез 19:35 Kiev) работает в режиме **«жёсткая ФРС + дорогие деньги + ротация из AI/техсектора»**. Доходность `US10Y` держится выше 5% (**5.068%**, +1.4 б.п.; максимум дня 5.089%), а `US30Y` равна 5.419%. Заголовки дня подтверждают ценообразование повышения ставки: Reuters «Fed to raise interest rates this month and again early next year», WSJ «Treasury, Eurozone Bond Yields Rise on Equity Gains, Interest-Rate Hike Prospects», CNBC «10-year Treasury yield holds above 5%». Кривая сглаживается в коротком и среднем сегменте: `5Y` +2.3 б.п. против `30Y` +0.4 б.п., спред 10Y−3M равен 85.3 б.п. (+0.6 б.п.). `MOVE` 91.34 (+0.87%) показывает спокойную волатильность облигаций при высоких уровнях доходностей. Данные по занятости: частный сектор добавил 76 тыс. рабочих мест в ноябре, «близко к ожиданиям», то есть неожиданностей нет.

Доллар сильный: `DXY` 104.88 (+0.15%, High 104.904) около 21-месячного максимума, `USD/JPY` 160.897 (+0.81%) пробил 160, `USD/CHF` +0.96%, `EUR/USD` −0.38% (1.0841), `GBP/USD` −0.25%. Фондовый рынок США расколот. `NQ=F` −0.59% и `XLK` −0.57% падают из-за давления Конгресса на Nvidia и Дженсена Хуанга, а `ES=F` почти не изменён (−0.03%). `RTY=F` +0.43%, защитные и цикличные сектора растут: `XLU` +1.47%, `XLV` +1.47%, `XLE` +1.32%, `XLF` +0.89%. Европа сильнейшая: `UK100` +1.29%, `EU50` +1.19%, `DAX` +0.95%. `Nikkei 225` ⏸ по закрытию вторника 01.12: 60355.85 (+0.47%).

Металлы идут против доллара и доходностей: `Gold` +1.12% (3668.5), `Silver` +3.82% (44.435), `Copper` +2.61% (5.6475), то есть Debasement Trade вместе с промышленным спросом. Нефть расходится: `WTI` 86.55 (+0.16%, лента WSJ: «Crude Posts Back-to-Back Gains on Middle East Tension»), `Brent` 92.21 (−2.72%, при этом Last ниже Low бара, 94.45, поэтому бар считаем недостоверным). Крипта под давлением доходностей (Yahoo: «Bitcoin Pressured As Treasury Yields Rise Above 5%»): `BTC` 59 489.71 (−0.22%), `Crypto Fear & Greed` = **12 (Extreme Fear)**. `VIX` снижается до 18.78 (−2.49%), и стресс остаётся локальным (AI-сектор), а не системным. Net Liquidity в дампе N/A; TGA 1 031 763 млн $ на 30.11. Календаря событий и точной даты FOMC в RAW нет, поэтому статус ⏸ Wait Event не присваивался.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` Bullish (72%) ──► **Weakest FX against USD:** `USD/JPY` ↑ (иена слабейшая, 160.897) и `EUR/USD` ↓ (расчётный `EUR/GBP` ≈ 0.8334, −0.14% подтверждает слабость именно евро, так что `GBP/USD` шортить нельзя). Среди Comdolls слабее всех `NZD/USD`: расчётный `AUD/NZD` ≈ 1.2239 (+0.45%) при `AUD/USD` +0.41%. **Strongest FX:** `AUD/USD` (+0.41%, поддержка Copper/Silver) и `USD/CAD` ↓ (−0.29%).
- **Equities Transmission:** Давление на AI/полупроводники (Nvidia, Huang) ──► `XLK` ↓ ──► `NQ=F` ↓ при ротации в `RTY=F` и защитные сектора. Европа растёт против США: `UK100` +1.29%, `EU50` +1.19%, `DAX` +0.95% при слабом евро и росте металлов. `Nikkei` ⏸ (01.12) +0.47%, слабая иена поддерживает экспортёров. HSI и ASX 200 в дампе отсутствуют.
- **Divergence Alerts:** (1) `DXY` ↑ + `Gold` ↑ (+1.12%) + `Silver` ↑ (+3.82%): Debasement Trade, шорт золота запрещён. (2) `US10Y` ↑ (>5%) + `RTY`/европейские индексы ↑ при `NQ` ↓: рынок не обваливается, давление точечное. (3) `DXY` ↑ + `AUD/USD` ↑ + `Copper` ↑: товарный блок игнорирует доллар. (4) `WTI` +0.16% vs `Brent` −2.72%: аномальный разрыв, бар Brent недостоверен. (5) `USD/CAD` ↓ при `DXY` ↑ и плоской WTI.

---

### 🚥 Daily Signal Matrix (38+ Assets)

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 7413.25 | Почти без изменений (−0.03%, High 7438.25 / Low 7380.5): падение `XLK` (−0.57%) компенсируется ростом `XLF`, `XLV`, `XLE`, `XLU`. Доходности >5% мешают пробою. |
| **NQ=F** | Bearish | 0.64 | 🟡 Supporting | Half | Short Priority | N/A | 27401.5 | −0.59% при давлении Конгресса на Nvidia/Huang, `XLK` −0.57%, ротация из чипов и AI (Barchart, Sun Sentinel). `US10Y` 5.068% повышает дисконтную ставку. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Bullish | 0.60 | 🟡 Supporting | Half | Long (Rotation) | N/A | 2783.1 | +0.43%: ротация из mega-cap tech в широкий рынок, `XLI` +0.64%, `XLF` +0.89%. Ограничение: ставка ФРС и доходности >5% давят на малые компании с долгом. |
| **EU50** | Bullish | 0.66 | 🟡 Supporting | Half | Long | N/A | 6210.59 | +1.19%: слабый евро (`EUR/USD` −0.38%) поддерживает экспортёров, `Brent` ниже. Доходности еврозоны растут из-за ожиданий ужесточения (WSJ). FRA40 не в дампе, оценка без проверки OAT/Bund. |
| **DAX** | Bullish | 0.64 | 🟡 Supporting | Half | Long | N/A | 25801.24 | +0.95%: экспортный сектор выигрывает от слабого евро. Динамика уступает `EU50` и `UK100`. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. |
| **UK100** | Bullish | 0.68 | 🟡 Supporting | Half | Long | N/A | 10924.1 | +1.29% (сильнейший индекс): слабый GBP и ралли металлов (`Copper` +2.61%, `Gold` +1.12%) поддерживают сырьевой и экспортный вес. `GBP/USD` защищён через `EUR/GBP` ↓. |
| **NK225** | Neutral | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range ⏸ | N/A | 60355.85 ⏸ | ⏸ Бар за 01.12: +0.47%. Слабая иена (`USD/JPY` 160.9) поддерживает экспортёров, но `NQ` ↓ и риск вербальных/реальных интервенций по иене делят драйверы поровну (правило слабого жёлтого). Бар неактуален для 02.12. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` в дампе. |
| **DXY** | Bullish | 0.72 | 🟢 Directional | Full | Long Priority | Neutral | 104.88 | **Ставки ФРС:** ожидание повышения в декабре и в начале 2027 (Reuters), `US10Y` 5.068%. `USD/JPY` +0.81%, `USD/CHF` +0.96%, `EUR/USD` −0.38%. Около 21-мес. максимума (CNBC). Контртренд: `AUD/USD` +0.41% и `USD/CAD` −0.29%. |
| **EUR/USD** | Bearish | 0.70 | 🟢 Directional | Full | Short Priority | Short | 1.0841 | −0.38% (High 1.0875 / Low 1.0835). Расчётный `EUR/GBP` ≈ 0.8334 (−0.14%) показывает, что слабее именно евро. COT: нетто-шорт EUR −122 904, но сокращён на +19 806 (риск шорт-сквиза). |
| **GBP/USD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.3009 | −0.25% при сильном USD, но по фильтру относительной силы фунт защищён расчётным `EUR/GBP` ↓ (шорт GBP/USD запрещён). Для лонга нет драйвера. |
| **USD/JPY** | Bullish | 0.72 | 🟢 Directional | Full | Long Priority | N/A | 160.897 | +0.81%, пробой 160 (CNBC), High 161.478. Рост доходностей `US10Y` и ставка ФРС усиливают дифференциал. JGB не в дампе. Риск интервенции вынесен в Levels. |
| **USD/CHF** | Bullish | 0.62 | 🟡 Supporting | Half | Long | N/A | 0.8495 | +0.96% (High 0.8511 / Low 0.8445): сила USD без подтверждения безопасных потоков. Нет данных по SNB и позиционированию CHF. |
| **AUD/USD** | Bullish | 0.62 | 🟡 Supporting | Half | Long | N/A | 0.6641 | +0.41% вопреки силе USD: `Copper` +2.61%, `Silver` +3.82%. Расчётный `AUD/NZD` ≈ 1.2239 (+0.45%) = AUD сильнейший Comdoll. |
| **NZD/USD** | Bearish | 0.64 | 🟡 Supporting | Half | Short | N/A | 0.5426 | −0.05% (High 0.5437 / Low 0.5416): единственный Comdoll без отскока. Расчётный `AUD/NZD` ↑ +0.45% подтверждает слабость NZD. Нет данных Fonterra/RBNZ в RAW. |
| **USD/CAD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.4239 | −0.29% при росте DXY: слабое подтверждение нефтью (WTI +0.16%, Brent −2.72% с недостоверным баром). Драйверы разнонаправлены. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `EUR/GBP` в дампе (расчётно EUR/USD ÷ GBP/USD ≈ 0.8334). |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/NZD` в дампе (расчётно ≈ 1.2239). |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть 3M 4.215% и 5Y 4.910%). |
| **US10Y** | Bullish (yield) | 0.68 | 🟡 Supporting | Half | Yield Up | N/A | 5.068% | +1.4 б.п. (High 5.089% / Low 5.044%). Ожидание повышения ставки ФРС. Выше 5% по заголовкам CNBC/Yahoo. Ограничение: Bund не в дампе, спред US-DE не посчитать. |
| **US30Y** | Bullish (yield) | 0.60 | 🟡 Supporting | Half | Yield Up | N/A | 5.419% | +0.4 б.п. (High 5.440% / Low 5.395%). Дальний конец растёт слабее 5Y (+2.3 б.п.): бэр-флэттенинг, спред 30Y−10Y 35.1 б.п. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе (в новостях доходности еврозоны растут). |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bullish | 0.76 | 🟢 Directional | Full | Long Priority | Long | 3668.5 | +1.12% (High 3706.0 / Low 3594.8) при росте DXY: Debasement Trade, шорт запрещён. COT: нетто-лонг 157 349 (−8 783 за неделю, данные от 24.11). Давление `US10Y` >5% не мешает росту. |
| **Silver** | Bullish | 0.79 | 🟢 Directional | Full | Long Priority | N/A | 44.435 | +3.82% (High 45.175 / Low 42.415): опережает золото, Gold/Silver ratio 82.56 против 84.76 накануне. Промышленный и монетарный спрос одновременно. |
| **Copper** | Bullish | 0.74 | 🟢 Directional | Full | Long Priority | N/A | 5.6475 | +2.61% (High 5.6895 / Low 5.5365): подтверждается ростом `AUD/USD`, `UK100`, `XLI` +0.64%. Новостей по PBoC в RAW нет. |
| **WTI** | Bullish | 0.60 | 🟡 Supporting | Half | Long | N/A | 86.55 | +0.16% (High 88.09 / Low 86.03): WSJ «Back-to-Back Gains on Middle East Tension», `XLE` +1.32%. Закрытие у нижней части диапазона тормозит уверенность. |
| **Brent** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 92.21 | −2.72%, но Last 92.21 ниже Low 94.45: недостоверный бар. Спред Brent−WTI 5.66 $ против 8.38 $ накануне. |
| **NatGas** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.52 | +1.00% (High 3.553 / Low 3.46): драйверов в RAW нет. |
| **VIX** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 18.78 | −2.49% (High 19.93 / Low 18.60): стресс по AI-сектору не перерос в системный. `MOVE` 91.34 спокоен. |
| **BTC** | Bearish | 0.55 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 59489.71 | −0.22%: давление доходностей >5%, но Fear & Greed 12 (Extreme Fear) сдерживает шорт (контрарно). Spot ниже Put wall 60 000 и Max Pain 60 000. |
| **ETH** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1667.46 | +0.35%, ETH/BTC ≈ 0.02803 (+0.57%) выше, но funding +0.0082% и L/S 3.23 показывают перегруз лонгов. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

#### 🟢 DXY — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +1.2 / [T2] +0.5 / [T3] +0.2 / [T4] +0.3 -> 72% (72% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` 5.068% (+1.4 б.п.), `5Y` 4.910% (+2.3 б.п.), `3M` 4.215% (+0.8 б.п.). Reuters ожидает повышения ставки ФРС в декабре и ещё раз в начале 2027 года. Рост ставки в сегменте 5Y быстрее, чем у 30Y (+0.4 б.п.) = рынок закладывает именно ужесточение, а не премию за срок.
- **2. Cross & Intermarket:** `EUR/USD` −0.38%, `USD/JPY` +0.81%, `USD/CHF` +0.96%, `GBP/USD` −0.25% подтверждают широкую силу USD. Контрсигналы: `AUD/USD` +0.41% (Copper/Silver) и `USD/CAD` −0.29%, поэтому уверенность ограничена 72%.
- **3. Commodities & Net Liquidity:** `Gold` +1.12% вместе с `DXY` = Debasement Trade. `WTI` +0.16% без ускорения. Net Liquidity N/A (нет FRED); TGA 1 031 763 млн $ на 30.11, динамики нет, поэтому влияние ликвидности не оценено.
- **4. COT & Sentiment:** EUR нетто-шорт −122 904 (+19 806 за неделю): шорты сокращаются, значит часть давления на DXY уже в цене и есть риск сквиза. `VIX` 18.78, `MOVE` 91.34 не показывают паники, спрос на USD идёт от ставок, а не от стресса.
- **5. Execution Plan:** Лонг на удержании выше Prev Close 104.72 (откат к 104.60), стоп под Low дня 104.598 (104.55), цель 104.904 (High), затем 105.21 (расчётная проекция диапазона дня). Отмена при возврате DXY под 104.598 и падении `US10Y` ниже 5.044%.

#### 🟢 EUR/USD — Directional Clarity (Short Priority)
- **Bull Bear Score:** `[T1] -1.0 / [T2] -0.7 / [T3] -0.1 / [T4] -0.2 -> 30% (70% Bearish)`
- **1. Rates & Monetary Driver:** USD получает поддержку от `US10Y` 5.068% и ожиданий повышения ставки ФРС. Доходности еврозоны тоже растут (WSJ), поэтому дифференциал расширяется не так сильно, как в сценарии одностороннего ралли USD. Bund не в дампе, спред US-DE не рассчитан. День насыщен речами ЕЦБ (Лане: «The euro yield curve: 2026 versus 2019», интервью Die Zeit; Вуйчич; Лагард), содержание в RAW не раскрыто.
- **2. Cross & Intermarket:** Расчётный `EUR/GBP` ≈ 0.8334 (−0.14%) против 0.8345 накануне: евро слабее фунта, давление двойное (`DXY` ↑ + `EUR/GBP` ↓), поэтому шорт `EUR/USD`, а не `GBP/USD`. Заголовок французского Мулена (EU joint Treasury) указывает на тему общей фискальной архитектуры, OAT/Bund в дампе N/A.
- **3. Commodities & Net Liquidity:** `Brent` ниже (бар недостоверен), `WTI` +0.16%. Энергетический фактор нейтрален для оценки евро. Net Liquidity N/A.
- **4. COT & Sentiment:** EUR нетто-шорт −122 904 (подтверждает направление), но +19 806 за неделю = закрытие шортов, риск контртрендового отскока. Высокий T3 не ставим.
- **5. Execution Plan:** Продажа на ретесте High 1.0875 (зона 1.0860–1.0875), стоп над Prev Close 1.0883, цель 1.0835 (Low дня), затем 1.0795 (расчётная проекция диапазона). Отмена при закрытии выше 1.0883.

#### 🟢 USD/JPY — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +1.2 / [T2] +0.7 / [T3] N/A / [T4] +0.3 -> 72% (72% Bullish)`
- **1. Rates & Monetary Driver:** Ожидание повышения ставки ФРС и `US10Y` 5.068% расширяют дифференциал против иены. CNBC: доллар вблизи 21-месячного максимума, иена пробила 160. Данные JGB и решения BoJ в RAW отсутствуют, поэтому T1 не доведён до максимума.
- **2. Cross & Intermarket:** `USD/CHF` +0.96% и `EUR/USD` −0.38% подтверждают силу USD, а не только слабость JPY. Иенные кроссы (EUR/JPY, GBP/JPY, NZD/JPY) в дампе отсутствуют, поэтому проверка аппетита к риску через кроссы невозможна. `Nikkei` ⏸ (01.12) +0.47% согласуется со слабой иеной.
- **3. Commodities & Net Liquidity:** Рост энергоносителей давит на торговый баланс Японии: `WTI` 86.55, `XLE` +1.32%. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по JPY не входит в дамп (только XAU и EUR), T3 = N/A. Главный риск — резкий откат при интервенции Минфина после пробоя 160 (в RAW подтверждённых вмешательств нет, риск не присваивается ☣️).
- **5. Execution Plan:** Лонг на откате к 160.415–160.60 (Low дня), стоп 160.35, цель 161.478 (High дня), затем 162.54 (расчётная проекция диапазона). Отмена при закрытии ниже Prev Close 159.611.

#### 🟢 Gold (GC=F) — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +1.0 / [T2] +0.9 / [T3] +0.4 / [T4] +0.3 -> 76% (76% Bullish)`
- **1. Rates & Monetary Driver:** Золото растёт на +1.12% вопреки `US10Y` >5% и ожиданию повышения ставки ФРС. Это Debasement Trade (фискальные риски и недоверие к фиату), а не классическая реакция на реальные ставки.
- **2. Cross & Intermarket:** Правило девиации сработало: `DXY` ↑ + `Gold` ↑ ⇒ шорт запрещён. `Silver` +3.82% и `Copper` +2.61% подтверждают общий металлический импульс. Gold/Silver ratio сузился до 82.56 (накануне 84.76).
- **3. Commodities & Net Liquidity:** Рост `WTI` (+0.16%) и `XLE` поддерживает инфляционный сценарий. Net Liquidity N/A; TGA 1 031 763 млн $ (30.11), динамика не известна.
- **4. COT & Sentiment:** Нетто-лонг некоммерческих 157 349, но −8 783 за неделю (отчёт от 24.11, устарел на 8 дней). Крупный лонг означает риск ликвидации при пробое Low 3594.8; широкий дневной диапазон (3594.8–3706.0, ≈3.0%) повышает волатильность.
- **5. Execution Plan:** Лонг на откате к Prev Close 3627.7 (зона 3627.7–3640.0), стоп 3590.0 (под Low 3594.8), цель 3706.0 (High дня), затем ≈3817 (+1 диапазон дня, расчётно). Отмена при закрытии ниже 3594.8.

#### 🟢 Silver (SI=F) — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +1.1 / [T2] +1.3 / [T3] N/A / [T4] +0.5 -> 79% (79% Bullish)`
- **1. Rates & Monetary Driver:** Серебро +3.82% при ставках >5%: сочетание монетарного (Debasement) и промышленного спроса перекрывает давление дисконтной ставки.
- **2. Cross & Intermarket:** Опережает золото (Gold/Silver 82.56 против 84.76), что характерно для risk-on в металлах. `Copper` +2.61% и `AUD/USD` +0.41% подтверждают циклический компонент.
- **3. Commodities & Net Liquidity:** `Copper` 5.6475, `WTI` 86.55 (+0.16%). Новостей по PBoC в RAW нет, китайский импульс не подтверждён. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по серебру не входит в дамп. Ход +3.82% за день создаёт риск быстрого откатного сквиза.
- **5. Execution Plan:** Лонг на откате к 43.80 (середина диапазона дня, расчётно), стоп 42.75 (под Prev Close 42.798), цель 45.175 (High), затем 46.50 (расчётная проекция). Отмена при закрытии ниже 42.415 (Low).

#### 🟢 Copper (HG=F) — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +0.8 / [T2] +1.2 / [T3] N/A / [T4] +0.4 -> 74% (74% Bullish)`
- **1. Rates & Monetary Driver:** Рост меди идёт вопреки `US10Y` 5.068% и силе `DXY`: рынок закладывает циклический спрос, а не дешёвые деньги.
- **2. Cross & Intermarket:** `AUD/USD` +0.41%, `UK100` +1.29%, `XLI` +0.64% и `EU50` +1.19% подтверждают циклический импульс. Расчётный `AUD/NZD` +0.45%.
- **3. Commodities & Net Liquidity:** Параллельный рост `Silver` (+3.82%) и `Gold` (+1.12%). Китайских драйверов (PBoC, HSI) в RAW нет: HSI N/A, поэтому правило «HSI ↑ + AUD/NZD ↓» проверить нельзя.
- **4. COT & Sentiment:** COT по меди не входит в дамп. Дневной ход +2.61% близок к перерастяжению.
- **5. Execution Plan:** Лонг на откате к 5.60–5.62, стоп 5.530 (под Low 5.5365), цель 5.6895 (High), затем 5.84 (расчётная проекция диапазона дня). Отмена при закрытии ниже Prev Close 5.504.

#### 🟡 NQ=F — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.7 / [T2] -0.5 / [T3] N/A / [T4] -0.2 -> 36% (64% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` 5.068% и ожидание повышения ставки ФРС поднимают дисконтную ставку для long-duration техсектора. Катализатор дня — идиосинкратический: критика Конгресса в адрес Nvidia/Huang (допрос юрисконсульта Teter; Lutnick выступит в Senate Banking 17.12).
- **2. Cross & Intermarket:** `NQ=F` −0.59% против `ES=F` −0.03% и `RTY=F` +0.43%: слабость локализована в техсекторе (`XLK` −0.57% при `XLU` +1.47%). Ротация в защитные и цикличные сектора, а не выход из риска: `VIX` падает до 18.78.
- **3. Commodities & Net Liquidity:** Net Liquidity N/A; TGA 1 031 763 млн $ (30.11). Рост металлов и энергии не добавляет поддержки техсектору.
- **4. COT & Sentiment:** COT по NQ не входит в дамп. Статус Supporting, а не Directional, из-за локальности драйвера и падающего VIX.
- **5. Execution Plan:** Продажа на отскоке в зону 27480–27553.0 (High дня), стоп 27575.0 (над Prev Close 27563.25), цель 27233.75 (Low дня), затем 27074 (расчётно, −0.5 диапазона). Отмена при закрытии выше 27563.25.

#### 🟡 UK100 — Supporting (Long Priority, Half Risk)
- **Bull Bear Score:** `[T1] +0.6 / [T2] +0.8 / [T3] N/A / [T4] +0.4 -> 68% (68% Bullish)`
- **1. Rates & Monetary Driver:** Доходности Gilt в дамп не входят. Косвенно: рынок облигаций еврозоны и США растёт на ожиданиях ужесточения (WSJ), однако FTSE +1.29% показывает отсутствие давления дисконтной ставки на индекс.
- **2. Cross & Intermarket:** Слабый GBP (`GBP/USD` −0.25%) поддерживает экспортёров с валютной выручкой. Расчётный `EUR/GBP` ↓ подтверждает, что фунт устойчивее евро. Европейские индексы синхронны (`EU50` +1.19%, `DAX` +0.95%).
- **3. Commodities & Net Liquidity:** Рост `Copper` +2.61%, `Gold` +1.12%, `Silver` +3.82% поддерживает сырьевой и добывающий вес индекса. `WTI` +0.16%, `XLE` +1.32%. Brent −2.72% с недостоверным баром не учитываем.
- **4. COT & Sentiment:** COT по UK100 не входит в дамп. Ограничение Directional: Gilt и BoE не покрыты RAW.
- **5. Execution Plan:** Лонг на откате к 10865.4 (середина диапазона дня, расчётно), стоп 10785.4 (Prev Close / Low), цель 10945.25 (High дня), затем 11025 (расчётно, +0.5 диапазона). Отмена при закрытии ниже 10785.4.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-02 19:35:54 Kiev; значения внутри сессии. ⏸ `Nikkei 225` — бар за 2026-12-01. Новости: 60 позиций RSS; сбоев активов 0, устаревших 1.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) | 4.215% | +0.8 | 4.218 | 4.210 |
| US05Y (`^FVX`) | 4.910% | +2.3 | 4.930 | 4.892 |
| **US10Y** (`^TNX`) | **5.068%** | +1.4 | 5.089 | 5.044 |
| **US30Y** (`^TYX`) | **5.419%** | +0.4 | 5.440 | 5.395 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** 85.3 б.п. (+0.6 б.п.; накануне 84.7). Расчётно: 10Y−5Y = 15.8 б.п., 30Y−10Y = 35.1 б.п., 5Y−3M = 69.5 б.п. **OAT/Bund:** N/A. Кривая бэр-флэттенится: рост 5Y (+2.3 б.п.) опережает 30Y (+0.4 б.п.).
- **TGA (Treasury DTS, closing):** 1 031 763 млн $ на 2026-11-30 (динамика к предыдущему значению N/A). **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** | 104.8800 | +0.15% | 104.9040 | 104.5980 |
| EUR/USD | 1.0841 | −0.38% | 1.0875 | 1.0835 |
| GBP/USD | 1.3009 | −0.25% | 1.3036 | 1.3002 |
| USD/JPY | 160.8970 | +0.81% | 161.4780 | 160.4150 |
| USD/CHF | 0.8495 | +0.96% | 0.8511 | 0.8445 |
| AUD/USD | 0.6641 | +0.41% | 0.6651 | 0.6609 |
| NZD/USD | 0.5426 | −0.05% | 0.5437 | 0.5416 |
| USD/CAD | 1.4239 | −0.29% | 1.4275 | 1.4212 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8334 | ≈−0.14% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2239 | ≈+0.45% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

**CFTC COT (non-commercial net, отчёт от 2026-11-24):**
- **XAU:** нетто-лонг **157 349** (−8 783 за неделю): лонги сокращаются, но позиция крупная.
- **EUR:** нетто-шорт **−122 904** (+19 806 за неделю): шорты сокращаются. Остальные рынки в дамп не входят (N/A). Данные устарели на 8 дней относительно даты лога.

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7413.25 | −0.03% | 7438.25 | 7380.50 |
| NQ=F | 27401.50 | −0.59% | 27553.00 | 27233.75 |
| RTY=F | 2783.10 | +0.43% | 2791.50 | 2762.90 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX | 25801.24 | +0.95% | 25840.18 | 25568.54 |
| EU50 | 6210.59 | +1.19% | 6223.29 | 6139.71 |
| UK100 | 10924.10 | +1.29% | 10945.25 | 10785.49 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| ⏸ Nikkei 225 (бар 01.12) | 60355.85 | +0.47% | 60537.00 | 59631.89 |

| Сектор | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 164.59 | −0.57% | 164.905 | 162.34 |
| XLF (Financials) | 57.345 | +0.89% | 57.5601 | 56.93 |
| XLE (Energy) | 63.925 | +1.32% | 64.235 | 63.53 |
| XLU (Utilities) | 44.535 | +1.47% | 44.60 | 43.97 |
| XLI (Industrials) | 171.10 | +0.64% | 172.24 | 169.75 |
| XLV (Health Care) | 183.45 | +1.47% | 184.95 | 181.91 |

- **Ротация:** `XLK` отстаёт от `XLU`/`XLV` на ≈2.0 п.п. `NQ=F` отстаёт от `RTY=F` на ≈1.0 п.п. Европа опережает США.

**Volatility, Metals & Energy:**
- **VIX:** 18.78 (−2.49%; High 19.93 / Low 18.60). **MOVE:** 91.3379 (+0.87%; High 91.452 / Low 90.6976).
- **Gold:** 3668.5 (+1.12%; High 3706.0 / Low 3594.8). **Silver:** 44.435 (+3.82%; High 45.175 / Low 42.415). **Gold/Silver ratio:** 82.56 (накануне 84.76). **Copper:** 5.6475 (+2.61%; High 5.6895 / Low 5.5365).
- **WTI:** 86.55 (+0.16%; High 88.09 / Low 86.03). **Brent:** 92.21 (−2.72%; High 96.55 / Low 94.45; Last ниже Low, бар недостоверен). **Brent−WTI:** 5.66 $ (накануне 8.38 $). **NatGas:** 3.52 (+1.00%; High 3.553 / Low 3.46).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD (Yahoo):** 59 489.71 (−0.22%; High 60 433.88 / Low 59 248.05). **ETH-USD:** 1 667.46 (+0.35%; High 1 688.86 / Low 1 656.13). **ETH/BTC:** ≈0.02803 (накануне ≈0.02787, +0.57%).
- **Crypto Fear & Greed:** **12 — Extreme Fear** (вчера 12).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 59 540.90 | +0.0033% (≈3.6% годовых, расчётно) | 69 736 | 4 152 | −1.15% | 2.19 (≈69% лонгов) | 3 019.98 (≈5.1% цены) |
| ETHUSDT | 1 669.29 | +0.0082% (≈9.0% годовых, расчётно) | 760 464 | 1 269 | +2.87% | 3.23 (≈76% лонгов) | 95.16 (≈5.7% цены) |

| Deribit (экспирация 2026-12-03) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 60 417 | 64 000 | 60 000 | 60 000 | 0.78 | 374 970 |
| ETH | 1 668 | 1 680 | 1 660 | 1 680 | 0.61 | 1 659 829 |

- **Интерпретация:** BTC (Bybit 59 540.90) находится ниже Put wall/Max Pain 60 000, потолок опционов 64 000. Underlying Deribit (60 417) выше спота Bybit из-за разного момента снимка. ETH (1 669.29) между Put wall 1 660 и Call wall/Max Pain 1 680; P/C 0.61 указывает на call-перекос. Лонги переполнены (L/S 2.19 и 3.23) при Extreme Fear, это риск лонг-сквиза при потере 60 000 и 1 660. Экспирация завтра повышает пиннинг к Max Pain.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1:** `DXY` ↑ (+0.15%) + `Gold` ↑ (+1.12%) + `Silver` ↑ (+3.82%): Debasement Trade. **Шорт золота запрещён.**
- **Divergence #2:** `US10Y` ↑ (5.068%) + `RTY=F` ↑ / европейские индексы ↑ при `NQ=F` ↓: рост доходностей бьёт точечно по AI/техсектору. Шорт `NQ` ограничен Half Risk до подтверждения падением `ES`/`RTY`.
- **Divergence #3:** `DXY` ↑ + `AUD/USD` ↑ (+0.41%) + `Copper` ↑ (+2.61%): товарный блок игнорирует USD; расчётный `AUD/NZD` ≈ 1.2239 (+0.45%) делает `NZD/USD` слабейшим Comdoll.
- **Divergence #4:** `WTI` +0.16% vs `Brent` −2.72% с Last 92.21 ниже Low 94.45: аномалия данных, Brent No Trade. Правило «Oil ↑ + GER40 ↑» формально не сработало (Brent ↓), мониторинг WTI.
- **Divergence #5:** `USD/CAD` ↓ (−0.29%) при `DXY` ↑ и плоской `WTI`: нефтяное подтверждение CAD отсутствует.
- **Divergence #6:** `VIX` ↓ (−2.49%) при `NQ` ↓ (−0.59%): стресс AI-сектора не системный.
- **Divergence #7:** `BTC` под давлением доходностей при Fear & Greed 12 (Extreme Fear) и переполненных лонгах (L/S 2.19): контрсигнал против шорта, поэтому `BTC` Conflicted.
- **Правило HSI ↑ + NZD/AUD ↓:** не проверяется, HSI в дампе N/A.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** US-индексы и фьючерсы (ES, NQ, RTY), DAX, EU50, UK100, Nikkei ⏸ (01.12), DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, золото, серебро, медь, WTI, Brent, NatGas, VIX, MOVE, 3M/5Y/10Y/30Y, спред 10Y−3M, секторные ETF, BTC, ETH, Bybit, Deribit, Fear & Greed, TGA, COT (XAU, EUR).
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, EUR/GBP и AUD/NZD (даны только расчётно в тексте), USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, календарь событий, COT по остальным рынкам.
- **Качество данных:** бар Brent (Last ниже Low) недостоверен; COT от 24.11 устарел; Nikkei ⏸ за 01.12; значения Last внутри сессии на 19:35 Kiev.
- Скоринг T3 (COT) выставлен только для Gold, EUR/USD и DXY; для остальных активов T3 = N/A.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** N/A
- **Move %:** 0.00%

⏰ 2026-12-02 19:30: ECB press: Boris Vujčić: Effective macroprudential policy in an uncertain world.
⏰ 2026-12-02 19:26: CNBC: Lutnick will sit for 'transcribed interview' about Nvidia before Senate banking on Dec. 17.
⏰ 2026-12-02 18:56: CNBC: Nvidia counsel Teter sits for Capitol Hill grilling as lawmakers probe Huang spy scandal.
⏰ 2026-12-02 18:22: WSJ (Google News): Treasury, Eurozone Bond Yields Rise on Equity Gains, Interest-Rate Hike Prospects.
⏰ 2026-12-02 18:00: ECB press: Philip R. Lane: Interview with Die Zeit.
⏰ 2026-12-02 17:25: CNBC: Private companies added 76,000 jobs in November, close to expectations.
⏰ 2026-12-02 17:00: WSJ (Google News): Crude Posts Back-to-Back Gains on Middle East Tension.
⏰ 2026-12-02 17:00: ECB press: Philip R. Lane: The euro yield curve: 2026 versus 2019.
⏰ 2026-12-02 16:49: Yahoo Finance (Google News): Bitcoin Pressured As Treasury Yields Rise Above 5%.
⏰ 2026-12-02 15:49: Reuters (Google News): Fed to raise interest rates this month and again early next year.
⏰ 2026-12-02 15:15: Investor's Business Daily (Google News): Dow Jones Futures Rise, Techs Fall As Lawmakers Rip Nvidia CEO Jensen Huang; Warren Buffett Dies At 96.
⏰ 2026-12-02 11:31: CNBC (Google News): 10-year Treasury yield holds above 5% as traders look ahead to jobs data.
⏰ 2026-12-02 06:36: CNBC (Google News): Dollar holds near 21-month high on Fed bets as yen breaches 160.
⏰ 2026-12-02 04:36: Reuters (Google News): Indian shares extend losses as high crude, US yields intensify profit-taking.
