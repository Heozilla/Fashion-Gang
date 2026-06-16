using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ChiTietPhieuNhap
{
    public int ChiTietNhapId { get; set; }

    public int PhieuNhapId { get; set; }

    public int BienTheId { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGiaNhap { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual BienTheSanPham BienThe { get; set; } = null!;

    public virtual PhieuNhapHang PhieuNhap { get; set; } = null!;
}
