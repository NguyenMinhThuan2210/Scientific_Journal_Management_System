using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.ViewModels;
namespace TapChiKhoaHoc.Controllers
{
    public class TapChiController : Controller
    {
        private readonly QlTapchiContext _db;

        public TapChiController(QlTapchiContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> ChiTietSo(int id)
        {
            var soTapChi = await _db.SoTapChis.FirstOrDefaultAsync(s => s.SoId == id);

            if (soTapChi == null)
            {
                return NotFound();
            }

            var listBaiBaoSoTapChi = await _db.BaiBaoSoTapChis
                .Where(bs => bs.SoId == id)
                .Include(bs => bs.BaiBao)
                    .ThenInclude(bb => bb.LinhVuc)
                .Include(bs => bs.BaiBao)
                    .ThenInclude(bb => bb.BaiBaoTacGia)
                        .ThenInclude(bt => bt.TacGia.NguoiDung)
                .Include(bs => bs.BaiBao)
                    .ThenInclude(bb => bb.TapTins)
                .OrderBy(bs => bs.TrangDau)         
                .ThenBy(bs => bs.BaiBao.NgayGui)
                .ToListAsync();
            var viewModel = new ChiTietSoViewModel
            {
                SoId = soTapChi.SoId,
                TenSo = $"Số {soTapChi.SoPhatHanh} - Năm {soTapChi.NamPhatHanh}",
                NgayXuatBan = soTapChi.NgayXuatBan.HasValue ? soTapChi.NgayXuatBan.Value.ToDateTime(TimeOnly.MinValue) : null,
                AnhBiaUrl = soTapChi.AnhBiaUrl,

                TrangThai = soTapChi.TrangThaiSoTapChi,

                DanhSachBaiBao = listBaiBaoSoTapChi.Select(bs => new BaiBaoTrongSoItem
                {
                    BaiBaoId = bs.BaiBao.BaiBaoId,
                    TieuDeVn = bs.BaiBao.TieuDeVn,
                    TieuDeEn = bs.BaiBao.TieuDeEn,
                    TomTat = bs.BaiBao.TomTatVn,
                    TenLinhVuc = bs.BaiBao.LinhVuc != null ? bs.BaiBao.LinhVuc.TenLinhVuc : "Khác",
                    TacGia = string.Join(", ", bs.BaiBao.BaiBaoTacGia.Select(t => t.TacGia.NguoiDung.HoTen)),
                    FilePdfUrl = bs.BaiBao.TapTins.FirstOrDefault(t => t.LoaiTapTin == "Chính")?.FileUrl,
                    TenFilePdf = bs.BaiBao.TapTins.FirstOrDefault(t => t.LoaiTapTin == "Chính")?.TenFile,
                    TrangDau = bs.TrangDau,
                    TrangCuoi = bs.TrangCuoi
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> DanhSachSo(int? nam)
        {
            var listYears = await _db.SoTapChis
                .Where(s => s.TrangThaiSoTapChi == "Đã xuất bản")
                .Select(s => s.NamPhatHanh)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            var query = _db.SoTapChis.AsQueryable()
                .Where(s => s.TrangThaiSoTapChi == "Đã xuất bản");
            List<SoTapChi> resultIssues;

            if (nam.HasValue)
            {
                resultIssues = await query
                    .Where(s => s.NamPhatHanh == nam.Value)
                    .OrderByDescending(s => s.SoPhatHanh) 
                    .ToListAsync();
            }
            else
            {
                resultIssues = await query
                    .OrderByDescending(s => s.NamPhatHanh) 
                    .Take(6)
                    .ToListAsync();
            }
            var viewModel = new DanhSachSoViewModel
            {
                DanhSachNam = listYears,
                DanhSachSo = resultIssues,
                NamDangChon = nam
            };

            return View(viewModel);
        }
    }
}
