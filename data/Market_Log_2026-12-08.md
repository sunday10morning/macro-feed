---
id: "2026-12-08-LOG"
date: "2026-12-08"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.56
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 104.779
us10y_yield: 5.004
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 22.34
move_index: 94.25
sp500_futures: 7254.5
nasdaq_futures: 26641.5
dow_futures: N/A
eu50_index: 6219.47
gold_spot: 3811.6
wti_crude: 82.27
btc_price: 47844.3
net_liquidity: N/A
total_assets: 43
directional_count: 0
supporting_count: 11
conflicted_count: 32
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-07]]"
raw: "[[2026-12-08-RAW]]"
week: "[[Macro Week 2026-W50]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-08 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-08 13:28:55 (Kiev), это ≈06:28 по Нью-Йорку, до открытия кэш-сессии США. Значения Last по фьючерсам, FX и крипте текущие, а не итоговые закрытия.
> - ⏸ Последние бары `^MOVE`, `^IRX` (3M), `^FVX` (5Y), `^TNX` (10Y), `^TYX` (30Y), спред 10Y−3M и секторные ETF (`XLK`, `XLF`, `XLE`, `XLU`, `XLI`, `XLV`) датированы **2026-12-07** (вчерашняя сессия). Все цифры по ним в логе относятся к 07.12. В матрице у `US10Y`, `US30Y` и `MOVE` стоит ⏸.
> - Не входят в дамп: YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity (FRED), календарь событий. `EUR/GBP` и `AUD/NZD` посчитаны расчётно из мажоров.
> - Дата решения ФРС и отчёта Nvidia в RAW явно не указана. Заголовки 12:30 («Futures Rise Before the Fed Meeting») и 13:06 («Fed in focus») связывают FOMC с сегодняшним днём. Заголовок Nasdaq (06:35) называет 9 декабря днём Nvidia. Подтверждения в RAW нет.
> - TGA на 2026-12-04, предыдущего значения в RAW нет. COT от 2026-12-01 (7 дней до даты лога).
> - Deribit: ближайшая экспирация BTC и ETH — **2026-12-09** (завтра).
> - Brent: объём 6 125 против 43 317 у WTI, низкая достоверность объёмного сигнала.
> - ETH-USD: Last 1 461.38 выше High 1 460.77, High, вероятно, не обновлён на момент выгрузки.
> - DXY не согласуется с парами EUR/USD, USD/JPY и AUD/USD (см. Data Completeness Note).
> - Статус дампа: assets_failed 0, assets_stale 12, новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Рынок на **8 декабря 2026 года** (срез 13:28 Kiev, до открытия кэш-сессии США) находится в режиме **«отскок после технологической распродажи, решение ФРС впереди»**. Вчерашняя сессия США была слабой: Nvidia и AI-акции тянули индексы вниз, Tesla потеряла около 10% (заголовок 09:00 Kiev), переговоры Tesla и SpaceX о слиянии сорвались (CNBC 01:36). Сегодня фьючерсы отыгрывают часть падения: `NQ=F` 26641.50 (+0.57%, High 26742.50, Low 26411.75), `ES=F` 7254.50 (+0.32%), `RTY=F` 2732.80 (+0.14%). `VIX` снижается на −3.96% до 22.34. Заголовок Investing в 13:06: «Wall St futures edge up as AI firms recover; Fed in focus». Отскок пока умеренный и не подтверждён объёмом кэш-сессии.

**Ставка и ФРС.** Главный макро-фактор дня — ожидание повышения ставки. AP (07:01): «Fed interest rate hike anticipated with inflation remaining stubbornly persistent». EL PAÍS (11:46): «Fed expected to raise rates while Trump insists on lowering them». CNBC (22:42, 07.12): «The Fed's looming interest rate increase is the easy part». Одновременно Трамп требует снижения ставки (WPBF 02:53, National News Desk 23:07). WSJ (11:20) пишет, что Warsh с трудом продаёт своё видение ФРС, а Bloomberg (12:31) обсуждает «интригующую» идею Fed-Treasury. Точной даты и времени решения в RAW нет, поэтому ⏸ Wait Event формально не присвоен. Если время подтвердится в ближайшие часы, все ставочные и индексные сетапы переходят в ⏸ (0.0x до релиза). Сейчас все ставочные позиции ограничены Half.

**Доходности** (бары 07.12, ⏸):
- `3M` 4.232% (+1.4 б.п.), `5Y` 4.837% (−2.2 б.п., High 4.860 / Low 4.830), `US10Y` 5.004% (−1.8 б.п., High 5.028 / Low 4.996), `US30Y` 5.366% (−1.2 б.п., High 5.389 / Low 5.362).
- Спред 10Y−3M сузился до **77.2 б.п.** (−3.2 б.п., накануне 80.4). Короткий конец растёт вместе с ожиданием ставки, belly и длинный конец снижаются. Кривая уплощается.
- `VIX` 22.34 (−3.96%, High 22.60 / Low 21.87): страх снижается, но остаётся на повышенном уровне до решения ФРС. `MOVE` 94.25 (+4.22% на баре 07.12, High и Low совпадают с закрытием): вчера облигационная волатильность росла вместе с VIX, сегодня VIX падает, а облигационный рынок в RAW этого не подтверждает.

**Доллар и FX.** `DXY` 104.779 (+0.13%, High 104.852 / Low 104.610) формально растёт, но пары не подтверждают:
- Сильнейшие против USD: `NZD/USD` 0.5404 (+0.47%, High 0.5413 / Low 0.5395) и `EUR/USD` 1.0855 (+0.31%, около Low 1.0851). `EUR/GBP` ≈0.8349 (+0.19%): евро сильнее фунта.
- Слабее всех против USD: `AUD/USD` 0.6580 (−0.10%) и `USD/JPY` 160.575 (−0.10%, иена укрепилась). `GBP/USD` 1.3001 (+0.12%) растёт.
- `USD/CAD` 1.4253 (+0.16%) и `USD/CHF` 0.8546 (+0.12%) растут: доллар укрепляется против CAD и CHF.
- `AUD/NZD` ≈1.2175 (−0.58%, накануне ≈1.2246): AUD слабее NZD.
- Для корзины DXY (евро около 58%, иена около 14%) падение EUR/USD и USD/JPY дало бы около −0.2%. Рост DXY на +0.13% расходится с парами, поэтому DXY в этом логе используется только как уровень, а не как подтверждение.

**Сырьё.** `WTI` 82.27 (+0.83%, High 82.65, Last ≈79% диапазона) и `Brent` 90.42 (+0.59%). Спред Brent−WTI сузился до **8.15 $** (накануне 8.30). Новости противоречивы: WSJ (10:16) «Oil Prices Slip as Supply-Surplus Concerns Outweigh Middle East Shipping Risks» против танкерных атак, о которых писали 07.12. Металлы отыгрывают вчерашнее: `Gold` 3811.60 (+0.71%, High 3820.90), `Silver` 45.77 (+2.55%, High 46.225), `Copper` 5.6225 (+2.81%, High 5.661). `Gold/Silver` ≈83.3 (накануне ≈84.8): серебро и медь опережают золото, что указывает на промышленный спрос и аппетит к риску. `NatGas` 3.620 (+4.11%) растёт без драйверов в RAW.

**Акции вне США.** Европа смешанная: `EU50` 6219.47 (+0.50%, High 6246.34 / Low 6211.57), `DAX` 25811.92 (+0.05%, Last у Low, ≈9% диапазона), `UK100` 10974.27 (−0.02%). `EU50` опережает `DAX`, но рост в условиях дорогой нефти противоречит классическому сценарию для импортёров. `Nikkei 225` 60012.33 (+0.65%, Last = High сессии, Low 58608.70) — сильнейший индекс дня, подтянутый US-фьючерсами и отскоком техсектора. `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе отсутствуют.

**Сектора (⏸ бар 07.12).** `XLK` 157.23 (−2.23%), `XLI` 166.91 (−2.19%), `XLE` 62.49 (−0.67%), `XLU` 44.16 (−0.56%), `XLF` 56.25 (−0.35%), `XLV` 185.34 (−0.02%). Вчерашний спад сосредоточен в технологиях и промышленности.

**Крипта.** `BTC-USD` 47844.30 (+0.93%, High 47939.36 / Low 46555.21, Last ≈93% диапазона), `ETH-USD` 1461.38 (+1.34%), `ETH/BTC` ≈0.03054 (+0.40%). **Crypto Fear & Greed = 7 (Extreme Fear)**, вчера 6: страх сохраняется даже при росте цен. Bybit: funding положительный (BTC +0.0049%, ETH +0.0038%), L/S 2.39 и 2.97 (≈70% и ≈75% лонгов). OI BTC +0.29%, но OI ETH −2.40%: рост ETH идёт на закрытии шортов, а не на новых лонгах. Deribit (экспирация 09.12): `BTC` Max Pain 45 500 ниже спота (−4.9%), Call wall 50 000 (+4.5%), Put wall 43 000 (−10.1%).

**Ликвидность.** TGA 871 712 млн $ на 04.12, предыдущего значения в RAW нет, динамику оценить нельзя. Net Liquidity N/A. Фон по ставкам передаёт короткая ставка (3M) и доходности, поэтому T1 по USD опирается только на них.

**Прочие новости дня:** Трамп угрожает вывести войска из-за рубежа и сократить помощь Украине, если правительство уйдёт в shutdown (CNBC 12:10). Пять руководителей штатов просят отложить вход Anthropic в индекс из-за волатильности SpaceX (Investing 13:07). Трамп получил до 104 млн $ потерь по акциям, связанным с Nvidia, до того как помог вернуть Дженсена Хуанга (CNBC 13:00). Ближневосточный фон: ISW Iran Update, пакистанские удары по Афганистану после атаки на шахту Barrick (Investing 13:06). ECB: интервью Лейна для Le Monde (09:30) без сигнала по ставке.

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` +0.13% (Conflicted, проверка данных) ──► **Weakest FX against USD:** `AUD/USD` (−0.10%), подтверждён расчётным `AUD/NZD` ↓ (−0.58%) и `USD/JPY` (−0.10%, иена укрепилась). **Strongest FX:** `NZD/USD` (+0.47%) и `EUR/USD` (+0.31%), подтверждены кроссами `AUD/NZD` ↓ и `EUR/GBP` ↑ (+0.19%). `NZD` сильнее `AUD` по всем кроссам, это приоритетный лонг в товарном блоке.
- **Equities Transmission:** `NQ=F` +0.57% и `ES=F` +0.32% ──► `Nikkei` +0.65% (High сессии) ──► `DAX` +0.05% (у Low). `EU50` +0.50% опережает DAX, но Oil ↑ ограничивает европейские индексы. `RTY=F` +0.14% слабее `NQ`: отскок носит технологический характер.
- **Divergence Alerts:** (1) `DXY` +0.13% при `EUR/USD` +0.31% и `USD/JPY` −0.10%: внутренняя несогласованность FX-блока. (2) `Gold` +0.71% при `DXY` ↑: правило «DXY ↑ + Gold ↑» сработало. (3) `WTI` +0.83% и `EU50` +0.50%: правило «Oil ↑ + EU50 ↑» сработало. (4) `Copper` +2.81% и `Silver` +2.55% при `AUD/USD` −0.10%: сырьевой импульс не подтверждён AUD. (5) `ETH` +1.34% при `OI ETH` −2.40%: short covering, не новые лонги. (6) `VIX` −3.96% при вчерашнем росте `MOVE` (+4.22%, ⏸ 07.12): облигационный рынок не подтверждает risk-on.

---

### 🚥 Daily Signal Matrix (38+ Assets)

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bullish | 0.60 | 🟡 Supporting | Half | Long on Strength | N/A | 7254.50 | +0.32% (High 7273.25 / Low 7212.25), Last ≈69% диапазона. Отскок `NQ` (+0.57%) и падение `VIX` (−3.96%) поддерживают. Ожидание повышения ФРС (AP 07:01) ограничивает. `RTY` +0.14%. |
| **NQ=F** | Bullish | 0.65 | 🟡 Supporting | Half | Long on Dip | N/A | 26641.50 | +0.57% (High 26742.50 / Low 26411.75), ≈70% диапазона. Отскок после вчерашней распродажи Nvidia и Tesla (−10%). Дата отчёта Nvidia (09.12 по заголовку) не подтверждена, поэтому Half. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 2732.80 | +0.14% (High 2740.10 / Low 2720.80), ≈62% диапазона. Малые компании чувствительны к ставке ФРС, направления нет. |
| **EU50** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 6219.47 | +0.50% (High 6246.34 / Low 6211.57), ≈23%. Правило «Oil ↑ + EU50 ↑» сработало. Валютный фактор не компенсирует: `EUR/USD` растёт, а не слабеет. Статус понижен до Conflicted. |
| **DAX** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 25811.92 | +0.05% (High 25984.54 / Low 25793.88), у Low (≈9%). Oil ↑ при росте DAX — правило Oil ↑ + GER40 ↑, статус понижен до Conflicted. Локально: Mercedes соглашается на сверхурочную работу без доплаты (07.12). |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. OAT/Bund N/A. |
| **UK100** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10974.27 | −0.02% (High 11025.61 / Low 10964.08), ≈17%. Brent поддерживает энергосектор, но `EUR/GBP` ↑ (+0.19%) ослабляет фунт против евро. Gilt нет. |
| **NK225** | Bullish | 0.64 | 🟡 Supporting | Half | Long on Strength | N/A | 60012.33 | +0.65% (Last = High, Low 58608.70). Отскок US-фьючерсов и техсектора. Иена укрепилась (`USD/JPY` −0.10%), это давит на экспортёров. BoJ и JGB в дампе нет. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. Правило HSI ↑ + NZD/AUD ↓ не проверяется. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` в дампе. |
| **DXY** | Bullish | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 104.7790 | +0.13% (High 104.852 / Low 104.610), ≈70% диапазона. Драйверы разделены: ожидание повышения ФРС против давления Трампа на снижение ставки. Расхождение с парами. Правило [v7.4-A]: Conf 55–58% при равных драйверах → Conflicted. |
| **EUR/USD** | Bullish | 0.62 | 🟡 Supporting | Half | Long on Dip | Short (−95 094, сокращается +27 810) | 1.0855 | +0.31% (High 1.0879 / Low 1.0851), ≈14% у Low. `EUR/GBP` ↑ (+0.19%) подтверждает. Шорты COT сокращаются (данные 01.12). Ожидание повышения ФРС тормозит. |
| **GBP/USD** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.3001 | +0.12% (High 1.3010 / Low 1.2980), ≈70%. Слабее евро (`EUR/GBP` ↑). BoE и Gilt в дампе нет. |
| **USD/JPY** | Bullish | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 160.5750 | −0.10% (High 160.630 / Low 160.142), ≈89% у High. Рост `NK225` к High тянет пару вверх, падение 10Y (⏸ 07.12) — вниз. Конфликт драйверов. JGB и BoJ нет. |
| **USD/CHF** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8546 | +0.12% (High 0.8557 / Low 0.8514), ≈74%. Защитного спроса нет (`VIX` −3.96%). SNB в дампе нет. |
| **AUD/USD** | Bearish | 0.57 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.6580 | −0.10% (High 0.6586 / Low 0.6554), ≈81% у High. Расчётный `AUD/NZD` ≈1.2175 (−0.58%): AUD слабее NZD. `Copper` +2.81% поддерживает AUD. Драйверы разделены, Conflicted. RBA и PBoC нет. |
| **NZD/USD** | Bullish | 0.61 | 🟡 Supporting | Half | Long Priority | N/A | 0.5404 | +0.47% (High 0.5413 / Low 0.5395), ≈50%. NZD сильнее AUD (`AUD/NZD` −0.58%). RBNZ и Fonterra нет в дампе, поэтому Half. |
| **USD/CAD** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.4253 | +0.16% (High 1.4271 / Low 1.4236), ≈49%. `WTI` +0.83% должен давить USD/CAD, но пара растёт: расхождение. Занятость Канады в дампе нет. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `EUR/GBP` в дампе (расчётно EUR/USD ÷ GBP/USD ≈ 0.8349, ≈+0.19%). |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AUD/NZD` в дампе (расчётно AUD/USD ÷ NZD/USD ≈ 1.2175, ≈−0.58%). |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. Riksbank не проверяем. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. Связь с `WTI`/`Brent` не проверяется. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть 3M 4.232% и 5Y 4.837%, ⏸ 07.12). |
| **US10Y** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.004% ⏸ | −1.8 б.п. (бар 07.12; High 5.028 / Low 4.996), ≈25% диапазона. 3M +1.4 б.п. (ожидание ставки) против 5Y −2.2 б.п. Направления нет. Bund нет, спред US-DE не посчитать. |
| **US30Y** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.366% ⏸ | −1.2 б.п. (бар 07.12; High 5.389 / Low 5.362). 30Y−5Y 52.9 б.п. (+1.0 б.п. к накануне). Направления нет. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bullish | 0.56 | 🔴 Conflicted | No Trade (0.0x) | Range | Long (151 238, −6 111) | 3811.60 | +0.71% (High 3820.90 / Low 3786.60), ≈73%. `DXY` ↑ при Gold ↑: правило «DXY ↑ + Gold ↑» запрещает шорт золота. Ожидание ставки (реальные ставки) тянет вниз, поэтому Conflicted. COT от 01.12. |
| **Silver** | Bullish | 0.62 | 🟡 Supporting | Half | Long on Dip | N/A | 45.77 | +2.55% (High 46.225 / Low 45.21), ≈55%. Gold/Silver ≈83.3 (накануне ≈84.8): серебро опережает золото. `Copper` +2.81% подтверждает промышленный спрос. Диапазон ≈2.2%, поэтому Half. |
| **Copper** | Bullish | 0.60 | 🟡 Supporting | Half | Long Priority | N/A | 5.6225 | +2.81% (High 5.661 / Low 5.5595), ≈62%. `Silver` +2.55% подтверждает. `AUD/USD` −0.10% не подтверждает, поэтому Half. |
| **WTI** | Bullish | 0.58 | 🟡 Supporting | Half | Long on Dip | N/A | 82.27 | +0.83% (High 82.65 / Low 80.80), ≈79% у High. Новости противоречивы: WSJ (10:16) про избыток предложения против танкерных атак (07.12). Half. |
| **Brent** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 90.42 | +0.59% (High 90.87 / Low 89.16), ≈74%. Brent−WTI сузился до 8.15 (накануне 8.30): Brent относительно слабее. Объём 6 125 против 43 317 у WTI. |
| **NatGas** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 3.620 | +4.11% (High 3.642 / Low 3.498), ≈85%. Драйверов в RAW нет. Импульс без объяснения, поэтому Conflicted. |
| **VIX** | Bearish (vol) | 0.56 | 🟡 Supporting | Half | Vol Fade | N/A | 22.34 | −3.96% (High 22.60 / Low 21.87), ≈64%. Вчера 23.26. Risk-on, но до решения ФРС волатильность не должна падать полностью. |
| **MOVE Index** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 94.25 ⏸ | +4.22% (бар 07.12; High 94.97 / Low 94.25, Last у Low). Вчерашний рост MOVE при сегодняшнем падении VIX: облигации не подтверждают risk-on. |
| **Crypto Fear & Greed** | Neutral (contrarian) | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 7 (Extreme Fear) | Индекс вырос с 6 до 7. Страх сохраняется при росте BTC и ETH. Контрарный сигнал не подтверждён, поэтому Conflicted. |
| **BTC-USD** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 47844.30 | +0.93% (High 47939.36 / Low 46555.21), ≈93%. Max Pain Deribit 45 500 (−4.9%) тянет вниз к экспирации 09.12, Call wall 50 000 (+4.5%) сопротивление. Bybit L/S 2.39 (≈70% лонгов), funding +0.0049%. Конфликт. |
| **ETH** | Bullish | 0.62 | 🟡 Supporting | Half | Long on Dip | N/A | 1461.38 | +1.34% (High 1460.77 / Low 1424.39), Last у High (High не обновлён). OI −2.40%: рост на закрытии шортов. Bybit L/S 2.97 (≈75% лонгов), funding +0.0038%: переполнение лонгов ограничивает до Half. |
| **ETH/BTC** | Bullish | 0.58 | 🟡 Supporting | Half | Long Priority | N/A | 0.03054 | +0.40% (расчёт ETH-USD ÷ BTC-USD, накануне ≈0.03042). ETH опережает BTC, но OI ETH падает: альт-спрос без новых лонгов. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

> Зелёных (🟢) сетапов нет: ни один актив не достиг порога 70%. Разбор дан по пяти сильнейшим 🟡 Supporting.

#### 🟡 NK225 — Supporting (Long on Strength, Half Risk)
- **Bull Bear Score:** `[T1] +0.1 / [T2] +0.9 / [T3] N/A / [T4] +0.4 -> 64% (64% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` −1.8 б.п. и `US30Y` −1.2 б.п. (бары 07.12, ⏸) снижают дисконтную ставку для технологического блока, который дает Nikkei основной вес. Но `USD/JPY` −0.10% до 160.575 означает укрепление иены, а это давит на экспортёров. Поэтому T1 не выше +0.1. Нового сигнала BoJ в дампе нет (JGB N/A).
- **2. Cross & Intermarket:** `NQ=F` +0.57%, `ES=F` +0.32%, `RTY=F` +0.14%: отскок американских фьючерсов после вчерашней распродажи AI-акций. `Nikkei` на High сессии (60012.33) после гэпа от Prev Close 59623.36. Иенный минус учтён в T2 (+0.9, а не выше). `EU50` +0.50% подтверждает общий risk-on, `DAX` +0.05% слабее.
- **3. Commodities & Net Liquidity:** `WTI` +0.83% и `Brent` +0.59% повышают издержки для японского импортёра, но рост нефти умеренный. Spread Brent−WTI сузился до 8.15 $. Net Liquidity N/A. TGA 871 712 млн $ на 04.12, предыдущего значения нет.
- **4. COT & Sentiment:** COT по JPY и Nikkei в дампе нет (T3 N/A). `VIX` −3.96% до 22.34 снижает страх и поддерживает аппетит к риску. `Nikkei` на High сессии подтверждает моментум.
- **5. Execution Plan:** Покупка отката в зону 59623.36 (Prev Close) – 59310.5 (середина High/Low). Стоп 58575.9 (ниже Low 58608.70). Цели: 60012.33 (High), затем 60714.1 (High + 0.5 диапазона 1403.63, расчётно). Отмена при закрытии ниже 59310.5. Risk Half (0.5x). Если FOMC подтвердится сегодня и время близко, вход только после релиза.

#### 🟡 NQ=F — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] +0.9 / [T3] N/A / [T4] +0.4 -> 65% (65% Bullish)`
- **1. Rates & Monetary Driver:** `3M` +1.4 б.п. до 4.232% закладывает повышение ставки (AP 07:01, CNBC 22:42 за 07.12). Это давит на дюрацию технологий. Снижение `US10Y` (−1.8 б.п., ⏸ 07.12) до 5.004% частично компенсирует давление. Требование Трампа о снижении ставки добавляет политический риск для ФРС. T1 +0.2 ограничен.
- **2. Cross & Intermarket:** `NQ=F` +0.57% сильнее `ES=F` +0.32% и `RTY=F` +0.14%, то есть отскок носит технологический характер. `Nikkei` +0.65% и `EU50` +0.50% подтверждают risk-on. `VIX` −3.96% до 22.34. Заголовок «Wall St futures edge up as AI firms recover» (13:06) подтверждает. Но Tesla потеряла около 10% вчера, а слияние Tesla–SpaceX сорвалось (CNBC 01:36).
- **3. Commodities & Net Liquidity:** `WTI` +0.83% повышает инфляционные ожидания и давит на дюрацию. `Gold` +0.71% и `Silver` +2.55% показывают, что защитный спрос есть, но он не конфликтует с risk-on. Net Liquidity N/A. TGA 871 712 млн $ на 04.12.
- **4. COT & Sentiment:** COT по NQ в дампе отсутствует (T3 N/A). Крипто-сентимент (F&G 7, Bybit L/S 2.39) показывает переполненные лонги при страхе. Для NQ это сигнал осторожности. Дата отчёта Nvidia (09.12 по заголовку Nasdaq 06:35) не подтверждена, поэтому перед событием не наращивать.
- **5. Execution Plan:** Покупка отката в зону 26577.1 (середина High/Low) – 26490.75 (Prev Close). Стоп 26395.8 (ниже Low 26411.75). Цели: 26742.5 (High), затем 26907.9 (High + 0.5 диапазона 330.75, расчётно). Отмена при закрытии ниже 26490.75. Risk Half (0.5x). При подтверждении FOMC или Nvidia в ближайшие часы перевести в ⏸ Wait Event (0.0x до релиза).

#### 🟡 EUR/USD — Supporting (Long on Dip, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] +0.5 / [T3] +0.4 / [T4] +0.1 -> 62% (62% Bullish)`
- **1. Rates & Monetary Driver:** `US10Y` −1.8 б.п. (⏸ 07.12) слегка ослабляет доллар. Ожидание повышения ФРС (AP, Reuters) поддерживает USD и ограничивает T1 значением +0.2. ЕЦБ: интервью Лейна (Le Monde, 09:30) без сигнала по ставке. Bund в дампе отсутствует, спред US-DE не посчитать.
- **2. Cross & Intermarket:** `EUR/GBP` ≈0.8349 (+0.19%): евро сильнее фунта, это подтверждает силу евро. `GBP/USD` +0.12% слабее `EUR/USD` +0.31%. `DXY` +0.13% противоречит парам, поэтому T2 ограничен +0.5. `DAX` +0.05% и `EU50` +0.50% слабо поддерживают евро.
- **3. Commodities & Net Liquidity:** `Brent` +0.59% повышает издержки еврозоны, но `Brent−WTI` сужается. Net Liquidity N/A. `Gold` +0.71% не даёт однозначного сигнала против USD.
- **4. COT & Sentiment:** COT EUR от 01.12: нетто-шорт −95 094, сокращён на +27 810 за неделю. Шорты закрываются, это потенциал сквиза. Данные старше недели, поэтому T3 +0.4, а не выше.
- **5. Execution Plan:** Покупка отката в зону 1.0822 (Prev Close) – 1.0837 (середина Low и Prev Close). Стоп 1.0808 (ниже Prev Close). Цель 1.0879 (High), затем 1.0893 (High + 0.5 диапазона 0.0028, расчётно). Альтернатива: покупка пробоя 1.0879 со стопом 1.0865 (середина дня). Отмена при закрытии ниже 1.0822. Risk Half (0.5x). Перед входом проверить DXY (расхождение источников).

#### 🟡 NZD/USD — Supporting (Long Priority, Half Risk)
- **Bull Bear Score:** `[T1] +0.1 / [T2] +0.8 / [T3] N/A / [T4] +0.2 -> 61% (61% Bullish)`
- **1. Rates & Monetary Driver:** RBNZ в дампе отсутствует. Снижение `US10Y` (⏸ 07.12) и умеренный рост `3M` дают нейтральный фон. T1 +0.1 без внутреннего драйвера со стороны NZ.
- **2. Cross & Intermarket:** `AUD/NZD` ≈1.2175 (−0.58%): NZD сильнее AUD. `NZD/USD` +0.47% против `AUD/USD` −0.10% — NZD лидирует в Pacific-блоке. Медь +2.81% не подтянула AUD, это ключевое расхождение в пользу NZD против AUD. T2 +0.8.
- **3. Commodities & Net Liquidity:** `Copper` +2.81%, `Silver` +2.55%, `WTI` +0.83% дают позитивный сырьевой фон, но AUD его не отыграл. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по NZD в дампе отсутствует (T3 N/A). `VIX` −3.96% поддерживает аппетит к риску, который благоприятен для NZD. Риск: если AUD догонит медь, `AUD/NZD` развернётся вверх.
- **5. Execution Plan:** Покупка от зоны Low 0.5395 – 0.5404 (середина дня). Стоп 0.5378 (Prev Close). Цель 0.5413 (High), затем 0.5431 (High + диапазон 0.0018, расчётно). Отмена при закрытии ниже 0.5378. Risk Half (0.5x).

#### 🟡 Copper (HG=F) — Supporting (Long Priority, Half Risk)
- **Bull Bear Score:** `[T1] 0.0 / [T2] +0.6 / [T3] N/A / [T4] +0.4 -> 60% (60% Bullish)`
- **1. Rates & Monetary Driver:** `3M` +1.4 б.п. (ожидание ставки) повышает реальные ставки и давит на металлы. `US10Y` −1.8 б.п. (⏸ 07.12) компенсирует. Итог нейтральный, T1 0.0.
- **2. Cross & Intermarket:** `Silver` +2.55% и `Gold/Silver` ≈83.3 (накануне ≈84.8): промышленная часть спроса на серебро усиливается, это подтверждает медь. `AUD/USD` −0.10% не подтверждает сырьевой импульс. T2 +0.6 с учётом этого расхождения.
- **3. Commodities & Net Liquidity:** `WTI` +0.83% и `Brent` +0.59% поддерживают издержки и инфляционные ожидания. Net Liquidity N/A. TGA 871 712 млн $ на 04.12.
- **4. COT & Sentiment:** COT по меди в дампе отсутствует (T3 N/A). `VIX` −3.96% снижает страх, это поддерживает циклические металлы. Крипто F&G 7 не релевантен для меди.
- **5. Execution Plan:** Покупка отката в зону 5.5595 (Low) – 5.6103 (середина High/Low). Стоп 5.5428 (ниже Low 5.5595). Цели: 5.661 (High), затем 5.7625 (High + диапазон 0.1015, расчётно). Отмена при закрытии ниже 5.5428. Risk Half (0.5x).

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-08 13:28:55 Kiev. ⏸ `^MOVE`, `^IRX`, `^FVX`, `^TNX`, `^TYX`, спред 10Y−3M и секторные ETF — бары за 2026-12-07. Новостей: 60 позиций RSS. Сбоев активов: 0. Устаревших: 12.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) ⏸ | 4.232% | +1.4 | 4.237 | 4.218 |
| US05Y (`^FVX`) ⏸ | 4.837% | −2.2 | 4.860 | 4.830 |
| **US10Y** (`^TNX`) ⏸ | **5.004%** | −1.8 | 5.028 | 4.996 |
| **US30Y** (`^TYX`) ⏸ | **5.366%** | −1.2 | 5.389 | 5.362 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** 77.2 б.п. (−3.2 б.п.; накануне 80.4), ⏸ бар 07.12. Расчётно: 10Y−5Y = 16.7 б.п. (накануне 16.3, +0.4), 30Y−10Y = 36.2 б.п. (накануне 35.6, +0.6), 5Y−3M = 60.5 б.п. (накануне 64.1, −3.6), 30Y−5Y = 52.9 б.п. (накануне 51.9, +1.0). **OAT/Bund:** N/A. Короткий конец растёт, belly и длинный конец снижаются: кривая уплощается.
- **TGA (Treasury DTS, closing):** 871 712 млн $ на 2026-12-04. Предыдущего значения в RAW нет, динамика N/A. **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** | 104.7790 | +0.13% | 104.8520 | 104.6100 |
| EUR/USD | 1.0855 | +0.31% | 1.0879 | 1.0851 |
| GBP/USD | 1.3001 | +0.12% | 1.3010 | 1.2980 |
| USD/JPY | 160.5750 | −0.10% | 160.6300 | 160.1420 |
| USD/CHF | 0.8546 | +0.12% | 0.8557 | 0.8514 |
| AUD/USD | 0.6580 | −0.10% | 0.6586 | 0.6554 |
| NZD/USD | 0.5404 | +0.47% | 0.5413 | 0.5395 |
| USD/CAD | 1.4253 | +0.16% | 1.4271 | 1.4236 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8349 | ≈+0.19% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2175 | ≈−0.58% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

**CFTC COT (non-commercial net, отчёт от 2026-12-01):**
- **XAU:** нетто-лонг **151 238** (−6 111 за неделю): лонги сокращаются.
- **EUR:** нетто-шорт **−95 094** (+27 810 за неделю): шорты сокращаются.
- Остальные рынки в дамп не входят (N/A). Данные старше даты лога на 7 дней.

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7254.50 | +0.32% | 7273.25 | 7212.25 |
| NQ=F | 26641.50 | +0.57% | 26742.50 | 26411.75 |
| RTY=F | 2732.80 | +0.14% | 2740.10 | 2720.80 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX | 25811.92 | +0.05% | 25984.54 | 25793.88 |
| EU50 | 6219.47 | +0.50% | 6246.34 | 6211.57 |
| UK100 | 10974.27 | −0.02% | 11025.61 | 10964.08 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| Nikkei 225 | 60012.33 | +0.65% | 60012.33 | 58608.70 |

| Сектор ⏸ (бар 07.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 157.23 | −2.23% | 158.45 | 156.12 |
| XLF (Financials) | 56.25 | −0.35% | 56.92 | 56.20 |
| XLE (Energy) | 62.49 | −0.67% | 63.64 | 62.45 |
| XLU (Utilities) | 44.16 | −0.56% | 44.46 | 43.93 |
| XLI (Industrials) | 166.91 | −2.19% | 169.02 | 166.44 |
| XLV (Health Care) | 185.34 | −0.02% | 186.54 | 184.57 |

- **Ротация (07.12):** `XLK` −2.23% и `XLI` −2.19% — основные потери, `XLV` −0.02% и `XLU` −0.56% держатся лучше. Сегодня фьючерсы отыгрывают часть падения: `NQ=F` +0.57% сильнее `ES=F` +0.32% и `RTY=F` +0.14%.

**Volatility, Metals & Energy:**
- **VIX:** 22.34 (−3.96%; High 22.60 / Low 21.87; Prev 23.26). **MOVE:** 94.25 (+4.22%, ⏸ бар 07.12; High 94.97 / Low 94.25; Prev 90.43).
- **Gold (GC=F):** 3811.60 (+0.71%; High 3820.90 / Low 3786.60; Prev 3784.80; объём 36 731). **Silver (SI=F):** 45.77 (+2.55%; High 46.225 / Low 45.21; Prev 44.634). **Gold/Silver ratio:** ≈83.3 (накануне ≈84.8). **Copper (HG=F):** 5.6225 (+2.81%; High 5.661 / Low 5.5595; Prev 5.469).
- **WTI (CL=F):** 82.27 (+0.83%; High 82.65 / Low 80.80; Prev 81.59; объём 43 317). **Brent (BZ=F):** 90.42 (+0.59%; High 90.87 / Low 89.16; Prev 89.89; объём 6 125). **Brent−WTI:** 8.15 $ (накануне 8.30 $). **NatGas (NG=F):** 3.620 (+4.11%; High 3.642 / Low 3.498; Prev 3.477).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 47 844.30 (+0.93%; High 47 939.36 / Low 46 555.21; Prev 47 403.43). **ETH-USD:** 1 461.38 (+1.34%; High 1 460.77 / Low 1 424.39; Prev 1 442.10). **ETH/BTC:** ≈0.03054 (накануне ≈0.03042, +0.40%).
- **Crypto Fear & Greed:** **7 — Extreme Fear** (вчера 6).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 47 847.30 | +0.0049% (≈5.4% годовых, расчётно) | 69 702 | 3 335 | +0.29% | 2.39 (≈70% лонгов) | 3 878.66 (≈8.1% цены) |
| ETHUSDT | 1 461.49 | +0.0038% (≈4.2% годовых, расчётно) | 734 530 | 1 074 | −2.40% | 2.97 (≈75% лонгов) | 112.41 (≈7.7% цены) |

| Deribit (экспирация 2026-12-09) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 47 831 | 50 000 (+4.5%) | 43 000 (−10.1%) | 45 500 (−4.9%) | 0.78 | 469 081 |
| ETH | 1 460 | 1 560 (+6.8%) | 1 240 (−15.1%) | 1 440 (−1.4%) | 0.58 | 1 758 238 |

- **Интерпретация:** BTC на Bybit (47 847.30) выше Max Pain 45 500, но Max Pain ниже спота на 4.9%. До экспирации 09.12 это тянет цену вниз, а Call wall 50 000 (+4.5%) работает как сопротивление. Put wall 43 000 далеко. P/C 0.78 — умеренно защитная структура. ETH (1 461.49) выше Max Pain 1 440 (−1.4%), Call wall 1 560 (+6.8%) — сопротивление. Put wall 1 240 далеко. P/C 0.58 — перекос в call. Положительный funding и L/S 2.39 / 2.97 при F&G 7 означают переполненные лонги при страхе. ETH OI падает, рост идёт на закрытии шортов.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1 (FX-блок):** `DXY` +0.13% при `EUR/USD` +0.31%, `USD/JPY` −0.10% и `AUD/USD` −0.10%. Расчётный DXY по парам ≈−0.2%. Расхождение ≈0.3 п.п. Проверить источник `DXY` перед входами по USD.
- **Divergence #2 (золото):** `Gold` +0.71% при `DXY` +0.13%: правило «DXY ↑ + Gold ↑» сработало. Шорт XAU запрещён, несмотря на бычий доллар.
- **Divergence #3 (нефть и Европа):** `WTI` +0.83%, `Brent` +0.59% при `EU50` +0.50% и `DAX` +0.05%: правило «Oil ↑ + GER40/EU50 ↑» сработало. Валютный фактор не компенсирует (`EUR/USD` растёт), поэтому европейские индексы понижены до 🔴 Conflicted.
- **Divergence #4 (ставки и NQ):** `US10Y` −1.8 б.п. (⏸ 07.12) и `NQ` +0.57%. Правило «US10Y ↑ + NQ/YM ↑» не сработало, так как доходности падают. `YM=F` отсутствует.
- **Divergence #5 (Pacific):** `Copper` +2.81% и `Silver` +2.55% при `AUD/USD` −0.10%: сырьевой импульс не подтверждён AUD. `AUD/NZD` ↓ (−0.58%) — NZD приоритетен против AUD. Правило «HSI ↑ + NZD/AUD ↓» не проверяется, `HSI` N/A.
- **Divergence #6 (иена и Nikkei):** `Nikkei` на High (+0.65%) при `USD/JPY` −0.10% (иена укрепилась). Рост азиатского индекса держится на технологическом импульсе из США, а не на валюте.
- **Divergence #7 (USD/CAD и нефть):** `USD/CAD` +0.16% при росте `WTI` +0.83%. Нефть должна поддерживать CAD, поэтому расхождение. Пару не торгуем.
- **Divergence #8 (серебро и золото):** `Silver` +2.55% против `Gold` +0.71%: `Gold/Silver` снизился до ≈83.3 (накануне ≈84.8). Серебро опережает золото по промышленному спросу и risk-on.
- **Divergence #9 (волатильность):** `VIX` −3.96% до 22.34 при вчерашнем росте `MOVE` +4.22% (⏸ 07.12). Облигационная волатильность не подтверждает risk-on.
- **Divergence #10 (крипта):** `ETH` +1.34% при `OI ETH` −2.40% и `BTC` +0.93% при `OI BTC` +0.29%. Переполненные лонги (L/S 2.39 / 2.97) при `F&G` 7. Риск каскадной ликвидации при пробое Low BTC 46 555.21.
- **Divergence #11 (Brent и WTI):** спред Brent−WTI сузился до 8.15 $ (накануне 8.30 $). Brent относительно слабее, с низким объёмом по Brent.
- **Divergence #12 (газ):** `NatGas` +4.11% без драйверов в RAW. Импульс не используется в сетапах.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** ES, NQ, RTY, DAX, EU50, UK100, Nikkei, DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, Gold, Silver, Copper, WTI, Brent, NatGas, VIX, MOVE (⏸), 3M/5Y/10Y/30Y и спред 10Y−3M (⏸), секторные ETF (⏸), BTC-USD, ETH-USD, Bybit (BTC, ETH), Deribit (BTC, ETH), Fear & Greed, TGA, COT (XAU, EUR), 60 новостей.
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, предыдущее значение TGA, календарь событий (точная дата решения ФРС и отчёта Nvidia), COT по остальным рынкам. `EUR/GBP` и `AUD/NZD` — только расчётно.
- **Качество данных:**
  - Значения Last внутри сессии на 13:28 Kiev, до открытия США.
  - ⏸ бары 07.12 у `MOVE`, доходностей, спреда и секторных ETF.
  - `DXY` расходится с парами (см. Divergence #1).
  - ETH-USD Last 1 461.38 выше High 1 460.77: High, вероятно, не обновлён.
  - Brent: низкий объём (6 125 против 43 317 у WTI).
  - COT от 01.12. TGA от 04.12, без предыдущего значения.
  - Источник котировок — Yahoo Finance, в метаданных указан запасной Stooq, но по каждому тикеру в RAW не сказано, какой использован.
  - Deribit: экспирация 2026-12-09, а не 2026-12-08.
- Скоринг T3 (COT) выставлен только у `EUR/USD` (T3 +0.4). У остальных активов T3 N/A. Gold и Silver COT указан справочно.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** N/A
- **Move %:** 0.00%

⏰ 2026-12-08 13:07: Investing.com: Five US state leaders want to delay Anthropic's index entry, citing SpaceX volatility.
⏰ 2026-12-08 13:06: Investing.com: Wall St futures edge up as AI firms recover; Fed in focus.
⏰ 2026-12-08 13:06: Investing.com: Pakistan says it killed dozens in Afghanistan after Barrick mine attack.
⏰ 2026-12-08 13:00: CNBC: Trump faced up to $104 million in Nvidia-linked stock losses before helping reinstate Jensen Huang.
⏰ 2026-12-08 12:31: Google News (tariffs/Trump): Trump Administration Shines a Light on an 'Intriguing' Fed-Treasury Idea - Bloomberg.
⏰ 2026-12-08 12:30: Google News (markets): Stock Market Today, December 8: Futures Rise Before the Fed Meeting After Two Tech Sell-Offs - Eurasia Business News.
⏰ 2026-12-08 12:12: Google News (AI/semis): World stocks advance after Nvidia and other AI stocks drag Wall St lower - Oskaloosa Herald.
⏰ 2026-12-08 12:10: CNBC: Trump threatens to pull overseas troops, cut Ukraine aid if government shuts down.
⏰ 2026-12-08 12:00: CNBC: Peterson: Kevin Warsh wants a more open debate behind the Fed's closed doors.
⏰ 2026-12-08 11:46: Google News (tariffs/Trump): Fed expected to raise rates while Trump insists on lowering them - EL PAÍS English.
⏰ 2026-12-08 11:20: Google News (Fed/inflation): Six Months In, Kevin Warsh Is Struggling to Sell His Vision for the Fed - WSJ.
⏰ 2026-12-08 11:17: Google News (oil/geo): Iran Update, December 7, 2026 - Institute for the Study of War.
⏰ 2026-12-08 10:16: Google News (oil/geo): Oil Prices Slip as Supply-Surplus Concerns Outweigh Middle East Shipping Risks - WSJ.
⏰ 2026-12-08 09:30: ECB press: Philip R. Lane: Interview with Le Monde.
⏰ 2026-12-08 09:00: Google News (AI/semis): Nvidia and other AI stocks drag Wall Street lower as Tesla tumbles 10% - JHNewsAndGuide.com.
⏰ 2026-12-08 07:39: Google News (tariffs/Trump): Morning Bid: The Fed after 'peak Trump' - Reuters.
⏰ 2026-12-08 07:01: Google News (Fed/inflation): Fed interest rate hike anticipated with inflation remaining stubbornly persistent - AP News.
⏰ 2026-12-08 06:35: Google News (AI/semis): Prediction: Dec. 9 Will Be a Huge Day for Nvidia Investors - Nasdaq.
⏰ 2026-12-08 01:36: CNBC: Tesla under pressure to find new growth driver as SpaceX merger talks hit wall.
⏰ 2026-12-08 00:39: Google News (markets): Stocks fall with Tesla, Nvidia; US yields and dollar ease ahead of Fed - Reuters.
⏰ 2026-12-07 22:42: CNBC: The Fed's looming interest rate increase is the easy part. What comes next will be harder.
⏰ 2026-12-07 20:23: Google News (Fed/inflation): Bond investors brace for Fed hike, but some wonder if it's warranted - Reuters.
⏰ 2026-12-07 20:07: Google News (oil/geo): Oil Prices Slip As Middle East Tanker Attacks Continue - Marine News Magazine.
