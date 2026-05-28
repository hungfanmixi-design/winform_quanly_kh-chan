using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace HotelManager;

public class RoundedPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 18;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.Transparent;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BorderSize { get; set; }

    public RoundedPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new SolidBrush(ResolveSurfaceBackColor(this));
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Ui.RoundedRect(rect, CornerRadius);
        using var fill = new SolidBrush(BackColor);
        e.Graphics.FillPath(fill, path);

        if (BorderSize > 0)
        {
            using var pen = new Pen(BorderColor, BorderSize);
            e.Graphics.DrawPath(pen, path);
        }

        base.OnPaint(e);
    }

    private static Color ResolveSurfaceBackColor(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent.BackColor != Color.Transparent)
            {
                return parent.BackColor;
            }
        }

        return SystemColors.Control;
    }
}

public class RoundButton : Button
{
    private bool _hovered;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 16;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.Transparent;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BorderSize { get; set; }

    public RoundButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width > 0 && Height > 0)
        {
            using var path = Ui.RoundedRect(new Rectangle(0, 0, Width, Height), CornerRadius);
            Region = new Region(path);
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        var color = Enabled ? BackColor : Color.FromArgb(230, 235, 235);
        if (_hovered && Enabled)
        {
            color = ControlPaint.Light(color, 0.12f);
        }

        using var path = Ui.RoundedRect(rect, CornerRadius);
        using var brush = new SolidBrush(color);
        pevent.Graphics.FillPath(brush, path);

        if (BorderSize > 0)
        {
            using var pen = new Pen(BorderColor, BorderSize);
            pevent.Graphics.DrawPath(pen, path);
        }

        TextRenderer.DrawText(
            pevent.Graphics,
            Text,
            Font,
            rect,
            Enabled ? ForeColor : Color.FromArgb(140, 155, 155),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public sealed class PowerButton : RoundButton
{
    public PowerButton()
    {
        Text = "⏻";
        BackColor = Color.FromArgb(220, 71, 75);
        ForeColor = Color.White;
        Font = Ui.DefaultFont(20, FontStyle.Bold);
        CornerRadius = 28;
        BorderColor = Color.FromArgb(245, 150, 150);
        BorderSize = 2;
        Size = new Size(56, 56);
    }
}

public sealed class AvatarControl : Control
{
    public AvatarControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor,
            true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.Black, 5);
        var circle = new Rectangle(Width / 2 - 36, 24, 72, 72);
        e.Graphics.DrawEllipse(pen, circle);
        e.Graphics.DrawArc(pen, Width / 2 - 75, 72, 150, 120, 205, 130);
        e.Graphics.DrawEllipse(pen, new Rectangle(Width / 2 - 88, 8, 176, 176));
    }
}

public sealed class PoolLoginPanel : Panel
{
    public PoolLoginPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = ClientRectangle;

        using (var sky = new LinearGradientBrush(rect, Color.FromArgb(36, 81, 112), Color.FromArgb(247, 197, 136), LinearGradientMode.Vertical))
        {
            e.Graphics.FillRectangle(sky, rect);
        }

        DrawSunset(e.Graphics);
        DrawPool(e.Graphics);
        DrawChairs(e.Graphics);

        using var borderPen = new Pen(Color.FromArgb(12, 25, 35), 4);
        using var borderPath = Ui.RoundedRect(new Rectangle(2, 2, Width - 5, Height - 5), 28);
        e.Graphics.DrawPath(borderPen, borderPath);
    }

    private void DrawSunset(Graphics graphics)
    {
        using var sunBrush = new SolidBrush(Color.FromArgb(250, 190, 94));
        graphics.FillEllipse(sunBrush, Width - 190, 112, 86, 86);

        using var cloudPen = new Pen(Color.FromArgb(120, 255, 255, 255), 7);
        graphics.DrawArc(cloudPen, Width - 320, 118, 120, 40, 180, 160);
        graphics.DrawArc(cloudPen, Width - 240, 96, 170, 50, 180, 150);

        using var skyline = new SolidBrush(Color.FromArgb(80, 29, 67, 92));
        graphics.FillRectangle(skyline, 0, 214, Width, 18);
        graphics.FillRectangle(skyline, 110, 166, 18, 66);
        graphics.FillRectangle(skyline, 136, 160, 17, 72);
        graphics.FillRectangle(skyline, 360, 178, 28, 54);
    }

    private void DrawPool(Graphics graphics)
    {
        var waterRect = new Rectangle(0, 232, Width, Height - 210);
        using (var water = new LinearGradientBrush(waterRect, Color.FromArgb(80, 205, 232), Color.FromArgb(0, 134, 188), LinearGradientMode.Vertical))
        {
            graphics.FillRectangle(water, waterRect);
        }

        using var glow = new Pen(Color.FromArgb(140, 255, 255, 255), 3);
        for (var y = 270; y < Height - 40; y += 42)
        {
            graphics.DrawBezier(glow, 270, y, 390, y + 18, 520, y - 18, Width - 75, y + 12);
        }

        using var deck = new SolidBrush(Color.FromArgb(176, 142, 105));
        graphics.FillRectangle(deck, 0, Height - 82, Width, 82);
        using var deckPen = new Pen(Color.FromArgb(140, 100, 78), 2);
        for (var x = 0; x < Width; x += 42)
        {
            graphics.DrawLine(deckPen, x, Height - 82, x - 35, Height);
        }
    }

    private void DrawChairs(Graphics graphics)
    {
        for (var i = 0; i < 7; i++)
        {
            var x = 20 + i * 70;
            var y = 295 + i * 20;
            using var chairBrush = new SolidBrush(Color.FromArgb(235, 248, 252));
            using var shadowBrush = new SolidBrush(Color.FromArgb(90, 0, 0, 0));
            graphics.FillEllipse(shadowBrush, x + 8, y + 48, 92, 24);
            using var chairPath = Ui.RoundedRect(new Rectangle(x, y, 98, 42), 12);
            graphics.FillPath(chairBrush, chairPath);
            graphics.FillRectangle(chairBrush, x + 12, y + 38, 84, 32);
        }
    }
}

public sealed class RoomCardControl : UserControl
{
    private readonly Label _roomLabel;
    private readonly Label _stateLabel;
    private readonly Label _typeLabel;
    private readonly RoundButton _bookButton;
    private readonly RoundButton _actionButton;

    public Room Room { get; }
    public event Action<Room>? BookRequested;
    public event Action<Room>? CheckInRequested;
    public event Action<Room>? CheckOutRequested;

    public RoomCardControl(Room room)
    {
        Room = room;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor,
            true);
        Size = new Size(232, 218);
        Margin = new Padding(18, 14, 18, 14);
        BackColor = Color.Transparent;

        _roomLabel = CreateCardLabel(22, 22, 188, 40, 17, FontStyle.Bold);
        _stateLabel = CreateCardLabel(22, 76, 188, 38, 16, FontStyle.Regular);
        _typeLabel = CreateCardLabel(22, 130, 188, 40, 15, FontStyle.Regular);

        _bookButton = Ui.Button("Đặt", Palette.CyanButton, Palette.Text, 10);
        _bookButton.Location = new Point(18, 168);
        _bookButton.Size = new Size(104, 46);
        _bookButton.Click += (_, _) => BookRequested?.Invoke(Room);

        _actionButton = Ui.Button("", Color.White, Palette.Text, 10);
        _actionButton.Location = new Point(134, 168);
        _actionButton.Size = new Size(88, 46);
        _actionButton.Click += (_, _) =>
        {
            if (Room.State == RoomState.Available)
            {
                CheckInRequested?.Invoke(Room);
            }
            else
            {
                CheckOutRequested?.Invoke(Room);
            }
        };

        Controls.AddRange(new Control[] { _roomLabel, _stateLabel, _typeLabel, _bookButton, _actionButton });
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        _roomLabel.Text = $"Phòng:  {Room.Code}";
        _stateLabel.Text = Room.StateText;
        _typeLabel.Text = $"Loại: {Room.Type}";
        _actionButton.Text = Room.State == RoomState.Available ? "Nhận" : "Trả";
        _actionButton.ForeColor = Room.State == RoomState.Available ? Color.FromArgb(90, 174, 168) : Palette.Text;
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var brush = new SolidBrush(Parent?.BackColor ?? Palette.PageLight);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        var fillColor = Room.State == RoomState.Available ? Palette.RoomFree : Palette.RoomBusy;
        var borderColor = Room.State == RoomState.Available ? Color.FromArgb(12, 161, 158) : Color.FromArgb(189, 43, 52);

        using var path = Ui.RoundedRect(rect, 26);
        using var brush = new SolidBrush(fillColor);
        using var pen = new Pen(borderColor, 4);
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);
    }

    private static Label CreateCardLabel(int x, int y, int width, int height, float size, FontStyle style)
    {
        return new Label
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = Ui.DefaultFont(size, style),
            ForeColor = Color.FromArgb(28, 55, 59),
            BackColor = Color.Transparent,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }
}

public sealed class BarChartControl : Control
{
    private IReadOnlyList<ChartItem> _items = Array.Empty<ChartItem>();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string AxisLabel { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string UnitLabel { get; set; } = "Triệu VND";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BarColor { get; set; } = Color.FromArgb(64, 145, 230);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<ChartItem> Items
    {
        get => _items;
        set
        {
            _items = value;
            Invalidate();
        }
    }

    public BarChartControl()
    {
        BackColor = Color.White;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var background = new SolidBrush(BackColor);
        e.Graphics.FillRectangle(background, ClientRectangle);

        var plot = new Rectangle(72, 28, Width - 98, Height - 82);
        if (plot.Width <= 0 || plot.Height <= 0)
        {
            return;
        }

        using var axisPen = new Pen(Color.FromArgb(130, 130, 130), 2);
        using var gridPen = new Pen(Color.FromArgb(215, 215, 215), 1);
        using var textBrush = new SolidBrush(Palette.Text);
        using var valueBrush = new SolidBrush(Color.FromArgb(183, 95, 66));
        using var font = Ui.DefaultFont(10);
        using var valueFont = Ui.DefaultFont(10, FontStyle.Bold);

        for (var i = 0; i <= 4; i++)
        {
            var y = plot.Bottom - (plot.Height * i / 4);
            e.Graphics.DrawLine(gridPen, plot.Left, y, plot.Right, y);
        }

        e.Graphics.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
        e.Graphics.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
        e.Graphics.TranslateTransform(22, plot.Top + plot.Height / 2);
        e.Graphics.RotateTransform(-90);
        e.Graphics.DrawString(UnitLabel, Ui.DefaultFont(11, FontStyle.Bold), textBrush, -45, -9);
        e.Graphics.ResetTransform();
        e.Graphics.DrawString(AxisLabel, Ui.DefaultFont(12, FontStyle.Bold), textBrush, plot.Left + plot.Width / 2 - 35, Height - 36);

        if (_items.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "Không có dữ liệu", Ui.DefaultFont(12), plot, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        var max = Math.Max(1m, _items.Max(item => item.Value));
        var slot = Math.Max(34, plot.Width / _items.Count);
        var barWidth = Math.Min(48, slot - 18);

        for (var i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var x = plot.Left + i * slot + (slot - barWidth) / 2;
            var barHeight = (int)(plot.Height * (item.Value / max));
            var barRect = new Rectangle(x, plot.Bottom - barHeight, barWidth, barHeight);

            using var barBrush = new LinearGradientBrush(barRect, ControlPaint.Light(BarColor, 0.2f), BarColor, LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(barBrush, barRect);
            e.Graphics.DrawRectangle(Pens.SteelBlue, barRect);

            var valueText = item.Value.ToString("0.#");
            e.Graphics.DrawString(valueText, valueFont, valueBrush, x - 2, Math.Max(2, barRect.Top - 22));
            TextRenderer.DrawText(e.Graphics, item.Label, font, new Rectangle(x - 24, plot.Bottom + 4, barWidth + 48, 24), Palette.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
