using System.Drawing.Drawing2D;

namespace HotelManager;

internal static class Palette
{
    public static readonly Color TopBar = Color.FromArgb(69, 140, 190);
    public static readonly Color SideBar = Color.FromArgb(74, 166, 215);
    public static readonly Color PageLight = Color.FromArgb(196, 235, 241);
    public static readonly Color PageMint = Color.FromArgb(178, 221, 213);
    public static readonly Color RoomFree = Color.FromArgb(0, 177, 181);
    public static readonly Color RoomBusy = Color.FromArgb(244, 59, 69);
    public static readonly Color CyanButton = Color.FromArgb(8, 193, 232);
    public static readonly Color OrangeButton = Color.FromArgb(255, 167, 14);
    public static readonly Color GreenButton = Color.FromArgb(75, 206, 83);
    public static readonly Color LoginBlue = Color.FromArgb(86, 112, 237);
    public static readonly Color CancelRed = Color.FromArgb(235, 21, 57);
    public static readonly Color Text = Color.FromArgb(35, 49, 57);
}

internal static class Ui
{
    public static Font DefaultFont(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Segoe UI", size, style, GraphicsUnit.Point);
    }

    public static Font SerifFont(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Times New Roman", size, style, GraphicsUnit.Point);
    }

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = Math.Max(1, radius * 2);
        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Label Label(string text, int x, int y, int width, int height, float size = 14, FontStyle style = FontStyle.Regular)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = DefaultFont(size, style),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    public static RoundButton Button(string text, Color backColor, Color foreColor, int radius = 14)
    {
        return new RoundButton
        {
            Text = text,
            BackColor = backColor,
            ForeColor = foreColor,
            CornerRadius = radius,
            Font = DefaultFont(13, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
    }

    public static TextBox TextBox(string placeholder = "", bool password = false)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.None,
            PlaceholderText = placeholder,
            UseSystemPasswordChar = password,
            Font = DefaultFont(16),
            ForeColor = Palette.Text,
            BackColor = Color.White
        };
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.BackgroundColor = Color.FromArgb(255, 249, 242);
        grid.GridColor = Color.FromArgb(205, 225, 225);
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersDefaultCellStyle.Font = DefaultFont(12, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Palette.Text;
        grid.EnableHeadersVisualStyles = false;
        grid.DefaultCellStyle.Font = DefaultFont(11);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 128, 220);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
    }
}
