using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class TacGia
{
    public string TacGiaId { get; set; } = null!;

    public string LinhVucId { get; set; } = null!;

    public string NguoiDungId { get; set; } = null!;

    public string? TieuSu { get; set; }

    public virtual ICollection<BaiBaoTacGia> BaiBaoTacGia { get; set; } = new List<BaiBaoTacGia>();

    public virtual LinhVuc LinhVuc { get; set; } = null!;

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
