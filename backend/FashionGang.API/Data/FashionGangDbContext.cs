using System;
using System.Collections.Generic;
using FashionGang.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FashionGang.API.Data;

public partial class FashionGangDbContext : DbContext
{
    public FashionGangDbContext()
    {
    }

    public FashionGangDbContext(DbContextOptions<FashionGangDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<BienTheSanPham> BienTheSanPhams { get; set; }

    public virtual DbSet<CauHinhTrangChu> CauHinhTrangChus { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<ChiTietKiemKho> ChiTietKiemKhos { get; set; }

    public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

    public virtual DbSet<DanhGiaCuaHang> DanhGiaCuaHangs { get; set; }

    public virtual DbSet<DanhGiaDonHang> DanhGiaDonHangs { get; set; }

    public virtual DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<DonViVanChuyen> DonViVanChuyens { get; set; }

    public virtual DbSet<GiaoDichThanhToan> GiaoDichThanhToans { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }

    public virtual DbSet<HoaDonDienTu> HoaDonDienTus { get; set; }

    public virtual DbSet<Kho> Khos { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<LichSuDungVoucher> LichSuDungVouchers { get; set; }

    public virtual DbSet<LichSuGiaoHang> LichSuGiaoHangs { get; set; }

    public virtual DbSet<MauIn> MauIns { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<PhieuKiemKho> PhieuKiemKhos { get; set; }

    public virtual DbSet<PhieuNhapHang> PhieuNhapHangs { get; set; }

    public virtual DbSet<PhuongThucThanhToan> PhuongThucThanhToans { get; set; }

    public virtual DbSet<QuanLyNguoiDung> QuanLyNguoiDungs { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TheThanhVien> TheThanhViens { get; set; }

    public virtual DbSet<ThichDanhGium> ThichDanhGia { get; set; }

    public virtual DbSet<ThietLapCuaHang> ThietLapCuaHangs { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    public virtual DbSet<ThuocTinhSanPham> ThuocTinhSanPhams { get; set; }

    public virtual DbSet<YeuThich> YeuThiches { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_CI_AS");

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.HasKey(e => e.BannerId).HasName("PK__Banner__32E86A312266CB58");

            entity.ToTable("Banner");

            entity.Property(e => e.BannerId).HasColumnName("BannerID");
            entity.Property(e => e.DuongDanLien)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.HinhAnhMobile)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TieuDe).HasMaxLength(300);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
            entity.Property(e => e.ViTri)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("TrangChu");
        });

        modelBuilder.Entity<BienTheSanPham>(entity =>
        {
            entity.HasKey(e => e.BienTheId).HasName("PK__BienTheS__B57086229A0549AC");

            entity.ToTable("BienTheSanPham");

            entity.HasIndex(e => e.SanPhamId, "IX_BienThe_SanPham");

            entity.HasIndex(e => e.MaBienThe, "UQ__BienTheS__3987CEF4885DCCF4").IsUnique();

            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MaBienThe)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MaHex)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MauSac).HasMaxLength(50);
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.SanPham).WithMany(p => p.BienTheSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BienTheSa__SanPh__693CA210");
        });

        modelBuilder.Entity<CauHinhTrangChu>(entity =>
        {
            entity.HasKey(e => e.CauHinhId).HasName("PK__CauHinhT__9313B44013369247");

            entity.ToTable("CauHinhTrangChu");

            entity.HasIndex(e => e.KhoaConfig, "UQ__CauHinhT__BAE495B0F85A2177").IsUnique();

            entity.Property(e => e.CauHinhId).HasColumnName("CauHinhID");
            entity.Property(e => e.KhoaConfig)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LoaiDuLieu)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Text");
            entity.Property(e => e.MoTa).HasMaxLength(300);
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiCapNhatId).HasColumnName("NguoiCapNhatID");

            entity.HasOne(d => d.NguoiCapNhat).WithMany(p => p.CauHinhTrangChus)
                .HasForeignKey(d => d.NguoiCapNhatId)
                .HasConstraintName("FK__CauHinhTr__Nguoi__0A688BB1");
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.ChiTietId).HasName("PK__ChiTietD__B117E9EA67EB5584");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.ChiTietId).HasColumnName("ChiTietID");
            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MauSac).HasMaxLength(50);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.TenSanPham).HasMaxLength(300);
            entity.Property(e => e.ThanhTien)
                .HasComputedColumnSql("([DonGia]*[SoLuong])", true)
                .HasColumnType("decimal(29, 2)");

            entity.HasOne(d => d.BienThe).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.BienTheId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__BienT__3864608B");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__DonHa__37703C52");
        });

        modelBuilder.Entity<ChiTietKiemKho>(entity =>
        {
            entity.HasKey(e => e.ChiTietKiemId).HasName("PK__ChiTietK__EE2699E450B34F4D");

            entity.ToTable("ChiTietKiemKho");

            entity.Property(e => e.ChiTietKiemId).HasColumnName("ChiTietKiemID");
            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.ChenhLech).HasComputedColumnSql("([SoLuongThucTe]-[SoLuongHeThong])", true);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.PhieuKiemId).HasColumnName("PhieuKiemID");

            entity.HasOne(d => d.BienThe).WithMany(p => p.ChiTietKiemKhos)
                .HasForeignKey(d => d.BienTheId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietKi__BienT__0D7A0286");

            entity.HasOne(d => d.PhieuKiem).WithMany(p => p.ChiTietKiemKhos)
                .HasForeignKey(d => d.PhieuKiemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietKi__Phieu__0C85DE4D");
        });

        modelBuilder.Entity<ChiTietPhieuNhap>(entity =>
        {
            entity.HasKey(e => e.ChiTietNhapId).HasName("PK__ChiTietP__C4CE1A4512E7A759");

            entity.ToTable("ChiTietPhieuNhap");

            entity.Property(e => e.ChiTietNhapId).HasColumnName("ChiTietNhapID");
            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.DonGiaNhap).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PhieuNhapId).HasColumnName("PhieuNhapID");
            entity.Property(e => e.ThanhTien)
                .HasComputedColumnSql("([SoLuong]*[DonGiaNhap])", true)
                .HasColumnType("decimal(29, 2)");

            entity.HasOne(d => d.BienThe).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.BienTheId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietPh__BienT__02084FDA");

            entity.HasOne(d => d.PhieuNhap).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.PhieuNhapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietPh__Phieu__01142BA1");
        });

        modelBuilder.Entity<DanhGiaCuaHang>(entity =>
        {
            entity.HasKey(e => e.DanhGiaId).HasName("PK__DanhGiaC__52C0CA2579DA0A50");

            entity.ToTable("DanhGiaCuaHang");

            entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(2000);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TieuDe).HasMaxLength(200);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ChoDuyet");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DanhGiaCuaHangs)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGiaCu__TaiKh__72910220");
        });

        modelBuilder.Entity<DanhGiaDonHang>(entity =>
        {
            entity.HasKey(e => e.DanhGiaId).HasName("PK__DanhGiaD__52C0CA2558754552");

            entity.ToTable("DanhGiaDonHang");

            entity.HasIndex(e => e.DonHangId, "UQ__DanhGiaD__D159F4DF928E0B3A").IsUnique();

            entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(1000);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.DonHang).WithOne(p => p.DanhGiaDonHang)
                .HasForeignKey<DanhGiaDonHang>(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGiaDo__DonHa__6BE40491");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DanhGiaDonHangs)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGiaDo__TaiKh__6CD828CA");
        });

        modelBuilder.Entity<DanhGiaSanPham>(entity =>
        {
            entity.HasKey(e => e.DanhGiaId).HasName("PK__DanhGiaS__52C0CA2524142689");

            entity.ToTable("DanhGiaSanPham");

            entity.HasIndex(e => new { e.SanPhamId, e.TrangThai }, "IX_DanhGia_SanPham");

            entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(2000);
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TieuDe).HasMaxLength(200);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ChoDuyet");

            entity.HasOne(d => d.DonHang).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK__DanhGiaSa__DonHa__5D95E53A");

            entity.HasOne(d => d.SanPham).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGiaSa__SanPh__5BAD9CC8");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGiaSa__TaiKh__5CA1C101");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.DanhMucId).HasName("PK__DanhMuc__1C53BA7B8CAF89E8");

            entity.ToTable("DanhMuc");

            entity.HasIndex(e => e.Slug, "UQ__DanhMuc__BC7B5FB617142A71").IsUnique();

            entity.Property(e => e.DanhMucId).HasColumnName("DanhMucID");
            entity.Property(e => e.DanhMucChaId).HasColumnName("DanhMucChaID");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(1000);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Slug)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.TenDanhMuc).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.DanhMucCha).WithMany(p => p.InverseDanhMucCha)
                .HasForeignKey(d => d.DanhMucChaId)
                .HasConstraintName("FK__DanhMuc__DanhMuc__5070F446");
        });

        modelBuilder.Entity<DiaChiGiaoHang>(entity =>
        {
            entity.HasKey(e => e.DiaChiId).HasName("PK__DiaChiGi__94E668E6B5F17B00");

            entity.ToTable("DiaChiGiaoHang");

            entity.Property(e => e.DiaChiId).HasColumnName("DiaChiID");
            entity.Property(e => e.DiaChiCuThe).HasMaxLength(500);
            entity.Property(e => e.HoTenNguoiNhan).HasMaxLength(150);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongXa).HasMaxLength(100);
            entity.Property(e => e.QuanHuyen).HasMaxLength(100);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TinhThanh).HasMaxLength(100);

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DiaChiGiaoHangs)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DiaChiGia__TaiKh__4AB81AF0");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.DonHangId).HasName("PK__DonHang__D159F4DEF29E69E1");

            entity.ToTable("DonHang");

            entity.HasIndex(e => e.NgayDatHang, "IX_DonHang_NgayDat").IsDescending();

            entity.HasIndex(e => e.TaiKhoanId, "IX_DonHang_TaiKhoan");

            entity.HasIndex(e => e.TrangThaiDonHang, "IX_DonHang_TrangThai");

            entity.HasIndex(e => e.MaDonHang, "UQ__DonHang__129584ACBCCA6AA3").IsUnique();

            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.DiaChiGiao).HasMaxLength(500);
            entity.Property(e => e.DonViVanChuyenId).HasColumnName("DonViVanChuyenID");
            entity.Property(e => e.GhiChu).HasMaxLength(1000);
            entity.Property(e => e.GiamGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.KhuyenMaiId).HasColumnName("KhuyenMaiID");
            entity.Property(e => e.MaDonHang)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaVanDon)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayDatHang)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhiVanChuyen).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PhuongThucId).HasColumnName("PhuongThucID");
            entity.Property(e => e.PhuongXa).HasMaxLength(100);
            entity.Property(e => e.QuanHuyen).HasMaxLength(100);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TamTinh).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenNguoiNhan).HasMaxLength(150);
            entity.Property(e => e.TinhThanh).HasMaxLength(100);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiDonHang)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("ChoDuyet");
            entity.Property(e => e.TrangThaiThanhToan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ChuaThanhToan");

            entity.HasOne(d => d.DonViVanChuyen).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.DonViVanChuyenId)
                .HasConstraintName("FK__DonHang__DonViVa__2EDAF651");

            entity.HasOne(d => d.KhuyenMai).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.KhuyenMaiId)
                .HasConstraintName("FK__DonHang__KhuyenM__2CF2ADDF");

            entity.HasOne(d => d.PhuongThuc).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.PhuongThucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DonHang__PhuongT__2DE6D218");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.TaiKhoanId)
                .HasConstraintName("FK__DonHang__TaiKhoa__2A164134");
        });

        modelBuilder.Entity<DonViVanChuyen>(entity =>
        {
            entity.HasKey(e => e.DonViId).HasName("PK__DonViVan__1CB885779DD0C6C9");

            entity.ToTable("DonViVanChuyen");

            entity.HasIndex(e => e.MaDonVi, "UQ__DonViVan__DDA5A6CE3BE8F921").IsUnique();

            entity.Property(e => e.DonViId).HasColumnName("DonViID");
            entity.Property(e => e.Logo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MaDonVi)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhiVanChuyen).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenDonVi).HasMaxLength(200);
            entity.Property(e => e.ThoiGianGiaoTb)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ThoiGianGiaoTB");
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<GiaoDichThanhToan>(entity =>
        {
            entity.HasKey(e => e.GiaoDichId).HasName("PK__GiaoDich__D8D14B31F93C2A68");

            entity.ToTable("GiaoDichThanhToan");

            entity.Property(e => e.GiaoDichId).HasColumnName("GiaoDichID");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.MaGiaoDich)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NgayGiaoDich)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongThucId).HasColumnName("PhuongThucID");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("DangXuLy");

            entity.HasOne(d => d.DonHang).WithMany(p => p.GiaoDichThanhToans)
                .HasForeignKey(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GiaoDichT__DonHa__3B40CD36");

            entity.HasOne(d => d.PhuongThuc).WithMany(p => p.GiaoDichThanhToans)
                .HasForeignKey(d => d.PhuongThucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GiaoDichT__Phuon__3C34F16F");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.GioHangId).HasName("PK__GioHang__4242280DD724FF8A");

            entity.ToTable("GioHang");

            entity.HasIndex(e => e.TaiKhoanId, "IX_GioHang_TaiKhoan");

            entity.Property(e => e.GioHangId).HasColumnName("GioHangID");
            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SessionId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SessionID");
            entity.Property(e => e.SoLuong).HasDefaultValue(1);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.BienThe).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.BienTheId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GioHang__BienThe__503BEA1C");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.TaiKhoanId)
                .HasConstraintName("FK__GioHang__TaiKhoa__4F47C5E3");
        });

        modelBuilder.Entity<HinhAnhSanPham>(entity =>
        {
            entity.HasKey(e => e.HinhAnhId).HasName("PK__HinhAnhS__8EF32B7B1245E54B");

            entity.ToTable("HinhAnhSanPham");

            entity.Property(e => e.HinhAnhId).HasColumnName("HinhAnhID");
            entity.Property(e => e.AltText).HasMaxLength(300);
            entity.Property(e => e.BienTheId).HasColumnName("BienTheID");
            entity.Property(e => e.DuongDan)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

            entity.HasOne(d => d.BienThe).WithMany(p => p.HinhAnhSanPhams)
                .HasForeignKey(d => d.BienTheId)
                .HasConstraintName("FK__HinhAnhSa__BienT__6EF57B66");

            entity.HasOne(d => d.SanPham).WithMany(p => p.HinhAnhSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HinhAnhSa__SanPh__6E01572D");
        });

        modelBuilder.Entity<HoaDonDienTu>(entity =>
        {
            entity.HasKey(e => e.HoaDonId).HasName("PK__HoaDonDi__6956CE695896846B");

            entity.ToTable("HoaDonDienTu");

            entity.HasIndex(e => e.MaHoaDon, "UQ__HoaDonDi__835ED13AC4E7E4B7").IsUnique();

            entity.HasIndex(e => e.DonHangId, "UQ__HoaDonDi__D159F4DFDF876B69").IsUnique();

            entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");
            entity.Property(e => e.DiaChiCongTy).HasMaxLength(500);
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.DuongDanFile)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.EmailNhanHoaDon)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MaHoaDon)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaSoThue)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NgayXuatHoaDon)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenCongTy).HasMaxLength(200);
            entity.Property(e => e.TongTienChuaVat)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TongTienChuaVAT");
            entity.Property(e => e.TongTienCoVat)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TongTienCoVAT");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("DaXuat");
            entity.Property(e => e.Vat)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("VAT");

            entity.HasOne(d => d.DonHang).WithOne(p => p.HoaDonDienTu)
                .HasForeignKey<HoaDonDienTu>(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoaDonDie__DonHa__489AC854");
        });

        modelBuilder.Entity<Kho>(entity =>
        {
            entity.HasKey(e => e.KhoId).HasName("PK__Kho__C29CB7FFA8DFF9BF");

            entity.ToTable("Kho");

            entity.Property(e => e.KhoId).HasColumnName("KhoID");
            entity.Property(e => e.DiaChi).HasMaxLength(500);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiPhuTrach).HasMaxLength(150);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenKho).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.KhuyenMaiId).HasName("PK__KhuyenMa__820D747762EB1BB2");

            entity.ToTable("KhuyenMai");

            entity.HasIndex(e => e.MaVoucher, "IX_KhuyenMai_MaVoucher");

            entity.HasIndex(e => e.MaVoucher, "UQ__KhuyenMa__0AAC5B101EE3DE58").IsUnique();

            entity.Property(e => e.KhuyenMaiId).HasColumnName("KhuyenMaiID");
            entity.Property(e => e.ApDungChoHang)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ToanBo");
            entity.Property(e => e.DonHangToiThieu).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GiaTri).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GiaTriToiDa).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GioiHanMoiUser).HasDefaultValue(1);
            entity.Property(e => e.LoaiKhuyenMai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaVoucher)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(1000);
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenKhuyenMai).HasMaxLength(300);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<LichSuDungVoucher>(entity =>
        {
            entity.HasKey(e => e.LichSuId).HasName("PK__LichSuDu__CD0C1E3B31515B41");

            entity.ToTable("LichSuDungVoucher");

            entity.Property(e => e.LichSuId).HasColumnName("LichSuID");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.KhuyenMaiId).HasColumnName("KhuyenMaiID");
            entity.Property(e => e.NgayDung)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.DonHang).WithMany(p => p.LichSuDungVouchers)
                .HasForeignKey(d => d.DonHangId)
                .HasConstraintName("FK_LichSuVoucher_DonHang");

            entity.HasOne(d => d.KhuyenMai).WithMany(p => p.LichSuDungVouchers)
                .HasForeignKey(d => d.KhuyenMaiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LichSuDun__Khuye__1AD3FDA4");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.LichSuDungVouchers)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LichSuDun__TaiKh__1BC821DD");
        });

        modelBuilder.Entity<LichSuGiaoHang>(entity =>
        {
            entity.HasKey(e => e.LichSuId).HasName("PK__LichSuGi__CD0C1E3BC5D7D6EB");

            entity.ToTable("LichSuGiaoHang");

            entity.Property(e => e.LichSuId).HasColumnName("LichSuID");
            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.NguoiCapNhatId).HasColumnName("NguoiCapNhatID");
            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasMaxLength(200);
            entity.Property(e => e.ViTriHienTai).HasMaxLength(300);

            entity.HasOne(d => d.DonHang).WithMany(p => p.LichSuGiaoHangs)
                .HasForeignKey(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LichSuGia__DonHa__41EDCAC5");

            entity.HasOne(d => d.NguoiCapNhat).WithMany(p => p.LichSuGiaoHangs)
                .HasForeignKey(d => d.NguoiCapNhatId)
                .HasConstraintName("FK__LichSuGia__Nguoi__42E1EEFE");
        });

        modelBuilder.Entity<MauIn>(entity =>
        {
            entity.HasKey(e => e.MauInId).HasName("PK__MauIn__3438759F98985C50");

            entity.ToTable("MauIn");

            entity.Property(e => e.MauInId).HasColumnName("MauInID");
            entity.Property(e => e.LoaiMau)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDungHtml).HasColumnName("NoiDungHTML");
            entity.Property(e => e.TenMau).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.NhaCungCapId).HasName("PK__NhaCungC__8B89172792D2822D");

            entity.ToTable("NhaCungCap");

            entity.Property(e => e.NhaCungCapId).HasColumnName("NhaCungCapID");
            entity.Property(e => e.DiaChi).HasMaxLength(500);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.GhiChu).HasMaxLength(1000);
            entity.Property(e => e.MaSoThue)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiLienHe).HasMaxLength(150);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenNhaCungCap).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<PhieuKiemKho>(entity =>
        {
            entity.HasKey(e => e.PhieuKiemId).HasName("PK__PhieuKie__434BAD5A42AD0793");

            entity.ToTable("PhieuKiemKho");

            entity.HasIndex(e => e.MaPhieuKiem, "UQ__PhieuKie__F986232CFEEFC2BE").IsUnique();

            entity.Property(e => e.PhieuKiemId).HasColumnName("PhieuKiemID");
            entity.Property(e => e.GhiChu).HasMaxLength(1000);
            entity.Property(e => e.KhoId).HasColumnName("KhoID");
            entity.Property(e => e.MaPhieuKiem)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NgayKiem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiKiemId).HasColumnName("NguoiKiemID");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("DangKiem");

            entity.HasOne(d => d.Kho).WithMany(p => p.PhieuKiemKhos)
                .HasForeignKey(d => d.KhoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PhieuKiem__KhoID__05D8E0BE");

            entity.HasOne(d => d.NguoiKiem).WithMany(p => p.PhieuKiemKhos)
                .HasForeignKey(d => d.NguoiKiemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PhieuKiem__Nguoi__06CD04F7");
        });

        modelBuilder.Entity<PhieuNhapHang>(entity =>
        {
            entity.HasKey(e => e.PhieuNhapId).HasName("PK__PhieuNha__DE3A3882439971A2");

            entity.ToTable("PhieuNhapHang");

            entity.HasIndex(e => e.MaPhieuNhap, "UQ__PhieuNha__1470EF3A62A9F068").IsUnique();

            entity.Property(e => e.PhieuNhapId).HasColumnName("PhieuNhapID");
            entity.Property(e => e.GhiChu).HasMaxLength(1000);
            entity.Property(e => e.KhoId).HasColumnName("KhoID");
            entity.Property(e => e.MaPhieuNhap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NgayNhap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiTaoId).HasColumnName("NguoiTaoID");
            entity.Property(e => e.NhaCungCapId).HasColumnName("NhaCungCapID");
            entity.Property(e => e.TongTienHang).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("NhapKho");

            entity.HasOne(d => d.Kho).WithMany(p => p.PhieuNhapHangs)
                .HasForeignKey(d => d.KhoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PhieuNhap__KhoID__787EE5A0");

            entity.HasOne(d => d.NguoiTao).WithMany(p => p.PhieuNhapHangs)
                .HasForeignKey(d => d.NguoiTaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PhieuNhap__Nguoi__7A672E12");

            entity.HasOne(d => d.NhaCungCap).WithMany(p => p.PhieuNhapHangs)
                .HasForeignKey(d => d.NhaCungCapId)
                .HasConstraintName("FK__PhieuNhap__NhaCu__797309D9");
        });

        modelBuilder.Entity<PhuongThucThanhToan>(entity =>
        {
            entity.HasKey(e => e.PhuongThucId).HasName("PK__PhuongTh__1E306C03126ADF77");

            entity.ToTable("PhuongThucThanhToan");

            entity.HasIndex(e => e.MaPhuongThuc, "UQ__PhuongTh__35F7404F8D727D7D").IsUnique();

            entity.Property(e => e.PhuongThucId).HasColumnName("PhuongThucID");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MaPhuongThuc)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.TenPhuongThuc).HasMaxLength(100);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });

        modelBuilder.Entity<QuanLyNguoiDung>(entity =>
        {
            entity.HasKey(e => e.QuanLyId).HasName("PK__QuanLyNg__926717F707018E58");

            entity.ToTable("QuanLyNguoiDung");

            entity.HasIndex(e => e.TaiKhoanId, "UQ__QuanLyNg__9A124B642F44E57E").IsUnique();

            entity.Property(e => e.QuanLyId).HasColumnName("QuanLyID");
            entity.Property(e => e.ChucVu).HasMaxLength(100);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PhongBan).HasMaxLength(100);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.TaiKhoan).WithOne(p => p.QuanLyNguoiDung)
                .HasForeignKey<QuanLyNguoiDung>(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__QuanLyNgu__TaiKh__3F466844");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.SanPhamId).HasName("PK__SanPham__05180FF477264310");

            entity.ToTable("SanPham");

            entity.HasIndex(e => e.DanhMucId, "IX_SanPham_DanhMuc");

            entity.HasIndex(e => e.TrangThai, "IX_SanPham_TrangThai");

            entity.HasIndex(e => e.Slug, "UQ__SanPham__BC7B5FB6E56C73E6").IsUnique();

            entity.HasIndex(e => e.MaSanPham, "UQ__SanPham__FAC7442C0E727EB6").IsUnique();

            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.DanhMucId).HasColumnName("DanhMucID");
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.GiaGoc).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaSanPham)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MoTaNgan).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NhaCungCapId).HasColumnName("NhaCungCapID");
            entity.Property(e => e.Slug)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TenSanPham).HasMaxLength(300);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("DangBan");

            entity.HasOne(d => d.DanhMuc).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.DanhMucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPham__DanhMuc__5BE2A6F2");

            entity.HasOne(d => d.NhaCungCap).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.NhaCungCapId)
                .HasConstraintName("FK__SanPham__NhaCung__5CD6CB2B");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.TaiKhoanId).HasName("PK__TaiKhoan__9A124B65E55B3A08");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.Email, "UQ__TaiKhoan__A9D10534A211C170").IsUnique();

            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.AnhDaiDien)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(150);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("KhachHang");
        });

        modelBuilder.Entity<TheThanhVien>(entity =>
        {
            entity.HasKey(e => e.TheId).HasName("PK__TheThanh__2AC8EFF93C7D7499");

            entity.ToTable("TheThanhVien");

            entity.HasIndex(e => e.TaiKhoanId, "UQ__TheThanh__9A124B64A750105C").IsUnique();

            entity.Property(e => e.TheId).HasColumnName("TheID");
            entity.Property(e => e.HangThe)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Dong");
            entity.Property(e => e.NgayCapThe).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TongChiTieu).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.TaiKhoan).WithOne(p => p.TheThanhVien)
                .HasForeignKey<TheThanhVien>(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TheThanhV__TaiKh__4316F928");
        });

        modelBuilder.Entity<ThichDanhGium>(entity =>
        {
            entity.HasKey(e => e.ThichId).HasName("PK__ThichDan__D7AEC3D444163D36");

            entity.HasIndex(e => new { e.DanhGiaId, e.TaiKhoanId }, "UQ_ThichDanhGia").IsUnique();

            entity.Property(e => e.ThichId).HasColumnName("ThichID");
            entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");
            entity.Property(e => e.NgayThich)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.DanhGia).WithMany(p => p.ThichDanhGia)
                .HasForeignKey(d => d.DanhGiaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThichDanh__DanhG__662B2B3B");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.ThichDanhGia)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThichDanh__TaiKh__671F4F74");
        });

        modelBuilder.Entity<ThietLapCuaHang>(entity =>
        {
            entity.HasKey(e => e.ThietLapId).HasName("PK__ThietLap__0566408B7B1717BA");

            entity.ToTable("ThietLapCuaHang");

            entity.Property(e => e.ThietLapId).HasColumnName("ThietLapID");
            entity.Property(e => e.DiaChi).HasMaxLength(500);
            entity.Property(e => e.DonViTienTe)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("VND");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Facebook)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Favicon)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Instagram)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Logo)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MaSoThue)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MetaDescription).HasMaxLength(500);
            entity.Property(e => e.MetaTitle).HasMaxLength(200);
            entity.Property(e => e.MoTaNgan).HasMaxLength(500);
            entity.Property(e => e.NgayCapNhat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenCuaHang)
                .HasMaxLength(200)
                .HasDefaultValue("FashionGang");
            entity.Property(e => e.TikTok)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.YouTube)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Zalo)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.ThongBaoId).HasName("PK__ThongBao__6E51A53BC1CF4B00");

            entity.ToTable("ThongBao");

            entity.HasIndex(e => new { e.TaiKhoanId, e.DaDoc }, "IX_ThongBao_TaiKhoan");

            entity.Property(e => e.ThongBaoId).HasColumnName("ThongBaoID");
            entity.Property(e => e.DuongDanLien)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LoaiThongBao)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("HeThong");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(1000);
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.TieuDe).HasMaxLength(300);

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThongBao__TaiKho__793DFFAF");
        });

        modelBuilder.Entity<ThuocTinhSanPham>(entity =>
        {
            entity.HasKey(e => e.ThuocTinhId).HasName("PK__ThuocTin__3E8FF1EEAD0FD2CC");

            entity.ToTable("ThuocTinhSanPham");

            entity.Property(e => e.ThuocTinhId).HasColumnName("ThuocTinhID");
            entity.Property(e => e.GiaTri).HasMaxLength(300);
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.TenThuocTinh).HasMaxLength(100);

            entity.HasOne(d => d.SanPham).WithMany(p => p.ThuocTinhSanPhams)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThuocTinh__SanPh__6477ECF3");
        });

        modelBuilder.Entity<YeuThich>(entity =>
        {
            entity.HasKey(e => e.YeuThichId).HasName("PK__YeuThich__AEB3FEFCDBE09AC5");

            entity.ToTable("YeuThich");

            entity.HasIndex(e => new { e.TaiKhoanId, e.SanPhamId }, "UQ_YeuThich").IsUnique();

            entity.Property(e => e.YeuThichId).HasColumnName("YeuThichID");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");

            entity.HasOne(d => d.SanPham).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuThich__SanPha__57DD0BE4");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.TaiKhoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuThich__TaiKho__56E8E7AB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
