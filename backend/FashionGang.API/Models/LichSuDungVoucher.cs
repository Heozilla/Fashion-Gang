using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class LichSuDungVoucher
{
    public int LichSuId { get; set; }

    public int KhuyenMaiId { get; set; }

    public int TaiKhoanId { get; set; }

    public int? DonHangId { get; set; }

    public decimal GiaTriGiam { get; set; }

    public DateTime NgayDung { get; set; }

    public virtual DonHang? DonHang { get; set; }

    public virtual KhuyenMai KhuyenMai { get; set; } = null!;

    public virtual TaiKhoan TaiKhoan { get; set; } = null!;
}
