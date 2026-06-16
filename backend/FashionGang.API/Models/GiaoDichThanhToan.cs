using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class GiaoDichThanhToan
{
    public int GiaoDichId { get; set; }

    public int DonHangId { get; set; }

    public string? MaGiaoDich { get; set; }

    public decimal SoTien { get; set; }

    public int PhuongThucId { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? DuLieuPhanHoi { get; set; }

    public DateTime NgayGiaoDich { get; set; }

    public virtual DonHang DonHang { get; set; } = null!;

    public virtual PhuongThucThanhToan PhuongThuc { get; set; } = null!;
}
