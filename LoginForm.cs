using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HotelManager;

public sealed class LoginForm : Form
{
    private static readonly Color PageBack = Color.FromArgb(249, 246, 240);
    private static readonly Color CardBack = Color.FromArgb(252, 250, 246);
    private static readonly Color TextDark = Color.FromArgb(31, 42, 54);
    private static readonly Color TextMuted = Color.FromArgb(126, 128, 132);
    private static readonly Color Gold = Color.FromArgb(177, 132, 51);

    private readonly HotelRepository _repository = new();
    private readonly LoginSurfacePanel _surface;
    private readonly LoginHeroPanel _heroPanel;
    private readonly RoundedPanel _loginCard;
    private readonly PictureBox _logoBox;
    private readonly Label _titleLabel;
    private readonly GoldDivider _divider;
    private readonly RoundedPanel _usernamePanel;
    private readonly RoundedPanel _passwordPanel;
    private readonly TextBox _usernameBox;
    private readonly TextBox _passwordBox;
    private readonly Label? _passwordToggle;
    private readonly CheckBox _rememberBox;
    private readonly LinkLabel _forgotLink;
    private readonly GoldLoginButton _loginButton;
    private readonly Label _footerLabel;
    private readonly RoundButton _closeButton;

    private Point _dragStart;
    private bool _dragging;
    private bool _passwordVisible;

    public LoginForm()
    {
        Text = "Đăng nhập";
        ClientSize = new Size(1440, 810);
        MinimumSize = new Size(1180, 700);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        DoubleBuffered = true;
        BackColor = PageBack;
        Font = Ui.DefaultFont(10);

        _surface = new LoginSurfacePanel { Dock = DockStyle.Fill, BackColor = PageBack };
        Controls.Add(_surface);
        AttachDrag(_surface);

        _heroPanel = new LoginHeroPanel
        {
            BackColor = Color.Transparent,
            ImagePath = AssetPath("hotel-room-dashboard.png")
        };
        _surface.Controls.Add(_heroPanel);
        AttachDrag(_heroPanel);

        _loginCard = new RoundedPanel
        {
            BackColor = CardBack,
            BorderColor = Color.FromArgb(230, 224, 215),
            BorderSize = 1,
            CornerRadius = 24
        };
        _surface.Controls.Add(_loginCard);
        AttachDrag(_loginCard);

        _logoBox = new PictureBox
        {
            BackColor = Color.Transparent,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = LoadImageCopy(AssetPath("arula-logo.png"))
        };
        _loginCard.Controls.Add(_logoBox);

        _titleLabel = new Label
        {
            Text = "Đăng nhập hệ thống quản lý khách sạn",
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _loginCard.Controls.Add(_titleLabel);

        _divider = new GoldDivider { BackColor = Color.Transparent };
        _loginCard.Controls.Add(_divider);

        _usernamePanel = CreateInputPanel("\uE77B", "Tên đăng nhập", false, out _usernameBox, out _);
        _passwordPanel = CreateInputPanel("\uE72E", "Mật khẩu", true, out _passwordBox, out _passwordToggle);
        _loginCard.Controls.Add(_usernamePanel);
        _loginCard.Controls.Add(_passwordPanel);

        _rememberBox = new CheckBox
        {
            Text = "Ghi nhớ đăng nhập",
            AutoSize = false,
            Checked = true,
            Font = Ui.DefaultFont(11),
            ForeColor = TextDark,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
        _loginCard.Controls.Add(_rememberBox);

        _forgotLink = new LinkLabel
        {
            Text = "Quên mật khẩu?",
            AutoSize = false,
            Font = Ui.DefaultFont(11),
            LinkColor = Gold,
            ActiveLinkColor = Color.FromArgb(128, 82, 18),
            VisitedLinkColor = Gold,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight
        };
        _forgotLink.Click += (_, _) => MessageBox.Show("Vui lòng liên hệ quản trị viên để đặt lại mật khẩu.", "Quên mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _loginCard.Controls.Add(_forgotLink);

        _loginButton = new GoldLoginButton
        {
            Text = "Đăng nhập",
            Font = Ui.DefaultFont(13, FontStyle.Bold),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            CornerRadius = 12
        };
        _loginButton.Click += (_, _) => Login();
        _loginCard.Controls.Add(_loginButton);

        _footerLabel = new Label
        {
            Text = "\uE716  Dành cho lễ tân, quản lý và nhân viên vận hành",
            Font = Ui.DefaultFont(10),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _loginCard.Controls.Add(_footerLabel);

        _closeButton = new RoundButton
        {
            Text = "×",
            BackColor = Color.FromArgb(245, 241, 234),
            ForeColor = Color.FromArgb(114, 88, 45),
            Font = Ui.DefaultFont(16, FontStyle.Bold),
            CornerRadius = 16,
            BorderColor = Color.FromArgb(222, 212, 196),
            BorderSize = 1,
            Size = new Size(36, 36),
            Cursor = Cursors.Hand
        };
        _closeButton.Click += (_, _) => Close();
        _surface.Controls.Add(_closeButton);

        AcceptButton = _loginButton;
        LayoutLogin();
        Shown += (_, _) => _usernameBox.Focus();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _logoBox.Image?.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width > 0 && Height > 0)
        {
            using var path = Ui.RoundedRect(new Rectangle(0, 0, Width, Height), 24);
            Region = new Region(path);
        }

        LayoutLogin();
    }

    private void LayoutLogin()
    {
        if (_surface is null)
        {
            return;
        }

        var width = ClientSize.Width;
        var height = ClientSize.Height;
        _closeButton.Location = new Point(width - _closeButton.Width - 18, 18);

        var heroWidth = Math.Min(width - 420, (int)(width * 0.62f));
        _heroPanel.Bounds = new Rectangle(0, 0, heroWidth, height);

        var cardWidth = Math.Min(520, Math.Max(460, (int)(width * 0.36f)));
        var cardHeight = Math.Min(660, height - 96);
        var cardX = Math.Min(width - cardWidth - 70, Math.Max(heroWidth + 10, width - cardWidth - (int)(width * 0.08f)));
        var cardY = Math.Max(46, (height - cardHeight) / 2);
        _loginCard.Bounds = new Rectangle(cardX, cardY, cardWidth, cardHeight);

        var inner = Math.Max(38, cardWidth / 13);
        var inputWidth = cardWidth - inner * 2;
        var logoHeight = Math.Min(190, cardHeight / 3);

        _logoBox.Bounds = new Rectangle((cardWidth - 310) / 2, 34, 310, logoHeight);
        _titleLabel.Bounds = new Rectangle(inner, logoHeight + 34, inputWidth, 38);
        _divider.Bounds = new Rectangle((cardWidth - 170) / 2, logoHeight + 77, 170, 18);

        var firstInputY = logoHeight + 118;
        _usernamePanel.Bounds = new Rectangle(inner, firstInputY, inputWidth, 56);
        _passwordPanel.Bounds = new Rectangle(inner, firstInputY + 74, inputWidth, 56);
        LayoutInputPanel(_usernamePanel, _usernameBox, null);
        LayoutInputPanel(_passwordPanel, _passwordBox, _passwordToggle);

        _rememberBox.Bounds = new Rectangle(inner + 2, firstInputY + 146, 210, 30);
        _forgotLink.Bounds = new Rectangle(cardWidth - inner - 160, firstInputY + 146, 160, 30);
        _loginButton.Bounds = new Rectangle(inner, firstInputY + 198, inputWidth, 58);
        _footerLabel.Bounds = new Rectangle(inner, cardHeight - 72, inputWidth, 30);
    }

    private RoundedPanel CreateInputPanel(string iconGlyph, string placeholder, bool password, out TextBox textBox, out Label? toggle)
    {
        var panel = new RoundedPanel
        {
            BackColor = Color.FromArgb(252, 251, 248),
            BorderColor = Color.FromArgb(214, 208, 198),
            BorderSize = 1,
            CornerRadius = 12
        };

        var icon = new Label
        {
            Text = iconGlyph,
            Name = "Icon",
            Font = new Font("Segoe MDL2 Assets", 15, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Gold,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter
        };
        panel.Controls.Add(icon);

        textBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            PlaceholderText = placeholder,
            UseSystemPasswordChar = password,
            Font = Ui.DefaultFont(12),
            ForeColor = TextDark,
            BackColor = panel.BackColor
        };
        panel.Controls.Add(textBox);

        toggle = null;
        if (password)
        {
            toggle = new Label
            {
                Text = "\uE890",
                Name = "Toggle",
                Font = new Font("Segoe MDL2 Assets", 13, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(164, 164, 164),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            toggle.Click += (_, _) => TogglePasswordVisibility();
            panel.Controls.Add(toggle);
        }

        return panel;
    }

    private static void LayoutInputPanel(Control panel, TextBox textBox, Label? toggle)
    {
        var icon = panel.Controls["Icon"];
        if (icon is not null)
        {
            icon.Bounds = new Rectangle(18, 0, 34, panel.Height);
        }

        if (toggle is not null)
        {
            toggle.Bounds = new Rectangle(panel.Width - 46, 0, 34, panel.Height);
        }

        var rightPadding = toggle is null ? 22 : 54;
        textBox.Bounds = new Rectangle(64, 17, panel.Width - 64 - rightPadding, 25);
    }

    private void TogglePasswordVisibility()
    {
        if (_passwordToggle is null)
        {
            return;
        }

        _passwordVisible = !_passwordVisible;
        _passwordBox.UseSystemPasswordChar = !_passwordVisible;
        _passwordToggle.Text = _passwordVisible ? "\uED1A" : "\uE890";
        _passwordBox.Focus();
        _passwordBox.SelectionStart = _passwordBox.TextLength;
    }

    private void Login()
    {
        if (string.IsNullOrWhiteSpace(_usernameBox.Text) || string.IsNullOrWhiteSpace(_passwordBox.Text))
        {
            MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        NhanVienInfo? user;
        try
        {
            user = _repository.Login(_usernameBox.Text, _passwordBox.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể đăng nhập do lỗi database:\n{ex.Message}", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (user is null)
        {
            MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _passwordBox.Clear();
            _passwordBox.Focus();
            return;
        }

        AppSession.CurrentUser = user;
        AppData.CurrentManager = user.HoTen;
        AppData.CurrentRole = user.VaiTro;

        Hide();
        using var mainForm = new InvoiceDashboardForm();
        mainForm.ShowDialog(this);
        Close();
    }

    private void AttachDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            _dragging = true;
            _dragStart = e.Location;
        };

        control.MouseMove += (sender, e) =>
        {
            if (!_dragging || sender is not Control source)
            {
                return;
            }

            var screenPoint = source.PointToScreen(e.Location);
            Location = new Point(screenPoint.X - _dragStart.X, screenPoint.Y - _dragStart.Y);
        };

        control.MouseUp += (_, _) => _dragging = false;
    }

    private static string AssetPath(string fileName) => Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

    private static Image? LoadImageCopy(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        return Image.FromStream(stream);
    }

    private sealed class LoginSurfacePanel : Panel
    {
        public LoginSurfacePanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            using (var brush = new LinearGradientBrush(rect, Color.FromArgb(250, 247, 241), Color.FromArgb(244, 238, 228), LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            using var wavePen = new Pen(Color.FromArgb(90, 255, 255, 255), 2);
            for (var i = 0; i < 9; i++)
            {
                var y = Height - 210 + i * 18;
                e.Graphics.DrawBezier(wavePen, Width - 520, y, Width - 330, y - 62, Width - 180, y + 72, Width + 80, y - 18);
            }

            using var goldPen = new Pen(Color.FromArgb(45, 184, 141, 58), 1);
            e.Graphics.DrawArc(goldPen, Width - 600, -220, 760, 760, 130, 82);
            e.Graphics.DrawArc(goldPen, Width - 500, Height - 420, 620, 620, 185, 70);
        }
    }

    private sealed class LoginHeroPanel : Panel
    {
        private Image? _image;
        private string _imagePath = "";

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

        public LoginHeroPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);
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
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            if (_image is not null)
            {
                var source = GetCropRectangle(_image.Width, _image.Height, rect.Width, rect.Height);
                e.Graphics.DrawImage(_image, rect, source, GraphicsUnit.Pixel);
            }
            else
            {
                using var fallback = new LinearGradientBrush(rect, Color.FromArgb(104, 82, 61), Color.FromArgb(224, 207, 184), LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillRectangle(fallback, rect);
            }

            using (var shade = new LinearGradientBrush(rect, Color.FromArgb(50, 0, 0, 0), Color.FromArgb(0, 0, 0, 0), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(shade, rect);
            }

            var curveSize = Height + 250;
            var curveRect = new Rectangle(Width - curveSize / 2 - 40, -125, curveSize, curveSize);
            using var cream = new SolidBrush(PageBack);
            e.Graphics.FillEllipse(cream, curveRect);

            using var goldOuter = new Pen(Color.FromArgb(190, 185, 137, 51), 2);
            using var goldInner = new Pen(Color.FromArgb(115, 208, 174, 96), 1);
            e.Graphics.DrawArc(goldOuter, curveRect, 89, 182);
            e.Graphics.DrawArc(goldInner, Rectangle.Inflate(curveRect, -14, -14), 89, 182);

            DrawFeatureStrip(e.Graphics);
        }

        private void DrawFeatureStrip(Graphics graphics)
        {
            var scale = Math.Min(1f, Math.Min(Width / 900f, Height / 760f));
            var stripWidth = (int)(690 * scale);
            var stripHeight = (int)(118 * scale);
            var x = (int)(50 * scale);
            var y = Height - stripHeight - (int)(52 * scale);
            if (stripWidth < 520 || y < 30)
            {
                return;
            }

            var stripRect = new Rectangle(x, y, stripWidth, stripHeight);
            using var shadow = new SolidBrush(Color.FromArgb(34, 80, 65, 42));
            using var shadowPath = Ui.RoundedRect(new Rectangle(stripRect.X + 8, stripRect.Y + 10, stripRect.Width, stripRect.Height), 20);
            graphics.FillPath(shadow, shadowPath);

            using var back = new SolidBrush(Color.FromArgb(232, 255, 255, 255));
            using var path = Ui.RoundedRect(stripRect, 20);
            graphics.FillPath(back, path);

            var itemWidth = stripWidth / 3;
            DrawFeature(graphics, stripRect.X, stripRect.Y, itemWidth, stripHeight, "\uE72E", "Bảo mật cao", "Thông tin được mã hóa\nvà bảo vệ tuyệt đối");
            DrawFeature(graphics, stripRect.X + itemWidth, stripRect.Y, itemWidth, stripHeight, "\uE9D2", "Quản lý hiệu quả", "Tối ưu quy trình vận hành\nkhách sạn");
            DrawFeature(graphics, stripRect.X + itemWidth * 2, stripRect.Y, itemWidth, stripHeight, "\uE716", "Phân quyền linh hoạt", "Kiểm soát truy cập theo\nvai trò và chức năng");

            using var separator = new Pen(Color.FromArgb(95, 184, 141, 58), 1);
            graphics.DrawLine(separator, stripRect.X + itemWidth, stripRect.Y + 28, stripRect.X + itemWidth, stripRect.Bottom - 28);
            graphics.DrawLine(separator, stripRect.X + itemWidth * 2, stripRect.Y + 28, stripRect.X + itemWidth * 2, stripRect.Bottom - 28);
        }

        private static void DrawFeature(Graphics graphics, int x, int y, int width, int height, string glyph, string title, string desc)
        {
            var iconRect = new Rectangle(x + 26, y + 31, 50, 50);
            using var iconPen = new Pen(Gold, 2);
            graphics.DrawEllipse(iconPen, iconRect);
            TextRenderer.DrawText(graphics, glyph, new Font("Segoe MDL2 Assets", 18), iconRect, Gold, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(graphics, title, Ui.DefaultFont(9.5f, FontStyle.Bold), new Rectangle(x + 88, y + 30, width - 96, 23), TextDark, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(graphics, desc, Ui.DefaultFont(8.5f), new Rectangle(x + 88, y + 55, width - 98, 48), Color.FromArgb(86, 78, 68), TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak);
        }

        private void LoadImage()
        {
            _image?.Dispose();
            _image = null;
            if (!File.Exists(_imagePath))
            {
                return;
            }

            using var stream = File.OpenRead(_imagePath);
            _image = Image.FromStream(stream);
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
    }

    private sealed class GoldDivider : Control
    {
        public GoldDivider()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var y = Height / 2;
            using var pen = new Pen(Color.FromArgb(155, 193, 145, 61), 1);
            e.Graphics.DrawLine(pen, 0, y, Width / 2 - 14, y);
            e.Graphics.DrawLine(pen, Width / 2 + 14, y, Width, y);

            var diamond = new[]
            {
                new Point(Width / 2, y - 5),
                new Point(Width / 2 + 5, y),
                new Point(Width / 2, y + 5),
                new Point(Width / 2 - 5, y)
            };
            using var brush = new SolidBrush(Gold);
            e.Graphics.FillPolygon(brush, diamond);
        }
    }

    private sealed class GoldLoginButton : RoundButton
    {
        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Ui.RoundedRect(rect, CornerRadius);
            using var brush = new LinearGradientBrush(rect, Color.FromArgb(214, 166, 71), Color.FromArgb(155, 102, 21), LinearGradientMode.Vertical);
            pevent.Graphics.FillPath(brush, path);
            using var border = new Pen(Color.FromArgb(177, 132, 51), 1);
            pevent.Graphics.DrawPath(border, path);

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                rect,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
