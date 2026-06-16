using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DanhGiaDonHang
{
    public int DanhGiaId { get; set; }

    public int DonHangId { get; set; }

    public int TaiKhoanId { get; set; }

    public byte? SoSaoGiaoHang { get; set; }

    public byte? SoSaoDongGoi { get; set; }

    public string? NoiDung { get; set; }

    public DateTime NgayDanhGia { get; set; }

    public virtual DonHang DonHang { get; set; } = null!;

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
