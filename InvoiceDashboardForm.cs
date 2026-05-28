using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Text;

namespace HotelManager;

public sealed class InvoiceDashboardForm : Form
{
    private static readonly Color Navy = UITheme.Navy;
    private static readonly Color NavySoft = UITheme.NavySoft;
    private static readonly Color PageBg = UITheme.PageBg;
    private static readonly Color CardBorder = UITheme.Border;
    private static readonly Color Gold = UITheme.Gold;
    private static readonly Color Blue = UITheme.Blue;
    private static readonly Color Green = UITheme.Green;
    private static readonly Color Red = UITheme.Red;
    private static readonly Color TextDark = UITheme.Text;
    private static readonly Color Muted = UITheme.Muted;

    private readonly HotelRepository _repository = new();
    private readonly BindingSource _invoiceSource = new();
    private BindingList<InvoiceDetailInfo> _details = new();
    private List<KhachHangInfo> _customers = new();
    private List<RoomInfo> _rooms = new();
    private List<DichVuInfo> _services = new();
    private HotelSettingsInfo _settings = new();
    private InvoiceInfo? _currentInvoice;
    private bool _isNewInvoice;
    private bool _loading;

    private readonly Panel _content;
    private readonly DashboardCard _invoiceCard;
    private readonly DashboardCard _hotelImageCard;
    private readonly DashboardCard _serviceCard;
    private readonly DashboardCard _summaryCard;
    private readonly DashboardCard _actionsCard;

    private TextBox _searchBox = null!;
    private DataGridView _invoiceGrid = null!;
    private DataGridView _serviceGrid = null!;
    private Label _emptySearchLabel = null!;
    private Label _employeeNameLabel = null!;
    private Label _employeeRoleLabel = null!;
    private RoundedImageView _hotelImageView = null!;

    private TextBox _invoiceIdBox = null!;
    private DateTimePicker _createdPicker = null!;
    private ComboBox _customerCombo = null!;
    private TextBox _phoneBox = null!;
    private ComboBox _roomCombo = null!;
    private TextBox _roomTypeBox = null!;
    private DateTimePicker _checkinPicker = null!;
    private DateTimePicker _checkoutPicker = null!;
    private TextBox _nightsBox = null!;
    private TextBox _employeeBox = null!;
    private ComboBox _paymentCombo = null!;
    private TextBox _noteBox = null!;

    private ComboBox _serviceCombo = null!;
    private NumericUpDown _serviceQtyInput = null!;
    private RoundButton _addServiceButton = null!;
    private RoundButton _removeServiceButton = null!;

    private Label _roomMoneyLabel = null!;
    private Label _serviceMoneyLabel = null!;
    private TextBox _surchargeBox = null!;
    private TextBox _discountBox = null!;
    private TextBox _vatBox = null!;
    private Label _vatMoneyLabel = null!;
    private Label _totalPaymentLabel = null!;
    private TextBox _paidBox = null!;
    private Label _changeLabel = null!;
    private Label _statusLabel = null!;

    private RoundButton _newButton = null!;
    private RoundButton _saveButton = null!;
    private RoundButton _editButton = null!;
    private RoundButton _deleteButton = null!;
    private RoundButton _payButton = null!;
    private RoundButton _printButton = null!;
    private RoundButton _pdfButton = null!;
    private RoundButton _refreshButton = null!;

    public InvoiceDashboardForm()
    {
        Text = "Quản lý hóa đơn khách sạn";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1440, 900);
        MinimumSize = new Size(1366, 768);
        AutoScaleMode = AutoScaleMode.Dpi;
        WindowState = FormWindowState.Maximized;
        Font = UITheme.Font(10);
        BackColor = PageBg;
        DoubleBuffered = true;

        var panelMain = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = PageBg,
            Padding = new Padding(14)
        };
        Controls.Add(panelMain);

        var sidebar = BuildSidebar();
        sidebar.Width = 260;
        sidebar.Dock = DockStyle.Left;
        Controls.Add(sidebar);

        _invoiceCard = BuildInvoiceInfoCard();
        _hotelImageCard = BuildHotelImageCard();
        _serviceCard = BuildServiceCard();
        _summaryCard = BuildCompactSummaryCard();
        _actionsCard = BuildActionsCard();

        _content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = PageBg,
            Padding = new Padding(0, 12, 0, 12)
        };
        panelMain.Controls.Add(_content);

        _actionsCard.Dock = DockStyle.Bottom;
        _actionsCard.Height = 92;
        _actionsCard.Margin = new Padding(0);
        panelMain.Controls.Add(_actionsCard);

        var topbar = BuildTopbar();
        topbar.Dock = DockStyle.Top;
        topbar.Height = 82;
        panelMain.Controls.Add(topbar);

        var contentGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1
        };
        contentGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        contentGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        _content.Controls.Add(contentGrid);

        var leftColumn = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            RowCount = 2,
            ColumnCount = 1,
            Margin = new Padding(0, 0, 10, 0)
        };
        leftColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 292));
        leftColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contentGrid.Controls.Add(leftColumn, 0, 0);

        var rightColumn = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            RowCount = 2,
            ColumnCount = 1,
            Margin = new Padding(10, 0, 0, 0)
        };
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 184));
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contentGrid.Controls.Add(rightColumn, 1, 0);

        _invoiceCard.Dock = DockStyle.Fill;
        _invoiceCard.Margin = new Padding(0, 0, 0, 16);
        leftColumn.Controls.Add(_invoiceCard, 0, 0);

        _serviceCard.Dock = DockStyle.Fill;
        _serviceCard.Margin = new Padding(0);
        leftColumn.Controls.Add(_serviceCard, 0, 1);

        _hotelImageCard.Dock = DockStyle.Fill;
        _hotelImageCard.Margin = new Padding(0, 0, 0, 16);
        rightColumn.Controls.Add(_hotelImageCard, 0, 0);

        _summaryCard.Dock = DockStyle.Fill;
        _summaryCard.Margin = new Padding(0);
        rightColumn.Controls.Add(_summaryCard, 0, 1);

        panelMain.Resize += (_, _) =>
        {
            _actionsCard.Height = panelMain.Width < 1320 ? 132 : 92;
        };

        WireEvents();
        LoadInitialData();
    }

    private void WireEvents()
    {
        _searchBox.TextChanged += (_, _) => LoadHoaDon(_searchBox.Text);
        _invoiceGrid.SelectionChanged += (_, _) => LoadSelectedInvoice();
        _customerCombo.SelectedIndexChanged += (_, _) => UpdateCustomerInfo();
        _roomCombo.SelectedIndexChanged += (_, _) => UpdateRoomInfoAndTotals();
        _checkinPicker.ValueChanged += (_, _) => TinhTongTien();
        _checkoutPicker.ValueChanged += (_, _) => TinhTongTien();
        _serviceGrid.CellBeginEdit += ServiceGrid_CellBeginEdit;
        _serviceGrid.CellValidating += ServiceGrid_CellValidating;
        _serviceGrid.CellEndEdit += (_, _) => TinhTongTien();
        _serviceGrid.DataError += (_, _) => MessageBox.Show("Số lượng và đơn giá phải là số hợp lệ.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        _serviceQtyInput.ValueChanged += (_, _) => { };
        _addServiceButton.Click += (_, _) => AddServiceToInvoice();
        _removeServiceButton.Click += (_, _) => RemoveSelectedService();
        _surchargeBox.TextChanged += (_, _) => TinhTongTien();
        _discountBox.TextChanged += (_, _) => TinhTongTien();
        _vatBox.TextChanged += (_, _) => TinhTongTien();
        _paidBox.TextChanged += (_, _) => UpdateChangeAndButtons();

        _newButton.Click += (_, _) => ThemHoaDon();
        _saveButton.Click += (_, _) => LuuHoaDon();
        _editButton.Click += (_, _) => SuaHoaDon();
        _deleteButton.Click += (_, _) => XoaHoaDon();
        _payButton.Click += (_, _) => ThanhToanHoaDon();
        _printButton.Click += (_, _) => InHoaDon();
        _pdfButton.Click += (_, _) => XuatPDF();
        _refreshButton.Click += (_, _) => LamMoi();
    }

    private void LoadInitialData()
    {
        try
        {
            _settings = _repository.GetSettings();
            UpdateHotelImage();
            AppSession.CurrentUser ??= _repository.GetDefaultUser();
            AppData.CurrentManager = AppSession.CurrentUser.HoTen;
            AppData.CurrentRole = AppSession.CurrentUser.VaiTro;
            _employeeNameLabel.Text = AppSession.CurrentUser.HoTen;
            _employeeRoleLabel.Text = $"Nhân viên đăng nhập • {AppSession.CurrentUser.VaiTro}";
            _employeeBox.Text = AppSession.CurrentUser.HoTen;

            LoadLookups();
            LoadHoaDon();
            ThemHoaDon(showMessage: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải dữ liệu:\n{ex.Message}", "Lỗi database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadLookups()
    {
        _loading = true;
        _customers = _repository.GetCustomers();
        _rooms = _repository.GetRooms();
        _services = _repository.GetServices();

        _customerCombo.DataSource = _customers.ToList();
        _customerCombo.DisplayMember = nameof(KhachHangInfo.HoTen);
        _customerCombo.ValueMember = nameof(KhachHangInfo.MaKhachHang);

        _roomCombo.DataSource = _rooms.ToList();
        _roomCombo.DisplayMember = nameof(RoomInfo.SoPhong);
        _roomCombo.ValueMember = nameof(RoomInfo.MaPhong);

        _serviceCombo.DataSource = _services.Where(service => !service.TenDichVu.Equals("Tiền phòng", StringComparison.OrdinalIgnoreCase)).ToList();
        _serviceCombo.DisplayMember = nameof(DichVuInfo.TenDichVu);
        _serviceCombo.ValueMember = nameof(DichVuInfo.MaDichVu);
        _loading = false;
    }

    public void LoadHoaDon(string keyword = "")
    {
        try
        {
            var rows = _repository.GetInvoices(keyword);
            _invoiceSource.DataSource = rows;
            _invoiceGrid.DataSource = _invoiceSource;
            _emptySearchLabel.Visible = rows.Count == 0 && !string.IsNullOrWhiteSpace(keyword);
            if (_emptySearchLabel.Visible)
            {
                _emptySearchLabel.Text = "Không tìm thấy hóa đơn phù hợp";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải danh sách hóa đơn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void LoadChiTietHoaDon(string invoiceId)
    {
        var invoice = _repository.GetInvoice(invoiceId);
        if (invoice is not null)
        {
            DisplayInvoice(invoice);
        }
    }

    private void LoadSelectedInvoice()
    {
        if (_loading || _invoiceGrid.CurrentRow?.DataBoundItem is not InvoiceListRow row)
        {
            return;
        }

        try
        {
            LoadChiTietHoaDon(row.MaHoaDon);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải hóa đơn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DisplayInvoice(InvoiceInfo invoice)
    {
        _loading = true;
        _currentInvoice = invoice;
        _isNewInvoice = false;

        _invoiceIdBox.Text = invoice.MaHoaDon;
        _createdPicker.Value = invoice.NgayLap;
        SetComboValue(_customerCombo, invoice.MaKhachHang);
        SetComboValue(_roomCombo, invoice.MaPhong);
        _checkinPicker.Value = invoice.NgayNhanPhong;
        _checkoutPicker.Value = invoice.NgayTraPhong;
        _employeeBox.Text = invoice.TenNhanVien;
        _paymentCombo.Text = invoice.PhuongThucThanhToan;
        _noteBox.Text = invoice.GhiChu;
        _surchargeBox.Text = FormatNumber(invoice.PhuThu);
        _discountBox.Text = FormatNumber(invoice.GiamGia);
        _vatBox.Text = invoice.VAT.ToString("0.##");
        _paidBox.Text = FormatNumber(invoice.TienKhachDua);

        _details = new BindingList<InvoiceDetailInfo>(invoice.ChiTiet.Select(detail => detail.Clone()).ToList());
        BindServiceGrid();

        _loading = false;
        UpdateCustomerInfo();
        UpdateRoomInfoAndTotals();
        SetStatus(invoice.TrangThai);
        SetPermissionsAndButtons();
    }

    private void ThemHoaDon(bool showMessage = true)
    {
        try
        {
            _loading = true;
            _currentInvoice = null;
            _isNewInvoice = true;
            _invoiceIdBox.Text = _repository.GenerateInvoiceCode();
            _createdPicker.Value = DateTime.Now;
            _checkinPicker.Value = DateTime.Today.AddHours(14);
            _checkoutPicker.Value = DateTime.Today.AddDays(1).AddHours(12);
            _employeeBox.Text = AppSession.CurrentUser?.HoTen ?? "";
            _paymentCombo.SelectedIndex = 0;
            _noteBox.Clear();
            _surchargeBox.Text = "0";
            _discountBox.Text = "0";
            _vatBox.Text = _settings.VATMacDinh.ToString("0.##");
            _paidBox.Text = "0";

            if (_customers.Count > 0)
            {
                _customerCombo.SelectedIndex = 0;
            }

            var firstUsableRoom = _rooms.FirstOrDefault(room => room.TrangThai is "Trống" or "Đã đặt");
            if (firstUsableRoom is not null)
            {
                SetComboValue(_roomCombo, firstUsableRoom.MaPhong);
            }
            else
            {
                _roomCombo.SelectedIndex = -1;
            }

            _details = new BindingList<InvoiceDetailInfo>();
            BindServiceGrid();
            _loading = false;
            UpdateCustomerInfo();
            UpdateRoomInfoAndTotals();
            SetStatus("Chưa thanh toán");
            SetPermissionsAndButtons();

            if (showMessage)
            {
                MessageBox.Show("Đã tạo hóa đơn mới. Vui lòng nhập thông tin và bấm Lưu hóa đơn.", "Thêm hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            _loading = false;
            MessageBox.Show($"Không thể tạo hóa đơn mới:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void LuuHoaDon()
    {
        try
        {
            if (!_isNewInvoice && _currentInvoice?.TrangThai == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn đã thanh toán không được sửa. Hãy tạo hóa đơn/phiếu điều chỉnh riêng nếu cần.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var invoice = BuildInvoiceFromForm();

            if (_isNewInvoice)
            {
                var room = SelectedRoom();
                if (room is null || room.TrangThai is not ("Trống" or "Đã đặt"))
                {
                    MessageBox.Show("Phòng phải đang ở trạng thái Trống hoặc Đã đặt để lập hóa đơn.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            _repository.SaveInvoice(invoice);
            _currentInvoice = invoice;
            _isNewInvoice = false;
            LoadLookups();
            LoadHoaDon(_searchBox.Text);
            SelectInvoiceInGrid(invoice.MaHoaDon);
            MessageBox.Show("Lưu hóa đơn thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu hóa đơn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SuaHoaDon()
    {
        if (_currentInvoice is null && !_isNewInvoice)
        {
            MessageBox.Show("Vui lòng chọn hóa đơn cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_currentInvoice?.TrangThai == "Đã thanh toán")
        {
            MessageBox.Show("Hóa đơn đã thanh toán không được sửa.", "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Bạn có thể sửa thông tin trên form, sau đó bấm Lưu hóa đơn.", "Sửa hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void XoaHoaDon()
    {
        if (_currentInvoice is null)
        {
            MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (_currentInvoice.TrangThai == "Đã thanh toán")
        {
            MessageBox.Show("Hóa đơn đã thanh toán không được xóa.", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Xóa hóa đơn {_currentInvoice.MaHoaDon}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _repository.DeleteInvoice(_currentInvoice.MaHoaDon);
            LoadLookups();
            LoadHoaDon();
            ThemHoaDon(showMessage: false);
            MessageBox.Show("Đã xóa hóa đơn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể xóa hóa đơn:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void ThanhToanHoaDon()
    {
        if (_isNewInvoice || _currentInvoice is null)
        {
            MessageBox.Show("Vui lòng lưu hóa đơn trước khi thanh toán.", "Chưa lưu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_currentInvoice.TrangThai == "Đã thanh toán")
        {
            MessageBox.Show("Hóa đơn này đã thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        InvoiceInfo invoice;
        try
        {
            invoice = BuildInvoiceFromForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dữ liệu hóa đơn chưa hợp lệ:\n{ex.Message}", "Không thể thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var total = invoice.TongThanhToan;
        var paid = invoice.TienKhachDua;
        if (paid < total)
        {
            MessageBox.Show("Số tiền khách đưa chưa đủ.", "Không thể thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Xác nhận thanh toán hóa đơn {_currentInvoice.MaHoaDon} với tổng tiền {FormatMoney(total)}?", "Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _repository.SaveInvoice(invoice);
            _repository.PayInvoice(_currentInvoice.MaHoaDon, paid, paid - total, _paymentCombo.Text);
            LoadLookups();
            LoadHoaDon(_searchBox.Text);
            SelectInvoiceInGrid(_currentInvoice.MaHoaDon);
            SetStatus("Đã thanh toán");
            MessageBox.Show("Thanh toán thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể thanh toán:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void InHoaDon()
    {
        var invoice = BuildInvoiceForOutput();
        if (invoice is null)
        {
            return;
        }

        InvoicePrintHelper.ShowPreview(this, invoice, _settings);
    }

    public void XuatPDF()
    {
        var invoice = BuildInvoiceForOutput();
        if (invoice is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Xuất PDF hóa đơn",
            Filter = "PDF file (*.pdf)|*.pdf",
            FileName = $"HoaDon_{invoice.MaHoaDon}.pdf"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            SimplePdfExporter.ExportInvoice(dialog.FileName, invoice, _settings);
            MessageBox.Show("Xuất PDF thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể xuất PDF:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LamMoi()
    {
        try
        {
            LoadLookups();
            LoadHoaDon();
            ThemHoaDon(showMessage: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể làm mới dữ liệu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void TinhTongTien()
    {
        if (_loading)
        {
            return;
        }

        var room = SelectedRoom();
        var nights = CalculateNights();
        _nightsBox.Text = nights.ToString();

        var roomRate = room?.GiaPhong ?? 0;
        var roomMoney = roomRate * nights;
        EnsureRoomLine(roomMoney, nights);

        var serviceMoney = _details.Where(detail => !IsRoomLine(detail)).Sum(detail => detail.ThanhTien);
        var surcharge = ParseMoney(_surchargeBox.Text);
        var discount = ParseMoney(_discountBox.Text);
        var vatPercent = ParsePercent(_vatBox.Text);
        var taxable = Math.Max(0, roomMoney + serviceMoney + surcharge - discount);
        var vatMoney = taxable * vatPercent / 100m;
        var total = taxable + vatMoney;

        _roomMoneyLabel.Text = FormatMoney(roomMoney);
        _serviceMoneyLabel.Text = FormatMoney(serviceMoney);
        _vatMoneyLabel.Text = FormatMoney(vatMoney);
        _totalPaymentLabel.Text = FormatMoney(total);
        RefreshServiceGridNumbers();
        UpdateChangeAndButtons();
    }

    private InvoiceInfo BuildInvoiceFromForm()
    {
        ValidateMoneyInputs();
        TinhTongTien();
        var customer = SelectedCustomer();
        var room = SelectedRoom();
        if (customer is null)
        {
            throw new InvalidOperationException("Không được để trống khách hàng.");
        }
        if (room is null)
        {
            throw new InvalidOperationException("Không được để trống số phòng.");
        }
        if (_checkoutPicker.Value < _checkinPicker.Value)
        {
            throw new InvalidOperationException("Ngày trả phòng phải lớn hơn hoặc bằng ngày nhận phòng.");
        }
        ValidateServiceDetails();

        var total = ParseMoney(_totalPaymentLabel.Text);
        var paid = ParseMoney(_paidBox.Text);
        var invoice = _currentInvoice ?? new InvoiceInfo();
        invoice.MaHoaDon = _invoiceIdBox.Text.Trim();
        invoice.MaKhachHang = customer.MaKhachHang;
        invoice.MaPhong = room.MaPhong;
        invoice.MaNhanVien = AppSession.CurrentUser?.MaNhanVien ?? 1;
        invoice.NgayLap = _createdPicker.Value;
        invoice.NgayNhanPhong = _checkinPicker.Value;
        invoice.NgayTraPhong = _checkoutPicker.Value;
        invoice.SoDem = CalculateNights();
        invoice.TienPhong = ParseMoney(_roomMoneyLabel.Text);
        invoice.TienDichVu = ParseMoney(_serviceMoneyLabel.Text);
        invoice.PhuThu = ParseMoney(_surchargeBox.Text);
        invoice.GiamGia = ParseMoney(_discountBox.Text);
        invoice.VAT = ParsePercent(_vatBox.Text);
        invoice.TienVAT = ParseMoney(_vatMoneyLabel.Text);
        invoice.TongThanhToan = total;
        invoice.TienKhachDua = paid;
        invoice.TienThua = Math.Max(0, paid - total);
        invoice.PhuongThucThanhToan = _paymentCombo.Text;
        invoice.TrangThai = _currentInvoice?.TrangThai == "Đã thanh toán" ? "Đã thanh toán" : "Chưa thanh toán";
        invoice.GhiChu = _noteBox.Text.Trim();
        invoice.TenKhachHang = customer.HoTen;
        invoice.SoDienThoai = customer.SoDienThoai;
        invoice.CCCD = customer.CCCD;
        invoice.SoPhong = room.SoPhong;
        invoice.LoaiPhong = room.TenLoaiPhong;
        invoice.GiaPhong = room.GiaPhong;
        invoice.TenNhanVien = _employeeBox.Text;
        invoice.ChiTiet = _details.Select(detail => detail.Clone()).ToList();
        return invoice;
    }

    private InvoiceInfo? BuildInvoiceForOutput()
    {
        try
        {
            if (!_isNewInvoice && _currentInvoice is not null)
            {
                return BuildInvoiceFromForm();
            }

            if (string.IsNullOrWhiteSpace(_invoiceIdBox.Text))
            {
                MessageBox.Show("Chưa có dữ liệu hóa đơn để in hoặc xuất PDF.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return BuildInvoiceFromForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dữ liệu hóa đơn chưa hợp lệ:\n{ex.Message}", "Không thể xuất hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
    }

    private void AddServiceToInvoice()
    {
        if (_serviceCombo.SelectedItem is not DichVuInfo service)
        {
            return;
        }

        var existing = _details.FirstOrDefault(detail => detail.MaDichVu == service.MaDichVu);
        if (existing is null)
        {
            _details.Add(new InvoiceDetailInfo
            {
                MaDichVu = service.MaDichVu,
                TenDichVu = service.TenDichVu,
                SoLuong = (int)_serviceQtyInput.Value,
                DonGia = service.DonGia
            });
        }
        else
        {
            existing.SoLuong += (int)_serviceQtyInput.Value;
        }

        TinhTongTien();
    }

    private void RemoveSelectedService()
    {
        if (_serviceGrid.CurrentRow?.DataBoundItem is not InvoiceDetailInfo detail)
        {
            return;
        }

        if (IsRoomLine(detail))
        {
            MessageBox.Show("Không thể xóa dòng tiền phòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _details.Remove(detail);
        TinhTongTien();
    }

    private void ServiceGrid_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (_serviceGrid.Rows[e.RowIndex].DataBoundItem is not InvoiceDetailInfo detail)
        {
            return;
        }

        var property = _serviceGrid.Columns[e.ColumnIndex].DataPropertyName;
        if (IsRoomLine(detail) || property != nameof(InvoiceDetailInfo.SoLuong))
        {
            e.Cancel = true;
        }
    }

    private void ServiceGrid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (_serviceGrid.Columns[e.ColumnIndex].DataPropertyName != nameof(InvoiceDetailInfo.SoLuong))
        {
            return;
        }

        if (!int.TryParse(e.FormattedValue?.ToString(), out var quantity) || quantity <= 0)
        {
            e.Cancel = true;
            MessageBox.Show("Số lượng dịch vụ phải là số nguyên lớn hơn 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ValidateMoneyInputs()
    {
        var surcharge = ParseMoneyRequired(_surchargeBox.Text, "Phụ thu");
        var discount = ParseMoneyRequired(_discountBox.Text, "Giảm giá");
        var paid = ParseMoneyRequired(_paidBox.Text, "Số tiền khách đưa");
        var vat = ParsePercentRequired(_vatBox.Text, "VAT");

        if (surcharge < 0 || discount < 0 || paid < 0)
        {
            throw new InvalidOperationException("Phụ thu, giảm giá và số tiền khách đưa không được âm.");
        }
        if (vat < 0 || vat > 100)
        {
            throw new InvalidOperationException("VAT phải nằm trong khoảng 0 đến 100%.");
        }
    }

    private void ValidateServiceDetails()
    {
        if (_details.Count == 0)
        {
            throw new InvalidOperationException("Hóa đơn phải có dòng tiền phòng.");
        }

        foreach (var detail in _details)
        {
            if (detail.SoLuong <= 0)
            {
                throw new InvalidOperationException($"Số lượng dịch vụ '{detail.TenDichVu}' phải lớn hơn 0.");
            }
            if (detail.DonGia < 0 || detail.ThanhTien < 0)
            {
                throw new InvalidOperationException($"Đơn giá dịch vụ '{detail.TenDichVu}' không được âm.");
            }
        }
    }

    private void EnsureRoomLine(decimal roomMoney, int nights)
    {
        var roomLine = _details.FirstOrDefault(IsRoomLine);
        if (roomLine is null)
        {
            _details.Insert(0, new InvoiceDetailInfo
            {
                MaDichVu = null,
                TenDichVu = "Tiền phòng",
                SoLuong = nights,
                DonGia = nights == 0 ? 0 : roomMoney / nights
            });
            return;
        }

        roomLine.SoLuong = nights;
        roomLine.DonGia = nights == 0 ? 0 : roomMoney / nights;
    }

    private void BindServiceGrid()
    {
        RefreshServiceGridNumbers();
        _serviceGrid.DataSource = _details;
    }

    private void RefreshServiceGridNumbers()
    {
        for (var i = 0; i < _details.Count; i++)
        {
            _details[i].STT = i + 1;
        }
        _details.ResetBindings();
    }

    private void UpdateCustomerInfo()
    {
        if (_loading)
        {
            return;
        }

        var customer = SelectedCustomer();
        _phoneBox.Text = customer?.SoDienThoai ?? "";
    }

    private void UpdateRoomInfoAndTotals()
    {
        if (_loading)
        {
            return;
        }

        var room = SelectedRoom();
        _roomTypeBox.Text = room is null ? "" : $"{room.TenLoaiPhong} - {FormatMoney(room.GiaPhong)}/đêm";
        TinhTongTien();
    }

    private void UpdateChangeAndButtons()
    {
        var total = ParseMoney(_totalPaymentLabel.Text);
        var paid = ParseMoney(_paidBox.Text);
        var change = Math.Max(0, paid - total);
        _changeLabel.Text = FormatMoney(change);
        _changeLabel.ForeColor = paid >= total ? Green : Red;
        SetPermissionsAndButtons();
    }

    private void SetPermissionsAndButtons()
    {
        var isPaid = _currentInvoice?.TrangThai == "Đã thanh toán";
        var hasInvoice = !string.IsNullOrWhiteSpace(_invoiceIdBox.Text);
        var paidEnough = ParseMoney(_paidBox.Text) >= ParseMoney(_totalPaymentLabel.Text);

        _saveButton.Enabled = hasInvoice && (_isNewInvoice || !isPaid);
        _editButton.Enabled = hasInvoice && !_isNewInvoice && !isPaid;
        _deleteButton.Enabled = hasInvoice && !_isNewInvoice && !isPaid;
        _payButton.Enabled = hasInvoice && !_isNewInvoice && !isPaid && paidEnough;
        _printButton.Enabled = hasInvoice;
        _pdfButton.Enabled = hasInvoice;
        _addServiceButton.Enabled = hasInvoice && (_isNewInvoice || !isPaid);
        _removeServiceButton.Enabled = _addServiceButton.Enabled;
        SetInvoiceInputsEnabled(!isPaid || _isNewInvoice);
    }

    private void SetInvoiceInputsEnabled(bool enabled)
    {
        _createdPicker.Enabled = enabled;
        _customerCombo.Enabled = enabled;
        _roomCombo.Enabled = enabled;
        _checkinPicker.Enabled = enabled;
        _checkoutPicker.Enabled = enabled;
        _paymentCombo.Enabled = enabled;
        _noteBox.ReadOnly = !enabled;
        _serviceCombo.Enabled = enabled;
        _serviceQtyInput.Enabled = enabled;
        _serviceGrid.ReadOnly = !enabled;
        _surchargeBox.ReadOnly = !enabled;
        _discountBox.ReadOnly = !enabled;
        _vatBox.ReadOnly = !enabled;
        _paidBox.ReadOnly = !enabled;
    }

    private void SetStatus(string status)
    {
        _statusLabel.Text = status;
        _statusLabel.BackColor = status == "Đã thanh toán" ? Color.FromArgb(220, 247, 232) : Color.FromArgb(255, 243, 224);
        _statusLabel.ForeColor = status == "Đã thanh toán" ? Color.FromArgb(28, 121, 77) : Color.FromArgb(177, 93, 4);
    }

    private int CalculateNights()
    {
        return Math.Max(1, (int)Math.Ceiling((_checkoutPicker.Value - _checkinPicker.Value).TotalDays));
    }

    private KhachHangInfo? SelectedCustomer() => _customerCombo.SelectedItem as KhachHangInfo;

    private RoomInfo? SelectedRoom() => _roomCombo.SelectedItem as RoomInfo;

    private static bool IsRoomLine(InvoiceDetailInfo detail)
    {
        return detail.MaDichVu is null || detail.TenDichVu.Equals("Tiền phòng", StringComparison.OrdinalIgnoreCase);
    }

    private static void SetComboValue(ComboBox combo, int value)
    {
        combo.SelectedValue = value;
        if (combo.SelectedValue is null || Convert.ToInt32(combo.SelectedValue) != value)
        {
            for (var i = 0; i < combo.Items.Count; i++)
            {
                var property = combo.Items[i]?.GetType().GetProperty(combo.ValueMember);
                if (property?.GetValue(combo.Items[i]) is int itemValue && itemValue == value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }
    }

    private void SelectInvoiceInGrid(string invoiceId)
    {
        foreach (DataGridViewRow row in _invoiceGrid.Rows)
        {
            if (row.DataBoundItem is InvoiceListRow invoice && invoice.MaHoaDon == invoiceId)
            {
                row.Selected = true;
                _invoiceGrid.CurrentCell = row.Cells[0];
                LoadChiTietHoaDon(invoiceId);
                return;
            }
        }
    }

    private Panel BuildSidebar()
    {
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 276, BackColor = Navy, Padding = new Padding(24, 28, 24, 24) };

        var logoMark = new Label
        {
            Text = "A",
            Location = new Point(24, 28),
            Size = new Size(54, 54),
            Font = Ui.DefaultFont(25, FontStyle.Bold),
            ForeColor = Navy,
            BackColor = Gold,
            TextAlign = ContentAlignment.MiddleCenter
        };
        using (var path = Ui.RoundedRect(new Rectangle(0, 0, logoMark.Width, logoMark.Height), 18))
        {
            logoMark.Region = new Region(path);
        }
        sidebar.Controls.Add(logoMark);

        sidebar.Controls.Add(new Label
        {
            Text = "ARULA",
            Location = new Point(92, 29),
            Size = new Size(148, 28),
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent
        });
        sidebar.Controls.Add(new Label
        {
            Text = "Hotel Manager",
            Location = new Point(93, 58),
            Size = new Size(140, 23),
            Font = Ui.DefaultFont(9),
            ForeColor = Color.FromArgb(162, 180, 201),
            BackColor = Color.Transparent
        });

        var navItems = new[]
        {
            ("\uE80F", "Trang chủ", (Action)(() => LamMoi()), false),
            ("\uE7EE", "Quản lý phòng", OpenRoomManagement, false),
            ("\uE716", "Khách hàng", OpenCustomerManagement, false),
            ("\uE719", "Dịch vụ", OpenServiceManagement, false),
            ("\uE8A5", "Hóa đơn", (Action)(() => { }), true),
            ("\uE8C7", "Thanh toán", ThanhToanHoaDon, false),
            ("\uE9D2", "Báo cáo", OpenReport, false),
            ("\uE713", "Cài đặt", OpenSettings, false)
        };

        var top = 136;
        foreach (var (icon, text, action, selected) in navItems)
        {
            var button = new SidebarNavButton
            {
                IconText = icon,
                LabelText = text,
                Selected = selected,
                Location = new Point(24, top),
                Size = new Size(228, 56)
            };
            button.Click += (_, _) => action();
            sidebar.Controls.Add(button);
            top += 66;
        }

        var shiftCard = new Panel
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            Location = new Point(24, 914),
            Size = new Size(228, 118),
            BackColor = NavySoft
        };
        using (var path = Ui.RoundedRect(new Rectangle(0, 0, shiftCard.Width, shiftCard.Height), 18))
        {
            shiftCard.Region = new Region(path);
        }
        shiftCard.Controls.Add(CreateSidebarLabel("Ca trực hiện tại", 18, 16, 9, FontStyle.Bold, Color.FromArgb(174, 189, 206)));
        shiftCard.Controls.Add(CreateSidebarLabel(AppData.CurrentShift, 18, 43, 17, FontStyle.Bold, Color.White));
        shiftCard.Controls.Add(CreateSidebarLabel("Lễ tân • Quầy chính", 18, 78, 9, FontStyle.Regular, Color.FromArgb(174, 189, 206)));
        sidebar.Controls.Add(shiftCard);
        sidebar.Resize += (_, _) => shiftCard.Top = sidebar.Height - shiftCard.Height - 28;
        return sidebar;
    }

    private static Label CreateSidebarLabel(string text, int x, int y, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(180, 28),
            Font = Ui.DefaultFont(size, style),
            ForeColor = color,
            BackColor = Color.Transparent
        };
    }

    private Panel BuildTopbar()
    {
        var topbar = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.White };
        topbar.Paint += (_, e) =>
        {
            using var line = new Pen(Color.FromArgb(229, 235, 242), 1);
            e.Graphics.DrawLine(line, 0, topbar.Height - 1, topbar.Width, topbar.Height - 1);
        };

        var title = new Label
        {
            Text = "Quản lý hóa đơn khách sạn",
            Location = new Point(34, 18),
            Size = new Size(390, 38),
            Font = Ui.DefaultFont(21, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent
        };
        topbar.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "Tạo, lưu, thanh toán, in hóa đơn và xuất PDF",
            Location = new Point(36, 55),
            Size = new Size(390, 24),
            Font = Ui.DefaultFont(10),
            ForeColor = Muted,
            BackColor = Color.Transparent
        };
        topbar.Controls.Add(subtitle);

        var searchPanel = new RoundedPanel
        {
            Location = new Point(520, 18),
            Size = new Size(500, 46),
            CornerRadius = 16,
            BackColor = Color.FromArgb(247, 249, 252),
            BorderColor = Color.FromArgb(222, 229, 237),
            BorderSize = 1
        };
        searchPanel.Controls.Add(new Label
        {
            Text = "\uE721",
            Font = new Font("Segoe MDL2 Assets", 16),
            Location = new Point(18, 9),
            Size = new Size(28, 28),
            ForeColor = Color.FromArgb(100, 116, 139),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        });
        _searchBox = new TextBox
        {
            PlaceholderText = "Tìm mã hóa đơn, tên khách hàng, số phòng...",
            BorderStyle = BorderStyle.None,
            Location = new Point(56, 12),
            Size = new Size(440, 24),
            Font = Ui.DefaultFont(11),
            ForeColor = TextDark,
            BackColor = Color.FromArgb(247, 249, 252)
        };
        searchPanel.Controls.Add(_searchBox);
        topbar.Controls.Add(searchPanel);

        _employeeNameLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Text = AppSession.CurrentUser?.HoTen ?? AppData.CurrentManager,
            Location = new Point(1230, 22),
            Size = new Size(190, 25),
            Font = Ui.DefaultFont(11, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight
        };
        topbar.Controls.Add(_employeeNameLabel);

        _employeeRoleLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Text = $"Nhân viên đăng nhập • {AppSession.CurrentUser?.VaiTro ?? AppData.CurrentRole}",
            Location = new Point(1180, 48),
            Size = new Size(240, 25),
            Font = Ui.DefaultFont(9),
            ForeColor = Muted,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight
        };
        topbar.Controls.Add(_employeeRoleLabel);

        var notification = new IconCircleButton
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            IconText = "\uEA8F",
            Location = new Point(1512, 22),
            Size = new Size(44, 44)
        };
        topbar.Controls.Add(notification);

        var avatar = new AvatarBadge
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Initials = "AD",
            Location = new Point(1576, 17),
            Size = new Size(54, 54)
        };
        topbar.Controls.Add(avatar);

        topbar.Resize += (_, _) =>
        {
            avatar.Left = topbar.Width - 80;
            notification.Left = avatar.Left - 64;
            _employeeNameLabel.Left = notification.Left - _employeeNameLabel.Width - 18;
            _employeeRoleLabel.Left = _employeeNameLabel.Right - _employeeRoleLabel.Width;
            var rightLimit = Math.Min(_employeeRoleLabel.Left, _employeeNameLabel.Left) - 24;
            var desiredLeft = topbar.Width >= 1400 ? 570 : 360;
            searchPanel.Left = Math.Max(340, Math.Min(desiredLeft, rightLimit - 280));
            searchPanel.Width = Math.Max(280, rightLimit - searchPanel.Left);
            _searchBox.Width = searchPanel.Width - 78;
            title.Width = Math.Max(260, searchPanel.Left - title.Left - 24);
            subtitle.Width = title.Width;
        };

        return topbar;
    }

    private DashboardCard BuildInvoiceInfoCard()
    {
        var card = CreateCard("Thông tin hóa đơn");
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 58, 10, 14),
            ColumnCount = 4,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        for (var i = 0; i < 4; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (var i = 0; i < 3; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

        _invoiceIdBox = CreateTextInput(readOnly: true);
        _createdPicker = CreateDateInput();
        _customerCombo = CreateCombo();
        _phoneBox = CreateTextInput(readOnly: true);
        _roomCombo = CreateCombo();
        _roomTypeBox = CreateTextInput(readOnly: true);
        _checkinPicker = CreateDateInput();
        _checkoutPicker = CreateDateInput();
        _nightsBox = CreateTextInput(readOnly: true);
        _employeeBox = CreateTextInput(readOnly: true);
        _paymentCombo = CreateCombo();
        _paymentCombo.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
        _noteBox = CreateTextInput();

        AddField(table, "Mã hóa đơn", _invoiceIdBox);
        AddField(table, "Ngày lập", _createdPicker);
        AddField(table, "Tên khách hàng", _customerCombo);
        AddField(table, "Số điện thoại", _phoneBox);
        AddField(table, "Số phòng", _roomCombo);
        AddField(table, "Loại phòng", _roomTypeBox);
        AddField(table, "Ngày nhận phòng", _checkinPicker);
        AddField(table, "Ngày trả phòng", _checkoutPicker);
        AddField(table, "Số đêm", _nightsBox);
        AddField(table, "Nhân viên lập", _employeeBox);
        AddField(table, "Phương thức", _paymentCombo);
        AddField(table, "Ghi chú", _noteBox);

        card.Controls.Add(table);
        return card;
    }

    private DashboardCard BuildHotelImageCard()
    {
        var card = new DashboardCard
        {
            BackColor = Color.White,
            BorderColor = CardBorder,
            BorderSize = 1,
            CornerRadius = 16,
            Padding = new Padding(10)
        };
        _hotelImageView = new RoundedImageView
        {
            Dock = DockStyle.Fill,
            CornerRadius = 14,
            BackColor = Color.White,
            FitImage = true,
            ShowOverlay = false,
            ImagePath = DefaultHotelImagePath()
        };
        card.Controls.Add(_hotelImageView);
        return card;
    }

    private void UpdateHotelImage()
    {
        if (_hotelImageView is null)
        {
            return;
        }

        _hotelImageView.ImagePath = !string.IsNullOrWhiteSpace(_settings.LogoPath) && File.Exists(_settings.LogoPath)
            ? _settings.LogoPath
            : DefaultHotelImagePath();
    }

    private static string DefaultHotelImagePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "Assets", "arula-logo.png");
    }

    private DashboardCard BuildServiceCard()
    {
        var card = CreateCard("Danh sách hóa đơn và chi tiết dịch vụ");

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 58, 20, 18),
            ColumnCount = 1,
            RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        card.Controls.Add(layout);

        layout.Controls.Add(new Label
        {
            Text = "Danh sách hóa đơn",
            Dock = DockStyle.Fill,
            Font = UITheme.Font(11, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var invoicePanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 10)
        };
        layout.Controls.Add(invoicePanel, 0, 1);

        _invoiceGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false
        };
        StyleModernGrid(_invoiceGrid, compact: true);
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.MaHoaDon), "Mã HĐ", 110));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.KhachHang), "Khách hàng", 190));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.SoPhong), "Phòng", 80));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.SoDienThoai), "SĐT", 120));
        _invoiceGrid.Columns.Add(CreateMoneyColumn(nameof(InvoiceListRow.TongThanhToan), "Tổng tiền", 140));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.TrangThai), "Trạng thái", 130));
        invoicePanel.Controls.Add(_invoiceGrid);

        _emptySearchLabel = new Label
        {
            Text = "",
            Dock = DockStyle.Fill,
            Font = UITheme.Font(11, FontStyle.Bold),
            ForeColor = Red,
            BackColor = Color.White,
            Visible = false,
            TextAlign = ContentAlignment.MiddleCenter
        };
        invoicePanel.Controls.Add(_emptySearchLabel);
        _emptySearchLabel.BringToFront();

        var serviceToolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 6, 0, 6),
            Margin = new Padding(0)
        };
        layout.Controls.Add(serviceToolbar, 0, 2);

        serviceToolbar.Controls.Add(new Label
        {
            Text = "Chi tiết dịch vụ",
            Size = new Size(150, 38),
            Font = UITheme.Font(11, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 14, 0)
        });

        _serviceCombo = CreateCombo();
        _serviceCombo.Size = new Size(240, 34);
        _serviceCombo.Margin = new Padding(0, 2, 10, 0);
        serviceToolbar.Controls.Add(_serviceCombo);

        _serviceQtyInput = new NumericUpDown
        {
            Size = new Size(76, 34),
            Minimum = 1,
            Maximum = 99,
            Value = 1,
            Font = UITheme.Font(10),
            Margin = new Padding(0, 2, 10, 0)
        };
        serviceToolbar.Controls.Add(_serviceQtyInput);

        _addServiceButton = UITheme.Button("Thêm dịch vụ", Green, 142);
        _addServiceButton.Height = 38;
        _addServiceButton.Margin = new Padding(0, 0, 10, 0);
        serviceToolbar.Controls.Add(_addServiceButton);

        _removeServiceButton = UITheme.Button("Xóa dịch vụ", Red, 134);
        _removeServiceButton.Height = 38;
        _removeServiceButton.Margin = new Padding(0);
        serviceToolbar.Controls.Add(_removeServiceButton);

        _serviceGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            AutoGenerateColumns = false
        };
        StyleModernGrid(_serviceGrid);
        _serviceGrid.Columns.Add(CreateColumn(nameof(InvoiceDetailInfo.STT), "STT", 70, readOnly: true));
        _serviceGrid.Columns.Add(CreateColumn(nameof(InvoiceDetailInfo.TenDichVu), "Tên dịch vụ", 280, readOnly: true));
        _serviceGrid.Columns.Add(CreateColumn(nameof(InvoiceDetailInfo.SoLuong), "Số lượng", 110));
        _serviceGrid.Columns.Add(CreateMoneyColumn(nameof(InvoiceDetailInfo.DonGia), "Đơn giá", 150, readOnly: true));
        _serviceGrid.Columns.Add(CreateMoneyColumn(nameof(InvoiceDetailInfo.ThanhTien), "Thành tiền", 170, readOnly: true));
        layout.Controls.Add(_serviceGrid, 0, 3);
        return card;
    }

    private DashboardCard BuildCompactSummaryCard()
    {
        var card = CreateCard("Tổng tiền");
        card.AutoScroll = true;
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 58, 20, 18),
            ColumnCount = 2,
            RowCount = 11
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        card.Controls.Add(layout);

        _roomMoneyLabel = AddCompactSummaryValueRow(layout, "Tiền phòng", 0);
        _serviceMoneyLabel = AddCompactSummaryValueRow(layout, "Tiền dịch vụ", 1);
        _surchargeBox = AddCompactSummaryInputRow(layout, "Phụ thu", 2);
        _discountBox = AddCompactSummaryInputRow(layout, "Giảm giá", 3);
        AddCompactSummaryVatRow(layout, 4);

        var line = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 0, 6),
            BackColor = Color.FromArgb(222, 229, 237)
        };
        layout.Controls.Add(line, 0, 5);
        layout.SetColumnSpan(line, 2);

        var totalCaption = CreateCompactSummaryLabel("Tổng thanh toán", bold: true);
        layout.Controls.Add(totalCaption, 0, 6);
        layout.SetColumnSpan(totalCaption, 2);

        _totalPaymentLabel = new Label
        {
            Text = "0 đ",
            Dock = DockStyle.Fill,
            Font = Ui.DefaultFont(26, FontStyle.Bold),
            ForeColor = Blue,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        layout.Controls.Add(_totalPaymentLabel, 0, 7);
        layout.SetColumnSpan(_totalPaymentLabel, 2);

        _paidBox = AddCompactSummaryInputRow(layout, "Số tiền khách đưa", 8);
        _changeLabel = AddCompactSummaryValueRow(layout, "Tiền thừa", 9, Green);
        _statusLabel = new Label
        {
            Text = "Chưa thanh toán",
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            Size = new Size(150, 34),
            Margin = new Padding(0, 4, 0, 0),
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        layout.Controls.Add(_statusLabel, 0, 10);
        layout.SetColumnSpan(_statusLabel, 2);
        SetStatus("Chưa thanh toán");
        return card;
    }

    private static Label CreateCompactSummaryLabel(string text, bool bold = false)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            Font = Ui.DefaultFont(10, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = Muted,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };
    }

    private Label AddCompactSummaryValueRow(TableLayoutPanel table, string caption, int row, Color? color = null)
    {
        table.Controls.Add(CreateCompactSummaryLabel(caption), 0, row);
        var value = new Label
        {
            Text = "0 đ",
            Dock = DockStyle.Fill,
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = color ?? TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };
        table.Controls.Add(value, 1, row);
        return value;
    }

    private TextBox AddCompactSummaryInputRow(TableLayoutPanel table, string caption, int row)
    {
        table.Controls.Add(CreateCompactSummaryLabel(caption), 0, row);
        var box = CreateCompactSummaryTextBox();
        table.Controls.Add(box, 1, row);
        return box;
    }

    private void AddCompactSummaryVatRow(TableLayoutPanel table, int row)
    {
        table.Controls.Add(CreateCompactSummaryLabel("VAT (%)"), 0, row);
        var vatPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        vatPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
        vatPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _vatBox = CreateCompactSummaryTextBox();
        _vatMoneyLabel = new Label
        {
            Text = "0 đ",
            Dock = DockStyle.Fill,
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Margin = Padding.Empty
        };
        vatPanel.Controls.Add(_vatBox, 0, 0);
        vatPanel.Controls.Add(_vatMoneyLabel, 1, 0);
        table.Controls.Add(vatPanel, 1, row);
    }

    private static TextBox CreateCompactSummaryTextBox()
    {
        return new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4),
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right,
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = TextDark,
            Text = "0"
        };
    }

    private DashboardCard BuildSummaryCard()
    {
        var card = CreateCard("Tổng tiền");
        card.AutoScroll = true;
        var y = 78;
        _roomMoneyLabel = AddSummaryTextRow(card, "Tiền phòng", y); y += 42;
        _serviceMoneyLabel = AddSummaryTextRow(card, "Tiền dịch vụ", y); y += 42;
        _surchargeBox = AddSummaryInputRow(card, "Phụ thu", y); y += 42;
        _discountBox = AddSummaryInputRow(card, "Giảm giá", y); y += 42;
        _vatBox = AddSummaryInputRow(card, "VAT (%)", y, width: 90);
        _vatMoneyLabel = AddRightValue(card, "0 đ", y, 118);
        y += 52;

        var line = new Panel { Location = new Point(28, y - 14), Size = new Size(420, 1), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top, BackColor = Color.FromArgb(222, 229, 237) };
        card.Controls.Add(line);
        card.Controls.Add(new Label { Text = "Tổng thanh toán", Location = new Point(28, y), Size = new Size(220, 30), Font = Ui.DefaultFont(11, FontStyle.Bold), ForeColor = Muted, BackColor = Color.Transparent });
        _totalPaymentLabel = new Label
        {
            Text = "0 đ",
            Location = new Point(28, y + 32),
            Size = new Size(420, 50),
            Font = Ui.DefaultFont(28, FontStyle.Bold),
            ForeColor = Blue,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        card.Controls.Add(_totalPaymentLabel);

        y += 104;
        _paidBox = AddSummaryInputRow(card, "Số tiền khách đưa", y); y += 48;
        _changeLabel = AddSummaryTextRow(card, "Tiền thừa", y, Green); y += 50;

        _statusLabel = new Label
        {
            Text = "Chưa thanh toán",
            Location = new Point(28, y),
            Size = new Size(168, 36),
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        card.Controls.Add(_statusLabel);
        SetStatus("Chưa thanh toán");

        card.Resize += (_, _) =>
        {
            line.Width = card.Width - 56;
            _totalPaymentLabel.Width = Math.Max(210, card.Width - 56);
        };
        return card;
    }

    private DashboardCard BuildActionsCard()
    {
        var card = new DashboardCard { BackColor = Color.White, BorderColor = CardBorder, BorderSize = 1, CornerRadius = 16, Padding = new Padding(20, 14, 20, 10) };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, WrapContents = true, AutoScroll = false, Padding = new Padding(0, 4, 0, 0) };
        card.Controls.Add(flow);

        _newButton = CreateActionButton("Thêm hóa đơn", "\uE710", Color.FromArgb(73, 89, 110));
        _saveButton = CreateActionButton("Lưu hóa đơn", "\uE74E", Green);
        _editButton = CreateActionButton("Sửa hóa đơn", "\uE70F", Color.FromArgb(94, 111, 132));
        _deleteButton = CreateActionButton("Xóa hóa đơn", "\uE74D", Red);
        _payButton = CreateActionButton("Thanh toán", "\uE8C7", Blue);
        _printButton = CreateActionButton("In hóa đơn", "\uE749", Color.FromArgb(228, 147, 35));
        _pdfButton = CreateActionButton("Xuất PDF", "\uE8A5", Color.FromArgb(142, 92, 198));
        _refreshButton = CreateActionButton("Làm mới", "\uE72C", Color.FromArgb(39, 154, 142));

        flow.Controls.AddRange(new Control[] { _newButton, _saveButton, _editButton, _deleteButton, _payButton, _printButton, _pdfButton, _refreshButton });
        return card;
    }

    private DashboardCard CreateCard(string title)
    {
        var card = new DashboardCard { BackColor = Color.White, BorderColor = CardBorder, BorderSize = 1, CornerRadius = 16, Padding = new Padding(20) };
        card.Controls.Add(new Label { Text = title, Location = new Point(20, 20), Size = new Size(420, 30), Font = Ui.DefaultFont(14, FontStyle.Bold), ForeColor = TextDark, BackColor = Color.Transparent });
        return card;
    }

    private static TextBox CreateTextInput(bool readOnly = false)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = Ui.DefaultFont(10, readOnly ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = TextDark,
            BackColor = Color.FromArgb(248, 251, 254),
            ReadOnly = readOnly
        };
    }

    private static ComboBox CreateCombo()
    {
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Ui.DefaultFont(10),
            ForeColor = TextDark,
            BackColor = Color.White
        };
    }

    private static DateTimePicker CreateDateInput()
    {
        return new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm",
            Font = Ui.DefaultFont(10)
        };
    }

    private static void AddField(TableLayoutPanel table, string caption, Control input)
    {
        var panel = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 10),
            CornerRadius = 12,
            BackColor = Color.FromArgb(248, 251, 254),
            BorderColor = Color.FromArgb(226, 233, 240),
            BorderSize = 1,
            Padding = new Padding(11, 6, 11, 7),
            MinimumSize = new Size(132, 56)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var label = new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            Font = Ui.DefaultFont(8, FontStyle.Bold),
            ForeColor = Color.FromArgb(103, 119, 136),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.BottomLeft,
            Margin = Padding.Empty
        };

        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 2, 0, 0);
        input.MinimumSize = new Size(80, 26);
        if (input is TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.None;
            textBox.Margin = new Padding(0, 5, 0, 0);
        }

        layout.Controls.Add(label, 0, 0);
        layout.Controls.Add(input, 0, 1);
        panel.Controls.Add(layout);
        table.Controls.Add(panel);
    }

    private Label AddSummaryTextRow(Control parent, string label, int y, Color? color = null)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(28, y), Size = new Size(150, 26), Font = Ui.DefaultFont(10), ForeColor = Muted, BackColor = Color.Transparent });
        var value = AddRightValue(parent, "0 đ", y, 190);
        value.ForeColor = color ?? TextDark;
        return value;
    }

    private TextBox AddSummaryInputRow(Control parent, string label, int y, int width = 150)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(28, y), Size = new Size(150, 26), Font = Ui.DefaultFont(10), ForeColor = Muted, BackColor = Color.Transparent });
        var box = new TextBox
        {
            Location = new Point(230, y - 4),
            Size = new Size(width, 30),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right,
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = TextDark,
            Text = "0"
        };
        parent.Controls.Add(box);
        parent.Resize += (_, _) => box.Left = parent.Width - box.Width - 28;
        return box;
    }

    private Label AddRightValue(Control parent, string text, int y, int left)
    {
        var value = new Label
        {
            Text = text,
            Location = new Point(left, y),
            Size = new Size(160, 26),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Font = Ui.DefaultFont(10, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight
        };
        parent.Controls.Add(value);
        parent.Resize += (_, _) => value.Left = parent.Width - value.Width - 28;
        return value;
    }

    private static RoundButton CreateActionButton(string text, string icon, Color color)
    {
        var button = Ui.Button(text, color, Color.White, 14);
        button.Font = UITheme.Font(10, FontStyle.Bold);
        button.Size = new Size(164, 44);
        button.MinimumSize = new Size(142, 44);
        button.Margin = new Padding(0, 0, 10, 8);
        return button;
    }

    private static DataGridViewTextBoxColumn CreateColumn(string property, string header, int width, bool readOnly = false)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, Width = width, FillWeight = width, MinimumWidth = Math.Min(width, 80), ReadOnly = readOnly };
    }

    private static DataGridViewTextBoxColumn CreateMoneyColumn(string property, string header, int width, bool readOnly = false)
    {
        var column = CreateColumn(property, header, width, readOnly);
        column.DefaultCellStyle.Format = "N0";
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return column;
    }

    private static void StyleModernGrid(DataGridView grid, bool compact = false)
    {
        UITheme.StyleDataGridView(grid);
        grid.ColumnHeadersHeight = compact ? 38 : 46;
        grid.RowTemplate.Height = compact ? 32 : 42;
    }

    private void LayoutDashboard()
    {
        var pad = 28;
        var gap = 24;
        var rightWidth = Math.Min(500, Math.Max(390, _content.Width / 3));
        var leftX = pad;
        var rightX = Math.Max(leftX + 760, _content.Width - pad - rightWidth);
        var leftWidth = Math.Max(620, rightX - leftX - gap);
        var topY = pad;
        var topHeight = Math.Max(216, Math.Min(252, _content.Height / 4));
        var midY = topY + topHeight + gap;
        var actionHeight = 116;
        var actionY = _content.Height - pad - actionHeight;
        var midHeight = Math.Max(300, actionY - midY - gap);

        _invoiceCard.Bounds = new Rectangle(leftX, topY, leftWidth, topHeight);
        _hotelImageCard.Bounds = new Rectangle(rightX, topY, rightWidth, topHeight);
        _serviceCard.Bounds = new Rectangle(leftX, midY, leftWidth, midHeight);
        _summaryCard.Bounds = new Rectangle(rightX, midY, rightWidth, midHeight);
        _actionsCard.Bounds = new Rectangle(leftX, actionY, _content.Width - pad * 2, actionHeight);
    }

    private void OpenRoomManagement()
    {
        using var form = new RoomManagementForm(_repository);
        form.ShowDialog(this);
        LoadLookups();
    }

    private void OpenCustomerManagement()
    {
        using var form = new CustomerManagementForm(_repository);
        form.ShowDialog(this);
        LoadLookups();
    }

    private void OpenServiceManagement()
    {
        using var form = new ServiceManagementForm(_repository);
        form.ShowDialog(this);
        LoadLookups();
    }

    private void OpenReport()
    {
        using var form = new ReportForm(_repository);
        form.ShowDialog(this);
    }

    private void OpenSettings()
    {
        using var form = new SettingsForm(_repository);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _settings = _repository.GetSettings();
            _vatBox.Text = _settings.VATMacDinh.ToString("0.##");
            UpdateHotelImage();
        }
    }

    private static string FormatMoney(decimal value) => $"{value:N0} đ";
    private static string FormatNumber(decimal value) => value == 0 ? "0" : value.ToString("N0");
    private static decimal ParseDecimal(string value) => TryParseMoneyValue(value, out var result) ? result : 0;
    private static decimal ParseMoney(string value) => ParseDecimal(value);
    private static decimal ParsePercent(string value) => TryParsePercentValue(value, out var result) ? result : 0;

    private static decimal ParseMoneyRequired(string value, string fieldName)
    {
        if (!TryParseMoneyValue(value, out var result))
        {
            throw new InvalidOperationException($"{fieldName} phải là số hợp lệ.");
        }
        return result;
    }

    private static decimal ParsePercentRequired(string value, string fieldName)
    {
        if (!TryParsePercentValue(value, out var result))
        {
            throw new InvalidOperationException($"{fieldName} phải là số hợp lệ.");
        }
        return result;
    }

    private static bool TryParseMoneyValue(string value, out decimal result)
    {
        result = 0;
        var cleaned = value
            .Replace("đ", "", StringComparison.OrdinalIgnoreCase)
            .Replace(" ", "")
            .Trim();
        if (cleaned.Length == 0)
        {
            return true;
        }
        if (cleaned.Any(ch => !char.IsDigit(ch) && ch != ',' && ch != '.' && ch != '-'))
        {
            return false;
        }
        if (cleaned.Count(ch => ch == '-') > 1 || (cleaned.Contains('-') && !cleaned.StartsWith("-", StringComparison.Ordinal)))
        {
            return false;
        }

        var negative = cleaned.StartsWith("-", StringComparison.Ordinal);
        cleaned = cleaned.Replace("-", "").Replace(",", "").Replace(".", "");
        if (cleaned.Length == 0 || !cleaned.All(char.IsDigit))
        {
            return false;
        }
        if (!decimal.TryParse(cleaned, out result))
        {
            return false;
        }
        if (negative)
        {
            result = -result;
        }
        return true;
    }

    private static bool TryParsePercentValue(string value, out decimal result)
    {
        var cleaned = value.Replace("%", "").Trim().Replace(',', '.');
        return cleaned.Length == 0
            ? (result = 0) == 0
            : decimal.TryParse(cleaned, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out result);
    }
}

public static class InvoicePrintHelper
{
    public static void ShowPreview(IWin32Window owner, InvoiceInfo invoice, HotelSettingsInfo settings)
    {
        var text = BuildInvoiceText(invoice, settings);
        using var document = new PrintDocument { DocumentName = $"HoaDon_{invoice.MaHoaDon}" };
        var offset = 0;
        document.PrintPage += (_, e) =>
        {
            if (e.Graphics is null)
            {
                e.HasMorePages = false;
                return;
            }

            var graphics = e.Graphics;
            using var font = new Font("Consolas", 10);
            var lines = text.Split(Environment.NewLine);
            var y = e.MarginBounds.Top;
            var lineHeight = (int)font.GetHeight(graphics) + 4;
            while (offset < lines.Length)
            {
                if (y + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
                graphics.DrawString(lines[offset], font, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                offset++;
            }
            e.HasMorePages = false;
        };

        using var preview = new PrintPreviewDialog
        {
            Document = document,
            Width = 980,
            Height = 720,
            StartPosition = FormStartPosition.CenterParent
        };
        preview.ShowDialog(owner);
    }

    public static string BuildInvoiceText(InvoiceInfo invoice, HotelSettingsInfo settings)
    {
        var builder = new StringBuilder();
        builder.AppendLine(settings.TenKhachSan.ToUpperInvariant());
        builder.AppendLine(settings.DiaChi);
        builder.AppendLine($"Điện thoại: {settings.SoDienThoai}");
        builder.AppendLine(new string('=', 62));
        builder.AppendLine($"HÓA ĐƠN THANH TOÁN: {invoice.MaHoaDon}");
        builder.AppendLine($"Ngày lập: {invoice.NgayLap:dd/MM/yyyy HH:mm}     Nhân viên: {invoice.TenNhanVien}");
        builder.AppendLine($"Khách hàng: {invoice.TenKhachHang}     SĐT: {invoice.SoDienThoai}");
        builder.AppendLine($"Phòng: {invoice.SoPhong} - {invoice.LoaiPhong}");
        builder.AppendLine($"Nhận phòng: {invoice.NgayNhanPhong:dd/MM/yyyy HH:mm}");
        builder.AppendLine($"Trả phòng : {invoice.NgayTraPhong:dd/MM/yyyy HH:mm}     Số đêm: {invoice.SoDem}");
        builder.AppendLine(new string('-', 62));
        builder.AppendLine($"{"STT",3} {"Tên dịch vụ",-28} {"SL",4} {"Đơn giá",11} {"T.Tiền",11}");
        builder.AppendLine(new string('-', 62));
        foreach (var detail in invoice.ChiTiet)
        {
            builder.AppendLine($"{detail.STT,3} {Trim(detail.TenDichVu, 28),-28} {detail.SoLuong,4} {detail.DonGia,11:N0} {detail.ThanhTien,11:N0}");
        }
        builder.AppendLine(new string('-', 62));
        builder.AppendLine($"Tiền phòng      : {invoice.TienPhong,18:N0} đ");
        builder.AppendLine($"Tiền dịch vụ    : {invoice.TienDichVu,18:N0} đ");
        builder.AppendLine($"Phụ thu         : {invoice.PhuThu,18:N0} đ");
        builder.AppendLine($"Giảm giá        : {invoice.GiamGia,18:N0} đ");
        builder.AppendLine($"VAT ({invoice.VAT:0.##}%)       : {invoice.TienVAT,18:N0} đ");
        builder.AppendLine($"TỔNG THANH TOÁN : {invoice.TongThanhToan,18:N0} đ");
        builder.AppendLine($"Khách đưa       : {invoice.TienKhachDua,18:N0} đ");
        builder.AppendLine($"Tiền thừa       : {invoice.TienThua,18:N0} đ");
        builder.AppendLine($"Trạng thái      : {invoice.TrangThai}");
        if (invoice.NgayThanhToan.HasValue)
        {
            builder.AppendLine($"Ngày thanh toán : {invoice.NgayThanhToan:dd/MM/yyyy HH:mm}");
        }
        builder.AppendLine();
        builder.AppendLine("Cảm ơn quý khách và hẹn gặp lại.");
        return builder.ToString();
    }

    private static string Trim(string value, int length) => value.Length <= length ? value : value[..(length - 3)] + "...";
}

public static class SimplePdfExporter
{
    public static void ExportInvoice(string path, InvoiceInfo invoice, HotelSettingsInfo settings)
    {
        using var invoiceImage = RenderInvoiceImage(InvoicePrintHelper.BuildInvoiceText(invoice, settings));
        using var imageStream = new MemoryStream();
        invoiceImage.Save(imageStream, ImageFormat.Jpeg);
        var imageBytes = imageStream.ToArray();

        var pageWidth = 595m;
        var pageHeight = Math.Round(pageWidth * invoiceImage.Height / invoiceImage.Width, 2);
        var pageWidthText = pageWidth.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        var pageHeightText = pageHeight.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        var content = $"q\n{pageWidthText} 0 0 {pageHeightText} 0 0 cm\n/Im0 Do\nQ\n";
        var contentBytes = Encoding.ASCII.GetBytes(content);

        using var file = new FileStream(path, FileMode.Create, FileAccess.Write);
        WriteAscii(file, "%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        WriteObject(file, offsets, 1, "<< /Type /Catalog /Pages 2 0 R >>");
        WriteObject(file, offsets, 2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        WriteObject(file, offsets, 3, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {pageWidthText} {pageHeightText}] /Resources << /XObject << /Im0 4 0 R >> >> /Contents 5 0 R >>");
        WriteStreamObject(file, offsets, 4, $"<< /Type /XObject /Subtype /Image /Width {invoiceImage.Width} /Height {invoiceImage.Height} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {imageBytes.Length} >>", imageBytes);
        WriteStreamObject(file, offsets, 5, $"<< /Length {contentBytes.Length} >>", contentBytes);

        var xref = file.Position;
        WriteAscii(file, $"xref\n0 {offsets.Count}\n0000000000 65535 f \n");
        for (var i = 1; i < offsets.Count; i++)
        {
            WriteAscii(file, $"{offsets[i]:0000000000} 00000 n \n");
        }
        WriteAscii(file, $"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
    }

    private static Bitmap RenderInvoiceImage(string text)
    {
        var lines = text.Split(Environment.NewLine);
        const int width = 1240;
        const int left = 72;
        const int top = 72;
        const int lineHeight = 28;
        var height = Math.Max(1754, top * 2 + lines.Length * lineHeight);
        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        using var font = new Font("Consolas", 18, FontStyle.Regular, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(Color.Black);
        for (var i = 0; i < lines.Length; i++)
        {
            graphics.DrawString(lines[i], font, brush, left, top + i * lineHeight);
        }
        return bitmap;
    }

    private static void WriteObject(Stream stream, List<long> offsets, int number, string body)
    {
        offsets.Add(stream.Position);
        WriteAscii(stream, $"{number} 0 obj\n{body}\nendobj\n");
    }

    private static void WriteStreamObject(Stream stream, List<long> offsets, int number, string dictionary, byte[] data)
    {
        offsets.Add(stream.Position);
        WriteAscii(stream, $"{number} 0 obj\n{dictionary}\nstream\n");
        stream.Write(data, 0, data.Length);
        WriteAscii(stream, "\nendstream\nendobj\n");
    }

    private static void WriteAscii(Stream stream, string value)
    {
        var bytes = Encoding.ASCII.GetBytes(value);
        stream.Write(bytes, 0, bytes.Length);
    }
}

public sealed class DashboardCard : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 22;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BorderSize { get; set; } = 1;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(220, 227, 235);

    public DashboardCard()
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

public sealed class SidebarNavButton : Control
{
    private bool _hovered;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string IconText { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string LabelText { get; set; } = "";
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected { get; set; }

    public SidebarNavButton()
    {
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var fillColor = Selected ? Color.FromArgb(31, 73, 116) : _hovered ? Color.FromArgb(20, 48, 80) : Color.Transparent;
        if (fillColor != Color.Transparent)
        {
            using var path = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 16);
            using var brush = new SolidBrush(fillColor);
            e.Graphics.FillPath(brush, path);
        }
        if (Selected)
        {
            using var accent = new SolidBrush(Color.FromArgb(208, 154, 70));
            e.Graphics.FillRectangle(accent, 0, 14, 4, Height - 28);
        }
        using var iconFont = new Font("Segoe MDL2 Assets", 15);
        using var textFont = Ui.DefaultFont(10, FontStyle.Bold);
        var color = Selected ? Color.White : Color.FromArgb(186, 201, 219);
        TextRenderer.DrawText(e.Graphics, IconText, iconFont, new Rectangle(18, 15, 28, 28), color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(e.Graphics, LabelText, textFont, new Rectangle(58, 0, Width - 68, Height), color, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public sealed class IconCircleButton : Control
{
    private bool _hovered;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string IconText { get; set; } = "";

    public IconCircleButton()
    {
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var fill = new SolidBrush(_hovered ? Color.FromArgb(232, 239, 248) : Color.FromArgb(247, 249, 252));
        using var border = new Pen(Color.FromArgb(222, 229, 237));
        e.Graphics.FillEllipse(fill, 0, 0, Width - 1, Height - 1);
        e.Graphics.DrawEllipse(border, 0, 0, Width - 1, Height - 1);
        using var iconFont = new Font("Segoe MDL2 Assets", 15);
        TextRenderer.DrawText(e.Graphics, IconText, iconFont, ClientRectangle, Color.FromArgb(42, 59, 79), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public sealed class AvatarBadge : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Initials { get; set; } = "AD";

    public AvatarBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var fill = new LinearGradientBrush(ClientRectangle, Color.FromArgb(16, 61, 96), Color.FromArgb(208, 154, 70), LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillEllipse(fill, 0, 0, Width - 1, Height - 1);
        using var border = new Pen(Color.White, 3);
        e.Graphics.DrawEllipse(border, 2, 2, Width - 5, Height - 5);
        TextRenderer.DrawText(e.Graphics, Initials, Ui.DefaultFont(12, FontStyle.Bold), ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public sealed class RoundedImageView : Control
{
    private Image? _image;
    private string _imagePath = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 18;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool FitImage { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowOverlay { get; set; } = true;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ImagePath
    {
        get => _imagePath;
        set
        {
            _imagePath = value;
            LoadImage();
            Invalidate();
        }
    }

    public RoundedImageView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _image?.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 1 || Height <= 1)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Ui.RoundedRect(rect, CornerRadius);
        e.Graphics.SetClip(path);
        using var background = new SolidBrush(BackColor);
        e.Graphics.FillRectangle(background, rect);

        if (_image is null)
        {
            using var fill = new LinearGradientBrush(rect, Color.FromArgb(20, 49, 82), Color.FromArgb(71, 92, 118), LinearGradientMode.ForwardDiagonal);
            e.Graphics.FillRectangle(fill, rect);
        }
        else if (FitImage)
        {
            var destination = GetFitRectangle(_image.Width, _image.Height, rect.Width, rect.Height);
            e.Graphics.DrawImage(_image, destination);
        }
        else
        {
            var source = GetCropRectangle(_image.Width, _image.Height, rect.Width, rect.Height);
            e.Graphics.DrawImage(_image, rect, source, GraphicsUnit.Pixel);
        }

        if (ShowOverlay)
        {
            using var overlay = new LinearGradientBrush(rect, Color.FromArgb(135, 9, 23, 41), Color.FromArgb(10, 9, 23, 41), LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(overlay, rect);
        }

        e.Graphics.ResetClip();
        using var border = new Pen(Color.FromArgb(210, 222, 235), 1);
        e.Graphics.DrawPath(border, path);
        base.OnPaint(e);
    }

    private void LoadImage()
    {
        _image?.Dispose();
        _image = null;
        if (File.Exists(_imagePath))
        {
            using var stream = File.OpenRead(_imagePath);
            _image = Image.FromStream(stream);
        }
    }

    private static Rectangle GetCropRectangle(int imageWidth, int imageHeight, int targetWidth, int targetHeight)
    {
        var targetRatio = targetWidth / (float)Math.Max(1, targetHeight);
        var imageRatio = imageWidth / (float)Math.Max(1, imageHeight);
        if (imageRatio > targetRatio)
        {
            var cropWidth = (int)(imageHeight * targetRatio);
            return new Rectangle((imageWidth - cropWidth) / 2, 0, cropWidth, imageHeight);
        }
        var cropHeight = (int)(imageWidth / targetRatio);
        return new Rectangle(0, (imageHeight - cropHeight) / 2, imageWidth, cropHeight);
    }

    private static Rectangle GetFitRectangle(int imageWidth, int imageHeight, int targetWidth, int targetHeight)
    {
        var scale = Math.Min(targetWidth / (float)Math.Max(1, imageWidth), targetHeight / (float)Math.Max(1, imageHeight));
        var width = Math.Max(1, (int)(imageWidth * scale));
        var height = Math.Max(1, (int)(imageHeight * scale));
        return new Rectangle((targetWidth - width) / 2, (targetHeight - height) / 2, width, height);
    }
}
