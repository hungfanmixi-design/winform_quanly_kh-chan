namespace HotelManager;

public static class UITheme
{
    public static readonly Color Navy = Color.FromArgb(11, 31, 54);
    public static readonly Color NavySoft = Color.FromArgb(19, 44, 73);
    public static readonly Color Blue = Color.FromArgb(47, 111, 237);
    public static readonly Color White = Color.White;
    public static readonly Color PageBg = Color.FromArgb(244, 247, 251);
    public static readonly Color Border = Color.FromArgb(221, 229, 240);
    public static readonly Color Green = Color.FromArgb(32, 178, 107);
    public static readonly Color Red = Color.FromArgb(229, 72, 77);
    public static readonly Color Orange = Color.FromArgb(245, 158, 11);
    public static readonly Color Purple = Color.FromArgb(139, 92, 246);
    public static readonly Color Gold = Color.FromArgb(208, 154, 70);
    public static readonly Color Text = Color.FromArgb(29, 43, 59);
    public static readonly Color Muted = Color.FromArgb(102, 118, 135);
    public static readonly Color FieldBg = Color.FromArgb(248, 251, 254);
    public static readonly Color DisabledBg = Color.FromArgb(230, 235, 242);
    public static readonly Color DisabledText = Color.FromArgb(140, 155, 170);

    public static Font Font(float size, FontStyle style = FontStyle.Regular)
    {
        return new Font("Segoe UI", size, style, GraphicsUnit.Point);
    }

    public static void ApplyFormTheme(Form form)
    {
        form.StartPosition = form.Owner is null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
        form.BackColor = PageBg;
        form.Font = Font(10);
        form.MinimumSize = new Size(Math.Min(760, form.Width), Math.Min(520, form.Height));
    }

    public static void StylePanel(Panel pnl)
    {
        pnl.BackColor = White;
        pnl.Padding = new Padding(18);
        if (pnl is RoundedPanel rounded)
        {
            rounded.CornerRadius = 14;
            rounded.BorderColor = Border;
            rounded.BorderSize = 1;
        }
        else if (pnl is DashboardCard card)
        {
            card.CornerRadius = 16;
            card.BorderColor = Border;
            card.BorderSize = 1;
        }
    }

    public static void StyleButton(Button btn, Color backColor)
    {
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.Font = Font(10.5f, FontStyle.Bold);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
        btn.TextAlign = ContentAlignment.MiddleCenter;
        btn.MinimumSize = new Size(128, 42);
        if (btn is RoundButton round)
        {
            round.CornerRadius = 13;
        }
    }

    public static void StyleTextBox(TextBox txt)
    {
        txt.Font = Font(10.5f);
        txt.ForeColor = Text;
        txt.BackColor = FieldBg;
        txt.BorderStyle = BorderStyle.FixedSingle;
        txt.MinimumSize = new Size(80, 32);
        txt.Margin = new Padding(0, 4, 0, 0);
    }

    public static void StyleComboBox(ComboBox cbo)
    {
        cbo.Font = Font(10.5f);
        cbo.ForeColor = Text;
        cbo.BackColor = White;
        cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbo.MinimumSize = new Size(80, 32);
        cbo.Margin = new Padding(0, 4, 0, 0);
    }

    public static void StyleDataGridView(DataGridView dgv)
    {
        dgv.BorderStyle = BorderStyle.None;
        dgv.BackgroundColor = White;
        dgv.GridColor = Color.FromArgb(229, 235, 242);
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersHeight = 44;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Navy;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = White;
        dgv.ColumnHeadersDefaultCellStyle.Font = Font(10, FontStyle.Bold);
        dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        dgv.RowTemplate.Height = 40;
        dgv.DefaultCellStyle.Font = Font(10);
        dgv.DefaultCellStyle.ForeColor = Text;
        dgv.DefaultCellStyle.BackColor = White;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 235, 255);
        dgv.DefaultCellStyle.SelectionForeColor = Text;
        dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 254);
    }

    public static Label Title(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 38,
            Font = Font(20, FontStyle.Bold),
            ForeColor = Text,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    public static Label SectionTitle(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 30,
            Font = Font(12, FontStyle.Bold),
            ForeColor = Text,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    public static Label Caption(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 20,
            Font = Font(9, FontStyle.Bold),
            ForeColor = Muted,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    public static RoundedPanel Card(int padding = 20)
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = White,
            CornerRadius = 14,
            BorderColor = Border,
            BorderSize = 1,
            Padding = new Padding(padding)
        };
        return card;
    }

    public static RoundButton Button(string text, Color color, int width = 150)
    {
        var button = Ui.Button(text, color, White, 13);
        button.Size = new Size(width, 44);
        button.MinimumSize = new Size(width, 44);
        StyleButton(button, color);
        return button;
    }

    public static TextBox SearchBox(string placeholder)
    {
        var box = new TextBox
        {
            PlaceholderText = placeholder,
            BorderStyle = BorderStyle.FixedSingle,
            Font = Font(10.5f),
            ForeColor = Text,
            BackColor = White,
            Height = 34
        };
        return box;
    }

    public static TableLayoutPanel FormGrid(int columns, int rows)
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = columns,
            RowCount = rows,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };
        for (var i = 0; i < columns; i++)
        {
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        }
        for (var i = 0; i < rows; i++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
        }
        return table;
    }
}
