using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class TaiKhoan
{
    public string TaiKhoanId { get; set; } = null!;

    public string NguoiDungId { get; set; } = null!;

    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string VaiTro { get; set; } = null!;

    public string? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public bool DaDoiMatKhauLanDau { get; set; }

    public virtual NguoiDung NguoiDung { get; set; } = null!;
}
