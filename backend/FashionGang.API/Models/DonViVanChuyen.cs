using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DonViVanChuyen
{
    public int DonViId { get; set; }

    public string TenDonVi { get; set; } = null!;

    public string MaDonVi { get; set; } = null!;

    public string? Logo { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public string? ThoiGianGiaoTb { get; set; }

    public bool TrangThai { get; set; }

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}
