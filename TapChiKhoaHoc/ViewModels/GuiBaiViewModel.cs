using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace TapChiKhoaHoc.ViewModels
{
    public class DongTacGiaInputModel
    {
        [Required]
        public string TacGiaId { get; set; }
        public bool IsTacGiaLienHe { get; set; }
        public bool IsTacGiaChinh { get; set; }
        public bool IsThanhVien { get; set; }
    }
    public class GuiBaiViewModel
    {
        public GuiBaiViewModel()
        {
            CbPhuHop = true;
            CbChinhSach = true;
            CbBanQuyen = true;
            CbCamKet = true;
        }
        [Required(ErrorMessage = "Vui lòng chọn ngôn ngữ")]
        public string NgonNgu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn lĩnh vực")]
        public string LinhVucId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tiếng Việt")]
        [StringLength(255, ErrorMessage = "Tiêu đề tiếng Việt không được vượt quá 255 ký tự.")]
        public string TieuDeVN { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề tiếng Anh")]
        [StringLength(255, ErrorMessage = "Tiêu đề tiếng Anh không được vượt quá 255 ký tự.")]
        public string? TieuDeEN { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tóm tắt tiếng Việt")]
        [StringLength(4000, ErrorMessage = "Tóm tắt tiếng Việt quá dài (tối đa 4000 ký tự).")]
        public string TomTatVN { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tóm tắt tiếng Anh")]
        [StringLength(4000, ErrorMessage = "Tóm tắt tiếng Anh quá dài (tối đa 4000 ký tự).")]
        public string? TomTatEN { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập từ khóa")]
        [StringLength(255, ErrorMessage = "Từ khóa quá dài, giới hạn tối đa 255 ký tự.")]
        public string? TuKhoa { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tài liệu tham khảo")]
        [StringLength(50000, ErrorMessage = "Tài liệu tham khảo quá dài.")]
        public string? TaiLieuThamKhao { get; set; }

        [Required(ErrorMessage = "Vui lòng tải lên tệp bài báo chính")]
        public IFormFile FileChinh { get; set; }

        public IFormFile? FilePhuLuc { get; set; }
        public IFormFile? FileCamKet { get; set; }
        public List<IFormFile>? FileHinhAnh { get; set; }

        public string? CurrentAuthorId { get; set; }
        public string? CurrentAuthorName { get; set; }
        public string? CurrentAuthorEmail { get; set; }
        public string? CurrentAuthorCoQuan { get; set; }

        public List<DongTacGiaInputModel>? DongTacGia { get; set; }

        public IEnumerable<SelectListItem>? DanhSachLinhVuc { get; set; }


        [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý với điều khoản về sự phù hợp của tạp chí.")]
        public bool CbPhuHop { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý với các chính sách gửi bài.")]
        public bool CbChinhSach { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý với điều khoản về Bản quyền.")]
        public bool CbBanQuyen { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải cam kết bài viết chưa từng được công bố.")]
        public bool CbCamKet { get; set; }
    }
}
