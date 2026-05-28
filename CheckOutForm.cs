namespace HotelManager;

public sealed class CheckOutForm : Form
{
    private readonly Room _room;
    private readonly DataGridView _serviceGrid;
    private readonly Label _totalLabel;

    public CheckOutForm(Room room)
    {
        _room = room;
        var booking = room.CurrentBooking ?? new Booking
        {
            RoomCode = room.Code,
            RoomType = room.Type,
            From = DateTime.Now,
            To = DateTime.Now,
            RoomRate = room.DailyRate
        };

        Text = "CheckOutHotelForm";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(800, 570);
        BackColor = Palette.PageMint;
        Font = Ui.DefaultFont(13);

        Controls.Add(CreateLabel("Phòng", 45, 35, 130, 34));
        Controls.Add(CreateTextBox(170, 28, 280, booking.RoomCode));
        Controls.Add(CreateLabel("Tên khách hàng", 0, 88, 170, 34));
        Controls.Add(CreateTextBox(170, 80, 280, booking.CustomerName));
        Controls.Add(CreateLabel("CMND", 74, 140, 100, 34));
        Controls.Add(CreateTextBox(170, 132, 280, booking.IdentityNumber));

        var fromPicker = CreatePicker(510, 80, booking.From);
        var toPicker = CreatePicker(510, 132, booking.To);
        Controls.Add(fromPicker);
        Controls.Add(toPicker);

        Controls.Add(CreateLabel("Danh sách các dịch vụ đã sử dụng", 0, 205, 430, 36));

        _serviceGrid = new DataGridView
        {
            Location = new Point(0, 245),
            Size = new Size(790, 170),
            DataSource = booking.Services.Select(service => new
            {
                ID = service.Id,
                Tên_Dịch_vụ = service.ServiceName,
                Đơn_giá = service.UnitPrice.ToString("N0"),
                Số_lượng = service.Quantity,
                Thành_tiền = service.Amount.ToString("N0")
            }).ToList()
        };
        Ui.StyleGrid(_serviceGrid);
        Controls.Add(_serviceGrid);

        _totalLabel = new Label
        {
            Text = $"Thanh toán:  {booking.TotalCost:N0}",
            Location = new Point(470, 440),
            Size = new Size(310, 40),
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(_totalLabel);

        var payButton = Ui.Button("Thanh", Color.White, Palette.Text, 4);
        payButton.Font = Ui.DefaultFont(15, FontStyle.Bold);
        payButton.Location = new Point(300, 505);
        payButton.Size = new Size(140, 42);
        payButton.Click += (_, _) => Pay();
        Controls.Add(payButton);

        var cancelButton = Ui.Button("Huỷ", Color.White, Palette.Text, 4);
        cancelButton.Font = Ui.DefaultFont(15, FontStyle.Bold);
        cancelButton.Location = new Point(495, 505);
        cancelButton.Size = new Size(140, 42);
        cancelButton.Click += (_, _) => Close();
        Controls.Add(cancelButton);
    }

    private void Pay()
    {
        AppData.CheckOutRoom(_room);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static Label CreateLabel(string text, int x, int y, int width, int height)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight
        };
    }

    private static TextBox CreateTextBox(int x, int y, int width, string text)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(width, 38),
            Text = text,
            ReadOnly = true,
            Font = Ui.DefaultFont(15),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    private static DateTimePicker CreatePicker(int x, int y, DateTime value)
    {
        return new DateTimePicker
        {
            Location = new Point(x, y),
            Size = new Size(250, 38),
            Value = value,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm",
            Font = Ui.DefaultFont(13)
        };
    }
}
