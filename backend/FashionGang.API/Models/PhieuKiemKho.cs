using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class PhieuKiemKho
{
    public int PhieuKiemId { get; set; }

    public string MaPhieuKiem { get; set; } = null!;

    public int KhoId { get; set; }

    public int NguoiKiemId { get; set; }

    public DateTime NgayKiem { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietKiemKho> ChiTietKiemKhos { get; set; } = new List<ChiTietKiemKho>();

    public virtual Kho Kho { get; set; } = null!;

    public virtual TaiKhoan NguoiKiem { get; set; } = null!;
}
