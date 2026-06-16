using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class TaiKhoan
{
    public int TaiKhoanId { get; set; }

    public string HoTen { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public string VaiTro { get; set; } = null!;

    public string? AnhDaiDien { get; set; }

    public bool TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public virtual ICollection<CauHinhTrangChu> CauHinhTrangChus { get; set; } = new List<CauHinhTrangChu>();

    public virtual ICollection<DanhGiaCuaHang> DanhGiaCuaHangs { get; set; } = new List<DanhGiaCuaHang>();

    public virtual ICollection<DanhGiaDonHang> DanhGiaDonHangs { get; set; } = new List<DanhGiaDonHang>();

    public virtual ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();

    public virtual ICollection<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; } = new List<DiaChiGiaoHang>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<LichSuDungVoucher> LichSuDungVouchers { get; set; } = new List<LichSuDungVoucher>();

    public virtual ICollection<LichSuGiaoHang> LichSuGiaoHangs { get; set; } = new List<LichSuGiaoHang>();

    public virtual ICollection<PhieuKiemKho> PhieuKiemKhos { get; set; } = new List<PhieuKiemKho>();

    public virtual ICollection<PhieuNhapHang> PhieuNhapHangs { get; set; } = new List<PhieuNhapHang>();

    public virtual QuanLyNguoiDung? QuanLyNguoiDung { get; set; }

    public virtual TheThanhVien? TheThanhVien { get; set; }

    public virtual ICollection<ThichDanhGium> ThichDanhGia { get; set; } = new List<ThichDanhGium>();

    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();

    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}
