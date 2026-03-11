namespace TapChiKhoaHoc.ViewModels
{
    public class DanhSachTheoLinhVucViewModel
    {
        public string MaLinhVuc { get; set; }
        public string TenLinhVuc { get; set; }
        public string MoTaLinhVuc { get; set; }
        public List<BaiBaoHomeItem> DanhSachBaiBao { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
