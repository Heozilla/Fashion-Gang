using System;
using System.Collections.Generic;

namespace FashionGang.API.Models;

public partial class MauIn
{
    public int MauInId { get; set; }

    public string TenMau { get; set; } = null!;

    public string LoaiMau { get; set; } = null!;

    public string NoiDungHtml { get; set; } = null!;

    public bool LaMacDinh { get; set; }

    public bool TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public DateTime? NgayCapNhat { get; set; }
}
