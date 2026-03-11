using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class TacGium
{
    public string TacGiaId { get; set; } = null!;

    public string LinhVucId { get; set; } = null!;

    public string NguoiDungId { get; set; } = null!;

    public string? TieuSu { get; set; }

    public virtual ICollection<BaiBaoTacGium> BaiBaoTacGia { get; set; } = new List<BaiBaoTacGium>();

    public virtual LinhVuc LinhVuc { get; set; } = null!;

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
