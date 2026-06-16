using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ThuocTinhSanPham
{
    public int ThuocTinhId { get; set; }

    public int SanPhamId { get; set; }

    public string TenThuocTinh { get; set; } = null!;

    public string GiaTri { get; set; } = null!;

    public int ThuTu { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;
}
