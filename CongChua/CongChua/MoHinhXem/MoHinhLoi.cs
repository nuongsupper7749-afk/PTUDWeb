using CongChua.MoHinhXem;

namespace CongChua.MoHinhXem
{
    public class MoHinhLoi
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId =>
            !string.IsNullOrEmpty(RequestId);
    }
}
