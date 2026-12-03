---
id: "2026-12-03-LOG"
date: "2026-12-03"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🔴 Bearish Drain"
confidence_avg: 0.57
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 104.847
us10y_yield: 5.076
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 20.36
move_index: 89.43
sp500_futures: 7361.0
nasdaq_futures: 27239.75
dow_futures: N/A
eu50_index: 6199.23
gold_spot: 3762.4
wti_crude: 85.62
btc_price: 52816.3
net_liquidity: N/A
total_assets: 40
directional_count: 3
supporting_count: 6
conflicted_count: 31
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-02]]"
raw: "[[2026-12-03-RAW]]"
week: "[[Macro Week 2026-W49]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-03 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-03 13:17:13 (Kiev). Это европейская сессия, американская ещё не открыта. Значения Last — текущие, а не итоговые закрытия.
> - ⏸ Последний бар датирован **2026-12-02** (закрытие среды) у `^MOVE`, `^IRX` (3M), `^FVX` (5Y), `^TNX` (10Y), `^TYX` (30Y), спреда 10Y−3M и секторных ETF (`XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV`). Все цифры по ним в логе относятся к 02.12.
> - Котировки `AUDUSD=X` Yahoo и Stooq не отдали (сбой актива).
> - Для YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB котировок в дампе нет (N/A).
> - `EUR/GBP` можно посчитать только расчётно. `AUD/NZD` посчитать нельзя, потому что нет AUD/USD.
> - Брокерский слой FRED (Net Liquidity, ставки, кредит), календарь событий и GDELT в дамп не входят. Новости «Fed press» вернули HTTP 404.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Рынок на **3 декабря 2026 года** (срез 13:17 Kiev) находится в режиме **«risk-off на утро + ястребиная ФРС + бегство в металлы + обвал крипты»**. Индекс страха `VIX` вырос до **20.36** (+10.77%, High 20.64, Low 18.61). Фьючерсы США снижаются широким фронтом: `ES=F` 7361.0 (−0.72%), `NQ=F` 27239.75 (−0.64%), `RTY=F` 2774.3 (−0.40%). Заметно, что `ES` слабее `NQ`, то есть давление не только в техсекторе. Катализаторы в новостях:
- Слушание Дженсена Хуанга в Сенате (Investing.com: «US senators to grill Nvidia CEO Jensen Huang over China in first public hearing»).
- Падение Nvidia («Why is NVIDIA stock sliding today?»).
- Salesforce −10% на слабом прогнозе (CNBC).
- Заголовок «Boring stocks are beating the AI trade by a mile» (Opening Bell Daily), то есть ротация из AI в «скучные» сектора.

Фон по ставкам ястребиный. По данным Reuters от 02.12, ФРС повысит ставку в этом месяце и ещё раз в начале 2027 года. CoinDesk пишет, что «50-basis-point Fed rate hike talk returns», а Chase цитирует Уоллера: может потребоваться повышение на полпункта. ABC пишет, что отчёт по занятости станет срезом найма на фоне обсуждения повышения. Точных даты и времени релиза и решения ФРС в RAW нет, поэтому статус ⏸ Wait Event не присвоен, но по USD-чувствительным активам риск ограничен Half.

Доходности в дампе только ⏸ **по закрытию среды 02.12**:
- `US10Y` 5.076% (+2.2 б.п.), `US30Y` 5.425% (+1.0 б.п.), `5Y` 4.919% (+3.2 б.п.), `3M` 4.215% (+0.8 б.п.).
- Спред 10Y−3M равен 86.1 б.п. (+1.4 б.п., накануне 84.7). Рост 5Y быстрее 30Y, поэтому кривая продолжает бэр-флэттенинг.
- Утренние заголовки CNBC «Treasury yields ease as traders look ahead to jobs data, Fed's rates decision» и BIS/Reuters «Stablecoin demand bolsters dollar, lowers Treasury yields» указывают на небольшое снижение доходностей 03.12, но котировок за 03.12 нет, подтвердить это нельзя.
- `MOVE` ⏸ 89.43 (−1.24%) остаётся спокойным.

Доллар в боковике: `DXY` 104.847 (+0.01%) откатился от внутридневного High 105.098. `EUR/USD` 1.0839 (−0.18%) и `GBP/USD` 1.2987 (−0.22%) слабы, `USD/JPY` 160.379 (−0.21%), `USD/CHF` 0.8479 (+0.10%), `NZD/USD` 0.5410 (−0.08%), `USD/CAD` 1.4264 (−0.06%). Расчётный `EUR/GBP` ≈ 0.8346 (≈+0.04%): евро не слабее фунта, давление на оба пропорционально.

Металлы: `Gold` 3762.4 (+2.25%) и `Silver` 46.575 (+5.29%) показывают сильнейший импульс дня. Gold/Silver ratio сузился до 80.78 (накануне 83.18). `Copper` 5.664 (+1.34%). Поддержка идёт от геополитики: свежие атаки на Ормузе (Bloomberg), удары по Киеву с повреждением посольства Германии и резиденции посла Великобритании (CNBC), история «Nvidia chips → Chinese satellite → Iran attack» (CNBC). Нефть при этом падает: `WTI` 85.62 (−1.57%), `Brent` 91.25 (−4.28%, High 93.02 ниже Prev Close 95.33), `NatGas` 3.51 (−1.18%). Новостной фон по нефти разнонаправленный: Bloomberg «Oil Extends Rally», Reuters «Oil falls as investors weigh mounting supply against Gulf shipping attacks».

Крипта в обвале: `BTC-USD` 52 816.30 (−10.28%, Low 52 560.62), CNBC: «Bitcoin plunges 11% as quantum security worries grow», на уровне 56–57K биткоин падал ещё на ставках ФРС (CoinDesk, BigGo). `ETH-USD` 1 521.52 (−7.51%). `Crypto Fear & Greed` = **13 (Extreme Fear)**, вчера 12.

Азия держится против тренда: `Nikkei 225` 61 609.90 (+1.61%, бар за 03.12). Европа почти не меняется: `DAX` −0.02%, `EU50` −0.18%, `UK100` +0.13%. Дополнительный риск-фактор — новые тарифы Трампа против 14 торговых партнёров (24/7 Wall St., Yahoo Finance) и голосование Конгресса о закрытии рынка для китайских автопроизводителей (CNBC). Net Liquidity N/A; TGA 942 107 млн $ на 01.12 (динамика к прошлому значению в RAW отсутствует).

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` Neutral (54%) ──► **Weakest FX against USD:** `GBP/USD` (−0.22%) и `EUR/USD` (−0.18%). Расчётный `EUR/GBP` ≈ 0.8346 (≈+0.04%) не показывает слабости именно евро, поэтому шорт `GBP/USD` формально не запрещён, но и преимущества у него нет. `NZD/USD` −0.08%, а `AUD/USD` и `AUD/NZD` недоступны. **Strongest FX:** иена (`USD/JPY` −0.21%, при High 161.045 и Last 160.379) и `USD/CAD` (−0.06%, без подтверждения нефтью). Скандинавы и EM в дампе отсутствуют.
- **Equities Transmission:** Слушание Хуанга и слабый Salesforce ──► `NQ=F` ↓ ──► `ES=F` ↓ ──► `RTY=F` ↓, `VIX` ↑ (+10.77%). Европа пока не реагирует (`DAX` −0.02%, `EU50` −0.18%, `UK100` +0.13%), её реакция зависит от открытия США. `Nikkei` +1.61% идёт против US-фьючерсов, HSI и ASX 200 в дампе нет. Секторы ⏸ 02.12: `XLK` −0.89% против `XLV` +1.69% и `XLU` +1.39%, ротация из техсектора в защитные сектора.
- **Divergence Alerts:** (1) `Gold` ↑ (+2.25%) и `Silver` ↑ (+5.29%) при плоском `DXY` и ястребиных ставках: Debasement/геополитический спрос, шорт золота запрещён. (2) `VIX` ↑ и `NQ`/`ES` ↓, но `Copper` ↑ (+1.34%): циклический металл не подтверждает risk-off. (3) Заголовки о росте нефти из-за Ормуза против `WTI` −1.57% и `Brent` −4.28%. (4) `Nikkei` +1.61% при `NQ`/`ES` ↓. (5) `BTC` −10.28% при акциях около −0.7%: слабость специфична для крипты.

---

### 🚥 Daily Signal Matrix (38+ Assets)

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bearish | 0.66 | 🟡 Supporting | Half | Short Priority | N/A | 7361.0 | −0.72% (High 7424.75 / Low 7353.0), Last у нижней границы диапазона. Слабее `NQ` (−0.64%), давление широкое: `VIX` +10.77%, ястребиные ставки ФРС. Слушание Хуанга в Сенате добавляет событийный риск. |
| **NQ=F** | Bearish | 0.70 | 🟢 Directional | Full | Short Priority | N/A | 27239.75 | −0.64% (High 27610.75 / Low 27177.0). Слушание Хуанга, падение Nvidia, Salesforce −10%, заголовок о ротации из AI в «скучные» акции. `XLK` ⏸ −0.89% (02.12). Доходности >5% (⏸ 5.076%) давят на дюрацию. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Bearish | 0.60 | 🟡 Supporting | Half | Short | N/A | 2774.3 | −0.40% (High 2788.2 / Low 2772.5), Last у Low. Малые компании чувствительны к ставке ФРС, но падение мягче, чем у `ES`. |
| **EU50** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 6199.23 | −0.18% (High 6234.23 / Low 6194.17). Нет реакции на слабость США, нет FRA40 и OAT/Bund. Правки зависят от открытия США. |
| **DAX** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 25796.91 | −0.02% (High 25940.45 / Low 25788.55): был рост к High, Last у Low дня. Драйверы уравновешены. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. |
| **UK100** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10938.34 | +0.13% (High 10974.68 / Low 10916.14). Рост металлов поддерживает, падение `Brent` −4.28% давит на энергетический вес индекса. Gilt в дампе нет. |
| **NK225** | Bullish | 0.60 | 🟡 Supporting | Half | Long APAC | N/A | 61609.9 | +1.61% (High 61773.01 / Low 60704.12), Last у High. Бар за 03.12. Рост идёт против `NQ`/`ES` ↓; причины в RAW не названы, `USD/JPY` −0.21% не подтверждает слабую иену. Half Risk из-за расхождения с США. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` в дампе. |
| **DXY** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | Neutral | 104.847 | +0.01%, откат от High 105.098 к Low 104.824. Ястребиная ФРС (Reuters, Waller) против утренних заголовков о снижении доходностей и спроса на стейблкоины (BIS). Направленного края нет. |
| **EUR/USD** | Bearish | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | Short | 1.0839 | −0.18% (High 1.0847 / Low 1.0815), весь день ниже Prev Close 1.0858. Расчётный `EUR/GBP` ≈ 0.8346 (≈+0.04%) не подтверждает слабость именно евро. COT: нетто-шорт EUR −122 904, сокращён на +19 806 (риск шорт-сквиза). |
| **GBP/USD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.2987 | −0.22% (High 1.3018 / Low 1.2954). Расчётный `EUR/GBP` слегка растёт, поэтому фунт слабее евро, но данных BoE и Gilt в дампе нет. |
| **USD/JPY** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 160.379 | −0.21% (High 161.045 / Low 160.225). Ястребиная ФРС поддерживает, снижение доходностей и риск вмешательства у 161 давят. JGB и иенные кроссы в дампе отсутствуют. |
| **USD/CHF** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8479 | +0.10%: рост до High 0.8525 откуплен, Last у Low 0.8474. Данных SNB нет. |
| **AUD/USD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/USD` в дампе (сбой источника, Yahoo и Stooq не отдали данные). |
| **NZD/USD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.5410 | −0.08% (High 0.5432 / Low 0.5395). Проверка через `AUD/NZD` невозможна, данных Fonterra/RBNZ нет. |
| **USD/CAD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.4264 | −0.06% (High 1.4283 / Low 1.4227). `WTI` −1.57% не поддерживает CAD, но пара не растёт. Драйверы разнонаправлены. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `EUR/GBP` в дампе (расчётно EUR/USD ÷ GBP/USD ≈ 0.8346). |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/NZD` в дампе, расчёт невозможен (нет `AUD/USD`). |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть ⏸ 3M 4.215% и 5Y 4.919% за 02.12). |
| **US10Y** | Neutral | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Yield ⏸ | N/A | 5.076% ⏸ | Бар за 02.12 (+2.2 б.п., High 5.089% / Low 5.044%). Ожидание повышения ФРС тянет вверх, заголовок CNBC о снижении доходностей 03.12 тянет вниз; зона 55–58% с равными драйверами. Bund не в дампе, спред US-DE не посчитать. |
| **US30Y** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Yield ⏸ | N/A | 5.425% ⏸ | Бар за 02.12 (+1.0 б.п., High 5.440% / Low 5.395%). Бэр-флэттенинг: 5Y +3.2 б.п. против 30Y +1.0 б.п., спред 30Y−10Y 34.9 б.п. Данных 03.12 нет. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bullish | 0.74 | 🟢 Directional | Full | Long Priority | Long | 3762.4 | +2.25% (High 3766.4 / Low 3662.9), Last у High. Debasement/геополитический спрос (Ормуз, удары по Киеву) при плоском `DXY`, шорт запрещён. `Silver` +5.29% и `Copper` +1.34% подтверждают. COT: нетто-лонг 157 349 (−8 783, данные от 24.11). |
| **Silver** | Bullish | 0.76 | 🟢 Directional | Full | Long Priority | N/A | 46.575 | +5.29% (High 46.79 / Low 44.32): весь диапазон выше Prev Close 44.237. Опережает золото, Gold/Silver 80.78 против 83.18. Риск перерастяжения вынесен в Levels. |
| **Copper** | Bullish | 0.62 | 🟡 Supporting | Half | Long | N/A | 5.664 | +1.34% (High 5.729 / Low 5.627). Подтверждение от металлов, но `AUD/USD` и HSI недоступны, китайских драйверов (PBoC) в RAW нет, а акции падают. |
| **WTI** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 85.62 | −1.57% (High 87.54 / Low 85.42). Новости о рисках поставок (Ормуз) против падения цены; нет согласия драйверов. |
| **Brent** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 91.25 | −4.28%, High 93.02 ниже Prev Close 95.33 (гэп вниз). Спред Brent−WTI 5.63 $ против 8.34 $ накануне. Разрыв с WTI (−1.57%) аномален, края нет. |
| **NatGas** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.51 | −1.18% (High 3.53 / Low 3.482): драйверов в RAW нет. |
| **VIX** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 20.36 | +10.77% (High 20.64 / Low 18.61). Подтверждает risk-off по акциям, но `MOVE` ⏸ 89.43 спокоен, системного стресса нет. |
| **BTC** | Bearish | 0.62 | 🟡 Supporting | Half | Short (bounce) | N/A | 52816.3 | −10.28% (High 59537.61 / Low 52560.62): страхи по квантовой безопасности и ставки ФРС. OI +9.22% при падении цены (новые шорты), funding −0.0095%, спот ниже Put wall 60 000 и Max Pain 62 000. Fear & Greed 13 и риск сквиза удерживают Half. |
| **ETH** | Bearish | 0.60 | 🟡 Supporting | Half | Short (bounce) | N/A | 1521.52 | −7.51% (High 1667.47 / Low 1513.34). `ETH/BTC` ≈ 0.02881 (+3.09%) показывает, что ETH падает меньше BTC. Лонги переполнены (L/S 3.38), OI +10.04%, спот ниже Put wall 1 700. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

#### 🟢 Silver (SI=F) — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +0.9 / [T2] +1.4 / [T3] N/A / [T4] +0.3 -> 76% (76% Bullish)`
- **1. Rates & Monetary Driver:** Серебро +5.29% при ястребиных ожиданиях ФРС (Reuters: повышение в этом месяце и ещё раз в начале 2027, Waller допускает полпункта) и ⏸ `US10Y` 5.076%. Это не реакция на реальные ставки, а Debasement/геополитический спрос и промышленный компонент. Утренний заголовок CNBC о снижении доходностей добавляет поддержку, но котировок 03.12 нет.
- **2. Cross & Intermarket:** Серебро опережает золото (Gold/Silver 80.78 против 83.18 накануне), что для металлов типично при risk-on внутри сектора. Одновременно `VIX` +10.77% и `NQ`/`ES` ↓: металлы работают как убежище. `Copper` +1.34% подтверждает.
- **3. Commodities & Net Liquidity:** `Gold` +2.25%, `Copper` 5.664. Нефть слабая (`WTI` −1.57%, `Brent` −4.28%), инфляционного подкрепления от энергии нет. Net Liquidity N/A; TGA 942 107 млн $ на 01.12, динамики к прошлому значению в RAW нет.
- **4. COT & Sentiment:** COT по серебру не входит в дамп. Ход +5.29% делает риск откатного сквиза высоким, Last у High дня (46.575 против 46.79).
- **5. Execution Plan:** Лонг на откате к 45.56 (середина диапазона дня, расчётно) с возможным добором у Prev Close 44.237. Стоп 44.30 (под Low 44.32), цель 46.79 (High), затем 49.26 (High + диапазон дня 2.47, расчётно). Отмена при закрытии ниже 44.32.

#### 🟢 Gold (GC=F) — Directional Clarity (Long Priority)
- **Bull Bear Score:** `[T1] +0.8 / [T2] +1.1 / [T3] +0.4 / [T4] +0.1 -> 74% (74% Bullish)`
- **1. Rates & Monetary Driver:** Золото +2.25% вопреки ястребиной ФРС и ⏸ `US10Y` 5.076%: рынок покупает защиту от девальвации и геополитики (Ормуз, Киев, тарифы Трампа против 14 партнёров), а не реальную доходность. T1 не выше +0.8 из-за тарифно-ставочной неопределённости.
- **2. Cross & Intermarket:** `DXY` плоский (+0.01%), поэтому классического DXY ↑ + Gold ↑ нет, но принцип Debasement Trade сохраняется: шорт запрещён. `Silver` +5.29%, `VIX` +10.77%, ослабление акций подтверждают убежище.
- **3. Commodities & Net Liquidity:** Нефть падает, поэтому инфляционный драйвер ослаблен, но металлический импульс шире (`Copper` +1.34%). Net Liquidity N/A; TGA 942 107 млн $ на 01.12.
- **4. COT & Sentiment:** Нетто-лонг некоммерческих 157 349, −8 783 за неделю (отчёт от 24.11, 9 дней давности). Крупная позиция даёт риск каскадной ликвидации при пробое Low 3662.9; дневной диапазон 3662.9–3766.4 ≈ 2.8% повышает волатильность.
- **5. Execution Plan:** Лонг на откате к 3714.65 (середина диапазона, расчётно) и к Prev Close 3679.5. Стоп 3655.0 (под Low 3662.9), цель 3766.4 (High), затем 3869.9 (High + диапазон 103.5, расчётно). Отмена при закрытии ниже 3662.9.

#### 🟢 NQ=F — Directional Clarity (Short Priority)
- **Bull Bear Score:** `[T1] -0.9 / [T2] -0.8 / [T3] N/A / [T4] -0.3 -> 30% (70% Bearish)`
- **1. Rates & Monetary Driver:** ⏸ `US10Y` 5.076% и ожидание повышения ставки ФРС (возможно на 50 б.п.) повышают дисконтную ставку для long-duration техсектора. Утренний заголовок о снижении доходностей не подтверждён котировкой, поэтому вес T1 ограничен.
- **2. Cross & Intermarket:** `NQ` −0.64%, `ES` −0.72%, `RTY` −0.40%, `VIX` +10.77%: слабость широкая. `XLK` ⏸ −0.89% против `XLV` +1.69% и `XLU` +1.39% (02.12), то есть ротация в защитные сектора. Европа (`DAX` −0.02%) пока не реагирует, `Nikkei` +1.61% идёт против США.
- **3. Commodities & Net Liquidity:** Нефть ниже, металлы выше: подтверждает защитный режим, а не инфляционный драйвер для технологий. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по NQ не входит в дамп. Главный риск — слушание Хуанга в Сенате (может дать резкий разворот при смягчении тона: Huang «did not see clearly» China's risks, NPR) и неизвестное время релизов по занятости.
- **5. Execution Plan:** Продажа на отскоке в зону 27330–27415.0 (Prev Close), стоп 27625.0 (над High 27610.75), цель 27177.0 (Low дня), затем 26960.1 (Low − 0.5 диапазона 433.75, расчётно). Отмена при закрытии выше 27415.0.

#### 🟡 ES=F — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.7 / [T2] -0.7 / [T3] N/A / [T4] -0.2 -> 34% (66% Bearish)`
- **1. Rates & Monetary Driver:** Ястребиная ФРС (Reuters, CoinDesk, Waller) и ⏸ `US10Y` 5.076% ограничивают мультипликаторы. Данных 03.12 по доходностям нет, а CNBC пишет, что они немного снижаются, поэтому T1 умеренный.
- **2. Cross & Intermarket:** `ES` слабее `NQ` (−0.72% против −0.64%): давление не только в чипах, но и в широком рынке. `VIX` +10.77%, `RTY` −0.40%. Защитные сектора (`XLU`, `XLV` ⏸) растут, это ротация, а не паника.
- **3. Commodities & Net Liquidity:** Нефть падает (`WTI` −1.57%), металлы растут (`Gold` +2.25%): режим защиты. Net Liquidity N/A; TGA 942 107 млн $ на 01.12.
- **4. COT & Sentiment:** COT по ES не входит в дамп. Half Risk из-за нерелизного события (слушание Хуанга, занятость) и отсутствия YM и FRA40 для проверки широты.
- **5. Execution Plan:** Продажа на отскоке в зону 7395.0–7414.75 (Prev Close), стоп 7430.0 (над High 7424.75), цель 7353.0 (Low дня), затем 7317.1 (Low − 0.5 диапазона 71.75, расчётно). Отмена при закрытии выше 7414.75.

#### 🟡 BTC — Supporting (Short on Bounce, Half Risk)
- **Bull Bear Score:** `[T1] -0.7 / [T2] -0.6 / [T3] N/A / [T4] +0.1 -> 38% (62% Bearish)`
- **1. Rates & Monetary Driver:** Возвращение ставок на повышение (CoinDesk: «50-basis-point Fed rate hike talk returns», BigGo: «Bitcoin Falls to $56K as Fed Rate-Hike Bets Return») плюс квантовые страхи (CNBC: «Bitcoin plunges 11% as quantum security worries grow») дали −10.28%. Заголовок о спросе на стейблкоины (BIS) указывает на связь крипты и рынка трежерис, но влияние на цену в RAW не раскрыто.
- **2. Cross & Intermarket:** Крипта падает сильнее акций (−10.28% против −0.7%): слабость специфична. `ETH` −7.51%, `ETH/BTC` ≈ 0.02881 (+3.09%): ETH держится лучше. `NQ` ↓ и `VIX` ↑ добавляют давление, но не объясняют масштаб.
- **3. Commodities & Net Liquidity:** `Gold` +2.25%: деньги идут в металлы, а не в BTC (контр-цифровое золото). Net Liquidity N/A; TGA 942 107 млн $ на 01.12.
- **4. COT & Sentiment:** Fear & Greed 13 (Extreme Fear, вчера 12). Bybit: funding −0.0095% (платят шорты), OI +9.22% ($4 065 млн) при падении цены, L/S 2.46 (≈71% лонгов). Это новые шорты поверх крупных лонгов: риск сквиза и ликвидации лонгов одновременно. Deribit (экспирация 04.12): Put wall 60 000, Max Pain 62 000, Call wall 75 000, P/C 0.79; спот 52 930 ниже стены на ≈13% (Put wall и Max Pain теперь сопротивление).
- **5. Execution Plan:** Шорт на отскоке к 54 290 (Last Bybit 52 930 + 0.4 × ATR14 3 401.14, расчётно), стоп 56 330 (Last + ATR14), цель 52 560.6 (Low дня), затем 49 529 (Last − ATR14, расчётно). Отмена при возврате выше 60 000 (Put wall). Half Risk из-за контрарного Extreme Fear и сквиза.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-03 13:17:13 Kiev; значения внутри сессии. ⏸ `^MOVE`, `^IRX`, `^FVX`, `^TNX`, `^TYX`, спред 10Y−3M и секторные ETF — бары за 2026-12-02. Новости: 60 позиций RSS; сбоев активов 1 (`AUDUSD=X`), устаревших 12.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п., ⏸ бары за 02.12):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| ⏸ 3M T-Bill (`^IRX`) | 4.215% | +0.8 | 4.218 | 4.210 |
| ⏸ US05Y (`^FVX`) | 4.919% | +3.2 | 4.930 | 4.892 |
| ⏸ **US10Y** (`^TNX`) | **5.076%** | +2.2 | 5.089 | 5.044 |
| ⏸ **US30Y** (`^TYX`) | **5.425%** | +1.0 | 5.440 | 5.395 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** ⏸ 86.1 б.п. (+1.4 б.п.; накануне 84.7). Расчётно: 10Y−5Y = 15.7 б.п. (накануне 16.7), 30Y−10Y = 34.9 б.п., 5Y−3M = 70.4 б.п. **OAT/Bund:** N/A. Кривая бэр-флэттенится: рост 5Y (+3.2 б.п.) опережает 30Y (+1.0 б.п.).
- **TGA (Treasury DTS, closing):** 942 107 млн $ на 2026-12-01 (динамика к предыдущему значению N/A). **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** | 104.8470 | +0.01% | 105.0980 | 104.8240 |
| EUR/USD | 1.0839 | −0.18% | 1.0847 | 1.0815 |
| GBP/USD | 1.2987 | −0.22% | 1.3018 | 1.2954 |
| USD/JPY | 160.3790 | −0.21% | 161.0450 | 160.2250 |
| USD/CHF | 0.8479 | +0.10% | 0.8525 | 0.8474 |
| AUD/USD | N/A | N/A | N/A | N/A |
| NZD/USD | 0.5410 | −0.08% | 0.5432 | 0.5395 |
| USD/CAD | 1.4264 | −0.06% | 1.4283 | 1.4227 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8346 | ≈+0.04% | N/A | N/A |
| AUD/NZD | N/A (нет AUD/USD) | N/A | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

**CFTC COT (non-commercial net, отчёт от 2026-11-24):**
- **XAU:** нетто-лонг **157 349** (−8 783 за неделю): лонги сокращаются, но позиция крупная.
- **EUR:** нетто-шорт **−122 904** (+19 806 за неделю): шорты сокращаются. Остальные рынки в дамп не входят (N/A). Данные устарели на 9 дней относительно даты лога.

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7361.00 | −0.72% | 7424.75 | 7353.00 |
| NQ=F | 27239.75 | −0.64% | 27610.75 | 27177.00 |
| RTY=F | 2774.30 | −0.40% | 2788.20 | 2772.50 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX | 25796.91 | −0.02% | 25940.45 | 25788.55 |
| EU50 | 6199.23 | −0.18% | 6234.23 | 6194.17 |
| UK100 | 10938.34 | +0.13% | 10974.68 | 10916.14 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| Nikkei 225 (бар 03.12) | 61609.90 | +1.61% | 61773.01 | 60704.12 |

| Сектор (⏸ бар 02.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 164.07 | −0.89% | 165.03 | 162.34 |
| XLF (Financials) | 57.21 | +0.65% | 57.56 | 56.93 |
| XLE (Energy) | 63.64 | +0.87% | 64.24 | 63.52 |
| XLU (Utilities) | 44.50 | +1.39% | 44.66 | 43.97 |
| XLI (Industrials) | 170.88 | +0.51% | 172.24 | 169.75 |
| XLV (Health Care) | 183.84 | +1.69% | 184.95 | 181.88 |

- **Ротация (02.12):** `XLK` отстаёт от `XLV` на ≈2.6 п.п. и от `XLU` на ≈2.3 п.п. 03.12: `NQ=F` (−0.64%) не слабее `ES=F` (−0.72%), `RTY=F` −0.40%. Европа и Япония держатся лучше США.

**Volatility, Metals & Energy:**
- **VIX:** 20.36 (+10.77%; High 20.64 / Low 18.61; Prev 18.38). ⏸ **MOVE** (02.12): 89.43 (−1.24%; High 91.45 / Low 89.41).
- **Gold:** 3762.40 (+2.25%; High 3766.40 / Low 3662.90; Prev 3679.50). **Silver:** 46.575 (+5.29%; High 46.79 / Low 44.32; Prev 44.237). **Gold/Silver ratio:** 80.78 (накануне 83.18). **Copper:** 5.6640 (+1.34%; High 5.729 / Low 5.627).
- **WTI:** 85.62 (−1.57%; High 87.54 / Low 85.42). **Brent:** 91.25 (−4.28%; High 93.02 / Low 90.88; Prev 95.33, High ниже Prev Close). **Brent−WTI:** 5.63 $ (накануне 8.34 $). **NatGas:** 3.51 (−1.18%; High 3.53 / Low 3.482).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD (Yahoo):** 52 816.30 (−10.28%; High 59 537.61 / Low 52 560.62). **ETH-USD:** 1 521.52 (−7.51%; High 1 667.47 / Low 1 513.34). **ETH/BTC:** ≈0.02881 (накануне ≈0.02794, +3.09%).
- **Crypto Fear & Greed:** **13 — Extreme Fear** (вчера 12).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 52 930.00 | −0.0095% (≈−10.4% годовых, расчётно) | 76 807 | 4 065 | +9.22% | 2.46 (≈71% лонгов) | 3 401.14 (≈6.4% цены) |
| ETHUSDT | 1 523.80 | +0.0018% (≈2.0% годовых, расчётно) | 831 714 | 1 267 | +10.04% | 3.38 (≈77% лонгов) | 102.56 (≈6.7% цены) |

| Deribit (экспирация 2026-12-04) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 53 448 | 75 000 | 60 000 | 62 000 | 0.79 | 377 174 |
| ETH | 1 521 | 1 800 | 1 700 | 1 720 | 0.61 | 1 671 906 |

- **Интерпретация:** BTC (Bybit 52 930) на ≈13% ниже Put wall 60 000 и на ≈17% ниже Max Pain 62 000, поэтому прежние стены стали сопротивлением, а притяжение к Max Pain за день до экспирации маловероятно. ETH (1 523.80) ниже Put wall 1 700 (+11.6%) и Max Pain 1 720; P/C 0.61 указывает на call-перекос. Отрицательный funding BTC при росте OI (+9.22%) означает новые шорты, а L/S 2.46 и 3.38 — переполненные лонги: риск двустороннего сквиза.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1:** `Gold` ↑ (+2.25%) и `Silver` ↑ (+5.29%) при плоском `DXY` (+0.01%) и ястребиных ставках: Debasement/геополитический спрос. **Шорт золота запрещён.**
- **Divergence #2:** `VIX` ↑ (+10.77%) и `NQ`/`ES`/`RTY` ↓, но `Copper` ↑ (+1.34%): циклический металл не подтверждает risk-off.
- **Divergence #3:** новостной фон по нефти (Ормуз, «Oil Extends Rally») против `WTI` −1.57% и `Brent` −4.28% (High 93.02 ниже Prev Close 95.33): расхождение новостей и цены, `Brent−WTI` сужен до 5.63 $. Правило «Oil ↑ + GER40/EU50 ↑» не сработало (нефть ↓), мониторинг.
- **Divergence #4:** `Nikkei` ↑ (+1.61%) при `NQ`/`ES` ↓ и слабом сигнале `USD/JPY` (−0.21%): азиатский рост не синхронен с США, причина в RAW не названа.
- **Divergence #5:** `DAX` −0.02% и `EU50` −0.18% при `ES` −0.72%: Европа не реагирует на слабость США до открытия США.
- **Divergence #6:** `BTC` −10.28% при акциях около −0.7%: слабость специфична для крипты; Fear & Greed 13 и отрицательный funding при OI +9.22% дают риск сквиза.
- **Divergence #7:** последний бар `US10Y` ⏸ (5.076%) против заголовков 03.12 о снижении доходностей: проверить котировкой нельзя.
- **Правило HSI ↑ + NZD/AUD ↓:** не проверяется, HSI и `AUD/USD` в дампе N/A.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** ES, NQ, RTY, DAX, EU50, UK100, Nikkei (бар 03.12), DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, NZD/USD, USD/CAD, золото, серебро, медь, WTI, Brent, NatGas, VIX, ⏸ MOVE, ⏸ 3M/5Y/10Y/30Y и спред 10Y−3M, ⏸ секторные ETF, BTC, ETH, Bybit, Deribit, Fear & Greed, TGA, COT (XAU, EUR).
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, AUD/USD (сбой источника), EUR/GBP (только расчётно), AUD/NZD, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, календарь событий, COT по остальным рынкам.
- **Качество данных:** значения Last внутри сессии на 13:17 Kiev; ⏸-бары от 02.12 (доходности, MOVE, секторы, спред); COT от 24.11 устарел на 9 дней; Brent: High ниже Prev Close, возможна аномалия при смене контракта (не подтверждена).
- Скоринг T3 (COT) выставлен только для Gold; у остальных активов T3 = N/A.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** N/A
- **Move %:** 0.00%

⏰ 2026-12-03 13:06: Investing.com: US senators to grill Nvidia CEO Jensen Huang over China in first public hearing.
⏰ 2026-12-03 13:06: Investing.com: Why is NVIDIA stock sliding today?
⏰ 2026-12-03 13:00: CNBC: Bitcoin plunges 11% as quantum security worries grow.
⏰ 2026-12-03 13:00: CNBC: Nvidia's chips helped train a Chinese satellite's AI. Then Iran used it to attack the U.S.
⏰ 2026-12-03 12:37: CNBC: Russia urges foreign diplomats to leave Kyiv after strikes damage German embassy, UK envoy residence.
⏰ 2026-12-03 12:26: Bloomberg (Google News): US Stocks Mixed Before Huang's Return to Congress: Markets Wrap.
⏰ 2026-12-03 12:19: ABC News (Google News): Jobs report to provide snapshot of hiring as Fed weighs interest rate hike.
⏰ 2026-12-03 12:08: Reuters via Investing.com (Google News): Stablecoin demand bolsters dollar, lowers Treasury yields, BIS study shows.
⏰ 2026-12-03 11:48: CNBC (Google News): Treasury yields ease as traders look ahead to jobs data, Fed's rates decision.
⏰ 2026-12-03 11:35: Bloomberg (Google News): Oil Extends Rally as Fresh Hormuz Attacks Raise Supply Risks.
⏰ 2026-12-03 11:16: CNBC: Salesforce stock sinks 10% on weak earnings and revenue forecast.
⏰ 2026-12-03 09:06: BigGo Finance (Google News): Bitcoin Falls to $56K as Fed Rate-Hike Bets Return and Trump Media Pledges Coins to Offshore Lender.
⏰ 2026-12-03 09:00: CoinDesk (Google News): BTC news: Below $57,000 as 50-basis-point Fed rate hike talk returns.
⏰ 2026-12-03 07:50: OilPrice.com (Google News): Oil Prices Edge Lower Despite Mounting Middle East Supply Risks.
⏰ 2026-12-03 07:47: CNBC: U.S. lawmakers set to vote on shutting Chinese automakers out of American market.
⏰ 2026-12-03 05:51: CNBC: 'I did not believe Megaspeed was diverting chips to China,' Jensen Huang says ahead of public hearing.
⏰ 2026-12-03 04:13: Reuters (Google News): Oil falls as investors weigh mounting supply against Gulf shipping attacks.
⏰ 2026-12-02 23:16: Yahoo Finance (Google News): Donald Trump's New Proposed Tariffs Could Make Kevin Warsh's Job Harder. Here's What That Could Mean for the S&P 500.
⏰ 2026-12-02 19:40: Chase Bank (Google News): Will the Fed 'shock people' at its December 2026 meeting? Fed's Waller thinks a half-point hike may be needed.
⏰ 2026-12-02 18:36: 24/7 Wall St. (Google News): Trump Just Targeted 14 Trading Partners With New Tariffs. Getting Rid of Them May Be Harder Than Wall Street Thinks.
⏰ 2026-12-02 15:49: Reuters (Google News): Fed to raise interest rates this month and again early next year.
