using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DiaChiGiaoHang
{
    public int DiaChiId { get; set; }

    public int TaiKhoanId { get; set; }

    public string HoTenNguoiNhan { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string TinhThanh { get; set; } = null!;

    public string QuanHuyen { get; set; } = null!;

    public string PhuongXa { get; set; } = null!;

    public string DiaChiCuThe { get; set; } = null!;

    public bool LaMacDinh { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
