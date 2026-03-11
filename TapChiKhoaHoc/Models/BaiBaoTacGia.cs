using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBaoTacGia
{
    public string BaiBaoId { get; set; } = null!;

    public string TacGiaId { get; set; } = null!;

    public string? VaiTro { get; set; }

    public virtual BaiBao BaiBao { get; set; } = null!;

    public virtual TacGia TacGia { get; set; } = null!;
}
