using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class LinhVuc
{
    public string LinhVucId { get; set; } = null!;

    public string TenLinhVuc { get; set; } = null!;

    public string? MoTa { get; set; }

    public virtual ICollection<BaiBao> BaiBaos { get; set; } = new List<BaiBao>();

    public virtual ICollection<PhanBien> PhanBiens { get; set; } = new List<PhanBien>();

    public virtual ICollection<TacGium> TacGia { get; set; } = new List<TacGium>();
}
