using System;
using System.Collections.Generic;

namespace TapChiKhoaHoc.Models;

public partial class NguoiDung
{
    public string NguoiDungId { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? DiaChi { get; set; }

    public string? CoQuan { get; set; }

    public string? HocVi { get; set; }

    public string? AnhDaiDienUrl { get; set; }

    public string? GioiTinh { get; set; }

    public string? Orcid { get; set; }

    public virtual ICollection<BienTap> BienTaps { get; set; } = new List<BienTap>();

    public virtual ICollection<PhanBien> PhanBiens { get; set; } = new List<PhanBien>();

    public virtual ICollection<TacGium> TacGia { get; set; } = new List<TacGium>();

    public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();

    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
}
