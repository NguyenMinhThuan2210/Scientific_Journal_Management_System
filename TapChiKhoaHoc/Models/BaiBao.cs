using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class BaiBao
{
    public string BaiBaoId { get; set; } = null!;

    public string TieuDeVn { get; set; } = null!;

    public string TieuDeEn { get; set; } = null!;

    public string? TomTatVn { get; set; }

    public string? TomTatEn { get; set; }

    public string? TrangThai { get; set; }

    public string? LyDoTuChoiSoBo { get; set; }

    public DateTime? NgayGui { get; set; }

    public DateTime? NgayXuLySoBo { get; set; }

    public DateTime? NgayTongHopKetQuaPhanBien { get; set; }

    public DateTime? NgayXuatBan { get; set; }

    public string? QuyetDinhCuoiCung { get; set; }

    public string? FileNhanXetCuoiCungUrl { get; set; }

    public string? NgonNgu { get; set; }

    public string LinhVucId { get; set; } = null!;

    public string? TuKhoa { get; set; }

    public string? TaiLieuThamKhao { get; set; }

    public virtual ICollection<BaiBaoBienTap> BaiBaoBienTaps { get; set; } = new List<BaiBaoBienTap>();

    public virtual ICollection<BaiBaoPhanBien> BaiBaoPhanBiens { get; set; } = new List<BaiBaoPhanBien>();

    public virtual ICollection<BaiBaoSoTapChi> BaiBaoSoTapChis { get; set; } = new List<BaiBaoSoTapChi>();

    public virtual ICollection<BaiBaoTacGium> BaiBaoTacGia { get; set; } = new List<BaiBaoTacGium>();

    public virtual LinhVuc LinhVuc { get; set; } = null!;

    public virtual ICollection<TapTin> TapTins { get; set; } = new List<TapTin>();
}
