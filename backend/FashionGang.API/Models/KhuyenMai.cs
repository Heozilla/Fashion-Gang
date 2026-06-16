using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class KhuyenMai
{
    public int KhuyenMaiId { get; set; }

    public string TenKhuyenMai { get; set; } = null!;

    public string? MaVoucher { get; set; }

    public string LoaiKhuyenMai { get; set; } = null!;

    public decimal GiaTri { get; set; }

    public decimal? GiaTriToiDa { get; set; }

    public decimal DonHangToiThieu { get; set; }

    public int? SoLuongPhat { get; set; }

    public int SoLuongDaDung { get; set; }

    public int? GioiHanMoiUser { get; set; }

    public string ApDungChoHang { get; set; } = null!;

    public string? DanhMucApDung { get; set; }

    public string? SanPhamApDung { get; set; }

    public DateTime NgayBatDau { get; set; }

    public DateTime NgayKetThuc { get; set; }

    public bool TrangThai { get; set; }

    public string? MoTa { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<LichSuDungVoucher> LichSuDungVouchers { get; set; } = new List<LichSuDungVoucher>();
}
