using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Models;
using System.Linq;
using System.Threading.Tasks;
namespace TapChiKhoaHoc.Controllers
{
    public class ThongBaoController : Controller
    {
        private readonly QlTapchiContext _context;

        public ThongBaoController(QlTapchiContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            string userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("DangNhap", "TaiKhoan");

            var listThongBao = await _context.ThongBaos
                                     .Where(x => x.NguoiDungId == userId)
                                     .OrderByDescending(x => x.NgayTao)
                                     .ToListAsync();
            return View(listThongBao);
        }
        [HttpGet]
        public async Task<IActionResult> GetThongBaoHeader()
        {
            string userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return Json(new { count = 0, html = "" });
            int soLuongChuaDoc = await _context.ThongBaos.CountAsync(x => x.NguoiDungId == userId && x.DaXem == false);
            var top5 = await _context.ThongBaos
                             .Where(x => x.NguoiDungId == userId)
                             .OrderByDescending(x => x.NgayTao)
                             .Take(5)
                             .Select(x => new {
                                 x.ThongBaoId,
                                 x.TieuDe,
                                 x.NoiDung,
                                 x.DaXem,
                                 ThoiGian = x.NgayTao.HasValue ? x.NgayTao.Value.ToString("dd/MM HH:mm") : ""
                             })
                             .ToListAsync();

            return Json(new { count = soLuongChuaDoc, list = top5 });
        }
        [HttpPost]
        public async Task<IActionResult> DanhDauDaXem(int id)
        {
            var tb = await _context.ThongBaos.FindAsync(id);
            if (tb != null && tb.DaXem == false)
            {
                tb.DaXem = true;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }
        private string GetCurrentUserId()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated) return null;
            string username = User.Identity.Name;
            var acc = _context.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == username);
            if (acc != null) return acc.NguoiDungId;
            var profile = _context.NguoiDungs.FirstOrDefault(x => x.HoTen == username);
            return profile?.NguoiDungId;
        }

        [HttpGet]
        public async Task<IActionResult> XemThongBao(int id)
        {
            var thongBao = await _context.ThongBaos.FindAsync(id);
            if (thongBao != null && thongBao.DaXem == false)
            {
                thongBao.DaXem = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DanhDauDaDocTatCa()
        {
            string userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("DangNhap", "TaiKhoan");

            var listChuaXem = await _context.ThongBaos
                                    .Where(t => t.NguoiDungId == userId && t.DaXem == false)
                                    .ToListAsync();

            if (listChuaXem.Any())
            {
                foreach (var item in listChuaXem)
                {
                    item.DaXem = true;
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> XoaThongBao(int id)
        {
            string userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("DangNhap", "TaiKhoan");
            var thongBao = await _context.ThongBaos
                .FirstOrDefaultAsync(x => x.ThongBaoId == id && x.NguoiDungId == userId);

            if (thongBao != null)
            {
                _context.ThongBaos.Remove(thongBao);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> XoaTatCaDaDoc()
        {
            string userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("DangNhap", "TaiKhoan");
            var listDaXem = await _context.ThongBaos
                .Where(x => x.NguoiDungId == userId && x.DaXem == true)
                .ToListAsync();

            if (listDaXem.Any())
            {
                _context.ThongBaos.RemoveRange(listDaXem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
