using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBaoBienTap
{
    public string BaiBaoId { get; set; } = null!;

    public string BienTapId { get; set; } = null!;

    public DateTime? NgayPhanCong { get; set; }

    public virtual BaiBao BaiBao { get; set; } = null!;

    public virtual BienTap BienTap { get; set; } = null!;
}
