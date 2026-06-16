using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ThichDanhGium
{
    public int ThichId { get; set; }

    public int DanhGiaId { get; set; }

    public int TaiKhoanId { get; set; }

    public DateTime NgayThich { get; set; }

    public virtual DanhGiaSanPham DanhGia { get; set; } = null!;

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
