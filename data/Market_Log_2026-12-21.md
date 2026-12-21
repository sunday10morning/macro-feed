---
id: "2026-12-21-LOG"
date: "2026-12-21"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.56
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 106.2870
us10y_yield: 4.979 # бар 2026-12-18 (⏸)
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 17.74
move_index: 87.04 # бар 2026-12-18 (⏸)
sp500_futures: 7397.25
nasdaq_futures: 28283.50
dow_futures: N/A
eu50_index: 6158.07
gold_spot: 3661.60
wti_crude: 80.46
btc_price: 45361.64
net_liquidity: N/A
total_assets: 43
directional_count: 0
supporting_count: 16
conflicted_count: 27
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-17]]"
raw: "[[2026-12-21-RAW]]"
week: "[[Macro Week 2026-W52]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-21 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-21 11:07:55 (Kiev), это понедельник ≈04:07 по Нью-Йорку. Котировки 21.12 внутридневные на момент выгрузки, не закрытия. `^N225` — 21.12, Volume 0 (индекс без объёма).
> - ⏸ Последний бар не за 2026-12-21, в дампе стоит **18.12 (пятница)**: `USDCAD=X`, `^MOVE`, `^IRX`, `^FVX`, `^TNX` (US10Y), `^TYX` (US30Y), `SPREAD_10Y_3M`, секторные ETF `XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV`. Причина в дампе не указана. Заголовок CNBC 10:41 «Treasury yields hold steady as holiday-shortened week begins» может быть связан с праздничным графиком, но в RAW это не подтверждено. В матрице у USD/CAD, US10Y, US30Y и MOVE стоит ⏸ в поле Price.
> - Отсутствуют в дампе: `YM=F`, `FRA40`, `HSI`, `ASX 200` (`AXJO`), `US02Y`, Bund, Gilt, JGB, `USD/SEK`, `USD/NOK`, `USD/ZAR`, `USD/MXN`, OAT/Bund, Net Liquidity (FRED не входит в дамп), календарь экономических релизов.
> - **Календарь релизов в дампе не входит.** Wait Event ⏸️ не присваивается. Заголовок CNBC 05:06 упоминает «key U.S. inflation data» без даты.
> - **Deribit:** ближайшая экспирация BTC и ETH — **2026-12-22** (завтра, не сегодня). Стены и Max Pain использованы в Execution Plan.
> - **COT** от 2026-12-16 (5 дней до даты лога). **TGA** на 2026-12-17, предыдущего значения в RAW нет, динамика N/A.
> - **Shock State ☣️** присвоен `WTI` и `Brent` по заголовкам о Hormuz-атаках (CNBC 07:04, Arab News 09:00). Это суждение по тексту новостей, цены шока не подтверждают, см. Section 1.
> - Статус дампа: assets_failed 0, assets_stale 13, cot_markets 2, bybit_symbols 2, deribit_currencies 2, новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Понедельник **21 декабря 2026 года**, срез 11:07 Kiev (≈04:07 ET). Режим дня: **risk-on в американских фьючерсах и Азии при слабой Европе, плоском долларе и падении нефти по Brent.** Фьючерсы США: `ES=F` +2.53% (7 397.25 при Prev 7 215.06), `NQ=F` +3.34% (28 283.50), `RTY=F` +2.29% (2 711.80). Лидер — Nasdaq. Заголовки связывают движение с техно-ралли на Wall Street: «Asian Stocks Advance After Wall Street Tech Rally» (Bloomberg, 10:37). Ралли продолжает пятничный импульс сектора `XLK` (+1.69% на 18.12). Причина в RAW напрямую не названа, но в заголовках повторяется тема AI-чипов: Сенат принял пакет экспортного контроля («US Senate passes export-control legislation amid Nvidia concerns», Reuters, 09:48), законопроект ушёл в Палату представителей («Senate approves AI chip export control bills... sends to House», CNBC, 20.12 22:06).

**Главное противоречие — ставки против акций.** Рост акций идёт при ожиданиях ужесточения ФРС: «UK Stock Market Today: FTSE 100 Futures Climb On Renewed US Rate Hike Bets» (Yahoo, 09:08), «How might the Federal Reserve’s latest rate hike affect you?» (Berkshire Edge, 07:05). Параллельно звучит политическое давление на снижение ставок: «Trump’s Latest Fed Rate Cut Push...» (Stocktwits, 04:00), а 19.12 Трамп заявил, что хочет уволить governor Lisa Cook («Trump says he would like to fire Federal Reserve governor Lisa Cook», WaPo, 09:06). Глава ФРС — Warsh («Trump is 'disappointed' in Fed Chairman Warsh 'so far'», Yahoo, 18.12 11:24). Вопрос независимости ФРС добавляет неопределённости к длинному концу кривой.

**Ставки — по бару пятницы 18.12 (⏸).** `^IRX` 3M 4.290% (+1.0 б.п.), `^FVX` 5Y 4.818% (+1.3 б.п.), `^TNX` 10Y 4.979% (+0.8 б.п., позиция 22%, у Low), `^TYX` 30Y 5.372% (+0.8 б.п., позиция 19%, у Low). Спред 10Y−3M **68.9 б.п.** (−0.2 б.п.). Расчёт: 30Y−10Y **39.3 б.п.**, 5Y−3M **52.8 б.п.**, 10Y−5Y **16.1 б.п.** Кривая стабильна, длинный конец без резких движений. По сегодняшним данным: «Treasury yields hold steady» (CNBC, 10:41), «Investors are betting on a bond bounce in 2027» (CNBC, 08:00). Европейский контур: ECB wage tracker на 2027 год 2.7% (ECB, 18.12), а энергетические издержки в Европе растут («As Europe’s energy costs soar...», Investing, 11:00). Bund, Gilt, JGB и OAT/Bund в дампе отсутствуют, сравнение спредов не проводится.

**Доллар и FX — плоский DXY, но внутри корзины разнонаправленно.** `DXY` 106.287 (−0.00%, H 106.426 / L 106.228, позиция 30%): индекс стоит на месте, хотя `EUR/USD` −0.38% (1.0689, позиция 80%, у High) и `GBP/USD` −0.18% (1.2769). Против USD сильнее всего `AUD/USD` +0.55% (0.6482, позиция 90%, у High), затем `NZD/USD` +0.18% и `USD/CHF` +0.19% (0.8684). `USD/JPY` +0.08% (161.629, H 161.934 / L 161.463, позиция 35%). `USD/CAD` ⏸ по бару 18.12: 1.4438 (−0.29%). Кроссы (расчёт): `EUR/GBP` ≈0.8371 (−0.21%): фунт сильнее евро. `AUD/NZD` ≈1.2100 (+0.37%): AUD сильнее NZD.

**Сырьё и металлы.** `Gold` 3 661.60 (−0.44%, H 3 708.00 / L 3 657.50, позиция 8%, у Low). `Silver` 42.800 (+0.13%, позиция 7%, у Low, после отскока к High 43.840). `Copper` 5.4925 (+2.03%, позиция 36%). Gold/Silver ≈85.6 (был ≈86.0). Золото отстаёт от меди, серебро отыграло дневной рост. **Нефть:** `WTI` 80.46 (−0.97%, позиция 15%), `Brent` 87.47 (−2.83%, позиция 13%, у Low). Спред Brent−WTI сузился с 8.77 до 7.01. Заголовки о поставках: «Rubio confirms U.S. is not close to resolving Iran war as attacks in Hormuz continue» (CNBC, 07:04), «Oil prices up as Middle East attacks stoke supply uncertainty» (Arab News, 09:00), «Oil stable as caution remains over Middle East backdrop» (Reuters, 10:18). Цены при этом снижаются. `NatGas` 3.502 (−1.93%, позиция 52%): газ не подтверждает нефтяной сюжет.
- **Shock State ☣️ присвоен `WTI` и `Brent`** по заголовкам о Hormuz-атаках и незавершённой войне. Это суждение по тексту новостей. Цены шока не подтверждают: нефть падает. По guide риск для обоих ограничен **Quarter (0.25x)** на 24 часа. `WTI` без торговли по сигналу 52%, `Brent` с риском 0.25x.

**Акции вне США.** `^N225` 61 438.76 (+1.58%, H 61 632.06 / L 60 858.94, позиция 75%, Volume 0). `^GDAXI` 25 700.62 (+0.93%, позиция 82%). `^STOXX50E` 6 158.07 (+0.61%, позиция 94%, у High). `^FTSE` 10 692.67 (+0.07%, позиция 85%). Европа отстаёт от США: `EU50` на 1.9 п.п. ниже `ES`. `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе отсутствуют.

**Сектора (⏸ бар 18.12).** `XLE` 60.05 (+2.32%), `XLK` 168.27 (+1.69%), `XLI` 165.98 (+1.43%), `XLF` 54.91 (+1.22%), `XLU` 42.97 (+0.59%), `XLV` 178.04 (+0.13%). В пятницу лидировала энергетика, технологии шли вторыми. Секторных цен 21.12 в дампе нет.

**Волатильность.** `VIX` 17.74 (+2.01%, H 17.82 / L 17.70). VIX растёт при росте американских фьючерсов: расхождение, см. Divergence #3. `MOVE` 87.04 (−0.91%, ⏸ бар 18.12, позиция 0%, у Low): волатильность облигаций на минимуме бара.

**Крипта и опционы.** `BTC-USD` 45 361.64 (−2.25%, H 46 405.54 / L 45 255.89, позиция 9%, у Low). `ETH-USD` 1 495.90 (−2.87%, H 1 540.70 / L 1 488.93, позиция 13%, у Low). **ETH/BTC ≈0.03298 (−0.63%):** ETH слабее BTC. `Crypto Fear & Greed` = **14 (Extreme Fear)**, вчера 13. **Bybit:** BTC OI −0.66% при падении цены — закрытие лонгов, L/S 2.25 (≈69% лонгов, расчёт), funding −0.0032%. ETH OI −7.25% при падении — также закрытие лонгов, L/S 2.62 (≈72%), funding −0.0067%. **Deribit (экспирация 22.12):** BTC Max Pain **46 000** (+0.7% от underlying 45 663), call wall 47 000 (+2.9%), put wall 40 000 (−12.4%), P/C 0.79. ETH Max Pain **1 480** (−1.1%), put wall 1 400 (−6.4%), call wall 1 800 (+20.3%), P/C 0.55.

**Ликвидность.** TGA 902 930 млн $ на 2026-12-17. Предыдущего значения в RAW нет, динамика N/A. Net Liquidity N/A.

**Позиционирование COT (16.12).** `XAU` нетто-лонг **168 557** (+844 за неделю). `EUR` нетто-шорт **−80 294** (−4 539): шорты растут.

**Геополитика и политика.** Атаки в Hormuz продолжаются (CNBC, 07:04). Сенат принял пакет экспортного контроля AI-чипов (Reuters, 09:48; Investing, 10:58), Сингапур проводит новую проверку Megaspeed в деле Nvidia (NBC, 06:10). Для технологического сектора это главный риск-фактор в RAW.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** DXY 106.29 (−0.00%, позиция 30%, нейтрально) ──► **Слабейшая против USD:** EUR/USD (−0.38%), затем GBP/USD (−0.18%) | **Сильнейшая против USD:** AUD/USD (+0.55%), затем USD/CHF (+0.19%), NZD/USD (+0.18%) и USD/JPY (+0.08%) | **Кроссы:** EUR/GBP ≈−0.21% (фунт сильнее евро), AUD/NZD ≈+0.37% (AUD сильнее NZD).
- **Equities Transmission:** `ES=F` +2.53%, `NQ=F` +3.34%, `RTY=F` +2.29% ──► `N225` +1.58% ──► `^GDAXI` +0.93%, `^STOXX50E` +0.61%, `^FTSE` +0.07%. Передача США → Азия → Европа работает в одном направлении, но затухает: Европа на 1.9 п.п. слабее США. Ралли опирается на технологии (`XLK` +1.69% на 18.12 при общем росте всех секторов).
- **Divergence Alerts (активные):**
  1. **DXY против корзины:** `DXY` −0.00% при `EUR/USD` −0.38% (вес евро в DXY около 58%). Корзина должна была бы показать падение индекса, поэтому расхождение вероятно из-за времени снимка. Проверить перед входом.
  2. **Крипта против акций:** `NQ=F` +3.34%, `BTC-USD` −2.25%, `ETH-USD` −2.87%. Рискованные активы разошлись.
  3. **VIX против акций:** `VIX` +2.01% при `ES=F` +2.53%.
  4. **Нефть против новостей:** заголовки о Hormuz-атаках, но `Brent` −2.83%, `WTI` −0.97%. Спред Brent−WTI сузился с 8.77 до 7.01: Brent слабее.
  5. **Медь против золота:** `Copper` +2.03% при `Gold` −0.44%. Gold/Silver упало с ≈86.0 до ≈85.6.
  6. **Ставки против NQ:** `US10Y` +0.8 б.п. (18.12) при `NQ=F` +3.34%. Правило §9.2 (US10Y ↑ + NQ ↑) касается шорта NQ, у нас NQ в лонге, объём не снижается.

---

### 🚥 Daily Signal Matrix (43 Assets)

> Обозначения: ⏸ в Price — последний бар за 18.12 (USD/CAD, US10Y, US30Y, MOVE). Для доходностей Bullish = рост доходности; для VIX и MOVE Bullish = рост волатильности, Bearish = её снижение. Wait Event (⏸️) не присвоен: календарь релизов в RAW отсутствует. ☣️ Shock State присвоен WTI и Brent по Hormuz-заголовкам; см. Section 1.
> Шкала: Bull % = 50% + ΣT1–T4 / 10 (T3 N/A считается как 0); Conf = max(Bull, Bear); Signal = сторона большего перевеса; при Conf ≤54% сигнал Neutral.
> **Итог:** 🟢 Directional — 0; 🟡 Supporting — 16; 🔴 Conflicted — 27 (12 без котировки в дампе, 3 расчётных отношения без T-скоринга: EUR/GBP, AUD/NZD, ETH/BTC; 1 без T-скоринга: Crypto Fear & Greed; 11 с сигналом ≤54%).

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bullish | 0.60 | 🟡 Supporting | Half (0.5x) | Long Momentum | N/A | 7397.25 | +2.53% (H 7402.50 / L 7354.50), позиция 89%, у High. NQ +3.34%, RTY +2.29%, N225 +1.58%, DAX +0.93% подтверждают импульс. Против: ставочные ожидания ужесточения (Yahoo 09:08), 10Y 4.979% (⏸ 18.12). T1 −0.2, T2 +1.0, T4 +0.2. |
| **NQ=F** | Bullish | 0.62 | 🟡 Supporting | Half (0.5x) | Long on Pullback | N/A | 28283.50 | +3.34% (H 28326.25 / L 27988.75), позиция 87%. Лидер ралли, опережает ES на 0.8 п.п. Против: экспортный пакет по AI-чипам ушёл в Палату (CNBC 20.12, Reuters 09:48), Megaspeed в Сингапуре (NBC 06:10). T1 −0.2, T2 +1.2, T4 +0.2. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. ES и NQ подтверждают американский импульс, но Dow без данных не оценивается. |
| **RTY=F** | Bullish | 0.56 | 🟡 Supporting | Half (0.5x) | Long (отстаёт) | N/A | 2711.80 | +2.29% (H 2713.70 / L 2702.80), позиция 83%. Отстаёт от NQ на 1.0 п.п. Ставочный фон (5Y +1.3 б.п., 10Y +0.8 б.п. на 18.12, hike bets) давит на small caps. T1 −0.4, T2 +0.8, T4 +0.2. |
| **EU50** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 6158.07 | +0.61% (H 6160.35 / L 6125.06), позиция 94%, у High. Европа отстаёт от США на 1.9 п.п. Энергоиздержки («As Europe’s energy costs soar», 11:00) против падения Brent −2.83%, которое помогает импортёрам. T1 −0.3, T2 +0.3, T4 +0.1. |
| **DAX** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 25700.62 | +0.93% (H 25718.88 / L 25619.57), позиция 82%. Сильнее EU50 и FTSE; слабый EUR (−0.38%) помогает экспортёрам. Bund N/A, спред US–DE не считается. Ставочный фон ограничивает. T1 −0.3, T2 +0.4, T4 +0.1. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. OAT/Bund N/A. |
| **UK100** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10692.67 | +0.07% (H 10698.10 / L 10661.37), позиция 85%. Футуры FTSE растут на hike bets (Yahoo 09:08). EUR/GBP ≈−0.21%: фунт сильнее евро, поддерживает относительно EU50. Gilt N/A. T1 −0.2, T2 +0.2, T4 +0.2. |
| **NK225** | Bullish | 0.62 | 🟡 Supporting | Half (0.5x) | Long Momentum | N/A | 61438.76 | +1.58% (H 61632.06 / L 60858.94), позиция 75%. Азия повторяет Wall Street tech rally (Bloomberg 10:37). USD/JPY +0.08% (161.63): слабая иена поддерживает экспорт. Volume 0. T1 +0.2, T2 +0.8, T4 +0.2. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. Правило §9.4 не проверяется. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` (ASX 200) в дампе. Косвенно AUD/USD +0.55% и медь +2.03%, но индекс без цены не оценивается. |
| **DXY** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 106.2870 | −0.00% (H 106.4260 / L 106.2280), позиция 30%. Плоский день при EUR −0.38% и GBP −0.18%: корзина не отражает движения пар (Divergence #1). Hike bets поддерживают USD, но политическое давление на ставки его ограничивает. T2 −0.2, T4 −0.1. |
| **EUR/USD** | Bearish | 0.55 | 🟡 Supporting | Half (0.5x) | Short on Rally | Short (−80 294, −4 539 w/w, 16.12) | 1.0689 | −0.38% (H 1.0694 / L 1.0669), позиция 80%. Упала от 1.0731 до 1.0669 и восстановилась к High. EUR/GBP ≈−0.21% (евро слабее фунта). Шорты COT растут (T3 −0.3). T2 −0.4, T3 −0.3, T4 +0.2. |
| **GBP/USD** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.2769 | −0.18% (H 1.2794 / L 1.2759), позиция 29%. Фунт сильнее евро (EUR/GBP −0.21%), слабее USD. Ставочный фон (FTSE hike bets) чуть поддерживает. Gilt и BoE-данных в RAW нет. T1 +0.1, T2 +0.2, T4 −0.2. |
| **USD/JPY** | Bullish | 0.57 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 161.6290 | +0.08% (H 161.9340 / L 161.4630), позиция 35%. Иена слабеет при росте N225 (+1.58%): carry держится. Ставки США (⏸ 18.12) и hike-ожидания поддерживают USD. JGB и BoJ-данных N/A. T1 +0.3, T2 +0.4, T4 0.0. |
| **USD/CHF** | Bullish | 0.56 | 🟡 Supporting | Half (0.5x) | Long Momentum | N/A | 0.8684 | +0.19% (H 0.8694 / L 0.8666), позиция 64%. Франк слабеет при risk-on (ES +2.53%, NQ +3.34%). Ставки США поддерживают USD. T1 +0.2, T2 +0.3, T4 +0.1. |
| **AUD/USD** | Bullish | 0.60 | 🟡 Supporting | Half (0.5x) | Long Momentum | N/A | 0.6482 | +0.55% (H 0.6485 / L 0.6454), позиция 90%, у High. Медь +2.03% и risk-on подтверждают AUD. AUD/NZD ≈+0.37% даёт относительную силу. Самый сильный против USD сегодня. T2 +0.8, T4 +0.2. |
| **NZD/USD** | Bearish | 0.57 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 0.5357 | +0.18% (H 0.5369 / L 0.5349), позиция 40%. Растёт против USD, но заметно отстаёт от AUD (AUD/NZD ≈+0.37%). Данные RBNZ и Fonterra в RAW отсутствуют. T1 −0.2, T2 −0.5, T4 0.0. |
| **USD/CAD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.4438 ⏸ (18.12) | −0.29% (бар 18.12; H 1.4449 / L 1.4408), позиция 73%. WTI −0.97% и Brent −2.83% по каналу §8 дают USD/CAD ↑, но бар старый. T1 +0.1, T2 +0.2, T4 −0.1. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈0.8371 (расчёт, −0.21%) | Расчёт EUR/USD ÷ GBP/USD. Котировки в дампе нет. Валидатор: фунт сильнее евро. |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈1.2100 (расчёт, +0.37%) | Расчёт AUD/USD ÷ NZD/USD. Котировки в дампе нет. Валидатор: AUD сильнее NZD. |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. Падение Brent −2.83% по каналу §8 даёт USD/NOK ↑, но цены нет, сигнал не считается. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе. Для контекста: `^IRX` (3M) 4.290% и `^FVX` (5Y) 4.818% (⏸ 18.12). 2Y не получена. |
| **US10Y** | Bullish (yields ↑) | 0.55 | 🟡 Supporting | Half (0.5x) | Yields Up (Range Low) | N/A | 4.979% ⏸ (18.12) | +0.8 б.п. (бар 18.12; H 4.993 / L 4.975), позиция 22%, у Low. Спред 10Y−3M 68.9 б.п. (−0.2, ⏸). Hike bets (Yahoo 09:08) против «Treasury yields hold steady» (CNBC 10:41). Прямого бара 21.12 нет. T1 +0.4, T2 +0.2, T4 −0.1. |
| **US30Y** | Neutral (yields ↑) | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 5.372% ⏸ (18.12) | +0.8 б.п. (бар 18.12; H 5.385 / L 5.369), позиция 19%, у Low. 30Y−10Y 39.3 б.п. (расчёт). Вопрос независимости ФРС (Lisa Cook) добавляет премии за срок. Сигнал 54%, ниже порога. T1 +0.4, T2 +0.1, T4 −0.1. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bearish | 0.57 | 🟡 Supporting | Half (0.5x) | Short on Rally | Long (168 557, +844, 16.12) | 3661.60 | −0.44% (H 3708.00 / L 3657.50), позиция 8%, у Low. Золото — единственный металл в минусе при росте меди (+2.03%) и серебра (+0.13%). DXY плоский, правило §9.1 не срабатывает. COT-лонг растёт медленно (T3 +0.2). T1 −0.3, T2 −0.2, T3 +0.2, T4 −0.4. |
| **Silver** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 42.800 | +0.13% (H 43.840 / L 42.720), позиция 7%, у Low. Отскок к High 43.84 полностью отыгран. Gold/Silver ≈85.6 (был ≈86.0). Медь поддерживает промышленную часть. T2 +0.3, T4 −0.5. Сигнал 52%. |
| **Copper** | Bullish | 0.60 | 🟡 Supporting | Half (0.5x) | Long on Pullback | N/A | 5.4925 | +2.03% (H 5.5460 / L 5.4620), позиция 36%. Рост сопровождает risk-on, AUD/USD +0.55% подтверждает (связка AUD ↔ медь согласована). Gold −0.44% не подтверждает. T1 +0.2, T2 +0.8, T4 0.0. |
| **WTI** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) ☣️ | Range | N/A | 80.46 | −0.97% (H 81.47 / L 80.28), позиция 15%. ☣️ Shock по Hormuz-заголовкам (CNBC 07:04, Arab News 09:00), но цена шок не отыгрывает. Спред Brent−WTI сузился 8.77 → 7.01: WTI относительно сильнее Brent. T1 +0.3, T2 +0.3, T4 −0.4. Сигнал 52%: торговли нет. |
| **Brent** | Bearish | 0.60 | 🟡 Supporting | Quarter (0.25x) ☣️ Shock | Short on Rally (шок) | N/A | 87.47 | −2.83% (H 88.50 / L 87.32), позиция 13%, у Low. Сильнейшее падение среди энергоносителей, Brent слабее WTI. ☣️ Shock отмечен, но риск не выше 0.25x. T1 +0.2, T2 −0.8, T4 −0.4. |
| **NatGas** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.5020 | −1.93% (H 3.5600 / L 3.4380), позиция 52%. Газ падает вместе с нефтью, шока по газу в RAW не подтверждено. Европейские цены энергии в дампе не котируются (TTF N/A). T1 −0.2, T2 −0.2. Сигнал 54%. |
| **VIX** | Neutral (vol ↔) | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 17.74 | +2.01% (H 17.82 / L 17.70), позиция 33%. Рост VIX при росте ES (+2.53%) и NQ (+3.34%) — расхождение, спрос на защиту при росте рынка. Внутридневной диапазон узкий. T2 +0.2, T4 −0.1. |
| **MOVE Index** | Bearish (vol ↓) | 0.56 | 🟡 Supporting | Half (0.5x) | Vol Down | N/A | 87.04 ⏸ (18.12) | −0.91% (бар 18.12; H 88.62 / L 87.04), позиция 0%, у Low. Волатильность облигаций на минимуме бара, это поддерживает риск (но бар старый). T1 −0.2, T2 −0.2, T4 −0.2. |
| **Crypto Fear & Greed** | Neutral (contrarian) | — | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 14 (Extreme Fear) | Вчера 13, сегодня 14: страх слегка вырос. BTC −2.25% и ETH −2.87% при Extreme Fear: контрарный сигнал пока не срабатывает. Без T-скоринга. |
| **BTC-USD** | Bearish | 0.63 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 45361.64 | −2.25% (H 46405.54 / L 45255.89), позиция 9%, у Low. Декаплинг от NQ (+3.34%). Bybit: OI −0.66% при падении (закрытие лонгов), L/S 2.25 (≈69% лонгов), funding −0.0032%. Deribit Max Pain 46 000 выше спота. T1 −0.2, T2 −0.6, T4 −0.5. |
| **ETH** | Bearish | 0.65 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 1495.90 | −2.87% (H 1540.70 / L 1488.93), позиция 13%, у Low. Слабее BTC (ETH/BTC −0.63%). Bybit: OI −7.25% при падении (закрытие), L/S 2.62 (≈72% лонгов), funding −0.0067%. Deribit Max Pain 1 480 (−1.1%). T1 −0.2, T2 −0.8, T4 −0.5. |
| **ETH/BTC** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈0.03298 (расчёт, −0.63%) | Расчёт ETH-USD ÷ BTC-USD. ETH слабее BTC. Без собственного сигнала, как валидатор крипты. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

> 🟢 Directional сетапов сегодня нет: `directional_count` = 0. Разбор — по четырём сильнейшим 🟡: `ETH-USD` (0.65), `BTC-USD` (0.63), `NQ=F` (0.62), `NK225` (0.62). Все сетапы — Half Risk (0.5x). Уровни — из High/Low/Last дня, стен Deribit и расчётных расширений диапазона R = High − Low, не круглые числа. `WTI` и `Brent` (☣️ Shock, Quarter/No Trade) и активы с ⏸-барами не разбираются.

#### 🟡 ETH-USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] -0.2 / [T2] -0.8 / [T3] N/A / [T4] -0.5 -> 35% (65% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` +0.8 б.п. (бар 18.12), ожидания hike ФРС (Yahoo 09:08). Ставки не падают, поэтому фон для крипты не улучшается. Акции при этом растут вопреки ставкам, а крипта — нет. T1 −0.2: монетарный фон умеренно негативен.
- **2. Cross & Intermarket:** `ETH-USD` −2.87% против `BTC-USD` −2.25% и `NQ=F` +3.34%. `ETH/BTC` ≈0.03298 (−0.63%), ETH — самое слабое звено крипто-блока. Расхождение с рискованными активами прямо отрицательное. T2 −0.8.
- **3. Commodities & Net Liquidity:** Net Liquidity N/A. TGA 902 930 млн $ (17.12), без предыдущего значения. `Gold` −0.44% и `Copper` +2.03%: реинфляционного импульса для крипты нет. T3 не применяется (COT по ETH нет).
- **4. COT & Sentiment:** Bybit ETH: OI −7.25% при падении цены, L/S 2.62 (≈72% лонгов), funding −0.0067%. Лонги закрываются на слабости, перегруз в лонгах подтверждает риск каскадного снижения. `Crypto Fear & Greed` = 14 (Extreme Fear). T4 −0.5: позиция 13%, цена у Low дня.
- **5. Execution Plan (Half Risk 0.5x):**
  - Шорт на отскоке к середине дня **1 514.82** (зона **1 514.8–1 519.0**, середина + 0.08R, R = 51.77).
  - Стоп: закрытие выше High дня **1 540.70** (≈+3.0% от Last 1 495.90, в пределах 1 ATR14 = 84.91).
  - Цели: Low дня **1 488.93**, затем Deribit Max Pain **1 480** (−1.1% от underlying 1 496), далее put wall **1 400** (−6.4%).
  - Инвалидация: `ETH/BTC` выше **0.03319** (вчерашнее расчётное значение: 1 540.16 / 46 406.33). ETH возвращает относительную силу.
  - Риск: Deribit экспирация 22.12 (завтра) с Max Pain ниже спота тянет вниз, но BTC Max Pain выше спота. Направление экспирации неоднозначное, размер ограничен.

#### 🟡 BTC-USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] -0.2 / [T2] -0.6 / [T3] N/A / [T4] -0.5 -> 37% (63% Bearish)`
- **1. Rates & Monetary Driver:** Рост ожиданий ужесточения ФРС (Yahoo 09:08) и доходностей (⏸ 18.12: 10Y +0.8 б.п.) сдерживает крипту через ликвидность. Эффект умеренный, поскольку акции растут вопреки ставкам. T1 −0.2.
- **2. Cross & Intermarket:** `BTC-USD` −2.25% при `NQ=F` +3.34%: разрыв 5.6 п.п., крипта не следует за техно-ралли. `ETH/BTC` −0.63% подтверждает слабость альтов. T2 −0.6: крипта не получает поддержки от риск-аппетита.
- **3. Commodities & Net Liquidity:** `Gold` −0.44%, `Silver` +0.13%: металлы не выступают защитой для BTC. Net Liquidity N/A. T3 не применяется.
- **4. COT & Sentiment:** Bybit BTC: OI −0.66% при падении, L/S 2.25 (≈69% лонгов), funding −0.0032% (≈−3.5% годовых, расчёт). Лонги закрываются, а шорты платят, поэтому контрарного давления немного. `Crypto Fear & Greed` = 14 (Extreme Fear). T4 −0.5: позиция 9%, у Low дня (45 255.89).
- **5. Execution Plan (Half Risk 0.5x):**
  - Шорт на отскоке в зону **45 830.7–45 945.7** (середина дня 45 830.72 и середина + 0.1R, R = 1 149.65).
  - Стоп: закрытие выше High дня **46 405.54**.
  - Цели: Low дня **45 255.89**, затем Low − 0.5R = **44 681.1** (расчёт).
  - Инвалидация: закрытие выше Deribit Max Pain **46 000** или `ETH/BTC` выше **0.03319**.
  - Риск: Deribit BTC экспирация 22.12 (завтра), Max Pain 46 000 выше спота тянет вверх. Underlying Deribit 45 663 на 0.7% выше Yahoo 45 361.64: проверить синхронизацию перед входом. Call wall 47 000 (+2.9%), put wall 40 000 (−12.4%).

#### 🟡 NQ=F — Supporting (Long on Pullback, Half Risk)
- **Bull Bear Score:** `[T1] -0.2 / [T2] +1.2 / [T3] N/A / [T4] +0.2 -> 62% (62% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` +0.8 б.п. (бар 18.12), hike bets (Yahoo 09:08) — негатив для growth-акций, но рост рынка их игнорирует. `VIX` +2.01% (17.74) ограничивает аппетит. T1 −0.2.
- **2. Cross & Intermarket:** `ES=F` +2.53%, `RTY=F` +2.29%, `N225` +1.58%, `DAX` +0.93%: широта импульса подтверждена по всем регионам, кроме Европы (`EU50` +0.61%, `FTSE` +0.07%). `NQ` опережает `ES` на 0.8 п.п. и `RTY` на 1.0 п.п. T2 +1.2.
- **3. Commodities & Net Liquidity:** `WTI` −0.97% и `Brent` −2.83% снижают инфляционное давление на growth. `Copper` +2.03% подтверждает цикл. Net Liquidity N/A. T3 не применяется.
- **4. COT & Sentiment:** COT по NQ в дампе нет. Позитив: рост широкий, не только Nvidia. Негатив: Сенат одобрил экспортный пакет по AI-чипам, он ушёл в Палату (CNBC 20.12), Megaspeed в Сингапуре (NBC 06:10), Nvidia может зарабатывать на аренде чипов (SCMP 07:47). T4 +0.2: позиция 87%, цена близка к High после +3.34%, перегретость учтена в уровнях.
- **5. Execution Plan (Half Risk 0.5x):**
  - Лонг на откате к середине дня **28 157.5** (зона **28 157.5–28 191.2**, середина + 0.1R, R = 337.50). Не догонять у High 28 326.25.
  - Стоп: закрытие ниже Low дня **27 988.75**.
  - Цели: High дня **28 326.25**, затем High + 0.5R = **28 495.0** (расчёт).
  - Инвалидация: `RTY=F` закрывается ниже Low дня **2 702.80**, широта рынка ломается.
  - Риск: голосование Палаты по экспортному пакету и новости о Nvidia. Hike bets могут вернуть давление на growth.

#### 🟡 NK225 — Supporting (Long on Pullback, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] +0.8 / [T3] N/A / [T4] +0.2 -> 62% (62% Bullish)`
- **1. Rates & Monetary Driver:** Слабая иена (`USD/JPY` 161.63, +0.08%) поддерживает экспортёров. BoJ-данных в RAW нет. Рост ставок в США (⏸ 18.12: 5Y +1.3 б.п.) подпитывает USD/JPY. T1 +0.2 за счёт экспортного канала.
- **2. Cross & Intermarket:** `N225` +1.58% следует за `ES` +2.53% и `NQ` +3.34%: Wall Street tech rally передаётся в Азию (Bloomberg 10:37). `AUD/USD` +0.55%, `Copper` +2.03%: азиатский риск-аппетит подтверждён. Иена не укрепляется, carry держится. T2 +0.8.
- **3. Commodities & Net Liquidity:** `WTI` −0.97% и `Brent` −2.83% снижают импортный счёт Японии, что частично сдерживает иену. Net Liquidity N/A. T3 не применяется.
- **4. COT & Sentiment:** COT по Nikkei в дампе нет. Volume 0 у индекса: подтверждение объёмом невозможно. Позиция 75%, у середины верхней части диапазона. T4 +0.2.
- **5. Execution Plan (Half Risk 0.5x):**
  - Лонг на откате к середине дня **61 245.5** (зона **61 245.5–61 322.8**, середина + 0.1R, R = 773.12). Не покупать у High 61 632.06.
  - Стоп: закрытие ниже Low дня **60 858.94**.
  - Цели: High дня **61 632.06**, затем High + 0.5R = **62 018.6** (расчёт).
  - Инвалидация: `USD/JPY` закрывается ниже Low дня **161.4630**: иена укрепляется, экспортный канал ломается.
  - Риск: отсутствие объёма и возможный откат к Low после ралли. Слабость европейских индексов тормозит общий импульс.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-21 11:07:55 Kiev ≈04:07 ET. ⏸ бары за 18.12: `USDCAD=X`, `^MOVE`, `^IRX`, `^FVX`, `^TNX`, `^TYX`, спред 10Y−3M, секторные ETF. Ошибок активов: 0. Устаревших: 13. Новостей: 60. COT: 2 рынка. Bybit: 2 символа. Deribit: 2 валюты.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low | Позиция |
| :--- | ---: | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`, ⏸ 18.12) | 4.290 | +1.0 | 4.290 | 4.282 | 100% |
| US05Y (`^FVX`, ⏸ 18.12) | 4.818 | +1.3 | 4.833 | 4.806 | 44% |
| **US10Y** (`^TNX`, ⏸ 18.12) | **4.979** | **+0.8** | 4.993 | 4.975 | 22% |
| **US30Y** (`^TYX`, ⏸ 18.12) | **5.372** | **+0.8** | 5.385 | 5.369 | 19% |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M (`SPREAD_10Y_3M`, ⏸ 18.12):** 0.6890 = **68.9 б.п.** (−0.2 б.п.; предыдущее 69.1 б.п.). **30Y−10Y** (расчёт): 39.3 б.п. **5Y−3M** (расчёт): 52.8 б.п. **10Y−5Y** (расчёт): 16.1 б.п. **OAT/Bund:** N/A.
- **TGA (Treasury DTS, closing):** 902 930 млн $ на 2026-12-17. Предыдущего значения в RAW нет, динамика N/A. **Net Liquidity:** N/A.

**FX Majors, Comdolls & EM (21.12, если не указано иное):**

| Пара | Last | Change % | High | Low | Позиция |
| :--- | ---: | ---: | ---: | ---: | ---: |
| **DXY** (`DX-Y.NYB`) | **106.2870** | −0.00% | 106.4260 | 106.2280 | 30% |
| **EUR/USD** | **1.0689** | −0.38% | 1.0694 | 1.0669 | 80% |
| **GBP/USD** | **1.2769** | −0.18% | 1.2794 | 1.2759 | 29% |
| **USD/JPY** | **161.6290** | +0.08% | 161.9340 | 161.4630 | 35% |
| **USD/CHF** | **0.8684** | +0.19% | 0.8694 | 0.8666 | 64% |
| **AUD/USD** | **0.6482** | +0.55% | 0.6485 | 0.6454 | 90% |
| **NZD/USD** | **0.5357** | +0.18% | 0.5369 | 0.5349 | 40% |
| **USD/CAD** ⏸ (18.12) | **1.4438** | −0.29% | 1.4449 | 1.4408 | 73% |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8371 | ≈−0.21% | N/A | N/A | — |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2100 | ≈+0.37% | N/A | N/A | — |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A | N/A |

- **Корзина USD (DXY):** −0.00%, позиция 30%. Расхождение с парами внутри корзины описано в Section 1 (Divergence #1).

**CFTC COT (non-commercial net, отчёт от 2026-12-16, 5 дней до даты лога):**
- **XAU:** нетто-лонг **168 557** (+844 за неделю).
- **EUR:** нетто-шорт **−80 294** (−4 539 за неделю): шорты растут.
- Остальные рынки в дамп не входят (N/A).

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low | Позиция |
| :--- | ---: | ---: | ---: | ---: | ---: |
| **ES=F** | **7397.25** | +2.53% | 7402.50 | 7354.50 | 89% |
| **NQ=F** | **28283.50** | +3.34% | 28326.25 | 27988.75 | 87% |
| **RTY=F** | **2711.80** | +2.29% | 2713.70 | 2702.80 | 83% |
| YM=F | N/A | N/A | N/A | N/A | N/A |
| DAX (`^GDAXI`) | 25700.62 | +0.93% | 25718.88 | 25619.57 | 82% |
| EU50 (`^STOXX50E`) | 6158.07 | +0.61% | 6160.35 | 6125.06 | 94% |
| UK100 (`^FTSE`) | 10692.67 | +0.07% | 10698.10 | 10661.37 | 85% |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A | N/A |
| **Nikkei 225** (`^N225`) | **61438.76** | +1.58% | 61632.06 | 60858.94 | 75% (Volume 0) |

| Сектор (⏸ бар 18.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLE (Energy) | 60.05 | +2.32% | 60.18 | 58.98 |
| XLK (Tech) | 168.27 | +1.69% | 168.39 | 164.30 |
| XLI (Industrials) | 165.98 | +1.43% | 166.99 | 163.71 |
| XLF (Financials) | 54.91 | +1.22% | 55.27 | 54.38 |
| XLU (Utilities) | 42.97 | +0.59% | 43.14 | 42.62 |
| XLV (Health Care) | 178.04 | +0.13% | 179.33 | 175.96 |

- **Ротация (18.12):** лидер `XLE` (+2.32%), затем `XLK` (+1.69%), `XLI` (+1.43%) и `XLF` (+1.22%). Аутсайдер `XLV` (+0.13%). Секторных цен 21.12 в дампе нет.

**Volatility, Metals & Energy:**
- **VIX (`^VIX`, 21.12):** 17.74 (+2.01%; prev 17.39; H 17.82 / L 17.70). **MOVE (`^MOVE`, ⏸ 18.12):** 87.04 (−0.91%; prev 87.84; H 88.62 / L 87.04).
- **Gold (GC=F):** 3661.60 (−0.44%; H 3708.00 / L 3657.50; prev 3677.90; объём 27 581). **Silver (SI=F):** 42.8000 (+0.13%; H 43.84 / L 42.72; prev 42.746; объём 11 595). **Gold/Silver:** ≈85.6 (prev ≈86.0). **Copper (HG=F):** 5.4925 (+2.03%; H 5.5460 / L 5.4620; prev 5.3830; объём 10 841).
- **WTI (CL=F):** 80.46 (−0.97%; H 81.47 / L 80.28; prev 81.25; объём 22 761). **Brent (BZ=F):** 87.47 (−2.83%; H 88.50 / L 87.32; prev 90.02; объём 4 487). **Brent−WTI:** ≈7.01 (prev ≈8.77). **NatGas (NG=F):** 3.5020 (−1.93%; H 3.5600 / L 3.4380; prev 3.5710; объём 12 745).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 45 361.64 (−2.25%; H 46 405.54 / L 45 255.89; prev 46 406.33; объём 18 707 326 976 $). **ETH-USD:** 1 495.90 (−2.87%; H 1 540.70 / L 1 488.93; prev 1 540.16; объём 8 129 986 048 $). **ETH/BTC:** ≈0.03298 (расчёт, −0.63%).
- **Crypto Fear & Greed:** **14, Extreme Fear** (вчера 13).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 45 375.50 | −0.0032% (≈−3.5% годовых, расчёт) | 66 898 | 3 036 | −0.66% | 2.25 (≈69% лонгов, расчёт) | 2 341.05 (≈5.2% цены, расчёт) |
| ETHUSDT | 1 496.41 | −0.0067% (≈−7.3% годовых, расчёт) | 779 648 | 1 167 | −7.25% | 2.62 (≈72% лонгов, расчёт) | 84.91 (≈5.7% цены, расчёт) |

| Deribit (экспирация 2026-12-22) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 45 663 | 47 000 (+2.9%) | 40 000 (−12.4%) | 46 000 (+0.7%) | 0.79 | 479 363 |
| ETH | 1 496 | 1 800 (+20.3%) | 1 400 (−6.4%) | 1 480 (−1.1%) | 0.55 | 1 851 546 |

- **Интерпретация:** BTC падает при сокращении OI на Bybit: закрываются лонги, новых шортов нет. ETH падает при сокращении OI на −7.25%: та же картина, но сильнее. L/S на обоих символах выше 2 (перекос в лонги), значит, подтверждённый перекос лонгов разворачивается в сторону продаж. Max Pain обеих валют выше/около спота (BTC) или ниже (ETH) создаёт притяжение к экспирации 22.12. P/C ниже 1 на обеих валютах.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1 (DXY против корзины):** `DXY` −0.00% при `EUR/USD` −0.38% и `GBP/USD` −0.18%, `AUD/USD` +0.55%. Вероятно, рассинхрон снимка, не подтверждено.
- **Divergence #2 (крипта против акций):** `NQ=F` +3.34%, `BTC-USD` −2.25%, `ETH-USD` −2.87%. Разрыв 5.6 п.п. по BTC, 6.2 п.п. по ETH.
- **Divergence #3 (VIX против акций):** `VIX` +2.01% при `ES=F` +2.53% и `NQ=F` +3.34%: рост страховки при росте рынка.
- **Divergence #4 (нефть и новости):** заголовки о Hormuz-атаках, `WTI` −0.97%, `Brent` −2.83%. Шок не отыгран в цене.
- **Divergence #5 (медь и золото):** `Copper` +2.03% при `Gold` −0.44%. Gold/Silver упало с ≈86.0 до ≈85.6.
- **Divergence #6 (нефть и Европа):** падение Brent при росте `DAX` +0.93% и `EU50` +0.61%. Правило §9.3 (Oil ↑ + GER40/EU50 ↑) не срабатывает: нефть не растёт.
- **Divergence #7 (Азия против Европы):** `N225` +1.58% при `FTSE` +0.07%. Азия сильнее, Европа отстаёт.
- **Divergence #8 (иена и Nikkei):** `N225` +1.58% при `USD/JPY` +0.08%. Иена не укрепилась, carry держится.
- **Divergence #9 (ставки и NQ):** `US10Y` +0.8 б.п. (бар 18.12) при `NQ=F` +3.34%. Правило §9.2 (US10Y ↑ + NQ ↑) касается шорта NQ, у нас лонг, объём не снижается.
- **Правило §9.1 (DXY ↑ + Gold ↑):** не срабатывает. `DXY` −0.00%, `Gold` −0.44%.
- **Правило §9.4 (HSI ↑ + NZD/USD ↓):** не проверяется, `HSI` в дампе нет. `NZD/USD` +0.18%.

### 3. 🗂 Data Completeness Note
- **Есть в RAW (21.12):** ES, NQ, RTY, DAX, EU50, FTSE, N225, DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, Gold, Silver, Copper, WTI, Brent, NatGas, VIX, BTC-USD, ETH-USD.
- **Есть в RAW (18.12, ⏸):** `USDCAD=X`, MOVE, `^IRX`, `^FVX`, `^TNX`, `^TYX`, спред 10Y−3M, XLK, XLF, XLE, XLU, XLI, XLV.
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, календарь релизов, предыдущее значение TGA.
- **Расчётно (не котировки):** EUR/GBP ≈0.8371, AUD/NZD ≈1.2100, Gold/Silver ≈85.6, ETH/BTC ≈0.03298, Brent−WTI ≈7.01, 30Y−10Y ≈39.3 б.п., 5Y−3M ≈52.8 б.п., 10Y−5Y ≈16.1 б.п., ATR14 в %: BTC ≈5.2%, ETH ≈5.7%, Bybit L/S → доля лонгов (BTC ≈69%, ETH ≈72%), funding → годовые (BTC ≈−3.5%, ETH ≈−7.3%).
- **Качество данных:**
  - Котировки 21.12 внутридневные на момент 11:07 Kiev. `N225` Volume 0.
  - Расхождение Bybit и Yahoo: BTC 45 375.50 против 45 361.64 (≈0.03%), ETH 1 496.41 против 1 495.90 (≈0.03%). Расхождение источников, не аномалия.
  - **Deribit underlying BTC** 45 663 выше Yahoo 45 361.64 на ≈0.7%. Синхронизация не совпадает, проверить перед входом. Underlying ETH 1 496 совпадает с Yahoo.
  - **Экспирация Deribit 22.12**, не сегодня: стены и Max Pain относятся к завтрашней дате.
  - **DXY:** −0.00% при EUR/USD −0.38% (см. Divergence #1).
  - Бары 18.12 (⏸) — самые свежие для ставок, MOVE, USD/CAD и секторов. Причина отсутствия баров 21.12 в дампе не указана.
  - COT от 16.12 (5 дней). TGA от 17.12, без предыдущего значения.
- **Скоринг T3 (COT)** использован у `EUR/USD` (−0.3) и `Gold` (+0.2). Данные 16.12. У остальных активов T3 N/A и считается как 0.
- **`confidence_avg` 0.56** рассчитан по 27 активам с T-скорингом (без N/A, расчётных отношений, ETH/BTC и Crypto Fear & Greed).

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- Bias Accuracy: Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** Pending
- **Move %:** Pending

⏰ 2026-12-21 11:01: Investing.com: Bonesupport shares fall 17% after FDA flags CERAMENT V data gap.

⏰ 2026-12-21 11:00: Investing.com: As Europe’s energy costs soar, the ’Siberia of Greece’ feels the pinch.

⏰ 2026-12-21 10:58: Investing.com: Senate passes AI chip export controls; OpenAI halts model - what’s moving markets.

⏰ 2026-12-21 10:50: Investing.com: BFF Bank shares jump 29% on €400 mln rescue deal with new investors.

⏰ 2026-12-21 10:49: Investing.com: Nippon Life may expand $25 billion growth budget, Bloomberg reports.

⏰ 2026-12-21 10:46: Investing.com: Hansa Biopharma tumbles after FDA declines to approve kidney drug imlifidase.

⏰ 2026-12-21 10:41: CNBC: Treasury yields hold steady as holiday-shortened week begins.

⏰ 2026-12-21 10:37: Google News (AI/semis): Asian Stocks Advance After Wall Street Tech Rally: Markets Wrap - Bloomberg.

⏰ 2026-12-21 10:28: CNBC: OpenAI shuts down experimental model after agents create an AI 'daughter,' organize a wedding.

⏰ 2026-12-21 10:18: Google News (oil/geo): Oil stable as caution remains over Middle East backdrop - Reuters.

⏰ 2026-12-21 10:06: Google News (oil/geo): Middle East - MUFG Research (заголовок без текста).

⏰ 2026-12-21 09:48: Google News (AI/semis): US Senate passes export-control legislation amid Nvidia concerns - Reuters.

⏰ 2026-12-21 09:39: Google News (AI/semis): U.S. Senate rushes through AI chip export restrictions in wake of Nvidia scandal - Mashable.

⏰ 2026-12-21 09:08: Google News (markets): UK Stock Market Today: FTSE 100 Futures Climb On Renewed US Rate Hike Bets - Yahoo Finance.

⏰ 2026-12-21 09:00: Google News (oil/geo): Oil prices up as Middle East attacks stoke supply uncertainty - Arab News.

⏰ 2026-12-21 08:00: CNBC: Investors are betting on a bond bounce in 2027. Here's why.

⏰ 2026-12-21 07:47: Google News (AI/semis): Nvidia could reap higher profits by renting out AI chips, Bernstein says - SCMP.

⏰ 2026-12-21 07:05: Google News (markets): CAPITAL IDEAS: How might the Federal Reserve’s latest rate hike affect you? - The Berkshire Edge.

⏰ 2026-12-21 07:04: CNBC: Rubio confirms U.S. is not close to resolving Iran war as attacks in Hormuz continue.

⏰ 2026-12-21 06:10: Google News (AI/semis): Singapore launches new probe into Megaspeed, company at center of Nvidia scandal - NBC News.

⏰ 2026-12-21 05:38: CNBC: Nvidia customer Megaspeed could face further action in Singapore.

⏰ 2026-12-21 05:06: Google News (Fed/inflation): Gold rises on softer dollar ahead of key U.S. inflation data - CNBC.

⏰ 2026-12-21 04:00: Google News (tariffs/Trump): Trump’s Latest Fed Rate Cut Push Comes With A $20 Trillion Savings Claim - Stocktwits.

⏰ 2026-12-21 03:50: Google News (AI/semis): US Senate passes chip export controls amid Nvidia scandal - Al Jazeera.

⏰ 2026-12-21 03:25: Google News (oil/geo): Oil prices rise on supply worries stoked by Middle East attacks - Yahoo Finance.

⏰ 2026-12-21 03:08: Google News (AI/semis): 3 AI Infrastructure Stocks to Watch After Anthropic Tightens Claude Training Rules - Yahoo Finance.

⏰ 2026-12-21 02:32: Google News (AI/semis): 60 Minutes Transcript: Singapore, the U.S., China and Nvidia AI chips - CBS News.

⏰ 2026-12-21 01:57: Google News (tariffs/Trump): No escape from inflation in 2027 amid Corporate America's price hikes and Trump's new tariffs - Fortune.

⏰ 2026-12-21 00:31: Google News (AI/semis): Senate passes AI chip export control package after hearings on Nvidia chip smuggling - SiliconANGLE.

⏰ 2026-12-20 22:06: CNBC: Senate approves AI chip export control bills amid Nvidia scandal, sends to House.

⏰ 2026-12-20 21:30: CNBC: Anthropic to block Claude from being used to pretrain new AI models.

⏰ 2026-12-20 17:41: Google News (oil/geo): Live: Houthis threaten to strike Saudi ports as coalition downs cruise missile - Middle East Eye.

⏰ 2026-12-20 14:33: Google News (oil/geo): Middle East oil pipeline expansions will reduce dependence on Strait of Hormuz in 2027 - CNBC.

⏰ 2026-12-19 09:06: Google News (Fed/inflation): Trump says he would like to fire Federal Reserve governor Lisa Cook - The Washington Post.

⏰ 2026-12-18 16:00: ECB press: Decisions taken by the Governing Council of the ECB (in addition to decisions setting interest rates).

⏰ 2026-12-18 15:10: Google News (markets): US Stock Market Today: S&P 500 Futures Ease As Rising Yields Test Risk Appetite - Yahoo Finance.

⏰ 2026-12-18 11:24: Google News (tariffs/Trump): Trump is 'disappointed' in Fed Chairman Warsh 'so far' - Yahoo Finance.

⏰ 2026-12-18 11:00: ECB press: ECB wage tracker at 2.7% in 2027.
