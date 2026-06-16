using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class QuanLyNguoiDung
{
    public int QuanLyId { get; set; }

    public int TaiKhoanId { get; set; }

    public string? MaNhanVien { get; set; }

    public string? ChucVu { get; set; }

    public string? PhongBan { get; set; }

    public DateOnly? NgayVaoLam { get; set; }

    public string? GhiChu { get; set; }

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
