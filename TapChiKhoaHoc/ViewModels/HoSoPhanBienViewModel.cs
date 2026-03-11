using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace TapChiKhoaHoc.ViewModels
{
    public class HoSoPhanBienViewModel
    {
        public string NguoiDungId { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        public string HoTen { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; } 

        [Display(Name = "Số điện thoại")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải 10 chữ số và bắt đầu bằng 0")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]

        [CustomValidation(typeof(DangKyViewModel), nameof(KiemTraTuoi))]
        public DateTime? NgaySinh { get; set; }

        public static ValidationResult? KiemTraTuoi(DateTime? ngaySinh, ValidationContext context)
        {
            DateTime ngayHienTai = DateTime.Today;

            if (ngaySinh > ngayHienTai)
            {
                return new ValidationResult("Ngày sinh không được lớn hơn ngày hiện tại");
            }
            int tuoi = ngayHienTai.Year - ngaySinh.Value.Year;
            if (ngaySinh > ngayHienTai.AddYears(-tuoi))
            {
                tuoi--;
            }

            if (tuoi < 16)
            {
                return new ValidationResult("Tuổi phải từ 16 trở lên");
            }

            return ValidationResult.Success;

        }


        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [Display(Name = "Cơ quan")]
        public string? CoQuan { get; set; }

        [Display(Name = "Học vị")]
        public string? HocVi { get; set; }

        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [Display(Name = "ORCID")]
        public string? ORCID { get; set; }

        [Display(Name = "Ảnh đại diện hiện tại")]
        public string? AnhDaiDienUrl { get; set; }

        [Display(Name = "Tải ảnh đại diện mới")]
        public IFormFile? AnhDaiDienMoi { get; set; } 
        [Display(Name = "Lĩnh vực chuyên môn")]
        [Required(ErrorMessage = "Vui lòng chọn lĩnh vực chuyên môn.")]
        public string LinhVucId { get; set; }

        [Display(Name = "Trạng thái")]
        [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
        public string TrangThai { get; set; }
        public int SoBaiDaPhanBien { get; set; }
        public SelectList? LinhVucList { get; set; }
    }
}
