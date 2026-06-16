using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class PhieuNhapHang
{
    public int PhieuNhapId { get; set; }

    public string MaPhieuNhap { get; set; } = null!;

    public int KhoId { get; set; }

    public int? NhaCungCapId { get; set; }

    public int NguoiTaoId { get; set; }

    public DateTime NgayNhap { get; set; }

    public decimal TongTienHang { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual Kho Kho { get; set; } = null!;

    public virtual TaiKhoan NguoiTao { get; set; } = null!;

    public virtual NhaCungCap? NhaCungCap { get; set; }
}
