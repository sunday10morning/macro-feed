// TradingShared · Ui — примитивы рисования для панелей и подписей на графике.
// Всё рисуется линиями и прямоугольниками: глифов ▾ ▴ ⟳ ↗ нет в шрифте ATAS X на Mac (выходят квадратики).
//
//   Ui.TextMid(ctx, "LONG", t.FontS, t.Long, x, yMid);       // текст по вертикальному центру
//   Ui.Fit(ctx, longName, t.Font, 120);                       // обрезка с «…»
//   Ui.Wrap(ctx, text, t.Font, width);                        // перенос по словам
//   Ui.Arrow(ctx, x, yMid, 11, Ui.Dir.Long, t.Long);           // ↗ / ↘ / —
//   Ui.Chevron(ctx, cx, cy, up: false, t.Muted);               // ▾ / ▴
//   Ui.Refresh(ctx, cx, cy, t.Muted);                          // ⟳
//   Ui.Panel(ctx, rect, t);                                    // фон + рамка + тень

namespace TradingShared;

using System;
using System.Collections.Generic;
using System.Drawing;

using OFT.Rendering.Context;
using OFT.Rendering.Tools;

internal static class Ui
{
    public enum Dir
    {
        Long,
        Short,
        None
    }

    // ---------- цвет ----------

    public static Color Alpha(Color c, int a) => Color.FromArgb(Math.Clamp(a, 0, 255), c.R, c.G, c.B);

    public static Color DirColor(Dir d, Theme t) => d == Dir.Long ? t.Long : d == Dir.Short ? t.Short : t.Neutral;

    // ---------- текст ----------

    public static int LineH(RenderContext ctx, RenderFont f) => (int)ctx.MeasureString("Ag", f).Height;

    public static int TextW(RenderContext ctx, string s, RenderFont f) => (int)ctx.MeasureString(s, f).Width;

    public static void TextMid(RenderContext ctx, string s, RenderFont f, Color c, int x, int yMid) =>
        ctx.DrawString(s, f, c, x, yMid - LineH(ctx, f) / 2);

    public static void TextCenter(RenderContext ctx, string s, RenderFont f, Color c, Rectangle r) =>
        ctx.DrawString(s, f, c, r.X + (r.Width - TextW(ctx, s, f)) / 2, r.Y + (r.Height - LineH(ctx, f)) / 2);

    public static void TextRight(RenderContext ctx, string s, RenderFont f, Color c, int xRight, int yMid) =>
        TextMid(ctx, s, f, c, xRight - TextW(ctx, s, f), yMid);

    /// <summary>Обрезать текст с «…», чтобы влез в maxW.</summary>
    public static string Fit(RenderContext ctx, string s, RenderFont f, int maxW)
    {
        if (maxW <= 0)
            return "";

        if (TextW(ctx, s, f) <= maxW)
            return s;

        var cut = s;

        while (cut.Length > 1 && TextW(ctx, cut.TrimEnd() + "…", f) > maxW)
            cut = cut[..^1];

        return cut.Length > 1 ? cut.TrimEnd() + "…" : "";
    }

    /// <summary>Перенос по словам в ширину width.</summary>
    public static List<string> Wrap(RenderContext ctx, string text, RenderFont f, int width)
    {
        var res = new List<string>();
        var cur = "";

        foreach (var w in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var probe = cur.Length == 0 ? w : cur + " " + w;

            if (TextW(ctx, probe, f) <= width)
            {
                cur = probe;
                continue;
            }

            if (cur.Length > 0)
                res.Add(cur);

            cur = w;
        }

        if (cur.Length > 0)
            res.Add(cur);

        return res;
    }

    /// <summary>Нарисовать абзац с переносом; вернуть высоту.</summary>
    public static int Para(RenderContext ctx, string text, RenderFont f, Color c, int x, int y, int width, int lineGap = 3, bool draw = true)
    {
        var lines = Wrap(ctx, text, f, width);
        var lh = LineH(ctx, f) + lineGap;

        if (draw)
            for (var i = 0; i < lines.Count; i++)
                ctx.DrawString(lines[i], f, c, x, y + i * lh);

        return lines.Count * lh;
    }

    // ---------- значки (линиями) ----------

    /// <summary>Стрелка направления ↗ / ↘ / — размером s (2 px толщиной).</summary>
    public static void Arrow(RenderContext ctx, int x, int yMid, int s, Dir d, Color c)
    {
        var pen = new RenderPen(c);
        var y = yMid - s / 2;

        for (var k = 0; k < 2; k++)
        {
            switch (d)
            {
                case Dir.Long:
                    ctx.DrawLine(pen, x + k, y + s, x + s + k, y);
                    ctx.DrawLine(pen, x + s * 2 / 5, y + k, x + s, y + k);
                    ctx.DrawLine(pen, x + s - k, y, x + s - k, y + s * 3 / 5);
                    break;
                case Dir.Short:
                    ctx.DrawLine(pen, x + k, y, x + s + k, y + s);
                    ctx.DrawLine(pen, x + s - k, y + s * 2 / 5, x + s - k, y + s);
                    ctx.DrawLine(pen, x + s * 2 / 5, y + s - k, x + s, y + s - k);
                    break;
                default:
                    ctx.DrawLine(pen, x, yMid + k, x + s, yMid + k);
                    break;
            }
        }
    }

    /// <summary>Шеврон ▾ (up = false) / ▴ (up = true), центр в (cx, cy).</summary>
    public static void Chevron(RenderContext ctx, int cx, int cy, bool up, Color c, int size = 4)
    {
        var pen = new RenderPen(c);
        var d = up ? -1 : 1;
        var h = Math.Max(2, size / 2);

        for (var k = 0; k < 2; k++)
        {
            ctx.DrawLine(pen, cx - size, cy - h * d + k * d, cx, cy + h * d + k * d);
            ctx.DrawLine(pen, cx, cy + h * d + k * d, cx + size, cy - h * d + k * d);
        }
    }

    /// <summary>Круговая стрелка ⟳ радиуса r (2 px толщиной).</summary>
    public static void Refresh(RenderContext ctx, int cx, int cy, Color c, double r = 7.5)
    {
        const double from = 20, to = 300;               // дуга по часовой, разрыв справа сверху
        const int steps = 16;
        var pen = new RenderPen(c);

        foreach (var dr in new[] { 0.0, -1.0 })
        {
            (double X, double Y) P(double deg) => (cx + (r + dr) * Math.Cos(deg * Math.PI / 180), cy + (r + dr) * Math.Sin(deg * Math.PI / 180));
            var prev = P(from);

            for (var i = 1; i <= steps; i++)
            {
                var cur = P(from + (to - from) * i / steps);
                ctx.DrawLine(pen, R(prev.X), R(prev.Y), R(cur.X), R(cur.Y));
                prev = cur;
            }
        }

        // наконечник по направлению движения
        var ta = to * Math.PI / 180;
        var tipX = cx + r * Math.Cos(ta);
        var tipY = cy + r * Math.Sin(ta);
        var (tx, ty) = (-Math.Sin(ta), Math.Cos(ta));
        var len = r * 0.7;

        foreach (var rot in new[] { 0.6, -0.6 })
        {
            var bx = -(tx * Math.Cos(rot) - ty * Math.Sin(rot));
            var by = -(tx * Math.Sin(rot) + ty * Math.Cos(rot));
            ctx.DrawLine(pen, R(tipX), R(tipY), R(tipX + bx * len), R(tipY + by * len));
        }
    }

    /// <summary>Значок «вернуть на место» ⌖.</summary>
    public static void Target(RenderContext ctx, int cx, int cy, Color c)
    {
        var p = new RenderPen(c);
        ctx.DrawRectangle(p, new Rectangle(cx - 7, cy - 7, 14, 14));
        ctx.FillRectangle(c, new Rectangle(cx - 2, cy - 2, 4, 4));
        ctx.DrawLine(p, cx, cy - 11, cx, cy - 8);
        ctx.DrawLine(p, cx, cy + 8, cx, cy + 11);
        ctx.DrawLine(p, cx - 11, cy, cx - 8, cy);
        ctx.DrawLine(p, cx + 8, cy, cx + 11, cy);
    }

    /// <summary>Крестик ✕ (закрыть / скрыть).</summary>
    public static void Close(RenderContext ctx, int cx, int cy, Color c, int s = 5)
    {
        var p = new RenderPen(c);

        for (var k = 0; k < 2; k++)
        {
            ctx.DrawLine(p, cx - s + k, cy - s, cx + s + k, cy + s);
            ctx.DrawLine(p, cx + s + k, cy - s, cx - s + k, cy + s);
        }
    }

    // ---------- элементы ----------

    /// <summary>Полоска-прогресс v ∈ [0..1] (уверенность, доля и т.п.).</summary>
    public static void Track(RenderContext ctx, Rectangle r, double v, Color c, Theme t)
    {
        ctx.FillRectangle(t.Track, r);

        if (v > 0)
            ctx.FillRectangle(Alpha(c, 215), new Rectangle(r.X, r.Y, Math.Max(1, (int)(r.Width * Math.Clamp(v, 0, 1))), r.Height));
    }

    /// <summary>Метка в рамке («SUPPORTING»), выровненная по правому краю xRight.</summary>
    public static Rectangle Tag(RenderContext ctx, int xRight, int yMid, string s, Color c, Theme t)
    {
        var w = TextW(ctx, s, t.FontS) + 16;
        var h = LineH(ctx, t.FontS) + 6;
        var r = new Rectangle(xRight - w, yMid - h / 2, w, h);
        ctx.DrawRectangle(new RenderPen(Alpha(c, 110)), r);
        ctx.DrawString(s, t.FontS, c, r.X + 8, r.Y + 3);
        return r;
    }

    /// <summary>Фон панели: мягкая тень (если включена) + заливка + рамка.</summary>
    public static void Panel(RenderContext ctx, Rectangle r, Theme t, bool topHighlight = false)
    {
        if (t.Shadow)
            ctx.FillRectangle(Color.FromArgb(6, 255, 255, 255), new Rectangle(r.X + 2, r.Y + 2, r.Width + 2, r.Height + 3));

        ctx.FillRectangle(t.Bg, r);
        ctx.DrawRectangle(new RenderPen(t.Border), r);

        if (topHighlight)
            ctx.DrawLine(new RenderPen(Color.FromArgb(9, 255, 255, 255)), r.X + 1, r.Y + 1, r.Right - 1, r.Y + 1);
    }

    /// <summary>Горизонтальный разделитель.</summary>
    public static void HLine(RenderContext ctx, int x1, int x2, int y, Theme t) =>
        ctx.DrawLine(new RenderPen(t.Divider), x1, y, x2, y);

    /// <summary>Линия толщиной w (рисуется w параллельными линиями; RenderPen без толщины).</summary>
    public static void ThickLine(RenderContext ctx, Color c, int x1, int y1, int x2, int y2, int w)
    {
        var pen = new RenderPen(c);
        var vertical = Math.Abs(x2 - x1) < Math.Abs(y2 - y1);

        for (var k = 0; k < Math.Max(1, w); k++)
        {
            var o = k - (w - 1) / 2;

            if (vertical)
                ctx.DrawLine(pen, x1 + o, y1, x2 + o, y2);
            else
                ctx.DrawLine(pen, x1, y1 + o, x2, y2 + o);
        }
    }

    private static int R(double v) => (int)Math.Round(v);
}
