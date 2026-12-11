---
id: "2026-12-11-LOG"
date: "2026-12-11"
type: "market-context-log"
version: "14.0-Deep-Dive-Expanded"
summary_bias: "🟡 Mixed Selective"
confidence_avg: 0.55
macro_regime: "Q3-Q4 Stagflation & Liquidity Divergence"
dxy_index: 105.322
us10y_yield: 4.875
bund_10y_yield: N/A
oat_bund_spread: N/A
vix_index: 26.04
move_index: 86.09
sp500_futures: 7050.25
nasdaq_futures: 26058.75
dow_futures: N/A
eu50_index: 6026.60
gold_spot: 3746.20
wti_crude: 77.42
btc_price: 46113.65
net_liquidity: N/A
total_assets: 43
directional_count: 1
supporting_count: 11
conflicted_count: 31
tags:
  - trading/market-log
  - macro/v14-matrix
prev: "[[Market_Log_2026-12-09]]"
raw: "[[2026-12-11-RAW]]"
week: "[[Macro Week 2026-W50]]"
month: "[[Macro Month 2026-12]]"
---

# 📊 Market Context Log — 2026-12-11 (v14.0 Expanded Matrix)

> ⚠️ **Примечание по данным:** дамп выгружен 2026-12-11 16:37:53 (Kiev), это ≈09:37 по Нью-Йорку, примерно через 7 минут после открытия кэш-сессии США. Значения Last по фьючерсам, FX, крипте и секторным ETF текущие, а не итоговые закрытия. `^N225` (Nikkei) зафиксирован на закрытии Токио 11.12 (до открытия США). `DAX`, `EU50`, `^FTSE` ещё торгуются.
> - ⏸ Последний бар `^MOVE` датирован **2026-12-10** (четверг). Все цифры по нему относятся к 10.12. В матрице у `MOVE Index` стоит ⏸ в поле Price.
> - Не котируются в дампе: `YM=F`, `FRA40`, `HSI`, `ASX 200`, `USD/SEK`, `USD/NOK`, `USD/ZAR`, `USD/MXN`, `US02Y`, Bund, Gilt, JGB, OAT/Bund, Net Liquidity (FRED). Календарь событий в дамп не входит. `EUR/GBP` и `AUD/NZD` посчитаны расчётно из мажоров.
> - Решение ФРС в RAW подтверждается только заголовками: Time (10.12 04:50) «Fed Raises Interest Rates Despite Trump's Call for a Cut», NYT (11.12 06:35) «Fed Raises Rates Again and Plans for More». Точное время и величина повышения в дампе не указаны. Поскольку решение уже выпущено, ⏸ **Wait Event** не применяется. Запланированного бинарного релиза в RAW нет.
> - TGA на 2026-12-09, предыдущего значения в RAW нет. COT от 2026-12-01 (10 дней до даты лога).
> - Deribit: ближайшая экспирация BTC и ETH — **2026-12-12**.
> - Аномалии данных: `BTC-USD` и `ETH-USD` закрываются ниже собственного Low дня (на 0.3% и 0.4%). `DXY` (−0.33%) расходится с корзиной пар (≈+0.7%). Объём Brent 18 737 против 122 939 у WTI, достоверность объёмного сигнала низкая. У Deribit `Put wall` BTC (46 500) выше спота (46 030).
> - Статус дампа: assets_failed 0, assets_stale 1, cot_markets 2, bybit_symbols 2, deribit_currencies 2, новостей 60.

---

## 🎯 SECTION 1: EXECUTIVE DASHBOARD & BIAS

### 📌 Main Narrative & Intermarket Alignment
Пятница **11 декабря 2026 года**, срез 16:37 Kiev (≈09:37 ET). Рынок находится в режиме **риск-офф с ослаблением нефти**. Главный драйвер дня — распродажа AI/полупроводниковых акций. Токио закрылось с `N225` −3.76% (57 564.61), худший день в группе. Европа под давлением: `DAX` −1.64%, `EU50` −1.54%, `UK100` −1.10%. Лента за утро описывает три связанных сюжета: финансирование AI-инфраструктуры (Nscale «scrambling for financing», CNBC 14:42), сомнения в роли Nvidia (Axios 14:21) и задержки дата-центров с проблемами энергосетей (Yahoo 12:21). Американские фьючерсы пока держатся: `NQ=F` +0.17% (26 058.75), `ES=F` −0.04% (7 050.25), `RTY=F` −0.05%. Внутри дня `ES` опускался до 6 990.50 (−0.9% от High), `NQ` — до 25 638.25 (−1.5%), после чего восстановился. Reuters (15:49) описывает открытие как «flat open as chip stocks rebound; rate-hike worries linger». Cash-ETF технологий `XLK` −0.26%, что отстаёт от фьючерсов.

**Ставка и ФРС.** Повышение ставки уже выпущено (заголовки 10–11.12). Двусторонний политический фон жёсткий: Trump назвал политику ФРС «insane» (The Hill 22:48, 10.12) и винит её в обвале рынка (Yahoo 11:32, 11.12). Warsh по версии Reuters 22:39 (10.12) «не хочет брать на себя совет». Дополнительно идут слушания по Lisa Cook (CNBC 16:14). Рынок закладывает жёсткость ФРС, но `US10Y` падает. Ставки снижаются на бегстве в защитные активы, а не на смене монетарной политики: CNBC (12:40) «Treasury yields slide as investors seek shelter from stock sell-off», WSJ (12:26) «Treasury, Eurozone Bond Yields Fall to Multiweek Lows». Конгресс движется к shutdown: House advances resolution to halt Iran war (CNBC 15:20).

**Доходности** (бары 11.12, все движения вниз):
- `3M` 4.232% (−0.8 б.п.), `5Y` 4.710% (−6.5 б.п., High 4.742 / Low 4.710), `US10Y` 4.875% (−5.4 б.п., у Low 4.875, High 4.909), `US30Y` 5.270% (−3.3 б.п., у Low).
- Спред 10Y−3M **64.3 б.п.** (−4.6 б.п., накануне 68.9). Кривая уплощается, потому что длинный конец упал сильнее короткого. Это бычья трансмиссия на фоне risk-off.
- Расчётно: 10Y−5Y 16.5 б.п. (+1.1), 30Y−10Y 39.5 б.п. (+2.1), 5Y−3M 47.8 б.п. (−5.7), 30Y−5Y 56.0 б.п. (+3.2).
- `VIX` 26.04 (−0.72%, High 27.95 / Low 24.95): повышенный страх, но внутридневной спайк не закрепился. `MOVE` 86.09 (**⏸ бар 10.12**, −2.99%): облигационная волатильность снижается.

**Доллар и FX.** `DXY` 105.322 (−0.33%, High 105.695 / Low 104.951). Однако корзина пар расходится: `EUR/USD` −0.81%, `GBP/USD` −0.87%, `USD/CHF` +0.87%, `USD/CAD` +0.57%, `USD/JPY` +0.03%. Расчёт по корзине без SEK даёт около **+0.7%** в пользу USD. Расхождение около 1 п.п. вероятно связано с разным моментом снимка DXY и спотовых пар. Пока DXY не может служить подтверждением, поэтому статус Conflicted.
- Слабейшие валюты против USD: `AUD/USD` 0.6526 (−1.13%) и `NZD/USD` 0.5388 (−0.93%). Далее `GBP/USD` 1.2937 (−0.87%) и `EUR/USD` 1.0804 (−0.81%).
- Сильнейшая против USD: `USD/JPY` 161.135 (+0.03%). Иена не получила risk-off бида, хотя Nikkei упал на 3.76%.
- `USD/CAD` 1.4370 (+0.57%): CAD слабеет вместе с нефтью.
- Кроссы (расчётно): `EUR/GBP` ≈0.8351 (+0.06%), евро чуть сильнее фунта. `AUD/NZD` ≈1.2111 (−0.21%), AUD слабее NZD.

**Сырьё.** `WTI` 77.42 (−5.48%, High 81.39 / Low 76.95) и `Brent` 83.30 (−7.63%, High 87.62 / Low 82.95). Драйвер — снижение геополитической премии. Reuters (14:39): «Oil falls over 5% after US House vote to curb Iran war, Netanyahu ouster». CNBC (15:57): «Oil falls more than 5% as political shifts in the U.S. and Israel raise hopes of Iran war de-escalation». Израиль получил нового премьера: CNBC (16:28) «Who is Gadi Eisenkot, Israel's new prime minister?». Спред Brent−WTI сузился до **5.88 $** (накануне 8.27 $). Объём Brent низкий, сигнал требует осторожности. `XLE` −4.43% подтверждает нефтяной шок в секторе.

Металлы: `Gold` 3746.20 (+0.01%, High 3763.10 / Low 3662.30, цена у High дня на 83%). Золото не реагирует на падение доходностей и страх: Investing (13:05) «Gold prices bounce as dollar, yields dip amid stock market selloff». `Silver` 43.645 (−0.59%). `Gold/Silver` ≈85.8 (накануне ≈85.3): серебро отстаёт. `Copper` 5.4840 (+0.16%, у Low 28% диапазона). `NatGas` 4.027 (+1.33%), без связи с нефтью.

**Акции вне США.** `N225` 57 564.61 (−3.76%, у Low 0%): импульс отрицательный, иена не поддерживает. `DAX` 25 184.33 (−1.64%, High 25 263.07), `EU50` 6 026.60 (−1.54%), `UK100` 10 757.57 (−1.10%). `HSI`, `ASX 200`, `FRA40`, `YM=F` в дампе отсутствуют.

**Сектора (бар 11.12).** `XLE` 59.06 (−4.43%) — главный отрицательный сектор. `XLK` 153.80 (−0.26%), `XLF` 54.57 (−0.18%), `XLI` 163.59 (+0.70%), `XLU` 43.09 (+0.49%), `XLV` 179.94 (+0.17%). Защитная ротация видна в `XLU` и `XLV`, а `XLI` держится.

**Крипта.** `BTC-USD` 46 113.65 (−1.63%), ниже Low дня 46 239.51. `ETH-USD` 1 425.24 (−1.58%), ниже Low 1 430.40. **Crypto Fear & Greed = 5 (Extreme Fear)**, без изменения. Bybit BTC: OI +0.92%, L/S 1.92 (≈66% лонгов), funding −0.0010% (шорты платят лонгам). Рост OI при отрицательном funding говорит о наборе шортов. ETH: OI −0.44%, L/S 2.72 (≈73% лонгов), funding +0.0004%. Заголовок Investing (16:34): «Bitcoin retreats to $46k, but set for first positive week in 10». Недельный рост при дневном падении. Deribit (экспирация 12.12): BTC Max Pain 49 000 (+6.5%), Call wall 55 000 (+19.5%), Put wall 46 500 (+1.0%, выше спота). P/C 0.79.

**Ликвидность.** TGA 823 025 млн $ на 2026-12-09. Предыдущего значения в RAW нет, динамика N/A. Net Liquidity N/A (FRED не входит в дамп).

**Прочие новости дня:** Stellantis, Spotify, Boeing, Apple и Meta в ленте (см. ⏰ ниже). Геополитика: Israel (Eisenkot) и Iran war vote — основной внешний шок. Регуляторика банков: Fed finalizes capital overhaul (10.12).

### 🔗 Intermarket Synergy & Cross-Relative Matrix
- **DXY & FX Vector:** `DXY` −0.33% (Neutral 0.50, Conflicted из-за расхождения с парами) ──► **Weakest FX against USD:** `AUD/USD` (−1.13%) и `NZD/USD` (−0.93%); `EUR/USD` (−0.81%) и `GBP/USD` (−0.87%) слабее фунта по кроссу `EUR/GBP` ↑ (+0.06%) | **Strongest FX vs USD:** `USD/JPY` (+0.03%, иена удерживается). Нефтяной шок ударил по CAD: `USD/CAD` +0.57% при `WTI` −5.48% — корреляция подтверждена. AUD слабее NZD по кроссу `AUD/NZD` ↓ (−0.21%).
- **Equities Transmission:** Токио (`N225` −3.76%) ──► Франкфурт (`DAX` −1.64%) ──► Лондон (`UK100` −1.10%) ──► Евро-стокс (`EU50` −1.54%) ──► США (`NQ=F` +0.17%, `ES=F` −0.04%, `RTY=F` −0.05%). Передача от Азии к Европе работает. До американских фьючерсов она не доходит: пауза и восстановление в США. Нефтяной импульс (`XLE` −4.43%, `Brent` −7.63%) не переносится на европейских импортёров: `EU50` и `DAX` падают вместе с нефтью.
- **Divergence Alerts:**
  1. `DXY` −0.33% при корзине пар ≈+0.7%: расхождение источников/моментов снимка, `DXY` не подтверждён.
  2. `WTI` −5.48% и `EU50` −1.54%: нефть падает, а европейский индекс тоже. Правило «Oil ↑ + EU50 ↑» неактуально. Риск-офф перевешивает энергетический эффект.
  3. `US10Y` −5.4 б.п. при `NQ=F` +0.17%: правило «US10Y ↑ + NQ/YM ↑» не сработало (ставки не растут). `YM=F` в дампе нет.
  4. `N225` −3.76% при `NQ=F` +0.17%: временной разрыв (Токио закрылось до США) и разный драйвер. Иена не поддерживает Nikkei.
  5. `Gold` +0.01% при `US10Y` −5.4 б.п. и `VIX` 26: золото не получает бида от снижения доходностей. Правило «DXY ↑ + Gold ↑» формально не сработало, так как `DXY` упал. По корзине пар USD вырос, но `Gold` стоит.
  6. `Copper` +0.16% при `AUD/USD` −1.13%: медь не подтверждена AUD. Правило «HSI ↑ + NZD/AUD ↓» не проверяется, `HSI` N/A.
  7. `BTC` −1.63% при `NQ=F` +0.17%: крипта отстаёт от фьючерсов. `ETH` −1.58% при `ETH/BTC` +0.05%: альты не уступают BTC.
  8. `Brent` −7.63% при `WTI` −5.48%: спред сузился на 2.39 $. Низкий объём Brent (18 737) снижает достоверность сигнала.

---

### 🚥 Daily Signal Matrix (38+ Assets)

> Обозначения: ⏸ в поле Price — последний бар за 10.12 (`MOVE`). ☣️ Shock State: геополитический шок предложения по нефти (деэскалация Ирана и смена правительства в Израиле). Для `WTI` и `Brent` риск снижен до Quarter (0.25x) на 24 часа. Wait Event не применяется: решение ФРС уже выпущено, а календаря релизов в дампе нет.

| Asset | Signal | Conf. | Edge State | Risk | Intraday Bias | COT Bias | Price | Fundamental Drivers & Cross Justification |
| :--- | :---: | :---: | :--- | :---: | :--- | :--- | :---: | :--- |
| **ES=F** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 7050.25 | −0.04% (High 7083.25 / Low 6990.50), 64% диапазона. Азия (`N225` −3.76%) и Европа (`EU50` −1.54%) ведут вниз. `NQ=F` держится, что ограничивает сигнал. `VIX` 26.04 подтверждает риск-офф. |
| **NQ=F** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 26058.75 | +0.17% (High 26198.75 / Low 25638.25), 75%. AI-новости негативные (Nscale, Nvidia, задержки дата-центров). Нефть −5% и падение доходностей дают релиф (Barchart 13:48). Конфликт факторов, направления нет. |
| **YM=F** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `YM=F` в дампе. |
| **RTY=F** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 2653.80 | −0.05% (High 2662.00 / Low 2631.40), 73%. Падение доходностей (`5Y` −6.5 б.п.) помогает ставочно-чувствительному сегменту, но `ES` и `RTY` flat. Нет подтверждения. |
| **EU50** | Bearish | 0.60 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 6026.60 | −1.54% (High 6076.77 / Low 5956.32), 58%. Евро слабее (`EUR/USD` −0.81%), хотя нефть падает. Eurozone yields на минимумах недели (WSJ 12:26) не поддержали индекс. `DAX` и `UK100` вниз. |
| **DAX** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 25184.33 | −1.64% (High 25263.07 / Low 24890.77), 79%. Самое сильное дневное падение в Европе, но цена выше Low дня. Bund в дампе нет, спред US-DE не посчитать. Снижение нефти помогает импортёрам, однако risk-off сильнее. |
| **FRA40** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `FRA40` в дампе. OAT/Bund N/A. |
| **UK100** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 10757.57 | −1.10% (High 10877.42 / Low 10665.62), 43%. Относительно устойчивее `EU50` (+0.4 п.п.). Энергосектор (`XLE` −4.43%, `Brent` −7.63%) давит на индекс. `GBP/USD` −0.87% поддерживает экспорт. Gilt N/A. |
| **NK225** | Bearish | 0.61 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 57564.61 | −3.76% (High 58869.91 / Low 57559.83), 0% — у Low. Токио закрылось на минимуме дня. Иена не слабеет (`USD/JPY` +0.03%), поэтому экспортной поддержки нет. Падение нефти помогает импортёрам, но не перевешивает AI-распродажу. |
| **HSI** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `HSI` в дампе. Правило HSI ↑ + NZD/AUD ↓ не проверяется. |
| **AXJO** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `AXJO` (ASX 200) в дампе. |
| **DXY** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 105.3220 | −0.33% (High 105.695 / Low 104.951), 50%. Корзина пар ≈+0.7%, расхождение 1 п.п. Драйверы разделены: ожидание жёсткой ФРС и давление Trump против падения доходностей. |
| **EUR/USD** | Neutral | 0.51 | 🔴 Conflicted | No Trade (0.0x) | Range | Short (−95 094, +27 810 к прошлой неделе, данные 01.12) | 1.0804 | −0.81% (High 1.0852 / Low 1.0763), 46%. Падение `US10Y` (−5.4 б.п.) должно было поддержать евро, но этого не случилось. `EUR/GBP` +0.06% даёт евро слабый плюс к фунту. Шорты COT сокращаются, что поддерживает евро (T3 +0.3). |
| **GBP/USD** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1.2937 | −0.87% (High 1.2973 / Low 1.2898), 52%. Фунт слабее евро по кроссу (`EUR/GBP` +0.06%). Gilt и BoE в дампе нет. |
| **USD/JPY** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 161.1350 | +0.03% (High 161.709 / Low 160.956), 24%. Падение `US10Y` тянет пару вниз. Иена не получает risk-off бида при падении Nikkei на 3.76%. Японские ставки (JGB) и BoJ в RAW нет. |
| **USD/CHF** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 0.8608 | +0.87% (High 0.8657 / Low 0.8552), 53%. Рост USD/CHF при risk-off: защитного спроса в CHF нет. SNB в дампе отсутствует. |
| **AUD/USD** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 0.6526 | −1.13% (High 0.6541 / Low 0.6487), 72%. Худший день в G10 по USD-парам. `AUD/NZD` −0.21% и `Copper` +0.16% не поддерживают AUD. RBA и PBoC в дампе нет. |
| **NZD/USD** | Bearish | 0.56 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 0.5388 | −0.93% (High 0.5405 / Low 0.5347), 71%. NZD слабее USD, но сильнее AUD (`AUD/NZD` −0.21%). RBNZ и Fonterra в дампе нет. |
| **USD/CAD** | Bullish | 0.58 | 🟡 Supporting | Half (0.5x) | Long on Dip | N/A | 1.4370 | +0.57% (High 1.4413 / Low 1.4326), 51%. Падение `WTI` −5.48% ослабляет CAD. Корреляция с нефтью подтверждена (T1 +0.2, T2 +0.6). Занятость Канады в дампе нет. |
| **EUR/GBP** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A (расчёт ≈0.8351, +0.06%) | Нет котировки `EUR/GBP` в дампе. Расчёт EUR/USD ÷ GBP/USD. Используется только как валидатор кросса. |
| **AUD/NZD** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A (расчёт ≈1.2111, −0.21%) | Нет котировки `AUD/NZD` в дампе. Расчёт AUD/USD ÷ NZD/USD. Используется только как валидатор кросса. |
| **USD/SEK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/SEK` в дампе. Riksbank не проверяем. |
| **USD/NOK** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/NOK` в дампе. Связь с `WTI`/`Brent` (−5% и −7.6%) не проверяется. |
| **USD/ZAR** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/ZAR` в дампе. |
| **USD/MXN** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `USD/MXN` в дампе. |
| **US02Y** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки `US02Y` в дампе (есть 3M 4.232%, −0.8 б.п.). |
| **US10Y** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 4.875% | −5.4 б.п. (High 4.909 / Low 4.875), 0% — у минимума. Спред 10Y−3M 64.3 б.п. (−4.6). Bund нет, спред US-DE не посчитать. Движение от risk-off, а не от ставок. |
| **US30Y** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Yield Watch | N/A | 5.270% | −3.3 б.п. (High 5.301 / Low 5.269), 2%. 30Y−10Y 39.5 б.п. (+2.1). Направления нет. |
| **Bund** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Bund в дампе. WSJ (12:26) сообщает о минимумах еврозоны, но без бара. |
| **Gilt** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки Gilt в дампе. |
| **JGB** | Neutral | — | 🔴 Conflicted | No Trade (0.0x) | N/A | N/A | N/A | Нет котировки JGB в дампе. |
| **Gold** | Bullish | 0.59 | 🟡 Supporting | Half (0.5x) | Long on Dip | Long (151 238, −6 111, данные 01.12) | 3746.20 | +0.01% (High 3763.10 / Low 3662.30), 83%. Падение `US10Y` (−5.4 б.п.) и `VIX` 26 поддерживают золото. Long-позиции COT сокращаются (−6 111), это умеренный минус. `DXY` −0.33% не запускает правило «DXY ↑ + Gold ↑». |
| **Silver** | Neutral | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 43.645 | −0.59% (High 44.545 / Low 42.505), 56%. Gold/Silver ≈85.8 (накануне ≈85.3): серебро отстаёт от золота. Промышленный спрос не подтверждён. |
| **Copper** | Bearish | 0.56 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 5.4840 | +0.16% (High 5.5645 / Low 5.4530), 28% — у Low. Падение AUD (−1.13%) и азиатских/европейских индексов не подтверждает меди. Цена у минимума дня. |
| **WTI** | Bearish | 0.71 | 🟢 Directional ☣️ Shock | Quarter (0.25x) | Short on Rally | N/A | 77.4200 | −5.48% (High 81.39 / Low 76.95), 11% — у Low. Снятие геополитической премии: деэскалация Ирана, голосование в House, смена правительства в Израиле (CNBC 15:57, Reuters 14:39). `Brent` −7.63% и `XLE` −4.43% подтверждают. Объём 122 939, высокий. |
| **Brent** | Bearish | 0.69 | 🟡 Supporting ☣️ Shock | Quarter (0.25x) | Short on Rally | N/A | 83.3000 | −7.63% (High 87.62 / Low 82.95), 8%. Спред Brent−WTI 5.88 (накануне 8.27): Brent слабее WTI. Объём 18 737 против 122 939 у WTI, низкая достоверность. |
| **NatGas** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 4.027 | +1.33% (High 4.10 / Low 3.898), 64%. Нефтяной шок не передаётся газу. Драйверов в RAW нет. |
| **VIX** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 26.04 | −0.72% (High 27.95 / Low 24.95), 36%. Уровень 26 повышен. Спайк до 27.95 не закрепился. Страх снижается, но остаётся выше 20. |
| **MOVE Index** | Neutral | 0.52 | 🔴 Conflicted | No Trade (0.0x) | Vol Watch | N/A | 86.09 ⏸ | −2.99% (бар 10.12; High 87.55 / Low 83.52), 64%. Облигационная волатильность снижается. Направление неопределённо без нового бара. |
| **Crypto Fear & Greed** | Neutral (contrarian) | 0.54 | 🔴 Conflicted | No Trade (0.0x) | Contrarian Watch | N/A | 5 (Extreme Fear) | Без изменения (вчера 5). BTC −1.63%, страх держится при падении. Контрарный сигнал не подтверждён ценой. |
| **BTC-USD** | Bearish | 0.58 | 🟡 Supporting | Half (0.5x) | Short on Rally | N/A | 46113.65 | −1.63% (High 47393.34 / Low 46239.51), ниже Low на 0.3%. Отстаёт от NQ (+0.17%). Bybit OI +0.92%, L/S 1.92, funding −0.0010%. Deribit Put wall 46 500 выше спота, Max Pain 49 000 (+6.5%) как магнит к экспирации 12.12. |
| **ETH** | Neutral | 0.53 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | 1425.24 (Yahoo); Bybit 1423.22 | −1.58% (High 1465.17 / Low 1430.40), ниже Low на 0.4%. OI −0.44%, L/S 2.72 (≈73% лонгов), funding +0.0004%: переполненные лонги при страхе. Deribit P/C 0.59, Max Pain 1 480 (+3.2%). |
| **ETH/BTC** | Neutral | 0.50 | 🔴 Conflicted | No Trade (0.0x) | Range | N/A | ≈0.03091 (расчёт Yahoo; Bybit ≈0.03092) | +0.05% (накануне ≈0.03089). Альты удерживают паритет с BTC, без сильного сигнала. |

---

### 🔍 Deep Dive Setup Breakdown & Causal Analytics

> Зелёный сетап один: `WTI` (🟢, 0.71). Разбор также дан по сильнейшим 🟡: `Brent`, `NK225`, `EU50`, `BTC-USD`. Пункт 5 у `WTI` и `Brent` действует с риском 0.25x по Shock State.

#### 🟢 WTI — Directional Clarity (Short Priority, ☣️ Shock → Quarter 0.25x)
- **Bull Bear Score:** `[T1] -1.0 / [T2] -0.8 / [T3] N/A / [T4] -0.3 -> 29% (71% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` −5.4 б.п. и `5Y` −6.5 б.п. падают вместе с нефтью, но это не монетарный сигнал. Нефть снижается из-за сокращения геополитической премии. Ставки снижаются на бегстве в защитные активы. T1 −1.0: геополитика доминирует над ставками.
- **2. Cross & Intermarket:** `Brent` −7.63% подтверждает движение. `XLE` −4.43% в энергетическом секторе. `USD/CAD` +0.57%: CAD слабеет, как и должно при падении WTI. Спред Brent−WTI сузился до 5.88 $ (с 8.27 $). T2 −0.8.
- **3. Commodities & Net Liquidity:** `Gold` +0.01% не даёт инфляционного бида, `Copper` +0.16% не подтверждает спрос. `NatGas` +1.33% движется отдельно от нефти, это не системный шок. Net Liquidity N/A. TGA 823 025 млн $ (09.12, предыдущего значения нет).
- **4. COT & Sentiment:** COT по нефти в дампе N/A (T3 N/A). `VIX` 26 и `Crypto F&G` 5 показывают риск-офф, но падение нефти идёт из-за снижения геопремии, а не из-за страха спроса. Это отличает сигнал от обычного кризиса.
- **5. Execution Plan (Quarter Risk 0.25x, ☣️ 24 ч):** Продажа отскока в зону **79.17** (середина High/Low) – **81.39** (High сессии). Стоп **81.91** (Prev Close): закрытие выше — отмена. Цели: **76.95** (Low), затем **74.73** (Low − 0.5 диапазона 4.44, расчётно). Главный риск: новости о срыве деэскалации дают резкий отскок.

#### 🟡 Brent — Supporting (Short on Rally, ☣️ Shock → Quarter 0.25x, низкая достоверность объёма)
- **Bull Bear Score:** `[T1] -1.0 / [T2] -0.6 / [T3] N/A / [T4] -0.3 -> 31% (69% Bearish)`
- **1. Rates & Monetary Driver:** Геополитическая премия снимается (House vote, смена правительства в Израиле). `US10Y` −5.4 б.п. и `3M` −0.8 б.п. не являются драйвером нефти. T1 −1.0.
- **2. Cross & Intermarket:** `WTI` −5.48%, `Brent` −7.63%: Brent падает сильнее, спред сужается. `USD/NOK` в дампе нет, норвежский канал (нефть ↓ → USD/NOK ↑) не проверяется. T2 снижен до −0.6 из-за низкого объёма Brent.
- **3. Commodities & Net Liquidity:** `NatGas` +1.33% не следует за нефтью. `Gold` и `Copper` без поддержки. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по Brent N/A. Объём Brent 18 737 (15% от WTI). Сигнал уменьшен по T2 и T4 (T4 −0.3 у Low 8% диапазона).
- **5. Execution Plan (Quarter Risk 0.25x, ☣️):** Продажа отскока в зону **85.29** (середина High/Low) – **87.62** (High). Стоп **90.18** (Prev Close). Цели: **82.95** (Low), затем **80.62** (Low − 0.5 диапазона 4.67, расчётно). При росте объёма до уровня WTI вес сигнала можно пересмотреть.

#### 🟡 NK225 — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] -0.1 / [T2] -0.6 / [T3] N/A / [T4] -0.4 -> 39% (61% Bearish)`
- **1. Rates & Monetary Driver:** `USD/JPY` +0.03% (161.135) означает, что иена не ослабевает. Экспортной поддержки нет. JGB и BoJ в RAW отсутствуют. Снижение `US10Y` на −5.4 б.п. не переносится на иену. T1 −0.1.
- **2. Cross & Intermarket:** `NQ=F` +0.17% и `ES=F` −0.04% к моменту снимка американского рынка не подтверждают японское падение. Временной разрыв (Токио закрылось до США). Падение `DAX` −1.64% и `EU50` −1.54% подтверждает глобальный AI-удар. T2 −0.6.
- **3. Commodities & Net Liquidity:** `Brent` −7.63% снижает издержки японских импортёров, это плюс, но он не перевешивает. Net Liquidity N/A.
- **4. COT & Sentiment:** COT по JPY и Nikkei N/A (T3 N/A). `Crypto F&G` 5 и `VIX` 26 указывают на страх в глобальном риске. Индекс у Low дня (0% диапазона): импульс отрицательный. Контрарный отскок возможен, но не подтверждён.
- **5. Execution Plan:** Продажа отскока в зону **58 215** (середина High/Low) – **58 870** (High сессии). Стоп **59 814** (Prev Close): закрытие выше — отмена. Цели: **57 560** (Low, текущая цена), затем **56 905** (Low − 0.5 диапазона 1 310, расчётно). Risk Half (0.5x). Главный риск: отскок иены или прекращение AI-распродажи в США.

#### 🟡 EU50 — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] +0.2 / [T2] -1.0 / [T3] N/A / [T4] -0.2 -> 40% (60% Bearish)`
- **1. Rates & Monetary Driver:** Eurozone yields упали до минимумов недели (WSJ 12:26), это снижает дисконтные ставки. Обычно такое поддерживает акции, но `EU50` падает. Значит, доминирует не ставка, а риск-офф. Падение нефти помогает импортёрам, поэтому T1 +0.2. Bund в дампе нет, спред не посчитать.
- **2. Cross & Intermarket:** `DAX` −1.64%, `UK100` −1.10%, `N225` −3.76% — синхронное падение. `EUR/USD` −0.81% и `EUR/GBP` +0.06%: евро слабее доллара, но не слабее фунта. Противоречия нет: евро падает из-за USD, а не из-за собственной слабости. T2 −1.0.
- **3. Commodities & Net Liquidity:** `Brent` −7.63% снижает издержки, но `XLE` −4.43% говорит о падении энергетического сектора. `Gold` +0.01%. Net Liquidity N/A. T3 не используется.
- **4. COT & Sentiment:** COT по EUR (01.12): нетто-шорт −95 094, сокращение на 27 810 — short covering. Это риск короткого сквиза на евро, который ограничивает падение `EU50`. `VIX` 26 — страх перед распродажей.
- **5. Execution Plan:** Продажа отскока в зону **6 016.55** (середина High/Low) – **6 076.77** (High). Стоп **6 120.96** (Prev Close): закрытие выше — отмена. Цели: **5 956.32** (Low), затем **5 896.10** (Low − 0.5 диапазона 120.45, расчётно). Risk Half (0.5x). Инвалидация: `EUR/USD` закрывается выше 1.0852 (High дня).

#### 🟡 BTC-USD — Supporting (Short on Rally, Half Risk)
- **Bull Bear Score:** `[T1] 0.0 / [T2] -0.4 / [T3] N/A / [T4] -0.4 -> 42% (58% Bearish)`
- **1. Rates & Monetary Driver:** `US10Y` −5.4 б.п. и `5Y` −6.5 б.п. должны поддерживать риск. Но `BTC` −1.63%. Жёсткая риторика ФРС и атаки Trump на политику ставок нейтрализуют эффект. T1 0.0.
- **2. Cross & Intermarket:** `NQ=F` +0.17%, `ES=F` −0.04%, `Gold` +0.01%. `BTC` отстаёт от американских фьючерсов и золота. `ETH` −1.58% при `ETH/BTC` +0.05%: альты не опережают BTC. T2 −0.4.
- **3. Commodities & Net Liquidity:** `Gold` и `Silver` (−0.59%) не дают поддержки крипте. Net Liquidity N/A. TGA 823 025 млн $ (09.12).
- **4. COT & Sentiment:** COT по BTC N/A (T3 N/A). `Crypto F&G` 5 (Extreme Fear), контрарный плюс не подтверждён. Bybit L/S 1.92 (≈66% лонгов), funding −0.0010% (шорты платят), OI +0.92%: новые позиции набирают. Deribit: Put wall 46 500 находится выше спота (сопротивление), Max Pain 49 000 (+6.5%) — цель к экспирации 12.12. P/C 0.79. T4 −0.4.
- **5. Execution Plan:** Продажа отскока в зону **46 240** (Low дня) – **46 500** (Deribit Put wall). Стоп **46 877** (Prev Close, Yahoo): закрытие выше — отмена. Цели: **46 028** (Bybit Last), затем **45 117** (Last − 0.25 × ATR14 Bybit 3 987.66, расчётно). Risk Half (0.5x). ATR14 ≈8.7% цены: стоп широкий, размер позиции уменьшен. Риск: сквиз к Max Pain 49 000 на экспирации 12.12 при закрытии выше 46 877.

---

## 📥 SECTION 2: RAW MARKET DATA & CORRELATION MATRIX

### 1. 📈 Intermarket, FX Crosses & Equities Metrics
(Данные выгружены 2026-12-11 16:37:53 Kiev. ⏸ `^MOVE` — бар 2026-12-10. Сбоев активов: 0. Устаревших: 1. Новостей: 60.)

**US & Global Sovereign Yields (доходность в %, изменение в б.п.):**

| Инструмент | Last | Δ б.п. | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| US02Y | N/A | N/A | N/A | N/A |
| 3M T-Bill (`^IRX`) | 4.232% | −0.8 | 4.232 | 4.230 |
| US05Y (`^FVX`) | 4.710% | −6.5 | 4.742 | 4.710 |
| **US10Y** (`^TNX`) | **4.875%** | **−5.4** | 4.909 | 4.875 |
| **US30Y** (`^TYX`) | **5.270%** | **−3.3** | 5.301 | 5.269 |
| Germany 10Y Bund / UK 10Y Gilt / Japan 10Y JGB | N/A | N/A | N/A | N/A |

- **Спред 10Y−3M:** 64.3 б.п. (−4.6 б.п.; накануне 68.9). Расчётно: 10Y−5Y 16.5 б.п. (+1.1), 30Y−10Y 39.5 б.п. (+2.1), 5Y−3M 47.8 б.п. (−5.7), 30Y−5Y 56.0 б.п. (+3.2). **OAT/Bund:** N/A. Кривая уплощается (бычья трансмиссия на фоне risk-off).
- **TGA (Treasury DTS, closing):** 823 025 млн $ на 2026-12-09. Предыдущего значения в RAW нет, динамика N/A. **Net Liquidity:** N/A (FRED не входит в дамп).

**FX Majors, Comdolls & EM:**

| Пара | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| **DXY** (`DX-Y.NYB`) | 105.3220 | −0.33% | 105.6950 | 104.9510 |
| EUR/USD | 1.0804 | −0.81% | 1.0852 | 1.0763 |
| GBP/USD | 1.2937 | −0.87% | 1.2973 | 1.2898 |
| USD/JPY | 161.1350 | +0.03% | 161.7090 | 160.9560 |
| USD/CHF | 0.8608 | +0.87% | 0.8657 | 0.8552 |
| AUD/USD | 0.6526 | −1.13% | 0.6541 | 0.6487 |
| NZD/USD | 0.5388 | −0.93% | 0.5405 | 0.5347 |
| USD/CAD | 1.4370 | +0.57% | 1.4413 | 1.4326 |
| EUR/GBP (расчёт EUR/USD ÷ GBP/USD) | ≈0.8351 | ≈+0.06% | N/A | N/A |
| AUD/NZD (расчёт AUD/USD ÷ NZD/USD) | ≈1.2111 | ≈−0.21% | N/A | N/A |
| USD/SEK, USD/NOK, USD/ZAR, USD/MXN | N/A | N/A | N/A | N/A |

- **Корзина DXY (расчёт без SEK):** ≈+0.7% против котировки −0.33%. Расхождение около 1 п.п. DXY не используется как подтверждение.

**CFTC COT (non-commercial net, отчёт от 2026-12-01, 10 дней до даты лога):**
- **XAU:** нетто-лонг **151 238** (−6 111 за неделю): лонги сокращаются.
- **EUR:** нетто-шорт **−95 094** (+27 810 за неделю): шорты сокращаются.
- Остальные рынки в дамп не входят (N/A).

**Global Equities & Sector ETFs:**

| Индекс | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| ES=F | 7050.25 | −0.04% | 7083.25 | 6990.50 |
| NQ=F | 26058.75 | +0.17% | 26198.75 | 25638.25 |
| RTY=F | 2653.80 | −0.05% | 2662.00 | 2631.40 |
| YM=F | N/A | N/A | N/A | N/A |
| DAX (`^GDAXI`) | 25184.33 | −1.64% | 25263.07 | 24890.77 |
| EU50 (`^STOXX50E`) | 6026.60 | −1.54% | 6076.77 | 5956.32 |
| UK100 (`^FTSE`) | 10757.57 | −1.10% | 10877.42 | 10665.62 |
| FRA40 / HSI / ASX 200 | N/A | N/A | N/A | N/A |
| Nikkei 225 (`^N225`, закрытие Токио) | 57564.61 | −3.76% | 58869.91 | 57559.83 |

| Сектор (бар 11.12) | Last | Change % | High | Low |
| :--- | ---: | ---: | ---: | ---: |
| XLK (Tech) | 153.80 | −0.26% | 155.04 | 153.77 |
| XLF (Financials) | 54.57 | −0.18% | 54.715 | 54.37 |
| XLE (Energy) | 59.055 | −4.43% | 59.75 | 59.05 |
| XLU (Utilities) | 43.09 | +0.49% | 43.195 | 43.07 |
| XLI (Industrials) | 163.59 | +0.70% | 163.78 | 162.82 |
| XLV (Health Care) | 179.94 | +0.17% | 180.37 | 179.415 |

- **Ротация:** `XLE` −4.43% — худший сектор; `XLU` и `XLV` защитные и растут; `XLK` −0.26% отстаёт от `NQ=F` +0.17%.

**Volatility, Metals & Energy:**
- **VIX:** 26.04 (−0.72%; High 27.95 / Low 24.95; накануне 26.23). **MOVE:** 86.09 (−2.99%, ⏸ бар 10.12; High 87.55 / Low 83.52; накануне 88.74).
- **Gold (GC=F):** 3746.20 (+0.01%; High 3763.10 / Low 3662.30; накануне 3745.80; объём 76 976). **Silver (SI=F):** 43.645 (−0.59%; High 44.545 / Low 42.505; накануне 43.903; объём 29 842). **Gold/Silver ratio:** ≈85.8 (накануне ≈85.3). **Copper (HG=F):** 5.4840 (+0.16%; High 5.5645 / Low 5.4530; накануне 5.4750; объём 21 447).
- **WTI (CL=F):** 77.42 (−5.48%; High 81.39 / Low 76.95; накануне 81.91; объём 122 939). **Brent (BZ=F):** 83.30 (−7.63%; High 87.62 / Low 82.95; накануне 90.18; объём 18 737). **Brent−WTI:** 5.88 $ (накануне 8.27 $). **NatGas (NG=F):** 4.027 (+1.33%; High 4.10 / Low 3.898; накануне 3.974; объём 102 648).

**Crypto, Fear & Greed, Bybit и Deribit:**
- **BTC-USD:** 46 113.65 (−1.63%; High 47 393.34 / Low 46 239.51; накануне 46 876.63; объём 26 147 921 920 $). **ETH-USD:** 1 425.24 (−1.58%; High 1 465.17 / Low 1 430.40; накануне 1 448.06; объём 8 536 291 840 $). **ETH/BTC:** ≈0.03091 (расчёт Yahoo; накануне ≈0.03089, +0.05%).
- **Crypto Fear & Greed:** **5 — Extreme Fear** (вчера 5).

| Bybit | Last | Funding (8h) | OI, монеты | OI, $ млн | OI за сутки | L/S | ATR14 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| BTCUSDT | 46 027.70 | −0.0010% (≈−1.1% годовых, расчётно) | 72 806 | 3 351 | +0.92% | 1.92 (≈66% лонгов) | 3 987.66 (≈8.7% цены) |
| ETHUSDT | 1 423.22 | +0.0004% (≈+0.4% годовых, расчётно) | 747 681 | 1 064 | −0.44% | 2.72 (≈73% лонгов) | 112.44 (≈7.9% цены) |

| Deribit (экспирация 2026-12-12) | Underlying | Call wall | Put wall | Max Pain | P/C по OI | OI, контр. |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| BTC | 46 030 | 55 000 (+19.5%) | 46 500 (+1.0%, выше спота) | 49 000 (+6.5%) | 0.79 | 458 779 |
| ETH | 1 434 | 1 600 (+11.6%) | 1 340 (−6.6%) | 1 480 (+3.2%) | 0.59 | 1 712 524 |

- **Интерпретация:** BTC на Bybit (46 027.70) и Deribit (46 030) ниже `Put wall` 46 500. Put-стена выше спота означает сопротивление вместо поддержки, это аномалия структуры опционов. Max Pain 49 000 (+6.5%) — цель притяжения к экспирации 12.12. Call wall 55 000 далеко. P/C 0.79. ETH (1 434) ниже Max Pain 1 480 (+3.2%), Call wall 1 600 (+11.6%), Put wall 1 340 (−6.6%). P/C 0.59 — перекос в колл. Для ETH при L/S 2.72 и F&G 5 это расхождение: лонги при страхе. Направление не даётся.

### 2. 📊 Correlation & Divergence Warnings
- **Divergence #1 (DXY и пары):** `DXY` −0.33% против корзины ≈+0.7%. Расхождение около 1 п.п. Вероятен разный момент снимка. Сигнал по DXY не используется.
- **Divergence #2 (нефть и Европа):** `WTI` −5.48%, `Brent` −7.63%, при `DAX` −1.64% и `EU50` −1.54%. Правило «Oil ↑ + EU50/GER40 ↑» не сработало. Здесь падают оба: риск-офф перевешивает энергетический эффект.
- **Divergence #3 (ставки и NQ):** `US10Y` −5.4 б.п. при `NQ=F` +0.17%. Правило «US10Y ↑ + NQ/YM ↑» не срабатывает, ставки падают. `YM=F` отсутствует.
- **Divergence #4 (Nikkei и US-фьючерсы):** `N225` −3.76% (закрытие Токио) при `NQ=F` +0.17%. Временной разрыв и разный драйвер. `USD/JPY` +0.03%: иена не поддерживает Nikkei.
- **Divergence #5 (золото и доходности):** `Gold` +0.01% при падении `US10Y` −5.4 б.п. и `VIX` 26. Золото не реагирует на движение ставок. COT long сокращается (−6 111).
- **Divergence #6 (Pacific):** `Copper` +0.16% при `AUD/USD` −1.13% и `AUD/NZD` −0.21%: медь не подтверждена AUD. `NZD` сильнее `AUD`. Правило «HSI ↑ + NZD/AUD ↓» не проверяется, `HSI` N/A.
- **Divergence #7 (технология):** `XLK` −0.26% (cash) при `NQ=F` +0.17% (фьючерсы): ETF отстаёт от фьючерсов. AI-новости негативные, но фьючерсы держатся.
- **Divergence #8 (серебро и золото):** `Silver` −0.59% при `Gold` +0.01%: `Gold/Silver` вырос до ≈85.8 (накануне ≈85.3). Серебро отстаёт, промышленного спроса не видно.
- **Divergence #9 (нефть и её спред):** `Brent` −7.63% при `WTI` −5.48%: спред сузился с 8.27 до 5.88 $. Объём Brent 18 737 низкий, сигнал ослаблен.
- **Divergence #10 (крипта):** `BTC` −1.63% при OI +0.92% и отрицательном funding: набор шортов. `ETH` OI −0.44% при L/S 2.72 и funding +0.0004%: позиционирование противоречивое. Недельный рост (Investing 16:34) при дневном падении.
- **Divergence #11 (данные крипты):** `BTC-USD` и `ETH-USD` закрываются ниже Low дня. Возможно, Low взят из другого временного окна. Уровни Low требуют проверки перед исполнением.
- **Divergence #12 (ставки и защитные активы):** `US10Y` −5.4 б.п., `XLU` +0.49%, `XLV` +0.17%: защитная ротация. `XLK` и `XLE` тянут вниз. Классический flight-to-quality без бида в золоте.

### 3. 🗂 Data Completeness Note
- **Есть в RAW:** ES, NQ, RTY, DAX, EU50, UK100, Nikkei 225, DXY, EUR/USD, GBP/USD, USD/JPY, USD/CHF, AUD/USD, NZD/USD, USD/CAD, Gold, Silver, Copper, WTI, Brent, NatGas, VIX, MOVE (⏸ 10.12), 3M, 5Y, 10Y, 30Y и спред 10Y−3M, секторные ETF XLK, XLF, XLE, XLU, XLI, XLV, BTC-USD, ETH-USD, Bybit (BTC, ETH), Deribit (BTC, ETH), Fear & Greed, TGA (09.12), COT (XAU, EUR, 01.12), 60 новостей.
- **Нет в RAW (N/A):** YM=F, FRA40, HSI, ASX 200, USD/SEK, USD/NOK, USD/ZAR, USD/MXN, US02Y, Bund, Gilt, JGB, OAT/Bund, Net Liquidity, предыдущее значение TGA, календарь событий (точное время и величина решения ФРС), COT по остальным рынкам. `EUR/GBP` и `AUD/NZD` — только расчётно.
- **Качество данных:**
  - Значения Last внутри сессии на 16:37 Kiev (≈09:37 ET). DAX, EU50, UK100, US-фьючерсы торгуются. Nikkei — закрытие Токио.
  - ⏸ бар: только `MOVE` (10.12). Остальные котировки датированы 11.12.
  - Аномалии: `BTC-USD` и `ETH-USD` ниже собственного Low дня. `DXY` расходится с корзиной пар на ≈1 п.п.
  - Brent: объём 18 737 против 122 939 у WTI, низкая достоверность.
  - COT от 01.12 (10 дней). TGA от 09.12, без предыдущего значения.
  - Deribit: экспирация 2026-12-12. Put wall BTC (46 500) выше спота (46 030).
  - Котировки: Yahoo Finance (yfinance), запасной Stooq. Источник по отдельным тикерам в RAW не различается.
  - Решение ФРС подтверждено только заголовками 10–11.12. Точное время и величина в RAW не указаны.
- Скоринг T3 (COT) использован только у `Gold` (+0.1) и `EUR/USD` (+0.3). Оба на данных 01.12. У остальных активов T3 N/A.

---

## 📝 POST-MARKET REVIEW & CALIBRATION
- **Bias Accuracy:** Pending
- **Day Outcome (Actual):** Pending
- **Miss Type:** Pending
- **Move %:** Pending

⏰ ~2026-12-11 16:34: Investing.com: Bitcoin retreats to $46k, but set for first positive week in 10.

⏰ ~2026-12-11 16:28: CNBC: Who is Gadi Eisenkot, Israel's new prime minister?

⏰ 2026-12-11 16:14: CNBC: White House, Lisa Cook lawyer clash over evidence sharing as clock ticks before hearing.

⏰ 2026-12-11 16:04: CNBC: Nvidia CEO 'Jensen Huang was focused on one thing: cash over country,' Rep. Gottheimer says.

⏰ 2026-12-11 15:57: CNBC: Oil falls more than 5% as political shifts in the U.S. and Israel raise hopes of Iran war de-escalation.

⏰ 2026-12-11 15:49: Google News (AI/semis): Wall St set for flat open as chip stocks rebound; rate-hike worries linger - Reuters.

⏰ 2026-12-11 15:29: Google News (AI/semis): Global Stocks Fall as Risk-Off Sentiment Sets In - Morningstar.

⏰ 2026-12-11 15:20: CNBC: U.S. House advances resolution to halt Iran war as government shutdown looms.

⏰ 2026-12-11 14:42: CNBC: Nvidia-backed Nscale signed $100 billion in AI deals. Now it's scrambling for financing.

⏰ 2026-12-11 14:39: Google News (oil/geo): Oil falls over 5% after US House vote to curb Iran war, Netanyahu ouster - Reuters.

⏰ 2026-12-11 14:39: Google News (markets): Treasury yields sink to two-week low as AI stock selloff drags into Friday - CEO Economy.

⏰ 2026-12-11 14:21: Google News (AI/semis): Nvidia's role as AI cash daddy is in doubt - Axios.

⏰ 2026-12-11 14:17: Google News (oil/geo): Watch What Israel's Eisenkot Means for Middle East & US - Bloomberg.

⏰ 2026-12-11 13:48: Google News (AI/semis): Nasdaq Futures Climb as Oil Slump Offers Relief to AI Stocks; Fed Speak on Tap - Barchart.com.

⏰ 2026-12-11 13:27: Google News (oil/geo): Oil Prices Plunge as Potential Middle East De-escalation Eases Global Supply Fears - EnergyNow.com.

⏰ 2026-12-11 13:24: Google News (markets): The stock market is sliding on a 'buyers' strike,' and history says a 95% win rate could follow - MarketWatch.

⏰ 2026-12-11 13:05: Google News (markets): Gold prices bounce as dollar, yields dip amid stock market selloff - Investing.com.

⏰ 2026-12-11 12:46: Google News (markets): Treasury Issuance Lifts the Gold Price and Squeezes Stock Valuations - StoneX.

⏰ 2026-12-11 12:40: Google News (markets): Treasury yields slide as investors seek shelter from stock sell-off - CNBC.

⏰ 2026-12-11 12:26: Google News (markets): Treasury, Eurozone Bond Yields Fall to Multiweek Lows Amid Equity Selloff - WSJ.

⏰ 2026-12-11 12:21: Google News (AI/semis): AI stocks are getting hammered. Data center delays and power grid fears are why - Yahoo Finance.

⏰ 2026-12-11 12:00: BoE news: New rules ensure safeguards for insurers' use of funded reinsurance.

⏰ 2026-12-11 11:58: Google News (markets): US Stock Futures Fall as AI Financing Concerns Deepen, Treasury Yields Decline and Oil Prices Slide - Yahoo Finance.

⏰ 2026-12-11 11:47: Google News (AI/semis): Nscale Shock: AI Stocks Keep Sliding in Premarket Trading - trendingtopics.eu.

⏰ 2026-12-11 11:41: Google News (AI/semis): Stocks tumble as investors shift away from AI - NPR.

⏰ 2026-12-11 11:32: Google News (tariffs/Trump): Trump blames Fed for steep stock market sell-off, calls Fed interest rate policy 'insane' - Yahoo Finance.

⏰ 2026-12-11 08:15: Google News (oil/geo): Oil Prices Slide as Markets Bet on a Middle East Supply Recovery - OilPrice.com.

⏰ 2026-12-11 06:35: Google News (Fed/inflation): Fed Raises Rates Again and Plans for More - The New York Times.

⏰ 2026-12-10 22:48: Google News (tariffs/Trump): Trump blames Fed's 'INSANE' rates policy for stock market slide - The Hill.

⏰ 2026-12-10 22:39: Google News (tariffs/Trump): Fed's Warsh doesn't want to take on his board, Trump says - Reuters.

⏰ 2026-12-10 22:38: Google News (tariffs/Trump): Trump chastises Fed chair after interest rate hike: 'He doesn't want to take on the board' - Fox Business.

⏰ 2026-12-10 22:31: Google News (AI/semis): The Nvidia Scandal Is Reshaping the Chipmaker's Business Model - WIRED.

⏰ 2026-12-10 20:45: Google News (Fed/inflation): Wall Street banks secure contentious capital win as Fed finalizes overhaul - Reuters.

⏰ 2026-12-10 18:45: Fed press: Agencies issue final rules to modernize the regulatory capital framework and maintain the strength of the banking system.

⏰ 2026-12-10 11:21: Google News (markets): 10-year Treasury yield ticks lower as investors move into safe havens amid equity sell-off - CNBC.

⏰ 2026-12-10 06:52: Google News (Fed/inflation): Federal Reserve Chair Warsh Holds News Conference - C-SPAN.

⏰ 2026-12-10 04:50: Google News (tariffs/Trump): Fed Raises Interest Rates Despite Trump's Call for a Cut - Time Magazine.

⏰ 2026-12-10 01:24: Google News (oil/geo): The Houthis Are Destabilizing the Middle East. Who Are They? - WSJ.
