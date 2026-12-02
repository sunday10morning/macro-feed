// TradingShared · Theme — общий стиль для всех ATAS-индикаторов.
//
// Откуда берётся (по приоритету):
//   1. Локальный файл ~/Documents/ATAS/trading_theme.json — правишь руками, подхватывается на лету (без перезапуска ATAS).
//   2. Иначе — atas/theme.json из репозитория macro-feed (скачивается в фоне, кэш обновляется раз в час).
//   3. Иначе — значения по умолчанию ниже.
// Любое поле в JSON можно не указывать — возьмётся значение по умолчанию.
//
// Использование в индикаторе:
//   var t = Theme.Current;               // дёшево, можно звать в каждом OnRender
//   ctx.FillRectangle(t.Bg, rect);
//   Ui.TextMid(ctx, "LONG", t.FontS, t.Long, x, y);

namespace TradingShared;

using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using OFT.Rendering.Tools;

internal sealed class Theme
{
    // ---------- где лежит ----------

    public const string RemoteUrl = "https://raw.githubusercontent.com/sunday10morning/macro-feed/main/atas/theme.json";

    public static string Dir
    {
        get
        {
            var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (string.IsNullOrEmpty(docs))
                docs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");

            var d = Path.Combine(docs, "ATAS");
            Directory.CreateDirectory(d);
            return d;
        }
    }

    public static string LocalPath => Path.Combine(Dir, "trading_theme.json");
    private static string RemoteCachePath => Path.Combine(Dir, "trading_theme.remote.json");

    // ---------- значения ----------

    // шрифт
    public string FontName = "Helvetica Neue";
    public int FontSize = 9;

    // цвета
    public Color Long = Color.FromArgb(255, 46, 204, 150);
    public Color Short = Color.FromArgb(255, 224, 86, 107);
    public Color Warn = Color.FromArgb(255, 240, 190, 80);
    public Color Neutral = Color.FromArgb(255, 125, 129, 144);
    public Color Text = Color.FromArgb(255, 230, 232, 239);
    public Color Text2 = Color.FromArgb(255, 201, 204, 214);
    public Color Muted = Color.FromArgb(255, 125, 129, 144);
    public Color Bg = Color.FromArgb(255, 21, 22, 27);
    public Color CardBg = Color.FromArgb(255, 28, 29, 35);
    public Color Border = Color.FromArgb(255, 45, 48, 56);
    public Color Divider = Color.FromArgb(255, 36, 38, 46);
    public Color Track = Color.FromArgb(255, 34, 36, 43);

    // геометрия панелей
    public int ButtonSize = 40;          // зона нажатия кнопки (px)
    public int PadX = 18;                // отступ содержимого панели по горизонтали
    public int PadY = 16;                // по вертикали
    public int PanelMinWidth = 380;      // минимум для читаемости (масштабируется с FontSize)
    public int MaxHeightPct = 70;        // панель не выше этой доли графика
    public bool Shadow = true;

    // линии на графике
    public int LineWidth = 1;
    public int LineWidthBold = 3;

    // ---------- шрифты (собираются из FontName / FontSize) ----------

    public RenderFont FontXS = null!;    // FontSize − 2: подписи-метки (MACRO, CONFIDENCE)
    public RenderFont FontS = null!;     // FontSize − 1: второстепенный текст
    public RenderFont Font = null!;      // FontSize: основной текст
    public RenderFont FontB = null!;     // FontSize + 2: крупные значения

    /// <summary>Номер версии — меняется при каждой перезагрузке; удобно, чтобы пересобрать свои кэши.</summary>
    public int Version { get; private set; }

    /// <summary>Минимальная ширина панели с учётом размера шрифта.</summary>
    public int ScaledMinWidth => (int)Math.Round(PanelMinWidth * Math.Max(1.0, FontSize / 9.0));

    private void BuildFonts()
    {
        FontXS = new RenderFont(FontName, Math.Max(6, FontSize - 2));
        FontS = new RenderFont(FontName, Math.Max(6, FontSize - 1));
        Font = new RenderFont(FontName, FontSize);
        FontB = new RenderFont(FontName, FontSize + 2);
    }

    // ---------- загрузка ----------

    private static readonly object Lock = new();
    private static Theme? _current;
    private static DateTime _lastCheck = DateTime.MinValue;
    private static DateTime _loadedStamp = DateTime.MinValue;
    private static string _loadedFrom = "";
    private static DateTime _lastRemote = DateTime.MinValue;
    private static bool _remoteBusy;
    private static int _version;

    /// <summary>Текущая тема. Файл перепроверяется не чаще раза в 2 секунды.</summary>
    public static Theme Current
    {
        get
        {
            lock (Lock)
            {
                if (_current != null && (DateTime.UtcNow - _lastCheck).TotalSeconds < 2)
                    return _current;

                _lastCheck = DateTime.UtcNow;

                var path = File.Exists(LocalPath) ? LocalPath : File.Exists(RemoteCachePath) ? RemoteCachePath : "";
                var stamp = path.Length > 0 ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;

                if (_current == null || path != _loadedFrom || stamp != _loadedStamp)
                {
                    // битый JSON (например, файл сохраняется прямо сейчас) — остаёмся на прошлой теме
                    var loaded = Load(path);

                    if (loaded != null || _current == null)
                    {
                        _current = loaded ?? Defaults();
                        _current.Version = ++_version;
                    }

                    _loadedFrom = path;
                    _loadedStamp = stamp;
                }

                // локального файла нет — держим свежей копию из репозитория
                if (!File.Exists(LocalPath))
                    RefreshRemote();

                return _current;
            }
        }
    }

    /// <summary>Перечитать тему прямо сейчас (например, по кнопке).</summary>
    public static void Reload()
    {
        lock (Lock)
        {
            _lastCheck = DateTime.MinValue;
            _loadedStamp = DateTime.MinValue;
            _lastRemote = DateTime.MinValue;
        }
    }

    /// <summary>Создать локальный trading_theme.json из текущих значений — чтобы было что править.</summary>
    public static void ExportLocal()
    {
        try
        {
            if (File.Exists(LocalPath))
                return;

            var src = File.Exists(RemoteCachePath) ? File.ReadAllText(RemoteCachePath) : null;
            File.WriteAllText(LocalPath, src ?? DefaultJson);
            Reload();
        }
        catch
        {
            // нет доступа к диску — остаёмся на текущей теме
        }
    }

    private static void RefreshRemote()
    {
        if (_remoteBusy || (DateTime.UtcNow - _lastRemote).TotalMinutes < 60)
            return;

        _remoteBusy = true;
        _lastRemote = DateTime.UtcNow;

        Task.Run(async () =>
        {
            try
            {
                var json = await Net.GetText($"{RemoteUrl}?t={DateTime.UtcNow.Ticks}");

                if (json != null && IsJson(json))
                {
                    var old = File.Exists(RemoteCachePath) ? File.ReadAllText(RemoteCachePath) : "";

                    if (old != json)
                        File.WriteAllText(RemoteCachePath, json);   // смена mtime → тема перечитается сама
                }
            }
            catch
            {
                // офлайн — работаем с кэшем / умолчаниями
            }
            finally
            {
                _remoteBusy = false;
            }
        });
    }

    private static bool IsJson(string s)
    {
        try
        {
            using var _ = JsonDocument.Parse(s);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Theme Defaults()
    {
        var t = new Theme();
        t.BuildFonts();
        return t;
    }

    private static Theme? Load(string path)
    {
        var t = new Theme();

        try
        {
            if (path.Length > 0)
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
                var r = doc.RootElement;

                t.FontName = Str(r, "font", t.FontName);
                t.FontSize = Int(r, "fontSize", t.FontSize, 6, 24);

                if (r.TryGetProperty("colors", out var c))
                {
                    t.Long = Col(c, "long", t.Long);
                    t.Short = Col(c, "short", t.Short);
                    t.Warn = Col(c, "warn", t.Warn);
                    t.Neutral = Col(c, "neutral", t.Neutral);
                    t.Text = Col(c, "text", t.Text);
                    t.Text2 = Col(c, "text2", t.Text2);
                    t.Muted = Col(c, "muted", t.Muted);
                    t.Bg = Col(c, "bg", t.Bg);
                    t.CardBg = Col(c, "card", t.CardBg);
                    t.Border = Col(c, "border", t.Border);
                    t.Divider = Col(c, "divider", t.Divider);
                    t.Track = Col(c, "track", t.Track);
                }

                if (r.TryGetProperty("panel", out var p))
                {
                    t.ButtonSize = Int(p, "buttonSize", t.ButtonSize, 24, 80);
                    t.PadX = Int(p, "padX", t.PadX, 4, 60);
                    t.PadY = Int(p, "padY", t.PadY, 4, 60);
                    t.PanelMinWidth = Int(p, "minWidth", t.PanelMinWidth, 200, 1200);
                    t.MaxHeightPct = Int(p, "maxHeightPct", t.MaxHeightPct, 20, 100);
                    t.Shadow = Bool(p, "shadow", t.Shadow);
                }

                if (r.TryGetProperty("lines", out var l))
                {
                    t.LineWidth = Int(l, "width", t.LineWidth, 1, 10);
                    t.LineWidthBold = Int(l, "widthBold", t.LineWidthBold, 1, 12);
                }
            }
        }
        catch
        {
            return null;                                // битый JSON — вызывающий решит, что показать
        }

        t.BuildFonts();
        return t;
    }

    private static string Str(JsonElement e, string k, string def) =>
        e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String && v.GetString() is { Length: > 0 } s ? s : def;

    private static int Int(JsonElement e, string k, int def, int min, int max) =>
        e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i) ? Math.Clamp(i, min, max) : def;

    private static bool Bool(JsonElement e, string k, bool def) =>
        e.TryGetProperty(k, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : def;

    // "#RRGGBB" или "#AARRGGBB"
    private static Color Col(JsonElement e, string k, Color def)
    {
        if (!e.TryGetProperty(k, out var v) || v.ValueKind != JsonValueKind.String)
            return def;

        var s = (v.GetString() ?? "").Trim().TrimStart('#');

        if (!uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var n))
            return def;

        return s.Length switch
        {
            6 => Color.FromArgb(255, (int)(n >> 16) & 255, (int)(n >> 8) & 255, (int)n & 255),
            8 => Color.FromArgb((int)(n >> 24) & 255, (int)(n >> 16) & 255, (int)(n >> 8) & 255, (int)n & 255),
            _ => def
        };
    }

    // на случай, если нет ни локального файла, ни сети — то же, что atas/theme.json в репозитории
    private const string DefaultJson = """
    {
      "font": "Helvetica Neue",
      "fontSize": 9,
      "colors": {
        "long": "#2ECC96", "short": "#E0566B", "warn": "#F0BE50", "neutral": "#7D8190",
        "text": "#E6E8EF", "text2": "#C9CCD6", "muted": "#7D8190",
        "bg": "#15161B", "card": "#1C1D23", "border": "#2D3038", "divider": "#24262E", "track": "#22242B"
      },
      "panel": { "buttonSize": 40, "padX": 18, "padY": 16, "minWidth": 380, "maxHeightPct": 70, "shadow": true },
      "lines": { "width": 1, "widthBold": 3 }
    }
    """;
}
