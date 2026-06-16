using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class LichSuGiaoHang
{
    public int LichSuId { get; set; }

    public int DonHangId { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? MoTa { get; set; }

    public string? ViTriHienTai { get; set; }

    public int? NguoiCapNhatId { get; set; }

    public DateTime ThoiGian { get; set; }

    public virtual DonHang DonHang { get; set; } = null!;

    public virtual TaiKhoan? NguoiCapNhat { get; set; }
}
