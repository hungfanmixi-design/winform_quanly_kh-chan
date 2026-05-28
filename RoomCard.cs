using System.ComponentModel;

namespace HotelManager;

public sealed class RoomCard : RoundedPanel
{
    private readonly Label _roomLabel;
    private readonly Label _typeLabel;
    private readonly Label _priceLabel;
    private readonly Label _statusBadge;
    private readonly Color _normalBackColor;
    private readonly Color _normalBorderColor;
    private readonly Color _hoverBackColor;
    private bool _selected;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public RoomInfo Room { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            BorderSize = value ? 2 : 1;
            BorderColor = value ? UITheme.Blue : _normalBorderColor;
            BackColor = value ? Color.FromArgb(232, 240, 255) : _normalBackColor;
            Invalidate();
        }
    }

    public RoomCard(RoomInfo room)
    {
        Room = room;
        Size = new Size(196, 112);
        Margin = new Padding(6);
        Padding = new Padding(14, 12, 14, 12);
        CornerRadius = 14;
        Cursor = Cursors.Hand;

        var palette = GetPalette(room.TrangThai);
        _normalBackColor = palette.CardBack;
        _normalBorderColor = palette.Border;
        _hoverBackColor = palette.HoverBack;
        BackColor = _normalBackColor;
        BorderColor = _normalBorderColor;
        BorderSize = 1;

        _roomLabel = new Label
        {
            Text = $"Phòng {room.SoPhong}",
            Location = new Point(14, 10),
            Size = new Size(168, 28),
            Font = UITheme.Font(15, FontStyle.Bold),
            ForeColor = UITheme.Navy,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
        Controls.Add(_roomLabel);

        _statusBadge = new Label
        {
            Text = room.TrangThai,
            Location = new Point(14, 84),
            Size = new Size(108, 22),
            Font = UITheme.Font(8.5f, FontStyle.Bold),
            ForeColor = palette.BadgeFore,
            BackColor = palette.BadgeBack,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true
        };
        Controls.Add(_statusBadge);

        _typeLabel = new Label
        {
            Text = room.TenLoaiPhong,
            Location = new Point(14, 42),
            Size = new Size(168, 20),
            Font = UITheme.Font(10),
            ForeColor = UITheme.Muted,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
        Controls.Add(_typeLabel);

        _priceLabel = new Label
        {
            Text = $"{room.GiaPhong.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"))} đ",
            Location = new Point(14, 62),
            Size = new Size(168, 22),
            Font = UITheme.Font(11, FontStyle.Bold),
            ForeColor = UITheme.Text,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
        Controls.Add(_priceLabel);

        UpdateBadgeRegion();
        RegisterClick(this);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        if (!Selected)
        {
            BackColor = _hoverBackColor;
        }
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (!ClientRectangle.Contains(PointToClient(Cursor.Position)) && !Selected)
        {
            BackColor = _normalBackColor;
        }
        base.OnMouseLeave(e);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        if (_statusBadge is null || _roomLabel is null || _typeLabel is null || _priceLabel is null)
        {
            return;
        }

        _statusBadge.Width = Math.Min(118, Width - 28);
        _roomLabel.Width = Width - 28;
        _typeLabel.Width = Width - 28;
        _priceLabel.Width = Width - 28;
        UpdateBadgeRegion();
    }

    private void UpdateBadgeRegion()
    {
        if (_statusBadge.Width <= 0 || _statusBadge.Height <= 0)
        {
            return;
        }

        using var path = Ui.RoundedRect(new Rectangle(0, 0, _statusBadge.Width, _statusBadge.Height), 12);
        _statusBadge.Region = new Region(path);
    }

    private void RegisterClick(Control control)
    {
        control.Click += (_, _) =>
        {
            if (control != this)
            {
                OnClick(EventArgs.Empty);
            }
        };

        foreach (Control child in control.Controls)
        {
            RegisterClick(child);
        }
    }

    private static RoomPalette GetPalette(string status)
    {
        return status switch
        {
            "Trống" => new RoomPalette(
                Color.FromArgb(240, 253, 244),
                Color.FromArgb(187, 247, 208),
                Color.FromArgb(220, 252, 231),
                Color.FromArgb(22, 101, 52),
                Color.FromArgb(232, 248, 238)),
            "Đang sử dụng" => new RoomPalette(
                Color.FromArgb(254, 242, 242),
                Color.FromArgb(254, 202, 202),
                Color.FromArgb(254, 226, 226),
                Color.FromArgb(185, 28, 28),
                Color.FromArgb(255, 235, 235)),
            "Đã đặt" => new RoomPalette(
                Color.FromArgb(255, 247, 237),
                Color.FromArgb(253, 186, 116),
                Color.FromArgb(255, 237, 213),
                Color.FromArgb(194, 65, 12),
                Color.FromArgb(255, 241, 224)),
            "Bảo trì" => new RoomPalette(
                Color.FromArgb(249, 250, 251),
                Color.FromArgb(209, 213, 219),
                Color.FromArgb(229, 231, 235),
                Color.FromArgb(75, 85, 99),
                Color.FromArgb(243, 244, 246)),
            _ => new RoomPalette(
                Color.White,
                UITheme.Border,
                Color.FromArgb(232, 240, 255),
                UITheme.Blue,
                Color.FromArgb(248, 251, 254))
        };
    }

    private readonly record struct RoomPalette(
        Color CardBack,
        Color Border,
        Color BadgeBack,
        Color BadgeFore,
        Color HoverBack);
}
