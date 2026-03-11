using TapChiKhoaHoc.Models;

namespace TapChiKhoaHoc.ViewModels
{
    public class HomeViewModel
    {
        public List<SoTapChi> SoMoiNhat { get; set; } = new List<SoTapChi>();
        public List<SoTapChi> TatCaSoDaXuatBan { get; set; } = new List<SoTapChi>();
        public List<BaiBaoHomeItem> DanhSachBaiBao { get; set; } = new List<BaiBaoHomeItem>();
        public string SearchTenBaiBao { get; set; }
        public string SearchTacGia { get; set; }
        public int[] SearchLinhVuc { get; set; }
        public int? SearchSoId { get; set; }
        public string SortOrder { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }  
    }

    public class BaiBaoHomeItem
    {
        public string BaiBaoId { get; set; }
        public string TieuDeVn { get; set; }
        public string TieuDeEn { get; set; }
        public string TomTat { get; set; }
        public string TacGia { get; set; } 
        public string TenLinhVuc { get; set; }
        public string TenSo { get; set; }
        public string FilePdfUrl { get; set; }
        public string TenFilePdf { get; set; }
        public DateTime? NgayGui { get; set; }
        public int LuotXem { get; set; } 
    }
}
