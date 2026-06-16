using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class YeuThich
{
    public int YeuThichId { get; set; }

    public int TaiKhoanId { get; set; }

    public int SanPhamId { get; set; }

    public DateTime NgayThem { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
