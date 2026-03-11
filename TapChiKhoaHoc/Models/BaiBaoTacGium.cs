using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBaoTacGium
{
    public string BaiBaoId { get; set; } = null!;

    public string TacGiaId { get; set; } = null!;

    public string VaiTro { get; set; } = null!;

    public virtual BaiBao BaiBao { get; set; } = null!;

    public virtual TacGium TacGia { get; set; } = null!;
}
