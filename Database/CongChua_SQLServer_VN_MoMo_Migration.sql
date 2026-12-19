/* ============================================================================
   CongChua Hotel HMS — Script cập nhật CSDL TIẾNG VIỆT tích hợp Ví điện tử MoMo
   - An toàn, không làm mất dữ liệu hiện có (Idempotent Migration)
   - Dành cho CSDL [CongChua] đã tạo từ CongChua_SQLServer_VN.sql
   ============================================================================ */
USE [CongChua];
GO

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Mở rộng bảng [dbo].[ThanhToan] để lưu thông tin đối soát cổng thanh toán ngoài & hoàn tiền
    IF COL_LENGTH(N'dbo.ThanhToan', N'CongThanhToan') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [CongThanhToan] NVARCHAR(50) NULL;

    IF COL_LENGTH(N'dbo.ThanhToan', N'MaDonNgoai') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [MaDonNgoai] NVARCHAR(100) NULL;

    IF COL_LENGTH(N'dbo.ThanhToan', N'MaGiaoDichNgoai') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [MaGiaoDichNgoai] NVARCHAR(100) NULL;

    IF COL_LENGTH(N'dbo.ThanhToan', N'MaGiaoDichHoan') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [MaGiaoDichHoan] NVARCHAR(100) NULL;

    IF COL_LENGTH(N'dbo.ThanhToan', N'SoTienDaHoan') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [SoTienDaHoan] DECIMAL(18,2) NOT NULL CONSTRAINT [DF_ThanhToan_SoTienDaHoan] DEFAULT (0);

    IF COL_LENGTH(N'dbo.ThanhToan', N'NgayCapNhat') IS NULL
        ALTER TABLE [dbo].[ThanhToan] ADD [NgayCapNhat] DATETIME2(7) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ThanhToan_MaDonNgoai' AND object_id = OBJECT_ID(N'dbo.ThanhToan'))
        CREATE UNIQUE INDEX [IX_ThanhToan_MaDonNgoai]
            ON [dbo].[ThanhToan] ([MaDonNgoai])
            WHERE [MaDonNgoai] IS NOT NULL;

    -- 2. Tạo bảng mới [dbo].[GiaoDichThanhToan] lưu vết phiên giao dịch với tác nhân Ví điện tử MoMo
    --    Áp dụng cho cả Đặt phòng (DatPhong) và Đặt dịch vụ (DonNhaHang), hỗ trợ đặt cọc & toàn bộ,
    --    chống xử lý trùng lặp (Idempotency), tra cứu trạng thái và hoàn tiền.
    IF OBJECT_ID(N'dbo.GiaoDichThanhToan', N'U') IS NULL
    BEGIN
        CREATE TABLE [dbo].[GiaoDichThanhToan] (
            [MaGiaoDichTT] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_GiaoDichThanhToan] PRIMARY KEY,
            [MaDonGiaoDich] NVARCHAR(100) NOT NULL,
            [MaYeuCau] NVARCHAR(100) NOT NULL,
            [CongThanhToan] NVARCHAR(50) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_CongThanhToan] DEFAULT (N'MoMo'),
            [LoaiDoiTuong] NVARCHAR(20) NOT NULL, -- 'Booking' hoặc 'Service'
            [MaDatPhong] INT NULL,
            [MaHoaDon] INT NULL,
            [MaDonNhaHang] INT NULL,
            [MaThanhToan] INT NULL,
            [MaDonHang] NVARCHAR(50) NOT NULL,
            [HinhThucThanhToan] NVARCHAR(20) NOT NULL, -- 'deposit' hoặc 'full'
            [SoTien] DECIMAL(18,2) NOT NULL,
            [TrangThai] NVARCHAR(30) NOT NULL CONSTRAINT [DF_GiaoDichThanhToan_TrangThai] DEFAULT (N'Pending'), -- Pending, Completed, Failed, Cancelled, Refunded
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

        CREATE UNIQUE INDEX [IX_GiaoDichThanhToan_MaDonGiaoDich] ON [dbo].[GiaoDichThanhToan] ([MaDonGiaoDich]);
        CREATE INDEX [IX_GiaoDichThanhToan_MaDatPhong] ON [dbo].[GiaoDichThanhToan] ([MaDatPhong]);
        CREATE INDEX [IX_GiaoDichThanhToan_MaHoaDon] ON [dbo].[GiaoDichThanhToan] ([MaHoaDon]);
        CREATE INDEX [IX_GiaoDichThanhToan_MaDonNhaHang] ON [dbo].[GiaoDichThanhToan] ([MaDonNhaHang]);
        CREATE INDEX [IX_GiaoDichThanhToan_MaThanhToan] ON [dbo].[GiaoDichThanhToan] ([MaThanhToan]);
        CREATE INDEX [IX_GiaoDichThanhToan_TrangThai] ON [dbo].[GiaoDichThanhToan] ([TrangThai]);
    END

    COMMIT TRANSACTION;
    PRINT N'Cập nhật CSDL tiếng Việt tích hợp Ví điện tử MoMo thành công (không làm mất dữ liệu hiện có).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
