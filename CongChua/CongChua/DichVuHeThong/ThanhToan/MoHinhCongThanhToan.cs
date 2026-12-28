namespace CongChua.DichVuHeThong.ThanhToan
{
    public static class TrangThaiThanhToan
    {
        public const string Pending = "Pending";
        public const string Completed = "Completed";
        public const string Failed = "Failed";
        public const string Cancelled = "Cancelled";
        public const string Refunded = "Refunded";
    }

    public class YeuCauTaoThanhToan
    {
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string ExtraData { get; set; } = string.Empty;
        public string? RedirectUrl { get; set; }
        public string? IpnUrl { get; set; }
        public int? ExpireMinutes { get; set; }
    }

    public class PhanHoiTaoThanhToan
    {
        public bool IsSuccess { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PayUrl { get; set; }
        public string? QrCodeUrl { get; set; }
        public string? Deeplink { get; set; }
        public bool IsConnectionError { get; set; }
    }

    public class DuLieuPhanHoiThanhToan
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string OrderType { get; set; } = "momo_wallet";
        public long TransId { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string PayType { get; set; } = string.Empty;
        public long ResponseTime { get; set; }
        public string ExtraData { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    public class YeuCauTraCuuThanhToan
    {
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
    }

    public class PhanHoiTraCuuThanhToan
    {
        public bool IsReachable { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public long TransId { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class YeuCauHoanTien
    {
        public string RefundOrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long OriginalTransId { get; set; }
        public long Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class PhanHoiHoanTien
    {
        public bool IsSuccess { get; set; }
        public bool IsConnectionError { get; set; }
        public int ResultCode { get; set; }
        public long MaGiaoDichHoan { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class KetQuaXuLyPhanHoi
    {
        public bool Accepted { get; set; }
        public bool AlreadyProcessed { get; set; }
        public int HttpStatusCode { get; set; } = 200;
        public string Status { get; set; } = TrangThaiThanhToan.Pending;
        public string Message { get; set; } = string.Empty;
        public string? MaDonHang { get; set; }
        public string? LoaiDoiTuong { get; set; }
    }
}
