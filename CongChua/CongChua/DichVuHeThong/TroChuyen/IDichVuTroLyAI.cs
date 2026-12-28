namespace CongChua.DichVuHeThong.TroChuyen
{
    public class KetQuaTraLoiAI
    {
        public string Reply { get; set; } = string.Empty;
        public bool ShouldEscalateToManager { get; set; }
        public string? LyDoChuyenQuanLy { get; set; }
        public string Source { get; set; } = "LocalAI";
    }

    public interface IDichVuTroLyAI
    {
        Task<KetQuaTraLoiAI> TaoPhanHoiAsync(
            string customerMessage,
            IReadOnlyList<(string VaiTro, string Content)> recentHistory,
            CancellationToken ct = default);
    }
}
