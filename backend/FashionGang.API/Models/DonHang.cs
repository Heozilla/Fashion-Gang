using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class DonHang
{
    public int DonHangId { get; set; }

    public string MaDonHang { get; set; } = null!;

    public int? TaiKhoanId { get; set; }

    public string TenNguoiNhan { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string DiaChiGiao { get; set; } = null!;

    public string TinhThanh { get; set; } = null!;

    public string QuanHuyen { get; set; } = null!;

    public string PhuongXa { get; set; } = null!;

    public decimal TamTinh { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public decimal GiamGia { get; set; }

    public decimal TongTien { get; set; }

    public int? KhuyenMaiId { get; set; }

    public int PhuongThucId { get; set; }

    public int? DonViVanChuyenId { get; set; }

    public string? MaVanDon { get; set; }

    public string TrangThaiDonHang { get; set; } = null!;

    public string TrangThaiThanhToan { get; set; } = null!;

    public string? GhiChu { get; set; }

    public DateTime NgayDatHang { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual DanhGiaDonHang? DanhGiaDonHang { get; set; }

    public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();

    public virtual DonViVanChuyen? DonViVanChuyen { get; set; }

    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();

    public virtual HoaDonDienTu? HoaDonDienTu { get; set; }

    public virtual KhuyenMai? KhuyenMai { get; set; }

    public virtual ICollection<LichSuDungVoucher> LichSuDungVouchers { get; set; } = new List<LichSuDungVoucher>();

    public virtual ICollection<LichSuGiaoHang> LichSuGiaoHangs { get; set; } = new List<LichSuGiaoHang>();

    public virtual PhuongThucThanhToan PhuongThuc { get; set; } = null!;

    public virtual TaiKhoan? TaiKhoan { get; set; }
}
