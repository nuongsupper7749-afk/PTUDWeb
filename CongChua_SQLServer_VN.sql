IF DB_ID(N'CongChua') IS NULL EXEC(N'CREATE DATABASE [CongChua]');
GO
USE [CongChua];
GO
SET XACT_ABORT ON;
BEGIN TRY
BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM sys.tables WHERE name IN (
    N'ToaNha', N'TinNhanLienHe', N'PhongBan', N'CaiDatKhachSan', N'TinTuc', N'UuDai',
    N'Quyen', N'DonNhaHang', N'DanhGia', N'VaiTro', N'LoaiPhong', N'DichVu',
    N'NhaCungCap', N'NguoiDung', N'Tang', N'NhanVien', N'VaiTroQuyen', N'KhoVatTu',
    N'KhachHang', N'NguoiDungVaiTro', N'Phong', N'DatPhong', N'CongViecBuongPhong',
    N'YeuCauBaoTri', N'DemDatPhong', N'ChiTietDatPhong', N'HoaDon', N'ThanhToan',
    N'GiaoDichThanhToan', N'PhienTroChuyen', N'TinNhanTroChuyen'
)) THROW 50001, N'Database da ton tai bang du lieu. Vui long dung database trong.', 1;

CREATE TABLE [dbo].[ToaNha] (
    [MaToaNha] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_ToaNha] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenToaNha] NVARCHAR(MAX) NOT NULL,
    [TongSoTang] INT NOT NULL,
    [TenQuanLy] NVARCHAR(MAX) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL
);

CREATE TABLE [dbo].[TinNhanLienHe] (
    [MaTinNhan] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_TinNhanLienHe] PRIMARY KEY,
    [HoTen] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(450) NOT NULL,
    [SoDienThoai] NVARCHAR(MAX) NULL,
    [TieuDe] NVARCHAR(MAX) NOT NULL,
    [NoiDung] NVARCHAR(MAX) NOT NULL,
    [DaDoc] BIT NOT NULL,
    [NgayTao] DATETIME2(7) NOT NULL
);

CREATE TABLE [dbo].[PhongBan] (
    [MaPhongBan] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_PhongBan] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenPhongBan] NVARCHAR(MAX) NOT NULL,
    [TruongPhong] NVARCHAR(MAX) NULL,
    [NganSachThang] DECIMAL(18,2) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL
);

CREATE TABLE [dbo].[CaiDatKhachSan] (
    [MaCaiDat] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_CaiDatKhachSan] PRIMARY KEY,
    [Khoa] NVARCHAR(450) NOT NULL,
    [Nhan] NVARCHAR(MAX) NOT NULL,
    [GiaTri] NVARCHAR(MAX) NOT NULL
);

CREATE TABLE [dbo].[TinTuc] (
    [MaTinTuc] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_TinTuc] PRIMARY KEY,
    [TieuDe] NVARCHAR(MAX) NOT NULL,
    [DanhMuc] NVARCHAR(MAX) NOT NULL,
    [TomTat] NVARCHAR(MAX) NOT NULL,
    [NoiDung] NVARCHAR(MAX) NOT NULL,
    [DuongDanAnh] NVARCHAR(MAX) NOT NULL,
    [TacGia] NVARCHAR(MAX) NOT NULL,
    [NgayDang] DATETIME2(7) NOT NULL
);

CREATE TABLE [dbo].[UuDai] (
    [MaUuDai] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_UuDai] PRIMARY KEY,
    [TieuDe] NVARCHAR(MAX) NOT NULL,
    [MaKhuyenMai] NVARCHAR(MAX) NOT NULL,
    [Nhan] NVARCHAR(MAX) NOT NULL,
    [GiaTu] DECIMAL(18,2) NOT NULL,
    [TomTat] NVARCHAR(MAX) NOT NULL,
    [ChiTiet] NVARCHAR(MAX) NOT NULL,
    [DuongDanAnh] NVARCHAR(MAX) NOT NULL,
    [HanSuDung] DATETIME2(7) NOT NULL,
    [HoatDong] BIT NOT NULL
);

CREATE TABLE [dbo].[Quyen] (
    [MaQuyen] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Quyen] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenQuyen] NVARCHAR(MAX) NOT NULL,
    [PhanHe] NVARCHAR(MAX) NOT NULL
);

CREATE TABLE [dbo].[DonNhaHang] (
    [MaDonNhaHang] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DonNhaHang] PRIMARY KEY,
    [TenDiaDiem] NVARCHAR(MAX) NOT NULL,
    [TenKhach] NVARCHAR(MAX) NOT NULL,
    [SoDienThoai] NVARCHAR(MAX) NOT NULL,
    [BanHoacPhong] NVARCHAR(MAX) NULL,
    [ThoiGianDat] DATETIME2(7) NOT NULL,
    [SoKhach] INT NOT NULL,
    [DanhSachMon] NVARCHAR(MAX) NULL,
    [TongTien] DECIMAL(18,2) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [NgayTao] DATETIME2(7) NOT NULL
);

CREATE TABLE [dbo].[DanhGia] (
    [MaDanhGia] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DanhGia] PRIMARY KEY,
    [TenKhach] NVARCHAR(MAX) NOT NULL,
    [DiaDiem] NVARCHAR(MAX) NOT NULL,
    [DiemDanhGia] INT NOT NULL,
    [PhongDaO] NVARCHAR(MAX) NOT NULL,
    [BinhLuan] NVARCHAR(MAX) NOT NULL,
    [DaDuyet] BIT NOT NULL,
    [NgayTao] DATETIME2(7) NOT NULL
);

CREATE TABLE [dbo].[VaiTro] (
    [MaVaiTro] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_VaiTro] PRIMARY KEY,
    [TenVaiTro] NVARCHAR(MAX) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL
);

CREATE TABLE [dbo].[LoaiPhong] (
    [MaLoaiPhong] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_LoaiPhong] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenLoaiPhong] NVARCHAR(MAX) NOT NULL,
    [PhanHang] NVARCHAR(MAX) NOT NULL,
    [GiaCoBan] DECIMAL(18,2) NOT NULL,
    [GiaCuoiTuan] DECIMAL(18,2) NOT NULL,
    [DienTich] INT NOT NULL,
    [SoNguoiLon] INT NOT NULL,
    [SoTreEm] INT NOT NULL,
    [LoaiGiuong] NVARCHAR(MAX) NOT NULL,
    [HuongNhin] NVARCHAR(MAX) NOT NULL,
    [MoTaNgan] NVARCHAR(MAX) NULL,
    [MoTa] NVARCHAR(MAX) NULL,
    [TienNghi] NVARCHAR(MAX) NULL,
    [DuongDanAnh] NVARCHAR(MAX) NOT NULL,
    [NoiBat] BIT NOT NULL,
    [HoatDong] BIT NOT NULL
);

CREATE TABLE [dbo].[DichVu] (
    [MaDichVu] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DichVu] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenDichVu] NVARCHAR(MAX) NOT NULL,
    [DanhMuc] NVARCHAR(MAX) NOT NULL,
    [DonGia] DECIMAL(18,2) NOT NULL,
    [DonVi] NVARCHAR(MAX) NOT NULL,
    [GioMoCua] NVARCHAR(MAX) NOT NULL,
    [ViTri] NVARCHAR(MAX) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL,
    [DuongDanAnh] NVARCHAR(MAX) NOT NULL,
    [HoatDong] BIT NOT NULL
);

CREATE TABLE [dbo].[NhaCungCap] (
    [MaNhaCungCap] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_NhaCungCap] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [TenNhaCungCap] NVARCHAR(MAX) NOT NULL,
    [DanhMuc] NVARCHAR(MAX) NOT NULL,
    [NguoiLienHe] NVARCHAR(MAX) NULL,
    [SoDienThoai] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(450) NULL,
    [DiaChi] NVARCHAR(MAX) NULL,
    [HoatDong] BIT NOT NULL
);

CREATE TABLE [dbo].[NguoiDung] (
    [MaNguoiDung] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_NguoiDung] PRIMARY KEY,
    [TenDangNhap] NVARCHAR(450) NOT NULL,
    [Email] NVARCHAR(450) NOT NULL,
    [MatKhauMaHoa] NVARCHAR(MAX) NOT NULL,
    [HoTen] NVARCHAR(MAX) NOT NULL,
    [SoDienThoai] NVARCHAR(MAX) NULL,
    [HoatDong] BIT NOT NULL,
    [NgayTao] DATETIME2(7) NOT NULL,
    [DangNhapCuoi] DATETIME2(7) NULL
);

CREATE TABLE [dbo].[Tang] (
    [MaTang] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Tang] PRIMARY KEY,
    [MaToaNha] INT NOT NULL,
    [SoTang] INT NOT NULL,
    [TenTang] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [FK_Tang_ToaNha] FOREIGN KEY ([MaToaNha]) REFERENCES [dbo].[ToaNha] ([MaToaNha]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[NhanVien] (
    [MaNhanVien] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_NhanVien] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [HoTen] NVARCHAR(MAX) NOT NULL,
    [MaPhongBan] INT NOT NULL,
    [ChucVu] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(450) NOT NULL,
    [SoDienThoai] NVARCHAR(MAX) NOT NULL,
    [DiaChi] NVARCHAR(MAX) NULL,
    [CaLamViec] NVARCHAR(MAX) NOT NULL,
    [LuongCoBan] DECIMAL(18,2) NOT NULL,
    [NgayVaoLam] DATETIME2(7) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    CONSTRAINT [FK_NhanVien_PhongBan] FOREIGN KEY ([MaPhongBan]) REFERENCES [dbo].[PhongBan] ([MaPhongBan]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[VaiTroQuyen] (
    [MaVaiTro] INT NOT NULL,
    [MaQuyen] INT NOT NULL,
    CONSTRAINT [PK_VaiTroQuyen] PRIMARY KEY ([MaVaiTro], [MaQuyen]),
    CONSTRAINT [FK_VaiTroQuyen_Quyen] FOREIGN KEY ([MaQuyen]) REFERENCES [dbo].[Quyen] ([MaQuyen]) ON DELETE CASCADE,
    CONSTRAINT [FK_VaiTroQuyen_VaiTro] FOREIGN KEY ([MaVaiTro]) REFERENCES [dbo].[VaiTro] ([MaVaiTro]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[KhoVatTu] (
    [MaVatTu] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_KhoVatTu] PRIMARY KEY,
    [MaSku] NVARCHAR(MAX) NOT NULL,
    [TenVatTu] NVARCHAR(MAX) NOT NULL,
    [DanhMuc] NVARCHAR(MAX) NOT NULL,
    [DonVi] NVARCHAR(MAX) NOT NULL,
    [SoLuongTon] INT NOT NULL,
    [TonToiThieu] INT NOT NULL,
    [DonGiaNhap] DECIMAL(18,2) NOT NULL,
    [MaNhaCungCap] INT NULL,
    [CapNhatCuoi] DATETIME2(7) NOT NULL,
    CONSTRAINT [FK_KhoVatTu_NhaCungCap] FOREIGN KEY ([MaNhaCungCap]) REFERENCES [dbo].[NhaCungCap] ([MaNhaCungCap])
);

CREATE TABLE [dbo].[KhachHang] (
    [MaKhachHang] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_KhachHang] PRIMARY KEY,
    [MaNguoiDung] INT NULL,
    [HoTen] NVARCHAR(MAX) NOT NULL,
    [Email] NVARCHAR(450) NOT NULL,
    [SoDienThoai] NVARCHAR(MAX) NOT NULL,
    [SoGiayTo] NVARCHAR(MAX) NULL,
    [QuocTich] NVARCHAR(MAX) NOT NULL,
    [DiaChi] NVARCHAR(MAX) NULL,
    [HangThanhVien] NVARCHAR(MAX) NOT NULL,
    [DiemTichLuy] INT NOT NULL,
    [SoThich] NVARCHAR(MAX) NULL,
    [NgayTao] DATETIME2(7) NOT NULL,
    CONSTRAINT [FK_KhachHang_NguoiDung] FOREIGN KEY ([MaNguoiDung]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
);

CREATE TABLE [dbo].[NguoiDungVaiTro] (
    [MaNguoiDung] INT NOT NULL,
    [MaVaiTro] INT NOT NULL,
    CONSTRAINT [PK_NguoiDungVaiTro] PRIMARY KEY ([MaNguoiDung], [MaVaiTro]),
    CONSTRAINT [FK_NguoiDungVaiTro_VaiTro] FOREIGN KEY ([MaVaiTro]) REFERENCES [dbo].[VaiTro] ([MaVaiTro]) ON DELETE CASCADE,
    CONSTRAINT [FK_NguoiDungVaiTro_NguoiDung] FOREIGN KEY ([MaNguoiDung]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[Phong] (
    [MaPhong] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Phong] PRIMARY KEY,
    [SoPhong] NVARCHAR(450) NOT NULL,
    [MaToaNha] INT NOT NULL,
    [MaTang] INT NOT NULL,
    [MaLoaiPhong] INT NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [NhanVienBuongPhong] NVARCHAR(MAX) NULL,
    [GhiChu] NVARCHAR(MAX) NULL,
    [HoatDong] BIT NOT NULL,
    CONSTRAINT [FK_Phong_ToaNha] FOREIGN KEY ([MaToaNha]) REFERENCES [dbo].[ToaNha] ([MaToaNha]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Phong_Tang] FOREIGN KEY ([MaTang]) REFERENCES [dbo].[Tang] ([MaTang]) ON DELETE CASCADE,
    CONSTRAINT [FK_Phong_LoaiPhong] FOREIGN KEY ([MaLoaiPhong]) REFERENCES [dbo].[LoaiPhong] ([MaLoaiPhong]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[DatPhong] (
    [MaDatPhong] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DatPhong] PRIMARY KEY,
    [MaCode] NVARCHAR(450) NOT NULL,
    [MaKhachHang] INT NOT NULL,
    [NgayNhanPhong] DATETIME2(7) NOT NULL,
    [NgayTraPhong] DATETIME2(7) NOT NULL,
    [SoNguoiLon] INT NOT NULL,
    [SoTreEm] INT NOT NULL,
    [TamTinh] DECIMAL(18,2) NOT NULL,
    [TienThue] DECIMAL(18,2) NOT NULL,
    [GiamGia] DECIMAL(18,2) NOT NULL,
    [TongTien] DECIMAL(18,2) NOT NULL,
    [TienCoc] DECIMAL(18,2) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [NguonDat] NVARCHAR(MAX) NOT NULL,
    [PhuongThucThanhToan] NVARCHAR(MAX) NOT NULL,
    [YeuCauDacBiet] NVARCHAR(MAX) NULL,
    [NgayTao] DATETIME2(7) NOT NULL,
    [NgayCapNhat] DATETIME2(7) NULL,
    CONSTRAINT [FK_DatPhong_KhachHang] FOREIGN KEY ([MaKhachHang]) REFERENCES [dbo].[KhachHang] ([MaKhachHang]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[CongViecBuongPhong] (
    [MaCongViec] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_CongViecBuongPhong] PRIMARY KEY,
    [MaPhong] INT NOT NULL,
    [NhanVienPhuTrach] NVARCHAR(MAX) NOT NULL,
    [LoaiCongViec] NVARCHAR(MAX) NOT NULL,
    [DoUuTien] NVARCHAR(MAX) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [GhiChu] NVARCHAR(MAX) NULL,
    [NgayLenLich] DATETIME2(7) NOT NULL,
    [NgayHoanThanh] DATETIME2(7) NULL,
    CONSTRAINT [FK_CongViecBuongPhong_Phong] FOREIGN KEY ([MaPhong]) REFERENCES [dbo].[Phong] ([MaPhong]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[YeuCauBaoTri] (
    [MaBaoTri] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_YeuCauBaoTri] PRIMARY KEY,
    [MaPhong] INT NULL,
    [TieuDe] NVARCHAR(MAX) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL,
    [DoUuTien] NVARCHAR(MAX) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [NguoiXuLy] NVARCHAR(MAX) NULL,
    [NgayTao] DATETIME2(7) NOT NULL,
    [NgayHoanThanh] DATETIME2(7) NULL,
    CONSTRAINT [FK_YeuCauBaoTri_Phong] FOREIGN KEY ([MaPhong]) REFERENCES [dbo].[Phong] ([MaPhong])
);

CREATE TABLE [dbo].[DemDatPhong] (
    [MaDemDatPhong] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_DemDatPhong] PRIMARY KEY,
    [MaDatPhong] INT NOT NULL,
    [MaLoaiPhong] INT NOT NULL,
    [MaPhong] INT NULL,
    [NgayLuuTru] DATETIME2(7) NOT NULL,
    [GiaDem] DECIMAL(18,2) NOT NULL,
    CONSTRAINT [FK_DemDatPhong_DatPhong] FOREIGN KEY ([MaDatPhong]) REFERENCES [dbo].[DatPhong] ([MaDatPhong]) ON DELETE CASCADE,
    CONSTRAINT [FK_DemDatPhong_LoaiPhong] FOREIGN KEY ([MaLoaiPhong]) REFERENCES [dbo].[LoaiPhong] ([MaLoaiPhong]) ON DELETE CASCADE,
    CONSTRAINT [FK_DemDatPhong_Phong] FOREIGN KEY ([MaPhong]) REFERENCES [dbo].[Phong] ([MaPhong])
);

CREATE TABLE [dbo].[ChiTietDatPhong] (
    [MaChiTiet] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_ChiTietDatPhong] PRIMARY KEY,
    [MaDatPhong] INT NOT NULL,
    [MaLoaiPhong] INT NOT NULL,
    [MaPhong] INT NULL,
    [SoLuong] INT NOT NULL,
    [SoDem] INT NOT NULL,
    [DonGia] DECIMAL(18,2) NOT NULL,
    [ThanhTien] DECIMAL(18,2) NOT NULL,
    CONSTRAINT [FK_ChiTietDatPhong_DatPhong] FOREIGN KEY ([MaDatPhong]) REFERENCES [dbo].[DatPhong] ([MaDatPhong]) ON DELETE CASCADE,
    CONSTRAINT [FK_ChiTietDatPhong_LoaiPhong] FOREIGN KEY ([MaLoaiPhong]) REFERENCES [dbo].[LoaiPhong] ([MaLoaiPhong]) ON DELETE CASCADE,
    CONSTRAINT [FK_ChiTietDatPhong_Phong] FOREIGN KEY ([MaPhong]) REFERENCES [dbo].[Phong] ([MaPhong])
);

CREATE TABLE [dbo].[HoaDon] (
    [MaHoaDon] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_HoaDon] PRIMARY KEY,
    [MaCode] NVARCHAR(MAX) NOT NULL,
    [MaDatPhong] INT NOT NULL,
    [TienPhong] DECIMAL(18,2) NOT NULL,
    [TienDichVu] DECIMAL(18,2) NOT NULL,
    [TienThue] DECIMAL(18,2) NOT NULL,
    [GiamGia] DECIMAL(18,2) NOT NULL,
    [TongTien] DECIMAL(18,2) NOT NULL,
    [DaThanhToan] DECIMAL(18,2) NOT NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [NgayXuat] DATETIME2(7) NOT NULL,
    [GhiChu] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_HoaDon_DatPhong] FOREIGN KEY ([MaDatPhong]) REFERENCES [dbo].[DatPhong] ([MaDatPhong]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[ThanhToan] (
    [MaThanhToan] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_ThanhToan] PRIMARY KEY,
    [MaHoaDon] INT NOT NULL,
    [SoTien] DECIMAL(18,2) NOT NULL,
    [PhuongThuc] NVARCHAR(MAX) NOT NULL,
    [MaGiaoDich] NVARCHAR(MAX) NULL,
    [TrangThai] NVARCHAR(MAX) NOT NULL,
    [CongThanhToan] NVARCHAR(50) NULL,
    [MaDonNgoai] NVARCHAR(100) NULL,
    [MaGiaoDichNgoai] NVARCHAR(100) NULL,
    [MaGiaoDichHoan] NVARCHAR(100) NULL,
    [SoTienDaHoan] DECIMAL(18,2) NOT NULL CONSTRAINT [DF_ThanhToan_SoTienDaHoan] DEFAULT (0),
    [NgayThanhToan] DATETIME2(7) NOT NULL,
    [NgayCapNhat] DATETIME2(7) NULL,
    [GhiChu] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_ThanhToan_HoaDon] FOREIGN KEY ([MaHoaDon]) REFERENCES [dbo].[HoaDon] ([MaHoaDon]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[GiaoDichThanhToan] (
    [MaGiaoDichTT] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_GiaoDichThanhToan] PRIMARY KEY,
    [MaDonGiaoDich] NVARCHAR(100) NOT NULL,
    [MaYeuCau] NVARCHAR(100) NOT NULL,
    [CongThanhToan] NVARCHAR(50) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_CongThanhToan] DEFAULT (N'MoMo'),
    [LoaiDoiTuong] NVARCHAR(20) NOT NULL,
    [MaDatPhong] INT NULL,
    [MaHoaDon] INT NULL,
    [MaDonNhaHang] INT NULL,
    [MaThanhToan] INT NULL,
    [MaDonHang] NVARCHAR(50) NOT NULL,
    [HinhThucThanhToan] NVARCHAR(20) NOT NULL,
    [SoTien] DECIMAL(18,2) NOT NULL,
    [TrangThai] NVARCHAR(30) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_TrangThai] DEFAULT (N'Pending'),
    [DuongDanThanhToan] NVARCHAR(1000) NULL,
    [MaGiaoDichCong] NVARCHAR(100) NULL,
    [MaKetQua] INT NULL,
    [ThongDiepKetQua] NVARCHAR(500) NULL,
    [SoLanNhanIPN] INT NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_SoLanNhanIPN] DEFAULT (0),
    [MaGiaoDichHoan] NVARCHAR(100) NULL,
    [SoTienHoan] DECIMAL(18,2) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_SoTienHoan] DEFAULT (0),
    [LyDoHoan] NVARCHAR(300) NULL,
    [ThoiGianHetHan] DATETIME2(7) NOT NULL,
    [NgayTao] DATETIME2(7) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_NgayTao] DEFAULT (SYSDATETIME()),
    [NgayCapNhat] DATETIME2(7) NULL,
    [NgayHoanThanh] DATETIME2(7) NULL,
    [NgayHoanTien] DATETIME2(7) NULL,
    CONSTRAINT [FK_GiaoDichThanhToan_DatPhong] FOREIGN KEY ([MaDatPhong]) REFERENCES [dbo].[DatPhong] ([MaDatPhong]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GiaoDichThanhToan_HoaDon] FOREIGN KEY ([MaHoaDon]) REFERENCES [dbo].[HoaDon] ([MaHoaDon]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GiaoDichThanhToan_DonNhaHang] FOREIGN KEY ([MaDonNhaHang]) REFERENCES [dbo].[DonNhaHang] ([MaDonNhaHang]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GiaoDichThanhToan_ThanhToan] FOREIGN KEY ([MaThanhToan]) REFERENCES [dbo].[ThanhToan] ([MaThanhToan]) ON DELETE NO ACTION
);

SET IDENTITY_INSERT [dbo].[ToaNha] ON;
INSERT INTO [dbo].[ToaNha] ([MaToaNha], [MaCode], [TenToaNha], [TongSoTang], [TenQuanLy], [TrangThai], [MoTa]) VALUES
(1, N'BLD-A', N'Tòa A — Lam River Wing', 5, N'Nguyễn Văn Quản Lý', N'Đang vận hành', N'Khu phòng hướng sông Lam và nhà hàng L''Orangerie'),
(2, N'BLD-B', N'Tòa B — Công Chúa Suite Tower', 8, N'Trần Ngọc Bảo Trân', N'Đang vận hành', N'Khu hạng Suite cao cấp và Lam River Sky Lounge'),
(3, N'BLD-C', N'Tòa C — Executive & Ballroom', 6, N'Lê Hoàng Khang', N'Đang vận hành', N'Khu phòng Executive và Đại sảnh Grand Ballroom'),
(4, N'BLD-D', N'Khu D — Presidential Suites', 2, N'Phạm Nhật Minh', N'Đang vận hành', N'Phòng Tổng thống riêng biệt với quản gia 24/7');
SET IDENTITY_INSERT [dbo].[ToaNha] OFF;

SET IDENTITY_INSERT [dbo].[PhongBan] ON;
INSERT INTO [dbo].[PhongBan] ([MaPhongBan], [MaCode], [TenPhongBan], [TruongPhong], [NganSachThang], [MoTa]) VALUES
(1, N'FO', N'Tiền sảnh & Lễ tân', N'Trần Ngọc Bảo Trân', N'320000000.0', N'Đón tiếp, nhận trả phòng, Concierge 24/7'),
(2, N'HK', N'Buồng phòng & Giặt là', N'Phạm Thị Thu Hà', N'280000000.0', N'Vệ sinh phòng nghỉ, kiểm định chất lượng 5 sao'),
(3, N'FB', N'Ẩm thực & Nhà hàng (F&B)', N'Vũ Minh Châu', N'450000000.0', N'L''Orangerie, Imperial Cantonese, Sky Lounge & Tiệc'),
(4, N'ENG', N'Kỹ thuật & Bảo trì', N'Đặng Quốc Tuấn', N'190000000.0', N'HVAC, điện nước, bảo trì tòa nhà'),
(5, N'FIN', N'Tài chính & Kế toán', N'Bùi Thị Tuyết', N'165000000.0', N'Kế toán tổng hợp, thu ngân, đối soát'),
(6, N'HR', N'Hành chính & Nhân sự', N'Nguyễn Văn Quản Lý', N'210000000.0', N'Tuyển dụng, đào tạo chuẩn 5 sao & an ninh');
SET IDENTITY_INSERT [dbo].[PhongBan] OFF;

SET IDENTITY_INSERT [dbo].[CaiDatKhachSan] ON;
INSERT INTO [dbo].[CaiDatKhachSan] ([MaCaiDat], [Khoa], [Nhan], [GiaTri]) VALUES
(1, N'HotelName', N'Tên khách sạn', N'Khách sạn Công Chúa 5★'),
(2, N'Address', N'Địa chỉ', N'Đại lộ Lê Nin, TP. Vinh, Nghệ An'),
(3, N'Hotline', N'Hotline đặt phòng 24/7', N'+84 238 388 9999'),
(4, N'Email', N'Email liên hệ', N'reservations@congchuahotel.vn'),
(5, N'CheckInTime', N'Giờ nhận phòng tiêu chuẩn', N'14:00'),
(6, N'CheckOutTime', N'Giờ trả phòng tiêu chuẩn', N'12:00'),
(7, N'VatRate', N'Thuế VAT & Phí dịch vụ (%)', N'10');
SET IDENTITY_INSERT [dbo].[CaiDatKhachSan] OFF;

SET IDENTITY_INSERT [dbo].[TinTuc] ON;
INSERT INTO [dbo].[TinTuc] ([MaTinTuc], [TieuDe], [DanhMuc], [TomTat], [NoiDung], [DuongDanAnh], [TacGia], [NgayDang]) VALUES
(1, N'Khám phá vẻ đẹp bình minh trên dòng sông Lam từ ban công Công Chúa', N'Điểm đến', N'Trải nghiệm khoảnh khắc sương mai tan dần trên mặt nước sông Lam và hành trình văn hóa đặc sắc xứ Nghệ.', N'Từ ban công các hạng phòng hướng sông tại Khách sạn Công Chúa, du khách có thể thu trọn vẻ đẹp thơ mộng của dòng sông Lam hiền hòa vào lúc bình minh. Chỉ cách bãi biển Cửa Lò 20 phút di chuyển và liền kề các di tích văn hóa lịch sử xứ Nghệ, Công Chúa là điểm dừng chân lý tưởng cho mọi hành trình khám phá miền Trung.', N'/assets/img/blog-lam-river.jpg', N'Ban Biên Tập Công Chúa', N'2026-11-22 00:00:00'),
(2, N'Thực đơn mùa đông thượng hạng tại nhà hàng L''Orangerie', N'Ẩm thực', N'Bếp trưởng ra mắt thực đơn 6 món kết hợp hải sản Cửa Lò cùng kỹ thuật ẩm thực Pháp đương đại.', N'Mùa đông năm nay, nhà hàng L''Orangerie All-Day Dining giới thiệu bộ thực đơn tinh tuyển kết hợp tôm hùm biển Cửa Lò, thăn bò Wagyu nướng đá và vang đỏ Bordeaux tuyển chọn trong không gian ngập tràn ánh nến ấm cúng.', N'/assets/img/dining-cantonese.jpg', N'Ban Biên Tập Công Chúa', N'2026-11-26 00:00:00'),
(3, N'Xu hướng tiệc cưới tối giản sang trọng tại Grand Ballroom', N'Sự kiện', N'Không gian sảnh tiệc không cột với ánh sáng vàng champagne và hoa tươi nghệ thuật cho ngày trọng đại.', N'Grand Ballroom Khách sạn Công Chúa mang đến giải pháp tổ chức tiệc cưới và hội nghị chuẩn 5 sao với sức chứa lên tới 600 khách, màn hình LED 4K sắc nét và đội ngũ chuyên gia sự kiện đồng hành trọn gói.', N'/assets/img/facility-ballroom.jpg', N'Ban Biên Tập Công Chúa', N'2026-11-29 00:00:00');
SET IDENTITY_INSERT [dbo].[TinTuc] OFF;

SET IDENTITY_INSERT [dbo].[UuDai] ON;
INSERT INTO [dbo].[UuDai] ([MaUuDai], [TieuDe], [MaKhuyenMai], [Nhan], [GiaTu], [TomTat], [ChiTiet], [DuongDanAnh], [HanSuDung], [HoatDong]) VALUES
(1, N'Kỳ Nghỉ Cuối Tuần Trọn Vẹn', N'CC-WEEKEND', N'Giảm 20%', N'3850000.0', N'Nghỉ dưỡng 2 đêm cuối tuần tặng kèm bữa sáng L''Orangerie, trà chiều Sông Lam và trả phòng muộn đến 15:00.', N'Áp dụng cho các đặt phòng từ Thứ 6 đến Chủ Nhật. Bao gồm bữa sáng buffet cho 2 khách, 1 set trà chiều tại Lam River Sky Lounge, miễn phí hồ bơi vô cực & Gym 24/7, cùng ưu đãi giảm 15% tại Công Chúa Spa.', N'/assets/img/offer-weekend.jpg', N'2027-03-02 00:00:00', 1),
(2, N'Đêm Tiệc Á – Âu & Thư Giãn Spa', N'CC-ROMANCE', N'Gói Cặp Đôi', N'5200000.0', N'Trải nghiệm bữa tối 4 món dưới ánh nến tại Sky Lounge kết hợp 60 phút trị liệu đá nóng tại Công Chúa Spa.', N'Gói nghỉ dưỡng lãng mạn bao gồm 1 đêm phòng Deluxe King River View, trang trí hoa hồng & rượu vang chào mừng, bữa tối Fine Dining cho 2 người và liệu trình thư giãn toàn thân tại Công Chúa Spa.', N'/assets/img/dining-sky-lounge.jpg', N'2027-02-02 00:00:00', 1),
(3, N'Ưu đãi Hội nghị & Sự kiện Doanh nghiệp', N'CC-MICE', N'Doanh nghiệp', N'1250000.0', N'Gói hội nghị trọn gói tại Grand Ballroom kèm tiệc trà sáng/chiều và ưu đãi giá phòng cho khách đoàn.', N'Dành cho đoàn từ 30 khách trở lên: miễn phí màn hình LED 4K, hệ thống âm thanh hội thảo chuẩn quốc tế, 2 tiệc trà tea-break cao cấp và ưu đãi 25% giá phòng lưu trú cho đại biểu.', N'/assets/img/facility-ballroom.jpg', N'2027-06-02 00:00:00', 1);
SET IDENTITY_INSERT [dbo].[UuDai] OFF;

SET IDENTITY_INSERT [dbo].[Quyen] ON;
INSERT INTO [dbo].[Quyen] ([MaQuyen], [MaCode], [TenQuyen], [PhanHe]) VALUES
(1, N'ROOMS_MANAGE', N'Quản lý phòng & hạng phòng', N'Lưu trú'),
(2, N'BOOKINGS_MANAGE', N'Xác nhận, Check-in, Check-out đơn đặt', N'Lưu trú'),
(3, N'FINANCE_MANAGE', N'Hóa đơn, thanh toán & doanh thu', N'Tài chính'),
(4, N'HR_MANAGE', N'Quản trị nhân sự & bộ phận', N'Nhân sự'),
(5, N'INVENTORY_MANAGE', N'Kho vật tư & nhà cung cấp', N'Kho'),
(6, N'SYSTEM_ADMIN', N'Quản trị tài khoản, RBAC & cài đặt', N'Hệ thống');
SET IDENTITY_INSERT [dbo].[Quyen] OFF;

SET IDENTITY_INSERT [dbo].[DonNhaHang] ON;
INSERT INTO [dbo].[DonNhaHang] ([MaDonNhaHang], [TenDiaDiem], [TenKhach], [SoDienThoai], [BanHoacPhong], [ThoiGianDat], [SoKhach], [DanhSachMon], [TongTien], [TrangThai], [NgayTao]) VALUES
(1, N'L''Orangerie All-Day Dining', N'Nguyễn Minh Anh', N'0912 345 678', N'Bàn T-02', N'2026-12-02 19:00:00', 2, N'Thăn bò Wagyu nướng đá ×1, Tôm hùm Cửa Lò sốt Truffle ×1', N'4250000.0', N'Đã xác nhận', N'2026-12-02 02:59:43.217393'),
(2, N'Lam River Sky Lounge', N'Phạm Nhật Minh Quân', N'0909 112 233', N'Bàn S-04', N'2026-12-02 20:30:00', 4, N'Set Trà chiều Sông Lam ×2, Champagne Moët ×1', N'4600000.0', N'Đang phục vụ', N'2026-12-02 02:59:43.217476');
SET IDENTITY_INSERT [dbo].[DonNhaHang] OFF;

SET IDENTITY_INSERT [dbo].[DanhGia] ON;
INSERT INTO [dbo].[DanhGia] ([MaDanhGia], [TenKhach], [DiaDiem], [DiemDanhGia], [PhongDaO], [BinhLuan], [DaDuyet], [NgayTao]) VALUES
(1, N'Trần Minh Quân', N'Hà Nội', 5, N'Deluxe King River View', N'Phòng nhìn thẳng ra sông Lam tuyệt đẹp, nội thất gỗ sồi sang trọng và nhân viên lễ tân đón tiếp vô cùng tinh tế.', 1, N'2026-11-20 00:00:00'),
(2, N'Nguyễn Thảo Vy', N'TP. Hồ Chí Minh', 5, N'Công Chúa Junior Suite', N'Bữa sáng tại L''Orangerie rất phong phú, hồ bơi vô cực ngắm hoàng hôn và Công Chúa Spa thật sự thư giãn.', 1, N'2026-11-24 00:00:00'),
(3, N'Lê Hoàng Nam', N'Đà Nẵng', 5, N'Executive Twin City View', N'Không gian hội nghị Grand Ballroom chuyên nghiệp, âm thanh chuẩn và đội ngũ hỗ trợ phản hồi cực kỳ nhanh chóng.', 1, N'2026-11-27 00:00:00'),
(4, N'David Miller', N'Singapore', 5, N'Presidential Suite', N'An unforgettable 5-star sanctuary by the Lam River. Exceptional butler service and exquisite Cantonese dining.', 1, N'2026-11-30 00:00:00');
SET IDENTITY_INSERT [dbo].[DanhGia] OFF;

SET IDENTITY_INSERT [dbo].[VaiTro] ON;
INSERT INTO [dbo].[VaiTro] ([MaVaiTro], [TenVaiTro], [MoTa]) VALUES
(1, N'Admin', N'Quản trị tối cao toàn hệ thống Công Chúa HMS'),
(2, N'Manager', N'Ban Giám đốc & Trưởng bộ phận vận hành'),
(3, N'Staff', N'Nhân viên Lễ tân, Buồng phòng, Nhà hàng, Kỹ thuật'),
(4, N'Customer', N'Khách hàng hội viên website Công Chúa');
SET IDENTITY_INSERT [dbo].[VaiTro] OFF;

SET IDENTITY_INSERT [dbo].[LoaiPhong] ON;
INSERT INTO [dbo].[LoaiPhong] ([MaLoaiPhong], [MaCode], [TenLoaiPhong], [PhanHang], [GiaCoBan], [GiaCuoiTuan], [DienTich], [SoNguoiLon], [SoTreEm], [LoaiGiuong], [HuongNhin], [MoTaNgan], [MoTa], [TienNghi], [DuongDanAnh], [NoiBat], [HoatDong]) VALUES
(1, N'RT-DLX', N'Deluxe King River View', N'Deluxe', N'3850000.0', N'4250000.0', 42, 2, 1, N'1 giường King (2m × 2m)', N'Hướng sông Lam', N'Tầm nhìn toàn cảnh dòng sông Lam thơ mộng, nội thất gỗ sồi tự nhiên và đá cẩm thạch màu be.', N'Sở hữu tầm nhìn toàn cảnh dòng sông Lam thơ mộng, phòng Deluxe King kết hợp hài hòa giữa nội thất gỗ sồi tự nhiên, đá cẩm thạch màu be và hệ thống cửa kính cách âm chuẩn quốc tế.', N'Wi-Fi tốc độ cao, Smart TV 55 inch, Máy pha cà phê, Bồn tắm đá cẩm thạch, Két sắt điện tử, Điều hòa hai chiều', N'/assets/img/room-deluxe-king.jpg', 1, 1),
(2, N'RT-EXE', N'Executive Twin City View', N'Executive', N'4450000.0', N'4950000.0', 48, 3, 1, N'2 giường đôi cao cấp', N'Hướng Đại lộ Lê Nin & TP. Vinh', N'Không gian rộng rãi dành cho doanh nhân hoặc gia đình, đi kèm quyền lợi Executive Lounge.', N'Thiết kế tối ưu cho chuyến công tác và nghỉ dưỡng cao cấp với hai giường đôi êm ái, bàn làm việc lớn và tầm nhìn bao quát ánh đèn thành phố Vinh về đêm.', N'Wi-Fi tốc độ cao, Quyền lợi Executive Lounge, Bồn tắm nằm, Smart TV 55 inch, Bàn làm việc tiêu chuẩn, Minibar tinh tuyển', N'/assets/img/room-executive-twin.jpg', 1, 1),
(3, N'RT-JNR', N'Công Chúa Junior Suite', N'Suite', N'6900000.0', N'7600000.0', 75, 3, 2, N'1 giường King + Phòng khách riêng', N'Ban công toàn cảnh sông Lam', N'Phòng khách tách biệt, ban công riêng hướng sông Lam và dịch vụ trà chiều miễn phí mỗi ngày.', N'Trải nghiệm không gian nghỉ dưỡng thượng lưu với phòng khách tách biệt bằng hệ lam gỗ sồi, ban công đón nắng sớm bên dòng sông Lam và dịch vụ chuẩn bị phòng buổi tối.', N'Phòng khách riêng, Ban công sông Lam, Trà chiều miễn phí, Bồn tắm đá tự nhiên, Máy pha Espresso, Quản gia hỗ trợ', N'/assets/img/room-junior-suite.jpg', 1, 1),
(4, N'RT-PRS', N'Presidential Suite', N'Suite', N'16500000.0', N'18500000.0', 180, 4, 2, N'2 phòng ngủ Master + Đại sảnh tiếp khách', N'Toàn cảnh 270° Sông Lam & Thành phố', N'Đỉnh cao xa hoa với phòng ăn riêng, quản gia 24/7 và dịch vụ xe sang đưa đón sân bay Vinh.', N'Không gian lưu trú biểu tượng dành cho nguyên thủ và khách VIP với trần cao hai tầng, phòng khách đại sảnh, phòng ăn riêng biệt, bồn tắm Jacuzzi và quản gia phục vụ 24/7.', N'Quản gia riêng 24/7, Đưa đón sân bay Vinh bằng xe sang, Phòng ăn & bếp riêng, Jacuzzi toàn cảnh, Champagne chào mừng, Spa tại phòng', N'/assets/img/room-presidential-suite.jpg', 1, 1);
SET IDENTITY_INSERT [dbo].[LoaiPhong] OFF;

SET IDENTITY_INSERT [dbo].[DichVu] ON;
INSERT INTO [dbo].[DichVu] ([MaDichVu], [MaCode], [TenDichVu], [DanhMuc], [DonGia], [DonVi], [GioMoCua], [ViTri], [MoTa], [DuongDanAnh], [HoatDong]) VALUES
(1, N'SV-DIN-01', N'L''Orangerie All-Day Dining', N'Dining', N'1250000.0', N'Khách', N'06:00 - 22:30', N'Tầng 1 — Tòa A', N'Nhà hàng ẩm thực Á – Âu đương đại và buffet sáng chuẩn 5 sao trong không gian ngập tràn ánh sáng tự nhiên.', N'/assets/img/dining-lorangerie.jpg', 1),
(2, N'SV-DIN-02', N'Imperial Cantonese Kitchen', N'Dining', N'1650000.0', N'Khách', N'11:00 - 22:00', N'Tầng 2 — Tòa A', N'Tinh hoa ẩm thực Quảng Đông và hải sản Cửa Lò cao cấp với hệ thống phòng ăn VIP riêng tư.', N'/assets/img/dining-cantonese.jpg', 1),
(3, N'SV-DIN-03', N'Lam River Sky Lounge', N'Dining', N'550000.0', N'Cocktail / Trà chiều', N'15:00 - 00:00', N'Tầng 18 — Tòa B', N'Sky bar tầng thượng tầm nhìn toàn cảnh sông Lam lung linh về đêm cùng bộ sưu tập rượu vang thượng hạng.', N'/assets/img/dining-sky-lounge.jpg', 1),
(4, N'SV-SPA-01', N'Công Chúa Spa & Trị liệu Thảo mộc', N'Spa', N'1450000.0', N'90 phút', N'09:00 - 22:00', N'Tầng 3 — Tòa A', N'Liệu trình massage đá nóng, tinh dầu thảo mộc tự nhiên và xông hơi khô/ướt phục hồi năng lượng.', N'/assets/img/facility-spa.jpg', 1),
(5, N'SV-WEL-01', N'Hồ bơi vô cực tầng thượng', N'Wellness', N'0.0', N'Miễn phí khách lưu trú', N'06:00 - 21:00', N'Tầng Thượng — Tòa A', N'Hồ bơi tràn viền nước ấm quanh năm hướng thẳng ra dòng sông Lam thơ mộng.', N'/assets/img/facility-infinity-pool.jpg', 1),
(6, N'SV-WEL-02', N'Phòng Gym 24/7 & Yoga', N'Wellness', N'0.0', N'Miễn phí khách lưu trú', N'Mở cửa 24/7', N'Tầng 4 — Tòa A', N'Trang bị máy tập Technogym hiện đại bậc nhất, tầm nhìn panorama cùng huấn luyện viên cá nhân theo yêu cầu.', N'/assets/img/facility-gym.jpg', 1),
(7, N'SV-EVT-01', N'Grand Ballroom Công Chúa', N'Events', N'45000000.0', N'Sự kiện / Nửa ngày', N'07:00 - 23:00', N'Tầng 2 — Tòa C', N'Đại sảnh không cột sức chứa 600 khách, màn hình LED 4K chuyên nghiệp cho hội nghị và tiệc cưới đẳng cấp.', N'/assets/img/facility-ballroom.jpg', 1);
SET IDENTITY_INSERT [dbo].[DichVu] OFF;

SET IDENTITY_INSERT [dbo].[NhaCungCap] ON;
INSERT INTO [dbo].[NhaCungCap] ([MaNhaCungCap], [MaCode], [TenNhaCungCap], [DanhMuc], [NguoiLienHe], [SoDienThoai], [Email], [DiaChi], [HoatDong]) VALUES
(1, N'NCC-01', N'Công ty Amenities Khách sạn 5★ Việt', N'Đồ dùng buồng phòng', N'Lê Minh Hoàng', N'0988 123 456', N'sales@amenitiesviet.vn', N'TP. Vinh, Nghệ An', 1),
(2, N'NCC-02', N'Hải sản Tươi sống Cửa Lò Premium', N'Thực phẩm & Bếp', N'Nguyễn Thanh Hải', N'0977 234 567', N'order@haisancualo.vn', N'Thị xã Cửa Lò, Nghệ An', 1),
(3, N'NCC-03', N'Vang & Đồ uống Nhập khẩu Đông Dương', N'Đồ uống & Bar', N'Trần Hoàng Anh', N'0966 345 678', N'vip@wineindochine.vn', N'Hà Nội', 1);
SET IDENTITY_INSERT [dbo].[NhaCungCap] OFF;

SET IDENTITY_INSERT [dbo].[NguoiDung] ON;
INSERT INTO [dbo].[NguoiDung] ([MaNguoiDung], [TenDangNhap], [Email], [MatKhauMaHoa], [HoTen], [SoDienThoai], [HoatDong], [NgayTao], [DangNhapCuoi]) VALUES
(1, N'admin', N'admin@congchuahotel.vn', N'1383F015B6558B0E704DB8FBFFAEC837284E0FAA2D8AAA6AD6068571CF648F0B', N'Quản trị viên Công Chúa', N'0238 388 9999', 1, N'2026-12-02 02:59:43.050222', N'2026-12-02 02:59:44.062341'),
(2, N'reception', N'reception@congchuahotel.vn', N'7BCBA3823FDBF6B4E5335FBB61DFB2ED6804A97616D7E0739215E85CC5D97261', N'Trần Ngọc Bảo Trân (Lễ tân)', N'0902 111 222', 1, N'2026-12-02 02:59:43.069063', NULL),
(3, N'khachhang', N'khachhang@congchuahotel.vn', N'A3518826F2B3D52D492823FC612C838569B8DE3AB20A8308FEF21E076E1C50A4', N'Nguyễn Minh Anh', N'0912 345 678', 1, N'2026-12-02 02:59:43.069082', NULL);
SET IDENTITY_INSERT [dbo].[NguoiDung] OFF;

SET IDENTITY_INSERT [dbo].[Tang] ON;
INSERT INTO [dbo].[Tang] ([MaTang], [MaToaNha], [SoTang], [TenTang]) VALUES
(1, 1, 1, N'Tầng 1 — Tòa A'),
(2, 1, 2, N'Tầng 2 — Tòa A'),
(3, 2, 2, N'Tầng 2 — Tòa B'),
(4, 2, 3, N'Tầng 3 — Tòa B'),
(5, 3, 1, N'Tầng 1 — Tòa C'),
(6, 4, 1, N'Tầng 1 — Khu D');
SET IDENTITY_INSERT [dbo].[Tang] OFF;

SET IDENTITY_INSERT [dbo].[NhanVien] ON;
INSERT INTO [dbo].[NhanVien] ([MaNhanVien], [MaCode], [HoTen], [MaPhongBan], [ChucVu], [Email], [SoDienThoai], [DiaChi], [CaLamViec], [LuongCoBan], [NgayVaoLam], [TrangThai]) VALUES
(1, N'NV-001', N'Nguyễn Văn Quản Lý', 6, N'Tổng Quản Lý (GM)', N'gm@congchuahotel.vn', N'0901 000 001', N'Phường Hưng Phúc, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'55000000.0', N'2022-01-15 00:00:00', N'Đang làm việc'),
(2, N'NV-002', N'Trần Ngọc Bảo Trân', 1, N'Trưởng bộ phận Lễ tân', N'reception@congchuahotel.vn', N'0902 111 222', N'Phường Lê Mao, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'26000000.0', N'2022-06-10 00:00:00', N'Đang làm việc'),
(3, N'NV-003', N'Phạm Thị Thu Hà', 2, N'Giám sát trưởng Buồng phòng', N'housekeeping@congchuahotel.vn', N'0903 222 333', N'Phường Hà Huy Tập, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'21000000.0', N'2023-02-01 00:00:00', N'Đang làm việc'),
(4, N'NV-004', N'Vũ Minh Châu', 3, N'Giám đốc Ẩm thực (F&B)', N'restaurant@congchuahotel.vn', N'0905 444 555', N'Phường Trường Thi, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'34000000.0', N'2022-08-20 00:00:00', N'Đang làm việc'),
(5, N'NV-005', N'Đặng Quốc Tuấn', 4, N'Kỹ sư trưởng', N'engineering@congchuahotel.vn', N'0904 333 444', N'Phường Bến Thủy, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'29000000.0', N'2022-09-05 00:00:00', N'Đang làm việc'),
(6, N'NV-006', N'Bùi Thị Tuyết', 5, N'Kế toán trưởng', N'accountant@congchuahotel.vn', N'0906 555 666', N'Phường Hưng Bình, TP. Vinh', N'Ca Sáng (07:00 - 15:00)', N'31000000.0', N'2023-01-12 00:00:00', N'Đang làm việc');
SET IDENTITY_INSERT [dbo].[NhanVien] OFF;

INSERT INTO [dbo].[VaiTroQuyen] ([MaVaiTro], [MaQuyen]) VALUES
(1, 1),
(1, 2),
(1, 3),
(1, 4),
(1, 5),
(1, 6),
(2, 1),
(2, 2),
(2, 3),
(2, 4),
(2, 5),
(3, 2);

SET IDENTITY_INSERT [dbo].[KhoVatTu] ON;
INSERT INTO [dbo].[KhoVatTu] ([MaVatTu], [MaSku], [TenVatTu], [DanhMuc], [DonVi], [SoLuongTon], [TonToiThieu], [DonGiaNhap], [MaNhaCungCap], [CapNhatCuoi]) VALUES
(1, N'AMN-001', N'Bộ Amenities hữu cơ cao cấp Công Chúa', N'Buồng phòng', N'Bộ', 420, 100, N'42000.0', 1, N'2026-12-02 02:59:43.146968'),
(2, N'LIN-002', N'Khăn tắm Cotton Ai Cập 600gsm', N'Buồng phòng', N'Chiếc', 180, 60, N'185000.0', 1, N'2026-12-02 02:59:43.147058'),
(3, N'FB-003', N'Tôm hùm biển Cửa Lò loại 1', N'Bếp chính', N'Kg', 18, 25, N'1150000.0', 2, N'2026-12-02 02:59:43.147058'),
(4, N'BAR-004', N'Champagne Moët & Chandon Impérial', N'Sky Lounge', N'Chai', 32, 15, N'1450000.0', 3, N'2026-12-02 02:59:43.147058'),
(5, N'SPA-005', N'Tinh dầu sả chanh & trầm hương nguyên chất', N'Công Chúa Spa', N'Lọ 100ml', 12, 20, N'320000.0', 1, N'2026-12-02 02:59:43.147058');
SET IDENTITY_INSERT [dbo].[KhoVatTu] OFF;

SET IDENTITY_INSERT [dbo].[KhachHang] ON;
INSERT INTO [dbo].[KhachHang] ([MaKhachHang], [MaNguoiDung], [HoTen], [Email], [SoDienThoai], [SoGiayTo], [QuocTich], [DiaChi], [HangThanhVien], [DiemTichLuy], [SoThich], [NgayTao]) VALUES
(1, 3, N'Nguyễn Minh Anh', N'khachhang@congchuahotel.vn', N'0912 345 678', N'040196001234', N'Việt Nam', N'TP. Hà Nội', N'Platinum', 18500, N'Tầng cao hướng sông Lam, thêm gối lông vũ', N'2026-12-02 02:59:43.152645'),
(2, NULL, N'Phạm Nhật Minh Quân', N'minhquan@luxury.vn', N'0909 112 233', N'079095001122', N'Việt Nam', N'TP. Hồ Chí Minh', N'Gold', 9400, N'Bữa sáng sớm 06:30, phòng yên tĩnh', N'2026-12-02 02:59:43.152742'),
(3, NULL, N'Alexander Wright', N'a.wright@londonmail.co.uk', N'+44 7700 900077', N'UK8892011', N'Anh Quốc', N'London, UK', N'Gold', 7200, N'Đưa đón sân bay Vinh', N'2026-12-02 02:59:43.152743'),
(4, NULL, N'Lê Hoàng Bảo Ngọc', N'baongoc@gmail.com', N'0918 668 899', N'040198005566', N'Việt Nam', N'Đà Nẵng', N'Silver', 4100, N'Hoa tươi chào mừng', N'2026-12-02 02:59:43.152743');
SET IDENTITY_INSERT [dbo].[KhachHang] OFF;

INSERT INTO [dbo].[NguoiDungVaiTro] ([MaNguoiDung], [MaVaiTro]) VALUES
(1, 1),
(2, 3),
(3, 4);

SET IDENTITY_INSERT [dbo].[Phong] ON;
INSERT INTO [dbo].[Phong] ([MaPhong], [SoPhong], [MaToaNha], [MaTang], [MaLoaiPhong], [TrangThai], [NhanVienBuongPhong], [GhiChu], [HoatDong]) VALUES
(1, N'A-101', 1, 1, 1, N'Available', N'Phạm Thị Thu Hà', NULL, 1),
(2, N'A-102', 1, 1, 1, N'Occupied', N'Nguyễn Thị Mai', NULL, 1),
(3, N'A-103', 1, 1, 1, N'Dirty', N'Lê Thị Lan', N'Khách vừa trả phòng 11:30', 1),
(4, N'A-104', 1, 1, 1, N'Available', N'Phạm Thị Thu Hà', NULL, 1),
(5, N'A-201', 1, 2, 1, N'Reserved', N'Phạm Thị Thu Hà', NULL, 1),
(6, N'A-202', 1, 2, 1, N'Available', N'Nguyễn Thị Mai', NULL, 1),
(7, N'C-101', 3, 5, 2, N'Available', N'Lê Thị Lan', NULL, 1),
(8, N'C-102', 3, 5, 2, N'Occupied', N'Nguyễn Thị Mai', NULL, 1),
(9, N'C-103', 3, 5, 2, N'Available', N'Lê Thị Lan', NULL, 1),
(10, N'C-104', 3, 5, 2, N'Cleaning', N'Phạm Thị Thu Hà', NULL, 1),
(11, N'B-201', 2, 3, 3, N'Available', N'Phạm Thị Thu Hà', NULL, 1),
(12, N'B-202', 2, 3, 3, N'Occupied', N'Nguyễn Thị Mai', NULL, 1),
(13, N'B-203', 2, 3, 3, N'Maintenance', N'Đặng Quốc Tuấn', N'Bảo trì cảm biến điều hòa âm trần', 1),
(14, N'B-301', 2, 4, 3, N'Available', N'Lê Thị Lan', NULL, 1),
(15, N'D-VIP01', 4, 6, 4, N'Available', N'Phạm Thị Thu Hà', NULL, 1),
(16, N'D-VIP02', 4, 6, 4, N'Reserved', N'Phạm Thị Thu Hà', NULL, 1);
SET IDENTITY_INSERT [dbo].[Phong] OFF;

SET IDENTITY_INSERT [dbo].[DatPhong] ON;
INSERT INTO [dbo].[DatPhong] ([MaDatPhong], [MaCode], [MaKhachHang], [NgayNhanPhong], [NgayTraPhong], [SoNguoiLon], [SoTreEm], [TamTinh], [TienThue], [GiamGia], [TongTien], [TienCoc], [TrangThai], [NguonDat], [PhuongThucThanhToan], [YeuCauDacBiet], [NgayTao], [NgayCapNhat]) VALUES
(1, N'CC-20261201-1001', 1, N'2026-12-01 00:00:00', N'2026-12-04 00:00:00', 2, 0, N'11550000.0', N'1155000.0', N'0.0', N'12705000.0', N'5000000.0', N'CheckedIn', N'Website Trực tiếp', N'Chuyển khoản QR', N'Nhận phòng tầng cao nhìn thẳng ra sông Lam', N'2026-12-02 02:59:43.164189', NULL),
(2, N'CC-20261201-1002', 2, N'2026-12-02 00:00:00', N'2026-12-05 00:00:00', 2, 1, N'20700000.0', N'2070000.0', N'0.0', N'22770000.0', N'22770000.0', N'CheckedIn', N'Khách đoàn doanh nghiệp', N'Thẻ tín dụng', N'Đặt thêm 1 suất Spa buổi chiều', N'2026-12-02 02:59:43.164334', NULL),
(3, N'CC-20261202-1003', 3, N'2026-12-04 00:00:00', N'2026-12-07 00:00:00', 2, 0, N'13350000.0', N'1335000.0', N'0.0', N'14685000.0', N'4000000.0', N'Confirmed', N'Website Trực tiếp', N'Thanh toán tại khách sạn', N'Đón sân bay Vinh chuyến 14:30', N'2026-12-02 02:59:43.164335', NULL),
(4, N'CC-20261202-1004', 4, N'2026-12-06 00:00:00', N'2026-12-08 00:00:00', 2, 0, N'7700000.0', N'770000.0', N'0.0', N'8470000.0', N'0.0', N'Pending', N'Website Trực tiếp', N'Thanh toán tại khách sạn', N'Kỷ niệm ngày cưới, nhờ trang trí hoa tươi', N'2026-12-02 02:59:43.164335', NULL);
SET IDENTITY_INSERT [dbo].[DatPhong] OFF;

SET IDENTITY_INSERT [dbo].[CongViecBuongPhong] ON;
INSERT INTO [dbo].[CongViecBuongPhong] ([MaCongViec], [MaPhong], [NhanVienPhuTrach], [LoaiCongViec], [DoUuTien], [TrangThai], [GhiChu], [NgayLenLich], [NgayHoanThanh]) VALUES
(1, 3, N'Lê Thị Lan', N'Dọn trả phòng', N'Khẩn cấp', N'Chờ dọn', N'Khách mới nhận phòng lúc 14:00', N'2026-12-02 00:00:00', NULL),
(2, 10, N'Phạm Thị Thu Hà', N'Tổng vệ sinh 5★', N'Cao', N'Đang dọn', N'Thay toàn bộ ga trải giường và bổ sung minibar', N'2026-12-02 00:00:00', NULL);
SET IDENTITY_INSERT [dbo].[CongViecBuongPhong] OFF;

SET IDENTITY_INSERT [dbo].[YeuCauBaoTri] ON;
INSERT INTO [dbo].[YeuCauBaoTri] ([MaBaoTri], [MaPhong], [TieuDe], [MoTa], [DoUuTien], [TrangThai], [NguoiXuLy], [NgayTao], [NgayHoanThanh]) VALUES
(1, 13, N'Thay cảm biến nhiệt độ điều hòa âm trần phòng B-203', N'Điều hòa làm lạnh không đều khi chỉnh dưới 22°C', N'Khẩn cấp', N'Đang xử lý', N'Đặng Quốc Tuấn', N'2026-12-02 02:59:43.213206', NULL),
(2, 1, N'Kiểm tra khóa từ cửa ban công A-101', N'Bảo dưỡng định kỳ trước khi đón khách VIP', N'Thấp', N'Hoàn thành', N'Đặng Quốc Tuấn', N'2026-12-02 02:59:43.213262', N'2026-12-01 23:59:43.213263');
SET IDENTITY_INSERT [dbo].[YeuCauBaoTri] OFF;

SET IDENTITY_INSERT [dbo].[ChiTietDatPhong] ON;
INSERT INTO [dbo].[ChiTietDatPhong] ([MaChiTiet], [MaDatPhong], [MaLoaiPhong], [MaPhong], [SoLuong], [SoDem], [DonGia], [ThanhTien]) VALUES
(1, 1, 1, 2, 1, 3, N'3850000.0', N'11550000.0'),
(2, 2, 3, 12, 1, 3, N'6900000.0', N'20700000.0'),
(3, 3, 2, 8, 1, 3, N'4450000.0', N'13350000.0'),
(4, 4, 1, NULL, 1, 2, N'3850000.0', N'7700000.0');
SET IDENTITY_INSERT [dbo].[ChiTietDatPhong] OFF;

SET IDENTITY_INSERT [dbo].[HoaDon] ON;
INSERT INTO [dbo].[HoaDon] ([MaHoaDon], [MaCode], [MaDatPhong], [TienPhong], [TienDichVu], [TienThue], [GiamGia], [TongTien], [DaThanhToan], [TrangThai], [NgayXuat], [GhiChu]) VALUES
(1, N'HD-202612-1001', 1, N'11550000.0', N'1450000.0', N'1300000.0', N'0.0', N'14300000.0', N'5000000.0', N'Partial', N'2026-12-02 02:59:43.183266', NULL),
(2, N'HD-202612-1002', 2, N'20700000.0', N'2500000.0', N'2320000.0', N'0.0', N'25520000.0', N'25520000.0', N'Paid', N'2026-12-02 02:59:43.183341', NULL),
(3, N'HD-202612-1003', 3, N'13350000.0', N'0.0', N'1335000.0', N'0.0', N'14685000.0', N'4000000.0', N'Partial', N'2026-12-02 02:59:43.183341', NULL);
SET IDENTITY_INSERT [dbo].[HoaDon] OFF;

SET IDENTITY_INSERT [dbo].[ThanhToan] ON;
INSERT INTO [dbo].[ThanhToan] ([MaThanhToan], [MaHoaDon], [SoTien], [PhuongThuc], [MaGiaoDich], [TrangThai], [NgayThanhToan], [GhiChu]) VALUES
(1, 1, N'5000000.0', N'Chuyển khoản QR', N'QR-VCB-9901', N'Completed', N'2026-12-02 02:59:43.196274', N'Đặt cọc giữ phòng'),
(2, 2, N'25520000.0', N'Thẻ tín dụng Visa', N'POS-VISA-8812', N'Completed', N'2026-12-02 02:59:43.196339', N'Thanh toán toàn bộ hóa đơn'),
(3, 3, N'4000000.0', N'Chuyển khoản QR', N'QR-TCB-7745', N'Completed', N'2026-12-02 02:59:43.196339', N'Cọc xác nhận phòng');
SET IDENTITY_INSERT [dbo].[ThanhToan] OFF;

CREATE INDEX [IX_DemDatPhong_MaDatPhong] ON [dbo].[DemDatPhong] ([MaDatPhong]);
CREATE INDEX [IX_DemDatPhong_MaPhong] ON [dbo].[DemDatPhong] ([MaPhong]);
CREATE INDEX [IX_DemDatPhong_MaLoaiPhong] ON [dbo].[DemDatPhong] ([MaLoaiPhong]);
CREATE INDEX [IX_ChiTietDatPhong_MaDatPhong] ON [dbo].[ChiTietDatPhong] ([MaDatPhong]);
CREATE INDEX [IX_ChiTietDatPhong_MaPhong] ON [dbo].[ChiTietDatPhong] ([MaPhong]);
CREATE INDEX [IX_ChiTietDatPhong_MaLoaiPhong] ON [dbo].[ChiTietDatPhong] ([MaLoaiPhong]);
CREATE UNIQUE INDEX [IX_DatPhong_MaCode] ON [dbo].[DatPhong] ([MaCode]);
CREATE INDEX [IX_DatPhong_MaKhachHang] ON [dbo].[DatPhong] ([MaKhachHang]);
CREATE INDEX [IX_NhanVien_MaPhongBan] ON [dbo].[NhanVien] ([MaPhongBan]);
CREATE INDEX [IX_Tang_MaToaNha] ON [dbo].[Tang] ([MaToaNha]);
CREATE INDEX [IX_KhachHang_MaNguoiDung] ON [dbo].[KhachHang] ([MaNguoiDung]);
CREATE UNIQUE INDEX [IX_CaiDatKhachSan_Khoa] ON [dbo].[CaiDatKhachSan] ([Khoa]);
CREATE INDEX [IX_CongViecBuongPhong_MaPhong] ON [dbo].[CongViecBuongPhong] ([MaPhong]);
CREATE INDEX [IX_KhoVatTu_MaNhaCungCap] ON [dbo].[KhoVatTu] ([MaNhaCungCap]);
CREATE INDEX [IX_HoaDon_MaDatPhong] ON [dbo].[HoaDon] ([MaDatPhong]);
CREATE INDEX [IX_YeuCauBaoTri_MaPhong] ON [dbo].[YeuCauBaoTri] ([MaPhong]);
CREATE INDEX [IX_ThanhToan_MaHoaDon] ON [dbo].[ThanhToan] ([MaHoaDon]);
CREATE UNIQUE INDEX [IX_ThanhToan_MaDonNgoai] ON [dbo].[ThanhToan] ([MaDonNgoai]) WHERE [MaDonNgoai] IS NOT NULL;
CREATE UNIQUE INDEX [IX_GiaoDichThanhToan_MaDonGiaoDich] ON [dbo].[GiaoDichThanhToan] ([MaDonGiaoDich]);
CREATE INDEX [IX_GiaoDichThanhToan_MaDatPhong] ON [dbo].[GiaoDichThanhToan] ([MaDatPhong]);
CREATE INDEX [IX_GiaoDichThanhToan_MaHoaDon] ON [dbo].[GiaoDichThanhToan] ([MaHoaDon]);
CREATE INDEX [IX_GiaoDichThanhToan_MaDonNhaHang] ON [dbo].[GiaoDichThanhToan] ([MaDonNhaHang]);
CREATE INDEX [IX_GiaoDichThanhToan_MaThanhToan] ON [dbo].[GiaoDichThanhToan] ([MaThanhToan]);
CREATE INDEX [IX_GiaoDichThanhToan_TrangThai] ON [dbo].[GiaoDichThanhToan] ([TrangThai]);
CREATE INDEX [IX_VaiTroQuyen_MaQuyen] ON [dbo].[VaiTroQuyen] ([MaQuyen]);
CREATE INDEX [IX_Phong_MaToaNha] ON [dbo].[Phong] ([MaToaNha]);
CREATE INDEX [IX_Phong_MaTang] ON [dbo].[Phong] ([MaTang]);
CREATE UNIQUE INDEX [IX_Phong_SoPhong] ON [dbo].[Phong] ([SoPhong]);
CREATE INDEX [IX_Phong_MaLoaiPhong] ON [dbo].[Phong] ([MaLoaiPhong]);
CREATE INDEX [IX_NguoiDungVaiTro_MaVaiTro] ON [dbo].[NguoiDungVaiTro] ([MaVaiTro]);
CREATE UNIQUE INDEX [IX_NguoiDung_Email] ON [dbo].[NguoiDung] ([Email]);
CREATE UNIQUE INDEX [IX_NguoiDung_TenDangNhap] ON [dbo].[NguoiDung] ([TenDangNhap]);

-- =========================================================================
-- BỔ SUNG HỆ THỐNG BOT TIN NHẮN AI & CHUYỂN TIẾP NGƯỜI QUẢN LÝ
-- =========================================================================
IF OBJECT_ID(N'[dbo].[PhienTroChuyen]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PhienTroChuyen] (
        [MaPhien] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MaPhienCode] NVARCHAR(64) NOT NULL,
        [MaNguoiDung] INT NULL,
        [TenKhach] NVARCHAR(120) NOT NULL,
        [EmailKhach] NVARCHAR(150) NULL,
        [SoDienThoai] NVARCHAR(30) NULL,
        [TrangThai] NVARCHAR(30) NOT NULL DEFAULT N'BotHandling',
        [LyDoChuyenQuanLy] NVARCHAR(255) NULL,
        [MaQuanLyPhuTrach] INT NULL,
        [TinNhanCuoi] NVARCHAR(300) NULL,
        [ChuaDocQuanLy] INT NOT NULL DEFAULT 0,
        [NgayTao] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [NgayCapNhat] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        [NgayChuyenQuanLy] DATETIME2 NULL,
        [NgayDong] DATETIME2 NULL,
        CONSTRAINT [FK_PhienTroChuyen_NguoiDung] FOREIGN KEY ([MaNguoiDung]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung]),
        CONSTRAINT [FK_PhienTroChuyen_QuanLy] FOREIGN KEY ([MaQuanLyPhuTrach]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
    );
    CREATE UNIQUE INDEX [IX_PhienTroChuyen_MaPhienCode] ON [dbo].[PhienTroChuyen] ([MaPhienCode]);
    CREATE INDEX [IX_PhienTroChuyen_TrangThai] ON [dbo].[PhienTroChuyen] ([TrangThai]);
END;

IF OBJECT_ID(N'[dbo].[TinNhanTroChuyen]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TinNhanTroChuyen] (
        [MaTinNhan] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MaPhien] INT NOT NULL,
        [VaiTroNguoiGui] NVARCHAR(20) NOT NULL,
        [TenNguoiGui] NVARCHAR(120) NOT NULL,
        [NoiDung] NVARCHAR(MAX) NOT NULL,
        [LaYeuCauGapQuanLy] BIT NOT NULL DEFAULT 0,
        [NgayGui] DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT [FK_TinNhanTroChuyen_PhienTroChuyen] FOREIGN KEY ([MaPhien]) REFERENCES [dbo].[PhienTroChuyen] ([MaPhien]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_TinNhanTroChuyen_MaPhien] ON [dbo].[TinNhanTroChuyen] ([MaPhien]);
END;

COMMIT TRANSACTION;
END TRY
BEGIN CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
THROW;
END CATCH;
GO
SELECT name AS TenBang FROM sys.tables ORDER BY name;
GO