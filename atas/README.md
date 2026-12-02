# atas/ — общий код и тема для ATAS X индикаторов

Индикаторы остаются **отдельными** DLL. Общий код просто вкомпилировывается в каждую,
поэтому отдельная общая DLL не нужна, а ошибка в одном индикаторе не роняет остальные.

```
atas/
├── Atas.Shared.props      # ссылки на DLL ATAS X + подключение shared/*.cs — одна строка в .csproj
├── theme.json             # общий стиль по умолчанию (шрифт, цвета, размеры кнопок, панели, линии)
├── shared/
│   ├── Theme.cs           # Theme.Current — тема из JSON, подхватывает правки на лету
│   ├── Ui.cs              # текст (Fit / Wrap / TextMid), значки линиями (Arrow, Chevron, Refresh, Target, Close), Panel, Track, Tag
│   ├── ClickMap.cs        # клики, hover, кнопки-иконки с подсветкой
│   └── Feed.cs            # Net.GetText, Cache, DailyLog (лог за сегодня), Refresher (автообновление по таймеру)
└── templates/
    ├── Indicator.csproj   # шаблон .csproj нового индикатора
    └── MyIndicator.cs     # минимальный пример: панель + кнопка ⟳ на общей теме
```

## Установка (один раз)

```bash
git clone https://github.com/sunday10morning/macro-feed ~/macro-feed
```

Обновить общий код: `cd ~/macro-feed && git pull`, затем пересобрать нужные индикаторы.

## .csproj индикатора

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <AssemblyName>MacroDesk</AssemblyName>
    <MacroFeed Condition="'$(MacroFeed)' == ''">$(HOME)/macro-feed</MacroFeed>
  </PropertyGroup>
  <Import Project="$(MacroFeed)/atas/Atas.Shared.props" />
</Project>
```

Сборка как обычно: `dotnet build -c Release`. Скрипт `atas-update` менять не нужно: в папке индикатора
по-прежнему только свой `.cs` и `.csproj`.

## Тема

Порядок, откуда берётся стиль:

1. `~/Documents/ATAS/trading_theme.json` — локальный файл. Правишь, и все индикаторы на графиках подхватывают изменения в течение пары секунд.
2. Если локального файла нет — `atas/theme.json` из этого репозитория (скачивается в фоне, обновляется раз в час).
3. Если нет сети — встроенные значения по умолчанию.

Любое поле можно не указывать — возьмётся значение по умолчанию. Цвета: `#RRGGBB` или `#AARRGGBB` (с прозрачностью).
Битый JSON (например, файл сохраняется на полпути) не роняет график: остаётся прошлая тема.

| Поле | Что меняет |
|---|---|
| `font`, `fontSize` | шрифт всех панелей; из него собираются `FontXS / FontS / Font / FontB` |
| `colors.long / short / warn / neutral` | цвета направлений и предупреждений |
| `colors.text / text2 / muted` | основной, вторичный и приглушённый текст |
| `colors.bg / card / border / divider / track` | фон панели, плитки, рамка, разделители, фон полосок |
| `panel.buttonSize` | размер зоны нажатия кнопок (px) |
| `panel.padX / padY` | внутренние отступы панелей |
| `panel.minWidth` | минимальная ширина панели (растёт вместе с `fontSize`) |
| `panel.maxHeightPct` | максимальная высота панели, % графика |
| `panel.shadow` | мягкая тень под панелью |
| `lines.width / widthBold` | толщина обычных и жирных линий на графике |

## Что в общем коде, а что в индикаторе

**Общее (shared):** внешний вид, отрисовка панелей и кнопок, клики и hover, загрузка из фида, кэш, автообновление.

**В индикаторе:** его собственная логика и настройки (пороги, периоды, сессии) в группах `1. Logic / 2. Visual / 3. Alerts`.

Правила, которые общий код уже соблюдает:
- значки рисуются линиями: глифов `▾ ▴ ⟳ ↗` нет в шрифте ATAS X на Mac, вместо них выходят квадратики;
- текст меряется и обрезается (`Ui.Fit`), а не налезает;
- классы `internal`, поэтому одинаковые имена в разных DLL не конфликтуют.

## Использование в коде

```csharp
using TradingShared;

private readonly ClickMap _ui = new();
private Refresher? _refresher;

protected override void OnRender(RenderContext ctx, DrawingLayouts layout)
{
    var t = Theme.Current;          // дёшево, можно звать каждый кадр
    _ui.Clear();

    Ui.Panel(ctx, rect, t);
    Ui.TextMid(ctx, Ui.Fit(ctx, title, t.Font, rect.Width - 60), t.Font, t.Text, rect.X + t.PadX, midY);

    var btn = ClickMap.RowRight(rect.Right, footerY, 40, 1, t)[0];
    _ui.Button(ctx, btn, t, (cx, cy, c) => Ui.Refresh(ctx, cx, cy, c), () => StartFetch());
}

public override bool ProcessMouseMove(RenderControlMouseEventArgs e)
{
    if (_ui.Move(e.X, e.Y)) RedrawChart();
    return base.ProcessMouseMove(e);
}

public override bool ProcessMouseDown(RenderControlMouseEventArgs e)
{
    if (e.Button == RenderControlMouseButtons.Left && _ui.Click(e.X, e.Y)) { RedrawChart(); return true; }
    return base.ProcessMouseDown(e);
}

// загрузка лога за сегодня + автообновление
_refresher ??= new Refresher(() => RefreshMinutes, StartFetch);
var md = await Net.GetText(Net.NoCache(DailyLog.TodayUrl()));   // null → «No data for today»
```

`data/` в этом репозитории — логи Market_Log для MacroDesk; `atas/` их не трогает.
