using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class HinhAnhSanPham
{
    public int HinhAnhId { get; set; }

    public int SanPhamId { get; set; }

    public int? BienTheId { get; set; }

    public string DuongDan { get; set; } = null!;

    public string? AltText { get; set; }

    public bool LaAnhChinh { get; set; }

    public int ThuTu { get; set; }

    public virtual BienTheSanPham? BienThe { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;
}
