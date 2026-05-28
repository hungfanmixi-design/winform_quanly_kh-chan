using System.Drawing.Printing;
using System.Text;

namespace HotelManager;

public sealed class BillsPage : UserControl
{
    private const string StatusAll = "Tất cả";
    private const string StatusActive = "Đang thuê";
    private const string StatusPaid = "Đã thanh toán";

    private readonly TextBox _searchBox;
    private readonly ComboBox _statusCombo;
    private readonly CheckBox _dateFilter;
    private readonly DateTimePicker _fromPicker;
    private readonly DateTimePicker _toPicker;
    private readonly DataGridView _invoiceGrid;
    private readonly DataGridView _serviceGrid;
    private readonly ComboBox _serviceCombo;
    private readonly NumericUpDown _quantityInput;
    private readonly Label _paidRevenueLabel;
    private readonly Label _activeRevenueLabel;
    private readonly Label _activeCountLabel;
    private readonly Label _paidCountLabel;
    private readonly Label _billIdLabel;
    private readonly Label _statusLabel;
    private readonly Label _customerLabel;
    private readonly Label _roomLabel;
    private readonly Label _phoneLabel;
    private readonly Label _dateLabel;
    private readonly Label _noteLabel;
    private readonly Label _totalLabel;
    private readonly RoundButton _addServiceButton;
    private readonly RoundButton _updateServiceButton;
    private readonly RoundButton _removeServiceButton;
    private readonly RoundButton _payButton;
    private readonly RoundButton _deleteButton;
    private readonly RoundButton _printButton;

    private List<InvoiceRow> _currentRows = new();

    public BillsPage()
    {
        BackColor = Color.FromArgb(239, 248, 250);
        Padding = new Padding(24, 18, 24, 18);

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 3
        };
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(mainLayout);

        var summaryPanel = BuildSummaryPanel();
        mainLayout.Controls.Add(summaryPanel, 0, 0);
        mainLayout.SetColumnSpan(summaryPanel, 2);

        var filterPanel = BuildFilterPanel();
        mainLayout.Controls.Add(filterPanel, 0, 1);
        mainLayout.SetColumnSpan(filterPanel, 2);

        _invoiceGrid = BuildInvoiceGrid();
        mainLayout.Controls.Add(_invoiceGrid, 0, 2);

        var detailPanel = BuildDetailPanel();
        mainLayout.Controls.Add(detailPanel, 1, 2);

        _paidRevenueLabel = FindControl<Label>(summaryPanel, "PaidRevenueLabel");
        _activeRevenueLabel = FindControl<Label>(summaryPanel, "ActiveRevenueLabel");
        _activeCountLabel = FindControl<Label>(summaryPanel, "ActiveCountLabel");
        _paidCountLabel = FindControl<Label>(summaryPanel, "PaidCountLabel");

        _searchBox = (TextBox)filterPanel.Controls["SearchBox"]!;
        _statusCombo = (ComboBox)filterPanel.Controls["StatusCombo"]!;
        _dateFilter = (CheckBox)filterPanel.Controls["DateFilter"]!;
        _fromPicker = (DateTimePicker)filterPanel.Controls["FromPicker"]!;
        _toPicker = (DateTimePicker)filterPanel.Controls["ToPicker"]!;

        _serviceGrid = (DataGridView)detailPanel.Controls["ServiceGrid"]!;
        _serviceCombo = (ComboBox)detailPanel.Controls["ServiceCombo"]!;
        _quantityInput = (NumericUpDown)detailPanel.Controls["QuantityInput"]!;
        _billIdLabel = (Label)detailPanel.Controls["BillIdLabel"]!;
        _statusLabel = (Label)detailPanel.Controls["StatusLabel"]!;
        _customerLabel = (Label)detailPanel.Controls["CustomerLabel"]!;
        _roomLabel = (Label)detailPanel.Controls["RoomLabel"]!;
        _phoneLabel = (Label)detailPanel.Controls["PhoneLabel"]!;
        _dateLabel = (Label)detailPanel.Controls["DateLabel"]!;
        _noteLabel = (Label)detailPanel.Controls["NoteLabel"]!;
        _totalLabel = (Label)detailPanel.Controls["TotalLabel"]!;
        _addServiceButton = (RoundButton)detailPanel.Controls["AddServiceButton"]!;
        _updateServiceButton = (RoundButton)detailPanel.Controls["UpdateServiceButton"]!;
        _removeServiceButton = (RoundButton)detailPanel.Controls["RemoveServiceButton"]!;
        _payButton = (RoundButton)detailPanel.Controls["PayButton"]!;
        _deleteButton = (RoundButton)detailPanel.Controls["DeleteButton"]!;
        _printButton = (RoundButton)detailPanel.Controls["PrintButton"]!;

        _statusCombo.SelectedIndex = 0;
        _serviceCombo.DataSource = AppData.ServiceCatalog.ToList();
        _serviceCombo.DisplayMember = nameof(ServiceUsage.ServiceName);

        _invoiceGrid.SelectionChanged += (_, _) => ShowSelectedInvoice();
        _serviceGrid.SelectionChanged += (_, _) => SyncQuantityFromSelectedService();
        _searchBox.TextChanged += (_, _) => RefreshInvoices();
        _statusCombo.SelectedIndexChanged += (_, _) => RefreshInvoices();
        _dateFilter.CheckedChanged += (_, _) => RefreshInvoices();
        _fromPicker.ValueChanged += (_, _) => RefreshInvoices();
        _toPicker.ValueChanged += (_, _) => RefreshInvoices();
        _addServiceButton.Click += (_, _) => AddServiceToInvoice();
        _updateServiceButton.Click += (_, _) => UpdateSelectedService();
        _removeServiceButton.Click += (_, _) => RemoveSelectedService();
        _payButton.Click += (_, _) => PaySelectedInvoice();
        _deleteButton.Click += (_, _) => DeleteSelectedInvoice();
        _printButton.Click += (_, _) => PreviewSelectedInvoice();

        RefreshInvoices();
    }

    private Panel BuildSummaryPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 0, 0, 10) };
        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent };
        for (var i = 0; i < 4; i++)
        {
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        cards.Controls.Add(CreateMetricCard("Doanh thu đã thu", "0", "PaidRevenueLabel", Color.FromArgb(10, 128, 122)), 0, 0);
        cards.Controls.Add(CreateMetricCard("Hóa đơn đang thuê", "0", "ActiveRevenueLabel", Color.FromArgb(222, 123, 25)), 1, 0);
        cards.Controls.Add(CreateMetricCard("Chưa thanh toán", "0", "ActiveCountLabel", Color.FromArgb(54, 110, 205)), 2, 0);
        cards.Controls.Add(CreateMetricCard("Đã thanh toán", "0", "PaidCountLabel", Color.FromArgb(74, 91, 108)), 3, 0);
        panel.Controls.Add(cards);
        return panel;
    }

    private static RoundedPanel CreateMetricCard(string title, string value, string valueName, Color accentColor)
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 14, 0),
            BackColor = Color.White,
            BorderColor = Color.FromArgb(210, 228, 230),
            BorderSize = 1,
            CornerRadius = 16
        };

        var accent = new Panel { BackColor = accentColor, Dock = DockStyle.Left, Width = 6 };
        card.Controls.Add(accent);

        var titleLabel = new Label
        {
            Text = title,
            Location = new Point(22, 15),
            Size = new Size(210, 26),
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = Color.FromArgb(84, 102, 112),
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
        card.Controls.Add(titleLabel);

        var valueLabel = new Label
        {
            Name = valueName,
            Text = value,
            Location = new Point(22, 42),
            Size = new Size(250, 38),
            Font = Ui.DefaultFont(18, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
        card.Controls.Add(valueLabel);
        return card;
    }

    private Panel BuildFilterPanel()
    {
        var panel = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(18, 14, 18, 14),
            BackColor = Color.White,
            BorderColor = Color.FromArgb(207, 226, 230),
            BorderSize = 1,
            CornerRadius = 16
        };

        var title = new Label
        {
            Text = "Quản lý hóa đơn",
            Location = new Point(18, 17),
            Size = new Size(168, 32),
            Font = Ui.DefaultFont(15, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent
        };
        panel.Controls.Add(title);

        var searchBox = Ui.TextBox("Tìm mã HĐ, phòng, khách hàng, SĐT...");
        searchBox.Name = "SearchBox";
        searchBox.Location = new Point(198, 18);
        searchBox.Size = new Size(250, 30);
        searchBox.BorderStyle = BorderStyle.FixedSingle;
        panel.Controls.Add(searchBox);

        var statusCombo = new ComboBox
        {
            Name = "StatusCombo",
            Location = new Point(458, 18),
            Size = new Size(122, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Ui.DefaultFont(10)
        };
        statusCombo.Items.AddRange(new object[] { StatusAll, StatusActive, StatusPaid });
        panel.Controls.Add(statusCombo);

        var dateFilter = new CheckBox
        {
            Name = "DateFilter",
            Text = "Lọc ngày",
            Location = new Point(592, 20),
            Size = new Size(76, 28),
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent
        };
        panel.Controls.Add(dateFilter);

        var fromPicker = CreateFilterDatePicker("FromPicker", 676, DateTime.Today.AddDays(-30));
        var toPicker = CreateFilterDatePicker("ToPicker", 800, DateTime.Today);
        panel.Controls.Add(fromPicker);
        panel.Controls.Add(toPicker);

        var refreshButton = Ui.Button("Làm mới", Color.FromArgb(48, 164, 154), Color.White, 10);
        refreshButton.Location = new Point(924, 15);
        refreshButton.Size = new Size(92, 36);
        refreshButton.Click += (_, _) =>
        {
            searchBox.Clear();
            statusCombo.SelectedIndex = 0;
            dateFilter.Checked = false;
            RefreshInvoices();
        };
        panel.Controls.Add(refreshButton);

        var createButton = Ui.Button("+", Color.FromArgb(80, 128, 222), Color.White, 10);
        createButton.Location = new Point(878, 15);
        createButton.Size = new Size(38, 36);
        createButton.Font = Ui.DefaultFont(16, FontStyle.Bold);
        createButton.Click += (_, _) => CreateNewInvoice();
        panel.Controls.Add(createButton);

        var tip = new ToolTip();
        tip.SetToolTip(createButton, "Tạo hóa đơn mới");
        tip.SetToolTip(refreshButton, "Xóa bộ lọc và tải lại danh sách");

        panel.Resize += (_, _) =>
        {
            refreshButton.Left = Math.Max(880, panel.Width - refreshButton.Width - 18);
            createButton.Left = refreshButton.Left - createButton.Width - 8;
            toPicker.Left = createButton.Left - toPicker.Width - 8;
            fromPicker.Left = toPicker.Left - fromPicker.Width - 8;
            dateFilter.Left = fromPicker.Left - dateFilter.Width - 8;
            statusCombo.Left = dateFilter.Left - statusCombo.Width - 12;
            searchBox.Width = Math.Max(120, statusCombo.Left - searchBox.Left - 12);
        };

        return panel;
    }

    private static DateTimePicker CreateFilterDatePicker(string name, int left, DateTime value)
    {
        return new DateTimePicker
        {
            Name = name,
            Location = new Point(left, 18),
            Size = new Size(116, 30),
            Value = value,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Font = Ui.DefaultFont(10)
        };
    }

    private static T FindControl<T>(Control root, string name) where T : Control
    {
        return root.Controls.Find(name, true).OfType<T>().First();
    }

    private DataGridView BuildInvoiceGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 14, 0),
            AutoGenerateColumns = false
        };
        Ui.StyleGrid(grid);
        grid.BackgroundColor = Color.White;
        grid.RowTemplate.Height = 34;

        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.BillId), "Mã HĐ", 92));
        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.RoomCode), "Phòng", 68));
        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.CustomerName), "Khách hàng", 160));
        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.Status), "Trạng thái", 116));
        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.FromText), "Từ ngày", 124));
        grid.Columns.Add(CreateTextColumn(nameof(InvoiceRow.TotalText), "Tổng tiền", 112));
        return grid;
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int width)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            Width = width,
            MinimumWidth = Math.Min(width, 90),
            FillWeight = width
        };
    }

    private Panel BuildDetailPanel()
    {
        var panel = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(20),
            BackColor = Color.White,
            BorderColor = Color.FromArgb(207, 226, 230),
            BorderSize = 1,
            CornerRadius = 16,
            AutoScroll = true,
            AutoScrollMinSize = new Size(0, 646)
        };

        var title = new Label
        {
            Text = "Chi tiết hóa đơn",
            Location = new Point(20, 18),
            Size = new Size(210, 34),
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent
        };
        panel.Controls.Add(title);

        panel.Controls.Add(CreateValueLabel("BillIdLabel", "Chọn hóa đơn", 20, 58, 220, 34, 15, FontStyle.Bold));
        panel.Controls.Add(CreateStatusLabel());
        panel.Controls.Add(CreateValueLabel("CustomerLabel", "", 20, 104, 420, 30, 11, FontStyle.Bold));
        panel.Controls.Add(CreateValueLabel("RoomLabel", "", 20, 136, 420, 30, 11));
        panel.Controls.Add(CreateValueLabel("PhoneLabel", "", 20, 168, 420, 30, 11));
        panel.Controls.Add(CreateValueLabel("DateLabel", "", 20, 200, 460, 30, 11));
        panel.Controls.Add(CreateValueLabel("NoteLabel", "", 20, 232, 460, 30, 11));

        var serviceTitle = new Label
        {
            Text = "Dịch vụ sử dụng",
            Location = new Point(20, 274),
            Size = new Size(190, 28),
            Font = Ui.DefaultFont(12, FontStyle.Bold),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent
        };
        panel.Controls.Add(serviceTitle);

        var serviceGrid = new DataGridView
        {
            Name = "ServiceGrid",
            Location = new Point(20, 306),
            Size = new Size(470, 160),
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            AutoGenerateColumns = false
        };
        Ui.StyleGrid(serviceGrid);
        serviceGrid.BackgroundColor = Color.White;
        serviceGrid.RowTemplate.Height = 30;
        serviceGrid.Columns.Add(CreateTextColumn(nameof(ServiceRow.ServiceName), "Dịch vụ", 150));
        serviceGrid.Columns.Add(CreateTextColumn(nameof(ServiceRow.UnitPriceText), "Đơn giá", 95));
        serviceGrid.Columns.Add(CreateTextColumn(nameof(ServiceRow.Quantity), "SL", 52));
        serviceGrid.Columns.Add(CreateTextColumn(nameof(ServiceRow.AmountText), "Thành tiền", 104));
        panel.Controls.Add(serviceGrid);

        var serviceCombo = new ComboBox
        {
            Name = "ServiceCombo",
            Location = new Point(20, 486),
            Size = new Size(188, 32),
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Ui.DefaultFont(10)
        };
        panel.Controls.Add(serviceCombo);

        var quantityInput = new NumericUpDown
        {
            Name = "QuantityInput",
            Location = new Point(218, 486),
            Size = new Size(64, 32),
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            Minimum = 1,
            Maximum = 99,
            Value = 1,
            Font = Ui.DefaultFont(10)
        };
        panel.Controls.Add(quantityInput);

        var addButton = Ui.Button("Thêm", Color.FromArgb(48, 164, 154), Color.White, 10);
        addButton.Name = "AddServiceButton";
        addButton.Location = new Point(294, 484);
        addButton.Size = new Size(82, 36);
        addButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(addButton);

        var updateButton = Ui.Button("Sửa SL", Color.FromArgb(80, 128, 222), Color.White, 10);
        updateButton.Name = "UpdateServiceButton";
        updateButton.Location = new Point(386, 484);
        updateButton.Size = new Size(86, 36);
        updateButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(updateButton);

        var removeButton = Ui.Button("Xóa", Color.FromArgb(230, 90, 84), Color.White, 10);
        removeButton.Name = "RemoveServiceButton";
        removeButton.Location = new Point(20, 530);
        removeButton.Size = new Size(86, 36);
        removeButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(removeButton);

        var totalLabel = new Label
        {
            Name = "TotalLabel",
            Text = "Tổng cộng: 0",
            Location = new Point(178, 532),
            Size = new Size(312, 34),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = Color.FromArgb(28, 94, 90),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true
        };
        panel.Controls.Add(totalLabel);

        var printButton = Ui.Button("Xem/In", Color.FromArgb(74, 91, 108), Color.White, 10);
        printButton.Name = "PrintButton";
        printButton.Location = new Point(20, 586);
        printButton.Size = new Size(102, 40);
        printButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(printButton);

        var payButton = Ui.Button("Thanh toán", Palette.OrangeButton, Color.White, 10);
        payButton.Name = "PayButton";
        payButton.Location = new Point(132, 586);
        payButton.Size = new Size(124, 40);
        payButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(payButton);

        var deleteButton = Ui.Button("Xóa HĐ", Palette.CancelRed, Color.White, 10);
        deleteButton.Name = "DeleteButton";
        deleteButton.Location = new Point(266, 586);
        deleteButton.Size = new Size(104, 40);
        deleteButton.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        panel.Controls.Add(deleteButton);

        panel.Resize += (_, _) =>
        {
            serviceGrid.Width = Math.Max(330, panel.Width - 40);
            totalLabel.Left = Math.Max(170, panel.Width - totalLabel.Width - 20);
        };

        return panel;
    }

    private static Label CreateValueLabel(string name, string text, int x, int y, int width, int height, float size, FontStyle style = FontStyle.Regular)
    {
        return new Label
        {
            Name = name,
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = Ui.DefaultFont(size, style),
            ForeColor = Palette.Text,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        };
    }

    private static Label CreateStatusLabel()
    {
        return new Label
        {
            Name = "StatusLabel",
            Text = "",
            Location = new Point(330, 60),
            Size = new Size(150, 30),
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(222, 123, 25),
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private void RefreshInvoices(string? preferredBillId = null)
    {
        var rows = BuildRows().Where(MatchesFilter).ToList();
        _currentRows = rows;
        _invoiceGrid.DataSource = rows;

        UpdateSummary();

        if (rows.Count == 0)
        {
            ClearInvoiceDetail();
            return;
        }

        var rowIndex = 0;
        if (!string.IsNullOrWhiteSpace(preferredBillId))
        {
            var foundIndex = rows.FindIndex(row => row.BillId == preferredBillId);
            rowIndex = Math.Max(0, foundIndex);
        }

        _invoiceGrid.ClearSelection();
        _invoiceGrid.Rows[rowIndex].Selected = true;
        _invoiceGrid.CurrentCell = _invoiceGrid.Rows[rowIndex].Cells[0];
        ShowSelectedInvoice();
    }

    private bool MatchesFilter(InvoiceRow row)
    {
        var keyword = _searchBox.Text.Trim();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var searchable = $"{row.BillId} {row.RoomCode} {row.CustomerName} {row.Phone} {row.IdentityNumber}";
            if (searchable.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0)
            {
                return false;
            }
        }

        var status = _statusCombo.SelectedItem?.ToString() ?? StatusAll;
        if (status != StatusAll && row.Status != status)
        {
            return false;
        }

        if (_dateFilter.Checked)
        {
            var from = _fromPicker.Value.Date;
            var to = _toPicker.Value.Date;
            if (from > to)
            {
                (from, to) = (to, from);
            }

            if (row.From.Date < from || row.From.Date > to)
            {
                return false;
            }
        }

        return true;
    }

    private static List<InvoiceRow> BuildRows()
    {
        var rows = new List<InvoiceRow>();

        foreach (var room in AppData.Rooms.Where(room => room.CurrentBooking is not null))
        {
            var booking = room.CurrentBooking!;
            rows.Add(new InvoiceRow(booking, StatusActive));
        }

        rows.AddRange(AppData.CompletedBookings.Select(booking => new InvoiceRow(booking, StatusPaid)));
        return rows
            .OrderBy(row => row.Status == StatusActive ? 0 : 1)
            .ThenByDescending(row => row.From)
            .ToList();
    }

    private void UpdateSummary()
    {
        var allRows = BuildRows();
        var activeRows = allRows.Where(row => row.Status == StatusActive).ToList();
        var paidRows = allRows.Where(row => row.Status == StatusPaid).ToList();

        _paidRevenueLabel.Text = FormatMoney(paidRows.Sum(row => row.Total));
        _activeRevenueLabel.Text = FormatMoney(activeRows.Sum(row => row.Total));
        _activeCountLabel.Text = activeRows.Count.ToString("N0");
        _paidCountLabel.Text = paidRows.Count.ToString("N0");
    }

    private InvoiceRow? SelectedInvoiceRow()
    {
        if (_invoiceGrid.CurrentRow?.DataBoundItem is InvoiceRow row)
        {
            return row;
        }

        return null;
    }

    private ServiceRow? SelectedServiceRow()
    {
        if (_serviceGrid.CurrentRow?.DataBoundItem is ServiceRow row)
        {
            return row;
        }

        return null;
    }

    private void ShowSelectedInvoice()
    {
        var row = SelectedInvoiceRow();
        if (row is null)
        {
            ClearInvoiceDetail();
            return;
        }

        var booking = row.Booking;
        _billIdLabel.Text = $"HĐ {booking.BillId}";
        _statusLabel.Text = row.Status;
        _statusLabel.BackColor = row.Status == StatusActive ? Color.FromArgb(222, 123, 25) : Color.FromArgb(42, 156, 116);
        _customerLabel.Text = $"Khách hàng: {booking.CustomerName}";
        _roomLabel.Text = $"Phòng {booking.RoomCode} - {booking.RoomType}";
        _phoneLabel.Text = $"SĐT: {booking.Phone}     CMND/CCCD: {booking.IdentityNumber}";
        _dateLabel.Text = $"Từ {booking.From:dd/MM/yyyy HH:mm} đến {booking.To:dd/MM/yyyy HH:mm}";
        _noteLabel.Text = string.IsNullOrWhiteSpace(booking.Note) ? "Ghi chú: Không có" : $"Ghi chú: {booking.Note}";
        _totalLabel.Text = $"Tổng cộng: {booking.TotalCost:N0} đ";

        _serviceGrid.DataSource = BuildServiceRows(booking);
        var editable = row.Status == StatusActive;
        _serviceCombo.Enabled = editable;
        _quantityInput.Enabled = editable;
        _addServiceButton.Enabled = editable;
        _updateServiceButton.Enabled = editable;
        _removeServiceButton.Enabled = editable;
        _payButton.Enabled = editable;
        _deleteButton.Enabled = row.Status == StatusPaid;
        _printButton.Enabled = true;
    }

    private void ClearInvoiceDetail()
    {
        _billIdLabel.Text = "Chọn hóa đơn";
        _statusLabel.Text = "";
        _customerLabel.Text = "";
        _roomLabel.Text = "";
        _phoneLabel.Text = "";
        _dateLabel.Text = "";
        _noteLabel.Text = "";
        _totalLabel.Text = "Tổng cộng: 0";
        _serviceGrid.DataSource = null;
        _serviceCombo.Enabled = false;
        _quantityInput.Enabled = false;
        _addServiceButton.Enabled = false;
        _updateServiceButton.Enabled = false;
        _removeServiceButton.Enabled = false;
        _payButton.Enabled = false;
        _deleteButton.Enabled = false;
        _printButton.Enabled = false;
    }

    private static List<ServiceRow> BuildServiceRows(Booking booking)
    {
        if (booking.Services.Count == 0)
        {
            return new List<ServiceRow>
            {
                new(new ServiceUsage
                {
                    Id = 0,
                    ServiceName = $"Phòng {booking.RoomCode}",
                    UnitPrice = booking.RoomCost,
                    Quantity = 1
                })
            };
        }

        return booking.Services.Select(service => new ServiceRow(service)).ToList();
    }

    private void SyncQuantityFromSelectedService()
    {
        var row = SelectedServiceRow();
        if (row?.Usage is null || row.Usage.Id == 0)
        {
            return;
        }

        _quantityInput.Value = Math.Clamp(row.Quantity, (int)_quantityInput.Minimum, (int)_quantityInput.Maximum);
    }

    private void AddServiceToInvoice()
    {
        var row = SelectedInvoiceRow();
        if (row is null || row.Status != StatusActive || _serviceCombo.SelectedItem is not ServiceUsage catalogItem)
        {
            return;
        }

        EnsureRoomChargeLine(row.Booking);
        var quantity = (int)_quantityInput.Value;
        var existing = row.Booking.Services.FirstOrDefault(service => service.Id == catalogItem.Id);
        if (existing is null)
        {
            row.Booking.Services.Add(new ServiceUsage
            {
                Id = catalogItem.Id,
                ServiceName = catalogItem.ServiceName,
                UnitPrice = catalogItem.UnitPrice,
                Quantity = quantity
            });
        }
        else
        {
            existing.Quantity += quantity;
        }

        RefreshInvoices(row.BillId);
    }

    private void CreateNewInvoice()
    {
        var room = AppData.Rooms.FirstOrDefault(item => item.State == RoomState.Available);
        if (room is null)
        {
            MessageBox.Show("Hiện không còn phòng trống để tạo hóa đơn mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new BookingForm(room);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
        {
            RefreshInvoices(room.CurrentBooking?.BillId);
        }
    }

    private void UpdateSelectedService()
    {
        var invoice = SelectedInvoiceRow();
        var serviceRow = SelectedServiceRow();
        if (invoice is null || invoice.Status != StatusActive || serviceRow?.Usage is null)
        {
            return;
        }

        if (serviceRow.Usage.Id == 0)
        {
            MessageBox.Show("Tiền phòng là dòng bắt buộc, không sửa số lượng tại đây.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        serviceRow.Usage.Quantity = (int)_quantityInput.Value;
        RefreshInvoices(invoice.BillId);
    }

    private void RemoveSelectedService()
    {
        var invoice = SelectedInvoiceRow();
        var serviceRow = SelectedServiceRow();
        if (invoice is null || invoice.Status != StatusActive || serviceRow?.Usage is null)
        {
            return;
        }

        if (serviceRow.Usage.Id == 0)
        {
            MessageBox.Show("Không thể xóa dòng tiền phòng khỏi hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        invoice.Booking.Services.Remove(serviceRow.Usage);
        RefreshInvoices(invoice.BillId);
    }

    private void PaySelectedInvoice()
    {
        var row = SelectedInvoiceRow();
        if (row is null || row.Status != StatusActive)
        {
            return;
        }

        var room = AppData.Rooms.FirstOrDefault(item => ReferenceEquals(item.CurrentBooking, row.Booking));
        if (room is null)
        {
            MessageBox.Show("Không tìm thấy phòng đang gắn với hóa đơn này.", "Không thể thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Thanh toán hóa đơn {row.BillId} với tổng tiền {row.Total:N0} đ?",
            "Xác nhận thanh toán",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        AppData.CheckOutRoom(room);
        RefreshInvoices(row.BillId);
    }

    private void DeleteSelectedInvoice()
    {
        var row = SelectedInvoiceRow();
        if (row is null || row.Status != StatusPaid)
        {
            return;
        }

        var confirm = MessageBox.Show(
            $"Xóa hóa đơn đã thanh toán {row.BillId}?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        AppData.CompletedBookings.Remove(row.Booking);
        RefreshInvoices();
    }

    private void PreviewSelectedInvoice()
    {
        var row = SelectedInvoiceRow();
        if (row is null)
        {
            return;
        }

        using var form = new InvoicePreviewForm(BuildInvoiceText(row.Booking, row.Status));
        form.ShowDialog(FindForm());
    }

    private static void EnsureRoomChargeLine(Booking booking)
    {
        if (booking.Services.Any(service => service.Id == 0))
        {
            return;
        }

        booking.Services.Insert(0, new ServiceUsage
        {
            Id = 0,
            ServiceName = $"Phòng {booking.RoomCode}",
            UnitPrice = booking.RoomCost,
            Quantity = 1
        });
    }

    private static string BuildInvoiceText(Booking booking, string status)
    {
        var builder = new StringBuilder();
        builder.AppendLine("KHÁCH SẠN - HÓA ĐƠN THANH TOÁN");
        builder.AppendLine(new string('=', 46));
        builder.AppendLine($"Mã hóa đơn : {booking.BillId}");
        builder.AppendLine($"Trạng thái : {status}");
        builder.AppendLine($"Khách hàng : {booking.CustomerName}");
        builder.AppendLine($"CMND/CCCD  : {booking.IdentityNumber}");
        builder.AppendLine($"SĐT        : {booking.Phone}");
        builder.AppendLine($"Phòng      : {booking.RoomCode} - {booking.RoomType}");
        builder.AppendLine($"Thời gian  : {booking.From:dd/MM/yyyy HH:mm} - {booking.To:dd/MM/yyyy HH:mm}");
        builder.AppendLine($"Ghi chú    : {(string.IsNullOrWhiteSpace(booking.Note) ? "Không có" : booking.Note)}");
        builder.AppendLine(new string('-', 46));
        builder.AppendLine($"{"Dịch vụ",-22} {"SL",3} {"Đơn giá",10} {"T.Tiền",10}");
        builder.AppendLine(new string('-', 46));

        foreach (var service in BuildServiceRows(booking))
        {
            builder.AppendLine($"{TrimForInvoice(service.ServiceName),-22} {service.Quantity,3} {service.UnitPrice,10:N0} {service.Amount,10:N0}");
        }

        builder.AppendLine(new string('-', 46));
        builder.AppendLine($"Tổng cộng: {booking.TotalCost:N0} đ");
        builder.AppendLine();
        builder.AppendLine($"Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}");
        builder.AppendLine("Cảm ơn quý khách và hẹn gặp lại.");
        return builder.ToString();
    }

    private static string TrimForInvoice(string value)
    {
        return value.Length <= 22 ? value : value[..19] + "...";
    }

    private static string FormatMoney(decimal value)
    {
        return $"{value:N0} đ";
    }

    private sealed class InvoiceRow
    {
        public InvoiceRow(Booking booking, string status)
        {
            Booking = booking;
            Status = status;
        }

        public Booking Booking { get; }
        public string Status { get; }
        public string BillId => Booking.BillId;
        public string RoomCode => Booking.RoomCode;
        public string CustomerName => Booking.CustomerName;
        public string Phone => Booking.Phone;
        public string IdentityNumber => Booking.IdentityNumber;
        public DateTime From => Booking.From;
        public string FromText => Booking.From.ToString("dd/MM/yyyy HH:mm");
        public decimal Total => Booking.TotalCost;
        public string TotalText => Booking.TotalCost.ToString("N0");
    }

    private sealed class ServiceRow
    {
        public ServiceRow(ServiceUsage usage)
        {
            Usage = usage;
        }

        public ServiceUsage Usage { get; }
        public string ServiceName => Usage.ServiceName;
        public decimal UnitPrice => Usage.UnitPrice;
        public int Quantity => Usage.Quantity;
        public decimal Amount => Usage.Amount;
        public string UnitPriceText => UnitPrice.ToString("N0");
        public string AmountText => Amount.ToString("N0");
    }

    private sealed class InvoicePreviewForm : Form
    {
        private readonly string _invoiceText;
        private int _printOffset;

        public InvoicePreviewForm(string invoiceText)
        {
            _invoiceText = invoiceText;
            Text = "Xem/In hóa đơn";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(620, 680);
            BackColor = Color.White;
            Font = Ui.DefaultFont(10);

            var previewBox = new RichTextBox
            {
                Text = invoiceText,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 11),
                BackColor = Color.White,
                ForeColor = Palette.Text,
                Margin = new Padding(18)
            };
            Controls.Add(previewBox);

            var actionPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.FromArgb(239, 248, 250)
            };
            Controls.Add(actionPanel);
            actionPanel.BringToFront();

            var printButton = Ui.Button("In", Color.FromArgb(48, 164, 154), Color.White, 10);
            printButton.Location = new Point(346, 14);
            printButton.Size = new Size(98, 36);
            printButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            printButton.Click += (_, _) => ShowPrintPreview();
            actionPanel.Controls.Add(printButton);

            var closeButton = Ui.Button("Đóng", Color.FromArgb(74, 91, 108), Color.White, 10);
            closeButton.Location = new Point(462, 14);
            closeButton.Size = new Size(98, 36);
            closeButton.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            closeButton.Click += (_, _) => Close();
            actionPanel.Controls.Add(closeButton);

            actionPanel.Resize += (_, _) =>
            {
                closeButton.Left = actionPanel.Width - 116;
                printButton.Left = closeButton.Left - 116;
            };
        }

        private void ShowPrintPreview()
        {
            using var document = new PrintDocument();
            document.DocumentName = "HoaDon";
            document.PrintPage += PrintPage;
            _printOffset = 0;

            using var preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 900,
                Height = 700,
                StartPosition = FormStartPosition.CenterParent
            };
            preview.ShowDialog(this);
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics is null)
            {
                e.HasMorePages = false;
                return;
            }

            var graphics = e.Graphics;
            using var font = new Font("Consolas", 11);
            var layout = e.MarginBounds;
            var lines = _invoiceText.Split(Environment.NewLine);
            var lineHeight = font.GetHeight(graphics) + 3;
            var y = (float)layout.Top;

            while (_printOffset < lines.Length)
            {
                if (y + lineHeight > layout.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                graphics.DrawString(lines[_printOffset], font, Brushes.Black, layout.Left, y);
                y += lineHeight;
                _printOffset++;
            }

            e.HasMorePages = false;
        }
    }
}
