namespace CongChua.DichVuHeThong.ThanhToan
{
    /// <summary>
    /// Giao diện chuẩn giao tiếp giữa Hệ thống Quản lý Khách sạn và Tác nhân Ví điện tử bên ngoài (MoMo).
    /// </summary>
    public interface IDichVuCongThanhToan
    {
        string GatewayName { get; }
        bool IsSimulationMode { get; }

        /// <summary>Gửi yêu cầu khởi tạo giao dịch thanh toán sang Ví điện tử.</summary>
        Task<PhanHoiTaoThanhToan> TaoGiaoDichThanhToanAsync(YeuCauTaoThanhToan request, CancellationToken ct = default);

        /// <summary>Xác thực chữ ký HMAC-SHA256 từ IPN Callback hoặc Return URL của Ví điện tử.</summary>
        bool XacThucChuKyPhanHoi(DuLieuPhanHoiThanhToan callback);

        /// <summary>Tra cứu trạng thái giao dịch trực tiếp từ Ví điện tử.</summary>
        Task<PhanHoiTraCuuThanhToan> TraCuuTrangThaiGiaoDichAsync(YeuCauTraCuuThanhToan request, CancellationToken ct = default);

        /// <summary>Gửi yêu cầu hoàn tiền sang Ví điện tử khi hủy đặt phòng.</summary>
        Task<PhanHoiHoanTien> HoanTienGiaoDichAsync(YeuCauHoanTien request, CancellationToken ct = default);

        /// <summary>Tính chữ ký HMAC-SHA256 theo SecretKey hiện tại.</summary>
        string TinhChuKyHmacSha256(string rawData);
    }
}
