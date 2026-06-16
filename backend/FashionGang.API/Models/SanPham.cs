using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class SanPham
{
    public int SanPhamId { get; set; }

    public int DanhMucId { get; set; }

    public int? NhaCungCapId { get; set; }

    public string TenSanPham { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string MaSanPham { get; set; } = null!;

    public string? MoTaNgan { get; set; }

    public string? MoTaDai { get; set; }

    public decimal GiaGoc { get; set; }

    public decimal GiaBan { get; set; }

    public string TrangThai { get; set; } = null!;

    public bool NoiBat { get; set; }

    public int LuotXem { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public virtual ICollection<BienTheSanPham> BienTheSanPhams { get; set; } = new List<BienTheSanPham>();

    public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();

    public virtual DanhMuc DanhMuc { get; set; } = null!;

    public virtual ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();

    public virtual NhaCungCap? NhaCungCap { get; set; }

    public virtual ICollection<ThuocTinhSanPham> ThuocTinhSanPhams { get; set; } = new List<ThuocTinhSanPham>();

    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}
