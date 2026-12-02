// TradingShared · Feed — HTTP, кэш на диске, «лог за сегодня» и автообновление по таймеру.
//
//   var url = DailyLog.TodayUrl("https://raw.githubusercontent.com/sunday10morning/macro-feed/main/data");   // .../Market_Log_2026-12-02.md
//   var md  = await Net.GetText(url);                     // null, если файла нет (404) или ошибка ответа
//   Cache.Write("MacroDesk", "last.md", md);  Cache.Read("MacroDesk", "last.md");
//   DailyLog.IsToday("2026-12-02");
//
//   _refresher = new Refresher(() => RefreshMinutes, () => StartFetch());   // проверка раз в минуту, без новых тиков
//   _refresher.Touch();                                   // отметить, что только что загрузили
//   _refresher.Dispose();                                 // в OnDispose

namespace TradingShared;

using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

internal static class Net
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(25) };

    /// <summary>GET как текст. null — не 2xx (например, файла ещё нет). Сетевые ошибки — исключение.</summary>
    public static async Task<string?> GetText(string url)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd("ATAS-TradingShared/1.0");
        using var resp = await Http.SendAsync(req);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadAsStringAsync() : null;
    }

    /// <summary>Добавить ?t=… чтобы обойти кэш raw.githubusercontent.</summary>
    public static string NoCache(string url) => url + (url.Contains('?') ? "&" : "?") + "t=" + DateTime.UtcNow.Ticks;
}

internal static class Cache
{
    /// <summary>~/Documents/ATAS/&lt;indicator&gt;/ — своя папка у каждого индикатора.</summary>
    public static string Dir(string indicator)
    {
        var d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ATAS", indicator);
        Directory.CreateDirectory(d);
        return d;
    }

    public static string? Read(string indicator, string file)
    {
        try
        {
            var p = Path.Combine(Dir(indicator), file);
            return File.Exists(p) ? File.ReadAllText(p) : null;
        }
        catch
        {
            return null;
        }
    }

    public static DateTime Stamp(string indicator, string file)
    {
        try
        {
            var p = Path.Combine(Dir(indicator), file);
            return File.Exists(p) ? File.GetLastWriteTime(p) : DateTime.MinValue;
        }
        catch
        {
            return DateTime.MinValue;
        }
    }

    public static void Write(string indicator, string file, string text)
    {
        try
        {
            File.WriteAllText(Path.Combine(Dir(indicator), file), text);
        }
        catch
        {
            // нет доступа к диску — не критично
        }
    }
}

internal static class DailyLog
{
    public const string FeedUrl = "https://raw.githubusercontent.com/sunday10morning/macro-feed/main/data";

    /// <summary>Имя файла лога за дату: Market_Log_yyyy-MM-dd.md</summary>
    public static string FileName(DateTime day) => $"Market_Log_{day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.md";

    /// <summary>URL лога за сегодня (локальная дата).</summary>
    public static string TodayUrl(string baseUrl = FeedUrl) => $"{baseUrl.TrimEnd('/')}/{FileName(DateTime.Now.Date)}";

    /// <summary>Дата из лога ("2026-12-02") — сегодняшняя?</summary>
    public static bool IsToday(string? date) =>
        DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) && d.Date == DateTime.Now.Date;

    /// <summary>Подпись даты для футера: «Wed, 2 Dec».</summary>
    public static string Label(DateTime d) => d.ToString("ddd, d MMM", CultureInfo.InvariantCulture);
}

/// <summary>
/// Автообновление: раз в минуту проверяет, прошло ли N минут с последней загрузки, и вызывает fetch.
/// Работает и без новых тиков (рынок закрыт / тихо). Не забудь Dispose() в OnDispose.
/// </summary>
internal sealed class Refresher : IDisposable
{
    private readonly Func<int> _minutes;
    private readonly Action _fetch;
    private Timer? _timer;

    public DateTime LastRun { get; private set; } = DateTime.MinValue;

    public Refresher(Func<int> minutes, Action fetch, int checkSeconds = 60)
    {
        _minutes = minutes;
        _fetch = fetch;
        _timer = new Timer(_ => Tick(), null, TimeSpan.FromSeconds(checkSeconds), TimeSpan.FromSeconds(checkSeconds));
    }

    /// <summary>Пора ли обновлять.</summary>
    public bool Due => (DateTime.UtcNow - LastRun).TotalMinutes >= Math.Max(1, _minutes());

    /// <summary>Отметить запуск загрузки (сбрасывает отсчёт).</summary>
    public void Touch() => LastRun = DateTime.UtcNow;

    /// <summary>Сбросить отсчёт — следующая проверка сразу загрузит.</summary>
    public void Reset() => LastRun = DateTime.MinValue;

    private void Tick()
    {
        try
        {
            if (Due)
                _fetch();
        }
        catch
        {
            // таймер не должен ронять индикатор
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _timer = null;
    }
}
