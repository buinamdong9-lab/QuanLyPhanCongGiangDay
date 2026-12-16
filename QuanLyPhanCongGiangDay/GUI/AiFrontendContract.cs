using System.Text;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal sealed record AiTinNhanUi(string VaiTro, string NoiDung, DateTime ThoiGian);

internal sealed record AiKetQuaPhanHoiUi(string NoiDung);

internal sealed record AiYeuCauPhanTichUi(string BoLocMoTa, string TomTatSoLieu);

internal interface IAiFrontendAdapter
{
    IReadOnlyList<string> LayBaGoiY(Phien phien);
    Task<AiKetQuaPhanHoiUi> HoiTroLyAsync(Phien phien, IReadOnlyList<AiTinNhanUi> lichSu, string cauHoi, CancellationToken ct);
    Task<AiKetQuaPhanHoiUi> PhanTichDuLieuAsync(Phien phien, AiYeuCauPhanTichUi yeuCau, CancellationToken ct);
}

internal sealed class AiMockFrontendAdapter : IAiFrontendAdapter
{
    public static readonly IAiFrontendAdapter MacDinh = new AiMockFrontendAdapter();

    private static readonly string[] GoiYHoTroGiaoVien =
    [
        "Lịch giảng dạy của tôi",
        "Khối lượng & định mức giờ giảng",
        "Tra cứu phòng học trống"
    ];

    public IReadOnlyList<string> LayBaGoiY(Phien phien) => GoiYHoTroGiaoVien;

    public async Task<AiKetQuaPhanHoiUi> HoiTroLyAsync(
        Phien phien, IReadOnlyList<AiTinNhanUi> lichSu, string cauHoi, CancellationToken ct)
    {
        await Task.Delay(450, ct);
        string q = cauHoi.Trim().ToLowerInvariant();
        string phamVi = q.Contains("tuần tới") ? "Tuần tới"
            : q.Contains("cả học kỳ") ? "Cả học kỳ"
            : "Tuần này";

        if (q.Contains("lịch") || q.Contains("giảng dạy") || q.Contains("tiết"))
        {
            if (phamVi == "Tuần tới")
            {
                return new AiKetQuaPhanHoiUi(
                    $"Lịch giảng dạy dự kiến ({phamVi} · chỉ đọc):\n" +
                    "• Thứ 2 (Tiết 1–3): Cơ sở dữ liệu · Lớp CNTT1 · Phòng H1-201 (60 chỗ)\n" +
                    "• Thứ 3 (Tiết 7–9): Hệ quản trị CSDL · Lớp HTTT2 · Phòng H2-302 (50 chỗ)\n" +
                    "• Thứ 5 (Tiết 4–6): Thực hành CSDL · Lớp CNTT1 · Phòng Lab-02 (40 chỗ)\n" +
                    "• Lưu ý: Chưa có xung đột lịch giảng hoặc lịch coi thi.");
            }

            if (phamVi == "Cả học kỳ")
            {
                return new AiKetQuaPhanHoiUi(
                    $"Tổng hợp lịch phân công giảng dạy ({phamVi} · chỉ đọc):\n" +
                    "• Cơ sở dữ liệu (LHP-CSDL-01 · CNTT1): 45 tiết · Thứ 2 (T1–3) · Phòng H1-201\n" +
                    "• Hệ quản trị CSDL (LHP-HQT-02 · HTTT2): 30 tiết · Thứ 3 (T7–9) · Phòng H2-302\n" +
                    "• Thực hành CSDL (LHP-THCSDL-01 · CNTT1): 30 tiết · Thứ 6 (T7–9) · Phòng Lab-02\n" +
                    "• Tổng số buổi đã xếp lịch: 35 buổi (không trùng phòng, không trùng lớp).");
            }

            return new AiKetQuaPhanHoiUi(
                $"Lịch giảng dạy của bạn ({phamVi} · chỉ đọc):\n" +
                "• Thứ 2 (Tiết 1–3): Cơ sở dữ liệu · Lớp CNTT1 · Phòng H1-201\n" +
                "• Thứ 4 (Tiết 4–6): Lập trình trực quan · Lớp CNTT2 · Phòng H2-304\n" +
                "• Thứ 6 (Tiết 7–9): Thực hành CSDL · Lớp CNTT1 · Phòng Lab-02\n" +
                "• Tổng cộng: 3 buổi (9 tiết), không có buổi báo nghỉ.");
        }

        if (q.Contains("định mức") || q.Contains("khối lượng") || q.Contains("giờ giảng"))
        {
            return new AiKetQuaPhanHoiUi(
                $"Khối lượng & đối chiếu định mức giảng viên ({phamVi} · chỉ đọc):\n" +
                "• Số lớp học phần đang phụ trách: 3 lớp (2 giảng chính, 1 trợ giảng)\n" +
                "• Tiết giảng chính: 90 tiết · Tiết trợ giảng: 15 tiết\n" +
                "• Tổng khối lượng: 105 / 120 tiết định mức (đạt 87,5%)\n" +
                "• Trạng thái: Trong định mức an toàn, còn dư 15 tiết có thể nhận thêm nếu bộ môn điều động.");
        }

        if (q.Contains("phòng trống") || q.Contains("phòng học") || q.Contains("phòng"))
        {
            return new AiKetQuaPhanHoiUi(
                $"Danh sách phòng học còn trống ({phamVi} · chỉ đọc):\n" +
                "• Thứ 3 (Tiết 1–3): Phòng H1-204 (sức chứa 60) — Trống lịch giảng viên & lớp CNTT1\n" +
                "• Thứ 5 (Tiết 7–9): Phòng H2-301 (sức chứa 55) — Trống lịch giảng viên & lớp CNTT2\n" +
                "• Thứ 7 (Tiết 1–3): Phòng Lab-01 (sức chứa 45) — Phù hợp buổi thực hành\n" +
                "• Lưu ý: Thông tin chỉ đọc giúp tham khảo tình trạng phòng trống theo khung giờ.");
        }

        return new AiKetQuaPhanHoiUi(
            $"Đã tiếp nhận câu hỏi hỗ trợ giảng viên ({phamVi} · chỉ đọc): \"{cauHoi.Trim()}\"\n" +
            "• Bạn có thể chọn nhanh phạm vi thời gian và bấm 1 trong 3 gợi ý phía trên để xem lịch dạy, định mức giờ giảng hoặc tra cứu phòng học trống.");
    }

    public async Task<AiKetQuaPhanHoiUi> PhanTichDuLieuAsync(
        Phien phien, AiYeuCauPhanTichUi yeuCau, CancellationToken ct)
    {
        await Task.Delay(500, ct);
        var sb = new StringBuilder();
        sb.AppendLine("1. Tổng quan số liệu hiện tại");
        if (!string.IsNullOrWhiteSpace(yeuCau.BoLocMoTa))
            sb.AppendLine($"• Phạm vi đang lọc: {yeuCau.BoLocMoTa}");
        if (!string.IsNullOrWhiteSpace(yeuCau.TomTatSoLieu))
            sb.AppendLine(yeuCau.TomTatSoLieu.Trim());

        sb.AppendLine();
        sb.AppendLine("2. Điểm cần lưu ý (giả lập · chỉ đọc)");
        sb.AppendLine("• Cần kiểm tra nhóm lớp chưa phân công hoặc thiếu tiết để tránh dồn lịch cuối kỳ.");
        sb.AppendLine("• Rà soát sự chênh lệch khối lượng giữa các giảng viên trong cùng bộ môn.");

        sb.AppendLine();
        sb.AppendLine("3. Đề xuất xử lý ưu tiên");
        sb.AppendLine("• Điều chuyển bớt lớp từ giảng viên vượt định mức sang giảng viên còn dư giờ cùng chuyên môn.");
        sb.AppendLine("• Hoàn tất duyệt các phiếu phân công còn tồn trước khi khóa thời khóa biểu tuần.");

        return new AiKetQuaPhanHoiUi(sb.ToString().TrimEnd());
    }
}
