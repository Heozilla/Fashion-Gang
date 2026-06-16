using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class Banner
{
    public int BannerId { get; set; }

    public string? TieuDe { get; set; }

    public string? MoTa { get; set; }

    public string HinhAnh { get; set; } = null!;

    public string? HinhAnhMobile { get; set; }

    public string? DuongDanLien { get; set; }

    public string ViTri { get; set; } = null!;

    public int ThuTu { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }

    public DateTime NgayTao { get; set; }
}
