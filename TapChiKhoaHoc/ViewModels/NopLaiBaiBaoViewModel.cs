using System.ComponentModel.DataAnnotations;

namespace TapChiKhoaHoc.ViewModels
{
    public class NopLaiBaiBaoViewModel
    {
        public string BaiBaoId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tiếng Việt")]
        [Display(Name = "Tiêu đề (Tiếng Việt)")]
        public string TieuDeVn { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tiếng Anh")]
        [Display(Name = "Tiêu đề (Tiếng Anh)")]
        public string? TieuDeEn { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tóm tắt tiếng Việt")]
        [StringLength(1000, ErrorMessage = "Tóm tắt tiếng Việt quá dài.")]
        public string TomTatVn { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tóm tắt tiếng Anh")]
        [StringLength(1000, ErrorMessage = "Tóm tắt tiếng Anh quá dài.")]
        public string? TomTatEn { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập từ khóa")]
        public string? TuKhoa { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tài liệu tham khảo")]
        public string? TaiLieuThamKhao { get; set; }

        public string? LyDoTuChoi { get; set; }

        [Display(Name = "File Chính Mới")]
        public IFormFile? FileChinhMoi { get; set; }

        public IFormFile? FilePhuLucMoi { get; set; }
        public IFormFile? FileCamKetMoi { get; set; }
        public List<IFormFile>? FileHinhAnhMoi { get; set; }

        public string? OldFileChinhUrl { get; set; }
        public string? OldFileChinhName { get; set; }

        public string? OldFilePhuLucUrl { get; set; }
        public string? OldFilePhuLucName { get; set; }

        public string? OldFileCamKetUrl { get; set; }
        public string? OldFileCamKetName { get; set; }
        public int OldFileHinhAnhCount { get; set; }
    }
}
