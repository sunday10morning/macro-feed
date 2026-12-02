// Шаблон индикатора на TradingShared: панель с текстом и кнопкой ⟳, стиль — из общей темы.
// Скопируй в ~/Desktop/<Name>/ вместе с Indicator.csproj (переименуй AssemblyName и класс).

namespace ATAS.Indicators.Technical;

using System;
using System.ComponentModel;
using System.Drawing;

using ATAS.Indicators;

using OFT.Rendering.Context;
using OFT.Rendering.Control;

using TradingShared;

[DisplayName("My Indicator")]
public class MyIndicator : Indicator
{
    private readonly ClickMap _ui = new();
    private int _clicks;

    public MyIndicator() : base(true)
    {
        DenyToChangePanel = true;
        EnableCustomDrawing = true;
        SubscribeToDrawingEvents(DrawingLayouts.Final);
        DataSeries[0].IsHidden = true;
    }

    protected override void OnCalculate(int bar, decimal value)
    {
    }

    protected override void OnRender(RenderContext ctx, DrawingLayouts layout)
    {
        if (ChartInfo is null)
            return;

        var t = Theme.Current;
        _ui.Clear();

        var r = new Rectangle(ChartArea.Left + 20, ChartArea.Top + 20, 260, 48);
        Ui.Panel(ctx, r, t, topHighlight: true);
        Ui.TextMid(ctx, Ui.Fit(ctx, $"Hello · clicks {_clicks}", t.Font, r.Width - t.PadX - t.ButtonSize), t.Font, t.Text, r.X + t.PadX, r.Y + r.Height / 2);

        var btn = ClickMap.RowRight(r.Right - 2, r.Y, r.Height, 1, t)[0];
        _ui.Button(ctx, btn, t, (cx, cy, c) => Ui.Refresh(ctx, cx, cy, c), () => _clicks++);
    }

    public override bool ProcessMouseMove(RenderControlMouseEventArgs e)
    {
        if (_ui.Move(e.X, e.Y))
            RedrawChart();

        return base.ProcessMouseMove(e);
    }

    public override bool ProcessMouseDown(RenderControlMouseEventArgs e)
    {
        if (e.Button == RenderControlMouseButtons.Left && _ui.Click(e.X, e.Y))
        {
            RedrawChart();
            return true;
        }

        return base.ProcessMouseDown(e);
    }
}
