using TapChiKhoaHoc.Models; 
using System.Collections.Generic;

namespace TapChiKhoaHoc.ViewModels
{
    public class DongTacGiaViewModel
    {
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string CoQuan { get; set; }
        public string VaiTro { get; set; } 
    }

    public class PhanBienViewModel
    {
        public string NhanXet { get; set; }
        public string KienNghiXuLy { get; set; }
        public DateTime NgayPhanBien { get; set; }

        public string FileGopYUrl { get; set; }
    }

    public class ChiTietBaiBaoViewModel
    {
        public string BaiBaoId { get; set; }
        public string TieuDeVn { get; set; }
        public string TieuDeEn { get; set; }
        public string TomTatVn { get; set; }
        public string TomTatEn { get; set; }
        public string TuKhoa { get; set; }
        public string TenLinhVuc { get; set; }
        public string LinhVucId { get; set; }
        public string NgonNgu { get; set; }
        public string TrangThai { get; set; }
        public string TaiLieuThamKhao { get; set; }
        public string? LyDoTuChoiSoBo { get; set; }
        public DateTime? NgayGui { get; set; }
        public DateTime? NgayXuLySoBo { get; set; } 
        public DateTime? NgayXuatBan { get; set; }
        public DateTime? NgayTongHopKetQuaPhanBien { get; set; }


        public int? SoId { get; set; }   
        public string TenSo { get; set; }   
        public int? TrangDau { get; set; }
        public int? TrangCuoi { get; set; }

        // 2. Danh sách
        public List<DongTacGiaViewModel> DanhSachTacGia { get; set; }
        public List<TapTinViewModel> DanhSachTapTin { get; set; }
        public List<PhanBienViewModel> KetQuaPhanBien { get; set; }
        public string? QuyetDinhCuoiCung { get; set; }
        public string? FileNhanXetCuoiCungUrl { get; set; } 
    }
}