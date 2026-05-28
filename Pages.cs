namespace HotelManager;

public sealed class RoomsPage : UserControl
{
    private readonly FlowLayoutPanel _roomFlow;

    public RoomsPage()
    {
        BackColor = Palette.PageLight;

        var topBand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 78,
            BackColor = Palette.PageMint
        };

        _roomFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            BackColor = Palette.PageLight,
            Padding = new Padding(26, 18, 26, 18)
        };

        Controls.Add(_roomFlow);
        Controls.Add(topBand);
        LoadRooms();
    }

    private void LoadRooms()
    {
        _roomFlow.SuspendLayout();
        _roomFlow.Controls.Clear();

        foreach (var room in AppData.Rooms)
        {
            var card = new RoomCardControl(room);
            card.BookRequested += OpenBooking;
            card.CheckInRequested += OpenBooking;
            card.CheckOutRequested += OpenCheckout;
            _roomFlow.Controls.Add(card);
        }

        _roomFlow.ResumeLayout();
    }

    private void OpenBooking(Room room)
    {
        using var form = new BookingForm(room);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
        {
            LoadRooms();
        }
    }

    private void OpenCheckout(Room room)
    {
        if (room.CurrentBooking is null)
        {
            MessageBox.Show("Phòng chưa có khách để trả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new CheckOutForm(room);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
        {
            LoadRooms();
        }
    }
}

public sealed class AssignmentPage : UserControl
{
    private readonly DateTimePicker _startPicker;
    private readonly DateTimePicker _endPicker;
    private readonly ComboBox _shiftCombo;
    private readonly DataGridView _employeeGrid;
    private readonly DataGridView _assignedGrid;
    private NumericUpDown _managerCount = null!;
    private NumericUpDown _receptionCount = null!;
    private NumericUpDown _cleanerCount = null!;

    public AssignmentPage()
    {
        BackColor = Color.FromArgb(61, 203, 198);
        Padding = new Padding(22, 18, 22, 18);

        _startPicker = CreateDatePicker(new Point(116, 20));
        _endPicker = CreateDatePicker(new Point(404, 20));
        _shiftCombo = new ComboBox
        {
            Location = new Point(720, 20),
            Size = new Size(170, 34),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Ui.DefaultFont(12)
        };
        _shiftCombo.Items.AddRange(new object[] { "6h-10h", "10h-14h", "14h-18h", "18h-22h" });
        _shiftCombo.SelectedIndex = 0;

        Controls.Add(Ui.Label("Ngày bắt đầu", 0, 18, 118, 34, 12, FontStyle.Bold));
        Controls.Add(_startPicker);
        Controls.Add(Ui.Label("Ngày kết thúc", 285, 18, 122, 34, 12, FontStyle.Bold));
        Controls.Add(_endPicker);
        Controls.Add(Ui.Label("Ca làm việc", 606, 18, 120, 34, 12, FontStyle.Bold));
        Controls.Add(_shiftCombo);

        _employeeGrid = CreateGrid(new Point(0, 62), new Size(470, 270));
        _assignedGrid = CreateGrid(new Point(620, 62), new Size(520, 270));
        Controls.Add(_employeeGrid);
        Controls.Add(_assignedGrid);

        var assignButton = CreateArrowButton(">", 506, 132);
        assignButton.Click += (_, _) => AssignSelected();
        var removeButton = CreateArrowButton("<", 506, 212);
        removeButton.Click += (_, _) => RemoveSelected();
        Controls.Add(assignButton);
        Controls.Add(removeButton);

        var renumber = new CheckBox
        {
            Text = "Đánh lại số thứ tự cho nhân viên",
            Location = new Point(62, 356),
            Size = new Size(330, 38),
            Font = Ui.DefaultFont(12, FontStyle.Bold),
            BackColor = Color.Transparent,
            ForeColor = Palette.Text
        };
        Controls.Add(renumber);

        var showButton = Ui.Button("Hiện danh sách", Palette.OrangeButton, Color.White, 2);
        showButton.Location = new Point(420, 354);
        showButton.Size = new Size(150, 40);
        showButton.Click += (_, _) => RefreshTables();
        Controls.Add(showButton);

        var clearButton = Ui.Button("Xóa hiển thị", Palette.OrangeButton, Color.White, 2);
        clearButton.Location = new Point(580, 354);
        clearButton.Size = new Size(150, 40);
        clearButton.Click += (_, _) => _assignedGrid.DataSource = null;
        Controls.Add(clearButton);

        var assignNowButton = Ui.Button("Phân công", Palette.OrangeButton, Color.White, 2);
        assignNowButton.Location = new Point(740, 354);
        assignNowButton.Size = new Size(150, 40);
        assignNowButton.Click += (_, _) => AssignSelected();
        Controls.Add(assignNowButton);

        BuildShiftEditor();
        RefreshTables();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        _assignedGrid.Width = Math.Max(420, Width - _assignedGrid.Left - 28);
        _employeeGrid.Height = Math.Min(320, Math.Max(240, Height / 2 - 90));
        _assignedGrid.Height = _employeeGrid.Height;
    }

    private void BuildShiftEditor()
    {
        var baseY = 440;
        Controls.Add(Ui.Label("Tùy chỉnh", 18, baseY + 28, 150, 34, 13, FontStyle.Bold));
        Controls.Add(Ui.Label("Từ", 160, baseY, 100, 34, 13, FontStyle.Bold));
        Controls.Add(Ui.Label("Đến", 160, baseY + 54, 100, 34, 13, FontStyle.Bold));
        Controls.Add(Ui.Label("Thời lượng", 160, baseY + 108, 120, 34, 13, FontStyle.Bold));

        var fromPicker = CreateTimePicker(new Point(275, baseY));
        var toPicker = CreateTimePicker(new Point(275, baseY + 54));
        var durationBox = new TextBox
        {
            Location = new Point(292, baseY + 110),
            Size = new Size(100, 30),
            Font = Ui.DefaultFont(12),
            Text = "4"
        };
        Controls.Add(fromPicker);
        Controls.Add(toPicker);
        Controls.Add(durationBox);

        Controls.Add(Ui.Label("Quản lý", 640, baseY, 130, 34, 13, FontStyle.Bold));
        Controls.Add(Ui.Label("Lễ tân", 640, baseY + 54, 130, 34, 13, FontStyle.Bold));
        Controls.Add(Ui.Label("Lao công", 640, baseY + 108, 130, 34, 13, FontStyle.Bold));

        _managerCount = CreateCounter(new Point(785, baseY));
        _receptionCount = CreateCounter(new Point(785, baseY + 54));
        _cleanerCount = CreateCounter(new Point(785, baseY + 108));
        Controls.Add(_managerCount);
        Controls.Add(_receptionCount);
        Controls.Add(_cleanerCount);

        var addButton = Ui.Button("Thêm ca", Palette.CyanButton, Color.White, 2);
        addButton.Location = new Point(290, baseY + 185);
        addButton.Size = new Size(130, 42);
        addButton.Click += (_, _) => MessageBox.Show("Đã thêm ca mẫu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Controls.Add(addButton);

        var updateButton = Ui.Button("Cập nhật", Palette.CyanButton, Color.White, 2);
        updateButton.Location = new Point(430, baseY + 185);
        updateButton.Size = new Size(130, 42);
        updateButton.Click += (_, _) => MessageBox.Show("Đã cập nhật thông tin ca.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Controls.Add(updateButton);

        var deleteButton = Ui.Button("Xóa", Palette.CyanButton, Color.White, 2);
        deleteButton.Location = new Point(570, baseY + 185);
        deleteButton.Size = new Size(130, 42);
        deleteButton.Click += (_, _) => RemoveSelected();
        Controls.Add(deleteButton);
    }

    private void RefreshTables()
    {
        _employeeGrid.DataSource = AppData.Employees
            .Select(employee => new
            {
                ID = employee.Id,
                Họ_và_tên = employee.FullName,
                Chức_vụ = employee.Role
            })
            .ToList();

        _assignedGrid.DataSource = AppData.Assignments
            .Select(assignment => new
            {
                ID_NV = assignment.Employee.Id,
                Tên_Nhân_viên = assignment.Employee.FullName,
                Chức_vụ = assignment.Employee.Role,
                Ca = assignment.Shift
            })
            .ToList();

        _managerCount.Value = AppData.Assignments.Count(item => item.Employee.Role == "Quản lý");
        _receptionCount.Value = AppData.Assignments.Count(item => item.Employee.Role == "Lễ tân");
        _cleanerCount.Value = AppData.Assignments.Count(item => item.Employee.Role == "Lao công");
    }

    private void AssignSelected()
    {
        if (_employeeGrid.CurrentRow?.Cells["ID"].Value is not int id)
        {
            return;
        }

        var employee = AppData.Employees.First(item => item.Id == id);
        var shift = _shiftCombo.SelectedItem?.ToString() ?? "6h-10h";
        var exists = AppData.Assignments.Any(item => item.Employee.Id == employee.Id && item.Shift == shift && item.StartDate.Date == _startPicker.Value.Date);
        if (!exists)
        {
            AppData.Assignments.Add(new Assignment
            {
                Employee = employee,
                StartDate = _startPicker.Value.Date,
                EndDate = _endPicker.Value.Date,
                Shift = shift,
                From = new TimeSpan(6, 0, 0),
                To = new TimeSpan(10, 0, 0)
            });
        }

        RefreshTables();
    }

    private void RemoveSelected()
    {
        if (_assignedGrid.CurrentRow?.Cells["ID_NV"].Value is not int id)
        {
            return;
        }

        var shift = _assignedGrid.CurrentRow.Cells["Ca"].Value?.ToString() ?? "";
        var assignment = AppData.Assignments.FirstOrDefault(item => item.Employee.Id == id && item.Shift == shift);
        if (assignment is not null)
        {
            AppData.Assignments.Remove(assignment);
        }

        RefreshTables();
    }

    private static DateTimePicker CreateDatePicker(Point location)
    {
        return new DateTimePicker
        {
            Location = location,
            Size = new Size(154, 34),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Font = Ui.DefaultFont(12)
        };
    }

    private static DateTimePicker CreateTimePicker(Point location)
    {
        return new DateTimePicker
        {
            Location = location,
            Size = new Size(120, 34),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "HH:mm tt",
            ShowUpDown = true,
            Font = Ui.DefaultFont(12)
        };
    }

    private static NumericUpDown CreateCounter(Point location)
    {
        return new NumericUpDown
        {
            Location = location,
            Size = new Size(58, 34),
            Maximum = 20,
            Font = Ui.DefaultFont(12)
        };
    }

    private static DataGridView CreateGrid(Point location, Size size)
    {
        var grid = new DataGridView
        {
            Location = location,
            Size = size
        };
        Ui.StyleGrid(grid);
        return grid;
    }

    private static Button CreateArrowButton(string text, int x, int y)
    {
        return new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(62, 62),
            FlatStyle = FlatStyle.Flat,
            Font = Ui.DefaultFont(34, FontStyle.Bold),
            ForeColor = Color.FromArgb(91, 104, 205),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
    }
}

public sealed class StatisticsPage : UserControl
{
    private readonly BarChartControl _roomChart;
    private readonly BarChartControl _monthChart;
    private readonly Label _roomHighLabel;
    private readonly Label _roomLowLabel;
    private readonly Label _monthHighLabel;
    private readonly Label _monthLowLabel;

    public StatisticsPage()
    {
        BackColor = Color.White;

        var tabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = Ui.DefaultFont(10)
        };
        Controls.Add(tabs);

        var roomTab = new TabPage("Phòng") { BackColor = Color.White };
        tabs.TabPages.Add(roomTab);
        tabs.TabPages.Add(CreateGridTab("Thu chi", SimpleGridPage.BookingRows()));
        tabs.TabPages.Add(CreateGridTab("Nhân viên", SimpleGridPage.EmployeeRows()));
        tabs.TabPages.Add(CreateGridTab("Dịch vụ", SimpleGridPage.ServiceRows()));

        var filterGroup = new GroupBox
        {
            Text = "Ngày thống kê",
            Location = new Point(18, 12),
            Size = new Size(1020, 80),
            Font = Ui.DefaultFont(11),
            BackColor = Color.White
        };
        roomTab.Controls.Add(filterGroup);

        var start = new DateTimePicker
        {
            Location = new Point(42, 30),
            Size = new Size(150, 30),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Font = Ui.DefaultFont(10)
        };
        var end = new DateTimePicker
        {
            Location = new Point(230, 30),
            Size = new Size(150, 30),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Font = Ui.DefaultFont(10)
        };
        filterGroup.Controls.Add(start);
        filterGroup.Controls.Add(end);

        var statsButton = Ui.Button("Thống kê", Palette.GreenButton, Color.Black, 2);
        statsButton.Location = new Point(420, 25);
        statsButton.Size = new Size(100, 34);
        statsButton.Click += (_, _) => UpdateCharts();
        filterGroup.Controls.Add(statsButton);

        var allButton = Ui.Button("Tất cả", Palette.OrangeButton, Color.Black, 2);
        allButton.Location = new Point(540, 25);
        allButton.Size = new Size(100, 34);
        allButton.Click += (_, _) => UpdateCharts();
        filterGroup.Controls.Add(allButton);

        var downLabel = new Label
        {
            Text = "▽",
            Location = new Point(675, 18),
            Size = new Size(85, 48),
            Font = Ui.DefaultFont(34, FontStyle.Bold),
            ForeColor = Color.FromArgb(130, 91, 190),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        };
        filterGroup.Controls.Add(downLabel);

        _roomChart = new BarChartControl
        {
            Location = new Point(40, 135),
            Size = new Size(430, 250),
            AxisLabel = "Phòng"
        };
        _monthChart = new BarChartControl
        {
            Location = new Point(560, 135),
            Size = new Size(430, 250),
            AxisLabel = "Phòng"
        };
        roomTab.Controls.Add(_roomChart);
        roomTab.Controls.Add(_monthChart);

        _roomHighLabel = Ui.Label("", 40, 465, 360, 34, 11);
        _roomLowLabel = Ui.Label("", 40, 505, 360, 34, 11);
        _monthHighLabel = Ui.Label("", 390, 465, 360, 34, 11);
        _monthLowLabel = Ui.Label("", 390, 505, 360, 34, 11);
        roomTab.Controls.AddRange(new Control[] { _roomHighLabel, _roomLowLabel, _monthHighLabel, _monthLowLabel });

        var printOne = Ui.Button("In theo", Color.FromArgb(229, 169, 17), Color.White, 2);
        printOne.Location = new Point(790, 458);
        printOne.Size = new Size(120, 40);
        roomTab.Controls.Add(printOne);

        var printTwo = Ui.Button("In theo", Color.FromArgb(229, 169, 17), Color.White, 2);
        printTwo.Location = new Point(790, 508);
        printTwo.Size = new Size(120, 40);
        roomTab.Controls.Add(printTwo);

        UpdateCharts();
    }

    private void UpdateCharts()
    {
        var bookings = AppData.AllBookingsForStats();
        var byRoom = bookings
            .GroupBy(booking => booking.RoomCode)
            .Select(group => new ChartItem(group.Key, Math.Round(group.Sum(booking => booking.TotalCost) / 1_000_000m, 1)))
            .OrderBy(item => item.Label)
            .Take(8)
            .ToList();

        _roomChart.Items = byRoom;
        _monthChart.Items = bookings
            .GroupBy(booking => booking.From.ToString("MM/yyyy"))
            .Select(group => new ChartItem(group.Key, Math.Round(group.Sum(booking => booking.TotalCost) / 1_000_000m, 1)))
            .OrderBy(item => item.Label)
            .ToList();

        var highestRoom = byRoom.OrderByDescending(item => item.Value).FirstOrDefault();
        var lowestRoom = byRoom.OrderBy(item => item.Value).FirstOrDefault();
        var monthItems = _monthChart.Items;
        var highestMonth = monthItems.OrderByDescending(item => item.Value).FirstOrDefault();
        var lowestMonth = monthItems.OrderBy(item => item.Value).FirstOrDefault();

        _roomHighLabel.Text = $"Phòng có doanh thu cao nhất: {highestRoom?.Label ?? ""}";
        _roomLowLabel.Text = $"Phòng có doanh thu thấp nhất: {lowestRoom?.Label ?? ""}";
        _monthHighLabel.Text = $"Tháng có doanh thu cao nhất: {highestMonth?.Label ?? ""}";
        _monthLowLabel.Text = $"Tháng có doanh thu thấp nhất: {lowestMonth?.Label ?? ""}";
    }

    private static TabPage CreateGridTab(string title, object rows)
    {
        var tab = new TabPage(title) { BackColor = Color.White };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            DataSource = rows
        };
        Ui.StyleGrid(grid);
        tab.Controls.Add(grid);
        return tab;
    }
}

public sealed class SimpleGridPage : UserControl
{
    private SimpleGridPage(string title, object rows)
    {
        BackColor = Palette.PageLight;
        Padding = new Padding(30);

        var header = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 54,
            Font = Ui.DefaultFont(18, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent
        };

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            DataSource = rows
        };
        Ui.StyleGrid(grid);

        Controls.Add(grid);
        Controls.Add(header);
    }

    public static SimpleGridPage CreateCustomersPage()
    {
        return new SimpleGridPage("Danh sách khách hàng", CustomerRows());
    }

    public static SimpleGridPage CreateEmployeesPage()
    {
        return new SimpleGridPage("Danh sách nhân viên", EmployeeRows());
    }

    public static SimpleGridPage CreateServicesPage()
    {
        return new SimpleGridPage("Danh sách dịch vụ", ServiceRows());
    }

    public static SimpleGridPage CreateBillsPage()
    {
        return new SimpleGridPage("Danh sách hóa đơn", BookingRows());
    }

    public static object CustomerRows()
    {
        return AppData.Rooms
            .Select(room => room.CurrentBooking)
            .Where(booking => booking is not null)
            .Select(booking => new
            {
                Mã_phòng = booking!.RoomCode,
                Khách_hàng = booking.CustomerName,
                CMND = booking.IdentityNumber,
                Số_điện_thoại = booking.Phone,
                Từ_ngày = booking.From.ToString("dd/MM/yyyy HH:mm"),
                Đến_ngày = booking.To.ToString("dd/MM/yyyy HH:mm")
            })
            .ToList();
    }

    public static object EmployeeRows()
    {
        return AppData.Employees.Select(employee => new
        {
            ID = employee.Id,
            Họ_và_tên = employee.FullName,
            Chức_vụ = employee.Role,
            Số_điện_thoại = employee.Phone
        }).ToList();
    }

    public static object ServiceRows()
    {
        return AppData.ServiceCatalog.Select(service => new
        {
            ID = service.Id,
            Tên_dịch_vụ = service.ServiceName,
            Đơn_giá = service.UnitPrice.ToString("N0"),
            Đơn_vị = "lần"
        }).ToList();
    }

    public static object BookingRows()
    {
        return AppData.AllBookingsForStats().Select(booking => new
        {
            ID_Bill = booking.BillId,
            Phòng = booking.RoomCode,
            Khách_hàng = booking.CustomerName,
            Từ_ngày = booking.From.ToString("dd/MM/yyyy HH:mm"),
            Đến_ngày = booking.To.ToString("dd/MM/yyyy HH:mm"),
            Tổng_tiền = booking.TotalCost.ToString("N0")
        }).ToList();
    }
}
