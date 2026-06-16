using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class Kho
{
    public int KhoId { get; set; }

    public string TenKho { get; set; } = null!;

    public string? DiaChi { get; set; }

    public string? NguoiPhuTrach { get; set; }

    public string? SoDienThoai { get; set; }

    public bool TrangThai { get; set; }

    public string? GhiChu { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<PhieuKiemKho> PhieuKiemKhos { get; set; } = new List<PhieuKiemKho>();

    public virtual ICollection<PhieuNhapHang> PhieuNhapHangs { get; set; } = new List<PhieuNhapHang>();
}
