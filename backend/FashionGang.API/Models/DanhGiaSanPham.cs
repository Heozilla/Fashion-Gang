using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DanhGiaSanPham
{
    public int DanhGiaId { get; set; }

    public int SanPhamId { get; set; }

    public int TaiKhoanId { get; set; }

    public int? DonHangId { get; set; }

    public byte SoSao { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public string? HinhAnh { get; set; }

    public bool DaXacMinh { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime NgayDanhGia { get; set; }

    public virtual DonHang? DonHang { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;

    public virtual ICollection<ThichDanhGium> ThichDanhGia { get; set; } = new List<ThichDanhGium>();
}
