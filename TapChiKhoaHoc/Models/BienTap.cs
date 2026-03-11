using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BienTap
{
    public string BienTapId { get; set; } = null!;

    public string NguoiDungId { get; set; } = null!;

    public virtual ICollection<BaiBaoBienTap> BaiBaoBienTaps { get; set; } = new List<BaiBaoBienTap>();

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
