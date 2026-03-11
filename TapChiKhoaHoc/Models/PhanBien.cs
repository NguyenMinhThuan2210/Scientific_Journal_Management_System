using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class PhanBien
{
    public string PhanBienId { get; set; } = null!;

    public string NguoiDungId { get; set; } = null!;

    public int? SoBaiPhanBien { get; set; }

    public string? LinhVucId { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<BaiBaoPhanBien> BaiBaoPhanBiens { get; set; } = new List<BaiBaoPhanBien>();

    public virtual LinhVuc? LinhVuc { get; set; }

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
