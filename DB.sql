USE [FashionGang]
GO
/****** Object:  Table [dbo].[Banner]    Script Date: 6/16/2026 11:51:53 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Banner](
	[BannerID] [int] IDENTITY(1,1) NOT NULL,
	[TieuDe] [nvarchar](300) NULL,
	[MoTa] [nvarchar](500) NULL,
	[HinhAnh] [varchar](500) NOT NULL,
	[HinhAnhMobile] [varchar](500) NULL,
	[DuongDanLien] [varchar](500) NULL,
	[ViTri] [varchar](30) NOT NULL,
	[ThuTu] [int] NOT NULL,
	[NgayBatDau] [datetime] NULL,
	[NgayKetThuc] [datetime] NULL,
	[TrangThai] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BannerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BienTheSanPham]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BienTheSanPham](
	[BienTheID] [int] IDENTITY(1,1) NOT NULL,
	[SanPhamID] [int] NOT NULL,
	[MaBienThe] [varchar](100) NOT NULL,
	[Size] [nvarchar](50) NULL,
	[MauSac] [nvarchar](50) NULL,
	[MaHex] [varchar](10) NULL,
	[GiaBan] [decimal](18, 2) NULL,
	[SoLuongTon] [int] NOT NULL,
	[HinhAnh] [varchar](500) NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BienTheID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CauHinhTrangChu]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CauHinhTrangChu](
	[CauHinhID] [int] IDENTITY(1,1) NOT NULL,
	[KhoaConfig] [varchar](100) NOT NULL,
	[GiaTriConfig] [nvarchar](max) NOT NULL,
	[MoTa] [nvarchar](300) NULL,
	[LoaiDuLieu] [varchar](20) NOT NULL,
	[NgayCapNhat] [datetime] NOT NULL,
	[NguoiCapNhatID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[CauHinhID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietDonHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietDonHang](
	[ChiTietID] [int] IDENTITY(1,1) NOT NULL,
	[DonHangID] [int] NOT NULL,
	[BienTheID] [int] NOT NULL,
	[TenSanPham] [nvarchar](300) NOT NULL,
	[Size] [nvarchar](50) NULL,
	[MauSac] [nvarchar](50) NULL,
	[HinhAnh] [varchar](500) NULL,
	[DonGia] [decimal](18, 2) NOT NULL,
	[SoLuong] [int] NOT NULL,
	[ThanhTien]  AS ([DonGia]*[SoLuong]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[ChiTietID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietKiemKho]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietKiemKho](
	[ChiTietKiemID] [int] IDENTITY(1,1) NOT NULL,
	[PhieuKiemID] [int] NOT NULL,
	[BienTheID] [int] NOT NULL,
	[SoLuongHeThong] [int] NOT NULL,
	[SoLuongThucTe] [int] NOT NULL,
	[ChenhLech]  AS ([SoLuongThucTe]-[SoLuongHeThong]) PERSISTED,
	[GhiChu] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[ChiTietKiemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietPhieuNhap]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[ChiTietNhapID] [int] IDENTITY(1,1) NOT NULL,
	[PhieuNhapID] [int] NOT NULL,
	[BienTheID] [int] NOT NULL,
	[SoLuong] [int] NOT NULL,
	[DonGiaNhap] [decimal](18, 2) NOT NULL,
	[ThanhTien]  AS ([SoLuong]*[DonGiaNhap]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[ChiTietNhapID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DanhGiaCuaHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhGiaCuaHang](
	[DanhGiaID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[SoSao] [tinyint] NOT NULL,
	[TieuDe] [nvarchar](200) NULL,
	[NoiDung] [nvarchar](2000) NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[NgayDanhGia] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DanhGiaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DanhGiaDonHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhGiaDonHang](
	[DanhGiaID] [int] IDENTITY(1,1) NOT NULL,
	[DonHangID] [int] NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[SoSaoGiaoHang] [tinyint] NULL,
	[SoSaoDongGoi] [tinyint] NULL,
	[NoiDung] [nvarchar](1000) NULL,
	[NgayDanhGia] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DanhGiaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DanhGiaSanPham]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhGiaSanPham](
	[DanhGiaID] [int] IDENTITY(1,1) NOT NULL,
	[SanPhamID] [int] NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[DonHangID] [int] NULL,
	[SoSao] [tinyint] NOT NULL,
	[TieuDe] [nvarchar](200) NULL,
	[NoiDung] [nvarchar](2000) NULL,
	[HinhAnh] [nvarchar](max) NULL,
	[DaXacMinh] [bit] NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[NgayDanhGia] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DanhGiaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DanhMuc]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhMuc](
	[DanhMucID] [int] IDENTITY(1,1) NOT NULL,
	[TenDanhMuc] [nvarchar](200) NOT NULL,
	[Slug] [varchar](200) NOT NULL,
	[DanhMucChaID] [int] NULL,
	[MoTa] [nvarchar](1000) NULL,
	[HinhAnh] [varchar](500) NULL,
	[ThuTuHienThi] [int] NOT NULL,
	[TrangThai] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DanhMucID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DiaChiGiaoHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DiaChiGiaoHang](
	[DiaChiID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[HoTenNguoiNhan] [nvarchar](150) NOT NULL,
	[SoDienThoai] [varchar](20) NOT NULL,
	[TinhThanh] [nvarchar](100) NOT NULL,
	[QuanHuyen] [nvarchar](100) NOT NULL,
	[PhuongXa] [nvarchar](100) NOT NULL,
	[DiaChiCuThe] [nvarchar](500) NOT NULL,
	[LaMacDinh] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DiaChiID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DonHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DonHang](
	[DonHangID] [int] IDENTITY(1,1) NOT NULL,
	[MaDonHang] [varchar](50) NOT NULL,
	[TaiKhoanID] [int] NULL,
	[TenNguoiNhan] [nvarchar](150) NOT NULL,
	[SoDienThoai] [varchar](20) NOT NULL,
	[DiaChiGiao] [nvarchar](500) NOT NULL,
	[TinhThanh] [nvarchar](100) NOT NULL,
	[QuanHuyen] [nvarchar](100) NOT NULL,
	[PhuongXa] [nvarchar](100) NOT NULL,
	[TamTinh] [decimal](18, 2) NOT NULL,
	[PhiVanChuyen] [decimal](18, 2) NOT NULL,
	[GiamGia] [decimal](18, 2) NOT NULL,
	[TongTien] [decimal](18, 2) NOT NULL,
	[KhuyenMaiID] [int] NULL,
	[PhuongThucID] [int] NOT NULL,
	[DonViVanChuyenID] [int] NULL,
	[MaVanDon] [varchar](100) NULL,
	[TrangThaiDonHang] [varchar](30) NOT NULL,
	[TrangThaiThanhToan] [varchar](20) NOT NULL,
	[GhiChu] [nvarchar](1000) NULL,
	[NgayDatHang] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[DonHangID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DonViVanChuyen]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DonViVanChuyen](
	[DonViID] [int] IDENTITY(1,1) NOT NULL,
	[TenDonVi] [nvarchar](200) NOT NULL,
	[MaDonVi] [varchar](50) NOT NULL,
	[Logo] [varchar](500) NULL,
	[PhiVanChuyen] [decimal](18, 2) NOT NULL,
	[ThoiGianGiaoTB] [varchar](100) NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DonViID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GiaoDichThanhToan]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GiaoDichThanhToan](
	[GiaoDichID] [int] IDENTITY(1,1) NOT NULL,
	[DonHangID] [int] NOT NULL,
	[MaGiaoDich] [varchar](100) NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[PhuongThucID] [int] NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[DuLieuPhanHoi] [nvarchar](max) NULL,
	[NgayGiaoDich] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GiaoDichID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GioHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GioHang](
	[GioHangID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NULL,
	[SessionID] [varchar](100) NULL,
	[BienTheID] [int] NOT NULL,
	[SoLuong] [int] NOT NULL,
	[NgayThem] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[GioHangID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HinhAnhSanPham]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HinhAnhSanPham](
	[HinhAnhID] [int] IDENTITY(1,1) NOT NULL,
	[SanPhamID] [int] NOT NULL,
	[BienTheID] [int] NULL,
	[DuongDan] [varchar](500) NOT NULL,
	[AltText] [nvarchar](300) NULL,
	[LaAnhChinh] [bit] NOT NULL,
	[ThuTu] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[HinhAnhID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HoaDonDienTu]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoaDonDienTu](
	[HoaDonID] [int] IDENTITY(1,1) NOT NULL,
	[DonHangID] [int] NOT NULL,
	[MaHoaDon] [varchar](50) NOT NULL,
	[NgayXuatHoaDon] [datetime] NOT NULL,
	[TenCongTy] [nvarchar](200) NULL,
	[MaSoThue] [varchar](50) NULL,
	[DiaChiCongTy] [nvarchar](500) NULL,
	[EmailNhanHoaDon] [varchar](255) NULL,
	[TongTienChuaVAT] [decimal](18, 2) NOT NULL,
	[VAT] [decimal](5, 2) NOT NULL,
	[TongTienCoVAT] [decimal](18, 2) NOT NULL,
	[DuongDanFile] [varchar](500) NULL,
	[TrangThai] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[HoaDonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kho]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kho](
	[KhoID] [int] IDENTITY(1,1) NOT NULL,
	[TenKho] [nvarchar](200) NOT NULL,
	[DiaChi] [nvarchar](500) NULL,
	[NguoiPhuTrach] [nvarchar](150) NULL,
	[SoDienThoai] [varchar](20) NULL,
	[TrangThai] [bit] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KhoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KhuyenMai]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KhuyenMai](
	[KhuyenMaiID] [int] IDENTITY(1,1) NOT NULL,
	[TenKhuyenMai] [nvarchar](300) NOT NULL,
	[MaVoucher] [varchar](50) NULL,
	[LoaiKhuyenMai] [varchar](20) NOT NULL,
	[GiaTri] [decimal](18, 2) NOT NULL,
	[GiaTriToiDa] [decimal](18, 2) NULL,
	[DonHangToiThieu] [decimal](18, 2) NOT NULL,
	[SoLuongPhat] [int] NULL,
	[SoLuongDaDung] [int] NOT NULL,
	[GioiHanMoiUser] [int] NULL,
	[ApDungChoHang] [varchar](20) NOT NULL,
	[DanhMucApDung] [nvarchar](max) NULL,
	[SanPhamApDung] [nvarchar](max) NULL,
	[NgayBatDau] [datetime] NOT NULL,
	[NgayKetThuc] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
	[MoTa] [nvarchar](1000) NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[KhuyenMaiID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LichSuDungVoucher]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LichSuDungVoucher](
	[LichSuID] [int] IDENTITY(1,1) NOT NULL,
	[KhuyenMaiID] [int] NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[DonHangID] [int] NULL,
	[GiaTriGiam] [decimal](18, 2) NOT NULL,
	[NgayDung] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LichSuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LichSuGiaoHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LichSuGiaoHang](
	[LichSuID] [int] IDENTITY(1,1) NOT NULL,
	[DonHangID] [int] NOT NULL,
	[TrangThai] [nvarchar](200) NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[ViTriHienTai] [nvarchar](300) NULL,
	[NguoiCapNhatID] [int] NULL,
	[ThoiGian] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LichSuID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MauIn]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MauIn](
	[MauInID] [int] IDENTITY(1,1) NOT NULL,
	[TenMau] [nvarchar](200) NOT NULL,
	[LoaiMau] [varchar](30) NOT NULL,
	[NoiDungHTML] [nvarchar](max) NOT NULL,
	[LaMacDinh] [bit] NOT NULL,
	[TrangThai] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MauInID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NhaCungCap]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhaCungCap](
	[NhaCungCapID] [int] IDENTITY(1,1) NOT NULL,
	[TenNhaCungCap] [nvarchar](200) NOT NULL,
	[MaSoThue] [varchar](50) NULL,
	[DiaChi] [nvarchar](500) NULL,
	[Email] [varchar](255) NULL,
	[SoDienThoai] [varchar](20) NULL,
	[NguoiLienHe] [nvarchar](150) NULL,
	[TrangThai] [bit] NOT NULL,
	[GhiChu] [nvarchar](1000) NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[NhaCungCapID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhieuKiemKho]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuKiemKho](
	[PhieuKiemID] [int] IDENTITY(1,1) NOT NULL,
	[MaPhieuKiem] [varchar](50) NOT NULL,
	[KhoID] [int] NOT NULL,
	[NguoiKiemID] [int] NOT NULL,
	[NgayKiem] [datetime] NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[GhiChu] [nvarchar](1000) NULL,
PRIMARY KEY CLUSTERED 
(
	[PhieuKiemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhieuNhapHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuNhapHang](
	[PhieuNhapID] [int] IDENTITY(1,1) NOT NULL,
	[MaPhieuNhap] [varchar](50) NOT NULL,
	[KhoID] [int] NOT NULL,
	[NhaCungCapID] [int] NULL,
	[NguoiTaoID] [int] NOT NULL,
	[NgayNhap] [datetime] NOT NULL,
	[TongTienHang] [decimal](18, 2) NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[GhiChu] [nvarchar](1000) NULL,
PRIMARY KEY CLUSTERED 
(
	[PhieuNhapID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhuongThucThanhToan]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhuongThucThanhToan](
	[PhuongThucID] [int] IDENTITY(1,1) NOT NULL,
	[TenPhuongThuc] [nvarchar](100) NOT NULL,
	[MaPhuongThuc] [varchar](50) NOT NULL,
	[MoTa] [nvarchar](500) NULL,
	[HinhAnh] [varchar](500) NULL,
	[TrangThai] [bit] NOT NULL,
	[ThuTu] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[PhuongThucID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[QuanLyNguoiDung]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[QuanLyNguoiDung](
	[QuanLyID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[MaNhanVien] [varchar](50) NULL,
	[ChucVu] [nvarchar](100) NULL,
	[PhongBan] [nvarchar](100) NULL,
	[NgayVaoLam] [date] NULL,
	[GhiChu] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[QuanLyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SanPham]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SanPham](
	[SanPhamID] [int] IDENTITY(1,1) NOT NULL,
	[DanhMucID] [int] NOT NULL,
	[NhaCungCapID] [int] NULL,
	[TenSanPham] [nvarchar](300) NOT NULL,
	[Slug] [varchar](300) NOT NULL,
	[MaSanPham] [varchar](100) NOT NULL,
	[MoTaNgan] [nvarchar](500) NULL,
	[MoTaDai] [nvarchar](max) NULL,
	[GiaGoc] [decimal](18, 2) NOT NULL,
	[GiaBan] [decimal](18, 2) NOT NULL,
	[TrangThai] [varchar](20) NOT NULL,
	[NoiBat] [bit] NOT NULL,
	[LuotXem] [int] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[SanPhamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TaiKhoan]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaiKhoan](
	[TaiKhoanID] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](150) NOT NULL,
	[Email] [varchar](255) NOT NULL,
	[MatKhau] [varchar](255) NOT NULL,
	[SoDienThoai] [varchar](20) NULL,
	[VaiTro] [varchar](20) NOT NULL,
	[AnhDaiDien] [varchar](500) NULL,
	[TrangThai] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
	[NgayCapNhat] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[TaiKhoanID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TheThanhVien]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TheThanhVien](
	[TheID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[HangThe] [varchar](20) NOT NULL,
	[DiemTichLuy] [int] NOT NULL,
	[TongChiTieu] [decimal](18, 2) NOT NULL,
	[NgayCapThe] [date] NOT NULL,
	[NgayHetHan] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[TheID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThichDanhGia]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThichDanhGia](
	[ThichID] [int] IDENTITY(1,1) NOT NULL,
	[DanhGiaID] [int] NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[NgayThich] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ThichID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThietLapCuaHang]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThietLapCuaHang](
	[ThietLapID] [int] IDENTITY(1,1) NOT NULL,
	[TenCuaHang] [nvarchar](200) NOT NULL,
	[Logo] [varchar](500) NULL,
	[Favicon] [varchar](500) NULL,
	[Email] [varchar](255) NULL,
	[SoDienThoai] [varchar](20) NULL,
	[DiaChi] [nvarchar](500) NULL,
	[MoTaNgan] [nvarchar](500) NULL,
	[MetaTitle] [nvarchar](200) NULL,
	[MetaDescription] [nvarchar](500) NULL,
	[Facebook] [varchar](300) NULL,
	[Instagram] [varchar](300) NULL,
	[Zalo] [varchar](100) NULL,
	[TikTok] [varchar](300) NULL,
	[YouTube] [varchar](300) NULL,
	[MaSoThue] [varchar](50) NULL,
	[DonViTienTe] [varchar](10) NOT NULL,
	[NgayCapNhat] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ThietLapID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThongBao]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThongBao](
	[ThongBaoID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[TieuDe] [nvarchar](300) NOT NULL,
	[NoiDung] [nvarchar](1000) NOT NULL,
	[LoaiThongBao] [varchar](30) NOT NULL,
	[DuongDanLien] [varchar](500) NULL,
	[DaDoc] [bit] NOT NULL,
	[NgayTao] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ThongBaoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThuocTinhSanPham]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThuocTinhSanPham](
	[ThuocTinhID] [int] IDENTITY(1,1) NOT NULL,
	[SanPhamID] [int] NOT NULL,
	[TenThuocTinh] [nvarchar](100) NOT NULL,
	[GiaTri] [nvarchar](300) NOT NULL,
	[ThuTu] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ThuocTinhID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[YeuThich]    Script Date: 6/16/2026 11:51:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[YeuThich](
	[YeuThichID] [int] IDENTITY(1,1) NOT NULL,
	[TaiKhoanID] [int] NOT NULL,
	[SanPhamID] [int] NOT NULL,
	[NgayThem] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[YeuThichID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[DonViVanChuyen] ON 
GO
INSERT [dbo].[DonViVanChuyen] ([DonViID], [TenDonVi], [MaDonVi], [Logo], [PhiVanChuyen], [ThoiGianGiaoTB], [TrangThai]) VALUES (1, N'Giao Hàng Nhanh', N'GHN', NULL, CAST(25000.00 AS Decimal(18, 2)), N'1-2 ngày làm vi?c', 1)
GO
INSERT [dbo].[DonViVanChuyen] ([DonViID], [TenDonVi], [MaDonVi], [Logo], [PhiVanChuyen], [ThoiGianGiaoTB], [TrangThai]) VALUES (2, N'Giao Hàng Tiết Kiệm', N'GHTK', NULL, CAST(20000.00 AS Decimal(18, 2)), N'3-5 ngày làm vi?c', 1)
GO
INSERT [dbo].[DonViVanChuyen] ([DonViID], [TenDonVi], [MaDonVi], [Logo], [PhiVanChuyen], [ThoiGianGiaoTB], [TrangThai]) VALUES (3, N'Viettel Post', N'VIETTELPOST', NULL, CAST(22000.00 AS Decimal(18, 2)), N'2-4 ngày làm vi?c', 1)
GO
INSERT [dbo].[DonViVanChuyen] ([DonViID], [TenDonVi], [MaDonVi], [Logo], [PhiVanChuyen], [ThoiGianGiaoTB], [TrangThai]) VALUES (4, N'BEST Express', N'BEST', NULL, CAST(18000.00 AS Decimal(18, 2)), N'3-5 ngày làm vi?c', 1)
GO
SET IDENTITY_INSERT [dbo].[DonViVanChuyen] OFF
GO
SET IDENTITY_INSERT [dbo].[MauIn] ON 
GO
INSERT [dbo].[MauIn] ([MauInID], [TenMau], [LoaiMau], [NoiDungHTML], [LaMacDinh], [TrangThai], [NgayTao], [NgayCapNhat]) VALUES (1, N'Hóa đơn bán hàng mặc định', N'HoaDon', N'<html><body><h1>{{TenCuaHang}}</h1><p>Mã HĐ: {{MaHoaDon}}</p></body></html>', 1, 1, CAST(N'2026-06-07T22:33:36.080' AS DateTime), NULL)
GO
INSERT [dbo].[MauIn] ([MauInID], [TenMau], [LoaiMau], [NoiDungHTML], [LaMacDinh], [TrangThai], [NgayTao], [NgayCapNhat]) VALUES (2, N'Phiếu giao hàng mặc định', N'PhieuGiaoHang', N'<html><body><h1>PHIẾU GIAO HÀNG</h1><p>Mã ĐH: {{MaDonHang}}</p></body></html>', 1, 1, CAST(N'2026-06-07T22:33:36.080' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[MauIn] OFF
GO
SET IDENTITY_INSERT [dbo].[PhuongThucThanhToan] ON 
GO
INSERT [dbo].[PhuongThucThanhToan] ([PhuongThucID], [TenPhuongThuc], [MaPhuongThuc], [MoTa], [HinhAnh], [TrangThai], [ThuTu]) VALUES (1, N'Thanh toán khi nhận hàng', N'COD', N'Trả tiền mặt khi nhận hàng', NULL, 1, 1)
GO
INSERT [dbo].[PhuongThucThanhToan] ([PhuongThucID], [TenPhuongThuc], [MaPhuongThuc], [MoTa], [HinhAnh], [TrangThai], [ThuTu]) VALUES (2, N'VNPay', N'VNPAY', N'Thanh toán qua cổng VNPay', NULL, 1, 2)
GO
INSERT [dbo].[PhuongThucThanhToan] ([PhuongThucID], [TenPhuongThuc], [MaPhuongThuc], [MoTa], [HinhAnh], [TrangThai], [ThuTu]) VALUES (3, N'MoMo', N'MOMO', N'Thanh toán qua ví MoMo', NULL, 1, 3)
GO
INSERT [dbo].[PhuongThucThanhToan] ([PhuongThucID], [TenPhuongThuc], [MaPhuongThuc], [MoTa], [HinhAnh], [TrangThai], [ThuTu]) VALUES (4, N'ZaloPay', N'ZALOPAY', N'Thanh toán qua ZaloPay', NULL, 1, 4)
GO
INSERT [dbo].[PhuongThucThanhToan] ([PhuongThucID], [TenPhuongThuc], [MaPhuongThuc], [MoTa], [HinhAnh], [TrangThai], [ThuTu]) VALUES (5, N'Chuyển khoản ngân hàng', N'BANKING', N'Chuyển khoản trực tiếp', NULL, 1, 5)
GO
SET IDENTITY_INSERT [dbo].[PhuongThucThanhToan] OFF
GO
SET IDENTITY_INSERT [dbo].[TaiKhoan] ON 
GO
INSERT [dbo].[TaiKhoan] ([TaiKhoanID], [HoTen], [Email], [MatKhau], [SoDienThoai], [VaiTro], [AnhDaiDien], [TrangThai], [NgayTao], [NgayCapNhat]) VALUES (1, N'FashionGang Admin', N'admin@fashiongang.vn', N'$2a$10$examplehashplaceholderreplacewithrealbcrypthash', NULL, N'Admin', NULL, 1, CAST(N'2026-06-07T22:33:36.080' AS DateTime), NULL)
GO
SET IDENTITY_INSERT [dbo].[TaiKhoan] OFF
GO
SET IDENTITY_INSERT [dbo].[ThietLapCuaHang] ON 
GO
INSERT [dbo].[ThietLapCuaHang] ([ThietLapID], [TenCuaHang], [Logo], [Favicon], [Email], [SoDienThoai], [DiaChi], [MoTaNgan], [MetaTitle], [MetaDescription], [Facebook], [Instagram], [Zalo], [TikTok], [YouTube], [MaSoThue], [DonViTienTe], [NgayCapNhat]) VALUES (1, N'FashionGang', NULL, NULL, N'hello@fashiongang.vn', N'1900-xxxx', N'123 Đường Thời Trang, Quận 1, TP. Hồ Chí Minh', N'Thời trang trẻ - Phong cách riêng', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, N'VND', CAST(N'2026-06-07T22:33:36.080' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[ThietLapCuaHang] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__BienTheS__3987CEF4885DCCF4]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[BienTheSanPham] ADD UNIQUE NONCLUSTERED 
(
	[MaBienThe] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__CauHinhT__BAE495B0F85A2177]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[CauHinhTrangChu] ADD UNIQUE NONCLUSTERED 
(
	[KhoaConfig] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__DanhGiaD__D159F4DF928E0B3A]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[DanhGiaDonHang] ADD UNIQUE NONCLUSTERED 
(
	[DonHangID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__DanhMuc__BC7B5FB617142A71]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[DanhMuc] ADD UNIQUE NONCLUSTERED 
(
	[Slug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__DonHang__129584ACBCCA6AA3]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[DonHang] ADD UNIQUE NONCLUSTERED 
(
	[MaDonHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__DonViVan__DDA5A6CE3BE8F921]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[DonViVanChuyen] ADD UNIQUE NONCLUSTERED 
(
	[MaDonVi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__HoaDonDi__835ED13AC4E7E4B7]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[HoaDonDienTu] ADD UNIQUE NONCLUSTERED 
(
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__HoaDonDi__D159F4DFDF876B69]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[HoaDonDienTu] ADD UNIQUE NONCLUSTERED 
(
	[DonHangID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__KhuyenMa__0AAC5B101EE3DE58]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[KhuyenMai] ADD UNIQUE NONCLUSTERED 
(
	[MaVoucher] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__PhieuKie__F986232CFEEFC2BE]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[PhieuKiemKho] ADD UNIQUE NONCLUSTERED 
(
	[MaPhieuKiem] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__PhieuNha__1470EF3A62A9F068]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[PhieuNhapHang] ADD UNIQUE NONCLUSTERED 
(
	[MaPhieuNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__PhuongTh__35F7404F8D727D7D]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[PhuongThucThanhToan] ADD UNIQUE NONCLUSTERED 
(
	[MaPhuongThuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__QuanLyNg__9A124B642F44E57E]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[QuanLyNguoiDung] ADD UNIQUE NONCLUSTERED 
(
	[TaiKhoanID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__SanPham__BC7B5FB6E56C73E6]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[SanPham] ADD UNIQUE NONCLUSTERED 
(
	[Slug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__SanPham__FAC7442C0E727EB6]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[SanPham] ADD UNIQUE NONCLUSTERED 
(
	[MaSanPham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__TaiKhoan__A9D10534A211C170]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[TaiKhoan] ADD UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__TheThanh__9A124B64A750105C]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[TheThanhVien] ADD UNIQUE NONCLUSTERED 
(
	[TaiKhoanID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_ThichDanhGia]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[ThichDanhGia] ADD  CONSTRAINT [UQ_ThichDanhGia] UNIQUE NONCLUSTERED 
(
	[DanhGiaID] ASC,
	[TaiKhoanID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_YeuThich]    Script Date: 6/16/2026 11:51:54 PM ******/
ALTER TABLE [dbo].[YeuThich] ADD  CONSTRAINT [UQ_YeuThich] UNIQUE NONCLUSTERED 
(
	[TaiKhoanID] ASC,
	[SanPhamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Banner] ADD  DEFAULT ('TrangChu') FOR [ViTri]
GO
ALTER TABLE [dbo].[Banner] ADD  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[Banner] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[Banner] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[BienTheSanPham] ADD  DEFAULT ((0)) FOR [SoLuongTon]
GO
ALTER TABLE [dbo].[BienTheSanPham] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[CauHinhTrangChu] ADD  DEFAULT ('Text') FOR [LoaiDuLieu]
GO
ALTER TABLE [dbo].[CauHinhTrangChu] ADD  DEFAULT (getdate()) FOR [NgayCapNhat]
GO
ALTER TABLE [dbo].[DanhGiaCuaHang] ADD  DEFAULT ('ChoDuyet') FOR [TrangThai]
GO
ALTER TABLE [dbo].[DanhGiaCuaHang] ADD  DEFAULT (getdate()) FOR [NgayDanhGia]
GO
ALTER TABLE [dbo].[DanhGiaDonHang] ADD  DEFAULT (getdate()) FOR [NgayDanhGia]
GO
ALTER TABLE [dbo].[DanhGiaSanPham] ADD  DEFAULT ((0)) FOR [DaXacMinh]
GO
ALTER TABLE [dbo].[DanhGiaSanPham] ADD  DEFAULT ('ChoDuyet') FOR [TrangThai]
GO
ALTER TABLE [dbo].[DanhGiaSanPham] ADD  DEFAULT (getdate()) FOR [NgayDanhGia]
GO
ALTER TABLE [dbo].[DanhMuc] ADD  DEFAULT ((0)) FOR [ThuTuHienThi]
GO
ALTER TABLE [dbo].[DanhMuc] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[DanhMuc] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[DiaChiGiaoHang] ADD  DEFAULT ((0)) FOR [LaMacDinh]
GO
ALTER TABLE [dbo].[DiaChiGiaoHang] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ((0)) FOR [PhiVanChuyen]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ((0)) FOR [GiamGia]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ('ChoDuyet') FOR [TrangThaiDonHang]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT ('ChuaThanhToan') FOR [TrangThaiThanhToan]
GO
ALTER TABLE [dbo].[DonHang] ADD  DEFAULT (getdate()) FOR [NgayDatHang]
GO
ALTER TABLE [dbo].[DonViVanChuyen] ADD  DEFAULT ((0)) FOR [PhiVanChuyen]
GO
ALTER TABLE [dbo].[DonViVanChuyen] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[GiaoDichThanhToan] ADD  DEFAULT ('DangXuLy') FOR [TrangThai]
GO
ALTER TABLE [dbo].[GiaoDichThanhToan] ADD  DEFAULT (getdate()) FOR [NgayGiaoDich]
GO
ALTER TABLE [dbo].[GioHang] ADD  DEFAULT ((1)) FOR [SoLuong]
GO
ALTER TABLE [dbo].[GioHang] ADD  DEFAULT (getdate()) FOR [NgayThem]
GO
ALTER TABLE [dbo].[HinhAnhSanPham] ADD  DEFAULT ((0)) FOR [LaAnhChinh]
GO
ALTER TABLE [dbo].[HinhAnhSanPham] ADD  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[HoaDonDienTu] ADD  DEFAULT (getdate()) FOR [NgayXuatHoaDon]
GO
ALTER TABLE [dbo].[HoaDonDienTu] ADD  DEFAULT ((0)) FOR [VAT]
GO
ALTER TABLE [dbo].[HoaDonDienTu] ADD  DEFAULT ('DaXuat') FOR [TrangThai]
GO
ALTER TABLE [dbo].[Kho] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[Kho] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT ((0)) FOR [DonHangToiThieu]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT ((0)) FOR [SoLuongDaDung]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT ((1)) FOR [GioiHanMoiUser]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT ('ToanBo') FOR [ApDungChoHang]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[KhuyenMai] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[LichSuDungVoucher] ADD  DEFAULT (getdate()) FOR [NgayDung]
GO
ALTER TABLE [dbo].[LichSuGiaoHang] ADD  DEFAULT (getdate()) FOR [ThoiGian]
GO
ALTER TABLE [dbo].[MauIn] ADD  DEFAULT ((0)) FOR [LaMacDinh]
GO
ALTER TABLE [dbo].[MauIn] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[MauIn] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[NhaCungCap] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[NhaCungCap] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[PhieuKiemKho] ADD  DEFAULT (getdate()) FOR [NgayKiem]
GO
ALTER TABLE [dbo].[PhieuKiemKho] ADD  DEFAULT ('DangKiem') FOR [TrangThai]
GO
ALTER TABLE [dbo].[PhieuNhapHang] ADD  DEFAULT (getdate()) FOR [NgayNhap]
GO
ALTER TABLE [dbo].[PhieuNhapHang] ADD  DEFAULT ((0)) FOR [TongTienHang]
GO
ALTER TABLE [dbo].[PhieuNhapHang] ADD  DEFAULT ('NhapKho') FOR [TrangThai]
GO
ALTER TABLE [dbo].[PhuongThucThanhToan] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[PhuongThucThanhToan] ADD  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT ('DangBan') FOR [TrangThai]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT ((0)) FOR [NoiBat]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT ((0)) FOR [LuotXem]
GO
ALTER TABLE [dbo].[SanPham] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[TaiKhoan] ADD  DEFAULT ('KhachHang') FOR [VaiTro]
GO
ALTER TABLE [dbo].[TaiKhoan] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[TaiKhoan] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[TheThanhVien] ADD  DEFAULT ('Dong') FOR [HangThe]
GO
ALTER TABLE [dbo].[TheThanhVien] ADD  DEFAULT ((0)) FOR [DiemTichLuy]
GO
ALTER TABLE [dbo].[TheThanhVien] ADD  DEFAULT ((0)) FOR [TongChiTieu]
GO
ALTER TABLE [dbo].[TheThanhVien] ADD  DEFAULT (CONVERT([date],getdate())) FOR [NgayCapThe]
GO
ALTER TABLE [dbo].[ThichDanhGia] ADD  DEFAULT (getdate()) FOR [NgayThich]
GO
ALTER TABLE [dbo].[ThietLapCuaHang] ADD  DEFAULT (N'FashionGang') FOR [TenCuaHang]
GO
ALTER TABLE [dbo].[ThietLapCuaHang] ADD  DEFAULT ('VND') FOR [DonViTienTe]
GO
ALTER TABLE [dbo].[ThietLapCuaHang] ADD  DEFAULT (getdate()) FOR [NgayCapNhat]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT ('HeThong') FOR [LoaiThongBao]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT ((0)) FOR [DaDoc]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[ThuocTinhSanPham] ADD  DEFAULT ((0)) FOR [ThuTu]
GO
ALTER TABLE [dbo].[YeuThich] ADD  DEFAULT (getdate()) FOR [NgayThem]
GO
ALTER TABLE [dbo].[BienTheSanPham]  WITH CHECK ADD FOREIGN KEY([SanPhamID])
REFERENCES [dbo].[SanPham] ([SanPhamID])
GO
ALTER TABLE [dbo].[CauHinhTrangChu]  WITH CHECK ADD FOREIGN KEY([NguoiCapNhatID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD FOREIGN KEY([BienTheID])
REFERENCES [dbo].[BienTheSanPham] ([BienTheID])
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[ChiTietKiemKho]  WITH CHECK ADD FOREIGN KEY([BienTheID])
REFERENCES [dbo].[BienTheSanPham] ([BienTheID])
GO
ALTER TABLE [dbo].[ChiTietKiemKho]  WITH CHECK ADD FOREIGN KEY([PhieuKiemID])
REFERENCES [dbo].[PhieuKiemKho] ([PhieuKiemID])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD FOREIGN KEY([BienTheID])
REFERENCES [dbo].[BienTheSanPham] ([BienTheID])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD FOREIGN KEY([PhieuNhapID])
REFERENCES [dbo].[PhieuNhapHang] ([PhieuNhapID])
GO
ALTER TABLE [dbo].[DanhGiaCuaHang]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[DanhGiaDonHang]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[DanhGiaDonHang]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[DanhGiaSanPham]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[DanhGiaSanPham]  WITH CHECK ADD FOREIGN KEY([SanPhamID])
REFERENCES [dbo].[SanPham] ([SanPhamID])
GO
ALTER TABLE [dbo].[DanhGiaSanPham]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[DanhMuc]  WITH CHECK ADD FOREIGN KEY([DanhMucChaID])
REFERENCES [dbo].[DanhMuc] ([DanhMucID])
GO
ALTER TABLE [dbo].[DiaChiGiaoHang]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD FOREIGN KEY([DonViVanChuyenID])
REFERENCES [dbo].[DonViVanChuyen] ([DonViID])
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD FOREIGN KEY([KhuyenMaiID])
REFERENCES [dbo].[KhuyenMai] ([KhuyenMaiID])
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD FOREIGN KEY([PhuongThucID])
REFERENCES [dbo].[PhuongThucThanhToan] ([PhuongThucID])
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD FOREIGN KEY([PhuongThucID])
REFERENCES [dbo].[PhuongThucThanhToan] ([PhuongThucID])
GO
ALTER TABLE [dbo].[GioHang]  WITH CHECK ADD FOREIGN KEY([BienTheID])
REFERENCES [dbo].[BienTheSanPham] ([BienTheID])
GO
ALTER TABLE [dbo].[GioHang]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[HinhAnhSanPham]  WITH CHECK ADD FOREIGN KEY([BienTheID])
REFERENCES [dbo].[BienTheSanPham] ([BienTheID])
GO
ALTER TABLE [dbo].[HinhAnhSanPham]  WITH CHECK ADD FOREIGN KEY([SanPhamID])
REFERENCES [dbo].[SanPham] ([SanPhamID])
GO
ALTER TABLE [dbo].[HoaDonDienTu]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[LichSuDungVoucher]  WITH CHECK ADD FOREIGN KEY([KhuyenMaiID])
REFERENCES [dbo].[KhuyenMai] ([KhuyenMaiID])
GO
ALTER TABLE [dbo].[LichSuDungVoucher]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[LichSuDungVoucher]  WITH CHECK ADD  CONSTRAINT [FK_LichSuVoucher_DonHang] FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[LichSuDungVoucher] CHECK CONSTRAINT [FK_LichSuVoucher_DonHang]
GO
ALTER TABLE [dbo].[LichSuGiaoHang]  WITH CHECK ADD FOREIGN KEY([DonHangID])
REFERENCES [dbo].[DonHang] ([DonHangID])
GO
ALTER TABLE [dbo].[LichSuGiaoHang]  WITH CHECK ADD FOREIGN KEY([NguoiCapNhatID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[PhieuKiemKho]  WITH CHECK ADD FOREIGN KEY([KhoID])
REFERENCES [dbo].[Kho] ([KhoID])
GO
ALTER TABLE [dbo].[PhieuKiemKho]  WITH CHECK ADD FOREIGN KEY([NguoiKiemID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[PhieuNhapHang]  WITH CHECK ADD FOREIGN KEY([KhoID])
REFERENCES [dbo].[Kho] ([KhoID])
GO
ALTER TABLE [dbo].[PhieuNhapHang]  WITH CHECK ADD FOREIGN KEY([NguoiTaoID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[PhieuNhapHang]  WITH CHECK ADD FOREIGN KEY([NhaCungCapID])
REFERENCES [dbo].[NhaCungCap] ([NhaCungCapID])
GO
ALTER TABLE [dbo].[QuanLyNguoiDung]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD FOREIGN KEY([DanhMucID])
REFERENCES [dbo].[DanhMuc] ([DanhMucID])
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD FOREIGN KEY([NhaCungCapID])
REFERENCES [dbo].[NhaCungCap] ([NhaCungCapID])
GO
ALTER TABLE [dbo].[TheThanhVien]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[ThichDanhGia]  WITH CHECK ADD FOREIGN KEY([DanhGiaID])
REFERENCES [dbo].[DanhGiaSanPham] ([DanhGiaID])
GO
ALTER TABLE [dbo].[ThichDanhGia]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[ThongBao]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[ThuocTinhSanPham]  WITH CHECK ADD FOREIGN KEY([SanPhamID])
REFERENCES [dbo].[SanPham] ([SanPhamID])
GO
ALTER TABLE [dbo].[YeuThich]  WITH CHECK ADD FOREIGN KEY([SanPhamID])
REFERENCES [dbo].[SanPham] ([SanPhamID])
GO
ALTER TABLE [dbo].[YeuThich]  WITH CHECK ADD FOREIGN KEY([TaiKhoanID])
REFERENCES [dbo].[TaiKhoan] ([TaiKhoanID])
GO
ALTER TABLE [dbo].[Banner]  WITH CHECK ADD CHECK  (([ViTri]='Banner3' OR [ViTri]='Banner2' OR [ViTri]='QuangCao' OR [ViTri]='DanhMuc' OR [ViTri]='TrangChu'))
GO
ALTER TABLE [dbo].[CauHinhTrangChu]  WITH CHECK ADD CHECK  (([LoaiDuLieu]='Boolean' OR [LoaiDuLieu]='Number' OR [LoaiDuLieu]='HTML' OR [LoaiDuLieu]='JSON' OR [LoaiDuLieu]='Text'))
GO
ALTER TABLE [dbo].[DanhGiaCuaHang]  WITH CHECK ADD CHECK  (([SoSao]>=(1) AND [SoSao]<=(5)))
GO
ALTER TABLE [dbo].[DanhGiaCuaHang]  WITH CHECK ADD CHECK  (([TrangThai]='TuChoi' OR [TrangThai]='DaDuyet' OR [TrangThai]='ChoDuyet'))
GO
ALTER TABLE [dbo].[DanhGiaDonHang]  WITH CHECK ADD CHECK  (([SoSaoGiaoHang]>=(1) AND [SoSaoGiaoHang]<=(5)))
GO
ALTER TABLE [dbo].[DanhGiaDonHang]  WITH CHECK ADD CHECK  (([SoSaoDongGoi]>=(1) AND [SoSaoDongGoi]<=(5)))
GO
ALTER TABLE [dbo].[DanhGiaSanPham]  WITH CHECK ADD CHECK  (([SoSao]>=(1) AND [SoSao]<=(5)))
GO
ALTER TABLE [dbo].[DanhGiaSanPham]  WITH CHECK ADD CHECK  (([TrangThai]='TuChoi' OR [TrangThai]='DaDuyet' OR [TrangThai]='ChoDuyet'))
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD CHECK  (([TrangThaiDonHang]='DaHuy' OR [TrangThaiDonHang]='HoanHang' OR [TrangThaiDonHang]='DaGiao' OR [TrangThaiDonHang]='DangGiao' OR [TrangThaiDonHang]='DaGiaoVanChuyen' OR [TrangThaiDonHang]='DangDongGoi' OR [TrangThaiDonHang]='DaXacNhan' OR [TrangThaiDonHang]='ChoDuyet'))
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD CHECK  (([TrangThaiThanhToan]='HoanTien' OR [TrangThaiThanhToan]='DaThanhToan' OR [TrangThaiThanhToan]='ChuaThanhToan'))
GO
ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD CHECK  (([TrangThai]='HoanTien' OR [TrangThai]='ThatBai' OR [TrangThai]='ThanhCong' OR [TrangThai]='DangXuLy'))
GO
ALTER TABLE [dbo].[GioHang]  WITH CHECK ADD  CONSTRAINT [CHK_GioHang_Owner] CHECK  (([TaiKhoanID] IS NOT NULL OR [SessionID] IS NOT NULL))
GO
ALTER TABLE [dbo].[GioHang] CHECK CONSTRAINT [CHK_GioHang_Owner]
GO
ALTER TABLE [dbo].[HoaDonDienTu]  WITH CHECK ADD CHECK  (([TrangThai]='DaHuy' OR [TrangThai]='DaXuat'))
GO
ALTER TABLE [dbo].[KhuyenMai]  WITH CHECK ADD CHECK  (([ApDungChoHang]='SanPham' OR [ApDungChoHang]='DanhMuc' OR [ApDungChoHang]='ToanBo'))
GO
ALTER TABLE [dbo].[KhuyenMai]  WITH CHECK ADD CHECK  (([LoaiKhuyenMai]='QuaTang' OR [LoaiKhuyenMai]='MienPhiVanChuyen' OR [LoaiKhuyenMai]='SoTienCo' OR [LoaiKhuyenMai]='PhanTram'))
GO
ALTER TABLE [dbo].[MauIn]  WITH CHECK ADD CHECK  (([LoaiMau]='BaoCao' OR [LoaiMau]='KiemKho' OR [LoaiMau]='PhieuNhap' OR [LoaiMau]='PhieuGiaoHang' OR [LoaiMau]='HoaDon'))
GO
ALTER TABLE [dbo].[PhieuKiemKho]  WITH CHECK ADD CHECK  (([TrangThai]='HuyBo' OR [TrangThai]='HoanThanh' OR [TrangThai]='DangKiem'))
GO
ALTER TABLE [dbo].[PhieuNhapHang]  WITH CHECK ADD CHECK  (([TrangThai]='HuyBo' OR [TrangThai]='NhapKho'))
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD CHECK  (([TrangThai]='NhapKho' OR [TrangThai]='HetHang' OR [TrangThai]='NgungBan' OR [TrangThai]='DangBan'))
GO
ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD CHECK  (([VaiTro]='KhachHang' OR [VaiTro]='NhanVien' OR [VaiTro]='Admin'))
GO
ALTER TABLE [dbo].[TheThanhVien]  WITH CHECK ADD CHECK  (([HangThe]='KimCuong' OR [HangThe]='Vang' OR [HangThe]='Bac' OR [HangThe]='Dong'))
GO
ALTER TABLE [dbo].[ThongBao]  WITH CHECK ADD CHECK  (([LoaiThongBao]='GiaoHang' OR [LoaiThongBao]='HeThong' OR [LoaiThongBao]='KhuyenMai' OR [LoaiThongBao]='DonHang'))
GO
