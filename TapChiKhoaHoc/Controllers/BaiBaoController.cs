using Microsoft.AspNetCore.Mvc;
using TapChiKhoaHoc.ViewModels;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Interfaces;
namespace TapChiKhoaHoc.Controllers
{
    public class BaiBaoController : Controller
    {
        private readonly IBaiBaoService _baiBaoService;

        public BaiBaoController(IBaiBaoService baiBaoService)
        {
            _baiBaoService = baiBaoService;
        }
        public async Task<IActionResult> ChiTietBaiBao(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var viewModel = await _baiBaoService.GetChiTietBaiBaoAsync(id);
            if (viewModel == null) return NotFound();
            return View(viewModel);
        }

        public async Task<IActionResult> DanhSachTheoLinhVuc(string id,int page = 1, int pagesize = 5)
        {

            if (string.IsNullOrEmpty(id)) return NotFound();
            var viewModel = await _baiBaoService.GetDanhSachTheoLinhVucAsync(id, page, pagesize);
            if (viewModel == null) return NotFound();
            return View(viewModel);
        }
    }

}
