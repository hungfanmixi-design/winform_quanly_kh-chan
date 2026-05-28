IF DB_ID(N'HotelInvoiceDb') IS NULL
BEGIN
    CREATE DATABASE HotelInvoiceDb;
END
GO

USE HotelInvoiceDb;
GO

CREATE TABLE NhanVien
(
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoan NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTen NVARCHAR(150) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL,
    SoDienThoai NVARCHAR(512) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN (N'Quản lý', N'Nhân viên', N'Lao công'))
);

CREATE TABLE KhachHang
(
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(150) NOT NULL,
    SoDienThoai NVARCHAR(512) NOT NULL,
    CCCD NVARCHAR(512) NULL,
    DiaChi NVARCHAR(2048) NULL,
    LoaiKhach NVARCHAR(30) NOT NULL DEFAULT N'Thường',
    CONSTRAINT CK_KhachHang_LoaiKhach CHECK (LoaiKhach IN (N'Thường', N'VIP'))
);

CREATE UNIQUE INDEX UX_KhachHang_SoDienThoai ON KhachHang(SoDienThoai);
CREATE UNIQUE INDEX UX_KhachHang_CCCD ON KhachHang(CCCD) WHERE CCCD IS NOT NULL;

CREATE TABLE LoaiPhong
(
    MaLoaiPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiPhong NVARCHAR(100) NOT NULL,
    GiaPhong DECIMAL(18,2) NOT NULL,
    CONSTRAINT CK_LoaiPhong_GiaPhong CHECK (GiaPhong >= 0)
);

CREATE TABLE Phong
(
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    SoPhong NVARCHAR(20) NOT NULL UNIQUE,
    MaLoaiPhong INT NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trống',
    CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang sử dụng', N'Đã đặt', N'Bảo trì')),
    CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY (MaLoaiPhong) REFERENCES LoaiPhong(MaLoaiPhong)
);

CREATE TABLE DichVu
(
    MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(150) NOT NULL UNIQUE,
    DonGia DECIMAL(18,2) NOT NULL,
    CONSTRAINT CK_DichVu_DonGia CHECK (DonGia >= 0)
);

CREATE TABLE HoaDon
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
    CONSTRAINT CK_HoaDon_Ngay CHECK (NgayTraPhong >= NgayNhanPhong),
    CONSTRAINT CK_HoaDon_SoDem CHECK (SoDem >= 1),
    CONSTRAINT CK_HoaDon_Tien CHECK (
        TienPhong >= 0 AND TienDichVu >= 0 AND PhuThu >= 0 AND GiamGia >= 0
        AND VAT >= 0 AND VAT <= 100 AND TienVAT >= 0 AND TongThanhToan >= 0
        AND TienKhachDua >= 0 AND TienThua >= 0
    ),
    CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán')),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_Phong FOREIGN KEY (MaPhong) REFERENCES Phong(MaPhong),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE SEQUENCE HoaDonSeq AS INT START WITH 1 INCREMENT BY 1;

CREATE TABLE ChiTietHoaDon
(
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon NVARCHAR(30) NOT NULL,
    MaDichVu INT NULL,
    TenDichVu NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    CONSTRAINT CK_ChiTietHoaDon_Tien CHECK (SoLuong > 0 AND DonGia >= 0 AND ThanhTien >= 0),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTietHoaDon_DichVu FOREIGN KEY (MaDichVu) REFERENCES DichVu(MaDichVu)
);

CREATE TABLE ThanhToan
(
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon NVARCHAR(30) NOT NULL UNIQUE,
    NgayThanhToan DATETIME2 NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL,
    TienKhachDua DECIMAL(18,2) NOT NULL,
    TienThua DECIMAL(18,2) NOT NULL,
    PhuongThuc NVARCHAR(50) NOT NULL,
    CONSTRAINT CK_ThanhToan_Tien CHECK (SoTien >= 0 AND TienKhachDua >= 0 AND TienThua >= 0),
    CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon)
);

CREATE TABLE CaiDat
(
    Id INT NOT NULL PRIMARY KEY DEFAULT 1,
    TenKhachSan NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    SoDienThoai NVARCHAR(30) NOT NULL,
    LogoPath NVARCHAR(500) NULL,
    VATMacDinh DECIMAL(5,2) NOT NULL DEFAULT 10,
    CONSTRAINT CK_CaiDat_Id CHECK (Id = 1),
    CONSTRAINT CK_CaiDat_VAT CHECK (VATMacDinh >= 0 AND VATMacDinh <= 100)
);

INSERT INTO NhanVien (TaiKhoan, MatKhau, HoTen, VaiTro, SoDienThoai)
VALUES
(N'admin', N'sha256:8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Bảo Duy', N'Quản lý', N'0922222222'),
(N'nv', N'sha256:8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Mai', N'Nhân viên', N'0933333333');

INSERT INTO LoaiPhong (TenLoaiPhong, GiaPhong)
VALUES
(N'Standard', 650000),
(N'Superior', 850000),
(N'Deluxe Ocean View', 1200000),
(N'Family Suite', 1800000),
(N'Presidential Suite', 3500000);

INSERT INTO Phong (SoPhong, MaLoaiPhong, TrangThai)
SELECT N'101', MaLoaiPhong, N'Trống' FROM LoaiPhong WHERE TenLoaiPhong = N'Standard'
UNION ALL SELECT N'102', MaLoaiPhong, N'Trống' FROM LoaiPhong WHERE TenLoaiPhong = N'Standard'
UNION ALL SELECT N'201', MaLoaiPhong, N'Trống' FROM LoaiPhong WHERE TenLoaiPhong = N'Superior'
UNION ALL SELECT N'301', MaLoaiPhong, N'Trống' FROM LoaiPhong WHERE TenLoaiPhong = N'Deluxe Ocean View'
UNION ALL SELECT N'1208', MaLoaiPhong, N'Trống' FROM LoaiPhong WHERE TenLoaiPhong = N'Deluxe Ocean View'
UNION ALL SELECT N'1501', MaLoaiPhong, N'Bảo trì' FROM LoaiPhong WHERE TenLoaiPhong = N'Family Suite';

INSERT INTO KhachHang (HoTen, SoDienThoai, CCCD, DiaChi, LoaiKhach)
VALUES
(N'Nguyễn Minh Anh', N'0901234567', N'079201234567', N'Quận 1, TP.HCM', N'VIP'),
(N'Lê Hoàng Nam', N'0912345678', N'0757788991', N'Hải Châu, Đà Nẵng', N'Thường'),
(N'Phạm Thu Hà', N'0988123456', N'012345678', N'Cầu Giấy, Hà Nội', N'Thường');

INSERT INTO DichVu (TenDichVu, DonGia)
VALUES
(N'Tiền phòng', 0),
(N'Minibar', 80000),
(N'Giặt ủi', 120000),
(N'Ăn sáng', 120000),
(N'Phụ thu trả phòng muộn', 150000);

INSERT INTO CaiDat (Id, TenKhachSan, DiaChi, SoDienThoai, LogoPath, VATMacDinh)
VALUES (1, N'ARULA Hotel', N'12 Trần Phú, Nha Trang', N'0258 000 000', N'', 10);
