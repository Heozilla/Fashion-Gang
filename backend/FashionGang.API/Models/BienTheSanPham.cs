using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class BienTheSanPham
{
    public int BienTheId { get; set; }

    public int SanPhamId { get; set; }

    public string MaBienThe { get; set; } = null!;

    public string? Size { get; set; }

    public string? MauSac { get; set; }

    public string? MaHex { get; set; }

    public decimal? GiaBan { get; set; }

    public int SoLuongTon { get; set; }

    public string? HinhAnh { get; set; }

    public bool TrangThai { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<ChiTietKiemKho> ChiTietKiemKhos { get; set; } = new List<ChiTietKiemKho>();

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();

    public virtual SanPham SanPham { get; set; } = null!;
}
