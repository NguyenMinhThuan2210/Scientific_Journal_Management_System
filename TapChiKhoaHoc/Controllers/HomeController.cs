using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TapChiKhoaHoc.Models;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.ViewModels;
namespace TapChiKhoaHoc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly QlTapchiContext _db;

        public HomeController(ILogger<HomeController> logger, QlTapchiContext db)
        {
            _logger = logger;
            _db = db;
        }
        public IActionResult TheLe()
        {
            return View();
        }

        public IActionResult BieuMau()
        {
            return View();
        }
        public IActionResult LienHe()
        {
            return View();
        }
        public async Task<IActionResult> Index(string tenBaiBao, string tacGia, string[] linhVuc, int? soId, string sort, int page = 1)
        {
            int pageSize = 5; 
            var allIssues = await _db.SoTapChis
                .Where(s => s.TrangThaiSoTapChi == "Đã xuất bản")
                .OrderByDescending(s => s.NamPhatHanh)
                .ThenByDescending(s => s.SoPhatHanh)
                .ToListAsync();
            var latestIssues = allIssues.Take(3).ToList();
            var query = _db.BaiBaos
                .Include(b => b.BaiBaoTacGia).ThenInclude(bt => bt.TacGia).ThenInclude(tg => tg.NguoiDung)
                .Include(b => b.BaiBaoSoTapChis).ThenInclude(bs => bs.So)
                .Include(b => b.LinhVuc)
                .Include(b => b.TapTins)
                .Where(b => b.TrangThai == "Đã xuất bản");

            if (!string.IsNullOrEmpty(tenBaiBao))
                query = query.Where(b => b.TieuDeVn.Contains(tenBaiBao) || b.TieuDeEn.Contains(tenBaiBao));

            if (!string.IsNullOrEmpty(tacGia))
                query = query.Where(b => b.BaiBaoTacGia.Any(bt => bt.TacGia.NguoiDung.HoTen.Contains(tacGia)));

            if (linhVuc != null && linhVuc.Length > 0)
                query = query.Where(b => linhVuc.Contains(b.LinhVucId));

            if (soId.HasValue)
                query = query.Where(b => b.BaiBaoSoTapChis.Any(s => s.SoId == soId.Value));
            switch (sort)
            {
                case "oldest": query = query.OrderBy(b => b.NgayGui); break;
                case "titleAsc": query = query.OrderBy(b => b.TieuDeVn); break;
                case "mostViewed": query = query.OrderByDescending(b => b.TieuDeVn); break;
                default: query = query.OrderByDescending(b => b.NgayGui); break;
            }
            int totalRecords = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            query = query.Skip((page - 1) * pageSize).Take(pageSize);
            var baiBaos = await query.Select(b => new BaiBaoHomeItem
            {
                BaiBaoId = b.BaiBaoId,
                TieuDeVn = b.TieuDeVn,
                TomTat = b.TomTatVn,
                TenLinhVuc = b.LinhVuc != null ? b.LinhVuc.TenLinhVuc : "",
                NgayGui = b.NgayGui,
                TacGia = string.Join(", ", b.BaiBaoTacGia.Select(bt => bt.TacGia.NguoiDung.HoTen)),
                TenSo = b.BaiBaoSoTapChis.Any()
                    ? "Số " + b.BaiBaoSoTapChis.FirstOrDefault().So.SoPhatHanh + "/" + b.BaiBaoSoTapChis.FirstOrDefault().So.NamPhatHanh
                    : "Chưa xếp số",
                FilePdfUrl = b.TapTins.FirstOrDefault(t => t.LoaiTapTin == "Chính").FileUrl,
                TenFilePdf = b.TapTins.Where(t => t.LoaiTapTin == "Chính").Select(t => t.TenFile).FirstOrDefault()
            }).ToListAsync();

            var viewModel = new HomeViewModel
            {
                TatCaSoDaXuatBan = allIssues,
                SoMoiNhat = latestIssues,
                DanhSachBaiBao = baiBaos,
                SearchTenBaiBao = tenBaiBao,
                SearchTacGia = tacGia,
                SearchSoId = soId,
                SortOrder = sort,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(viewModel);
        }
        public IActionResult Privacy()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
