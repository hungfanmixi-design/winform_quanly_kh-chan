using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace HotelManager;

public static class HotelDatabase
{
    private const string DefaultConnection = @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelInvoiceDb;Integrated Security=True;TrustServerCertificate=True";
    private const string DefaultMasterConnection = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("HOTEL_DB_CONNECTION") ?? DefaultConnection;

    public static void EnsureCreated()
    {
        if (Environment.GetEnvironmentVariable("HOTEL_DB_CONNECTION") is null)
        {
            using var master = new SqlConnection(DefaultMasterConnection);
            master.Open();
            using var create = new SqlCommand("""
                IF DB_ID(N'HotelInvoiceDb') IS NULL
                BEGIN
                    CREATE DATABASE HotelInvoiceDb;
                END
                """, master);
            create.ExecuteNonQuery();
        }

        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        ExecuteSchema(connection);
        EnsureSensitiveColumnSizes(connection);
        SeedData(connection);
        DropVietnameseCheckConstraints(connection);
        RepairVietnameseTextData(connection);
        AddVietnameseCheckConstraints(connection);
        ProtectStoredSensitiveData(connection);
    }

    public static SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    private static void ExecuteSchema(SqlConnection connection)
    {
        Execute(connection, """
            IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
            CREATE TABLE dbo.NhanVien
            (
                MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
                TaiKhoan NVARCHAR(50) NOT NULL UNIQUE,
                MatKhau NVARCHAR(100) NOT NULL,
                HoTen NVARCHAR(150) NOT NULL,
                VaiTro NVARCHAR(30) NOT NULL,
                SoDienThoai NVARCHAR(512) NULL,
                IsActive BIT NOT NULL DEFAULT 1
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
            CREATE TABLE dbo.KhachHang
            (
                MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
                HoTen NVARCHAR(150) NOT NULL,
                SoDienThoai NVARCHAR(512) NOT NULL,
                CCCD NVARCHAR(512) NULL,
                DiaChi NVARCHAR(2048) NULL,
                LoaiKhach NVARCHAR(30) NOT NULL DEFAULT N'Thường'
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.LoaiPhong', N'U') IS NULL
            CREATE TABLE dbo.LoaiPhong
            (
                MaLoaiPhong INT IDENTITY(1,1) PRIMARY KEY,
                TenLoaiPhong NVARCHAR(100) NOT NULL,
                GiaPhong DECIMAL(18,2) NOT NULL
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.Phong', N'U') IS NULL
            CREATE TABLE dbo.Phong
            (
                MaPhong INT IDENTITY(1,1) PRIMARY KEY,
                SoPhong NVARCHAR(20) NOT NULL UNIQUE,
                MaLoaiPhong INT NOT NULL,
                TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trống',
                CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY (MaLoaiPhong) REFERENCES dbo.LoaiPhong(MaLoaiPhong)
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.DichVu', N'U') IS NULL
            CREATE TABLE dbo.DichVu
            (
                MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
                TenDichVu NVARCHAR(150) NOT NULL,
                DonGia DECIMAL(18,2) NOT NULL
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
            CREATE TABLE dbo.HoaDon
            (
                MaHoaDon NVARCHAR(30) NOT NULL PRIMARY KEY,
                MaKhachHang INT NOT NULL,
                MaPhong INT NOT NULL,
                MaNhanVien INT NOT NULL,
                NgayLap DATETIME2 NOT NULL,
                NgayNhanPhong DATETIME2 NOT NULL,
                NgayTraPhong DATETIME2 NOT NULL,
                SoDem INT NOT NULL,
                TienPhong DECIMAL(18,2) NOT NULL DEFAULT 0,
                TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0,
                PhuThu DECIMAL(18,2) NOT NULL DEFAULT 0,
                GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
                VAT DECIMAL(5,2) NOT NULL DEFAULT 10,
                TienVAT DECIMAL(18,2) NOT NULL DEFAULT 0,
                TongThanhToan DECIMAL(18,2) NOT NULL DEFAULT 0,
                TienKhachDua DECIMAL(18,2) NOT NULL DEFAULT 0,
                TienThua DECIMAL(18,2) NOT NULL DEFAULT 0,
                PhuongThucThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Tiền mặt',
                TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Chưa thanh toán',
                GhiChu NVARCHAR(500) NULL,
                NgayThanhToan DATETIME2 NULL,
                CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
                CONSTRAINT FK_HoaDon_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.Phong(MaPhong),
                CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
            CREATE TABLE dbo.ChiTietHoaDon
            (
                MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
                MaHoaDon NVARCHAR(30) NOT NULL,
                MaDichVu INT NULL,
                TenDichVu NVARCHAR(150) NOT NULL,
                SoLuong INT NOT NULL,
                DonGia DECIMAL(18,2) NOT NULL,
                ThanhTien DECIMAL(18,2) NOT NULL,
                CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon) ON DELETE CASCADE,
                CONSTRAINT FK_ChiTietHoaDon_DichVu FOREIGN KEY (MaDichVu) REFERENCES dbo.DichVu(MaDichVu)
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.ThanhToan', N'U') IS NULL
            CREATE TABLE dbo.ThanhToan
            (
                MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
                MaHoaDon NVARCHAR(30) NOT NULL,
                NgayThanhToan DATETIME2 NOT NULL,
                SoTien DECIMAL(18,2) NOT NULL,
                TienKhachDua DECIMAL(18,2) NOT NULL,
                TienThua DECIMAL(18,2) NOT NULL,
                PhuongThuc NVARCHAR(50) NOT NULL,
                CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES dbo.HoaDon(MaHoaDon)
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.CaiDat', N'U') IS NULL
            CREATE TABLE dbo.CaiDat
            (
                Id INT NOT NULL PRIMARY KEY DEFAULT 1,
                TenKhachSan NVARCHAR(150) NOT NULL,
                DiaChi NVARCHAR(255) NOT NULL,
                SoDienThoai NVARCHAR(30) NOT NULL,
                LogoPath NVARCHAR(500) NULL,
                VATMacDinh DECIMAL(5,2) NOT NULL DEFAULT 10
            );
            """);

        Execute(connection, """
            IF OBJECT_ID(N'dbo.HoaDonSeq', N'SO') IS NULL
            BEGIN
                DECLARE @StartValue INT = ISNULL((SELECT COUNT(*) FROM dbo.HoaDon), 0) + 1;
                DECLARE @Sql NVARCHAR(MAX) = N'CREATE SEQUENCE dbo.HoaDonSeq AS INT START WITH ' + CAST(@StartValue AS NVARCHAR(20)) + N' INCREMENT BY 1';
                EXEC sp_executesql @Sql;
            END
            """);
    }

    private static void SeedData(SqlConnection connection)
    {
        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.NhanVien)
            BEGIN
                INSERT INTO dbo.NhanVien (TaiKhoan, MatKhau, HoTen, VaiTro, SoDienThoai)
                VALUES
                (N'admin', N'sha256:8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Bảo Duy', N'Quản lý', N'0922222222'),
                (N'nv', N'sha256:8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Mai', N'Nhân viên', N'0933333333');
            END
            """);

        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.LoaiPhong)
            BEGIN
                INSERT INTO dbo.LoaiPhong (TenLoaiPhong, GiaPhong)
                VALUES
                (N'Standard', 650000),
                (N'Superior', 850000),
                (N'Deluxe Ocean View', 1200000),
                (N'Family Suite', 1800000),
                (N'Presidential Suite', 3500000);
            END
            """);

        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.Phong)
            BEGIN
                INSERT INTO dbo.Phong (SoPhong, MaLoaiPhong, TrangThai)
                SELECT N'101', MaLoaiPhong, N'Trống' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Standard'
                UNION ALL SELECT N'102', MaLoaiPhong, N'Trống' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Standard'
                UNION ALL SELECT N'201', MaLoaiPhong, N'Trống' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Superior'
                UNION ALL SELECT N'301', MaLoaiPhong, N'Trống' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Deluxe Ocean View'
                UNION ALL SELECT N'1208', MaLoaiPhong, N'Trống' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Deluxe Ocean View'
                UNION ALL SELECT N'1501', MaLoaiPhong, N'Bảo trì' FROM dbo.LoaiPhong WHERE TenLoaiPhong = N'Family Suite';
            END
            """);

        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.DichVu)
            BEGIN
                INSERT INTO dbo.DichVu (TenDichVu, DonGia)
                VALUES
                (N'Tiền phòng', 0),
                (N'Minibar', 80000),
                (N'Giặt ủi', 120000),
                (N'Ăn sáng', 120000),
                (N'Phụ thu trả phòng muộn', 150000);
            END
            """);

        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang)
            BEGIN
                INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, CCCD, DiaChi, LoaiKhach)
                VALUES
                (N'Nguyễn Minh Anh', N'0901234567', N'079201234567', N'Quận 1, TP.HCM', N'VIP'),
                (N'Lê Hoàng Nam', N'0912345678', N'0757788991', N'Hải Châu, Đà Nẵng', N'Thường'),
                (N'Phạm Thu Hà', N'0988123456', N'012345678', N'Cầu Giấy, Hà Nội', N'Thường');
            END
            """);

        Execute(connection, """
            IF NOT EXISTS (SELECT 1 FROM dbo.CaiDat WHERE Id = 1)
            BEGIN
                INSERT INTO dbo.CaiDat (Id, TenKhachSan, DiaChi, SoDienThoai, LogoPath, VATMacDinh)
                VALUES (1, N'ARULA Hotel', N'12 Trần Phú, Nha Trang', N'0258 000 000', N'', 10);
            END
            """);
    }

    private static void DropVietnameseCheckConstraints(SqlConnection connection)
    {
        Execute(connection, """
            IF OBJECT_ID(N'dbo.CK_NhanVien_VaiTro', N'C') IS NOT NULL
                ALTER TABLE dbo.NhanVien DROP CONSTRAINT CK_NhanVien_VaiTro;
            IF OBJECT_ID(N'dbo.CK_KhachHang_LoaiKhach', N'C') IS NOT NULL
                ALTER TABLE dbo.KhachHang DROP CONSTRAINT CK_KhachHang_LoaiKhach;
            IF OBJECT_ID(N'dbo.CK_Phong_TrangThai', N'C') IS NOT NULL
                ALTER TABLE dbo.Phong DROP CONSTRAINT CK_Phong_TrangThai;
            IF OBJECT_ID(N'dbo.CK_HoaDon_TrangThai', N'C') IS NOT NULL
                ALTER TABLE dbo.HoaDon DROP CONSTRAINT CK_HoaDon_TrangThai;
            """);
    }

    private static void AddVietnameseCheckConstraints(SqlConnection connection)
    {
        Execute(connection, """
            IF OBJECT_ID(N'dbo.CK_NhanVien_VaiTro', N'C') IS NULL
                ALTER TABLE dbo.NhanVien WITH NOCHECK ADD CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'Quản lý', N'Nhân viên', N'Lao công'));
            IF OBJECT_ID(N'dbo.CK_KhachHang_LoaiKhach', N'C') IS NULL
                ALTER TABLE dbo.KhachHang WITH NOCHECK ADD CONSTRAINT CK_KhachHang_LoaiKhach CHECK (LoaiKhach IN (N'Thường', N'VIP'));
            IF OBJECT_ID(N'dbo.CK_Phong_TrangThai', N'C') IS NULL
                ALTER TABLE dbo.Phong WITH NOCHECK ADD CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang sử dụng', N'Đã đặt', N'Bảo trì'));
            IF OBJECT_ID(N'dbo.CK_HoaDon_TrangThai', N'C') IS NULL
                ALTER TABLE dbo.HoaDon WITH NOCHECK ADD CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán'));
            """);
    }

    private static void RepairVietnameseTextData(SqlConnection connection)
    {
        RepairTextColumn(connection, "dbo.NhanVien", "MaNhanVien", "HoTen");
        RepairTextColumn(connection, "dbo.NhanVien", "MaNhanVien", "VaiTro");
        RepairTextColumn(connection, "dbo.KhachHang", "MaKhachHang", "HoTen");
        RepairTextColumn(connection, "dbo.KhachHang", "MaKhachHang", "DiaChi");
        RepairTextColumn(connection, "dbo.KhachHang", "MaKhachHang", "LoaiKhach");
        RepairTextColumn(connection, "dbo.Phong", "MaPhong", "TrangThai");
        RepairTextColumn(connection, "dbo.DichVu", "MaDichVu", "TenDichVu");
        RepairTextColumn(connection, "dbo.HoaDon", "MaHoaDon", "PhuongThucThanhToan");
        RepairTextColumn(connection, "dbo.HoaDon", "MaHoaDon", "TrangThai");
        RepairTextColumn(connection, "dbo.HoaDon", "MaHoaDon", "GhiChu");
        RepairTextColumn(connection, "dbo.ChiTietHoaDon", "MaChiTiet", "TenDichVu");
        RepairTextColumn(connection, "dbo.ThanhToan", "MaThanhToan", "PhuongThuc");
        RepairTextColumn(connection, "dbo.CaiDat", "Id", "TenKhachSan");
        RepairTextColumn(connection, "dbo.CaiDat", "Id", "DiaChi");
    }

    private static void RepairTextColumn(SqlConnection connection, string tableName, string keyColumn, string textColumn)
    {
        var rows = new List<(object Key, string Value)>();
        using (var select = new SqlCommand($"""
            SELECT {keyColumn}, {textColumn}
            FROM {tableName}
            WHERE {textColumn} IS NOT NULL
            """, connection))
        using (var reader = select.ExecuteReader())
        {
            while (reader.Read())
            {
                rows.Add((reader.GetValue(0), reader.GetString(1)));
            }
        }

        foreach (var row in rows)
        {
            var storedValue = row.Value;
            var valueToRepair = storedValue;
            var isEncrypted = SensitiveDataProtector.IsEncrypted(storedValue);
            if (isEncrypted)
            {
                try
                {
                    valueToRepair = SensitiveDataProtector.Decrypt(storedValue);
                }
                catch (InvalidOperationException)
                {
                    continue;
                }
            }

            if (!LooksLikeMojibake(valueToRepair))
            {
                continue;
            }

            var repaired = TryRepairMojibake(valueToRepair);
            if (repaired is null || repaired == valueToRepair)
            {
                continue;
            }

            var valueToStore = isEncrypted ? SensitiveDataProtector.Encrypt(repaired) : repaired;

            using var update = new SqlCommand($"""
                UPDATE {tableName}
                SET {textColumn} = @Value
                WHERE {keyColumn} = @Key
                """, connection);
            update.Parameters.AddWithValue("@Value", valueToStore);
            update.Parameters.AddWithValue("@Key", row.Key);
            update.ExecuteNonQuery();
        }
    }

    private static bool LooksLikeMojibake(string value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            var current = value[i];
            if (current is 'Ã' or 'Ä' or 'Æ' or 'Å')
            {
                return true;
            }

            if (current == 'á' && i + 1 < value.Length && IsVietnameseUtf8TailMojibake(value[i + 1]))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsVietnameseUtf8TailMojibake(char value)
    {
        var code = (int)value;
        return code is >= 0x0080 and <= 0x00BF
            || code is 0x2018 or 0x2019 or 0x201A or 0x201C or 0x201D
            || code is 0x2020 or 0x2021 or 0x2026
            || code is 0x2030 or 0x2039 or 0x203A
            || code is 0x0192 or 0x2122;
    }

    private static string? TryRepairMojibake(string value)
    {
        var bytes = new List<byte>(value.Length);
        foreach (var ch in value)
        {
            var code = (int)ch;
            if (code <= 0x00FF)
            {
                bytes.Add((byte)code);
                continue;
            }

            if (!TryGetWindows1252Byte(ch, out var byteValue))
            {
                return null;
            }

            bytes.Add(byteValue);
        }

        try
        {
            return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true)
                .GetString(bytes.ToArray());
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
    }

    private static bool TryGetWindows1252Byte(char value, out byte byteValue)
    {
        byteValue = value switch
        {
            '€' => 0x80,
            '‚' => 0x82,
            'ƒ' => 0x83,
            '„' => 0x84,
            '…' => 0x85,
            '†' => 0x86,
            '‡' => 0x87,
            'ˆ' => 0x88,
            '‰' => 0x89,
            'Š' => 0x8A,
            '‹' => 0x8B,
            'Œ' => 0x8C,
            'Ž' => 0x8E,
            '‘' => 0x91,
            '’' => 0x92,
            '“' => 0x93,
            '”' => 0x94,
            '•' => 0x95,
            '–' => 0x96,
            '—' => 0x97,
            '˜' => 0x98,
            '™' => 0x99,
            'š' => 0x9A,
            '›' => 0x9B,
            'œ' => 0x9C,
            'ž' => 0x9E,
            'Ÿ' => 0x9F,
            _ => 0
        };
        return byteValue != 0;
    }

    private static void EnsureSensitiveColumnSizes(SqlConnection connection)
    {
        Execute(connection, """
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.NhanVien') AND name = N'SoDienThoai' AND max_length < 1024)
                ALTER TABLE dbo.NhanVien ALTER COLUMN SoDienThoai NVARCHAR(512) NULL;
            """);

        Execute(connection, """
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.KhachHang') AND name = N'SoDienThoai' AND max_length < 1024)
                ALTER TABLE dbo.KhachHang ALTER COLUMN SoDienThoai NVARCHAR(512) NOT NULL;
            """);

        Execute(connection, """
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.KhachHang') AND name = N'CCCD' AND max_length < 1024)
                ALTER TABLE dbo.KhachHang ALTER COLUMN CCCD NVARCHAR(512) NULL;
            """);

        Execute(connection, """
            IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.KhachHang') AND name = N'DiaChi' AND max_length < 4096)
                ALTER TABLE dbo.KhachHang ALTER COLUMN DiaChi NVARCHAR(2048) NULL;
            """);
    }

    private static void ProtectStoredSensitiveData(SqlConnection connection)
    {
        var employees = new List<(int Id, string Phone)>();
        using (var command = new SqlCommand("SELECT MaNhanVien, SoDienThoai FROM dbo.NhanVien WHERE SoDienThoai IS NOT NULL", connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                employees.Add((reader.GetInt32(0), reader.GetString(1)));
            }
        }

        foreach (var employee in employees.Where(item => NeedsProtection(item.Phone)))
        {
            using var update = new SqlCommand("UPDATE dbo.NhanVien SET SoDienThoai = @SoDienThoai WHERE MaNhanVien = @MaNhanVien", connection);
            update.Parameters.AddWithValue("@MaNhanVien", employee.Id);
            update.Parameters.AddWithValue("@SoDienThoai", SensitiveDataProtector.Encrypt(employee.Phone));
            update.ExecuteNonQuery();
        }

        var customers = new List<(int Id, string Phone, string? Identity, string? Address)>();
        using (var command = new SqlCommand("SELECT MaKhachHang, SoDienThoai, CCCD, DiaChi FROM dbo.KhachHang", connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                customers.Add((
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3)));
            }
        }

        foreach (var customer in customers)
        {
            var shouldUpdate = NeedsProtection(customer.Phone) ||
                               NeedsProtection(customer.Identity) ||
                               NeedsProtection(customer.Address);
            if (!shouldUpdate)
            {
                continue;
            }

            using var update = new SqlCommand("""
                UPDATE dbo.KhachHang
                SET SoDienThoai = @SoDienThoai,
                    CCCD = @CCCD,
                    DiaChi = @DiaChi
                WHERE MaKhachHang = @MaKhachHang
                """, connection);
            update.Parameters.AddWithValue("@MaKhachHang", customer.Id);
            update.Parameters.AddWithValue("@SoDienThoai", ProtectStoredValue(customer.Phone));
            update.Parameters.AddWithValue("@CCCD", ProtectNullableStoredValue(customer.Identity));
            update.Parameters.AddWithValue("@DiaChi", ProtectNullableStoredValue(customer.Address));
            update.ExecuteNonQuery();
        }
    }

    private static bool NeedsProtection(string? value)
    {
        return !string.IsNullOrEmpty(value) && !SensitiveDataProtector.IsEncrypted(value);
    }

    private static string ProtectStoredValue(string value)
    {
        return SensitiveDataProtector.IsEncrypted(value) ? value : SensitiveDataProtector.Encrypt(value);
    }

    private static object ProtectNullableStoredValue(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return DBNull.Value;
        }

        return ProtectStoredValue(value);
    }

    private static void Execute(SqlConnection connection, string sql)
    {
        using var command = new SqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}

public sealed class HotelRepository
{
    public NhanVienInfo? Login(string username, string password)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            SELECT MaNhanVien, TaiKhoan, HoTen, VaiTro, SoDienThoai, MatKhau
            FROM dbo.NhanVien
            WHERE TaiKhoan = @TaiKhoan AND IsActive = 1
            """, connection);
        command.Parameters.AddWithValue("@TaiKhoan", username.Trim());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var user = ReadNhanVien(reader);
        var storedPassword = reader.GetString(5);
        if (!VerifyPassword(password, storedPassword))
        {
            return null;
        }

        reader.Close();
        if (!storedPassword.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
        {
            UpgradePasswordHash(connection, user.MaNhanVien, password);
        }
        return user;
    }

    public NhanVienInfo GetDefaultUser()
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            SELECT TOP 1 MaNhanVien, TaiKhoan, HoTen, VaiTro, SoDienThoai
            FROM dbo.NhanVien
            ORDER BY CASE WHEN VaiTro = N'Quản lý' THEN 0 ELSE 1 END, MaNhanVien
            """, connection);
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadNhanVien(reader) : new NhanVienInfo { MaNhanVien = 1, TaiKhoan = "admin", HoTen = "Quản lý", VaiTro = "Quản lý" };
    }

    public List<KhachHangInfo> GetCustomers(string keyword = "")
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            SELECT MaKhachHang, HoTen, SoDienThoai, CCCD, DiaChi, LoaiKhach
            FROM dbo.KhachHang
            ORDER BY HoTen
            """, connection);

        var result = new List<KhachHangInfo>();
        var trimmedKeyword = keyword.Trim();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var customer = ReadCustomer(reader);
            if (CustomerMatches(customer, trimmedKeyword))
            {
                result.Add(customer);
            }
        }
        return result;
    }

    public int SaveCustomer(KhachHangInfo customer)
    {
        ValidateRequired(customer.HoTen, "Vui lòng nhập họ tên khách hàng.");
        ValidateRequired(customer.SoDienThoai, "Vui lòng nhập số điện thoại khách hàng.");

        using var connection = HotelDatabase.OpenConnection();
        EnsureCustomerUnique(connection, customer);
        using var command = new SqlCommand(customer.MaKhachHang == 0
            ? """
              INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, CCCD, DiaChi, LoaiKhach)
              OUTPUT INSERTED.MaKhachHang
              VALUES (@HoTen, @SoDienThoai, @CCCD, @DiaChi, @LoaiKhach)
              """
            : """
              UPDATE dbo.KhachHang
              SET HoTen = @HoTen, SoDienThoai = @SoDienThoai, CCCD = @CCCD, DiaChi = @DiaChi, LoaiKhach = @LoaiKhach
              WHERE MaKhachHang = @MaKhachHang;
              SELECT @MaKhachHang;
              """, connection);
        command.Parameters.AddWithValue("@MaKhachHang", customer.MaKhachHang);
        command.Parameters.AddWithValue("@HoTen", customer.HoTen.Trim());
        command.Parameters.AddWithValue("@SoDienThoai", EncryptRequired(customer.SoDienThoai));
        command.Parameters.AddWithValue("@CCCD", EncryptNullable(customer.CCCD));
        command.Parameters.AddWithValue("@DiaChi", EncryptNullable(customer.DiaChi));
        command.Parameters.AddWithValue("@LoaiKhach", customer.LoaiKhach);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void DeleteCustomer(int id)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("DELETE FROM dbo.KhachHang WHERE MaKhachHang = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public List<LoaiPhongInfo> GetRoomTypes()
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("SELECT MaLoaiPhong, TenLoaiPhong, GiaPhong FROM dbo.LoaiPhong ORDER BY TenLoaiPhong", connection);
        var result = new List<LoaiPhongInfo>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new LoaiPhongInfo
            {
                MaLoaiPhong = reader.GetInt32(0),
                TenLoaiPhong = reader.GetString(1),
                GiaPhong = reader.GetDecimal(2)
            });
        }
        return result;
    }

    public List<RoomInfo> GetRooms(bool onlyUsable = false)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand($"""
            SELECT p.MaPhong, p.SoPhong, p.MaLoaiPhong, lp.TenLoaiPhong, lp.GiaPhong, p.TrangThai
            FROM dbo.Phong p
            INNER JOIN dbo.LoaiPhong lp ON lp.MaLoaiPhong = p.MaLoaiPhong
            {(onlyUsable ? "WHERE p.TrangThai IN (N'Trống', N'Đã đặt')" : "")}
            ORDER BY p.SoPhong
            """, connection);
        var result = new List<RoomInfo>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(ReadRoom(reader));
        }
        return result;
    }

    public int SaveRoom(RoomInfo room)
    {
        ValidateRequired(room.SoPhong, "Vui lòng nhập số phòng.");
        if (room.MaLoaiPhong <= 0)
        {
            throw new InvalidOperationException("Vui lòng chọn loại phòng.");
        }

        using var connection = HotelDatabase.OpenConnection();
        EnsureRoomCanBeSaved(connection, room);
        using var command = new SqlCommand(room.MaPhong == 0
            ? """
              INSERT INTO dbo.Phong (SoPhong, MaLoaiPhong, TrangThai)
              OUTPUT INSERTED.MaPhong
              VALUES (@SoPhong, @MaLoaiPhong, @TrangThai)
              """
            : """
              UPDATE dbo.Phong
              SET SoPhong = @SoPhong, MaLoaiPhong = @MaLoaiPhong, TrangThai = @TrangThai
              WHERE MaPhong = @MaPhong;
              SELECT @MaPhong;
              """, connection);
        command.Parameters.AddWithValue("@MaPhong", room.MaPhong);
        command.Parameters.AddWithValue("@SoPhong", room.SoPhong.Trim());
        command.Parameters.AddWithValue("@MaLoaiPhong", room.MaLoaiPhong);
        command.Parameters.AddWithValue("@TrangThai", room.TrangThai);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void DeleteRoom(int id)
    {
        using var connection = HotelDatabase.OpenConnection();
        if (RoomHasActiveInvoice(connection, id))
        {
            throw new InvalidOperationException("Không thể xóa phòng đang có hóa đơn chưa thanh toán.");
        }
        if (RoomHasAnyInvoice(connection, id))
        {
            throw new InvalidOperationException("Không thể xóa phòng đã phát sinh hóa đơn.");
        }

        using var command = new SqlCommand("DELETE FROM dbo.Phong WHERE MaPhong = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public List<DichVuInfo> GetServices()
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("SELECT MaDichVu, TenDichVu, DonGia FROM dbo.DichVu ORDER BY MaDichVu", connection);
        var result = new List<DichVuInfo>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new DichVuInfo
            {
                MaDichVu = reader.GetInt32(0),
                TenDichVu = reader.GetString(1),
                DonGia = reader.GetDecimal(2)
            });
        }
        return result;
    }

    public int SaveService(DichVuInfo service)
    {
        ValidateRequired(service.TenDichVu, "Vui lòng nhập tên dịch vụ.");
        if (service.DonGia < 0)
        {
            throw new InvalidOperationException("Đơn giá dịch vụ không được âm.");
        }

        using var connection = HotelDatabase.OpenConnection();
        EnsureServiceUnique(connection, service);
        using var command = new SqlCommand(service.MaDichVu == 0
            ? """
              INSERT INTO dbo.DichVu (TenDichVu, DonGia)
              OUTPUT INSERTED.MaDichVu
              VALUES (@TenDichVu, @DonGia)
              """
            : """
              UPDATE dbo.DichVu
              SET TenDichVu = @TenDichVu, DonGia = @DonGia
              WHERE MaDichVu = @MaDichVu;
              SELECT @MaDichVu;
              """, connection);
        command.Parameters.AddWithValue("@MaDichVu", service.MaDichVu);
        command.Parameters.AddWithValue("@TenDichVu", service.TenDichVu.Trim());
        command.Parameters.AddWithValue("@DonGia", service.DonGia);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void DeleteService(int id)
    {
        using var connection = HotelDatabase.OpenConnection();
        using (var usage = new SqlCommand("SELECT COUNT(*) FROM dbo.ChiTietHoaDon WHERE MaDichVu = @Id", connection))
        {
            usage.Parameters.AddWithValue("@Id", id);
            if (Convert.ToInt32(usage.ExecuteScalar()) > 0)
            {
                throw new InvalidOperationException("Không thể xóa dịch vụ đã phát sinh trong hóa đơn.");
            }
        }

        using var command = new SqlCommand("DELETE FROM dbo.DichVu WHERE MaDichVu = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public string GenerateInvoiceCode()
    {
        var prefix = $"HD{DateTime.Now:yyMMdd}";
        using var connection = HotelDatabase.OpenConnection();
        for (var attempt = 0; attempt < 10; attempt++)
        {
            using var command = new SqlCommand("SELECT NEXT VALUE FOR dbo.HoaDonSeq", connection);
            var next = Convert.ToInt32(command.ExecuteScalar());
            var code = $"{prefix}{next:000000}";
            using var exists = new SqlCommand("SELECT COUNT(*) FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon", connection);
            exists.Parameters.AddWithValue("@MaHoaDon", code);
            if (Convert.ToInt32(exists.ExecuteScalar()) == 0)
            {
                return code;
            }
        }

        throw new InvalidOperationException("Không thể sinh mã hóa đơn duy nhất.");
    }

    public List<InvoiceListRow> GetInvoices(string keyword = "")
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            SELECT hd.MaHoaDon, kh.HoTen, p.SoPhong, kh.SoDienThoai, hd.NgayLap, hd.TrangThai, hd.TongThanhToan
            FROM dbo.HoaDon hd
            INNER JOIN dbo.KhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
            INNER JOIN dbo.Phong p ON p.MaPhong = hd.MaPhong
            ORDER BY hd.NgayLap DESC
            """, connection);

        var result = new List<InvoiceListRow>();
        var trimmedKeyword = keyword.Trim();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var row = new InvoiceListRow
            {
                MaHoaDon = reader.GetString(0),
                KhachHang = reader.GetString(1),
                SoPhong = reader.GetString(2),
                SoDienThoai = DecryptDbString(reader, 3),
                NgayLap = reader.GetDateTime(4),
                TrangThai = reader.GetString(5),
                TongThanhToan = reader.GetDecimal(6)
            };
            if (InvoiceMatches(row, trimmedKeyword))
            {
                result.Add(row);
            }
        }
        return result;
    }

    public InvoiceInfo? GetInvoice(string invoiceId)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            SELECT hd.MaHoaDon, hd.MaKhachHang, hd.MaPhong, hd.MaNhanVien, hd.NgayLap,
                   hd.NgayNhanPhong, hd.NgayTraPhong, hd.SoDem, hd.TienPhong, hd.TienDichVu,
                   hd.PhuThu, hd.GiamGia, hd.VAT, hd.TienVAT, hd.TongThanhToan,
                   hd.TienKhachDua, hd.TienThua, hd.PhuongThucThanhToan, hd.TrangThai,
                   hd.GhiChu, hd.NgayThanhToan,
                   kh.HoTen, kh.SoDienThoai, kh.CCCD,
                   p.SoPhong, lp.TenLoaiPhong, lp.GiaPhong,
                   nv.HoTen
            FROM dbo.HoaDon hd
            INNER JOIN dbo.KhachHang kh ON kh.MaKhachHang = hd.MaKhachHang
            INNER JOIN dbo.Phong p ON p.MaPhong = hd.MaPhong
            INNER JOIN dbo.LoaiPhong lp ON lp.MaLoaiPhong = p.MaLoaiPhong
            INNER JOIN dbo.NhanVien nv ON nv.MaNhanVien = hd.MaNhanVien
            WHERE hd.MaHoaDon = @MaHoaDon
            """, connection);
        command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var invoice = ReadInvoice(reader);
        reader.Close();
        invoice.ChiTiet = GetInvoiceDetails(invoice.MaHoaDon, connection);
        return invoice;
    }

    public List<InvoiceDetailInfo> GetInvoiceDetails(string invoiceId)
    {
        using var connection = HotelDatabase.OpenConnection();
        return GetInvoiceDetails(invoiceId, connection);
    }

    public void SaveInvoice(InvoiceInfo invoice)
    {
        ValidateInvoice(invoice);
        using var connection = HotelDatabase.OpenConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            var exists = InvoiceExists(invoice.MaHoaDon, connection, transaction);
            var existingInvoice = exists ? GetInvoiceSnapshot(invoice.MaHoaDon, connection, transaction) : null;
            if (existingInvoice?.TrangThai == "Đã thanh toán")
            {
                throw new InvalidOperationException("Hóa đơn đã thanh toán không được sửa. Hãy tạo phiếu điều chỉnh hoặc hủy nghiệp vụ riêng nếu cần.");
            }

            EnsureInvoiceRoomIsUsable(invoice.MaPhong, invoice.MaHoaDon, connection, transaction);

            using var command = new SqlCommand(exists ? UpdateInvoiceSql : InsertInvoiceSql, connection, transaction);
            AddInvoiceParameters(command, invoice);
            command.ExecuteNonQuery();

            using (var delete = new SqlCommand("DELETE FROM dbo.ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon", connection, transaction))
            {
                delete.Parameters.AddWithValue("@MaHoaDon", invoice.MaHoaDon);
                delete.ExecuteNonQuery();
            }

            foreach (var detail in invoice.ChiTiet)
            {
                using var detailCommand = new SqlCommand("""
                    INSERT INTO dbo.ChiTietHoaDon (MaHoaDon, MaDichVu, TenDichVu, SoLuong, DonGia, ThanhTien)
                    VALUES (@MaHoaDon, @MaDichVu, @TenDichVu, @SoLuong, @DonGia, @ThanhTien)
                    """, connection, transaction);
                detailCommand.Parameters.AddWithValue("@MaHoaDon", invoice.MaHoaDon);
                detailCommand.Parameters.AddWithValue("@MaDichVu", (object?)detail.MaDichVu ?? DBNull.Value);
                detailCommand.Parameters.AddWithValue("@TenDichVu", detail.TenDichVu);
                detailCommand.Parameters.AddWithValue("@SoLuong", detail.SoLuong);
                detailCommand.Parameters.AddWithValue("@DonGia", detail.DonGia);
                detailCommand.Parameters.AddWithValue("@ThanhTien", detail.ThanhTien);
                detailCommand.ExecuteNonQuery();
            }

            UpdateRoomStatus(invoice.MaPhong, connection, transaction);
            if (existingInvoice is not null && existingInvoice.Value.MaPhong != invoice.MaPhong)
            {
                UpdateRoomStatus(existingInvoice.Value.MaPhong, connection, transaction);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DeleteInvoice(string invoiceId)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            var existingInvoice = GetInvoiceSnapshot(invoiceId, connection, transaction)
                ?? throw new InvalidOperationException("Không tìm thấy hóa đơn cần xóa.");
            if (existingInvoice.TrangThai == "Đã thanh toán")
            {
                throw new InvalidOperationException("Không thể xóa hóa đơn đã thanh toán.");
            }

            using (var payment = new SqlCommand("DELETE FROM dbo.ThanhToan WHERE MaHoaDon = @MaHoaDon", connection, transaction))
            {
                payment.Parameters.AddWithValue("@MaHoaDon", invoiceId);
                payment.ExecuteNonQuery();
            }

            using (var command = new SqlCommand("DELETE FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon", connection, transaction))
            {
                command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
                command.ExecuteNonQuery();
            }

            UpdateRoomStatus(existingInvoice.MaPhong, connection, transaction);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void PayInvoice(string invoiceId, decimal paid, decimal change, string method)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var read = new SqlCommand("""
                SELECT MaPhong, TrangThai, TongThanhToan
                FROM dbo.HoaDon WITH (UPDLOCK, ROWLOCK)
                WHERE MaHoaDon = @MaHoaDon
                """, connection, transaction);
            read.Parameters.AddWithValue("@MaHoaDon", invoiceId);
            using var reader = read.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Không tìm thấy hóa đơn cần thanh toán.");
            }

            var roomId = reader.GetInt32(0);
            var status = reader.GetString(1);
            var total = reader.GetDecimal(2);
            reader.Close();

            if (status == "Đã thanh toán")
            {
                throw new InvalidOperationException("Hóa đơn này đã thanh toán.");
            }
            if (paid < total)
            {
                throw new InvalidOperationException("Số tiền khách đưa chưa đủ.");
            }
            if (PaymentExists(invoiceId, connection, transaction))
            {
                throw new InvalidOperationException("Hóa đơn này đã có phiếu thanh toán.");
            }

            change = paid - total;
            using var command = new SqlCommand("""
                UPDATE dbo.HoaDon
                SET TrangThai = N'Đã thanh toán',
                    TienKhachDua = @TienKhachDua,
                    TienThua = @TienThua,
                    PhuongThucThanhToan = @PhuongThuc,
                    NgayThanhToan = SYSDATETIME()
                WHERE MaHoaDon = @MaHoaDon
                  AND TrangThai <> N'Đã thanh toán'
                """, connection, transaction);
            command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
            command.Parameters.AddWithValue("@TienKhachDua", paid);
            command.Parameters.AddWithValue("@TienThua", change);
            command.Parameters.AddWithValue("@PhuongThuc", method);
            if (command.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException("Không thể cập nhật trạng thái thanh toán.");
            }

            using var payment = new SqlCommand("""
                INSERT INTO dbo.ThanhToan (MaHoaDon, NgayThanhToan, SoTien, TienKhachDua, TienThua, PhuongThuc)
                SELECT MaHoaDon, SYSDATETIME(), TongThanhToan, @TienKhachDua, @TienThua, @PhuongThuc
                FROM dbo.HoaDon
                WHERE MaHoaDon = @MaHoaDon
                """, connection, transaction);
            payment.Parameters.AddWithValue("@MaHoaDon", invoiceId);
            payment.Parameters.AddWithValue("@TienKhachDua", paid);
            payment.Parameters.AddWithValue("@TienThua", change);
            payment.Parameters.AddWithValue("@PhuongThuc", method);
            payment.ExecuteNonQuery();

            UpdateRoomStatus(roomId, connection, transaction);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public ReportSummaryInfo GetReport(DateTime from, DateTime to)
    {
        using var connection = HotelDatabase.OpenConnection();
        var report = new ReportSummaryInfo();

        using (var command = new SqlCommand("""
            SELECT
                ISNULL(SUM(CASE WHEN TrangThai = N'Đã thanh toán' THEN TongThanhToan ELSE 0 END), 0),
                SUM(CASE WHEN TrangThai = N'Đã thanh toán' THEN 1 ELSE 0 END),
                SUM(CASE WHEN TrangThai = N'Chưa thanh toán' THEN 1 ELSE 0 END)
            FROM dbo.HoaDon
            WHERE NgayLap >= @From AND NgayLap < DATEADD(DAY, 1, @To)
            """, connection))
        {
            command.Parameters.AddWithValue("@From", from.Date);
            command.Parameters.AddWithValue("@To", to.Date);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                report.DoanhThu = reader.GetDecimal(0);
                report.SoHoaDonDaThanhToan = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                report.SoHoaDonChuaThanhToan = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
            }
        }

        report.DichVuDungNhieuNhat = ExecuteScalarString(connection, """
            SELECT TOP 1 ct.TenDichVu
            FROM dbo.ChiTietHoaDon ct
            INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
            WHERE ct.MaDichVu IS NOT NULL
              AND hd.TrangThai = N'Đã thanh toán'
              AND hd.NgayLap >= @From AND hd.NgayLap < DATEADD(DAY, 1, @To)
            GROUP BY ct.TenDichVu
            ORDER BY SUM(ct.SoLuong) DESC
            """, from, to);

        report.PhongDoanhThuCaoNhat = ExecuteScalarString(connection, """
            SELECT TOP 1 p.SoPhong
            FROM dbo.HoaDon hd
            INNER JOIN dbo.Phong p ON p.MaPhong = hd.MaPhong
            WHERE hd.TrangThai = N'Đã thanh toán'
              AND hd.NgayLap >= @From AND hd.NgayLap < DATEADD(DAY, 1, @To)
            GROUP BY p.SoPhong
            ORDER BY SUM(hd.TongThanhToan) DESC
            """, from, to);

        return report;
    }

    public HotelSettingsInfo GetSettings()
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("SELECT TenKhachSan, DiaChi, SoDienThoai, LogoPath, VATMacDinh FROM dbo.CaiDat WHERE Id = 1", connection);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return new HotelSettingsInfo();
        }

        return new HotelSettingsInfo
        {
            TenKhachSan = reader.GetString(0),
            DiaChi = reader.GetString(1),
            SoDienThoai = reader.GetString(2),
            LogoPath = reader.IsDBNull(3) ? "" : reader.GetString(3),
            VATMacDinh = reader.GetDecimal(4)
        };
    }

    public void SaveSettings(HotelSettingsInfo settings)
    {
        using var connection = HotelDatabase.OpenConnection();
        using var command = new SqlCommand("""
            UPDATE dbo.CaiDat
            SET TenKhachSan = @TenKhachSan,
                DiaChi = @DiaChi,
                SoDienThoai = @SoDienThoai,
                LogoPath = @LogoPath,
                VATMacDinh = @VATMacDinh
            WHERE Id = 1
            """, connection);
        command.Parameters.AddWithValue("@TenKhachSan", settings.TenKhachSan);
        command.Parameters.AddWithValue("@DiaChi", settings.DiaChi);
        command.Parameters.AddWithValue("@SoDienThoai", settings.SoDienThoai);
        command.Parameters.AddWithValue("@LogoPath", settings.LogoPath);
        command.Parameters.AddWithValue("@VATMacDinh", settings.VATMacDinh);
        command.ExecuteNonQuery();
    }

    private static List<InvoiceDetailInfo> GetInvoiceDetails(string invoiceId, SqlConnection connection)
    {
        using var command = new SqlCommand("""
            SELECT MaChiTiet, MaHoaDon, MaDichVu, TenDichVu, SoLuong, DonGia
            FROM dbo.ChiTietHoaDon
            WHERE MaHoaDon = @MaHoaDon
            ORDER BY MaChiTiet
            """, connection);
        command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
        var result = new List<InvoiceDetailInfo>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new InvoiceDetailInfo
            {
                MaChiTiet = reader.GetInt32(0),
                MaHoaDon = reader.GetString(1),
                MaDichVu = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                TenDichVu = reader.GetString(3),
                SoLuong = reader.GetInt32(4),
                DonGia = reader.GetDecimal(5)
            });
        }
        return result;
    }

    private static bool InvoiceExists(string invoiceId, SqlConnection connection, SqlTransaction transaction)
    {
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon", connection, transaction);
        command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static (int MaPhong, string TrangThai)? GetInvoiceSnapshot(string invoiceId, SqlConnection connection, SqlTransaction transaction)
    {
        using var command = new SqlCommand("SELECT MaPhong, TrangThai FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon", connection, transaction);
        command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return (reader.GetInt32(0), reader.GetString(1));
    }

    private static void EnsureInvoiceRoomIsUsable(int roomId, string currentInvoiceId, SqlConnection connection, SqlTransaction transaction)
    {
        using (var room = new SqlCommand("SELECT TrangThai FROM dbo.Phong WHERE MaPhong = @MaPhong", connection, transaction))
        {
            room.Parameters.AddWithValue("@MaPhong", roomId);
            var status = room.ExecuteScalar()?.ToString();
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new InvalidOperationException("Không tìm thấy phòng đã chọn.");
            }
            if (status == "Bảo trì")
            {
                throw new InvalidOperationException("Không thể lập hóa đơn cho phòng đang bảo trì.");
            }
        }

        using var active = new SqlCommand("""
            SELECT COUNT(*)
            FROM dbo.HoaDon
            WHERE MaPhong = @MaPhong
              AND TrangThai <> N'Đã thanh toán'
              AND MaHoaDon <> @MaHoaDon
            """, connection, transaction);
        active.Parameters.AddWithValue("@MaPhong", roomId);
        active.Parameters.AddWithValue("@MaHoaDon", currentInvoiceId);
        if (Convert.ToInt32(active.ExecuteScalar()) > 0)
        {
            throw new InvalidOperationException("Phòng đã có hóa đơn chưa thanh toán.");
        }
    }

    private static bool PaymentExists(string invoiceId, SqlConnection connection, SqlTransaction transaction)
    {
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.ThanhToan WHERE MaHoaDon = @MaHoaDon", connection, transaction);
        command.Parameters.AddWithValue("@MaHoaDon", invoiceId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void UpdateRoomStatus(int roomId, SqlConnection connection, SqlTransaction transaction)
    {
        using var command = new SqlCommand("""
            UPDATE dbo.Phong
            SET TrangThai = CASE
                WHEN EXISTS (
                    SELECT 1
                    FROM dbo.HoaDon
                    WHERE MaPhong = @MaPhong
                      AND TrangThai <> N'Đã thanh toán'
                ) THEN N'Đang sử dụng'
                WHEN TrangThai = N'Bảo trì' THEN N'Bảo trì'
                ELSE N'Trống'
            END
            WHERE MaPhong = @MaPhong
            """, connection, transaction);
        command.Parameters.AddWithValue("@MaPhong", roomId);
        command.ExecuteNonQuery();
    }

    private static void EnsureCustomerUnique(SqlConnection connection, KhachHangInfo customer)
    {
        using var command = new SqlCommand("""
            SELECT MaKhachHang, SoDienThoai, CCCD
            FROM dbo.KhachHang
            WHERE MaKhachHang <> @MaKhachHang
            """, connection);
        command.Parameters.AddWithValue("@MaKhachHang", customer.MaKhachHang);

        var newPhone = customer.SoDienThoai.Trim();
        var newIdentity = customer.CCCD.Trim();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var existingPhone = DecryptDbString(reader, 1);
            if (existingPhone.Equals(newPhone, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("So dien thoai khach hang da ton tai.");
            }

            if (newIdentity.Length == 0)
            {
                continue;
            }

            var existingIdentity = DecryptDbString(reader, 2);
            if (existingIdentity.Equals(newIdentity, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("CCCD/CMND cua khach hang da ton tai.");
            }
        }
    }


    private static void EnsureServiceUnique(SqlConnection connection, DichVuInfo service)
    {
        using var command = new SqlCommand("""
            SELECT COUNT(*)
            FROM dbo.DichVu
            WHERE TenDichVu = @TenDichVu
              AND MaDichVu <> @MaDichVu
            """, connection);
        command.Parameters.AddWithValue("@TenDichVu", service.TenDichVu.Trim());
        command.Parameters.AddWithValue("@MaDichVu", service.MaDichVu);
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
        {
            throw new InvalidOperationException("Tên dịch vụ đã tồn tại.");
        }
    }

    private static void EnsureRoomCanBeSaved(SqlConnection connection, RoomInfo room)
    {
        using (var duplicate = new SqlCommand("""
            SELECT COUNT(*)
            FROM dbo.Phong
            WHERE SoPhong = @SoPhong
              AND MaPhong <> @MaPhong
            """, connection))
        {
            duplicate.Parameters.AddWithValue("@SoPhong", room.SoPhong.Trim());
            duplicate.Parameters.AddWithValue("@MaPhong", room.MaPhong);
            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                throw new InvalidOperationException("Số phòng đã tồn tại.");
            }
        }

        if (room.MaPhong > 0 && RoomHasActiveInvoice(connection, room.MaPhong) && room.TrangThai != "Đang sử dụng")
        {
            throw new InvalidOperationException("Không thể đổi trạng thái phòng đang có hóa đơn chưa thanh toán.");
        }
    }

    private static bool RoomHasActiveInvoice(SqlConnection connection, int roomId)
    {
        using var command = new SqlCommand("""
            SELECT COUNT(*)
            FROM dbo.HoaDon
            WHERE MaPhong = @MaPhong
              AND TrangThai <> N'Đã thanh toán'
            """, connection);
        command.Parameters.AddWithValue("@MaPhong", roomId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static bool RoomHasAnyInvoice(SqlConnection connection, int roomId)
    {
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.HoaDon WHERE MaPhong = @MaPhong", connection);
        command.Parameters.AddWithValue("@MaPhong", roomId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void AddInvoiceParameters(SqlCommand command, InvoiceInfo invoice)
    {
        command.Parameters.AddWithValue("@MaHoaDon", invoice.MaHoaDon);
        command.Parameters.AddWithValue("@MaKhachHang", invoice.MaKhachHang);
        command.Parameters.AddWithValue("@MaPhong", invoice.MaPhong);
        command.Parameters.AddWithValue("@MaNhanVien", invoice.MaNhanVien);
        command.Parameters.AddWithValue("@NgayLap", invoice.NgayLap);
        command.Parameters.AddWithValue("@NgayNhanPhong", invoice.NgayNhanPhong);
        command.Parameters.AddWithValue("@NgayTraPhong", invoice.NgayTraPhong);
        command.Parameters.AddWithValue("@SoDem", invoice.SoDem);
        command.Parameters.AddWithValue("@TienPhong", invoice.TienPhong);
        command.Parameters.AddWithValue("@TienDichVu", invoice.TienDichVu);
        command.Parameters.AddWithValue("@PhuThu", invoice.PhuThu);
        command.Parameters.AddWithValue("@GiamGia", invoice.GiamGia);
        command.Parameters.AddWithValue("@VAT", invoice.VAT);
        command.Parameters.AddWithValue("@TienVAT", invoice.TienVAT);
        command.Parameters.AddWithValue("@TongThanhToan", invoice.TongThanhToan);
        command.Parameters.AddWithValue("@TienKhachDua", invoice.TienKhachDua);
        command.Parameters.AddWithValue("@TienThua", invoice.TienThua);
        command.Parameters.AddWithValue("@PhuongThucThanhToan", invoice.PhuongThucThanhToan);
        command.Parameters.AddWithValue("@TrangThai", invoice.TrangThai);
        command.Parameters.AddWithValue("@GhiChu", NullIfWhite(invoice.GhiChu));
        command.Parameters.AddWithValue("@NgayThanhToan", (object?)invoice.NgayThanhToan ?? DBNull.Value);
    }

    private static void ValidateInvoice(InvoiceInfo invoice)
    {
        ValidateRequired(invoice.MaHoaDon, "Mã hóa đơn không hợp lệ.");
        if (invoice.MaKhachHang <= 0)
        {
            throw new InvalidOperationException("Không được để trống khách hàng.");
        }
        if (invoice.MaPhong <= 0)
        {
            throw new InvalidOperationException("Không được để trống số phòng.");
        }
        if (invoice.NgayTraPhong < invoice.NgayNhanPhong)
        {
            throw new InvalidOperationException("Ngày trả phòng phải lớn hơn hoặc bằng ngày nhận phòng.");
        }
        if (invoice.SoDem < 1)
        {
            throw new InvalidOperationException("Số đêm phải lớn hơn hoặc bằng 1.");
        }
        if (invoice.TienPhong < 0 || invoice.TienDichVu < 0 || invoice.PhuThu < 0 ||
            invoice.GiamGia < 0 || invoice.TienVAT < 0 || invoice.TongThanhToan < 0 ||
            invoice.TienKhachDua < 0 || invoice.TienThua < 0)
        {
            throw new InvalidOperationException("Các giá trị tiền không được âm.");
        }
        if (invoice.VAT < 0 || invoice.VAT > 100)
        {
            throw new InvalidOperationException("VAT phải nằm trong khoảng 0 đến 100%.");
        }
        if (invoice.ChiTiet.Count == 0)
        {
            throw new InvalidOperationException("Hóa đơn phải có dòng tiền phòng.");
        }

        var roomLineCount = invoice.ChiTiet.Count(detail => detail.MaDichVu is null || detail.TenDichVu.Equals("Tiền phòng", StringComparison.OrdinalIgnoreCase));
        if (roomLineCount != 1)
        {
            throw new InvalidOperationException("Hóa đơn phải có đúng một dòng tiền phòng.");
        }

        foreach (var detail in invoice.ChiTiet)
        {
            ValidateRequired(detail.TenDichVu, "Tên dịch vụ không hợp lệ.");
            if (detail.SoLuong <= 0)
            {
                throw new InvalidOperationException("Số lượng dịch vụ phải lớn hơn 0.");
            }
            if (detail.DonGia < 0 || detail.ThanhTien < 0)
            {
                throw new InvalidOperationException("Đơn giá và thành tiền dịch vụ không được âm.");
            }
        }
    }

    private static void ValidateRequired(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(message);
        }
    }

    private static bool CustomerMatches(KhachHangInfo customer, string keyword)
    {
        return keyword.Length == 0 ||
               ContainsKeyword(customer.HoTen, keyword) ||
               ContainsKeyword(customer.SoDienThoai, keyword) ||
               ContainsKeyword(customer.CCCD, keyword);
    }

    private static bool InvoiceMatches(InvoiceListRow invoice, string keyword)
    {
        return keyword.Length == 0 ||
               ContainsKeyword(invoice.MaHoaDon, keyword) ||
               ContainsKeyword(invoice.KhachHang, keyword) ||
               ContainsKeyword(invoice.SoPhong, keyword) ||
               ContainsKeyword(invoice.SoDienThoai, keyword);
    }

    private static bool ContainsKeyword(string value, string keyword)
    {
        return value.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    private static object NullIfWhite(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
    }

    private static string DecryptDbString(SqlDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? "" : SensitiveDataProtector.Decrypt(reader.GetString(ordinal));
    }

    private static string EncryptRequired(string value)
    {
        return SensitiveDataProtector.Encrypt(value.Trim());
    }

    private static object EncryptNullable(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? DBNull.Value
            : SensitiveDataProtector.Encrypt(value.Trim());
    }

    private static bool VerifyPassword(string password, string storedPassword)
    {
        if (storedPassword.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
        {
            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(storedPassword),
                Encoding.UTF8.GetBytes(HashPassword(password)));
        }

        return storedPassword == password;
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        var builder = new StringBuilder("sha256:");
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return builder.ToString();
    }

    private static void UpgradePasswordHash(SqlConnection connection, int employeeId, string password)
    {
        using var command = new SqlCommand("UPDATE dbo.NhanVien SET MatKhau = @MatKhau WHERE MaNhanVien = @MaNhanVien", connection);
        command.Parameters.AddWithValue("@MaNhanVien", employeeId);
        command.Parameters.AddWithValue("@MatKhau", HashPassword(password));
        command.ExecuteNonQuery();
    }

    private static string ExecuteScalarString(SqlConnection connection, string sql, DateTime? from = null, DateTime? to = null)
    {
        using var command = new SqlCommand(sql, connection);
        if (from.HasValue)
        {
            command.Parameters.AddWithValue("@From", from.Value.Date);
        }
        if (to.HasValue)
        {
            command.Parameters.AddWithValue("@To", to.Value.Date);
        }
        return command.ExecuteScalar()?.ToString() ?? "";
    }

    private static NhanVienInfo ReadNhanVien(SqlDataReader reader)
    {
        return new NhanVienInfo
        {
            MaNhanVien = reader.GetInt32(0),
            TaiKhoan = reader.GetString(1),
            HoTen = reader.GetString(2),
            VaiTro = reader.GetString(3),
            SoDienThoai = DecryptDbString(reader, 4)
        };
    }

    private static KhachHangInfo ReadCustomer(SqlDataReader reader)
    {
        return new KhachHangInfo
        {
            MaKhachHang = reader.GetInt32(0),
            HoTen = reader.GetString(1),
            SoDienThoai = DecryptDbString(reader, 2),
            CCCD = DecryptDbString(reader, 3),
            DiaChi = DecryptDbString(reader, 4),
            LoaiKhach = reader.GetString(5)
        };
    }

    private static RoomInfo ReadRoom(SqlDataReader reader)
    {
        return new RoomInfo
        {
            MaPhong = reader.GetInt32(0),
            SoPhong = reader.GetString(1),
            MaLoaiPhong = reader.GetInt32(2),
            TenLoaiPhong = reader.GetString(3),
            GiaPhong = reader.GetDecimal(4),
            TrangThai = reader.GetString(5)
        };
    }

    private static InvoiceInfo ReadInvoice(SqlDataReader reader)
    {
        return new InvoiceInfo
        {
            MaHoaDon = reader.GetString(0),
            MaKhachHang = reader.GetInt32(1),
            MaPhong = reader.GetInt32(2),
            MaNhanVien = reader.GetInt32(3),
            NgayLap = reader.GetDateTime(4),
            NgayNhanPhong = reader.GetDateTime(5),
            NgayTraPhong = reader.GetDateTime(6),
            SoDem = reader.GetInt32(7),
            TienPhong = reader.GetDecimal(8),
            TienDichVu = reader.GetDecimal(9),
            PhuThu = reader.GetDecimal(10),
            GiamGia = reader.GetDecimal(11),
            VAT = reader.GetDecimal(12),
            TienVAT = reader.GetDecimal(13),
            TongThanhToan = reader.GetDecimal(14),
            TienKhachDua = reader.GetDecimal(15),
            TienThua = reader.GetDecimal(16),
            PhuongThucThanhToan = reader.GetString(17),
            TrangThai = reader.GetString(18),
            GhiChu = reader.IsDBNull(19) ? "" : reader.GetString(19),
            NgayThanhToan = reader.IsDBNull(20) ? null : reader.GetDateTime(20),
            TenKhachHang = reader.GetString(21),
            SoDienThoai = DecryptDbString(reader, 22),
            CCCD = DecryptDbString(reader, 23),
            SoPhong = reader.GetString(24),
            LoaiPhong = reader.GetString(25),
            GiaPhong = reader.GetDecimal(26),
            TenNhanVien = reader.GetString(27)
        };
    }

    private const string InsertInvoiceSql = """
        INSERT INTO dbo.HoaDon
        (MaHoaDon, MaKhachHang, MaPhong, MaNhanVien, NgayLap, NgayNhanPhong, NgayTraPhong, SoDem,
         TienPhong, TienDichVu, PhuThu, GiamGia, VAT, TienVAT, TongThanhToan, TienKhachDua, TienThua,
         PhuongThucThanhToan, TrangThai, GhiChu, NgayThanhToan)
        VALUES
        (@MaHoaDon, @MaKhachHang, @MaPhong, @MaNhanVien, @NgayLap, @NgayNhanPhong, @NgayTraPhong, @SoDem,
         @TienPhong, @TienDichVu, @PhuThu, @GiamGia, @VAT, @TienVAT, @TongThanhToan, @TienKhachDua, @TienThua,
         @PhuongThucThanhToan, @TrangThai, @GhiChu, @NgayThanhToan)
        """;

    private const string UpdateInvoiceSql = """
        UPDATE dbo.HoaDon
        SET MaKhachHang = @MaKhachHang,
            MaPhong = @MaPhong,
            MaNhanVien = @MaNhanVien,
            NgayLap = @NgayLap,
            NgayNhanPhong = @NgayNhanPhong,
            NgayTraPhong = @NgayTraPhong,
            SoDem = @SoDem,
            TienPhong = @TienPhong,
            TienDichVu = @TienDichVu,
            PhuThu = @PhuThu,
            GiamGia = @GiamGia,
            VAT = @VAT,
            TienVAT = @TienVAT,
            TongThanhToan = @TongThanhToan,
            TienKhachDua = @TienKhachDua,
            TienThua = @TienThua,
            PhuongThucThanhToan = @PhuongThucThanhToan,
            TrangThai = @TrangThai,
            GhiChu = @GhiChu,
            NgayThanhToan = @NgayThanhToan
        WHERE MaHoaDon = @MaHoaDon
        """;
}
