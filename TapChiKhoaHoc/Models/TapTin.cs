using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class TapTin
{
    public int TapTinId { get; set; }

    public string BaiBaoId { get; set; } = null!;

    public string? LoaiTapTin { get; set; }

    public string? TenFile { get; set; }

    public string FileUrl { get; set; } = null!;

    public DateTime? NgayTai { get; set; }

    public virtual BaiBao BaiBao { get; set; } = null!;
}
