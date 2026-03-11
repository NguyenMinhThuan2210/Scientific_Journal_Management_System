using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBaoPhanBien
{
    public string BaiBaoId { get; set; } = null!;

    public string PhanBienId { get; set; } = null!;

    public string? NhanXet { get; set; }

    public string? KienNghiXuLy { get; set; }

    public DateTime? NgayPhanBien { get; set; }

    public DateTime? NgaybatdauPhanbien { get; set; }

    public DateTime? HankethucPhanBien { get; set; }

    public string? LydoTuchoiDang { get; set; }

    public string? TienDoPhanBien { get; set; }

    public string? LydoTuchoiPhanbien { get; set; }

    public DateTime? NgayPhanHoi { get; set; }

    public string? FileGopYUrl { get; set; }

    public virtual BaiBao BaiBao { get; set; } = null!;

    public virtual PhanBien PhanBien { get; set; } = null!;
}
