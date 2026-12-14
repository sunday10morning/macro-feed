---
id: "2026-12-14-LOG"
date: "2026-12-14"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.54
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: N/A
us10y_yield: 4.883 # бар 2026-12-11 (⏸)
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: N/A
move_index: N/A
sp500_futures: N/A
nasdaq_futures: 26461.0
dow_futures: N/A
eu50_index: N/A
gold_spot: 3730.2
wti_crude: N/A
btc_price: 47497.69
net_liquidity: N/A
total_assets: 43
directional_count: 0
supporting_count: 9
conflicted_count: 34
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-11]]"
raw: "[[2026-12-14-RAW]]"
week: "[[Macro Week 2026-W51]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-14 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-14 08:43:11 (Kiev), это ≈01:43 по Нью-Йорку. Фьючерсы `NQ=F` и `RTY=F` торгуются в ночной сессии Globex. `^N225` зафиксирован после закрытия Токио (выгрузка ≈15:43 JST), значение считается закрытием сессии.
> - ⏸ Последний бар не за 2026-12-14 (выходные и пятничная сессия): `^GDAXI` (DAX), `^FTSE` (UK100), `^TNX` (US10Y), `^TYX` (US30Y). Все эти цифры относятся к закрытию **пятницы 11.12**. В матрице у них стоит ⏸ в поле Price. Секторные ETF `XLK`, `XLF`, `XLE`, `XLU`, `XLV` тоже за 11.12.
> - Не котируются в дампе (failed 15): `ES=F`, `^STOXX50E`, `DX-Y.NYB`, `USDCHF=X`, `USDCAD=X`, `CL=F`, `BZ=F`, `NG=F`, `^VIX`, `^MOVE`, `^IRX`, `^FVX`, `XLI`, `ETH-USD`, спред 10Y−3M. Bybit ETHUSDT: ошибка соединения. Вообще отсутствуют в дампе: `YM=F`, `FRA40`, `HSI`, `ASX 200`, `USD/SEK`, `USD/NOK`, `USD/ZAR`, `USD/MXN`, `US02Y`, Bund, Gilt, JGB, OAT/Bund, Net Liquidity.
> - **Нефть недоступна.** Геополитические новости по Ормузскому проливу (мины, IRGC, 04:24) есть, а цены `WTI` и `Brent` нет. Защитный статус ☣️ Shock State по нефти не может быть оценён количественно, поэтому риск 0.0x (см. матрицу).
> - Календарь релизов в дампе не входит. Заголовок Reuters (06:45) «Asia stocks rally into rate decisions» не раскрывает, какие решения имеются в виду. Wait Event не применяется, но перед входом календарь нужно проверить вручную.
> - **Deribit: экспирация BTC и ETH сегодня, 2026-12-14, 10:00 Kiev** (через ≈1 ч 17 мин после выгрузки).
> - TGA на 2026-12-10, предыдущего значения в RAW нет. COT от 2026-12-08 (6 дней до даты лога).
> - Статус дампа: assets_failed 15, assets_stale 9, cot_markets 2, bybit_symbols 1, deribit_currencies 2, новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Понедельник **14 декабря 2026 года**, срез 08:43 Kiev (≈01:43 ET). Режим дня: **геополитический шок предложения при сохраняющемся risk-on в акциях**. Азия закрылась сильно вверх: `N225` +1.94% (58 683.56, High 59 053.59). Американские фьючерсы в ночной сессии держатся: `NQ=F` +0.53% (26 461.00), `RTY=F` +0.51% (2 659.80). `ES=F` и `YM=F` в дампе отсутствуют.

**Главное ограничение дня — энергетический канал не виден в ценах.** Лента содержит два сильных геополитических сюжета по Ормузскому проливу: IRGC заявляет о минировании пяти танкеров (The National, 04:24), а Trump говорит, что США могут перейти в «offensive» против Ирана («Finish it all up», CNBC, 06:25). Против этого идёт встречная новость о поставках: Iraq oil exports eye over 5m bpd (05:30). `CL=F` и `BZ=F` в дампе нет, поэтому реакцию нефти, `USD/NOK`, `USD/CAD` и газа оценить нельзя. Все нефтяные и энергетические активы остаются с 0.0x.

**Ставка и ФРС.** Повышение ставки выпущено 10.12 (Reuters, 00:21: «Fed unanimously raises rates; Treasury yields pull back»). Трамп публично критикует решение: «insane» (The Hill, 22:48 10.12), «hurting the US economy» (DW, 18:02 10.12). Рынок закладывает дальнейшее ужесточение: Goldman (11.12, 21:01) «Is the Bond Market Ready for More Rate Hikes?», Waller (11.12, 23:01) о ставках в 2027. Однако последние доходности (бары 11.12) снижались: `US10Y` 4.883% (−4.6 б.п.), `US30Y` 5.267% (−3.6 б.п.). Bloomberg (13.12, 22:00) фиксирует, что связь облигаций и акций «revived»: облигации перестают работать как хеджем при распродаже акций. Это важно для сценариев: при новом risk-off рост облигаций не обязательно поддержит золото или USD.

**Доходности (бары 11.12, ⏸):**
- `US10Y` 4.883% (−4.6 б.п., прошлое 4.929; High 4.909 / Low 4.853, позиция 54%). `US30Y` 5.267% (−3.6 б.п.; High 5.301 / Low 5.248, позиция 36%).
- Расчётно: 30Y−10Y 38.4 б.п. Спред 10Y−3M и 5Y/3M не считаются: `^IRX` и `^FVX` в дампе отсутствуют.
- Bund, Gilt, JGB, OAT/Bund — N/A. Японский заголовок (Japan Economy Watch, 02:49) «Why the Dramatic Drop In JGB Yields» говорит о резком падении японских доходностей, но котировки JGB нет.

**Доллар и FX.** `DXY` в дампе нет. Расчётная корзина пар (без SEK, NOK, ZAR, MXN, CAD, CHF) даёт около **−0.2%** в пользу евро, фунта, австралийского и новозеландского доллара. Единственная пара с ростом USD против мажоров — `USD/JPY` (+0.02%). Сильнейшие против USD: `NZD/USD` 0.5379 (+0.56%, High 0.5391 / Low 0.5372) и `AUD/USD` 0.6518 (+0.38%, High 0.6533 / Low 0.6509). Затем `EUR/USD` 1.0784 (+0.20%, High 1.0799 / Low 1.0779). `GBP/USD` 1.2912 (+0.03%). Самая слабая против USD — иена: `USD/JPY` 161.5900 (+0.02%, High 161.605 / Low 161.314), пара у верхней границы дня.
- Кроссы (расчётно): `EUR/GBP` ≈0.8352 (+0.17%) — евро сильнее фунта. `AUD/NZD` ≈1.2118 (−0.17%) — NZD сильнее AUD. Это отменяет вчерашнюю логику шорта NZD через кросс: NZD сейчас относительно сильнее.

**Сырьё и металлы.** `WTI`, `Brent`, `NatGas` — N/A (см. выше). `Gold` 3 730.20 (−0.36%, High 3 770.50 / Low 3 720.70, позиция 19% — у минимума). COT (08.12): нетто-лонг `XAU` 160 260 (+9 022). Золото не получает бида от слабого доллара и CNBC (07:07) пишет «Gold holds steady with inflation data in focus», но релиз инфляции в дампе не указан. `Silver` 43.28 (−0.03%, позиция 8%). `Gold/Silver` ≈86.19 (вчера ≈86.48): серебро чуть сильнее золота. `Copper` 5.4125 (+0.44%, High 5.5165 / Low 5.3785, позиция 25%): медь поддержана AUD (+0.38%).

**Акции вне США.** `N225` 58 683.56 (+1.94%, позиция 62%): импульс положительный, но без экспортной поддержки от иены. `DAX` (⏸ 11.12) 25 315.60 (−1.13%, закрытие у High дня 99%). `UK100` (⏸ 11.12) 10 790.90 (−0.79%, позиция 59%). `EU50` N/A. `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе нет.

**Сектора (бар 11.12, ⏸).** `XLE` 58.82 (−4.81%, худший), `XLU` 41.81 (−2.50%), `XLF` 54.31 (−0.66%), `XLV` 179.46 (−0.10%), `XLK` 156.07 (+1.21%). Пятничная распродажа шла через энергетику и коммунальные сектора, технология отскочила. `XLI` N/A.

**Крипта и опционы.** `BTC-USD` 47 497.69 (−0.22%, High 47 920.72 / Low 47 140.35, позиция 46%). Bybit BTCUSDT 47 512.70: OI −0.58%, L/S 2.04 (≈67% лонгов), funding +0.0042% (лонги платят). `Crypto Fear & Greed` = **6 (Extreme Fear)**, вчера 7. Deribit BTC, экспирация сегодня: Max Pain 47 000 (−1.0% от спота 47 476), Call wall 48 500 (+2.2%), Put wall 42 000 (−11.5%), P/C 0.79. ETH: Bybit недоступен, Yahoo не отдал котировку. По Deribit ETH: underlying 1 493, Max Pain 1 440 (−3.5%), Call wall 1 520 (+1.8%), Put wall 1 300 (−12.9%), P/C 0.59.

**Ликвидность.** TGA 805 541 млн $ на 2026-12-10. Предыдущего значения в RAW нет, динамика N/A. Net Liquidity N/A (FRED не входит в дамп).

**Политика и трейд.** Конгресс 11.12 проголосовал за резолюцию о прекращении войны с Ираном (CNBC, 15:20 11.12). Новый премьер Израиля — Eisenkot (CNBC, 16:28 11.12). Trump: сделка с Индией «very close» (CNBC, 08:27), встреча Trump и Xi во Флориде во вторник 15.12 (Investing, 08:22), пакт США–Вьетнам (Boeing, 05:13). Торговый фон позитивный, геополитический — противоречивый: Конгресс за деэскалацию, президент — за наступательную риторику.

**Технологический сектор.** Nvidia: CNBC (08:28) — аналитик Klay советует компании сократить guidance, чтобы дно в чипах могло сформироваться; Axios (11.12) ставит под сомнение роль Nvidia как «AI cash daddy». Nscale «scrambling for financing» (CNBC, 11.12). Операционные сбои: Microsoft outage (IndiGo отменил сотни рейсов, CNBC 05:17), Meta outage (Instagram, Facebook, WhatsApp, CNBC 08:41). Фьючерсы NQ при этом растут, то есть новостной фон негативный, а цена нет.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** DXY N/A, расчётная корзина ≈−0.2% (слабый USD) ──► **Сильнейшие против USD:** NZD/USD (+0.56%) и AUD/USD (+0.38%), далее EUR/USD (+0.20%) | **Самая слабая против USD:** JPY (`USD/JPY` +0.02%, иена не получает risk-on поддержки). Кросс `EUR/GBP` +0.17% и `AUD/NZD` −0.17%: относительная сила евро против фунта и NZD против AUD. Цепочка AUD/NZD ↓ + копер ↑ подтверждает спрос на сырьевой блок, но AUD стоит ниже NZD, поэтому приоритет по NZD, а не по AUD.
- **Equities Transmission:** `N225` +1.94% (Токио закрылся) ──► `NQ=F` +0.53%, `RTY=F` +0.51% (США в ночной сессии) — передача из Азии в США работает. Европа: `DAX` и `UK100` видны только за пятницу (11.12: −1.13% и −0.79%), `EU50` N/A, поэтому связь Азия→Европа на 14.12 не проверяется. Геополитический шок (мины в Ормузе) в ценах фьючерсов не закладывается, что видно по росту NQ.
- **Divergence Alerts:**
  1. **Ормузский шок против роста NQ:** новости о минировании танкеров и «offensive» Trump (04:24, 06:25), а `NQ=F` +0.53%. Нефть не котируется, поэтому рассинхрон не измерить. Нужна проверка `CL=F` до открытия США.
  2. **Золото против слабого USD:** корзина пар ≈−0.2%, `DXY` правило «DXY ↑ + Gold ↑» не применимо, а `Gold` −0.36% при `VIX` N/A. Золото не получает ожидаемого бида от слабого доллара и поддержки COT (лонги +9 022).
  3. **Иена против риск-аппетита:** `N225` +1.94%, а `USD/JPY` +0.02%. По схеме «иенные кроссы» (§6.5) рост Nikkei при слабой иене должен был бы подтверждаться, но аппетит идёт через внутренний рынок, а не через кэрри. Это ослабляет NK225 и USD/JPY.
  4. **Новости Nvidia против NQ:** guidance-дебаты (08:28) и отчёты о «AI stocks under pressure» (05:25) при `NQ=F` +0.53%. Рассинхрон между новостным фоном и фьючерсами, фьючерсы пока игнорируют новости.
  5. **BTC против NQ:** `BTC-USD` −0.22% при `NQ=F` +0.53%: крипта отстаёт. `Crypto F&G` = 6 при funding +0.0042% и L/S 2.04: перекос в лонгах при страхе.
  6. **Опционная стена BTC:** Max Pain 47 000 ниже спота 47 476, а Call wall 48 500 выше. Экспирация сегодня создаёт притяжение к 47 000 и сопротивление у 48 500.
  7. **Облигации и акции:** Bloomberg (13.12) отмечает возврат корреляции облигаций и акций. При падении акций облигации могут не расти, и хеджевый эффект пропадёт.

---

### 🚥 Daily Signal Matrix (38+ Assets)

> Обозначения: ⏸ в поле Price — последний бар за 11.12 (`DAX`, `UK100`, `US10Y`, `US30Y`). ☣️ Shock State: геополитический шок предложения по нефти (мины в Ормузском проливе, IRGC 04:24; «offensive» Trump 06:25). Для `WTI`, `Brent`, `NatGas` правило Quarter (0.25x) на 24 ч применяется при появлении котировки. Пока котировки нет, риск 0.0x.
> Итог: 🟢 Directional — 0; 🟡 Supporting — 9; 🔴 Conflicted — 34 (из них 26 без котировки в дампе, 8 с котировкой и сигналом ниже порога). Шкала: Bull Score % = (5 + Σ T1–T4) / 10; Conf = max(Bull, Bear).

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `ES=F` в дампе (Yahoo и Stooq не отдали данные). Косвенно: `NQ=F` +0.53%, `RTY=F` +0.51%, `N225` +1.94%. Для ES сигнал не считается. |
| **NQ=F** | Bullish | 0.58 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 26461.00 | +0.53% (High 26537.00 / Low 26329.25), 63% диапазона. `N225` +1.94% и азиатский ралли (Reuters 06:45) поддерживают. Негатив: guidance-дебаты по Nvidia (08:28), сбои Microsoft и Meta. Ормузский шок не закладывается в фьючерсы, поэтому Half. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Bullish | 0.57 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 2659.80 | +0.51% (High 2662.40 / Low 2652.40), 74%. Идёт за NQ. Ставочный сегмент без свежих доходностей (бар 11.12). Диапазон всего 10 п., сигнал слабый. |
| **EU50** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `^STOXX50E` в дампе. Косвенно: `DAX` и `UK100` за 11.12 (−1.13%, −0.79%). |
| **DAX** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 25315.60 ⏸ (11.12) | Бар 11.12: −1.13% (prev 25 605.05), High 25 317.92 / Low 24 890.77, закрытие у High дня (99%). Свежих цен 14.12 нет. Энергоимпортная уязвимость (Ормуз) не оценивается без нефти. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. OAT/Bund N/A. |
| **UK100** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10790.90 ⏸ (11.12) | Бар 11.12: −0.79%, High 10 877.40 / Low 10 665.60, позиция 59%. Слабее `DAX` на 0.34 п.п. Gilt и BoE в дампе нет. |
| **NK225** | Bullish | 0.58 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 58683.56 | +1.94% (High 59 053.59 / Low 58 075.44), 62%. Закрытие Токио. Иена не слабеет (`USD/JPY` +0.02%), экспортной поддержки нет. Аппетит к риску и азиатский ралли тянут индекс. Резкое падение JGB-доходностей — без котировки, проверить. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. Косвенно: ралли Азии (Reuters 06:45). Правило HSI ↑ + NZD/AUD ↓ не проверяется. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` (ASX 200) в дампе. |
| **DXY** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `DX-Y.NYB` в дампе. Расчётная корзина пар ≈−0.2% (EUR +0.20%, GBP +0.03%, JPY −0.02%, AUD +0.38%, NZD +0.56%). Не используется как сигнал. |
| **EUR/USD** | Bullish | 0.57 | 🟡 Supporting | Half (0.5x) | Long on Dip | Short (−82 516, +12 578 к неделе, данные 08.12) | 1.0784 | +0.20% (High 1.0799 / Low 1.0779), 25% — у Low. Кросс `EUR/GBP` +0.17%: евро сильнее фунта. Шорты COT сокращаются (+12 578), идёт short covering. Цена у минимума дня, поэтому сигнал умеренный. |
| **GBP/USD** | Bearish | 0.55 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 1.2912 | +0.03% (High 1.2935 / Low 1.2906), 21% — у Low. Фунт слабее евро (`EUR/GBP` +0.17%). Доллар слабый, но фунт не растёт вместе с ним. Gilt и BoE в дампе нет. |
| **USD/JPY** | Bullish | 0.59 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 161.5900 | +0.02% (High 161.605 / Low 161.314), 95% — у High. Единственная пара с ростом USD против мажоров. Падение JGB-доходностей (02:49) и risk-on сужают дифференциал против USD. Риск: нет данных о валютных интервенциях, поэтому риск вне модели. |
| **USD/CHF** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USDCHF=X` в дампе. |
| **AUD/USD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.6518 | +0.38% (High 0.6533 / Low 0.6509), 38%. Медь +0.44% поддерживает AUD, но `AUD/NZD` −0.17%: AUD слабее NZD. Драйверы разнонаправлены, сигнал 0.50 (конфликт). RBA и PBoC в дампе нет. |
| **NZD/USD** | Bullish | 0.55 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 0.5379 | +0.56% (High 0.5391 / Low 0.5372), 37%. Сильнейшая валюта G10 против USD. Кросс `AUD/NZD` −0.17% подтверждает относительную силу NZD. Fonterra и RBNZ в дампе нет. Сигнал на грани порога. |
| **USD/CAD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USDCAD=X` в дампе. Связь с `WTI` (N/A) не проверяется. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A (расчёт ≈0.8352, +0.17%) | Нет котировки `EUR/GBP` в дампе. Расчёт EUR/USD ÷ GBP/USD. Используется только как валидатор кросса. |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A (расчёт ≈1.2118, −0.17%) | Нет котировки `AUD/NZD` в дампе. Расчёт AUD/USD ÷ NZD/USD. Используется только как валидатор кросса. |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. Riksbank не проверяем. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. Норвежский канал (нефть ↓ → USD/NOK ↑) не проверяется. Ормузский шок требует котировки. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе. `^IRX` (3M) и `^FVX` (5Y) тоже N/A. |
| **US10Y** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 4.883% ⏸ (11.12) | Бар 11.12: −4.6 б.п. (High 4.909 / Low 4.853), позиция 54%. Данных 14.12 нет. Спред 10Y−3M не считается (3M N/A). Движение 11.12 — бегство в защитные активы, а не монетарный сигнал. |
| **US30Y** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.267% ⏸ (11.12) | Бар 11.12: −3.6 б.п. (High 5.301 / Low 5.248), позиция 36%. 30Y−10Y ≈38.4 б.п. Направления нет. Bloomberg (13.12): облигации и акции снова коррелируют. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. Заголовок «Dramatic Drop In JGB Yields» (02:49) без цифр, поэтому не используется как сигнал. |
| **Gold** | Bullish | 0.55 | 🟡 Supporting | Half (0.5x) | Long on Dip | Long (160 260, +9 022, данные 08.12) | 3730.20 | −0.36% (High 3770.50 / Low 3720.70), 19% — у Low. Слабый USD (корзина ≈−0.2%) и COT-лонги (+9 022) поддерживают. Цена падает — рассинхрон. Инфляционный фон без релиза в дампе. |
| **Silver** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 43.2800 | −0.03% (High 44.3350 / Low 43.1850), 8% — у Low. `Gold/Silver` ≈86.19 (вчера ≈86.48): серебро чуть сильнее золота. Rio Tinto–Franco-Nevada streaming (08:28) — корпоративный фактор. |
| **Copper** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 5.4125 | +0.44% (High 5.5165 / Low 5.3785), 25%. AUD +0.38% подтверждает спрос на сырьё. Китай (PBoC) в дампе нет. Сигнал 0.53 ниже порога. |
| **WTI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `CL=F` в дампе. ☣️ Shock: мины в Ормузе (04:24), «offensive» Trump (06:25). При появлении котировки Quarter (0.25x) на 24 ч. Контрсигнал: Iraq exports >5m bpd (05:30). |
| **Brent** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `BZ=F` в дампе. ☣️ Shock: та же логика, что у WTI. |
| **NatGas** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `NG=F` в дампе. Ормузский шок прямо влияет на газ через сжиженный поток, но цены нет. |
| **VIX** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `^VIX` в дампе. Косвенно: `Crypto F&G` = 6 (страх). |
| **MOVE Index** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `^MOVE` в дампе. |
| **Crypto Fear & Greed** | Neutral (contrarian) | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 6 (Extreme Fear) | Вчера 7, сегодня 6: страх чуть глубже. Контрарный сигнал не подтверждён ценой (BTC −0.22%). Перекос лонгов на Bybit (L/S 2.04) не согласуется с экстремальным страхом. |
| **BTC-USD** | Bearish | 0.56 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 47497.69 | −0.22% (High 47920.72 / Low 47140.35), 46%. Отстаёт от NQ (+0.53%). Bybit: OI −0.58%, L/S 2.04 (≈67% лонгов), funding +0.0042%. Deribit экспирация сегодня 10:00 Kiev: Max Pain 47 000 (−1.0%), Call wall 48 500 (+2.2%), Put wall 42 000 (−11.5%), P/C 0.79. |
| **ETH** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `ETH-USD` в дампе, Bybit ETHUSDT — ошибка соединения. Deribit ETH экспирация сегодня: underlying 1 493, Max Pain 1 440 (−3.5%), P/C 0.59. Это не котировка, сигнал не считается. |
| **ETH/BTC** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки ETH, расчёт невозможен. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

> Зелёных (🟢 Directional) сетапов сегодня нет: `directional_count` = 0. Разбор дан по четырём сильнейшим 🟡: `USD/JPY` (0.59), `NK225` (0.58), `NQ=F` (0.58) и `EUR/USD` (0.57). Все сетапы — Half Risk (0.5x). Цены входа и стопы считаются по High/Low/Prev Close, а не по круглым числам.

#### 🟡 USD/JPY — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.3 / [T2] +0.3 / [T3] N/A / [T4] +0.3 -> 59% (59% Bullish)`
- **1. Rates & Monetary Driver:** Резкое падение японских доходностей (Japan Economy Watch, 02:49) при `US10Y` 4.883% (11.12, −4.6 б.п.) не сужает дифференциал в пользу иены. Поскольку `JGB` без котировки, эффект оценён качественно. Ужесточение ФРС (10.12) и «insane»-риторика Trump поддерживают разрыв ставок. T1 +0.3.
- **2. Cross & Intermarket:** `EUR/USD` +0.20%, `GBP/USD` +0.03%, `NZD/USD` +0.56%: USD в среднем слабее мажоров, но `USD/JPY` растёт (+0.02%). Иена отстаёт от корзины, это относительная слабость JPY. Азиатский ралли (`N225` +1.94%) при слабой иене — это carry-аппетит, а не отток. T2 +0.3.
- **3. Commodities & Net Liquidity:** Геополитическая нефть (мины в Ормузе) для Японии как импортёра дорожает, что ослабляет иену через торговый баланс. Прямой котировки `WTI` нет, поэтому пункт не включён в T-оценку. Net Liquidity N/A. TGA 805 541 млн $ (10.12), динамики нет.
- **4. COT & Sentiment:** COT по JPY в дампе отсутствует (T3 N/A). `Crypto F&G` = 6 показывает страх на крипте, но это не валютный сигнал. Нет данных о позиционировании по иене.
- **5. Execution Plan (Half Risk 0.5x):** Вход на откате в зону **161.31–161.36** (у Low дня 161.314). Стоп **161.25**: закрытие ниже — отмена. Цели: **161.605** (High дня), затем **161.896** (High + 1× диапазон 0.291, расчётно). Тесный диапазон: риск на сделку ограничен 0.08. Риск: иена может отыграть Ормузский и японский фон; данных о валютных интервенциях в дампе нет.

#### 🟡 NK225 — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] 0.0 / [T2] +0.5 / [T3] N/A / [T4] +0.3 -> 58% (58% Bullish)`
- **1. Rates & Monetary Driver:** Падение JGB-доходностей (02:49) — это фон, но без цифр T1 = 0.0. Японский Central Bank в дампе не упомянут. Решения, которые имеются в виду в заголовке «Asia stocks rally into rate decisions» (06:45), не идентифицированы.
- **2. Cross & Intermarket:** `NQ=F` +0.53%, `RTY=F` +0.51%: Азия→США работает. `USD/JPY` +0.02%: экспортного импульса нет, но и отток не виден. Европа (`DAX` −1.13% за 11.12) не подтверждает азиатский ралли. T2 +0.5.
- **3. Commodities & Net Liquidity:** Нефть N/A. Ормузский шок увеличивает издержки японских импортёров (негатив), но ралли Nikkei при этом сильнее. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по Nikkei и JPY в дампе нет. `Crypto F&G` = 6 и `VIX` N/A: глобальный страх не подтверждён. Закрытие у High дня 62% позиции, перекупленности нет. T4 +0.3.
- **5. Execution Plan (Half Risk 0.5x):** Вход на откате в зону **58 100–58 200** (у Low дня 58 075.44). Стоп **58 040**: закрытие ниже Low — отмена. Цели: **59 053.6** (High дня), затем **59 543** (High + 0.5× диапазона 978, расчётно). Риск: если Ормузский шок начнёт реально отражаться в нефти, японский импорт ударит по Nikkei.

#### 🟡 NQ=F — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] 0.0 / [T2] +0.6 / [T3] N/A / [T4] +0.2 -> 58% (58% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` 4.883% (11.12, −4.6 б.п.). Ставка ФРС повышена 10.12, рынок закладывает дальнейший рост (Goldman 11.12). Фьючерсы NQ сейчас не получают прямого сигнала по ставкам, поэтому T1 = 0.0. Риск: Trump и Fed-конфликт (The Hill, 10.12).
- **2. Cross & Intermarket:** `N225` +1.94%, `RTY=F` +0.51%: Азия и малые компании растут вместе с NQ. `XLK` 11.12 +1.21% (cash, за пятницу): технология отскочила. `ES=F` N/A. T2 +0.6.
- **3. Commodities & Net Liquidity:** Нефть N/A. Ормузский шок — риск для фьючерсов через ставки (рост инфляционных ожиданий). Net Liquidity N/A. `Gold` −0.36% не даёт сигнала. T3 N/A.
- **4. COT & Sentiment:** COT по NQ в дампе N/A. Негатив в новостях: Nvidia guidance-дебаты (08:28), «AI stocks under pressure» (05:25), сбои Microsoft и Meta. Фьючерсы растут, значит, фонд пока не отыгрывает негатив. T4 +0.2: позиция 63% диапазона, выше середины.
- **5. Execution Plan (Half Risk 0.5x):** Вход на откате в зону **26 360–26 400** (нижняя треть диапазона, Low 26 329.25). Стоп **26 300**: закрытие ниже — отмена. Цели: **26 537** (High дня), затем **26 641** (High + 0.5× диапазона 207.75, расчётно). Главный риск: новости о Nvidia или нефтяной шок откроют рынок ниже Low.

#### 🟡 EUR/USD — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] +0.4 / [T3] +0.3 / [T4] -0.2 -> 57% (57% Bullish)`
- **1. Rates & Monetary Driver:** Снижение `US10Y` (−4.6 б.п.) и слабость USD (корзина ≈−0.2%) уменьшают давление на евро. Bund в дампе нет, спред US-DE не посчитать. Eurozone yields на минимуме недели (WSJ 11.12) — это поддержка евро через дисконт. T1 +0.2.
- **2. Cross & Intermarket:** `EUR/GBP` +0.17% (≈0.8352): евро сильнее фунта, фунт слабее USD на 0.03%. Евро в USD растёт (+0.20%), относительная сила евро подтверждена. T2 +0.4.
- **3. Commodities & Net Liquidity:** Нефть N/A. Для еврозоны Ормузский шок — энергоимпорт (негатив), но котировки нет, поэтому не учтён. Net Liquidity N/A. `Gold` −0.36%. T3 учитывает COT.
- **4. COT & Sentiment:** `EUR` нетто-шорт **−82 516** (08.12), шорты сократились на **+12 578**. Это short covering, он поддерживает евро. T3 +0.3. Позиция у Low дня (25%) — T4 −0.2, технически слабо.
- **5. Execution Plan (Half Risk 0.5x):** Вход на откате в зону **1.0779–1.0783** (у Low дня 1.0779). Стоп **1.0772**: закрытие ниже — отмена. Цели: **1.0799** (High дня), затем **1.0809** (High + 0.5× диапазона 0.0020, расчётно). Инвалидация: `GBP/USD` падает быстрее, чем `EUR/USD` (кросс `EUR/GBP` разворачивается вниз). Риск: Ормузский шок и энергоимпорт еврозоны.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-14 08:43:11 Kiev. ⏸ `^GDAXI`, `^FTSE`, `^TNX`, `^TYX`, секторные ETF — бар 11.12. Сбоев активов: 15. Устаревших: 9. Новостей: 60.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) | N/A | N/A | N/A | N/A |
| US05Y (`^FVX`) | N/A | N/A | N/A | N/A |
| **US10Y** (`^TNX`, ⏸ 11.12) | **4.883%** | **−4.6** | 4.909 | 4.853 |
| **US30Y** (`^TYX`, ⏸ 11.12) | **5.267%** | **−3.6** | 5.301 | 5.248 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** N/A (3M отсутствует). **30Y−10Y** (расчётно): 38.4 б.п. **OAT/Bund:** N/A.
- **TGA (Treasury DTS, closing):** 805 541 млн $ на 2026-12-10. Предыдущего значения в RAW нет, динамика N/A. **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| DXY (`DX-Y.NYB`) | N/A | N/A | N/A | N/A |
| **EUR/USD** | **1.0784** | +0.20% | 1.0799 | 1.0779 |
| **GBP/USD** | **1.2912** | +0.03% | 1.2935 | 1.2906 |
| **USD/JPY** | **161.5900** | +0.02% | 161.6050 | 161.3140 |
| USD/CHF | N/A | N/A | N/A | N/A |
| **AUD/USD** | **0.6518** | +0.38% | 0.6533 | 0.6509 |
| **NZD/USD** | **0.5379** | +0.56% | 0.5391 | 0.5372 |
| USD/CAD | N/A | N/A | N/A | N/A |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8352 | ≈+0.17% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2118 | ≈−0.17% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

- **Корзина пар (расчёт без SEK, NOK, ZAR, MXN, CAD, CHF):** ≈−0.2% (среднее по EUR, GBP, JPY, AUD, NZD). `DXY` не получен, корзина не сигнал.

**CFTC COT (non-commercial net, отчёт от 2026-12-08, 6 дней до даты лога):**
- **XAU:** нетто-лонг **160 260** (+9 022 за неделю): лонги растут.
- **EUR:** нетто-шорт **−82 516** (+12 578 за неделю): шорты сокращаются.
- Остальные рынки в дамп не входят (N/A).

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | N/A | N/A | N/A | N/A |
| **NQ=F** | **26461.00** | +0.53% | 26537.00 | 26329.25 |
| **RTY=F** | **2659.80** | +0.51% | 2662.40 | 2652.40 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX (`^GDAXI`, ⏸ 11.12) | 25315.60 | −1.13% | 25317.92 | 24890.77 |
| EU50 (`^STOXX50E`) | N/A | N/A | N/A | N/A |
| UK100 (`^FTSE`, ⏸ 11.12) | 10790.90 | −0.79% | 10877.40 | 10665.60 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| **Nikkei 225** (`^N225`, закрытие Токио 14.12) | **58683.56** | +1.94% | 59053.59 | 58075.44 |

| Сектор (⏸ бар 11.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 156.07 | +1.21% | 157.31 | 153.46 |
| XLF (Financials) | 54.31 | −0.66% | 54.90 | 54.29 |
| XLE (Energy) | 58.82 | −4.81% | 59.75 | 58.75 |
| XLU (Utilities) | 41.81 | −2.50% | 43.20 | 41.78 |
| XLI (Industrials) | N/A | N/A | N/A | N/A |
| XLV (Health Care) | 179.46 | −0.10% | 181.64 | 179.40 |

- **Ротация (11.12):** худший сектор — `XLE` (−4.81%). `XLU` (−2.50%) тоже упал, поэтому защитной ротации в коммунальных не видно. `XLK` отскочил (+1.21%).

**Volatility, Metals & Energy:**
- **VIX:** N/A. **MOVE:** N/A.
- **Gold (GC=F):** 3730.20 (−0.36%; High 3770.50 / Low 3720.70; вчера 3743.70; объём 24 402). **Silver (SI=F):** 43.28 (−0.03%; High 44.335 / Low 43.185; вчера 43.292; объём 6 830). **Gold/Silver:** ≈86.19 (вчера ≈86.48). **Copper (HG=F):** 5.4125 (+0.44%; High 5.5165 / Low 5.3785; вчера 5.389; объём 7 340).
- **WTI (CL=F), Brent (BZ=F), NatGas (NG=F):** N/A. Ормузский шок (мины, 04:24) не может быть оценён количественно.

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 47 497.69 (−0.22%; High 47 920.72 / Low 47 140.35; вчера 47 602.06; объём 16 625 943 552 $). **ETH-USD:** N/A. **ETH/BTC:** N/A.
- **Crypto Fear & Greed:** **6 — Extreme Fear** (вчера 7).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 47 512.70 | +0.0042% (≈+4.6% годовых, расчётно) | 72 798 | 3 459 | −0.58% | 2.04 (≈67% лонгов, расчётно) | 3 776.89 (≈7.9% цены) |
| ETHUSDT | N/A (ошибка соединения) | N/A | N/A | N/A | N/A | N/A | N/A |

| Deribit (экспирация 2026-12-14, 10:00 Kiev) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 47 476 | 48 500 (+2.2%) | 42 000 (−11.5%) | 47 000 (−1.0%) | 0.79 | 469 360 |
| ETH | 1 493 | 1 520 (+1.8%) | 1 300 (−12.9%) | 1 440 (−3.5%) | 0.59 | 1 757 305 |

- **Интерпретация:** Max Pain BTC 47 000 находится ниже спота (1.0%), поэтому к экспирации сегодня возможно притяжение к 47 000. Call wall 48 500 — сопротивление у спота +2.2%. Put wall 42 000 далеко. P/C 0.79 умеренно медвежий. ETH: P/C 0.59 (перекос в колл), Max Pain 1 440 ниже спота 1 493 — тот же вектор притяжения. Bybit BTC L/S 2.04 при funding +0.0042%: лонги платят, перекос в лонгах при экстремальном страхе.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1 (нефть и геополитика):** Новости о минировании танкеров (04:24) и «offensive» Trump (06:25) при `NQ=F` +0.53%. Котировки нефти нет, рассинхрон не измерен, но фьючерсы игнорируют шок.
- **Divergence #2 (золото и слабый USD):** `Gold` −0.36% при корзине пар ≈−0.2%. Правило «DXY ↑ + Gold ↑» не срабатывает. Золото отстаёт от слабого доллара, поддержка COT лонгов не проявилась в цене.
- **Divergence #3 (иена и риск-аппетит):** `N225` +1.94% при `USD/JPY` +0.02%. Иена не ослабевает вместе с рискованными активами. Признака оттока капитала из иены при этом нет.
- **Divergence #4 (новости по Nvidia и NQ):** Guidance-дебаты (08:28), «AI stocks under pressure» (05:25) против `NQ=F` +0.53%. Фьючерсы не закладывают AI-негатив.
- **Divergence #5 (BTC и NQ):** `BTC-USD` −0.22% при `NQ=F` +0.53%: крипта отстаёт. `Crypto F&G` = 6 при L/S 2.04 и funding +0.0042%: перекос в лонгах при страхе.
- **Divergence #6 (Pacific и медь):** `Copper` +0.44% при `AUD/USD` +0.38%: медь подтверждена AUD. `AUD/NZD` −0.17% — NZD сильнее AUD, поэтому приоритет у NZD.
- **Divergence #7 (золото и серебро):** `Silver` −0.03% при `Gold` −0.36%: `Gold/Silver` упал с ≈86.48 до ≈86.19. Серебро относительно сильнее, это слабый сигнал промышленного спроса.
- **Divergence #8 (облигации и акции):** Bloomberg (13.12) отмечает возврат корреляции облигаций и акций. Бары 11.12 показывают, что доходности и акции упали вместе (`US10Y` −4.6 б.п. при `XLU` −2.50% и `XLE` −4.81%). Классического flight-to-quality нет, потому что золото и VIX не подтверждают.
- **Divergence #9 (BTC-опционы):** Max Pain 47 000 ниже спота и Call wall 48 500 выше: экспирация сегодня даёт притяжение вниз. Опционный сигнал направлен против цены NQ (вверх).
- **Divergence #10 (данные по нефти и валюте):** Норвежская и канадская валюты (`USD/NOK`, `USD/CAD`) без котировок. Проверить связь с нефтью невозможно, поэтому правило «Oil ↑ + USD/NOK ↓» не оценивается.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** NQ, RTY, NK225, EUR/USD, GBP/USD, USD/JPY, AUD/USD, NZD/USD, Gold, Silver, Copper, BTC-USD, ^TNX и ^TYX (бар 11.12), DAX и FTSE (бар 11.12), секторные ETF XLK, XLF, XLE, XLU, XLV (бар 11.12), Bybit BTCUSDT, Deribit BTC и ETH, Fear & Greed, TGA (10.12), COT (XAU, EUR, 08.12), 60 новостей.
- **Нет в RAW (N/A):** ES=F, YM=F, EU50, FRA40, HSI, ASX 200, DXY, USD/CHF, USD/CAD, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, 3M, 5Y, спред 10Y−3M, Bund, Gilt, JGB, OAT/Bund, WTI, Brent, NatGas, VIX, MOVE, XLI, ETH-USD, ETH/BTC, Bybit ETHUSDT, Net Liquidity, предыдущее значение TGA, календарь релизов, COT по остальным рынкам.
- **Расчётно (не котировки):** EUR/GBP ≈0.8352, AUD/NZD ≈1.2118, Gold/Silver ≈86.19, корзина пар ≈−0.2%, 30Y−10Y 38.4 б.п., BTC ATR14 ≈7.9%, Bybit BTC L/S 2.04 → ≈67% лонгов, funding → ≈4.6% годовых.
- **Качество данных:**
  - Фьючерсы NQ и RTY — ночная сессия Globex (≈01:43 ET). `N225` — закрытие Токио 14.12. Значения FX и крипты — текущие, на момент выгрузки.
  - ⏸ бары: `DAX`, `FTSE`, `US10Y`, `US30Y`, секторные ETF — 11.12. Их цены не отражают 14.12 и не используются как текущий сигнал, только как контекст.
  - Аномалий в расчёте процентов не найдено: Change % сверены с Last и Prev.
  - Deribit BTC и ETH экспирируются сегодня в 10:00 Kiev. Опционные уровни актуальны на момент выгрузки.
  - Ошибки источников: Bybit ETHUSDT (RemoteDisconnected), Yahoo не отдал ряд тикеров (см. секцию «Внимание» в RAW).
  - COT от 08.12 (6 дней). TGA от 10.12, без предыдущего значения.
  - Решение ФРС 10.12 подтверждено заголовками (Reuters, Time, The Hill). Величина и точное время в RAW не указаны.
- **Скоринг T3 (COT)** использован только у `EUR/USD` (+0.3) и у `Gold` (через COT-лонги, +0.5). Данные 08.12. У остальных активов T3 N/A.
- **`confidence_avg` 0.54** рассчитан по 17 активам с котировкой (без 26 N/A).

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** Pending
- **Move %:** Pending

⏰ 2026-12-14 08:41: CNBC: Meta outage disrupts Instagram, Facebook and WhatsApp.

⏰ 2026-12-14 08:31: Investing.com: Taiwan says US military exchanges form 'cornerstone' of regional peace.

⏰ 2026-12-14 08:28: CNBC: Nvidia should do the chip sector a favor and cut its guidance, Klay's Aadil Ebrahim says.

⏰ 2026-12-14 08:28: Investing.com: Rio Tinto signs $2.75B silver streaming deal with Franco-Nevada.

⏰ 2026-12-14 08:28: Investing.com: Jefferies downgrades Michelin stock rating, cuts price target to EUR34.

⏰ 2026-12-14 08:27: CNBC: Trump says India-U.S. deal is 'very close' after Modi's Canada, EU trade wins.

⏰ 2026-12-14 08:24: Investing.com: Instagram, Whatsapp, other Meta products down for thousands of US users, Downdetector shows.

⏰ 2026-12-14 08:22: Investing.com: Trump and Xi to meet in Florida on Tuesday as trade tensions persist.

⏰ 2026-12-14 08:15: Investing.com: Luckin Coffee stock gets Buy rating, $45.40 target from HSBC.

⏰ 2026-12-14 07:07: Google News (Fed/inflation): Gold holds steady with inflation data in focus - CNBC.

⏰ 2026-12-14 06:45: Google News (AI/semis): Asia stocks rally into rate decisions, Nvidia test - Reuters.

⏰ 2026-12-14 06:25: CNBC: 'Finish it all up': Trump says U.S. could go on the 'offensive' against Iran.

⏰ 2026-12-14 05:39: CNBC: Microsoft president warns lack of public trust could hold back AI innovation.

⏰ 2026-12-14 05:30: Google News (oil/geo): Iraq oil exports eye over 5m bpd - Oil & Gas Middle East.

⏰ 2026-12-14 05:25: Google News (AI/semis): AI Stocks Under Pressure: Where Do Markets Go From Here? - Seeking Alpha.

⏰ 2026-12-14 05:17: CNBC: India's largest airline cancels hundreds of flights amid global Microsoft outage.

⏰ 2026-12-14 05:13: CNBC: Boeing unveils order for up to 20 jets on the eve of U.S.-Vietnam trade pact.

⏰ 2026-12-14 05:10: Google News (AI/semis): Nvidia Stock Watchlist for AI Infrastructure Beyond the Sell Off - Yahoo Finance.

⏰ 2026-12-14 05:05: Google News (markets): Are Bonds Regaining Their Role As A Buffer Against Stock Market Swings? - Seeking Alpha.

⏰ 2026-12-14 04:24: Google News (oil/geo): Middle East latest: Iran's IRGC claims five tankers hit by naval mines in Strait of Hormuz - The National.

⏰ 2026-12-14 02:49: Google News (AI/semis): Why the Dramatic Drop In JGB Yields: AI, Stocks, And International Factors - Japan Economy Watch.

⏰ 2026-12-14 02:38: Google News (AI/semis): Lawmakers Push a Novel High-Tech Fix to Keep Nvidia's AI Chips Out of China - Inc.com.

⏰ 2026-12-14 01:00: CNBC: South Korea's president tells CNBC now may be the 'cheapest time' to buy the country's stocks (материал от 13.12).

⏰ 2026-12-13 22:00: Google News (markets): Treasury Bond Market's Revived Connection With Stocks Puts AI in Focus - Bloomberg.

⏰ 2026-12-13 19:00: WSJ: The One-Millisecond Test Designed to Keep Nvidia AI Chips Out of China.

⏰ 2026-12-12 14:22: Google News (oil/geo): Exclusive: Turkey agrees to sell Russian S-400s to Indonesia in bid to secure US F-35s - Middle East Eye.

⏰ 2026-12-11 23:40: Google News (markets): Treasury Yields Bounce Back Up as Stocks Recover - WSJ.

⏰ 2026-12-11 23:01: Google News (Fed/inflation): The Federal Reserve's Christopher Waller on where interest rates are headed in 2027 - Atlantic Council.

⏰ 2026-12-11 21:01: Google News (markets): Is the Bond Market Ready for More Rate Hikes? - Goldman Sachs.

⏰ 2026-12-11 15:20: CNBC: U.S. House advances resolution to halt Iran war as government shutdown looms.

⏰ 2026-12-11 16:28: CNBC: Who is Gadi Eisenkot, Israel's new prime minister?

⏰ 2026-12-11 12:40: Google News (markets): Treasury yields slide as investors seek shelter from stock sell-off - CNBC.

⏰ 2026-12-11 11:58: Google News (markets): US Stock Futures Fall as AI Financing Concerns Deepen, Treasury Yields Decline and Oil Prices Slide - Yahoo Finance.

⏰ 2026-12-11 11:58: Google News (AI/semis): Nscale financing — CNBC: Nvidia-backed Nscale signed $100 billion in AI deals. Now it's scrambling for financing.

⏰ 2026-12-11 06:35: Google News (Fed/inflation): Fed raises rates again and plans for more - The New York Times (по заголовку RAW, время ориентировочное).

⏰ 2026-12-10 22:48: Google News (tariffs/Trump): Trump blames Fed's 'INSANE' rates policy for stock market slide - The Hill.

⏰ 2026-12-10 18:45: Fed press: Agencies issue final rules to modernize the regulatory capital framework and maintain the strength of the banking system.

⏰ 2026-12-10 18:02: Google News (tariffs/Trump): Trump says the Fed is hurting the US economy after it raises rates and signals more hikes - DW.com.

⏰ 2026-12-10 04:50: Google News (tariffs/Trump): Fed Raises Interest Rates Despite Trump's Call for a Cut - Time Magazine.

⏰ 2026-12-10 00:21: Google News (markets): VIEW Fed unanimously raises rates; Treasury yields pull back - Reuters.
