namespace HotelManager;

public sealed class BookingForm : Form
{
    private readonly ComboBox _roomCombo;
    private readonly TextBox _stateBox;
    private readonly TextBox _typeBox;
    private readonly DateTimePicker _fromPicker;
    private readonly DateTimePicker _toPicker;
    private readonly TextBox _customerBox;
    private readonly TextBox _identityBox;
    private readonly TextBox _phoneBox;
    private readonly TextBox _noteBox;
    private readonly TextBox _totalBox;

    public BookingForm(Room selectedRoom)
    {
        Text = "Booking Room";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(1035, 500);
        BackColor = Color.FromArgb(92, 145, 232);
        Font = Ui.SerifFont(16, FontStyle.Bold);

        Controls.Add(CreateSerifLabel("ID Bill", 62, 20, 120, 42));
        var billBox = new TextBox
        {
            Location = new Point(185, 19),
            Size = new Size(255, 40),
            Font = Ui.DefaultFont(15),
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            Text = $"HD{DateTime.Now:yyMMddHHmm}"
        };
        Controls.Add(billBox);

        Controls.Add(new Label
        {
            Text = "⌕",
            Location = new Point(454, 12),
            Size = new Size(60, 48),
            Font = Ui.DefaultFont(28, FontStyle.Bold),
            ForeColor = Color.FromArgb(98, 92, 211),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        });

        var roomGroup = CreateGroup("Thông tin phòng", 16, 78, 500, 300);
        var customerGroup = CreateGroup("Khách hàng", 528, 78, 486, 300);
        Controls.Add(roomGroup);
        Controls.Add(customerGroup);

        _roomCombo = new ComboBox
        {
            Location = new Point(205, 44),
            Size = new Size(260, 38),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Ui.SerifFont(15)
        };
        var selectableRooms = AppData.Rooms.Where(room => room.State == RoomState.Available || room.Code == selectedRoom.Code).ToList();
        _roomCombo.DataSource = selectableRooms;
        _roomCombo.DisplayMember = nameof(Room.Code);
        _roomCombo.SelectedItem = selectedRoom;
        _roomCombo.SelectedIndexChanged += (_, _) => UpdateRoomFields();

        _stateBox = CreateReadBox(205, 92, 260);
        _typeBox = CreateReadBox(205, 140, 260);
        _fromPicker = CreateDateTimePicker(205, 188);
        _toPicker = CreateDateTimePicker(205, 236);
        _fromPicker.Value = DateTime.Now;
        _toPicker.Value = DateTime.Now.AddHours(4);
        _fromPicker.ValueChanged += (_, _) => UpdateTotal();
        _toPicker.ValueChanged += (_, _) => UpdateTotal();

        roomGroup.Controls.Add(CreateGroupLabel("Tên phòng:", 28, 42));
        roomGroup.Controls.Add(CreateGroupLabel("Trạng thái:", 28, 90));
        roomGroup.Controls.Add(CreateGroupLabel("Loại phòng:", 28, 138));
        roomGroup.Controls.Add(CreateGroupLabel("Từ:", 28, 186));
        roomGroup.Controls.Add(CreateGroupLabel("Đến:", 28, 234));
        roomGroup.Controls.AddRange(new Control[] { _roomCombo, _stateBox, _typeBox, _fromPicker, _toPicker });

        _customerBox = CreateCustomerBox(230, 42);
        _identityBox = CreateCustomerBox(230, 90);
        _phoneBox = CreateCustomerBox(230, 138);
        _noteBox = CreateCustomerBox(230, 186);
        _totalBox = CreateCustomerBox(230, 234);
        _totalBox.ReadOnly = true;
        _totalBox.Text = "0";

        customerGroup.Controls.Add(CreateGroupLabel("Tên Khách hàng:", 20, 42));
        customerGroup.Controls.Add(CreateGroupLabel("CMND:", 20, 90));
        customerGroup.Controls.Add(CreateGroupLabel("Số điện thoại:", 20, 138));
        customerGroup.Controls.Add(CreateGroupLabel("Ghi chú", 20, 186));
        customerGroup.Controls.Add(CreateGroupLabel("Tổng chi phí:", 20, 234));
        customerGroup.Controls.AddRange(new Control[] { _customerBox, _identityBox, _phoneBox, _noteBox, _totalBox });

        var bookButton = Ui.Button("Đặt phòng", Palette.OrangeButton, Color.FromArgb(105, 55, 20), 20);
        bookButton.Font = Ui.SerifFont(16, FontStyle.Bold);
        bookButton.Location = new Point(170, 412);
        bookButton.Size = new Size(190, 50);
        bookButton.Click += (_, _) => SaveBooking();
        Controls.Add(bookButton);

        var customerButton = Ui.Button("Khách hàng", Palette.OrangeButton, Color.FromArgb(105, 55, 20), 20);
        customerButton.Font = Ui.SerifFont(16, FontStyle.Bold);
        customerButton.Location = new Point(425, 412);
        customerButton.Size = new Size(190, 50);
        customerButton.Click += (_, _) =>
        {
            _customerBox.Text = "Minh Teo";
            _identityBox.Text = "65454";
            _phoneBox.Text = "0901234567";
        };
        Controls.Add(customerButton);

        var cancelButton = Ui.Button("Huỷ", Palette.OrangeButton, Color.FromArgb(105, 55, 20), 20);
        cancelButton.Font = Ui.SerifFont(16, FontStyle.Bold);
        cancelButton.Location = new Point(680, 412);
        cancelButton.Size = new Size(190, 50);
        cancelButton.Click += (_, _) => Close();
        Controls.Add(cancelButton);

        UpdateRoomFields();
    }

    private void SaveBooking()
    {
        if (_roomCombo.SelectedItem is not Room room)
        {
            return;
        }

        if (room.State == RoomState.Occupied)
        {
            MessageBox.Show("Phòng này đang có khách. Vui lòng chọn phòng còn trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(_customerBox.Text))
        {
            MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _customerBox.Focus();
            return;
        }

        AppData.BookRoom(
            room,
            _customerBox.Text.Trim(),
            _identityBox.Text.Trim(),
            _phoneBox.Text.Trim(),
            _noteBox.Text.Trim(),
            _fromPicker.Value,
            _toPicker.Value);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void UpdateRoomFields()
    {
        if (_roomCombo.SelectedItem is not Room room)
        {
            return;
        }

        _stateBox.Text = room.State == RoomState.Available ? "Còn trống" : "Đang thuê";
        _typeBox.Text = room.Type;
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        if (_roomCombo.SelectedItem is not Room room)
        {
            _totalBox.Text = "0";
            return;
        }

        var nights = Math.Max(1, (int)Math.Ceiling((_toPicker.Value - _fromPicker.Value).TotalDays));
        _totalBox.Text = (nights * room.DailyRate).ToString("N0");
    }

    private static GroupBox CreateGroup(string text, int x, int y, int width, int height)
    {
        return new GroupBox
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = Ui.SerifFont(18, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 38, 55),
            BackColor = Color.Transparent
        };
    }

    private static Label CreateSerifLabel(string text, int x, int y, int width, int height)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = Ui.SerifFont(18, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 38, 55),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private static Label CreateGroupLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(210, 38),
            Font = Ui.SerifFont(16, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 38, 55),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private static TextBox CreateReadBox(int x, int y, int width)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(width, 38),
            Font = Ui.SerifFont(15),
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true
        };
    }

    private static TextBox CreateCustomerBox(int x, int y)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(235, 38),
            Font = Ui.SerifFont(15),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    private static DateTimePicker CreateDateTimePicker(int x, int y)
    {
        return new DateTimePicker
        {
            Location = new Point(x, y),
            Size = new Size(260, 38),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm",
            Font = Ui.SerifFont(14)
        };
    }
}
