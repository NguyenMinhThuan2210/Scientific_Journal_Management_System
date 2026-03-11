using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBaoSoTapChi
{
    public string BaiBaoId { get; set; } = null!;

    public int SoId { get; set; }

    public int? TrangDau { get; set; }

    public int? TrangCuoi { get; set; }

    public virtual BaiBao BaiBao { get; set; } = null!;

    public virtual SoTapChi So { get; set; } = null!;
}
