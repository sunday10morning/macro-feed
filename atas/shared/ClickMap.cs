// TradingShared · ClickMap — кликабельные зоны, hover и кнопки-иконки для панелей на графике.
//
// В индикаторе:
//   private readonly ClickMap _ui = new();
//
//   OnRender:        _ui.Clear();  ...  if (_ui.IconButton(ctx, rect, t, out var c)) { Ui.Refresh(ctx, cx, cy, c); }  _ui.Add(rect, () => ...);
//   ProcessMouseMove: if (_ui.Move(e.X, e.Y)) RedrawChart();  return base.ProcessMouseMove(e);
//   ProcessMouseDown: if (e.Button == RenderControlMouseButtons.Left && _ui.Click(e.X, e.Y)) { RedrawChart(); return true; }

namespace TradingShared;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

using OFT.Rendering.Context;

internal sealed class ClickMap
{
    private readonly List<(Rectangle R, Action A)> _zones = new();
    private bool _wasIn;

    public int MouseX { get; private set; } = -10000;
    public int MouseY { get; private set; } = -10000;

    /// <summary>Пока true — hover не подсвечивается (например, во время перетаскивания панели).</summary>
    public bool Suspended { get; set; }

    /// <summary>Очистить зоны — в начале каждого OnRender.</summary>
    public void Clear() => _zones.Clear();

    public void Add(Rectangle r, Action a) => _zones.Add((r, a));

    public bool Hover(Rectangle r) => !Suspended && r.Contains(MouseX, MouseY);

    public bool Contains(int x, int y) => _zones.Any(z => z.R.Contains(x, y));

    /// <summary>Запомнить курсор. true — нужна перерисовка (курсор вошёл в зону или вышел из неё).</summary>
    public bool Move(int x, int y, Rectangle? extra = null)
    {
        MouseX = x;
        MouseY = y;
        var inNow = Contains(x, y) || (extra?.Contains(x, y) ?? false);
        var redraw = inNow || _wasIn;
        _wasIn = inNow;
        return redraw;
    }

    /// <summary>Выполнить действие зоны под курсором. true — клик обработан.</summary>
    public bool Click(int x, int y)
    {
        // с конца: то, что нарисовано позже, лежит сверху
        for (var i = _zones.Count - 1; i >= 0; i--)
        {
            if (!_zones[i].R.Contains(x, y))
                continue;

            _zones[i].A();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Фон кнопки-иконки: при наведении подсвечивается. Возвращает цвет для значка (Text при hover, иначе Muted).
    /// Зону клика добавь сам через Add(rect, ...) — или используй Button().
    /// </summary>
    public Color IconColor(RenderContext ctx, Rectangle r, Theme t, bool active = false)
    {
        var hov = Hover(r);

        if (hov)
            ctx.FillRectangle(Ui.Alpha(t.Text, 22), r);

        return active ? t.Warn : hov ? t.Text : t.Muted;
    }

    /// <summary>Кнопка-иконка: подсветка + зона клика. draw получает (центр X, центр Y, цвет).</summary>
    public void Button(RenderContext ctx, Rectangle r, Theme t, Action<int, int, Color> draw, Action onClick, bool active = false)
    {
        var c = IconColor(ctx, r, t, active);
        draw(r.X + r.Width / 2, r.Y + r.Height / 2, c);
        Add(r, onClick);
    }

    /// <summary>Ряд кнопок справа налево от xRight: возвращает прямоугольники (размер — t.ButtonSize).</summary>
    public static List<Rectangle> RowRight(int xRight, int yTop, int height, int count, Theme t)
    {
        var res = new List<Rectangle>();
        var w = t.ButtonSize;
        var x = xRight - count * w;

        for (var i = 0; i < count; i++)
            res.Add(new Rectangle(x + i * w + 2, yTop + 4, w - 4, height - 8));

        return res;
    }
}
