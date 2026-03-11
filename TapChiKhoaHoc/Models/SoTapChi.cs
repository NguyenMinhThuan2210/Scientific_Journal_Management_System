using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class SoTapChi
{
    public int SoId { get; set; }

    public int TapChiId { get; set; }

    public int SoPhatHanh { get; set; }

    public int NamPhatHanh { get; set; }

    public DateOnly? NgayXuatBan { get; set; }

    public string? AnhBiaUrl { get; set; }

    public string? TrangThaiSoTapChi { get; set; }

    public virtual ICollection<BaiBaoSoTapChi> BaiBaoSoTapChis { get; set; } = new List<BaiBaoSoTapChi>();

    public virtual TapChi TapChi { get; set; } = null!;
}
