using System.ComponentModel.DataAnnotations;

namespace TapChiKhoaHoc.ViewModels
{
    public class ChiTietPhanBienViewModel
    {
        public string BaiBaoId { get; set; }
        public string? TieuDeVN { get; set; }
        public string? TieuDeEN { get; set; } 
        public string? TomTatVN { get; set; }
        public string? TomTatEN { get; set; } 
        public string? TuKhoa { get; set; }
        public string? TaiLieuThamKhao { get; set; }
        public string? LinhVuc { get; set; }
        public DateTime HanPhanBien { get; set; }
        public List<TapTinViewModel>? DanhSachTapTin { get; set; } = new List<TapTinViewModel>();
        [Required(ErrorMessage = "Vui lòng nhập nhận xét.")]
        public string NhanXet { get; set; }
        public string? FileGopYUrl { get; set; }
        public IFormFile? TepTinDinhKem { get; set; } 

        [Required(ErrorMessage = "Vui lòng chọn khuyến nghị.")]
        public string KhuyenNghi { get; set; } 

        public string? TienDoPhanBien { get; set; }
        public bool IsReadOnly { get; set; } = false;
    }
}
