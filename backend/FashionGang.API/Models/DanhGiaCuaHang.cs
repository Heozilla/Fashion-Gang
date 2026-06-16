using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DanhGiaCuaHang
{
    public int DanhGiaId { get; set; }

    public int TaiKhoanId { get; set; }

    public byte SoSao { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime NgayDanhGia { get; set; }

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
