using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class NhaCungCap
{
    public int NhaCungCapId { get; set; }

    public string TenNhaCungCap { get; set; } = null!;

    public string? MaSoThue { get; set; }

    public string? DiaChi { get; set; }

    public string? Email { get; set; }

    public string? SoDienThoai { get; set; }

    public string? NguoiLienHe { get; set; }

    public bool TrangThai { get; set; }

    public string? GhiChu { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<PhieuNhapHang> PhieuNhapHangs { get; set; } = new List<PhieuNhapHang>();

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
