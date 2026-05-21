using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.ViewModels;

namespace TapChiKhoaHoc.Interfaces
{
    public interface IBaiBaoService
    {
        Task<ChiTietBaiBaoViewModel> GetChiTietBaiBaoAsync(string id);
        Task<DanhSachTheoLinhVucViewModel> GetDanhSachTheoLinhVucAsync(string id, int page, int pagesize);
    }
}
