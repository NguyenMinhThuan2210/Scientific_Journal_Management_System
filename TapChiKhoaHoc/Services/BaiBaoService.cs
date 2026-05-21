using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Interfaces;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.ViewModels;

namespace TapChiKhoaHoc.Services
{
    public class BaiBaoService : IBaiBaoService
    {
        private readonly QlTapchiContext _db;

        public BaiBaoService(QlTapchiContext db)=> _db = db;
        public async Task<ChiTietBaiBaoViewModel> GetChiTietBaiBaoAsync(string id)
        {
            var baiBao = await _db.BaiBaos
                .Include(b => b.LinhVuc)
                .Include(b => b.BaiBaoTacGia).ThenInclude(tg => tg.TacGia).ThenInclude(u => u.NguoiDung)
                .Include(b => b.TapTins)
                .Include(b => b.BaiBaoSoTapChis).ThenInclude(bs => bs.So)
                .FirstOrDefaultAsync(b => b.BaiBaoId == id);

            if (baiBao == null) return null;
            var thongTinSo = baiBao.BaiBaoSoTapChis.FirstOrDefault();
            var viewModel = new ChiTietBaiBaoViewModel
            {
                BaiBaoId = baiBao.BaiBaoId,
                TieuDeVn = baiBao.TieuDeVn,
                TieuDeEn = baiBao.TieuDeEn,
                TomTatVn = baiBao.TomTatVn,
                TomTatEn = baiBao.TomTatEn,
                TuKhoa = baiBao.TuKhoa,
                TenLinhVuc = baiBao?.LinhVuc?.TenLinhVuc,
                LinhVucId = baiBao.LinhVucId,
                NgonNgu = baiBao.NgonNgu,
                TrangThai = baiBao.TrangThai,
                TaiLieuThamKhao = baiBao.TaiLieuThamKhao,
                NgayGui = baiBao.NgayGui,
                NgayXuLySoBo = baiBao.NgayXuLySoBo,
                NgayXuatBan = baiBao.NgayXuatBan,
                TrangDau = thongTinSo?.TrangDau,
                TrangCuoi = thongTinSo?.TrangCuoi,
                SoId = thongTinSo?.SoId,
                TenSo = thongTinSo != null
                ? $"Số {thongTinSo.So.SoPhatHanh} ({thongTinSo.So.NamPhatHanh})"
                : "Chưa xếp số",
                DanhSachTacGia = baiBao.BaiBaoTacGia.Select(tg => new DongTacGiaViewModel
                {
                    HoTen = tg.TacGia.NguoiDung.HoTen,
                    Email = tg.TacGia.NguoiDung.Email,
                    CoQuan = tg.TacGia.NguoiDung.CoQuan,
                    VaiTro = tg.VaiTro
                }).ToList(),
                DanhSachTapTin = baiBao.TapTins.Select(f => new TapTinViewModel
                {
                    TenFile = f.TenFile,
                    FileUrl = f.FileUrl,
                    LoaiTapTin = f.LoaiTapTin
                }).ToList()
            };
            return viewModel;
        }

        public async Task<DanhSachTheoLinhVucViewModel> GetDanhSachTheoLinhVucAsync(string id, int page = 1, int pageSize = 5)
        {
            var linhVuc = await _db.LinhVucs.FirstOrDefaultAsync(lv => lv.LinhVucId == id);
            if (linhVuc == null) return null;
            var query = _db.BaiBaos
                .Where(b => b.LinhVucId == id && b.TrangThai == "Đã xuất bản");
            int totalRecords = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            var baiBaos = await query
            .OrderByDescending(b => b.NgayXuatBan)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BaiBaoHomeItem
            {
                BaiBaoId = b.BaiBaoId,
                TieuDeVn = b.TieuDeVn,
                TomTat = b.TomTatVn,
                NgayGui = b.NgayGui,
                TacGia = string.Join(", ", b.BaiBaoTacGia.Select(bt => bt.TacGia.NguoiDung.HoTen)),
                TenSo = b.BaiBaoSoTapChis
                     .Select(bs => $"Số {bs.So.SoPhatHanh} ({bs.So.NamPhatHanh})")
                     .FirstOrDefault() ?? "Chưa xếp số",
                FilePdfUrl = b.TapTins.FirstOrDefault(t => t.LoaiTapTin == "Chính").FileUrl,
                TenFilePdf = b.TapTins.Where(t => t.LoaiTapTin == "Chính").Select(t => t.TenFile).FirstOrDefault()
            })
            .ToListAsync();

            var viewModel = new DanhSachTheoLinhVucViewModel
            {
                MaLinhVuc = linhVuc.LinhVucId,
                TenLinhVuc = linhVuc.TenLinhVuc,
                MoTaLinhVuc = linhVuc.MoTa,
                DanhSachBaiBao = baiBaos,
                CurrentPage = page,
                TotalPages = totalPages
            };
            return viewModel;
        }
    }
}
