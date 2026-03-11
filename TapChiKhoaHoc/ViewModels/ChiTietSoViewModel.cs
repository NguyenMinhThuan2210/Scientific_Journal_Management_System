namespace TapChiKhoaHoc.ViewModels
{
    public class ChiTietSoViewModel
    {
        public int SoId { get; set; }
        public string TenSo { get; set; }

        public int SoPhatHanh { get; set; }
        public int NamPhatHanh { get; set; }

        public DateTime? NgayXuatBan { get; set; }
        public string AnhBiaUrl { get; set; }
        public string TrangThai { get; set; }

        public List<BaiBaoTrongSoItem> DanhSachBaiBao { get; set; } = new List<BaiBaoTrongSoItem>();
    }

    public class BaiBaoTrongSoItem
    {
        public string BaiBaoId { get; set; }
        public string TieuDeVn { get; set; }
        public string TieuDeEn { get; set; }
        public string TomTat { get; set; }
        public string TenLinhVuc { get; set; }
        public string TacGia { get; set; }
        public string FilePdfUrl { get; set; }
        public int? TrangDau { get; set; }
        public int? TrangCuoi { get; set; }
        public string TenFilePdf { get; set; }
    }
}
