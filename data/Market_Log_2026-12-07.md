---
id: "2026-12-07-LOG"
date: "2026-12-07"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.57
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 104.678
us10y_yield: 5.014
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 22.74
move_index: 94.94
sp500_futures: 7273.0
nasdaq_futures: 26633.75
dow_futures: N/A
eu50_index: 6191.27
gold_spot: 3780.10
wti_crude: 83.38
btc_price: 46650.61
net_liquidity: N/A
total_assets: 43
directional_count: 2
supporting_count: 15
conflicted_count: 26
tags:
  - trading/market-log
  - macro/v14-matrix
---

# 📊 Market Context Log — 2026-12-07 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-07 16:16:26 (Kiev), это примерно 09:16 по Нью-Йорку. Европейская сессия идёт, кэш-сессия США ещё не открыта. Значения Last по фьючерсам и FX текущие, а не итоговые закрытия. Понедельник.
> - ⏸ Последний бар секторных ETF (`XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV`) датирован **2026-12-04** (закрытие пятницы). Все цифры по ним в логе относятся к 04.12. `^MOVE` датирован 07.12, ⏸ к нему не применяется.
> - Не входят в дамп: YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity (FRED), календарь событий. `EUR/GBP` и `AUD/NZD` посчитаны расчётно из мажоров.
> - Дата решения ФРС и отчёта Nvidia в RAW указана только как «на этой неделе», точной даты нет.
> - Brent: Last 92.23 внутри дневного диапазона 91.21–93.48, аномалий нет, но объём низкий (10 002 против 72 022 у WTI).
> - COT от 2026-12-01 (6 дней до даты лога). TGA на 2026-12-03, динамики к предыдущему значению в RAW нет.
> - Deribit: экспирация BTC и ETH 2026-12-08 (завтра).
> - Статус дампа: assets_failed 0, assets_stale 6 (секторные ETF), новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Рынок на **7 декабря 2026 года** (срез 16:16 Kiev, до открытия кэш-сессии США) находится в режиме **«ожидание ястребиной ФРС + risk-off в техсекторе + слабый доллар + нефть на геополитике»**. Падение сосредоточено в технологиях: `NQ=F` 26633.75 (−1.13%, High 27120.00, Low 26580.75) против `ES=F` 7273.00 (−0.44%) и `RTY=F` 2765.20 (−0.30%). Последний бар по `XLK` (⏸ 04.12) −3.76%, то есть отскок техсектора пятницы не удержался. Катализаторы в новостях:
- Nvidia: «Stocks Fluctuate as Nvidia Keeps Traders Cautious» (Bloomberg, 16:04), «Stocks fall before Nvidia earnings, Fed meeting» (Reuters, 14:51), «These were the Nvidia dip buyers» (Axios, 14:33).
- Корпоративные новости: Tesla и SpaceX прекратили переговоры о слиянии из-за разрыва в оценке (CNBC 16:01, Investing.com 16:07). Verizon покупает Fidium за 6.5 млрд $ (Investing.com 16:06).

**Ставка и ФРС.** Главный макро-фактор дня: рынок ожидает повышения ставки на этой неделе. Yahoo Finance: «The Fed is set to raise rates this week. Its next move is less clear» (14:00). NYT: «As the Fed Prepares to Raise Rates Again» (12:03). Reuters: «Treasury yields hold steady ahead of Fed decision» (CNBC, 11:54). Одновременно президент Трамп требует «giant» cut и говорит, что реальной инфляции нет (AP 07:01, Fortune 13:59). Это политическое давление на ФРС добавляет неопределённости. Точной даты решения в RAW нет, поэтому ⏸ Wait Event формально не присвоен. Если дата подтвердится в ближайшие часы, все ставочные и индексные сетапы переводятся в ⏸. Сейчас USD-сделки ограничены Half.

**Доходности** (бары 07.12) немного снижаются на длинном конце, короткий конец растёт:
- `3M` 4.223% (+0.5 б.п.), `5Y` 4.844% (−1.5 б.п., High 4.844 / Low 4.832), `US10Y` 5.014% (−0.8 б.п., High 5.016 / Low 5.002), `US30Y` 5.378% (0.0 б.п., High 5.380 / Low 5.367).
- Спред 10Y−3M сузился до 79.1 б.п. (−1.3 б.п., накануне 80.4). Рост 3M закладывает повышение ставки, падение 5Y показывает, что рынок частично отыгрывает риск роста. Кривая стипнится от короткого конца: 30Y−5Y расширился до 53.4 б.п. (+1.5 б.п.).
- `VIX` 22.74 (+4.94%, High 22.91 / Low 21.33): индикатор у дневного максимума, страх растёт. `MOVE` 94.94 (+4.98%, с 90.43): волатильность облигаций растёт вместе с VIX, внутридневных данных по MOVE в дампе нет.

**Доллар и FX.** `DXY` 104.678 (−0.21%, High 105.056 / Low 104.562) слабеет. Слабость доллара широкая, но неравномерная:
- Сильнейший мажор: `EUR/USD` 1.0866 (+0.49%, High 1.0880 / Low 1.0817). `GBP/USD` 1.2986 (+0.15%).
- Слабее всех против USD: `AUD/USD` 0.6590 (−0.46%). `USD/JPY` 160.415 (−0.32%) и `USD/CAD` 1.4219 (−0.38%) тоже снижаются, то есть иена и канадский доллар укрепляются. `USD/CHF` 0.8527 (−0.01%) стоит.
- `NZD/USD` 0.5398 (+0.16%) растёт. Расчётный `AUD/NZD` ≈1.2208 (−0.62%, накануне ≈1.2285): AUD слабее NZD. `EUR/GBP` расчётно ≈0.8367 (+0.34%): евро укрепляется и к фунту.

**Сырьё.** Нефть растёт на геополитике. Reuters: «Oil rises as tanker attacks add to supply concerns» (15:07). WSJ: «Oil Prices Pare Gains as Traders Weigh Renewed Middle East Supply Concerns» (14:56). `WTI` 83.38 (+0.28%, High 84.86 / Low 82.83), `Brent` 92.23 (+0.65%, High 93.48 / Low 91.21). Спред Brent−WTI расширился до 8.85 $ (накануне 8.48). `NatGas` 3.486 (−2.73%) падает без новостей в RAW. Металлы слабее: `Gold` 3780.10 (−0.08%, High 3847.80 / Low 3774.50, Last у нижней части диапазона), `Silver` 45.14 (−1.19%, High 47.415 / Low 45.085), `Copper` 5.563 (−0.27%). Gold/Silver ≈83.7 (накануне ≈82.8): серебро отстаёт.

**Акции вне США.** Европа снижается умеренно: `DAX` 25814.94 (−0.39%, High 25936.01 / Low 25781.76), `EU50` 6191.27 (−0.17%), `UK100` 10972.00 (−0.04%). DAX слабее остальных, сильный евро и дорогая нефть бьют по экспорту и издержкам. `Nikkei 225` 59623.36 (−0.54%, High 60737.57 / Low 59328.76) следует за техсектором США и сильной иеной. `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе отсутствуют.

**Крипта.** `BTC-USD` 46650.61 (+0.52%, High 48650.57 / Low 45856.26), `ETH-USD` 1458.99 (+1.94%, High 1511.95 / Low 1416.40). `ETH/BTC` ≈0.03128 (+1.42%): эфир опережает биткоин даже при слабом NQ. **Crypto Fear & Greed = 6 (Extreme Fear)**, вчера 8, то есть страх чуть усилился. Bybit: funding почти нулевой (BTC +0.0004%, ETH +0.0015%), L/S 2.63 и 3.07, лонгов около 72–75%. OI растёт на +5.43% (BTC) и +4.49% (ETH), то есть новые лонги открываются на ростe цены. Deribit: `Max Pain` BTC 47 000 чуть выше спота (46 597), Call wall 50 000, Put wall 38 000.

**Ликвидность.** TGA 888 126 млн $ на 03.12 (предыдущего значения в RAW нет). Net Liquidity N/A. Фон по ставкам и ликвидности ФРС в RAW отсутствует, поэтому T1 по USD опирается только на короткую ставку (3M) и доходности.

**Прочие новости дня:** OECD ожидает стагфляционного шока (вчерашний фон), Trump ведёт кампанию против ставки, Bloomberg: «Wall Street Enters a New Sleepless Era» (13:27), CNBC: «Stock trading is moving toward 24/7» (16:10). Ни одна из этих новостей не меняет направленный вектор сама по себе.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` Bearish (56%) ──► **Weakest FX against USD:** `AUD/USD` (−0.46%), с подтверждением расчётного `AUD/NZD` ↓ (−0.62%). **Strongest FX:** `EUR/USD` (+0.49%), подтверждён кроссом `EUR/GBP` ↑ (+0.34%). `USD/JPY` и `USD/CAD` укрепляют иену и CAD на risk-off и росте нефти. `NZD/USD` сильнее `AUD/USD`, то есть NZD — приоритетный лонг среди Comdolls против AUD.
- **Equities Transmission:** Nvidia / отчёты по AI и отмена слияния Tesla–SpaceX ──► `NQ=F` ↓ (−1.13%) ──► `Nikkei` ↓ (−0.54%) и `DAX` ↓ (−0.39%). `ES=F` −0.44%, `RTY=F` −0.30%: слабость сконцентрирована в технологиях, а не во всём рынке. `XLK` (⏸ 04.12) −3.76% против `XLV` +1.57%: ротация из техсектора уже в процессе.
- **Divergence Alerts:** (1) `NQ` −1.13% при `DXY` −0.21% и падении 10Y: снижение доходностей не спасает техсектор, как и в прошлых сессиях. (2) `Gold` −0.08% при слабом `DXY` и росте 3M: рынок закладывает ставку, а не доллар. (3) `Silver` −1.19% против `Gold` −0.08%: отставание серебра, Gold/Silver вырос до ≈83.7. (4) `VIX` +4.94% и Last у High 22.91: страх растёт перед открытием США. (5) `ETH/BTC` ↑ (+1.42%) при `F&G` 6 и L/S 3.07: альт-спрос на фоне переполненных лонгов. (6) `AUD/USD` ↓ при `NZD/USD` ↑: AUD-специфическая слабость.

---

### 🚥 Daily Signal Matrix (38+ Assets)

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bearish | 0.60 | 🟡 Supporting | Half | Short Priority | N/A | 7273.00 | −0.44% (High 7331.00 / Low 7264.00), Last в нижних ≈13% диапазона. Давит `NQ` (−1.13%), `VIX` +4.94%, ожидание повышения ФРС на этой неделе. `RTY` −0.30%. |
| **NQ=F** | Bearish | 0.74 | 🟢 Directional | Full | Short Priority | N/A | 26633.75 | −1.13% (High 27120.00 / Low 26580.75), Last в нижних ≈10% диапазона. Nvidia под вопросом, Tesla–SpaceX без слияния, `ES` и `RTY` слабее, `Nikkei` −0.54%. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 2765.20 | −0.30% (High 2783.70 / Low 2758.40). Меньше зависит от техсектора, но ставочный риск и `VIX` не дают направления. |
| **EU50** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 6191.27 | −0.17% (High 6217.90 / Low 6179.84). `EUR/USD` +0.49% и рост Brent бьют по экспорту и издержкам в равной мере. FRA40 и OAT/Bund нет. |
| **DAX** | Bearish | 0.62 | 🟡 Supporting | Half | Short Priority (rally) | N/A | 25814.94 | −0.39% (High 25936.01 / Low 25781.76), худший из европейских индексов (`EU50` −0.17%, `UK100` −0.04%). Сильный евро и Brent +0.65% давят. Перенос слабости `NQ`. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. |
| **UK100** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10972.00 | −0.04% (High 10996.24 / Low 10956.09). Рост Brent и слабый USD поддерживают энергосектор, но `EUR/GBP` ↑ (+0.34%) и отсутствие Gilt дают ровный фон. |
| **NK225** | Bearish | 0.61 | 🟡 Supporting | Half | Short Priority | N/A | 59623.36 | −0.54% (High 60737.57 / Low 59328.76), Last в нижней трети. `USD/JPY` −0.32% (сильная иена) давит на экспортёров. Перенос слабости `NQ`. BoJ и JGB в дампе нет. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` в дампе. |
| **DXY** | Bearish | 0.56 | 🟡 Supporting | Half | Short on Rally | N/A | 104.6780 | −0.21% (High 105.0560 / Low 104.5620). Рост 3M (+0.5 б.п.) закладывает ставку, но `EUR/USD` +0.49% и `GBP/USD` +0.15% подтверждают слабость доллара. Нет полного края. |
| **EUR/USD** | Bullish | 0.72 | 🟢 Directional | Full | Long Priority | Short (−95 094, сокращается) | 1.0866 | +0.49% (High 1.0880 / Low 1.0817), сильнейший мажор. `EUR/GBP` ↑ (+0.34%), `DXY` −0.21%. COT: шорты сократились на +27 810, возможен сквиз. |
| **GBP/USD** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.2986 | +0.15% (High 1.3021 / Low 1.2977), Last у нижней ≈20% диапазона. Слабее евро (`EUR/GBP` ↑). Gilt и BoE в дампе нет. |
| **USD/JPY** | Bearish | 0.61 | 🟡 Supporting | Half | Short Priority | N/A | 160.4150 | −0.32% (High 160.9850 / Low 160.2690). Risk-off (`NQ` −1.13%, `Nikkei` −0.54%) и падение 5Y ведут к спросу на иену. Last у нижней ≈20% диапазона. JGB и BoJ в дампе нет. |
| **USD/CHF** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8527 | −0.01% (High 0.8538 / Low 0.8503). Франк не реагирует на слабость доллара. SNB в дампе нет. |
| **AUD/USD** | Bearish | 0.61 | 🟡 Supporting | Half | Short Priority | N/A | 0.6590 | −0.46% (High 0.6608 / Low 0.6574). Расчётный `AUD/NZD` ≈1.2208 (−0.62%): AUD слабее NZD. `Silver` −1.19% и `Copper` −0.27% подтверждают ослабление сырьевой группы. PBoC и RBA в дампе нет. |
| **NZD/USD** | Bullish | 0.59 | 🟡 Supporting | Half | Long Priority | N/A | 0.5398 | +0.16% (High 0.5409 / Low 0.5372), Last у верхней ≈70% диапазона. NZD сильнее AUD (`AUD/NZD` ↓). Данных RBNZ и Fonterra нет, поэтому Half. |
| **USD/CAD** | Bearish | 0.58 | 🟡 Supporting | Half | Short on Rally | N/A | 1.4219 | −0.38% (High 1.4238 / Low 1.4194). Рост WTI и Brent поддерживает CAD. Падение `DXY` подтверждает. Данных по занятости в Канаде в дампе нет. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `EUR/GBP` в дампе (расчётно EUR/USD ÷ GBP/USD ≈ 0.8367, ≈+0.34%). |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/NZD` в дампе (расчётно AUD/USD ÷ NZD/USD ≈ 1.2208, ≈−0.62%). |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть 3M 4.223% и 5Y 4.844%). |
| **US10Y** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.014% | −0.8 б.п. (High 5.016% / Low 5.002%). Ставка ФРС вверх (3M +0.5 б.п.), падение 5Y и risk-off вниз. Пограничная зона 52%. Bund нет, спред US-DE не посчитать. |
| **US30Y** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.378% | 0.0 б.п. (High 5.380% / Low 5.367%). Длинный конец не следует за короткой ставкой: 30Y−5Y +1.5 б.п. Направления нет. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bearish | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | Long (151 238, −6 111) | 3780.10 | −0.08% (High 3847.80 / Low 3774.50), Last у нижней ≈8% диапазона, ниже Prev 3783.30. Ослабление USD не даёт поддержки: рынок закладывает ставку. COT: нетто-лонг сокращается (данные от 01.12). Края нет. |
| **Silver** | Bearish | 0.62 | 🟡 Supporting | Half | Short on Rally | N/A | 45.140 | −1.19% (High 47.415 / Low 45.085), Last у нижнего края. Gold/Silver ≈83.7 (накануне ≈82.8). `Copper` −0.27%. Диапазон ≈5%, поэтому Half. |
| **Copper** | Bearish | 0.60 | 🟡 Supporting | Half | Short Priority | N/A | 5.563 | −0.27% (High 5.7085 / Low 5.554), Last у Low (≈6% диапазона). `AUD/USD` −0.46% подтверждает слабость промышленного спроса. Данных PBoC в RAW нет. |
| **WTI** | Bullish | 0.56 | 🟡 Supporting | Half | Long on Dip | N/A | 83.38 | +0.28% (High 84.86 / Low 82.83), Last в нижней трети (≈27%). Tanker attacks и опасения по Ближнему Востоку поддерживают. `USD/CAD` ↓ подтверждает. Ограничитель: ставка и risk-off. |
| **Brent** | Bullish | 0.56 | 🟡 Supporting | Half | Long on Dip | N/A | 92.23 | +0.65% (High 93.48 / Low 91.21). Brent−WTI шире (8.85 $ против 8.48). Объём низкий (10 002), поэтому Half. |
| **NatGas** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.486 | −2.73% (High 3.544 / Low 3.472). Драйверов в RAW нет. Падение газа при росте нефти: расхождение без объяснения. |
| **VIX** | Bullish (vol) | 0.62 | 🟡 Supporting | Half | Vol Watch | N/A | 22.74 | +4.94% (High 22.91 / Low 21.33), Last у High (≈89% диапазона). Волатильность растёт вместе с risk-off в техсекторе и ожиданием ставки. |
| **MOVE Index** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 94.94 | +4.98% (с 90.43). High и Low равны Last, внутридневного диапазона нет. Рост согласован с VIX, направления облигаций не задаёт. |
| **Crypto Fear & Greed** | Neutral (contrarian) | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 6 (Extreme Fear) | Индекс снизился с 8 до 6, рост BTC и ETH страх не отыгрывает. Контрарный сигнал не подтверждён, поэтому Conflicted. |
| **BTC-USD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 46650.61 | +0.52% (High 48650.57 / Low 45856.26). Спот ниже Deribit Max Pain 47 000 (+0.9%), Call wall 50 000 (+7.3%). Bybit L/S 2.63 (≈72% лонгов), funding +0.0004%. Экспирация 08.12 тянет вверх, NQ давит вниз. |
| **ETH** | Bullish | 0.58 | 🟡 Supporting | Half | Long Priority | N/A | 1458.99 | +1.94% (High 1511.95 / Low 1416.40), Last у середины диапазона. Опережает BTC (ETH/BTC +1.42%). Bybit L/S 3.07 (≈75% лонгов), funding +0.0015%: переполнение лонгов ограничивает до Half. |
| **ETH/BTC** | Bullish | 0.57 | 🟡 Supporting | Half | Long Priority | N/A | ≈0.03128 | +1.42% (расчёт ETH-USD ÷ BTC-USD, накануне ≈0.03084). Альт-спрос сохраняется при падении NQ. `F&G` 6 и крайний L/S ограничивают. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

#### 🟢 NQ=F — Directional Clarity (Short Priority)
- **Bull Bear Score:** `[T1] -0.8 / [T2] -1.2 / [T3] N/A / [T4] -0.4 -> 26% (74% Bearish)`
- **1. Rates & Monetary Driver:** Рынок закладывает повышение ставки ФРС на этой неделе: `3M` +0.5 б.п. до 4.223% (Yahoo Finance, NYT). Падение `US10Y` (−0.8 б.п. до 5.014%) и `5Y` (−1.5 б.п.) смягчает давление на длинную дюрацию, но не помогает технологиям, потому что доминирует риск по AI и Nvidia. Требование Трампа о «giant» cut добавляет политический риск для ФРС. T1 ограничен −0.8, а не −1.5, из-за облегчения в длинном конце.
- **2. Cross & Intermarket:** `NQ` −1.13% против `ES` −0.44%, `RTY` −0.30%, `DAX` −0.39% и `Nikkei` −0.54%: слабость специфична для мегакэпов. `VIX` +4.94% до 22.74 (Last у High 22.91) подтверждает risk-off. `USD/JPY` −0.32% (сильная иена) тоже указывает на защитный спрос. Новости: Tesla и SpaceX прекратили слияние (CNBC 16:01), Nvidia под давлением трейдеров (Bloomberg 16:04).
- **3. Commodities & Net Liquidity:** Нефть растёт (`WTI` +0.28%, `Brent` +0.65%) на перебоях с танкерами, это повышает инфляционные ожидания и усиливает давление на дюрацию технологий. `Gold` −0.08% и `Silver` −1.19% не дают защитной поддержки. Net Liquidity N/A (FRED не в дампе); TGA 888 126 млн $ на 03.12, динамики нет.
- **4. COT & Sentiment:** COT по NQ в дампе отсутствует, поэтому T3 N/A. `F&G` 6 (Extreme Fear) и `VIX` 22.74 показывают, что страх уже в цене. Риск: `Last` 26633.75 лишь на 53 п. выше `Low` 26580.75, возможен технический отскок на открытии США. Nvidia earnings и решение ФРС на этой неделе, даты в RAW нет.
- **5. Execution Plan:** Продажа на отскоке в зону 26850.4 (середина диапазона High/Low) – 26937.75 (Prev Close). Стоп 27125.0 (над High 27120.0). Цель 26580.75 (Low дня), затем 26311.1 (Low − 0.5 диапазона 539.25, расчётно). Отмена при закрытии выше 26937.75. Risk Full (1.0x); если дата FOMC или Nvidia подтвердится в ближайшие часы, перевести в ⏸ Wait Event (0.0x до релиза).

#### 🟢 EUR/USD — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +0.5 / [T2] +1.0 / [T3] +0.4 / [T4] +0.3 -> 72% (72% Bullish)`
- **1. Rates & Monetary Driver:** `DXY` −0.21% до 104.678 и `US10Y` −0.8 б.п. ослабляют доллар. Ожидание повышения ФРС на этой неделе (Yahoo Finance) ограничивает T1 значением +0.5. ЕЦБ: Де Кос (будущий глава ЕЦБ) видит инфляцию, которую тянут в разные стороны (Investing.com 16:06). Это без сигнала по ставке, поэтому нейтрально. Bund в дампе отсутствует.
- **2. Cross & Intermarket:** `EUR/USD` +0.49% (1.0866), сильнейший мажор. Расчётный `EUR/GBP` ≈0.8367 (+0.34%) показывает, что сила евро не только против доллара, но и против фунта. `GBP/USD` +0.15% и `USD/CHF` −0.01% подтверждают общее ослабление доллара. Оговорка: `DAX` −0.39% и `EU50` −0.17%, то есть евро растёт не на европейском росте, а на слабости доллара.
- **3. Commodities & Net Liquidity:** Рост Brent (+0.65%) повышает издержки еврозоны, но это перекрывается ослаблением доллара. Net Liquidity N/A. `Gold` −0.08% не даёт сигнала против USD.
- **4. COT & Sentiment:** COT EUR от 01.12: нетто-шорт −95 094, сокращён на +27 810 за неделю. Шорты закрываются, это сквиз-потенциал. Данные старше недели, поэтому T3 +0.4, а не выше. Риск: `Last` 1.0866 почти у High 1.0880, сопротивление может дать откат.
- **5. Execution Plan:** Покупка на откате в зону 1.0849 (середина High/Low) – 1.0813 (Prev Close). Стоп 1.0805 (под Low 1.0817 и Prev Close). Цель 1.0880 (High), затем 1.0943 (High + диапазон 0.0063, расчётно). Альтернатива: покупка пробоя 1.0880 со стопом 1.0849. Отмена при закрытии ниже 1.0813. Risk Full (1.0x).

#### 🟡 DAX — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] -0.4 / [T2] -0.6 / [T3] N/A / [T4] -0.2 -> 38% (62% Bearish)`
- **1. Rates & Monetary Driver:** Европейские ставки в дампе отсутствуют (Bund N/A, ЕЦБ без сигналов). Падение `US10Y` (−0.8 б.п.) в DAX не передаётся. T1 −0.4 из-за сильного `EUR/USD` (+0.49%), который снижает конкурентоспособность экспорта, и ожидания ставки ФРС, которые в risk-off давят на европейские мультипликаторы.
- **2. Cross & Intermarket:** `DAX` −0.39% — худший из европейских индексов (`EU50` −0.17%, `UK100` −0.04%). Перенос слабости `NQ` (−1.13%) через открытие. Last 25814.94 в нижней ≈22% диапазона (Low 25781.76). `Nikkei` −0.54% подтверждает региональный risk-off.
- **3. Commodities & Net Liquidity:** `Brent` +0.65% и `WTI` +0.28% растут на танкерных атаках, это издержки для импортёра. `NatGas` −2.73% формально снижает издержки, но без новостей в RAW T2 не повышен. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по DAX в дампе отсутствует. `VIX` +4.94% (22.74) подтверждает рост страха. Риск: отскок при стабилизации NQ или при слабом открытии Nvidia. Prev Close 25917.05 — первая сопротивляющая зона.
- **5. Execution Plan:** Шорт на откате в зону 25858.9 (середина High/Low) – 25917.05 (Prev Close). Стоп 25960.0 (над High 25936.01). Цели: 25781.76 (Low дня), затем 25704.6 (Low − 0.5 диапазона 154.25, расчётно). Отмена при закрытии выше 25917.05. Risk Half (0.5x).

#### 🟡 Silver (XAG/USD) — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] -0.4 / [T2] -0.6 / [T3] N/A / [T4] -0.2 -> 38% (62% Bearish)`
- **1. Rates & Monetary Driver:** Повышение 3M (+0.5 б.п.) закладывает ставку ФРС на этой неделе, и металл без купона уступает, так как растут реальные ставки. `US10Y` −0.8 б.п. смягчает давление, поэтому T1 −0.4, а не ниже.
- **2. Cross & Intermarket:** `Silver` −1.19% против `Gold` −0.08%: Gold/Silver вырос до ≈83.7 (накануне ≈82.8). Промышленная часть спроса ослабевает: `Copper` −0.27%, `AUD/USD` −0.46%. Risk-off в `NQ` и `Nikkei` тоже давит.
- **3. Commodities & Net Liquidity:** Рост нефти (`WTI` +0.28%) не даёт инфляционной поддержки металлам, а `Gold` не растёт вместе с ним. Net Liquidity N/A; TGA 888 126 млн $ на 03.12.
- **4. COT & Sentiment:** COT по серебру в дампе отсутствует. Прокси — `XAU`: нетто-лонг 151 238 (−6 111, данные от 01.12), лонги сокращаются. `VIX` +4.94% не привёл к покупкам золота и серебра, значит защитного спроса нет.
- **5. Execution Plan:** Шорт на отскоке в зону 45.68 (Prev Close) – 46.25 (середина High/Low). Стоп 47.50 (над High 47.415). Цели: 45.085 (Low дня), затем 43.92 (Low − 0.5 диапазона 2.33, расчётно). Отмена при закрытии выше 47.415. Risk Half (0.5x) из-за диапазона ≈5%.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-07 16:16:26 Kiev. ⏸ секторные ETF — бары за 2026-12-04. `^MOVE` — бар за 07.12. Новостей: 60 позиций RSS. Сбоев активов: 0. Устаревших: 6.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) | 4.223% | +0.5 | 4.223 | 4.218 |
| US05Y (`^FVX`) | 4.844% | −1.5 | 4.844 | 4.832 |
| **US10Y** (`^TNX`) | **5.014%** | −0.8 | 5.016 | 5.002 |
| **US30Y** (`^TYX`) | **5.378%** | 0.0 | 5.380 | 5.367 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** 79.1 б.п. (−1.3 б.п.; накануне 80.4). Расчётно: 10Y−5Y = 17.0 б.п. (накануне 16.3, +0.7), 30Y−10Y = 36.4 б.п. (накануне 35.6, +0.8), 5Y−3M = 62.1 б.п. (накануне 64.1, −2.0), 30Y−5Y = 53.4 б.п. (накануне 51.9, +1.5). **OAT/Bund:** N/A. Короткий конец растёт, belly падает, кривая стипнится от короткого конца.
- **TGA (Treasury DTS, closing):** 888 126 млн $ на 2026-12-03 (предыдущего значения в RAW нет). **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** | 104.6780 | −0.21% | 105.0560 | 104.5620 |
| EUR/USD | 1.0866 | +0.49% | 1.0880 | 1.0817 |
| GBP/USD | 1.2986 | +0.15% | 1.3021 | 1.2977 |
| USD/JPY | 160.4150 | −0.32% | 160.9850 | 160.2690 |
| USD/CHF | 0.8527 | −0.01% | 0.8538 | 0.8503 |
| AUD/USD | 0.6590 | −0.46% | 0.6608 | 0.6574 |
| NZD/USD | 0.5398 | +0.16% | 0.5409 | 0.5372 |
| USD/CAD | 1.4219 | −0.38% | 1.4238 | 1.4194 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8367 | ≈+0.34% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2208 | ≈−0.62% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

**CFTC COT (non-commercial net, отчёт от 2026-12-01):**
- **XAU:** нетто-лонг **151 238** (−6 111 за неделю): лонги сокращаются.
- **EUR:** нетто-шорт **−95 094** (+27 810 за неделю): шорты сокращаются.
- Остальные рынки в дамп не входят (N/A). Данные старше даты лога на 6 дней.

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7273.00 | −0.44% | 7331.00 | 7264.00 |
| NQ=F | 26633.75 | −1.13% | 27120.00 | 26580.75 |
| RTY=F | 2765.20 | −0.30% | 2783.70 | 2758.40 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX | 25814.94 | −0.39% | 25936.01 | 25781.76 |
| EU50 | 6191.27 | −0.17% | 6217.90 | 6179.84 |
| UK100 | 10972.00 | −0.04% | 10996.24 | 10956.09 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| Nikkei 225 | 59623.36 | −0.54% | 60737.57 | 59328.76 |

| Сектор (⏸ бар 04.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 160.81 | −3.76% | 162.98 | 160.15 |
| XLF (Financials) | 56.45 | −0.27% | 57.12 | 56.26 |
| XLE (Energy) | 62.91 | +0.13% | 63.01 | 62.29 |
| XLU (Utilities) | 44.41 | −0.54% | 44.91 | 44.32 |
| XLI (Industrials) | 170.65 | −0.96% | 172.35 | 170.38 |
| XLV (Health Care) | 185.38 | +1.57% | 186.20 | 184.18 |

- **Ротация (04.12):** `XLV` +1.57% опережает `XLK` −3.76% на 5.3 п.п. и `XLI` −0.96% на 2.5 п.п. 07.12: `NQ=F` (−1.13%) слабее `ES=F` (−0.44%) и `RTY=F` (−0.30%). Европа слабее вчерашнего, `Nikkei` −0.54%.

**Volatility, Metals & Energy:**
- **VIX:** 22.74 (+4.94%; High 22.91 / Low 21.33; Prev 21.67). **MOVE:** 94.94 (+4.98%; Prev 90.43; High и Low равны Last, внутридневных данных нет).
- **Gold:** 3780.10 (−0.08%; High 3847.80 / Low 3774.50; Prev 3783.30). **Silver:** 45.14 (−1.19%; High 47.415 / Low 45.085; Prev 45.683). **Gold/Silver ratio:** ≈83.7 (накануне ≈82.8). **Copper:** 5.563 (−0.27%; High 5.7085 / Low 5.554; Prev 5.578).
- **WTI:** 83.38 (+0.28%; High 84.86 / Low 82.83; Prev 83.15). **Brent:** 92.23 (+0.65%; High 93.48 / Low 91.21; Prev 91.63; объём 10 002). **Brent−WTI:** 8.85 $ (накануне 8.48 $). **NatGas:** 3.486 (−2.73%; High 3.544 / Low 3.472; Prev 3.584).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 46 650.61 (+0.52%; High 48 650.57 / Low 45 856.26; Prev 46 408.95). **ETH-USD:** 1 458.99 (+1.94%; High 1 511.95 / Low 1 416.40; Prev 1 431.27). **ETH/BTC:** ≈0.03128 (накануне ≈0.03084, +1.42%).
- **Crypto Fear & Greed:** **6 — Extreme Fear** (вчера 8).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 46 633.80 | +0.0004% (≈0.44% годовых, расчётно) | 73 250 | 3 416 | +5.43% | 2.63 (≈72% лонгов) | 3 946.31 (≈8.5% цены) |
| ETHUSDT | 1 459.35 | +0.0015% (≈1.64% годовых, расчётно) | 779 674 | 1 138 | +4.49% | 3.07 (≈75% лонгов) | 113.47 (≈7.8% цены) |

| Deribit (экспирация 2026-12-08) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 46 597 | 50 000 (+7.3%) | 38 000 (−18.5%) | 47 000 (+0.9%) | 0.76 | 456 182 |
| ETH | 1 458 | 1 500 (+2.9%) | 1 100 (−24.5%) | 1 420 (−2.6%) | 0.56 | 1 730 231 |

- **Интерпретация:** BTC на Bybit (46 633.80) чуть выше Deribit-спота и ниже Max Pain 47 000. Экспирация завтра, поэтому Max Pain тянет цену вверх, а Call wall 50 000 работает как сопротивление. Put wall 38 000 далеко. P/C 0.76 — умеренно защитная структура. ETH на Bybit (1 459.35) у Max Pain 1 420 сверху, Call wall 1 500 рядом (+2.9%), Put wall 1 100 далеко. P/C 0.56 даёт call-перекос. Положительный funding и L/S 2.63 / 3.07 при росте OI означают переполненные лонги: при пробое Low BTC 45 856.26 возможна каскадная ликвидация лонгов, но F&G 6 даёт контрарный отскок.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1:** `NQ` −1.13% при `RTY` −0.30%, `ES` −0.44%, `DAX` −0.39%: слабость специфична для AI/мегакэпов. Шорт `NQ` разрешён Full, шорт широкого рынка нет.
- **Divergence #2:** `US10Y` −0.8 б.п., а `NQ` −1.13%: снижение длинных доходностей не поддерживает технологии. Правило «US10Y ↑ + NQ/YM ↑» не сработало, но и доходности не падают достаточно, чтобы спасти NQ.
- **Divergence #3:** `Gold` −0.08% при `DXY` −0.21%: давит ожидание повышения ставки, а не доллар. Правило «DXY ↑ + Gold ↑» не сработало, запрета на шорт золота нет.
- **Divergence #4:** `AUD/USD` −0.46% при `NZD/USD` +0.16%: AUD-специфическая слабость, `AUD/NZD` расчётно ↓ (−0.62%). NZD приоритетен против AUD.
- **Divergence #5:** `Oil` ↑ (`WTI` +0.28%, `Brent` +0.65%) при `DAX` ↓ (−0.39%) и `EU50` ↓ (−0.17%): правило «Oil ↑ + GER40/EU50 ↑» не сработало, индексы падают, это нормальная реакция импортёра.
- **Divergence #6:** `USD/CAD` ↓ (−0.38%) при росте `WTI`: CAD поддерживается нефтью, это согласованная связка, не аномалия.
- **Divergence #7:** `Silver` −1.19% при `Gold` −0.08%: Gold/Silver вырос до ≈83.7, серебро отстаёт по промышленному спросу.
- **Divergence #8:** `VIX` +4.94% с Last 22.74 у High 22.91: страх растёт в предторговый период. `MOVE` +4.98% до 94.94 (внутридневных данных нет).
- **Divergence #9:** `BTC` +0.52%, `ETH` +1.94% при `F&G` 6 и L/S 2.63 / 3.07: переполненные лонги на фоне страха. Риск двустороннего сквиза при открытии США.
- **Divergence #10:** `XLV` +1.57% против `XLK` −3.76% (04.12): ротация из техсектора в здравоохранение идёт параллельно с Lilly-новостями (retatrutide против Zepbound, CNBC 13:30).
- **Правило HSI ↑ + NZD/AUD ↓:** не проверяется, `HSI` в дампе N/A.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** ES, NQ, RTY, DAX, EU50, UK100, Nikkei, DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, Gold, Silver, Copper, WTI, Brent, NatGas, VIX, MOVE, 3M/5Y/10Y/30Y и спред 10Y−3M, ⏸ секторные ETF, BTC-USD, ETH-USD, Bybit (BTC, ETH), Deribit (BTC, ETH), Fear & Greed, TGA, COT (XAU, EUR), 60 новостей.
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, календарь событий (точная дата решения ФРС и отчёта Nvidia), COT по остальным рынкам. `EUR/GBP` и `AUD/NZD` — только расчётно.
- **Качество данных:** значения Last внутри сессии на 16:16 Kiev (до открытия США). ⏸ секторные ETF от 04.12. `MOVE` без внутридневного диапазона (High = Low = Last). COT от 01.12. Brent: Last внутри диапазона, объём низкий.
- Скоринг T3 (COT) выставлен только у EUR/USD (T3 +0.4) и не выставлен у остальных активов; у Gold и Silver COT указан справочно.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** N/A
- **Move %:** 0.00%

⏰ 2026-12-07 16:10: CNBC: Stock trading is moving toward 24/7. Here are the risks for retail investors.
⏰ 2026-12-07 16:07: Investing.com: Tesla, SpaceX suddenly end mega-merger talks over valuation deadlock.
⏰ 2026-12-07 16:06: Investing.com: Verizon to acquire fiber-optic broadband operator Fidium in $6.5 billion deal.
⏰ 2026-12-07 16:06: Investing.com: Next ECB boss De Cos sees inflation being pulled in opposite directions.
⏰ 2026-12-07 16:04: Google News (AI/semis): Stocks Fluctuate as Nvidia Keeps Traders Cautious: Markets Wrap - Bloomberg.
⏰ 2026-12-07 16:01: CNBC: SpaceX and Tesla terminate merger talks after valuation clash.
⏰ 2026-12-07 15:20: CNBC: CIA chief says Putin unlikely to end Ukraine war this winter as Zelenskyy urges U.S. rethink.
⏰ 2026-12-07 15:07: Google News (oil/geo): Oil rises as tanker attacks add to supply concerns - Reuters.
⏰ 2026-12-07 14:56: Google News (oil/geo): Oil Prices Pare Gains as Traders Weigh Renewed Middle East Supply Concerns - WSJ.
⏰ 2026-12-07 14:52: CNBC: Bezos' Blue Origin valued at roughly $140 billion after closing first outside funding round.
⏰ 2026-12-07 14:51: Google News (AI/semis): Stocks fall before Nvidia earnings, Fed meeting - Reuters.
⏰ 2026-12-07 14:33: Google News (AI/semis): These were the Nvidia dip buyers - Axios.
⏰ 2026-12-07 14:00: Google News (Fed/inflation): The Fed is set to raise rates this week. Its next move is less clear - Yahoo Finance.
⏰ 2026-12-07 13:59: Google News (tariffs/Trump): Trump insists Americans face no inflation... calling for a 'giant' cut when Wall Street expects Warsh to hike - Fortune.
⏰ 2026-12-07 13:30: CNBC: Eli Lilly's next-generation obesity drug is first to beat Zepbound on weight loss in a direct late-stage trial.
⏰ 2026-12-07 13:25: Google News (oil/geo): Oil Prices Rebound Nearly 2% as Fresh Tanker Attacks Renew Middle East Supply Concerns - EnergyNow.
⏰ 2026-12-07 12:42: Google News (Fed/inflation): Inside the Federal Reserve's interest rate dilemma - The Times.
⏰ 2026-12-07 12:30: Google News (Fed/inflation): Six Months In, Kevin Warsh Is Struggling to Sell His Vision for the Fed - WSJ.
⏰ 2026-12-07 12:03: Google News (Fed/inflation): As the Fed Prepares to Raise Rates Again, Debate Deepens Over 2027 Pace - The New York Times.
⏰ 2026-12-07 11:54: Google News (markets): Treasury yields hold steady ahead of Fed decision and $119 billion in auctions - CNBC.
⏰ 2026-12-07 11:48: Google News (markets): Stock Market Liquidity Is Draining. 36 Years Of Data. - Real Investment Advice.
⏰ 2026-12-07 10:30: BoE news: FCA and Bank of England set out path to transform UK wholesale markets through tokenisation.
⏰ 2026-12-07 07:01: Google News (tariffs/Trump): FACT FOCUS: Trump claims there 'is no real inflation,' demands Fed cut rates - AP News.
