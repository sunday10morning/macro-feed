---
id: "2026-12-15-LOG"
date: "2026-12-15"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.56
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 105.9910
us10y_yield: 4.859 # бар 2026-12-14 (⏸)
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 23.61
move_index: 92.36 # бар 2026-12-14 (⏸)
sp500_futures: 7099.00
nasdaq_futures: 26427.25
dow_futures: N/A
eu50_index: 6055.39
gold_spot: 3722.60
wti_crude: 77.26
btc_price: 44600.55
net_liquidity: N/A
total_assets: 43
directional_count: 0
supporting_count: 15
conflicted_count: 28
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-14]]"
raw: "[[2026-12-15-RAW]]"
week: "[[Macro Week 2026-W51]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-15 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-15 11:28:20 (Kiev), это ≈04:28 по Нью-Йорку. Фьючерсы `ES=F`, `NQ=F`, `RTY=F` торгуются в ночной сессии Globex. `^N225` — закрытие Токио 15.12. Все остальные котировки 15.12 внутридневные (на момент выгрузки), а не закрытия.
> - ⏸ Последний бар не за 2026-12-15: `^TNX` (US10Y), `^TYX` (US30Y), `^MOVE`, `^IRX`, `^FVX`, `SPREAD_10Y_3M` и секторные ETF `XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV` — все за **пятницу 14.12**. В матрице у них стоит ⏸ в поле Price.
> - Отсутствуют в дампе: `YM=F`, `FRA40`, `HSI`, `ASX 200` (`AXJO`), `USD/SEK`, `USD/NOK`, `USD/ZAR`, `USD/MXN`, `US02Y`, Bund, Gilt, JGB, Net Liquidity (FRED не входит в дамп).
> - **Deribit BTC и ETH: 503 Service Unavailable.** Стены, Max Pain и P/C по опционам не получены, поэтому опционные уровни в логе не используются.
> - **Аномалия котировки Brent:** Last 82.85 ниже дневного Low 84.04. Значение помечено как сомнительное, Brent не используется как сигнал до проверки.
> - **Календарь релизов в дампе не входит.** Заголовки (CNBC 09:26, Investing 11:02) указывают на релиз оптовой инфляции PPI сегодня. Время релиза в RAW не указано. Wait Event применяется к DXY, US10Y, US30Y и Gold до релиза.
> - TGA на 2026-12-11, предыдущего значения в RAW нет. COT от 2026-12-08 (7 дней до даты лога).
> - Статус дампа: assets_failed 0, assets_stale 12, cot_markets 2, bybit_symbols 2, deribit_currencies 0 (503), новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Вторник **15 декабря 2026 года**, срез 11:28 Kiev (≈04:28 ET). Режим дня: **расхождение американских фьючерсов с остальным миром при нейтральном USD и ожидании PPI.** `ES=F` +1.53% (7 099.00), `NQ=F` +1.69% (26 427.25), `RTY=F` +1.20% (2 654.70) растут в ночной сессии. Европа вниз: `^STOXX50E` −0.33%, `DAX` −0.22%, `UK100` −0.14%. Азия вниз: `N225` −0.83% (58 198.21). Reuters (09:08): «Asia stocks hit three-week low as Nvidia, Oracle add to AI worries».

**Главное противоречие — AI-сектор.** Негатив: Nvidia приостанавливает отгрузки AI-чипов в Китай (CNBC 07:26, Modern Diplomacy 09:58). Акции Nvidia полностью стёрли прирост с возвращения Jensen Huang на пост CEO (CNBC 11:10). DeepSeek выпустил обновление модели, обученное на чипах Nvidia и Huawei (WSJ 10:03). Позитив: Oracle превысил прогнозы, облачная выручка выросла на 80% (CNBC 01:51). `NQ=F` растёт при негативных новостях о Nvidia, значит, рынок пока покупает историю Oracle и не отыгрывает чип-риски.

**Ставки и ФРС — ужесточение в риторике, без роста доходностей.** Лента: «Fed signals more rate hikes as inflation remains a concern» (07:42). Спред 10Y−3M сужен до **59.6 б.п.** (−4.2 б.п., бар 14.12), а «Treasury Yield Spread Narrows to Two-Year Low on Prospect of More Fed Hikes» (Yahoo, 14.12 23:02). `US10Y` 4.859% (⏸ 14.12, −2.4 б.п.), `US30Y` 5.242% (⏸ 14.12, −2.5 б.п.), 30Y−10Y ≈38.3 б.п. Доходности не отражают риторику о хайках. `MOVE` +5.45% до 92.36 (⏸ 14.12) говорит, что волатильность облигаций растёт и рынок переоценивает риск ставок. **Институциональный фон:** слушания по обвинениям против губернатора ФРС Lisa Cook (Washington Post 07:09, NPR 01:47, ABC 14.12 20:49). Вопрос независимости ФРС важен для премии за срок (term premium) в длинном конце.

**Инфляционный триггер дня.** CNBC (09:26): «Treasury yields steady as traders brace for wholesale inflation data». Investing (11:02): «PPI ahead». Бинарный релиз. Статус ⏸️ Wait Event для DXY, US10Y, US30Y, Gold до публикации. Рыночная реакция на PPI станет главным драйвером ставок и USD на сегодня.

**Доллар и FX.** `DXY` 105.9910 (+0.07%, диапазон 105.888–106.077, позиция 54%). Индекс почти не изменился, но внутри корзины разнонаправлено. Против USD падают `AUD/USD` −1.17%, `GBP/USD` −0.71%, `NZD/USD` −0.73%, `EUR/USD` −0.46%. Растут `USD/CHF` +0.48%, `USD/JPY` +0.26%, `USD/CAD` +0.34%. **Самая слабая против USD — AUD** (`AUD/USD` 0.6447, позиция 26%, у Low дня). **Сильнее всех против USD — NZD и EUR.** Франк и иена не ослабли при risk-on, а должны были бы ослабнуть.
- Кроссы (расчёт): `EUR/GBP` ≈0.8370 (+0.25%): евро сильнее фунта. `AUD/NZD` ≈1.2055 (−0.44%): NZD сильнее AUD. Приоритет по шорту — AUD, а не NZD.

**Сырьё и металлы.** `Gold` 3 722.60 (+0.89%, позиция 82%, у верхней части диапазона). `Silver` 42.83 (+2.64%, позиция 78%) опережает золото. `Copper` 5.318 (+1.59%, позиция 69%). Gold/Silver упал с ≈88.4 до ≈86.9, серебро сильнее. COT (08.12): нетто-лонг XAU 160 260 (+9 022). **Нефть:** `WTI` 77.26 (−0.34%, позиция 31%), `Brent` 82.85 (−2.28%, аномалия данных: Last ниже Low). Спред Brent−WTI сжался с ≈7.26 до ≈5.59 — премия за Ближний Восток уходит из Brent. Лента: WSJ (11:11) «Oil Slips as Global Surplus Prospects Outweigh Hormuz Risks»; Anadolu (10:52) «Oil prices edge higher on Middle East supply disruption fears». Ormuz-шок в ленте не подтверждён, поэтому ☣️ Shock State не присваивается. `NatGas` 3.869 (−1.78%, позиция 9%, у Low дня).

**Акции вне США.** `N225` 58 198.21 (−0.83%, позиция 41%): закрытие ниже середины дня, экспортной поддержки от иены нет. `^STOXX50E` 6 055.39 (−0.33%, позиция 38%). `DAX` 25 302.29 (−0.22%, позиция 45%). `UK100` 10 742.90 (−0.14%, позиция 26%), давит новость о FCA и кредиторах (Investing 11:05). `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе нет.

**Сектора (бар 14.12, ⏸).** `XLK` 153.19 (−1.85%), `XLF` 53.66 (−1.20%), `XLE` 58.28 (−0.92%), `XLI` 162.15 (−0.84%), `XLV` 178.40 (−0.59%), `XLU` 42.15 (+0.81%). Вчерашняя ротация: технология и финансы ниже, коммунальные выше (защитный спрос). Сегодняшних секторных цен нет.

**Крипта и опционы.** `BTC-USD` 44 600.55 (−2.40%, H 45 833.20 / L 43 655.39, позиция 43%). `ETH-USD` 1 371.14 (−0.89%, H 1 392.72 / L 1 353.15, позиция 45%). ETH/BTC ≈0.03074 (+1.55%): ETH слабее BTC падает меньше. `Crypto Fear & Greed` = **5 (Extreme Fear)**, вчера 6. Bybit BTCUSDT 44 612.60: L/S 2.12 (≈68% лонгов), funding +0.0017%, OI +0.96%. Bybit ETHUSDT 1 371.74: L/S 2.96 (≈75% лонгов), funding −0.0007%, OI +6.26%. Лонги на обеих крипто-площадках при экстремальном страхе на спотовом индексе: риск лонг-сквиза и каскада ликвидаций. Deribit не отвечает (503), опционный контекст недоступен.

**Ликвидность.** TGA 811 439 млн $ (11.12). Предыдущего значения в RAW нет, динамика N/A. Net Liquidity N/A.

**Политика и торговля.** Trump: India–US trade deal «one of the biggest ever», $500B (CNBC 10:33). G20: «U.S.-China relationship that looks likely to deteriorate further» (CNBC 10:58). Торговый фон смешанный: сделка с Индией позитивная, US–China негативная. Для Nasdaq и AI-цепочки второй сюжет важнее.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** DXY 105.9910 (+0.07%, нейтрально–бычий) ──► **Самая слабая против USD:** AUD/USD (−1.17%), далее NZD/USD (−0.73%) и GBP/USD (−0.71%) | **Сильнее всех против USD:** EUR/USD (−0.46%), затем USD/CHF и USD/JPY растут (+0.48%, +0.26%). Кросс `AUD/NZD` ≈−0.44% подтверждает слабость AUD. Кросс `EUR/GBP` ≈+0.25% подтверждает относительную силу евро.
- **Equities Transmission:** `ES=F` +1.53%, `NQ=F` +1.69%, `RTY=F` +1.20% ──► `N225` −0.83%, `^STOXX50E` −0.33%, `DAX` −0.22%, `UK100` −0.14%. Передача Америка→Европа/Азия не работает: США идут вверх, остальные вниз. Причина видна в лентах: AI-новости (Nvidia, Asia 3-week low) давят на Азию сильнее, чем на американские фьючерсы.
- **Divergence Alerts:**
  1. **Nasdaq против AI-негатива:** `NQ=F` +1.69% при Nvidia-новостях (China-halt, «erase all gains»). Рассинхрон новостей и цены.
  2. **Медь против AUD:** `Copper` +1.59% при `AUD/USD` −1.17%. Классическая связка (AUD = барометр меди) нарушена, поэтому T2 по металлам обнулён.
  3. **Золото и DXY вверх одновременно:** `DXY` +0.07%, `Gold` +0.89%. Выполнено правило §9.1 (DXY ↑ + Gold ↑, debasement trade): шорт Gold запрещён.
  4. **Иена против Nikkei:** `N225` −0.83%, но `USD/JPY` +0.26%. При risk-off иена обычно укрепляется. Здесь этого нет, значит, carry-позиции держатся.
  5. **Нефть против геополитики:** `Brent` −2.28%, `WTI` −0.34% при заголовках о поставках. Правило «Oil ↑ + GER40/EU50 ↑» не срабатывает (нефть вниз, Европа вниз). Shock State не присвоен.
  6. **BTC против NQ:** `BTC-USD` −2.40% при `NQ=F` +1.69%. Крипта не разделяет рост акций, ETH/BTC растёт.
  7. **Облигации против MOVE:** `MOVE` +5.45%, но `US10Y` −2.4 б.п. (бары 14.12). Волатильность растёт без роста доходностей: рынок закладывает асимметричный риск ставок перед PPI.
  8. **Серебро против золота:** `Silver` +2.64% против `Gold` +0.89%. Gold/Silver упал с ≈88.4 до ≈86.9. Промышленный спрос сильнее монетарного.

---

### 🚥 Daily Signal Matrix (43 Assets)

> Обозначения: ⏸ в Price — последний бар за 14.12 (`US10Y`, `US30Y`, `MOVE`). ⏸️ Wait Event (PPI): `DXY`, `US10Y`, `US30Y`, `Gold` — риск 0.0x до релиза. ☣️ Shock State: не присвоен (лента не подтверждает шок предложения по нефти). `Brent` — аномалия данных (Last < Low), риск 0.0x.
> Шкала: Bull % = (5 + ΣT1–T4) / 10; Conf = max(Bull, Bear). T3 N/A считается как 0.
> **Итог:** 🟢 Directional — 0; 🟡 Supporting — 15; 🔴 Conflicted — 28 (из них 12 без котировки в дампе, 3 расчётных кросса/ratio, 13 с котировкой и сигналом ниже порога).

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bullish | 0.57 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 7099.00 | +1.53% (H 7126.00 / L 7058.75), позиция 60%. VIX −4.06% до 23.61 и 10Y −2.4 б.п. поддерживают. MOVE +5.45% и Fed-хайки давят. Европа и Азия вниз, поэтому T2 +0.3, а не выше. |
| **NQ=F** | Bullish | 0.59 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 26427.25 | +1.69% (H 26524.00 / L 26247.00), позиция 65%. Oracle cloud +80% и ралли ES/RTY. Негатив: Nvidia (China-halt, «erase all gains»), DeepSeek на чипах Nvidia. Рынок отыгрывает Oracle, а не Nvidia. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Bullish | 0.56 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 2654.70 | +1.20% (H 2663.20 / L 2643.20), позиция 58%. Идёт за NQ и ES. Ставочный фон (Fed-хайки) тянет вниз, поэтому сигнал слабый. |
| **EU50** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 6055.39 | −0.33% (H 6068.43 / L 6047.51), позиция 38%. Отстаёт от US на 1.9 п.п. EUR/USD −0.46% и нефть (Brent −2.28%) не дают европейскому экспорту опоры. |
| **DAX** | Bearish | 0.56 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 25302.29 | −0.22% (H 25345.38 / L 25266.97), позиция 45%. Слабее US, EUR ниже. Bund N/A, поэтому спред US-DE не посчитать. Ставочный фон без новых данных. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. OAT/Bund N/A. |
| **UK100** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10742.90 | −0.14% (H 10762.49 / L 10736.13), позиция 26%. GBP/USD −0.71% поддерживает FTSE через экспортёров в USD, но новость FCA давит на банки. Драйверы разнонаправлены. Gilt N/A. |
| **NK225** | Bearish | 0.57 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 58198.21 | −0.83% (H 58497.51 / L 57990.33), позиция 41%. Закрытие ниже середины дня. Nvidia и AI-страх в Азии. USD/JPY +0.26% даёт слабую поддержку экспорту. Сигнал умеренный. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. Китайский фон (G20, US–China) негативен, но без цен не проверяется. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` (ASX 200) в дампе. |
| **DXY** | Bullish | 0.56 | 🟡 Supporting | No Trade до PPI (0.0x) | ⏸️ Wait PPI | N/A | 105.9910 | +0.07% (H 106.077 / L 105.888), позиция 54%. Внутри корзины USD ↑ против JPY, CHF, CAD, но ↓ против AUD, NZD, EUR, GBP. Ставочный фон поддерживает USD. Риск до PPI не берётся. |
| **EUR/USD** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | Short (−82 516, +12 578, 08.12) | 1.0735 | −0.46% (H 1.0748 / L 1.0728), позиция 35%. T1 −0.3 (USD и Fed-хайки), T2 +0.3 (EUR/GBP ≈+0.25%), T3 +0.3 (шорты сокращаются), T4 −0.2 (у середины вниз). Баланс 51%. |
| **GBP/USD** | Bearish | 0.60 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 1.2825 | −0.71% (H 1.2852 / L 1.2816), позиция 25%, у Low дня. Фунт слабее евро (EUR/GBP ≈+0.25%) и слабее USD. FTSE не поддерживает. |
| **USD/JPY** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 161.8280 | +0.26% (H 162.017 / L 161.716), позиция 37%. Иена не укрепилась при падении N225 (−0.83%). Carry-поток не разворачивается, но и не растёт. JGB N/A. |
| **USD/CHF** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8668 | +0.48% (H 0.8688 / L 0.8659), позиция 31%. Франк ослаб при VIX −4.06% (risk-on). Поддержка USD, но пара у Low дня. Драйверы на грани порога. |
| **AUD/USD** | Bearish | 0.61 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 0.6447 | −1.17% (H 0.6464 / L 0.6441), позиция 26%. Слабейшая валюта дня. Медь +1.59% не поддерживает AUD (дивергенция). AUD/NZD ≈−0.44%: AUD слабее NZD. RBA и PBoC в дампе нет. |
| **NZD/USD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.5348 | −0.73% (H 0.5355 / L 0.5342), позиция 46%. Слабее USD, но сильнее AUD (AUD/NZD ↓). Два драйвера разнонаправлены, сигнал 52%. Fonterra и RBNZ в дампе нет. |
| **USD/CAD** | Bullish | 0.58 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 1.4428 | +0.34% (H 1.4438 / L 1.4410), позиция 64%. Brent −2.28% и WTI −0.34% ослабляют CAD (USD/CAD ↑). Драйвер нефти подтверждён. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈0.8370 (расчёт, +0.25%) | Расчёт EUR/USD ÷ GBP/USD. Котировки в дампе нет. Используется только как валидатор кросса: евро сильнее фунта. |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈1.2055 (расчёт, −0.44%) | Расчёт AUD/USD ÷ NZD/USD. Котировки в дампе нет. Используется только как валидатор: AUD слабее NZD. |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. Brent −2.28% по канальной логике даёт USD/NOK ↑, но цены NOK нет, сигнал не считается. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе. `^IRX` (3M) = 4.263% (⏸ 14.12), `^FVX` (5Y) = 4.705% (⏸ 14.12). 2Y не получена. |
| **US10Y** | Neutral | 0.50 | 🔴 Conflicted | No Trade до PPI (0.0x) | ⏸️ Wait PPI | N/A | 4.859% ⏸ (14.12) | −2.4 б.п. (H 4.903 / L 4.843), позиция 27%. Спред 10Y−3M 59.6 б.п. (−4.2, ⏸). Fed-хайки (+) против снижения доходности и слабого USD (0). Баланс 50%. |
| **US30Y** | Neutral | 0.50 | 🔴 Conflicted | No Trade до PPI (0.0x) | ⏸️ Wait PPI | N/A | 5.242% ⏸ (14.12) | −2.5 б.п. (H 5.279 / L 5.227), позиция 29%. 30Y−10Y ≈38.3 б.п. Term premium под вопросом из-за слушаний по ФРС. Направления нет. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bullish | 0.62 | 🟡 Supporting | No Trade до PPI (0.0x) | ⏸️ Wait PPI → Long on Dip | Long (160 260, +9 022, 08.12) | 3722.60 | +0.89% (H 3733.40 / L 3673.30), позиция 82%. Слабый USD (DXY +0.07%) и COT-лонги поддерживают. Серебро +2.64% подтверждает металлы. Правило §9.1 (DXY ↑ + Gold ↑) запрещает шорт. |
| **Silver** | Bullish | 0.55 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 42.83 | +2.64% (H 43.095 / L 41.895), позиция 78%. Опережает Gold, Gold/Silver ≈86.9 (было ≈88.4). COT по серебру нет. T4 −0.1 за сильный день. Сигнал на грани порога. |
| **Copper** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 5.3180 | +1.59% (H 5.343 / L 5.2625), позиция 69%. Рост меди расходится с AUD (−1.17%). Китайский импульс (PBoC) в дампе нет. T2 обнулён, сигнал 53%. |
| **WTI** | Bearish | 0.59 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 77.26 | −0.34% (H 78.05 / L 76.91), позиция 31%. WSJ: профицит перевешивает Hormuz-риски. Спред Brent−WTI сжат. Shock State не присвоен. |
| **Brent** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | 82.85 (аномалия: Last < Low 84.04) | −2.28%, H 85.21 / L 84.04. Last ниже Low — котировка не проверена, сигнал не считается. Проверить до торговли. |
| **NatGas** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 3.869 | −1.78% (H 3.949 / L 3.861), позиция 9%, у Low дня. Нефть вниз, Ормузский газовый канал без шока. |
| **VIX** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 23.61 | −4.06% (H 23.84 / L 23.56). Снижение VIX — risk-on, но MOVE растёт и Fed-хайки держат премию. Баланс 54%. |
| **MOVE Index** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 92.36 ⏸ (14.12) | +5.45% (H 93.33 / L 91.27), позиция 53%. Волатильность облигаций растёт без роста доходностей. PPI-риск. Сигнал 54%. |
| **Crypto Fear & Greed** | Neutral (contrarian) | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 5 (Extreme Fear) | Вчера 6, сегодня 5: страх глубже. Контрарный сигнал не подтверждён ценой (BTC −2.40%). Перекос лонгов на Bybit (L/S 2.12–2.96) против страха. |
| **BTC-USD** | Bearish | 0.61 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 44600.55 | −2.40% (H 45833.20 / L 43655.39), позиция 43%. Отстаёт от NQ (+1.69%). Bybit: OI +0.96%, L/S 2.12 (≈68% лонгов), funding +0.0017%. Опционные стены N/A (Deribit 503). |
| **ETH** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1371.14 | −0.89% (H 1392.72 / L 1353.15), позиция 45%. ETH/BTC растёт, ETH слабее падает. Bybit: L/S 2.96 (≈75% лонгов), funding −0.0007%, OI +6.26%. Сигнал 51%. |
| **ETH/BTC** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | ≈0.03074 (расчёт, +1.55%) | Расчёт ETH-USD ÷ BTC-USD. Относительная сила ETH. Без собственного сигнала, как валидатор крипты. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

> Зелёных (🟢 Directional) сетапов сегодня нет: `directional_count` = 0. Разбор — по пяти сильнейшим 🟡: `Gold` (0.62), `AUD/USD` (0.61), `BTC-USD` (0.61), `GBP/USD` (0.60), `NQ=F` (0.59). Все сетапы — Half Risk (0.5x), кроме Gold, который до PPI на 0.0x. Цены входа, стопов и целей — по High/Low/Last дня и расчётным расширениям, не по круглым числам.

#### 🟡 Gold — Supporting (Long on Dip, Half Risk после PPI)
- **Bull Bear Score:** `[T1] +0.3 / [T2] +0.4 / [T3] +0.5 / [T4] 0.0 -> 62% (62% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` −2.4 б.п. (бар 14.12) и `DXY` +0.07% при ставках, которые рынок продолжает повышать (Fed-хайки). Реальная доходность снижается слабее номинальной, поэтому T1 +0.3, а не выше. PPI — главный риск дня, по нему Gold на 0.0x до релиза.
- **2. Cross & Intermarket:** `Silver` +2.64%, `Copper` +1.59%: металлы растут вместе. `AUD/USD` −1.17% против роста меди — дивергенция, поэтому T2 +0.4, а не +0.6. Правило §9.1 (DXY ↑ + Gold ↑) запрещает шорт.
- **3. Commodities & Net Liquidity:** Нефть −0.34% (WTI) не даёт инфляционного импульса. Net Liquidity N/A. TGA 811 439 млн $ (11.12), динамики нет.
- **4. COT & Sentiment:** COT XAU 160 260 нетто-лонг (+9 022, 08.12). Лонги растут неделю подряд, T3 +0.5. Gold/Silver падает: серебро сильнее, это слабый сигнал промышленного спроса, не страха.
- **5. Execution Plan (Half Risk 0.5x, после PPI):** Вход на откате в зону **3 702–3 711** (середина дня 3 703.35). Стоп: закрытие ниже Low **3 673.30** — отмена. Цели: **3 733.40** (High дня), затем **3 763** (High + 0.5× диапазона 60.10, расчётно). Риск: PPI выше ожиданий поднимет доходности и USD, Gold уйдёт к Low.

#### 🟡 AUD/USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] −0.2 / [T2] −0.6 / [T3] N/A / [T4] −0.3 -> 39% (61% Bearish)`
- **1. Rates & Monetary Driver:** Fed-хайки и USD ровный к корзине — давление на AUD через ставочный дифференциал. RBA в дампе нет, поэтому T1 −0.2, а не −0.5.
- **2. Cross & Intermarket:** `AUD/NZD` ≈−0.44%: AUD слабее NZD. `NZD/USD` −0.73%: общий USD-спрос давит оба, но AUD сильнее падает. Ключевой драйвер — кросс. T2 −0.6.
- **3. Commodities & Net Liquidity:** Медь +1.59% должна поддерживать AUD, но пара падает. Это дивергенция. Китайский спрос (PBoC) в дампе не подтверждён. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по AUD в дампе нет (T3 N/A). Пара у Low дня (позиция 26%), перепроданность не подтверждена. T4 −0.3 за −1.17%.
- **5. Execution Plan (Half Risk 0.5x):** Шорт на отскоке в зону **0.6452–0.6458**. Стоп: закрытие выше **0.6470** (High дня 0.6464 + запас). Цели: **0.6441** (Low дня), затем **0.6430** (Low − 0.5× диапазона 0.0023, расчётно). Инвалидация: `AUD/NZD` закрывается выше **1.2107** (вчерашний расчётный уровень). Риск: возврат меди и серебра поддержит AUD.

#### 🟡 BTC-USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] −0.2 / [T2] −0.8 / [T3] N/A / [T4] −0.1 -> 39% (61% Bearish)`
- **1. Rates & Monetary Driver:** Fed-хайки и MOVE +5.45% — ставочный фон давит на риск-активы. `US10Y` −2.4 б.п. смягчает давление, поэтому T1 −0.2.
- **2. Cross & Intermarket:** `NQ=F` +1.69%, `ETH-USD` −0.89%, `BTC-USD` −2.40%. Крипта отстаёт от акций на 4 п.п. ETH/BTC растёт, то есть ETH лучше BTC. Слабость BTC — отдельный фактор, не рыночный. T2 −0.8.
- **3. Commodities & Net Liquidity:** Не применимо (T3 N/A). Нефть и металлы для BTC нерелевантны в этой модели.
- **4. COT & Sentiment:** Bybit BTC L/S 2.12 (≈68% лонгов), funding +0.0017% (лонги платят), OI +0.96%. Лонги перегружены при Extreme Fear (5). Это риск каскада при отскоке. Deribit 503, опционных стен нет, Max Pain нельзя использовать. T4 −0.1.
- **5. Execution Plan (Half Risk 0.5x):** Шорт на отскоке в зону **44 880–44 960**. Стоп: закрытие выше **45 833** (High дня). Цели: **43 655** (Low дня), затем **42 566** (Low − 0.5× диапазона 2 178, расчётно). Риск: ATR14 3 928 (≈8.8%) — волатильность высокая, размер позиции уменьшить. Лонг-сквиз при отскоке НЕ исключён.

#### 🟡 GBP/USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] −0.3 / [T2] −0.4 / [T3] N/A / [T4] −0.3 -> 40% (60% Bearish)`
- **1. Rates & Monetary Driver:** Gilt и BoE в дампе отсутствуют. Фон USD и Fed-хайки давит на фунт. T1 −0.3.
- **2. Cross & Intermarket:** `EUR/GBP` ≈+0.25%: фунт слабее евро. `FTSE` −0.14% при `GBP/USD` −0.71%: фунт падает быстрее, чем британский рынок. T2 −0.4.
- **3. Commodities & Net Liquidity:** Не применимо (T3 N/A).
- **4. COT & Sentiment:** COT по GBP в дампе нет. Пара у Low дня (позиция 25%). T4 −0.3 за −0.71%.
- **5. Execution Plan (Half Risk 0.5x):** Шорт на отскоке в зону **1.2835–1.2845**. Стоп: закрытие выше **1.2860** (High дня 1.2852 + запас). Цели: **1.2816** (Low дня), затем **1.2798** (Low − 0.5× диапазона 0.0036, расчётно). Инвалидация: `EUR/GBP` закрывается ниже **0.8349** (вчерашний расчётный уровень) — фунт укрепляется относительно евро.

#### 🟡 NQ=F — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] +0.5 / [T3] N/A / [T4] +0.2 -> 59% (59% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` −2.4 б.п. и `VIX` −4.06% до 23.61 — позитив для growth-акций. Fed-хайки и MOVE +5.45% — негатив. Баланс T1 +0.2.
- **2. Cross & Intermarket:** `ES=F` +1.53%, `RTY=F` +1.20% подтверждают американский импульс. Европа (`^STOXX50E` −0.33%) и Азия (`N225` −0.83%) не подтверждают. T2 +0.5, а не выше, из-за расхождения с Азией.
- **3. Commodities & Net Liquidity:** Нефть ниже (WTI −0.34%), это снижает инфляционные ожидания и даёт опору для NQ. Net Liquidity N/A. PPI — риск для фьючерсов.
- **4. COT & Sentiment:** COT по NQ в дампе N/A (T3 не считается). Негатив: Nvidia (China-halt, «erase all gains»), DeepSeek на чипах Nvidia. Позитив: Oracle cloud +80%. T4 +0.2: позиция 65%, без перекупленности.
- **5. Execution Plan (Half Risk 0.5x):** Лонг на откате в зону **26 335–26 350** (нижняя треть дня, Low 26 247.00). Стоп: закрытие ниже **26 240** (ниже Low дня). Цели: **26 524** (High дня), затем **26 662** (High + 0.5× диапазона 277, расчётно). Главный риск: новости по Nvidia или высокий PPI откроют рынок под Low.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-15 11:28:20 Kiev. ⏸ бары за 14.12: `^TNX`, `^TYX`, `^MOVE`, `^IRX`, `^FVX`, `SPREAD_10Y_3M`, секторные ETF. Ошибок активов: 0. Устаревших: 12. Новостей: 60.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`, ⏸ 14.12) | 4.263 | +1.8 | 4.265 | 4.245 |
| US05Y (`^FVX`, ⏸ 14.12) | 4.705 | −2.9 | 4.755 | 4.689 |
| **US10Y** (`^TNX`, ⏸ 14.12) | **4.859** | **−2.4** | 4.903 | 4.843 |
| **US30Y** (`^TYX`, ⏸ 14.12) | **5.242** | **−2.5** | 5.279 | 5.227 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M (`SPREAD_10Y_3M`, ⏸ 14.12):** 0.5960 = **59.6 б.п.** (−4.2 б.п.; предыдущее 63.8 б.п.). **30Y−10Y** (расчёт): 38.3 б.п. **5Y−3M** (расчёт): 44.2 б.п. **OAT/Bund:** N/A.
- **TGA (Treasury DTS, closing):** 811 439 млн $ на 2026-12-11. Предыдущего значения в RAW нет, динамика N/A. **Net Liquidity:** N/A.

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** (`DX-Y.NYB`) | **105.9910** | +0.07% | 106.0770 | 105.8880 |
| **EUR/USD** | **1.0735** | −0.46% | 1.0748 | 1.0728 |
| **GBP/USD** | **1.2825** | −0.71% | 1.2852 | 1.2816 |
| **USD/JPY** | **161.8280** | +0.26% | 162.0170 | 161.7160 |
| **USD/CHF** | **0.8668** | +0.48% | 0.8688 | 0.8659 |
| **AUD/USD** | **0.6447** | −1.17% | 0.6464 | 0.6441 |
| **NZD/USD** | **0.5348** | −0.73% | 0.5355 | 0.5342 |
| **USD/CAD** | **1.4428** | +0.34% | 1.4438 | 1.4410 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8370 | ≈+0.25% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2055 | ≈−0.44% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

- **Корзина USD (DXY):** +0.07%, позиция 54%. Расхождение по парам внутри корзины описано в Section 1.

**CFTC COT (non-commercial net, отчёт от 2026-12-08, 7 дней до даты лога):**
- **XAU:** нетто-лонг **160 260** (+9 022 за неделю).
- **EUR:** нетто-шорт **−82 516** (+12 578 за неделю): шорты сокращаются.
- Остальные рынки в дамп не входят (N/A).

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7099.00 | +1.53% | 7126.00 | 7058.75 |
| **NQ=F** | **26427.25** | +1.69% | 26524.00 | 26247.00 |
| **RTY=F** | **2654.70** | +1.20% | 2663.20 | 2643.20 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX (`^GDAXI`) | 25302.29 | −0.22% | 25345.38 | 25266.97 |
| EU50 (`^STOXX50E`) | 6055.39 | −0.33% | 6068.43 | 6047.51 |
| UK100 (`^FTSE`) | 10742.90 | −0.14% | 10762.49 | 10736.13 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| **Nikkei 225** (`^N225`, закрытие Токио 15.12) | **58198.21** | −0.83% | 58497.51 | 57990.33 |

| Сектор (⏸ бар 14.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 153.19 | −1.85% | 159.12 | 153.14 |
| XLF (Financials) | 53.66 | −1.20% | 54.62 | 53.66 |
| XLE (Energy) | 58.28 | −0.92% | 59.26 | 58.21 |
| XLU (Utilities) | 42.15 | +0.81% | 42.49 | 41.93 |
| XLI (Industrials) | 162.15 | −0.84% | 164.11 | 162.08 |
| XLV (Health Care) | 178.40 | −0.59% | 179.97 | 178.01 |

- **Ротация (14.12):** худший сектор — `XLK` (−1.85%), затем `XLF` (−1.20%). `XLU` +0.81% — защитный спрос. Сектора за сегодня не обновлены.

**Volatility, Metals & Energy:**
- **VIX (`^VIX`):** 23.61 (−4.06%; prev 24.61; H 23.84 / L 23.56). **MOVE (`^MOVE`, ⏸ 14.12):** 92.36 (+5.45%; H 93.33 / L 91.27).
- **Gold (GC=F):** 3722.60 (+0.89%; H 3733.40 / L 3673.30; prev 3689.60; объём 30 970). **Silver (SI=F):** 42.83 (+2.64%; H 43.095 / L 41.895; prev 41.73; объём 10 312). **Gold/Silver:** ≈86.9 (prev ≈88.4). **Copper (HG=F):** 5.318 (+1.59%; H 5.343 / L 5.2625; prev 5.235; объём 10 632).
- **WTI (CL=F):** 77.26 (−0.34%; H 78.05 / L 76.91). **Brent (BZ=F):** 82.85 (−2.28%; H 85.21 / L 84.04; **аномалия: Last < Low**). **Brent−WTI:** ≈5.59 (prev ≈7.26). **NatGas (NG=F):** 3.869 (−1.78%; H 3.949 / L 3.861).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 44 600.55 (−2.40%; H 45 833.20 / L 43 655.39; prev 45 696.64; объём 30 993 747 968 $). **ETH-USD:** 1 371.14 (−0.89%; H 1 392.72 / L 1 353.15; prev 1 383.44; объём 10 137 458 688 $). **ETH/BTC:** ≈0.03074 (расчёт, +1.55%).
- **Crypto Fear & Greed:** **5 — Extreme Fear** (вчера 6).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 44 612.60 | +0.0017% (≈+1.9% годовых, расчёт) | 74 271 | 3 313 | +0.96% | 2.12 (≈68% лонгов, расчёт) | 3 927.56 (≈8.8% цены) |
| ETHUSDT | 1 371.74 | −0.0007% (≈−0.8% годовых, расчёт) | 788 191 | 1 081 | +6.26% | 2.96 (≈75% лонгов, расчёт) | 111.12 (≈8.1% цены) |

| Deribit (ближайшая экспирация) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | N/A (503) | N/A | N/A | N/A | N/A | N/A |
| ETH | N/A (503) | N/A | N/A | N/A | N/A | N/A |

- **Интерпретация:** Bybit показывает перекос лонгов на обеих площадках при Extreme Fear. Без опционов нельзя проверить, где сосредоточены стены ликвидности. Вывод по крипте строится только на Bybit, Fear & Greed и ценах.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1 (AI-новости и Nasdaq):** Nvidia (China-halt, «erase all gains») и DeepSeek на чипах Nvidia против `NQ=F` +1.69%. Фьючерсы игнорируют негатив, поддержка от Oracle.
- **Divergence #2 (медь и AUD):** `Copper` +1.59% при `AUD/USD` −1.17%. Связка сломана, AUD слабее, чем сырьё предполагает.
- **Divergence #3 (золото и DXY):** `DXY` +0.07% и `Gold` +0.89% одновременно: правило §9.1 — запрет шорта Gold.
- **Divergence #4 (иена и Nikkei):** `N225` −0.83% при `USD/JPY` +0.26%. Иена не укрепилась при risk-off: carry не разворачивается.
- **Divergence #5 (MOVE и доходности):** `MOVE` +5.45% при `US10Y` −2.4 б.п. (бары 14.12). Волатильность растёт без движения доходностей — ставочный риск перед PPI.
- **Divergence #6 (BTC и NQ):** `BTC-USD` −2.40% при `NQ=F` +1.69%. Крипта отстаёт, ETH/BTC растёт. Лонг-перекос на Bybit при Extreme Fear.
- **Divergence #7 (Gold и Silver):** `Silver` +2.64% против `Gold` +0.89%: Gold/Silver упал с ≈88.4 до ≈86.9. Промышленный спрос сильнее.
- **Divergence #8 (Brent и WTI):** Brent −2.28% при WTI −0.34%. Спред сжался на ≈1.7 — премия за Ближний Восток уходит из Brent. Котировка Brent аномальна, вывод предварительный.
- **Divergence #9 (US и Европа/Азия):** `NQ=F` +1.69% при `^STOXX50E` −0.33%, `N225` −0.83%. Расхождение по регионам, US-only ралли.
- **Divergence #10 (нефть и USD/NOK, USD/CAD):** `Brent` −2.28%, `WTI` −0.34% — USD/CAD ↑ подтверждён (+0.34%). USD/NOK без котировки, проверить нельзя.

### 3. 🗂 Data Completeness Note
- **Есть в RAW (15.12):** ES, NQ, RTY, DAX, STOXX50E, FTSE, N225, DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, Gold, Silver, Copper, WTI, Brent (аномалия), NatGas, VIX, BTC-USD, ETH-USD.
- **Есть в RAW (14.12, ⏸):** `^TNX` (US10Y), `^TYX` (US30Y), `^FVX` (US05Y), `^IRX` (3M), `^MOVE`, спред 10Y−3M, XLK, XLF, XLE, XLU, XLI, XLV.
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, Deribit BTC/ETH (503), календарь релизов, предыдущее значение TGA.
- **Расчётно (не котировки):** EUR/GBP ≈0.8370, AUD/NZD ≈1.2055, Gold/Silver ≈86.9, ETH/BTC ≈0.03074, Brent−WTI ≈5.59, 30Y−10Y ≈38.3 б.п., 5Y−3M ≈44.2 б.п., BTC ATR14 ≈8.8%, ETH ATR14 ≈8.1%, Bybit L/S → лонги (BTC ≈68%, ETH ≈75%), funding → годовые.
- **Качество данных:**
  - Все котировки 15.12 — внутридневные на момент 11:28 Kiev, не закрытия.
  - **Аномалия Brent:** Last 82.85 ниже дневного Low 84.04. Перед торговлей проверить по другому источнику.
  - Изменения в % сверены с Last и Prev: арифметика совпадает, кроме Brent (аномалия по Low).
  - Дневной диапазон проверен для всех котировок: Last внутри High/Low, кроме Brent.
  - Ошибки источников: Deribit BTC и ETH — 503 Service Unavailable.
  - COT от 08.12 (7 дней). TGA от 11.12, без предыдущего значения.
- **Скоринг T3 (COT)** использован у `EUR/USD` (+0.3) и `Gold` (+0.5). Данные 08.12. У остальных активов T3 N/A и считается как 0.
- **`confidence_avg` 0.56** рассчитан по 27 активам с расчётным скорингом (без N/A, без расчётных кроссов и без ETH/BTC).

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- Bias Accuracy: Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** Pending
- **Move %:** Pending

⏰ 2026-12-15 11:13: Investing.com: Why is Cloudflare stock surging today?

⏰ 2026-12-15 11:11: Google News (oil/geo): Oil Slips as Global Surplus Prospects Outweigh Hormuz Risks - WSJ.

⏰ 2026-12-15 11:10: CNBC: Nvidia shares erase all gains since Jensen Huang returned as CEO.

⏰ 2026-12-15 11:05: Investing.com: U.K. lenders slide as FCA abandons motor finance scheme, drops legal defense.

⏰ 2026-12-15 11:02: Investing.com: Oracle cloud sales jump; PPI ahead; Bitcoin drops - what's moving markets.

⏰ 2026-12-15 10:58: CNBC: G20 meeting tests a U.S.-China relationship that looks likely to deteriorate further.

⏰ 2026-12-15 10:52: Google News (oil/geo): Oil prices edge higher on Middle East supply disruption fears - Anadolu Ajansı.

⏰ 2026-12-15 10:33: CNBC: Trump touts $500 billion India trade deal as 'one of the biggest ever.'

⏰ 2026-12-15 10:03: Google News (AI/semis): China's DeepSeek Releases AI Model Upgrade Trained on Nvidia, Huawei Chips - WSJ.

⏰ 2026-12-15 09:58: Google News (AI/semis): Nvidia Suspends China Shipments of AI Chips Amid Growing US Scrutiny - Modern Diplomacy.

⏰ 2026-12-15 09:26: CNBC: Treasury yields steady as traders brace for wholesale inflation data.

⏰ 2026-12-15 09:08: Google News (AI/semis): Asia stocks hit three-week low as Nvidia, Oracle add to AI worries - Reuters.

⏰ 2026-12-15 08:55: Google News (AI/semis): Nvidia Gives Amazon Up to a Year to Pay for AI Chips, Report Says - Bloomberg.

⏰ 2026-12-15 08:36: Google News (AI/semis): Morning Bid: Nvidia's China pullback clouds Oracle's AI cheer.

⏰ 2026-12-15 07:42: Google News (Fed/inflation): In Depth: Federal Reserve signals more rate hikes as inflation remains a concern - KOKI FOX 23.

⏰ 2026-12-15 07:26: CNBC: Nvidia halts China shipments of AI chips that comply with U.S. export rules, sources say.

⏰ 2026-12-15 07:09: Google News (Fed/inflation): Opinion - The White House puts Lisa Cook on trial - The Washington Post.

⏰ 2026-12-15 01:51: CNBC: Oracle beats on earnings and guidance as cloud revenue jumps 80%.

⏰ 2026-12-15 01:47: Google News (Fed/inflation): White House holds unusual hearing on charges against Federal Reserve Governor Lisa Cook - NPR.

⏰ 2026-12-15 01:29: CNBC: Trump Media shareholders approve merger with cash-strapped nuclear fusion company.

⏰ 2026-12-15 01:19: Google News (tariffs/Trump): Trump's False, Unsupported Claims About Interest Rates - FactCheck.org.

⏰ 2026-12-14 23:02: Google News (markets): U.S. Treasury Yield Spread Narrows to Two-Year Low on Prospect of More Fed Hikes - Yahoo Finance.

⏰ 2026-12-14 22:45: Google News (markets): Treasuries Rise as Gains Fade for US Stocks and Oil Prices - Bloomberg.

⏰ 2026-12-14 20:49: Google News (tariffs/Trump): White House holds hearing on Fed Governor Lisa Cook as Trump seeks to fire her - ABC News.

⏰ 2026-12-14 18:40: ECB press: ECB selects design for new euro banknotes.

⏰ 2026-12-14 17:00: ECB press: ECB adopts opinions on appointment of its future President and two Executive Board members.
