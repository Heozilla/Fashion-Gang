using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class GioHang
{
    public int GioHangId { get; set; }

    public int? TaiKhoanId { get; set; }

    public string? SessionId { get; set; }

    public int BienTheId { get; set; }

    public int SoLuong { get; set; }

    public DateTime NgayThem { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public virtual BienTheSanPham BienThe { get; set; } = null!;

    public virtual TaiKhoan? TaiKhoan { get; set; }
}
