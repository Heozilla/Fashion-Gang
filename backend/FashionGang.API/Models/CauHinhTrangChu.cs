using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class CauHinhTrangChu
{
    public int CauHinhId { get; set; }

    public string KhoaConfig { get; set; } = null!;

    public string GiaTriConfig { get; set; } = null!;

    public string? MoTa { get; set; }

    public string LoaiDuLieu { get; set; } = null!;

    public DateTime NgayCapNhat { get; set; }

    public int? NguoiCapNhatId { get; set; }

    public virtual TaiKhoan? NguoiCapNhat { get; set; }
}
