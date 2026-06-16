using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class PhuongThucThanhToan
{
    public int PhuongThucId { get; set; }

    public string TenPhuongThuc { get; set; } = null!;

    public string MaPhuongThuc { get; set; } = null!;

    public string? MoTa { get; set; }

    public string? HinhAnh { get; set; }

    public bool TrangThai { get; set; }

    public int ThuTu { get; set; }

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();
}
