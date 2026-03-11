using TapChiKhoaHoc.Models;

namespace TapChiKhoaHoc.ViewModels
{
    public class DanhSachSoViewModel
    {
        public List<int> DanhSachNam { get; set; } = new List<int>();
        public List<SoTapChi> DanhSachSo { get; set; } = new List<SoTapChi>();
        public int? NamDangChon { get; set; }
    }
}
