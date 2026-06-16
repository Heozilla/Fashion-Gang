using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class HoaDonDienTu
{
    public int HoaDonId { get; set; }

    public int DonHangId { get; set; }

    public string MaHoaDon { get; set; } = null!;

    public DateTime NgayXuatHoaDon { get; set; }

    public string? TenCongTy { get; set; }

    public string? MaSoThue { get; set; }

    public string? DiaChiCongTy { get; set; }

    public string? EmailNhanHoaDon { get; set; }

    public decimal TongTienChuaVat { get; set; }

    public decimal Vat { get; set; }

    public decimal TongTienCoVat { get; set; }

    public string? DuongDanFile { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual DonHang DonHang { get; set; } = null!;
}
