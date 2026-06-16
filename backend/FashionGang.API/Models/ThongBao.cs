using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ThongBao
{
    public int ThongBaoId { get; set; }

    public int TaiKhoanId { get; set; }

    public string TieuDe { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public string LoaiThongBao { get; set; } = null!;

    public string? DuongDanLien { get; set; }

    public bool DaDoc { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
