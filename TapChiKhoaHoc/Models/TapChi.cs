using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class TapChi
{
    public int TapChiId { get; set; }

    public string TenTapChi { get; set; } = null!;

    public string? Issn { get; set; }

    public virtual ICollection<SoTapChi> SoTapChis { get; set; } = new List<SoTapChi>();
}
