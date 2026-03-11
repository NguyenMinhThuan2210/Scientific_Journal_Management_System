using System.ComponentModel.DataAnnotations;

namespace TapChiKhoaHoc.ViewModels
{
    public class DangKyViewModel
    {
        [Required(ErrorMessage = "Họ và tên bắt buộc")]
        [StringLength(50, ErrorMessage = "Họ và tên không được quá 50 ký tự")]
        public string HoTen { get; set; }
        [Required(ErrorMessage = "Email bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Số điện thoại bắt buộc")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải 10 chữ số và bắt đầu bằng 0")]
        public string SoDienThoai { get; set; }

        [Required(ErrorMessage = "Ngày sinh bắt buộc")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(DangKyViewModel), nameof(KiemTraTuoi))]
        public DateTime? NgaySinh { get; set; }

        public static ValidationResult? KiemTraTuoi(DateTime? ngaySinh, ValidationContext context)
        {
            if (!ngaySinh.HasValue)
            {
                return ValidationResult.Success;
            }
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

        [Required(ErrorMessage = "Nhập địa chỉ")]
        public string DiaChi { get; set; }

        [Required(ErrorMessage = "Nhập cơ quan")]
        public string CoQuan { get; set; }

        public string HocVi { get; set; }

        public string GioiTinh { get; set; }

        [RegularExpression(@"\d{4}-\d{4}-\d{4}-\d{4}",
            ErrorMessage = "Định dạng ORCID phải là XXXX-XXXX-XXXX-XXXX")]
        public string? ORCID { get; set; }


        [Required(ErrorMessage = "Tên đăng nhập bắt buộc")]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Tên đăng nhập từ 4 đến 20 ký tự")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Mật khẩu bắt buộc")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$",
            ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự, gồm chữ và số")]
        public string MatKhau { get; set; }

        [Required(ErrorMessage = "Nhập lại mật khẩu bắt buộc")]
        [Compare("MatKhau", ErrorMessage = "Mật khẩu nhập lại không đúng")]
        public string NhapLaiMatKhau { get; set; }

        [Display(Name = "Lĩnh vực chuyên môn")]
        [Required(ErrorMessage = "Vui lòng chọn lĩnh vực chuyên môn.")]
        public string LinhVucId { get; set; }
    }
}
