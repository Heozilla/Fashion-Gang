using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ChiTietKiemKho
{
    public int ChiTietKiemId { get; set; }

    public int PhieuKiemId { get; set; }

    public int BienTheId { get; set; }

    public int SoLuongHeThong { get; set; }

    public int SoLuongThucTe { get; set; }

    public int? ChenhLech { get; set; }

    public string? GhiChu { get; set; }

    public virtual BienTheSanPham BienThe { get; set; } = null!;

    public virtual PhieuKiemKho PhieuKiem { get; set; } = null!;
}
