---
id: "2026-12-04-LOG"
date: "2026-12-04"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.56
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 104.845
us10y_yield: 5.046
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 19.04
move_index: 92.72
sp500_futures: 7366.0
nasdaq_futures: 27082.0
dow_futures: N/A
eu50_index: 6238.94
gold_spot: 3735.4
wti_crude: 82.39
btc_price: 51998.09
net_liquidity: N/A
total_assets: 40
directional_count: 1
supporting_count: 7
conflicted_count: 32
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-03]]"
raw: "[[2026-12-04-RAW]]"
week: "[[Macro Week 2026-W49]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-04 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-04 16:10:29 (Kiev), это примерно 09:10 по Нью-Йорку. Европейская сессия идёт, кэш-сессия США ещё не открыта. Значения Last по фьючерсам и FX текущие, а не итоговые закрытия. Отчёт по занятости за ноябрь к этому моменту уже опубликован (новости с 15:48 и 16:01 Kiev).
> - ⏸ Последний бар датирован **2026-12-03** (закрытие четверга) у `^MOVE` и секторных ETF (`XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV`). Все цифры по ним в логе относятся к 03.12. Доходности `^IRX`, `^FVX`, `^TNX`, `^TYX` и спред 10Y−3M имеют бары за 04.12.
> - Для YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB котировок в дампе нет (N/A).
> - `EUR/GBP` и `AUD/NZD` в дамп не входят, их можно посчитать только расчётно из мажоров.
> - Brent: Last 88.08 ниже Low дня 90.39 при объёме всего 7 975. Данные подозрительны (возможна смена контракта), поэтому Brent не торгуется.
> - FRED (Net Liquidity, ставки, кредит), календарь событий и GDELT в дамп не входят. Точная дата заседания ФРС в RAW отсутствует, есть только «на следующей неделе».

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Рынок на **4 декабря 2026 года** (срез 16:10 Kiev) находится в режиме **«технологический risk-off + слабая занятость + нефть под давлением + капитуляция крипты»**. Рынок поделён надвое: техсектор падает, остальные площадки держатся. `NQ=F` 27082.0 (−2.08%, High 27737.0, Low 26931.25) стоит всего на 150.75 п. выше минимума дня, `ES=F` 7366.0 (−0.67%), а `RTY=F` 2782.3 (−0.01%) практически не изменился. Давление сосредоточено в мегакэпах и AI, а не распределено по всему рынку. Катализаторы в новостях:
- Отчёт о финансах OpenAI: «Tech Futures Tumble On OpenAI Report» (IBD), «Nvidia, Oracle and other AI stocks fall as new questions emerge about OpenAI's finances» (MarketWatch), «AI Stocks Slide And Nasdaq Futures Fall After Report Of OpenAI's Revenue Woes» (Forbes).
- Последствия слушания Дженсена Хуанга в Сенате: сенатор Крамер называет его «too cozy with China», Трамп «saw nothing criminal» и хочет, чтобы Конгресс свернул слушания (CNBC).
- Страхи кибер- и AI-атак перед payrolls (Yahoo Finance) и предупреждение ОЭСР об угрозе «AI-driven market crash» и последствиях войны на Ближнем Востоке (Guardian).

**Занятость и ФРС.** Рынок труда неожиданно просел: по CNBC и Investing.com, занятость в ноябре **−6 000**, безработица **4.0%**. Politico пишет, что «US job growth stalls… muddying the Fed's outlook». Фон по ставке при этом остаётся ястребиным. По NYT, на следующей неделе на заседании ФРС ожидается повышение ставки. Motley Fool называет повышение «практически несомненным», а Reuters («A final rate reckoning») готовит рынок к решению. Трамп сообщил, что председатель ФРС Уорш позвонил ему и хвалил состояние экономики. Точной даты и времени решения в RAW нет, поэтому ⏸ Wait Event не присвоен, но по USD-чувствительным активам риск ограничен Half.

**Доходности** (бары за 04.12, внутри сессии) снижаются после данных по труду, о чём пишет CNBC («10-year Treasury yield slides after unexpected November decline in jobs»):
- `US10Y` 5.046% (−3.0 б.п., High 5.078 / Low 5.008), `US30Y` 5.394% (−2.4 б.п.), `5Y` 4.889% (−3.4 б.п.), `3M` 4.207% (−0.6 б.п.).
- Спред 10Y−3M сузился до 83.9 б.п. (−2.4 б.п., накануне 86.3). Рост на коротком конце быстрее, чем на длинном: 5Y падает быстрее 30Y, спред 30Y−5Y расширился до 50.5 б.п. (накануне 49.5), то есть кривая бычье стипнится.
- WSJ отмечает, что глобальные доходности снижаются на фоне опасений по крипте. MarketWatch цитирует стратега BofA, который видит в доходностях сигнал, предшествовавший кризису 2008 года и пузырю в Японии.
- ⏸ `MOVE` 92.72 (+3.68%, 03.12) вырос: волатильность облигаций выше, но остаётся умеренной.
- `VIX` 19.04 (+3.14%, High 21.53, Low 19.04): индикатор развернулся от дневного максимума и стоит на минимуме, то есть паники нет.

**Доллар и FX.** `DXY` 104.845 (−0.19%, High 105.308, Low 104.65) слабеет вслед за доходностями. Слабость доллара неширокая: `EUR/USD` 1.0838 (−0.06%) почти не двигается, `GBP/USD` 1.2989 (−0.22%) и `USD/JPY` 160.548 (−0.02%) на месте, `USD/CHF` 0.8510 (+0.32%) растёт, `USD/CAD` 1.4198 (−0.24%) снижается на фоне роста занятости в Канаде. Сильнее всего проседают товарные валюты: `NZD/USD` 0.5387 (−0.80%), `AUD/USD` 0.6597 (−0.59%). Расчётный `AUD/NZD` ≈ 1.2246 (≈+0.22%, накануне ≈1.2219) показывает, что NZD слабее AUD. Расчётный `EUR/GBP` ≈ 0.8344 (≈+0.16%, накануне ≈0.8331): евро сильнее фунта.

**Сырьё.** Нефть падает: `WTI` 82.39 (−2.34%, High 84.58, Low 82.02) и `Brent` 88.08 (−5.23%, данные аномальны). Reuters и Investing.com объясняют это ростом запасов США, который перевешивает риски поставок на Ближнем Востоке. Brent−WTI сузился до 5.69 $ (накануне 8.58). `NatGas` 3.625 (−0.93%). Металлы отступают: `Gold` 3735.4 (−0.94%, High 3778.7, Low 3653.6), `Silver` 45.385 (−1.18%), `Copper` 5.595 (−0.41%). Yahoo Finance объясняет слабость золота ожиданиями по ставке ФРС. Gold/Silver 82.30 (накануне 82.11).

**Акции вне США.** Европа растёт: `DAX` 25982.61 (+0.66%), `EU50` 6238.94 (+0.29%), `UK100` 11014.40 (+0.80%), все три у максимумов дня. Для импортёра энергии падение нефти естественно поддерживает индексы. `Nikkei 225` 59944.73 (−2.70%, High 62157.84, Low 59748.54) падает вслед за техсектором США, Last у Low. HSI и ASX 200 в дампе нет.

**Крипта.** `BTC-USD` 51 998.09 (−1.45%, High 53 490.88, Low 50 093.70). CNBC: «Bitcoin flirts with breaking $50,000 mark after 'largest capitulation' ever» и «Bitcoin sell-off tests Trump Media's new $200 million loan». `ETH-USD` 1 581.22 (−1.85%). **Crypto Fear & Greed = 6 (Extreme Fear)**, вчера 13. Bybit: funding положительный (+0.0100%), L/S 3.29 и 3.50, то есть лонгов много даже после обвала.

**Ликвидность.** TGA 944 665 млн $ на 02.12 (динамики к прошлому значению в RAW нет), Net Liquidity N/A. Прочие заголовки: RBI в Индии повысил ставку «jumbo hike» (Reuters), спикеры ЕЦБ (Lane, Vujčić) говорят об институциональных рамках и AI, без сигналов по ставке.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` Neutral (54%) ──► **Weakest FX against USD:** `NZD/USD` (−0.80%) и `AUD/USD` (−0.59%). `AUD/NZD` расчётно ↑ (≈+0.22%) показывает, что именно NZD слабейший из Comdolls, то есть приоритетный кандидат в шорт, а `AUD/USD` защищён кроссом. `GBP/USD` (−0.22%) слабее евро (`EUR/GBP` расчётно ↑), но данных BoE и Gilt нет. **Strongest FX:** `USD/CAD` ↓ (−0.24%, Canada jobs rebound, без поддержки нефтью) и `EUR/USD` как наименее слабый мажор. `USD/CHF` растёт (+0.32%) против слабого доллара: франк слабеет без объяснения в RAW. Скандинавы и EM в дампе отсутствуют.
- **Equities Transmission:** отчёт об OpenAI и итоги слушания Хуанга ──► `NQ=F` ↓ (−2.08%) ──► `Nikkei` ↓ (−2.70%). `ES=F` ↓ слабее (−0.67%), `RTY=F` flat. Европа растёт при дешёвой нефти (`DAX` +0.66%, `UK100` +0.80%, `EU50` +0.29%). Секторы ⏸ 03.12: `XLK` +1.84% против `XLF` −1.07% и `XLE` −1.27%. Вчерашний рост техсектора сменился сегодняшней распродажей. HSI и ASX 200 в дампе нет.
- **Divergence Alerts:** (1) `NQ` −2.08% при `RTY` −0.01% и росте Европы: слабость специфична для AI/техсектора. (2) `US10Y` ↓ после слабого payrolls, но техсектор не получает поддержки: доминирует риск доходов AI, а не ставки. (3) `Gold` ↓ (−0.94%) при слабом `DXY` и падающих доходностях: ставка ФРС на следующей неделе перевешивает. (4) `NZD/USD` −0.80% и `AUD/USD` −0.59% при `DXY` −0.19%: слабость товарной группы, а не доллара. (5) `USD/CAD` ↓ при `WTI` ↓: CAD поддержан занятостью. (6) Brent Last ниже Low: аномалия данных. (7) `BTC` и `ETH` ↓ при F&G 6 и положительном funding.

---

### 🚥 Daily Signal Matrix (38+ Assets)

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bearish | 0.60 | 🟡 Supporting | Half | Short Priority | N/A | 7366.0 | −0.67% (High 7420.25 / Low 7316.75), Last в середине диапазона. Слабее остального рынка не выглядит: `RTY` −0.01%, давит `NQ` (−2.08%). Решение ФРС на следующей неделе. |
| **NQ=F** | Bearish | 0.71 | 🟢 Directional | Full | Short Priority | N/A | 27082.0 | −2.08% (High 27737.0 / Low 26931.25), Last у Low. Отчёт о доходах OpenAI, Nvidia/Oracle ↓, Huang hearing, `Nikkei` −2.70%. `10Y` ↓ не помогает технологиям. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 2782.3 | −0.01% (High 2790.6 / Low 2758.5). Не подтверждает ни слабость `NQ`, ни рост Европы. |
| **EU50** | Neutral | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 6238.94 | +0.29% (High 6240.98 / Low 6175.57). Дешёвая нефть поддерживает, но нет FRA40 и OAT/Bund; `NQ` −2.08% — зона 55–58% с равными драйверами. |
| **DAX** | Bullish | 0.64 | 🟡 Supporting | Half | Long (dip) | N/A | 25982.61 | +0.66% (High 25988.37 / Low 25683.29), Last у High. `WTI` −2.34% снижает издержки, `DXY` −0.19%. Риск: распродажа US-техсектора перед открытием. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. |
| **UK100** | Bullish | 0.60 | 🟡 Supporting | Half | Long | N/A | 11014.4 | +0.80% (High 11015.36 / Low 10914.08), Last у High. Слабый `GBP/USD` (−0.22%) помогает экспортёрам, падение нефти давит на энергетический вес. Gilt нет. |
| **NK225** | Bearish | 0.65 | 🟡 Supporting | Half | Short Priority | N/A | 59944.73 | −2.70% (High 62157.84 / Low 59748.54), Last у Low. Следует за `NQ`; `USD/JPY` −0.02% не даёт иенного фактора. Half из-за размера диапазона. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` в дампе. |
| **DXY** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | Neutral | 104.845 | −0.19% (High 105.308 / Low 104.65). Слабый payrolls и падение доходностей против ожидания повышения ставки ФРС на следующей неделе. Края нет. |
| **EUR/USD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | Short | 1.0838 | −0.06% (High 1.0859 / Low 1.0796). Расчётный `EUR/GBP` ≈ 0.8344 (≈+0.16%) показывает, что евро не слабее фунта. COT: нетто-шорт EUR −122 904, сокращён на +19 806 (данные от 24.11). |
| **GBP/USD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.2989 | −0.22% (High 1.3009 / Low 1.2919). Слабее евро (`EUR/GBP` расчётно ↑), но данных BoE и Gilt нет. |
| **USD/JPY** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 160.548 | −0.02% (High 161.166 / Low 160.367). Падающие доходности против ястребиной ФРС. JGB и иенные кроссы в дампе отсутствуют. |
| **USD/CHF** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8510 | +0.32% (High 0.8545 / Low 0.8490) при слабом `DXY`: рост не объясняется данными RAW. SNB нет. |
| **AUD/USD** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.6597 | −0.59% (High 0.6630 / Low 0.6557). `Copper` −0.41%, `Silver` −1.18% давят, но `AUD/NZD` ↑ защищает AUD относительно NZD. Данных PBoC/RBA нет. |
| **NZD/USD** | Bearish | 0.64 | 🟡 Supporting | Half | Short Priority | N/A | 0.5387 | −0.80% (High 0.5398 / Low 0.5364). `AUD/NZD` ≈ 1.2246 (≈+0.22%) подтверждает NZD как слабейший Comdoll. Данных Fonterra/RBNZ нет, поэтому Half. |
| **USD/CAD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.4198 | −0.24% (High 1.4288 / Low 1.4171). Рост занятости в Канаде поддерживает CAD, `WTI` −2.34% давит. Драйверы разнонаправлены. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `EUR/GBP` в дампе (расчётно EUR/USD ÷ GBP/USD ≈ 0.8344, ≈+0.16%). |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/NZD` в дампе (расчётно AUD/USD ÷ NZD/USD ≈ 1.2246, ≈+0.22%). |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть 3M 4.207% и 5Y 4.889% за 04.12). |
| **US10Y** | Neutral | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.046% | −3.0 б.п. (High 5.078% / Low 5.008%). Слабый payrolls (−6 000) тянет вниз, ожидание повышения ФРС и уровень >5% тянут вверх; зона 55–58% с равными драйверами. Bund нет, спред US-DE не посчитать. |
| **US30Y** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.394% | −2.4 б.п. (High 5.418% / Low 5.379%). 5Y (−3.4 б.п.) падает быстрее 30Y: бычий стипнинг. Спред 30Y−10Y 34.8 б.п. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | Long | 3735.4 | −0.94% (High 3778.7 / Low 3653.6). Слабый `DXY` и падающие доходности поддерживают, ожидание повышения ФРС давит (Yahoo Finance). COT: нетто-лонг 157 349 (−8 783, данные от 24.11). Края нет. |
| **Silver** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 45.385 | −1.18% (High 46.285 / Low 43.20), диапазон ≈7%. Gold/Silver 82.30 (накануне 82.11), `Copper` −0.41%: нет чёткого драйвера. |
| **Copper** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 5.595 | −0.41% (High 5.7005 / Low 5.4935). Китайских драйверов (PBoC) и HSI в RAW нет, `AUD/USD` ↓ слабо подтверждает. |
| **WTI** | Bearish | 0.67 | 🟡 Supporting | Half | Short Priority | N/A | 82.39 | −2.34% (High 84.58 / Low 82.02), Last у Low. Рост запасов США перевешивает риски Ближнего Востока (Reuters), слабая занятость, `XLE` ⏸ −1.27%. Half: Brent недостоверен, `USD/CAD` ↓ не подтверждает. |
| **Brent** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 88.08 | −5.23%, Last ниже Low 90.39 (High 93.13), объём 7 975: возможна смена контракта. Спред Brent−WTI 5.69 $ против 8.58 $ накануне. Данные недостоверны. |
| **NatGas** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.625 | −0.93% (High 3.726 / Low 3.581): драйверов в RAW нет. |
| **VIX** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 19.04 | +3.14% (High 21.53 / Low 19.04), Last у Low: откат от пика дня. ⏸ `MOVE` 92.72 (+3.68%, 03.12) умеренный, системного стресса нет. |
| **BTC** | Bearish | 0.59 | 🟡 Supporting | Half | Short (bounce) | N/A | 51998.09 | −1.45% (High 53490.88 / Low 50093.70). CNBC: «largest capitulation» ever, Trump Media loan под давлением. Funding +0.0100%, OI +7.98% при падении, L/S 3.29. Fear & Greed 6 и риск сквиза удерживают Half. |
| **ETH** | Neutral | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1581.22 | −1.85% (High 1621.75 / Low 1534.06). `ETH/BTC` ≈ 0.03041 (−0.41%) слабее BTC. L/S 3.50, funding +0.0100%, спот между Put wall 1 500 и Max Pain 1 620: зона 55–58% без перевеса. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

#### 🟢 NQ=F — Directional Clarity (Short Priority)
- **Bull Bear Score:** `[T1] -0.8 / [T2] -1.0 / [T3] N/A / [T4] -0.3 -> 29% (71% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` снизился на −3.0 б.п. до 5.046% после неожиданного падения занятости (−6 000, безработица 4.0%), но остаётся выше 5%. Ожидание повышения ставки ФРС на следующей неделе (NYT, Motley Fool, Reuters) сохраняет высокую дисконтную ставку для long-duration техсектора. Снижение доходностей обычно поддерживает NQ, но сегодня не помогает, так как доминирует риск доходов AI. T1 ограничен −0.8 из-за этого частичного смягчения.
- **2. Cross & Intermarket:** `NQ` −2.08% против `ES` −0.67% и `RTY` −0.01%: слабость специфична для AI/мегакэпов. `Nikkei` −2.70% подтверждает. Европа (`DAX` +0.66%, `UK100` +0.80%) растёт, то есть риск-офф не глобальный. `XLK` ⏸ +1.84% (03.12) показывает, что вчерашний рост техсектора сегодня отыгрывается. Заголовки: «Nvidia, Oracle and other AI stocks fall» (MarketWatch), Huang hearing (CNBC).
- **3. Commodities & Net Liquidity:** `WTI` −2.34% снижает инфляционное давление, но не компенсирует рисков по AI-капексу. `Gold` −0.94%: защитный спрос не растёт. Net Liquidity N/A; TGA 944 665 млн $ на 02.12, динамики к прошлому значению в RAW нет.
- **4. COT & Sentiment:** COT по NQ не входит в дамп. `VIX` 19.04 (+3.14%) откатился от High 21.53, паники нет. Риск: Last всего на 150.75 п. выше Low, возможен технический отскок, и OECD/IBD-заголовки о пузыре AI уже в цене.
- **5. Execution Plan:** Продажа на отскоке в зону 27334.1 (середина диапазона, расчётно) – 27656.5 (Prev Close), стоп 27745.0 (над High 27737.0), цель 26931.25 (Low дня), затем 26528.4 (Low − 0.5 диапазона 805.75, расчётно). Отмена при закрытии выше 27656.5.

#### 🟡 ES=F — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.4 / [T2] -0.5 / [T3] N/A / [T4] -0.1 -> 40% (60% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` 5.046% (−3.0 б.п.) и `US30Y` 5.394% (−2.4 б.п.) снижаются, но ястребиная ФРС на следующей неделе сохраняет верхний предел для мультипликаторов. T1 мягкий.
- **2. Cross & Intermarket:** `ES` −0.67% значительно лучше `NQ` (−2.08%), а `RTY` −0.01% и Европа растут: индекс тянут вниз мегакэпы, рынок в целом держится. Секторы ⏸ 03.12: `XLK` +1.84%, `XLF` −1.07%, `XLE` −1.27%, `XLI` +0.83%.
- **3. Commodities & Net Liquidity:** Нефть падает, золото слабеет: ни инфляционного, ни защитного импульса нет. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по ES не входит в дамп. Half Risk из-за события ФРС на следующей неделе и отсутствия YM/FRA40 для проверки широты.
- **5. Execution Plan:** Продажа на отскоке в зону 7368.5 (середина диапазона, расчётно) – 7415.5 (Prev Close), стоп 7425.0 (над High 7420.25), цель 7316.75 (Low дня), затем 7265.0 (Low − 0.5 диапазона 103.5, расчётно). Отмена при закрытии выше 7415.5.

#### 🟡 NK225 — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.4 / [T2] -0.8 / [T3] N/A / [T4] -0.3 -> 35% (65% Bearish)`
- **1. Rates & Monetary Driver:** Данных BoJ и JGB в RAW нет. Падение `US10Y` (−3.0 б.п.) не поддерживает акции Японии, так как `USD/JPY` −0.02% не даёт иенного стимула. T1 ограничен.
- **2. Cross & Intermarket:** `Nikkei` −2.70% (59944.73, у Low 59748.54) следует за `NQ` −2.08%: перетекание слабости техсектора в Азию. Накануне индекс был на 61609.90 (+, бар 03.12), то есть коррекция после роста. HSI и ASX 200 для проверки региональной картины нет.
- **3. Commodities & Net Liquidity:** `Copper` −0.41% и `Silver` −1.18% не поддерживают циклические акции. Net Liquidity N/A.
- **4. COT & Sentiment:** COT не входит. Диапазон 2409.30 п. (≈4%) требует Half. Risk: отскок при стабилизации NQ.
- **5. Execution Plan:** Продажа на отскоке в 60953.2 (середина диапазона, расчётно), добор у Prev Close 61609.9. Стоп 62170.0 (над High 62157.84), цель 59748.54 (Low), затем 58543.9 (Low − 0.5 диапазона, расчётно). Отмена при закрытии выше 61609.9.

#### 🟡 WTI (CL=F) — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.5 / [T2] -0.9 / [T3] N/A / [T4] -0.3 -> 33% (67% Bearish)`
- **1. Rates & Monetary Driver:** Слабый payrolls (−6 000) и предупреждение ОЭСР об AI-кризисе и последствиях войны на Ближнем Востоке снижают ожидания спроса. Повышение ФРС на следующей неделе ужесточает условия. Но прямой связи со ставкой в RAW нет, поэтому T1 умеренный.
- **2. Cross & Intermarket:** `Brent` −5.23% формально подтверждает, но его данные аномальны (Last ниже Low). `XLE` ⏸ −1.27% (03.12) показывает слабость энергетики. `USD/CAD` ↓ (−0.24%) не подтверждает слабость нефти: CAD поддержан занятостью. Европа растёт при дешёвой нефти, это нормальная реакция импортёра.
- **3. Commodities & Net Liquidity:** Reuters/Investing.com: рост запасов США перевешивает перебои на Ближнем Востоке. `NatGas` −0.93%. Brent−WTI сузился до 5.69 $ (накануне 8.58). Net Liquidity N/A; TGA 944 665 млн $ на 02.12.
- **4. COT & Sentiment:** COT по нефти не входит. Риск: геополитические заголовки (Ближний Восток) могут быстро развернуть цену, Last 82.39 лишь на 0.37 выше Low.
- **5. Execution Plan:** Продажа на отскоке в зону 83.30 (середина диапазона, расчётно) – 84.36 (Prev Close), стоп 84.65 (над High 84.58), цель 82.02 (Low), затем 80.74 (Low − 0.5 диапазона 2.56, расчётно). Отмена при закрытии выше 84.36.

#### 🟡 NZD/USD — Supporting (Short Priority, Half Risk)
- **Bull Bear Score:** `[T1] -0.4 / [T2] -0.9 / [T3] N/A / [T4] -0.1 -> 36% (64% Bearish)`
- **1. Rates & Monetary Driver:** Данных RBNZ и Fonterra в RAW нет. Ожидание повышения ставки ФРС сохраняет процентное преимущество доллара, хотя `US10Y` и `DXY` снижаются (−3.0 б.п. и −0.19%). T1 ограничен.
- **2. Cross & Intermarket:** Расчётный `AUD/NZD` ≈ 1.2246 (≈+0.22%): NZD слабее AUD, значит NZD слабейший Comdoll. `NZD/USD` −0.80% при `DXY` −0.19%: слабость собственная, не долларовая. `AUD/USD` −0.59%, `Copper` −0.41%, `Silver` −1.18% и `Nikkei` −2.70% подтверждают неприятие риска.
- **3. Commodities & Net Liquidity:** Металлы и нефть под давлением, что ухудшает условия торговли сырьевых валют. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по NZD не входит. Риск: слабый доллар после payrolls может дать отскок, и Last 0.5387 лишь в 0.0023 выше Low.
- **5. Execution Plan:** Продажа от 0.5381 (середина диапазона, расчётно) – 0.5398 (High), стоп 0.5405, цель 0.5364 (Low), затем 0.5347 (Low − 0.5 диапазона 0.0034, расчётно). Отмена при закрытии выше 0.5431 (Prev Close).

#### 🟡 DAX — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.4 / [T2] +0.7 / [T3] N/A / [T4] +0.3 -> 64% (64% Bullish)`
- **1. Rates & Monetary Driver:** Снижение доходностей (`US10Y` −3.0 б.п.) и слабый `DXY` (−0.19%) помогают европейским акциям. Данных по Bund и ECB-ставкам нет: выступления Lane и Vujčić касаются рамок и AI, без сигналов по ставке.
- **2. Cross & Intermarket:** `DAX` +0.66%, `EU50` +0.29%, `UK100` +0.80% растут вместе, а `NQ` падает: Европа не вовлечена в распродажу AI. Дешёвая нефть (`WTI` −2.34%) снижает издержки, Oil ↓ + DAX ↑ соответствует норме. FRA40 и OAT/Bund нет, поэтому полная картина региона недоступна.
- **3. Commodities & Net Liquidity:** Падение нефти и газа (`NatGas` −0.93%) выгодно энергоимпортёру. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по DAX не входит. Риск: открытие США при `NQ` −2.08% может втянуть Европу в распродажу, Last у High 25988.37.
- **5. Execution Plan:** Лонг на откате к 25835.8 (середина диапазона, расчётно) с добором у Prev Close 25812.68. Стоп 25670.0 (под Low 25683.29), цель 25988.37 (High), затем 26293.5 (High + диапазон 305.08, расчётно). Отмена при закрытии ниже 25683.29.

#### 🟡 BTC — Supporting (Short on Bounce, Half Risk)
- **Bull Bear Score:** `[T1] -0.3 / [T2] -0.5 / [T3] N/A / [T4] -0.1 -> 41% (59% Bearish)`
- **1. Rates & Monetary Driver:** WSJ: «Global Bond Yields Fall on Crypto Concerns», то есть крипта сама влияет на рынок облигаций. Повышение ставки ФРС на следующей неделе остаётся давлением, но слабый payrolls и падение доходностей смягчают T1.
- **2. Cross & Intermarket:** `BTC` −1.45%, `ETH` −1.85%, `ETH/BTC` ≈ 0.03041 (−0.41%): ETH слабее. `NQ` −2.08% добавляет давление через риск-аппетит. CNBC: «largest capitulation» ever, «Bitcoin sell-off tests Trump Media's new $200 million loan».
- **3. Commodities & Net Liquidity:** `Gold` −0.94%: деньги не перетекают в металлы. Net Liquidity N/A; TGA 944 665 млн $ на 02.12.
- **4. COT & Sentiment:** Fear & Greed 6 (Extreme Fear, вчера 13). Bybit: funding +0.0100% (≈10.95% годовых, расчётно), OI +7.98% ($3 923 млн) при падении цены, L/S 3.29 (≈77% лонгов): позиции переполнены лонгами, риск каскадной ликвидации. Deribit (экспирация 05.12): Put wall 45 000, Max Pain 55 000, Call wall 55 000, P/C 0.84; спот 52 624 между стенами, Max Pain на ≈5.6% выше Bybit-цены (52 061.70).
- **5. Execution Plan:** Шорт на отскоке к 53 419.0 (Last Bybit 52 061.70 + 0.4 × ATR14 3 393.13, расчётно), стоп 55 454.8 (Last + ATR14), цель 50 093.7 (Low дня), затем 48 668.6 (Last − ATR14, расчётно). Отмена при закрытии выше 55 000 (Call wall и Max Pain). Half Risk из-за контрарного Extreme Fear и риска сквиза.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-04 16:10:29 Kiev; значения внутри сессии. ⏸ `^MOVE` и секторные ETF — бары за 2026-12-03. Новости: 60 позиций RSS; сбоев активов 0, устаревших 7.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) | 4.207% | −0.6 | 4.223 | 4.200 |
| US05Y (`^FVX`) | 4.889% | −3.4 | 4.929 | 4.837 |
| **US10Y** (`^TNX`) | **5.046%** | −3.0 | 5.078 | 5.008 |
| **US30Y** (`^TYX`) | **5.394%** | −2.4 | 5.418 | 5.379 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** 83.9 б.п. (−2.4 б.п.; накануне 86.3). Расчётно: 10Y−5Y = 15.7 б.п. (накануне 15.3), 30Y−10Y = 34.8 б.п. (накануне 34.2), 5Y−3M = 68.2 б.п. (накануне 71.0), 30Y−5Y = 50.5 б.п. (накануне 49.5). **OAT/Bund:** N/A. Кривая бычье стипнится: 5Y (−3.4 б.п.) падает быстрее 30Y (−2.4 б.п.).
- **TGA (Treasury DTS, closing):** 944 665 млн $ на 2026-12-02 (динамика к предыдущему значению N/A). **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** | 104.8450 | −0.19% | 105.3080 | 104.6500 |
| EUR/USD | 1.0838 | −0.06% | 1.0859 | 1.0796 |
| GBP/USD | 1.2989 | −0.22% | 1.3009 | 1.2919 |
| USD/JPY | 160.5480 | −0.02% | 161.1660 | 160.3670 |
| USD/CHF | 0.8510 | +0.32% | 0.8545 | 0.8490 |
| AUD/USD | 0.6597 | −0.59% | 0.6630 | 0.6557 |
| NZD/USD | 0.5387 | −0.80% | 0.5398 | 0.5364 |
| USD/CAD | 1.4198 | −0.24% | 1.4288 | 1.4171 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8344 | ≈+0.16% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2246 | ≈+0.22% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

**CFTC COT (non-commercial net, отчёт от 2026-11-24):**
- **XAU:** нетто-лонг **157 349** (−8 783 за неделю): лонги сокращаются, но позиция крупная.
- **EUR:** нетто-шорт **−122 904** (+19 806 за неделю): шорты сокращаются. Остальные рынки в дамп не входят (N/A). Данные устарели на 10 дней относительно даты лога.

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7366.00 | −0.67% | 7420.25 | 7316.75 |
| NQ=F | 27082.00 | −2.08% | 27737.00 | 26931.25 |
| RTY=F | 2782.30 | −0.01% | 2790.60 | 2758.50 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX | 25982.61 | +0.66% | 25988.37 | 25683.29 |
| EU50 | 6238.94 | +0.29% | 6240.98 | 6175.57 |
| UK100 | 11014.40 | +0.80% | 11015.36 | 10914.08 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| Nikkei 225 (бар 04.12) | 59944.73 | −2.70% | 62157.84 | 59748.54 |

| Сектор (⏸ бар 03.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 167.09 | +1.84% | 168.36 | 163.75 |
| XLF (Financials) | 56.60 | −1.07% | 56.63 | 56.03 |
| XLE (Energy) | 62.83 | −1.27% | 63.58 | 62.77 |
| XLU (Utilities) | 44.65 | +0.34% | 44.77 | 44.32 |
| XLI (Industrials) | 172.30 | +0.83% | 173.04 | 170.44 |
| XLV (Health Care) | 182.52 | −0.72% | 183.27 | 181.05 |

- **Ротация (03.12):** `XLK` опережает `XLF` на ≈2.9 п.п., `XLE` на ≈3.1 п.п. и `XLV` на ≈2.6 п.п. 04.12: `NQ=F` (−2.08%) резко слабее `ES=F` (−0.67%), `RTY=F` −0.01%, то есть вчерашний рост техсектора отыгрывается. Европа (`DAX` +0.66%, `UK100` +0.80%) сильнее США, Япония (`Nikkei` −2.70%) слабее.

**Volatility, Metals & Energy:**
- **VIX:** 19.04 (+3.14%; High 21.53 / Low 19.04; Prev 18.46). ⏸ **MOVE** (03.12): 92.72 (+3.68%; High 95.76 / Low 91.39; Prev 89.43).
- **Gold:** 3735.40 (−0.94%; High 3778.70 / Low 3653.60; Prev 3770.90). **Silver:** 45.385 (−1.18%; High 46.285 / Low 43.20; Prev 45.926). **Gold/Silver ratio:** 82.30 (накануне 82.11). **Copper:** 5.5950 (−0.41%; High 5.7005 / Low 5.4935).
- **WTI:** 82.39 (−2.34%; High 84.58 / Low 82.02; Prev 84.36). **Brent:** 88.08 (−5.23%; High 93.13 / Low 90.39; Prev 92.94; Last ниже Low, объём 7 975, данные аномальны). **Brent−WTI:** 5.69 $ (накануне 8.58 $). **NatGas:** 3.625 (−0.93%; High 3.726 / Low 3.581).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD (Yahoo):** 51 998.09 (−1.45%; High 53 490.88 / Low 50 093.70). **ETH-USD:** 1 581.22 (−1.85%; High 1 621.75 / Low 1 534.06). **ETH/BTC:** ≈0.03041 (накануне ≈0.03053, −0.41%).
- **Crypto Fear & Greed:** **6 — Extreme Fear** (вчера 13).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 52 061.70 | +0.0100% (≈10.95% годовых, расчётно) | 75 356 | 3 923 | +7.98% | 3.29 (≈77% лонгов) | 3 393.13 (≈6.5% цены) |
| ETHUSDT | 1 583.33 | +0.0100% (≈10.95% годовых, расчётно) | 788 615 | 1 249 | +4.68% | 3.50 (≈78% лонгов) | 97.45 (≈6.2% цены) |

| Deribit (экспирация 2026-12-05) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 52 624 | 55 000 | 45 000 | 55 000 | 0.84 | 414 881 |
| ETH | 1 580 | 1 900 | 1 500 | 1 620 | 0.58 | 1 663 049 |

- **Интерпретация:** BTC (Bybit 52 061.70) на ≈13.6% выше Put wall 45 000 и на ≈5.6% ниже Max Pain и Call wall 55 000, поэтому уровень 55 000 работает как магнит и сопротивление до экспирации. P/C 0.84 говорит о более защитном позиционировании, чем у ETH. ETH (1 583.33) выше Put wall 1 500 (≈5.3%) и ниже Max Pain 1 620 (≈2.3%); P/C 0.58 указывает на call-перекос, Call wall 1 900 далеко (≈20%). Положительный funding и L/S 3.29 и 3.50 при росте OI (+7.98% и +4.68%) на падении цены означают переполненные лонги: риск ликвидации лонгов при пробое Low 50 093.70, но Fear & Greed 6 даёт риск контрарного отскока.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1:** `NQ` ↓ (−2.08%) при `RTY` −0.01%, `DAX` +0.66%, `UK100` +0.80%: слабость специфична для AI/мегакэпов (отчёт об OpenAI), а не для рынка в целом. Шорт `NQ` разрешён Full, шорт `RTY`/Европы нет.
- **Divergence #2:** `US10Y` ↓ (−3.0 б.п.) после слабого payrolls, но `NQ` ↓: снижение доходностей не поддерживает технологии, так как доминирует риск доходов AI. Правило «US10Y ↑ + NQ/YM ↑» не сработало.
- **Divergence #3:** `Gold` ↓ (−0.94%) при слабом `DXY` (−0.19%) и падающих доходностях: давит ожидание повышения ставки ФРС. Правило «DXY ↑ + Gold ↑» не сработало; запрета на шорт золота нет, но края тоже нет.
- **Divergence #4:** `NZD/USD` −0.80% и `AUD/USD` −0.59% при `DXY` −0.19%: слабость товарных валют, а не доллара. `AUD/NZD` расчётно ↑ (≈+0.22%): NZD слабейший.
- **Divergence #5:** `WTI` −2.34% при `USD/CAD` ↓ (−0.24%): CAD поддержан данными по занятости (Canada jobs rebound), а не нефтью.
- **Divergence #6:** `Brent` −5.23% с Last 88.08 ниже Low 90.39 и объёмом 7 975: расхождение данных, вероятна смена контракта. Brent−WTI сузился до 5.69 $ (накануне 8.58 $). Правило «Oil ↑ + GER40/EU50 ↑» не сработало (нефть ↓), `DAX`/`EU50` растут при дешёвой нефти, что нормально для импортёра.
- **Divergence #7:** `USD/CHF` +0.32% при `DXY` −0.19% и риск-офф в техсекторе: франк слабеет без объяснения в RAW.
- **Divergence #8:** `VIX` +3.14%, но Last на Low дня 19.04 (High 21.53): интрадей-страх уже выкуплен. ⏸ `MOVE` +3.68% до 92.72.
- **Divergence #9:** `BTC` ↓ (−1.45%) при Fear & Greed 6 и положительном funding (+0.0100%), OI +7.98%, L/S 3.29: переполненные лонги на «капитуляции», риск двустороннего сквиза.
- **Divergence #10:** занятость −6 000 и безработица 4.0% при ожидании повышения ставки ФРС: смешанный стагфляционный сигнал, снижающий направленность `DXY`, `US10Y`, `Gold`.
- **Правило HSI ↑ + NZD/AUD ↓:** не проверяется, HSI в дампе N/A.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** ES, NQ, RTY, DAX, EU50, UK100, Nikkei (бар 04.12), DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, золото, серебро, медь, WTI, Brent (аномальный), NatGas, VIX, ⏸ MOVE, 3M/5Y/10Y/30Y и спред 10Y−3M, ⏸ секторные ETF, BTC, ETH, Bybit, Deribit, Fear & Greed, TGA, COT (XAU, EUR).
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, EUR/GBP и AUD/NZD (только расчётно), USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, календарь событий (дата заседания ФРС), COT по остальным рынкам.
- **Качество данных:** значения Last внутри сессии на 16:10 Kiev (до открытия кэш-сессии США); ⏸-бары от 03.12 (MOVE, секторы); COT от 24.11 устарел на 10 дней; Brent: Last ниже Low, низкий объём, вероятна смена контракта (не подтверждена).
- Скоринг T3 (COT) не выставлялся ни у одного актива в этом логе (у Gold и EUR/USD COT дан только как справочный, T3 = N/A); для остальных активов COT нет.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** N/A
- **Move %:** 0.00%

⏰ 2026-12-04 16:09: CNBC: Trump says he 'saw nothing criminal' in Huang's testimony, wants Congress to wrap hearings.
⏰ 2026-12-04 16:01: CNBC: Labor market slams on brakes as jobs fell by 6,000 in November; unemployment at 4%.
⏰ 2026-12-04 16:01: Politico (Google News): US job growth stalls in November, muddying the Fed's outlook.
⏰ 2026-12-04 15:49: Investing.com: How much regulatory risk does Nvidia face after Huang's Senate testimony?
⏰ 2026-12-04 15:49: Investing.com: Oil extends decline as rising US inventories offset Middle East disruptions.
⏰ 2026-12-04 15:48: Investing.com: US economy unexpectedly shed jobs in November; unemployment rate falls to 4.0%.
⏰ 2026-12-04 15:48: Investing.com: Canada's economy swings back to job growth after three months of losses.
⏰ 2026-12-04 15:45: CNBC: Bitcoin flirts with breaking $50,000 mark after 'largest capitulation' ever.
⏰ 2026-12-04 15:39: CNBC: Sen. Kevin Cramer says Nvidia CEO Jensen Huang is 'too cozy' with China.
⏰ 2026-12-04 15:31: MarketWatch (Google News): Bond yields are flashing the warning that preceded the 2008 crash and Japan's real-estate bust, says Bank of America strategist.
⏰ 2026-12-04 15:13: Investor's Business Daily (Google News): Tech Futures Tumble On OpenAI Report.
⏰ 2026-12-04 14:28: MarketWatch (Google News): Nvidia, Oracle and other AI stocks fall as new questions emerge about OpenAI's finances.
⏰ 2026-12-04 14:15: The New York Times (via Facebook): Trump said Fed Chair Kevin Warsh called him to laud the strength of the economy ahead of next week's policy meeting, at which officials are expected to raise interest rates.
⏰ 2026-12-04 13:52: CNBC: Bitcoin sell-off tests Trump Media's new $200 million loan.
⏰ 2026-12-04 13:23: The Guardian (Google News): World's economy faces threat of AI-driven market crash and fallout from Middle East war, OECD warns.
⏰ 2026-12-04 12:45: Reuters (Google News): A final rate reckoning.
⏰ 2026-12-04 12:43: Reuters (Google News): Indian stocks rise, bonds fall as RBI intensifies inflation fight with jumbo hike.
⏰ 2026-12-04 12:02: WSJ (Google News): Global Bond Yields Fall on Crypto Concerns Ahead of U.S. Jobs Report.
⏰ 2026-12-04 11:51: CNBC (Google News): 10-year Treasury yield slides after unexpected November decline in jobs.
⏰ 2026-12-04 11:50: Yahoo Finance (Google News): Gold Falls 1.8% as Federal Reserve Rate Expectations Weigh on Prices Despite Weekly Gains.
