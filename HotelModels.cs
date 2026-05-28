namespace HotelManager;

public static class AppSession
{
    public static NhanVienInfo? CurrentUser { get; set; }
    public static bool IsManager => CurrentUser?.VaiTro.Equals("Quản lý", StringComparison.OrdinalIgnoreCase) == true;
}

public sealed class NhanVienInfo
{
    public int MaNhanVien { get; set; }
    public string TaiKhoan { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string VaiTro { get; set; } = "Nhân viên";
    public string SoDienThoai { get; set; } = "";

    public override string ToString() => HoTen;
}

public sealed class KhachHangInfo
{
    public int MaKhachHang { get; set; }
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string CCCD { get; set; } = "";
    public string DiaChi { get; set; } = "";
    public string LoaiKhach { get; set; } = "Thường";

    public override string ToString() => HoTen;
}

public sealed class LoaiPhongInfo
{
    public int MaLoaiPhong { get; set; }
    public string TenLoaiPhong { get; set; } = "";
    public decimal GiaPhong { get; set; }

    public override string ToString() => TenLoaiPhong;
}

public sealed class RoomInfo
{
    public int MaPhong { get; set; }
    public string SoPhong { get; set; } = "";
    public int MaLoaiPhong { get; set; }
    public string TenLoaiPhong { get; set; } = "";
    public decimal GiaPhong { get; set; }
    public string TrangThai { get; set; } = "Trống";

    public override string ToString() => SoPhong;
}

public sealed class DichVuInfo
{
    public int MaDichVu { get; set; }
    public string TenDichVu { get; set; } = "";
    public decimal DonGia { get; set; }

    public override string ToString() => TenDichVu;
}

public sealed class InvoiceDetailInfo
{
    public int STT { get; set; }
    public int MaChiTiet { get; set; }
    public string MaHoaDon { get; set; } = "";
    public int? MaDichVu { get; set; }
    public string TenDichVu { get; set; } = "";
    public int SoLuong { get; set; } = 1;
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;

    public InvoiceDetailInfo Clone()
    {
        return new InvoiceDetailInfo
        {
            STT = STT,
            MaChiTiet = MaChiTiet,
            MaHoaDon = MaHoaDon,
            MaDichVu = MaDichVu,
            TenDichVu = TenDichVu,
            SoLuong = SoLuong,
            DonGia = DonGia
        };
    }
}

public sealed class InvoiceInfo
{
    public string MaHoaDon { get; set; } = "";
    public int MaKhachHang { get; set; }
    public int MaPhong { get; set; }
    public int MaNhanVien { get; set; }
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public DateTime NgayNhanPhong { get; set; } = DateTime.Today.AddHours(14);
    public DateTime NgayTraPhong { get; set; } = DateTime.Today.AddDays(1).AddHours(12);
    public int SoDem { get; set; } = 1;
    public decimal TienPhong { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal PhuThu { get; set; }
    public decimal GiamGia { get; set; }
    public decimal VAT { get; set; } = 10;
    public decimal TienVAT { get; set; }
    public decimal TongThanhToan { get; set; }
    public decimal TienKhachDua { get; set; }
    public decimal TienThua { get; set; }
    public string PhuongThucThanhToan { get; set; } = "Tiền mặt";
    public string TrangThai { get; set; } = "Chưa thanh toán";
    public string GhiChu { get; set; } = "";
    public DateTime? NgayThanhToan { get; set; }

    public string TenKhachHang { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string CCCD { get; set; } = "";
    public string SoPhong { get; set; } = "";
    public string LoaiPhong { get; set; } = "";
    public decimal GiaPhong { get; set; }
    public string TenNhanVien { get; set; } = "";
    public List<InvoiceDetailInfo> ChiTiet { get; set; } = new();
}

public sealed class HotelSettingsInfo
{
    public string TenKhachSan { get; set; } = "ARULA Hotel";
    public string DiaChi { get; set; } = "12 Trần Phú, Nha Trang";
    public string SoDienThoai { get; set; } = "0258 000 000";
    public string LogoPath { get; set; } = "";
    public decimal VATMacDinh { get; set; } = 10;
}

public sealed class ThanhToanInfo
{
    public int MaThanhToan { get; set; }
    public string MaHoaDon { get; set; } = "";
    public DateTime NgayThanhToan { get; set; }
    public decimal SoTien { get; set; }
    public decimal TienKhachDua { get; set; }
    public decimal TienThua { get; set; }
    public string PhuongThuc { get; set; } = "Tiền mặt";
}

public sealed class InvoiceListRow
{
    public string MaHoaDon { get; set; } = "";
    public string KhachHang { get; set; } = "";
    public string SoPhong { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public DateTime NgayLap { get; set; }
    public string TrangThai { get; set; } = "";
    public decimal TongThanhToan { get; set; }
}

public sealed class ReportSummaryInfo
{
    public decimal DoanhThu { get; set; }
    public int SoHoaDonDaThanhToan { get; set; }
    public int SoHoaDonChuaThanhToan { get; set; }
    public string DichVuDungNhieuNhat { get; set; } = "";
    public string PhongDoanhThuCaoNhat { get; set; } = "";
}
