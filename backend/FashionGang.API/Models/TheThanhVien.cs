using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class TheThanhVien
{
    public int TheId { get; set; }

    public int TaiKhoanId { get; set; }

    public string HangThe { get; set; } = null!;

    public int DiemTichLuy { get; set; }

    public decimal TongChiTieu { get; set; }

    public DateOnly NgayCapThe { get; set; }

    public DateOnly? NgayHetHan { get; set; }

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
