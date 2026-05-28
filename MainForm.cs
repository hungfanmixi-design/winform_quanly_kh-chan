namespace HotelManager;

public sealed class MainForm : Form
{
    private readonly Label _titleLabel;
    private readonly Label _userLabel;
    private readonly Label _shiftLabel;
    private readonly Label _clockLabel;
    private readonly Panel _contentHost;
    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly System.Windows.Forms.Timer _clockTimer = new();

    public MainForm()
    {
        Text = "Hotel CUSTOMER";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1380, 820);
        MinimumSize = new Size(1120, 690);
        Font = Ui.DefaultFont(10);
        BackColor = Palette.PageLight;

        var shell = new Panel { Dock = DockStyle.Fill, BackColor = Palette.PageLight };
        Controls.Add(shell);

        var body = new Panel { Dock = DockStyle.Fill, BackColor = Palette.PageLight };
        shell.Controls.Add(body);

        var topBar = BuildTopBar();
        shell.Controls.Add(topBar);
        topBar.BringToFront();

        var rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = Palette.PageLight };
        body.Controls.Add(rightPanel);

        var sideBar = BuildSideBar();
        body.Controls.Add(sideBar);
        sideBar.BringToFront();

        _contentHost = new Panel { Dock = DockStyle.Fill, BackColor = Palette.PageLight };
        rightPanel.Controls.Add(_contentHost);

        var statusPanel = BuildStatusPanel();
        rightPanel.Controls.Add(statusPanel);
        statusPanel.BringToFront();

        _titleLabel = (Label)topBar.Controls["TitleLabel"]!;
        _userLabel = (Label)topBar.Controls["UserLabel"]!;
        _shiftLabel = (Label)topBar.Controls["ShiftLabel"]!;
        _clockLabel = (Label)statusPanel.Controls["ClockLabel"]!;

        Navigate("rooms");
        UpdateHeader();
        UpdateClock();
        _clockTimer.Interval = 1000;
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _clockTimer.Dispose();
        base.OnFormClosed(e);
    }

    private Panel BuildTopBar()
    {
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Palette.TopBar
        };

        var menuLabel = new Label
        {
            Text = "☰",
            Font = Ui.DefaultFont(38, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(18, 6),
            Size = new Size(62, 62)
        };
        topBar.Controls.Add(menuLabel);

        var titleLabel = new Label
        {
            Name = "TitleLabel",
            Text = "Danh sách phòng",
            Font = Ui.DefaultFont(20, FontStyle.Regular),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(100, 0),
            Size = new Size(430, 76)
        };
        topBar.Controls.Add(titleLabel);

        var userLabel = new Label
        {
            Name = "UserLabel",
            Font = Ui.DefaultFont(14, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(820, 0),
            Size = new Size(285, 76)
        };
        topBar.Controls.Add(userLabel);

        var shiftLabel = new Label
        {
            Name = "ShiftLabel",
            Font = Ui.DefaultFont(14, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(1105, 0),
            Size = new Size(190, 76)
        };
        topBar.Controls.Add(shiftLabel);

        var power = new PowerButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(1302, 10),
            Size = new Size(54, 54)
        };
        power.Click += (_, _) => Close();
        topBar.Controls.Add(power);

        topBar.Resize += (_, _) =>
        {
            userLabel.Left = topBar.Width - 560;
            shiftLabel.Left = topBar.Width - 275;
            power.Left = topBar.Width - 70;
        };

        return topBar;
    }

    private Panel BuildSideBar()
    {
        var sideBar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 80,
            BackColor = Palette.SideBar
        };

        var navItems = new[]
        {
            ("rooms", "▱", "Danh sách phòng"),
            ("customers", "👥", "Khách hàng"),
            ("employees", "♙", "Nhân viên"),
            ("services", "▦", "Dịch vụ"),
            ("statistics", "▧", "Thống kê"),
            ("assignments", "▣", "Bảng phân công"),
            ("bills", "▤", "Hóa đơn")
        };

        var tip = new ToolTip();
        var y = 18;
        foreach (var (key, icon, title) in navItems)
        {
            var button = new Button
            {
                Text = icon,
                Tag = key,
                Location = new Point(0, y),
                Size = new Size(80, 70),
                FlatStyle = FlatStyle.Flat,
                BackColor = Palette.SideBar,
                ForeColor = Color.White,
                Font = Ui.DefaultFont(27, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => Navigate(key);
            tip.SetToolTip(button, title);
            _navButtons[key] = button;
            sideBar.Controls.Add(button);
            y += 80;
        }

        return sideBar;
    }

    private Panel BuildStatusPanel()
    {
        var statusPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            BackColor = Palette.TopBar
        };

        var accent = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 8,
            BackColor = Color.FromArgb(48, 225, 205)
        };
        statusPanel.Controls.Add(accent);

        var clockLabel = new Label
        {
            Name = "ClockLabel",
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            BackColor = Color.White,
            ForeColor = Palette.Text,
            Font = Ui.DefaultFont(10),
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(1040, 12),
            Size = new Size(206, 30)
        };
        statusPanel.Controls.Add(clockLabel);
        statusPanel.Resize += (_, _) => clockLabel.Left = statusPanel.Width - 230;

        return statusPanel;
    }

    private void Navigate(string key)
    {
        _contentHost.Controls.Clear();
        UserControl page;
        var title = "Danh sách phòng";

        switch (key)
        {
            case "customers":
                page = SimpleGridPage.CreateCustomersPage();
                title = "Khách hàng";
                break;
            case "employees":
                page = SimpleGridPage.CreateEmployeesPage();
                title = "Nhân viên";
                break;
            case "services":
                page = SimpleGridPage.CreateServicesPage();
                title = "Dịch vụ";
                break;
            case "statistics":
                page = new StatisticsPage();
                title = "Thống kê";
                break;
            case "assignments":
                page = new AssignmentPage();
                title = "Bảng phân công";
                break;
            case "bills":
                page = new BillsPage();
                title = "Hóa đơn";
                break;
            default:
                page = new RoomsPage();
                key = "rooms";
                title = "Danh sách phòng";
                break;
        }

        page.Dock = DockStyle.Fill;
        _contentHost.Controls.Add(page);
        _titleLabel.Text = title;
        SetSelectedNav(key);
    }

    private void SetSelectedNav(string key)
    {
        foreach (var (navKey, button) in _navButtons)
        {
            button.BackColor = navKey == key ? Color.FromArgb(54, 137, 184) : Palette.SideBar;
        }
    }

    private void UpdateHeader()
    {
        _userLabel.Text = $"♟  {AppData.CurrentRole}: {AppData.CurrentManager}";
        _shiftLabel.Text = $"▣  Ca làm việc:\n     {AppData.CurrentShift}";
    }

    private void UpdateClock()
    {
        _clockLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
    }
}
