using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class ThietLapCuaHang
{
    public int ThietLapId { get; set; }

    public string TenCuaHang { get; set; } = null!;

    public string? Logo { get; set; }

    public string? Favicon { get; set; }

    public string? Email { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public string? MoTaNgan { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? Facebook { get; set; }

    public string? Instagram { get; set; }

    public string? Zalo { get; set; }

    public string? TikTok { get; set; }

    public string? YouTube { get; set; }

    public string? MaSoThue { get; set; }

    public string DonViTienTe { get; set; } = null!;

    public DateTime NgayCapNhat { get; set; }
}
