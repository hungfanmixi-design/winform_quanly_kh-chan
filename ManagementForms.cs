namespace HotelManager;

public sealed class RoomManagementForm : Form
{
    private readonly HotelRepository _repository;
    private readonly TextBox _searchBox = new();
    private readonly ComboBox _filterCombo = new();
    private readonly FlowLayoutPanel _roomFlow = new();
    private readonly Label _emptyRoomsLabel = new();
    private readonly List<RoomCard> _roomCards = new();
    private readonly TextBox _roomBox = new();
    private readonly ComboBox _typeCombo = new();
    private readonly TextBox _priceBox = new();
    private readonly ComboBox _statusCombo = new();
    private List<RoomInfo> _rooms = new();
    private int _selectedId;

    public RoomManagementForm(HotelRepository repository)
    {
        _repository = repository;
        Text = "Quản lý phòng";
        ClientSize = new Size(980, 640);
        MinimumSize = new Size(860, 560);
        UITheme.ApplyFormTheme(this);

        var root = CreateRoot();
        Controls.Add(root);

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(rootLayout);

        var header = BuildHeader("Quản lý phòng", "Theo dõi trạng thái phòng, loại phòng và giá phòng.");
        header.Dock = DockStyle.Fill;
        rootLayout.Controls.Add(header, 0, 0);

        var filterCard = UITheme.Card(12);
        filterCard.Dock = DockStyle.Fill;
        filterCard.Margin = new Padding(0, 0, 0, 12);
        rootLayout.Controls.Add(filterCard, 0, 1);

        _searchBox.PlaceholderText = "Tìm số phòng hoặc loại phòng...";
        UITheme.StyleTextBox(_searchBox);
        _searchBox.Location = new Point(16, 13);
        _searchBox.Size = new Size(360, 34);
        _searchBox.TextChanged += (_, _) => ApplyFilter();
        filterCard.Controls.Add(_searchBox);

        _filterCombo.Items.AddRange(new object[] { "Tất cả", "Trống", "Đang sử dụng", "Đã đặt", "Bảo trì" });
        _filterCombo.SelectedIndex = 0;
        UITheme.StyleComboBox(_filterCombo);
        _filterCombo.Location = new Point(392, 13);
        _filterCombo.Size = new Size(180, 34);
        _filterCombo.SelectedIndexChanged += (_, _) => ApplyFilter();
        filterCard.Controls.Add(_filterCombo);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
        rootLayout.Controls.Add(body, 0, 2);

        var roomListCard = UITheme.Card(14);
        roomListCard.Margin = new Padding(0, 0, 0, 12);
        body.Controls.Add(roomListCard, 0, 0);

        var roomListLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        roomListLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        roomListLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        roomListCard.Controls.Add(roomListLayout);
        roomListLayout.Controls.Add(UITheme.SectionTitle("Danh sách phòng"), 0, 0);

        var roomListHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0)
        };
        roomListLayout.Controls.Add(roomListHost, 0, 1);

        _roomFlow.Dock = DockStyle.Fill;
        _roomFlow.AutoScroll = true;
        _roomFlow.WrapContents = true;
        _roomFlow.Padding = new Padding(0, 0, 8, 8);
        _roomFlow.BackColor = Color.Transparent;
        roomListHost.Controls.Add(_roomFlow);

        _emptyRoomsLabel.Text = "Không có phòng phù hợp";
        _emptyRoomsLabel.Dock = DockStyle.Fill;
        _emptyRoomsLabel.Font = UITheme.Font(11, FontStyle.Bold);
        _emptyRoomsLabel.ForeColor = UITheme.Muted;
        _emptyRoomsLabel.TextAlign = ContentAlignment.MiddleCenter;
        _emptyRoomsLabel.BackColor = Color.Transparent;
        _emptyRoomsLabel.Visible = false;
        roomListHost.Controls.Add(_emptyRoomsLabel);
        _emptyRoomsLabel.BringToFront();

        var editorCard = UITheme.Card(14);
        body.Controls.Add(editorCard, 0, 1);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        editorCard.Controls.Add(editorLayout);
        editorLayout.Controls.Add(UITheme.SectionTitle("Thông tin phòng"), 0, 0);

        var editorGrid = UITheme.FormGrid(4, 1);
        editorGrid.Dock = DockStyle.Fill;
        editorGrid.Padding = new Padding(0, 4, 0, 0);
        editorLayout.Controls.Add(editorGrid, 0, 1);

        AddField(editorGrid, "Số phòng", _roomBox);
        AddField(editorGrid, "Loại phòng", _typeCombo);
        AddField(editorGrid, "Giá phòng", _priceBox);
        AddField(editorGrid, "Trạng thái", _statusCombo);
        _priceBox.ReadOnly = true;
        _statusCombo.Items.AddRange(new object[] { "Trống", "Đang sử dụng", "Đã đặt", "Bảo trì" });
        _statusCombo.SelectedIndex = 0;
        _typeCombo.SelectedIndexChanged += (_, _) => UpdatePrice();

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0)
        };
        editorLayout.Controls.Add(actions, 0, 2);

        var add = UITheme.Button("Thêm phòng", Color.FromArgb(73, 89, 110), 132);
        add.Click += (_, _) => ClearForm();
        var save = UITheme.Button("Lưu phòng", UITheme.Green, 128);
        save.Click += (_, _) => SaveRoom();
        var delete = UITheme.Button("Xóa phòng", UITheme.Red, 128);
        delete.Click += (_, _) => DeleteRoom();
        var refresh = UITheme.Button("Làm mới", Color.FromArgb(39, 154, 142), 124);
        refresh.Click += (_, _) => LoadData();
        actions.Controls.AddRange(new Control[] { add, save, delete, refresh });

        LoadData();
    }

    private static Panel CreateRoot()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.PageBg,
            Padding = new Padding(20)
        };
    }

    private void LoadData()
    {
        LoadRooms();
    }

    private void LoadRooms()
    {
        _typeCombo.DataSource = _repository.GetRoomTypes();
        _typeCombo.DisplayMember = nameof(LoaiPhongInfo.TenLoaiPhong);
        _typeCombo.ValueMember = nameof(LoaiPhongInfo.MaLoaiPhong);
        _rooms = _repository.GetRooms();
        FilterRooms();
        ClearForm();
    }

    private void ApplyFilter()
    {
        FilterRooms();
    }

    private void FilterRooms()
    {
        var keyword = _searchBox.Text.Trim();
        var status = _filterCombo.SelectedItem?.ToString() ?? "Tất cả";
        var rows = _rooms
            .Where(room => status == "Tất cả" || room.TrangThai == status)
            .Where(room => keyword.Length == 0 ||
                           room.SoPhong.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                           room.TenLoaiPhong.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var selectedId = _selectedId;
        RenderRoomCards(rows);
        if (selectedId == 0)
        {
            return;
        }

        var selectedRoom = rows.FirstOrDefault(room => room.MaPhong == selectedId);
        if (selectedRoom is null)
        {
            ClearForm();
            return;
        }

        SelectRoomCard(selectedRoom);
    }

    private void RenderRoomCards(List<RoomInfo> rooms)
    {
        _roomFlow.SuspendLayout();
        _roomFlow.Controls.Clear();
        _roomCards.Clear();

        foreach (var room in rooms)
        {
            var card = CreateRoomCard(room);
            _roomCards.Add(card);
            _roomFlow.Controls.Add(card);
        }

        _emptyRoomsLabel.Visible = rooms.Count == 0;
        _roomFlow.Visible = rooms.Count > 0;
        _roomFlow.ResumeLayout();
    }

    private RoomCard CreateRoomCard(RoomInfo room)
    {
        var card = new RoomCard(room);
        card.Click += (_, _) => SelectRoomCard(room);
        return card;
    }

    private void SelectRoomCard(RoomInfo room)
    {
        _selectedId = room.MaPhong;
        foreach (var card in _roomCards)
        {
            card.Selected = card.Room.MaPhong == room.MaPhong;
        }
        FillRoomInfo(room);
    }

    private void FillRoomInfo(RoomInfo room)
    {
        _roomBox.Text = room.SoPhong;
        _typeCombo.SelectedValue = room.MaLoaiPhong;
        _statusCombo.Text = room.TrangThai;
        _priceBox.Text = $"{room.GiaPhong:N0} đ";
    }

    private void SelectRoomById(int roomId)
    {
        var room = _rooms.FirstOrDefault(item => item.MaPhong == roomId);
        if (room is not null)
        {
            SelectRoomCard(room);
        }
    }

    private void SaveRoom()
    {
        try
        {
            var savedId = _repository.SaveRoom(new RoomInfo
            {
                MaPhong = _selectedId,
                SoPhong = _roomBox.Text,
                MaLoaiPhong = Convert.ToInt32(_typeCombo.SelectedValue),
                TrangThai = _statusCombo.Text
            });
            LoadRooms();
            SelectRoomById(savedId);
            MessageBox.Show("Đã lưu thông tin phòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteRoom()
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn phòng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show("Xóa phòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }
        try
        {
            _repository.DeleteRoom(_selectedId);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể xóa phòng đã phát sinh hóa đơn.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedId = 0;
        foreach (var card in _roomCards)
        {
            card.Selected = false;
        }
        _roomBox.Clear();
        if (_typeCombo.Items.Count > 0) _typeCombo.SelectedIndex = 0;
        _statusCombo.SelectedIndex = 0;
        UpdatePrice();
    }

    private void UpdatePrice()
    {
        if (_typeCombo.SelectedItem is LoaiPhongInfo type)
        {
            _priceBox.Text = $"{type.GiaPhong:N0} đ";
        }
    }

    private static void AddField(TableLayoutPanel table, string caption, Control input)
    {
        var holder = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 0, 10, 0),
            BackColor = Color.Transparent
        };
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        holder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var captionLabel = UITheme.Caption(caption);
        captionLabel.Dock = DockStyle.Fill;
        captionLabel.AutoEllipsis = true;
        holder.Controls.Add(captionLabel, 0, 0);

        input.Margin = new Padding(0);
        input.Dock = DockStyle.Fill;
        input.MinimumSize = new Size(80, 32);
        if (input is TextBox textBox) UITheme.StyleTextBox(textBox);
        if (input is ComboBox comboBox) UITheme.StyleComboBox(comboBox);
        holder.Controls.Add(input, 0, 1);
        table.Controls.Add(holder);
    }

    private static Panel BuildHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.Transparent };
        header.Controls.Add(UITheme.Title(title));
        header.Controls.Add(new Label
        {
            Text = subtitle,
            Dock = DockStyle.Bottom,
            Height = 26,
            Font = UITheme.Font(10),
            ForeColor = UITheme.Muted,
            BackColor = Color.Transparent
        });
        return header;
    }
}

public sealed class CustomerManagementForm : Form
{
    private readonly HotelRepository _repository;
    private readonly BindingSource _customerSource = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _searchBox = new();
    private readonly TextBox _nameBox = new();
    private readonly TextBox _phoneBox = new();
    private readonly TextBox _idBox = new();
    private readonly TextBox _addressBox = new();
    private readonly ComboBox _typeCombo = new();
    private int _selectedId;

    public CustomerManagementForm(HotelRepository repository)
    {
        _repository = repository;
        Text = "Quản lý khách hàng";
        ClientSize = new Size(1040, 680);
        MinimumSize = new Size(900, 580);
        UITheme.ApplyFormTheme(this);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = UITheme.PageBg };
        Controls.Add(root);

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(rootLayout);

        var header = BuildHeader("Quản lý khách hàng", "Lưu hồ sơ khách hàng thường và VIP.");
        header.Dock = DockStyle.Fill;
        rootLayout.Controls.Add(header, 0, 0);

        var searchCard = UITheme.Card(12);
        searchCard.Dock = DockStyle.Fill;
        searchCard.Margin = new Padding(0, 0, 0, 12);
        rootLayout.Controls.Add(searchCard, 0, 1);
        _searchBox.PlaceholderText = "Tìm theo họ tên, số điện thoại, CCCD...";
        UITheme.StyleTextBox(_searchBox);
        _searchBox.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        _searchBox.Location = new Point(14, 12);
        _searchBox.Size = new Size(520, 32);
        _searchBox.TextChanged += (_, _) => LoadData();
        searchCard.Controls.Add(_searchBox);
        searchCard.Resize += (_, _) => _searchBox.Width = Math.Min(560, searchCard.Width - 28);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Color.Transparent };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
        rootLayout.Controls.Add(body, 0, 2);

        var gridCard = UITheme.Card(14);
        gridCard.Margin = new Padding(0, 0, 0, 12);
        body.Controls.Add(gridCard, 0, 0);

        var gridLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        gridCard.Controls.Add(gridLayout);
        gridLayout.Controls.Add(UITheme.SectionTitle("Danh sách khách hàng"), 0, 0);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoGenerateColumns = false;
        UITheme.StyleDataGridView(_grid);
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.MaKhachHang), "Mã", 70));
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.HoTen), "Họ tên", 190));
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.SoDienThoai), "Số điện thoại", 140));
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.CCCD), "CCCD/CMND", 150));
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.DiaChi), "Địa chỉ", 220));
        _grid.Columns.Add(CreateColumn(nameof(KhachHangInfo.LoaiKhach), "Loại khách", 110));
        _grid.SelectionChanged += (_, _) => FillSelected();
        gridLayout.Controls.Add(_grid, 0, 1);

        var editorCard = UITheme.Card(14);
        body.Controls.Add(editorCard, 0, 1);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        editorCard.Controls.Add(editorLayout);
        editorLayout.Controls.Add(UITheme.SectionTitle("Thông tin khách hàng"), 0, 0);

        var editorGrid = UITheme.FormGrid(5, 1);
        editorGrid.Dock = DockStyle.Fill;
        editorGrid.Padding = new Padding(0, 4, 0, 0);
        editorLayout.Controls.Add(editorGrid, 0, 1);
        AddField(editorGrid, "Họ tên", _nameBox);
        AddField(editorGrid, "Số điện thoại", _phoneBox);
        AddField(editorGrid, "CCCD/CMND", _idBox);
        AddField(editorGrid, "Địa chỉ", _addressBox);
        AddField(editorGrid, "Loại khách", _typeCombo);
        _typeCombo.Items.AddRange(new object[] { "Thường", "VIP" });
        _typeCombo.SelectedIndex = 0;

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
        editorLayout.Controls.Add(actions, 0, 2);
        var add = UITheme.Button("Thêm khách hàng", Color.FromArgb(73, 89, 110), 160);
        add.Click += (_, _) => ClearForm();
        var save = UITheme.Button("Lưu khách hàng", UITheme.Green, 154);
        save.Click += (_, _) => SaveCustomer();
        var delete = UITheme.Button("Xóa khách hàng", UITheme.Red, 154);
        delete.Click += (_, _) => DeleteCustomer();
        var refresh = UITheme.Button("Làm mới", Color.FromArgb(39, 154, 142), 124);
        refresh.Click += (_, _) => LoadData();
        actions.Controls.AddRange(new Control[] { add, save, delete, refresh });

        LoadData();
    }

    private void LoadData()
    {
        _customerSource.DataSource = _repository.GetCustomers(_searchBox.Text);
        _grid.DataSource = _customerSource;
    }

    private void FillSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not KhachHangInfo customer)
        {
            return;
        }
        _selectedId = customer.MaKhachHang;
        _nameBox.Text = customer.HoTen;
        _phoneBox.Text = customer.SoDienThoai;
        _idBox.Text = customer.CCCD;
        _addressBox.Text = customer.DiaChi;
        _typeCombo.Text = customer.LoaiKhach;
    }

    private void SaveCustomer()
    {
        try
        {
            _repository.SaveCustomer(new KhachHangInfo
            {
                MaKhachHang = _selectedId,
                HoTen = _nameBox.Text,
                SoDienThoai = _phoneBox.Text,
                CCCD = _idBox.Text,
                DiaChi = _addressBox.Text,
                LoaiKhach = _typeCombo.Text
            });
            LoadData();
            MessageBox.Show("Đã lưu khách hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteCustomer()
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show("Xóa khách hàng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }
        try
        {
            _repository.DeleteCustomer(_selectedId);
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể xóa khách hàng đã phát sinh hóa đơn.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedId = 0;
        _nameBox.Clear();
        _phoneBox.Clear();
        _idBox.Clear();
        _addressBox.Clear();
        _typeCombo.SelectedIndex = 0;
    }

    private static void AddField(TableLayoutPanel table, string caption, Control input)
    {
        var holder = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 0, 10, 0),
            BackColor = Color.Transparent
        };
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        holder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var captionLabel = UITheme.Caption(caption);
        captionLabel.Dock = DockStyle.Fill;
        captionLabel.AutoEllipsis = true;
        holder.Controls.Add(captionLabel, 0, 0);

        input.Dock = DockStyle.Fill;
        input.Margin = Padding.Empty;
        input.MinimumSize = new Size(80, 32);
        if (input is TextBox textBox) UITheme.StyleTextBox(textBox);
        if (input is ComboBox comboBox) UITheme.StyleComboBox(comboBox);
        holder.Controls.Add(input, 0, 1);
        table.Controls.Add(holder);
    }

    private static DataGridViewTextBoxColumn CreateColumn(string property, string header, int width)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, Width = width, FillWeight = width, MinimumWidth = Math.Min(width, 80) };
    }

    private static Panel BuildHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.Transparent };
        header.Controls.Add(UITheme.Title(title));
        header.Controls.Add(new Label
        {
            Text = subtitle,
            Dock = DockStyle.Bottom,
            Height = 30,
            Font = UITheme.Font(10),
            ForeColor = UITheme.Muted,
            BackColor = Color.Transparent
        });
        return header;
    }
}

public sealed class ServiceManagementForm : Form
{
    private readonly HotelRepository _repository;
    private readonly BindingSource _serviceSource = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _searchBox = new();
    private readonly TextBox _nameBox = new();
    private readonly NumericUpDown _priceInput = new();
    private int _selectedId;

    public ServiceManagementForm(HotelRepository repository)
    {
        _repository = repository;
        Text = "Quản lý dịch vụ";
        ClientSize = new Size(900, 620);
        MinimumSize = new Size(780, 540);
        UITheme.ApplyFormTheme(this);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = UITheme.PageBg };
        Controls.Add(root);

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(rootLayout);

        var header = BuildHeader("Quản lý dịch vụ", "Cập nhật danh mục dịch vụ và đơn giá sử dụng trong hóa đơn.");
        header.Dock = DockStyle.Fill;
        rootLayout.Controls.Add(header, 0, 0);

        var searchCard = UITheme.Card(12);
        searchCard.Dock = DockStyle.Fill;
        searchCard.Margin = new Padding(0, 0, 0, 12);
        rootLayout.Controls.Add(searchCard, 0, 1);

        _searchBox.PlaceholderText = "Tìm tên dịch vụ...";
        UITheme.StyleTextBox(_searchBox);
        _searchBox.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        _searchBox.Location = new Point(14, 12);
        _searchBox.Size = new Size(430, 32);
        _searchBox.TextChanged += (_, _) => LoadData();
        searchCard.Controls.Add(_searchBox);
        searchCard.Resize += (_, _) => _searchBox.Width = Math.Min(480, searchCard.Width - 28);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
        rootLayout.Controls.Add(body, 0, 2);

        var gridCard = UITheme.Card(14);
        gridCard.Margin = new Padding(0, 0, 0, 12);
        body.Controls.Add(gridCard, 0, 0);

        var gridLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        gridCard.Controls.Add(gridLayout);
        gridLayout.Controls.Add(UITheme.SectionTitle("Danh sách dịch vụ"), 0, 0);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoGenerateColumns = false;
        UITheme.StyleDataGridView(_grid);
        _grid.Columns.Add(CreateColumn(nameof(DichVuInfo.MaDichVu), "Mã", 70));
        _grid.Columns.Add(CreateColumn(nameof(DichVuInfo.TenDichVu), "Tên dịch vụ", 260));
        _grid.Columns.Add(CreateMoneyColumn(nameof(DichVuInfo.DonGia), "Đơn giá", 150));
        _grid.SelectionChanged += (_, _) => FillSelected();
        gridLayout.Controls.Add(_grid, 0, 1);

        var editorCard = UITheme.Card(14);
        body.Controls.Add(editorCard, 0, 1);

        var editorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        editorCard.Controls.Add(editorLayout);
        editorLayout.Controls.Add(UITheme.SectionTitle("Thông tin dịch vụ"), 0, 0);

        var editorGrid = UITheme.FormGrid(2, 1);
        editorGrid.Dock = DockStyle.Fill;
        editorGrid.Padding = new Padding(0, 2, 0, 0);
        editorLayout.Controls.Add(editorGrid, 0, 1);
        AddField(editorGrid, "Tên dịch vụ", _nameBox);
        _priceInput.DecimalPlaces = 0;
        _priceInput.Maximum = 999999999;
        _priceInput.ThousandsSeparator = true;
        _priceInput.Font = UITheme.Font(10.5f);
        AddField(editorGrid, "Đơn giá", _priceInput);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0)
        };
        editorLayout.Controls.Add(actions, 0, 2);
        var add = UITheme.Button("Thêm dịch vụ", Color.FromArgb(73, 89, 110), 140);
        add.Click += (_, _) => ClearForm();
        var save = UITheme.Button("Lưu dịch vụ", UITheme.Green, 132);
        save.Click += (_, _) => SaveService();
        var delete = UITheme.Button("Xóa dịch vụ", UITheme.Red, 132);
        delete.Click += (_, _) => DeleteService();
        var refresh = UITheme.Button("Làm mới", Color.FromArgb(39, 154, 142), 124);
        refresh.Click += (_, _) => LoadData();
        actions.Controls.AddRange(new Control[] { add, save, delete, refresh });

        LoadData();
    }

    private void LoadData()
    {
        var keyword = _searchBox.Text.Trim();
        _serviceSource.DataSource = _repository.GetServices()
            .Where(service => keyword.Length == 0 || service.TenDichVu.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
        _grid.DataSource = _serviceSource;
    }

    private void FillSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DichVuInfo service)
        {
            return;
        }

        _selectedId = service.MaDichVu;
        _nameBox.Text = service.TenDichVu;
        _priceInput.Value = Math.Min(_priceInput.Maximum, Math.Max(_priceInput.Minimum, service.DonGia));
    }

    private void SaveService()
    {
        try
        {
            _repository.SaveService(new DichVuInfo
            {
                MaDichVu = _selectedId,
                TenDichVu = _nameBox.Text,
                DonGia = _priceInput.Value
            });
            LoadData();
            MessageBox.Show("Đã lưu dịch vụ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteService()
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn dịch vụ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show("Xóa dịch vụ đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _repository.DeleteService(_selectedId);
            ClearForm();
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _selectedId = 0;
        _nameBox.Clear();
        _priceInput.Value = 0;
        _grid.ClearSelection();
    }

    private static void AddField(TableLayoutPanel table, string caption, Control input)
    {
        var holder = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 0, 12, 0),
            BackColor = Color.Transparent
        };
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        holder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var captionLabel = UITheme.Caption(caption);
        captionLabel.Dock = DockStyle.Fill;
        captionLabel.AutoEllipsis = true;
        holder.Controls.Add(captionLabel, 0, 0);

        input.Dock = DockStyle.Fill;
        input.Margin = Padding.Empty;
        input.MinimumSize = new Size(80, 32);
        if (input is TextBox textBox) UITheme.StyleTextBox(textBox);
        holder.Controls.Add(input, 0, 1);
        table.Controls.Add(holder);
    }

    private static DataGridViewTextBoxColumn CreateColumn(string property, string header, int width)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, Width = width, FillWeight = width, MinimumWidth = Math.Min(width, 80) };
    }

    private static DataGridViewTextBoxColumn CreateMoneyColumn(string property, string header, int width)
    {
        var column = CreateColumn(property, header, width);
        column.DefaultCellStyle.Format = "N0";
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return column;
    }

    private static Panel BuildHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.Transparent };
        header.Controls.Add(UITheme.Title(title));
        header.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Bottom, Height = 30, Font = UITheme.Font(10), ForeColor = UITheme.Muted, BackColor = Color.Transparent });
        return header;
    }
}

public sealed class ReportForm : Form
{
    private readonly HotelRepository _repository;
    private readonly DateTimePicker _fromPicker = new();
    private readonly DateTimePicker _toPicker = new();
    private readonly FlowLayoutPanel _metricFlow = new();
    private readonly DataGridView _invoiceGrid = new();
    private readonly Label _emptyLabel = new();

    public ReportForm(HotelRepository repository)
    {
        _repository = repository;
        Text = "Báo cáo";
        ClientSize = new Size(900, 600);
        MinimumSize = new Size(820, 540);
        UITheme.ApplyFormTheme(this);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28), BackColor = UITheme.PageBg };
        Controls.Add(root);
        root.Controls.Add(BuildHeader("Báo cáo", "Tổng hợp doanh thu, hóa đơn, phòng và dịch vụ."));

        var filterCard = UITheme.Card(16);
        filterCard.Dock = DockStyle.Top;
        filterCard.Height = 82;
        filterCard.Margin = new Padding(0, 0, 0, 16);
        root.Controls.Add(filterCard);
        root.Controls.SetChildIndex(filterCard, 1);

        AddDateField(filterCard, "Từ ngày", _fromPicker, 18);
        AddDateField(filterCard, "Đến ngày", _toPicker, 238);
        _fromPicker.Value = DateTime.Today.AddDays(-30);
        var viewButton = UITheme.Button("Xem báo cáo", UITheme.Blue, 150);
        viewButton.Location = new Point(464, 22);
        viewButton.Click += (_, _) => LoadReport();
        filterCard.Controls.Add(viewButton);

        _metricFlow.Dock = DockStyle.Top;
        _metricFlow.Height = 138;
        _metricFlow.BackColor = Color.Transparent;
        _metricFlow.WrapContents = true;
        _metricFlow.AutoScroll = true;
        _metricFlow.Padding = new Padding(0, 0, 0, 12);
        root.Controls.Add(_metricFlow);
        root.Controls.SetChildIndex(_metricFlow, 2);

        var detailCard = UITheme.Card(16);
        detailCard.Dock = DockStyle.Fill;
        root.Controls.Add(detailCard);
        detailCard.Controls.Add(UITheme.SectionTitle("Chi tiết hóa đơn trong kỳ"));

        _invoiceGrid.Dock = DockStyle.Fill;
        _invoiceGrid.AutoGenerateColumns = false;
        _invoiceGrid.ReadOnly = true;
        UITheme.StyleDataGridView(_invoiceGrid);
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.MaHoaDon), "Mã HĐ", 110));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.KhachHang), "Khách hàng", 180));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.SoPhong), "Phòng", 90));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.SoDienThoai), "SĐT", 120));
        _invoiceGrid.Columns.Add(CreateMoneyColumn(nameof(InvoiceListRow.TongThanhToan), "Tổng tiền", 130));
        _invoiceGrid.Columns.Add(CreateColumn(nameof(InvoiceListRow.TrangThai), "Trạng thái", 130));
        detailCard.Controls.Add(_invoiceGrid);
        _invoiceGrid.BringToFront();

        _emptyLabel.Dock = DockStyle.Fill;
        _emptyLabel.Text = "Chưa có dữ liệu trong khoảng thời gian này";
        _emptyLabel.Font = UITheme.Font(12, FontStyle.Bold);
        _emptyLabel.ForeColor = UITheme.Muted;
        _emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        _emptyLabel.Visible = false;
        detailCard.Controls.Add(_emptyLabel);

        LoadReport();
    }

    private void LoadReport()
    {
        if (_fromPicker.Value.Date > _toPicker.Value.Date)
        {
            MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.", "Khoảng thời gian không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var report = _repository.GetReport(_fromPicker.Value, _toPicker.Value);
        _metricFlow.SuspendLayout();
        _metricFlow.Controls.Clear();
        _metricFlow.Controls.Add(CreateMetricCard("\uE8C7", "Doanh thu", $"{report.DoanhThu:N0} đ", UITheme.Blue));
        _metricFlow.Controls.Add(CreateMetricCard("\uE73E", "Đã thanh toán", report.SoHoaDonDaThanhToan.ToString("N0"), UITheme.Green));
        _metricFlow.Controls.Add(CreateMetricCard("\uE7BA", "Chưa thanh toán", report.SoHoaDonChuaThanhToan.ToString("N0"), UITheme.Orange));
        _metricFlow.Controls.Add(CreateMetricCard("\uE719", "Dịch vụ dùng nhiều", Empty(report.DichVuDungNhieuNhat), UITheme.Purple));
        _metricFlow.Controls.Add(CreateMetricCard("\uE80F", "Phòng doanh thu cao", Empty(report.PhongDoanhThuCaoNhat), UITheme.Gold));
        _metricFlow.ResumeLayout();

        var rows = _repository.GetInvoices()
            .Where(invoice => invoice.NgayLap.Date >= _fromPicker.Value.Date && invoice.NgayLap.Date <= _toPicker.Value.Date)
            .ToList();
        _invoiceGrid.DataSource = rows;
        _emptyLabel.Visible = rows.Count == 0;
        _emptyLabel.BringToFront();
    }

    private static RoundedPanel CreateMetricCard(string icon, string title, string value, Color color)
    {
        var card = UITheme.Card(14);
        card.Dock = DockStyle.None;
        card.Size = new Size(162, 112);
        card.Margin = new Padding(0, 0, 14, 0);
        card.Controls.Add(new Label
        {
            Text = icon,
            Location = new Point(14, 14),
            Size = new Size(34, 34),
            Font = new Font("Segoe MDL2 Assets", 16),
            ForeColor = color,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        });
        card.Controls.Add(new Label
        {
            Text = title,
            Location = new Point(54, 12),
            Size = new Size(94, 34),
            Font = UITheme.Font(8.8f, FontStyle.Bold),
            ForeColor = UITheme.Muted,
            BackColor = Color.Transparent
        });
        card.Controls.Add(new Label
        {
            Text = value,
            Location = new Point(14, 60),
            Size = new Size(134, 36),
            Font = UITheme.Font(14, FontStyle.Bold),
            ForeColor = UITheme.Text,
            BackColor = Color.Transparent,
            AutoEllipsis = true
        });
        return card;
    }

    private static void AddDateField(Control parent, string caption, DateTimePicker picker, int x)
    {
        parent.Controls.Add(new Label { Text = caption, Location = new Point(x, 13), Size = new Size(160, 20), Font = UITheme.Font(9, FontStyle.Bold), ForeColor = UITheme.Muted, BackColor = Color.Transparent });
        picker.Location = new Point(x, 36);
        picker.Size = new Size(180, 32);
        picker.Format = DateTimePickerFormat.Custom;
        picker.CustomFormat = "dd/MM/yyyy";
        picker.Font = UITheme.Font(10.5f);
        parent.Controls.Add(picker);
    }

    private static string Empty(string value) => string.IsNullOrWhiteSpace(value) ? "Chưa có dữ liệu" : value;

    private static DataGridViewTextBoxColumn CreateColumn(string property, string header, int width)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, Width = width, FillWeight = width, MinimumWidth = Math.Min(width, 80) };
    }

    private static DataGridViewTextBoxColumn CreateMoneyColumn(string property, string header, int width)
    {
        var column = CreateColumn(property, header, width);
        column.DefaultCellStyle.Format = "N0";
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return column;
    }

    private static Panel BuildHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.Transparent };
        header.Controls.Add(UITheme.Title(title));
        header.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Bottom, Height = 30, Font = UITheme.Font(10), ForeColor = UITheme.Muted, BackColor = Color.Transparent });
        return header;
    }
}

public sealed class SettingsForm : Form
{
    private readonly HotelRepository _repository;
    private readonly TextBox _hotelNameBox = new();
    private readonly TextBox _addressBox = new();
    private readonly TextBox _phoneBox = new();
    private readonly TextBox _logoBox = new();
    private readonly NumericUpDown _vatInput = new();

    public SettingsForm(HotelRepository repository)
    {
        _repository = repository;
        Text = "Cài đặt khách sạn";
        ClientSize = new Size(820, 600);
        MinimumSize = new Size(760, 560);
        UITheme.ApplyFormTheme(this);

        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = UITheme.PageBg };
        Controls.Add(root);
        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Transparent
        };
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(rootLayout);

        var header = BuildHeader("Cài đặt khách sạn", "Thông tin nhận diện, thuế và tài khoản mẫu.");
        header.Dock = DockStyle.Fill;
        rootLayout.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = Color.Transparent };
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
        body.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rootLayout.Controls.Add(body, 0, 1);

        var hotelCard = UITheme.Card(14);
        hotelCard.Margin = new Padding(0, 0, 0, 12);
        body.Controls.Add(hotelCard, 0, 0);
        var hotelLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        hotelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        hotelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        hotelCard.Controls.Add(hotelLayout);
        hotelLayout.Controls.Add(UITheme.SectionTitle("Thông tin khách sạn"), 0, 0);

        var hotelGrid = UITheme.FormGrid(2, 2);
        hotelGrid.Dock = DockStyle.Fill;
        hotelGrid.Padding = new Padding(0, 4, 0, 0);
        hotelLayout.Controls.Add(hotelGrid, 0, 1);
        AddField(hotelGrid, "Tên khách sạn", _hotelNameBox);
        AddField(hotelGrid, "Số điện thoại", _phoneBox);
        AddField(hotelGrid, "Địa chỉ", _addressBox);

        var logoHolder = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 0, 10, 0),
            BackColor = Color.Transparent
        };
        logoHolder.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        logoHolder.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        logoHolder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var logoCaption = UITheme.Caption("Logo khách sạn");
        logoCaption.Dock = DockStyle.Fill;
        logoHolder.Controls.Add(logoCaption, 0, 0);

        var logoInputLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        logoInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        logoInputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124));
        _logoBox.Dock = DockStyle.Fill;
        _logoBox.Margin = new Padding(0, 0, 8, 0);
        UITheme.StyleTextBox(_logoBox);
        var chooseLogo = UITheme.Button("Chọn logo", UITheme.Blue, 116);
        chooseLogo.Dock = DockStyle.Fill;
        chooseLogo.Margin = Padding.Empty;
        chooseLogo.Click += (_, _) => ChooseLogo();
        logoInputLayout.Controls.Add(_logoBox, 0, 0);
        logoInputLayout.Controls.Add(chooseLogo, 1, 0);
        logoHolder.Controls.Add(logoInputLayout, 0, 1);
        hotelGrid.Controls.Add(logoHolder);

        var taxCard = UITheme.Card(14);
        taxCard.Margin = new Padding(0, 0, 0, 12);
        body.Controls.Add(taxCard, 0, 1);
        var taxLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        taxLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        taxLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        taxCard.Controls.Add(taxLayout);
        taxLayout.Controls.Add(UITheme.SectionTitle("Thuế và thanh toán"), 0, 0);
        var vatRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        vatRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        vatRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        vatRow.Controls.Add(new Label { Text = "VAT mặc định (%)", Dock = DockStyle.Fill, Font = UITheme.Font(9, FontStyle.Bold), ForeColor = UITheme.Muted, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        _vatInput.Dock = DockStyle.Fill;
        _vatInput.Margin = new Padding(0, 4, 0, 6);
        _vatInput.DecimalPlaces = 2;
        _vatInput.Maximum = 100;
        _vatInput.Font = UITheme.Font(10.5f);
        vatRow.Controls.Add(_vatInput, 1, 0);
        taxLayout.Controls.Add(vatRow, 0, 1);

        var accountCard = UITheme.Card(14);
        body.Controls.Add(accountCard, 0, 2);
        var accountLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        accountCard.Controls.Add(accountLayout);
        accountLayout.Controls.Add(UITheme.SectionTitle("Tài khoản mẫu"), 0, 0);
        var accountInfo = new Label
        {
            Text = "Tài khoản mẫu: admin, nv\nMật khẩu được lưu dạng hash trong database.",
            Dock = DockStyle.Fill,
            Font = UITheme.Font(10.5f, FontStyle.Bold),
            ForeColor = UITheme.Text,
            BackColor = Color.Transparent
        };
        accountLayout.Controls.Add(accountInfo, 0, 1);
        var save = UITheme.Button("Lưu cài đặt", UITheme.Green, 140);
        save.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        save.Margin = new Padding(0, 0, 0, 4);
        save.Click += (_, _) => SaveSettings();
        accountLayout.Controls.Add(save, 1, 1);

        LoadSettings();
    }

    private void LoadSettings()
    {
        var settings = _repository.GetSettings();
        _hotelNameBox.Text = settings.TenKhachSan;
        _addressBox.Text = settings.DiaChi;
        _phoneBox.Text = settings.SoDienThoai;
        _logoBox.Text = settings.LogoPath;
        _vatInput.Value = Math.Min(_vatInput.Maximum, settings.VATMacDinh);
    }

    private void SaveSettings()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_hotelNameBox.Text) ||
                string.IsNullOrWhiteSpace(_addressBox.Text) ||
                string.IsNullOrWhiteSpace(_phoneBox.Text))
            {
                MessageBox.Show("Tên khách sạn, địa chỉ và số điện thoại không được để trống.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repository.SaveSettings(new HotelSettingsInfo
            {
                TenKhachSan = _hotelNameBox.Text,
                DiaChi = _addressBox.Text,
                SoDienThoai = _phoneBox.Text,
                LogoPath = _logoBox.Text,
                VATMacDinh = _vatInput.Value
            });
            DialogResult = DialogResult.OK;
            MessageBox.Show("Đã lưu cài đặt.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ChooseLogo()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn logo khách sạn",
            Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _logoBox.Text = dialog.FileName;
        }
    }

    private static void AddField(TableLayoutPanel table, string caption, TextBox box)
    {
        var holder = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(0, 0, 10, 0),
            BackColor = Color.Transparent
        };
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        holder.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        holder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var captionLabel = UITheme.Caption(caption);
        captionLabel.Dock = DockStyle.Fill;
        captionLabel.AutoEllipsis = true;
        holder.Controls.Add(captionLabel, 0, 0);

        box.Dock = DockStyle.Fill;
        box.Margin = Padding.Empty;
        box.MinimumSize = new Size(80, 32);
        UITheme.StyleTextBox(box);
        holder.Controls.Add(box, 0, 1);
        table.Controls.Add(holder);
    }

    private static Panel BuildHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.Transparent };
        header.Controls.Add(UITheme.Title(title));
        header.Controls.Add(new Label { Text = subtitle, Dock = DockStyle.Bottom, Height = 26, Font = UITheme.Font(10), ForeColor = UITheme.Muted, BackColor = Color.Transparent });
        return header;
    }
}
