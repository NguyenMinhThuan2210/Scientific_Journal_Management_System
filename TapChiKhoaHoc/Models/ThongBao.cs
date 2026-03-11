using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class ThongBao
{
    public int ThongBaoId { get; set; }

    public string NguoiDungId { get; set; } = null!;

    public string TieuDe { get; set; } = null!;

    public string? NoiDung { get; set; }

    public DateTime? NgayTao { get; set; }

    public bool? DaXem { get; set; }

    public string? LinkLienKet { get; set; }

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
