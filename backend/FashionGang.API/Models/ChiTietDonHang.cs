using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ChiTietDonHang
{
    public int ChiTietId { get; set; }

    public int DonHangId { get; set; }

    public int BienTheId { get; set; }

    public string TenSanPham { get; set; } = null!;

    public string? Size { get; set; }

    public string? MauSac { get; set; }

    public string? HinhAnh { get; set; }

    public decimal DonGia { get; set; }

    public int SoLuong { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual BienTheSanPham BienThe { get; set; } = null!;

    public virtual DonHang DonHang { get; set; } = null!;
}
