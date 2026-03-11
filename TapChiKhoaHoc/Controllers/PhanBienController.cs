using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.Services; 
using TapChiKhoaHoc.ViewModels;

namespace TapChiKhoaHoc.Controllers
{
    [Authorize(Roles = "Phản biện")]
    public class PhanBienController : Controller
    {
        private readonly QlTapchiContext _db;
        private readonly CloudinaryService _cloudinaryService;

        public PhanBienController(QlTapchiContext db, CloudinaryService cloudinaryService)
        {
            _db = db;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm, string statusFilter)
        {
            try
            {
                var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(nguoiDungId)) return Unauthorized();

                var phanBien = await _db.PhanBiens.FirstOrDefaultAsync(pb => pb.NguoiDungId == nguoiDungId);

                if (phanBien == null)
                {
                    return View(new List<BaiBaoPhanBienViewModel>());
                }
                var query = _db.BaiBaoPhanBiens
                    .Where(bbpb => bbpb.PhanBienId == phanBien.PhanBienId)
                    .Include(bbpb => bbpb.BaiBao.LinhVuc) 
                    .AsQueryable();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(bbpb => bbpb.BaiBao.TieuDeVn.Contains(searchTerm));
                }
                var rawData = await query.OrderByDescending(bbpb => bbpb.BaiBao.NgayGui).ToListAsync();
                var danhSachViewModel = rawData.Select(bbpb => new BaiBaoPhanBienViewModel
                {
                    BaiBaoId = bbpb.BaiBaoId,
                    TieuDe = bbpb.BaiBao.TieuDeVn,
                    TenLinhVuc = bbpb.BaiBao.LinhVuc?.TenLinhVuc ?? "Chưa phân loại",
                    HanPhanBien = bbpb.HankethucPhanBien,
                    TienDoPhanBien = (bbpb.BaiBao.TrangThai == "Đang chờ phản biện"
                  && bbpb.BaiBao.QuyetDinhCuoiCung == "Sửa lại để có thể đăng"
                  && bbpb.TienDoPhanBien == "Đã hoàn thành phản biện"
                  && (bbpb.NgayPhanBien == null || bbpb.NgayPhanBien < bbpb.BaiBao.NgayGui))
                  ? "Cần thẩm định lại"
                  : bbpb.TienDoPhanBien
                }).ToList();
                if (!string.IsNullOrEmpty(statusFilter))
                    {
                        danhSachViewModel = danhSachViewModel
                            .Where(x => x.TienDoPhanBien == statusFilter)
                            .ToList();
                    }

                ViewData["CurrentSearch"] = searchTerm;
                ViewData["CurrentStatus"] = statusFilter;

                return View(danhSachViewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi tải danh sách bài báo: " + ex.Message;
                return View(new List<BaiBaoPhanBienViewModel>());
            }
        }
        public IActionResult HuongDanPhanBien()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> ChiTietPhanBien(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();

            try
            {
                var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var phanBien = await _db.PhanBiens.FirstOrDefaultAsync(pb => pb.NguoiDungId == nguoiDungId);
                if (phanBien == null) return Unauthorized("Không tìm thấy hồ sơ phản biện.");

                var phanBienEntry = await _db.BaiBaoPhanBiens
                    .Include(bbpb => bbpb.BaiBao.LinhVuc)
                    .FirstOrDefaultAsync(bbpb => bbpb.BaiBaoId == id && bbpb.PhanBienId == phanBien.PhanBienId);

                if (phanBienEntry == null)
                {
                    return Forbid("Bạn không được phân công phản biện bài báo này.");
                }

                var viewModel = new ChiTietPhanBienViewModel
                {
                    BaiBaoId = phanBienEntry.BaiBaoId,
                    NhanXet = phanBienEntry.NhanXet,
                    KhuyenNghi = phanBienEntry.KienNghiXuLy,
                    TienDoPhanBien = phanBienEntry.TienDoPhanBien,
                    FileGopYUrl = phanBienEntry.FileGopYUrl
                };

                await PopulateChiTietViewModelAsync(viewModel, phanBienEntry);
                bool isReReview = phanBienEntry.BaiBao.TrangThai == "Đang chờ phản biện"
                  && phanBienEntry.BaiBao.QuyetDinhCuoiCung == "Sửa lại để có thể đăng"
                  && (phanBienEntry.NgayPhanBien == null || phanBienEntry.NgayPhanBien < phanBienEntry.BaiBao.NgayGui);
                if (phanBienEntry.NhanXet != null && !isReReview)
                {
                    viewModel.IsReadOnly = true;
                }
                else
                {
                    viewModel.IsReadOnly = false; 
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi tải chi tiết: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChiTietPhanBien(ChiTietPhanBienViewModel viewModel)
        {
            var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var phanBien = await _db.PhanBiens.FirstOrDefaultAsync(pb => pb.NguoiDungId == nguoiDungId);
            if (phanBien == null) return Unauthorized();

            var phanBienEntry = await _db.BaiBaoPhanBiens
                .Include(bbpb => bbpb.BaiBao.LinhVuc)
                .FirstOrDefaultAsync(b => b.BaiBaoId == viewModel.BaiBaoId && b.PhanBienId == phanBien.PhanBienId);

            if (phanBienEntry == null) return Forbid("Bạn không được phân công bài này.");
            bool isReReview = phanBienEntry.BaiBao.TrangThai == "Đang chờ phản biện"
                  && phanBienEntry.BaiBao.QuyetDinhCuoiCung == "Sửa lại để có thể đăng";
            if (phanBienEntry.NhanXet != null && !isReReview)
            {
                TempData["ErrorMessage"] = "Bạn đã gửi phản biện cho bài này, không thể gửi lại.";
                return RedirectToAction("Index");
            }
            if (viewModel.KhuyenNghi == "Được đăng")
            {
            }
            else
            {
                ModelState.Remove("NhanXet");
                viewModel.NhanXet = viewModel.NhanXet ?? "Xem chi tiết trong file đính kèm.";

                if (string.IsNullOrEmpty(phanBienEntry.FileGopYUrl) &&
                   (viewModel.TepTinDinhKem == null || viewModel.TepTinDinhKem.Length == 0))
                {
                    ModelState.AddModelError("TepTinDinhKem", "Vui lòng tải lên tệp nhận xét chi tiết cho lựa chọn này.");
                }
            }
            if (!ModelState.IsValid)
            {
                await PopulateChiTietViewModelAsync(viewModel, phanBienEntry);
                return View(viewModel);
            }
            try
            {
                phanBienEntry.NhanXet = viewModel.NhanXet;
                phanBienEntry.KienNghiXuLy = viewModel.KhuyenNghi;
                phanBienEntry.NgayPhanBien = DateTime.Now;
                phanBienEntry.TienDoPhanBien = "Đã hoàn thành phản biện";
                if (viewModel.TepTinDinhKem != null && viewModel.TepTinDinhKem.Length > 0)
                {
                    string ext = Path.GetExtension(viewModel.TepTinDinhKem.FileName);
                    string publicId = $"PhanBien_{viewModel.BaiBaoId}_{phanBien.PhanBienId}_{DateTime.Now.Ticks}{ext}";
                    string fileUrl = await _cloudinaryService.UploadFile(
                        viewModel.TepTinDinhKem.OpenReadStream(),
                        viewModel.TepTinDinhKem.FileName,
                        publicId
                    );

                    phanBienEntry.FileGopYUrl = fileUrl;
                }
                _db.BaiBaoPhanBiens.Update(phanBienEntry);
                if (phanBienEntry.TienDoPhanBien == "Đã hoàn thành phản biện") 
                {
                    phanBien.SoBaiPhanBien = (phanBien.SoBaiPhanBien ?? 0) + 1;
                    _db.PhanBiens.Update(phanBien);
                }
                int totalAssigned = await _db.BaiBaoPhanBiens
                                             .CountAsync(b => b.BaiBaoId == viewModel.BaiBaoId &&
                                                              b.TienDoPhanBien == "Chấp nhận phản biện");

                int totalSubmitted = await _db.BaiBaoPhanBiens
                                              .CountAsync(b => b.BaiBaoId == viewModel.BaiBaoId && b.NhanXet != null) + 1;

                if (totalAssigned > 0 && totalAssigned == totalSubmitted)
                {
                    var baiBao = await _db.BaiBaos.FindAsync(viewModel.BaiBaoId);
                    if (baiBao != null && baiBao.TrangThai == "Đang chờ phản biện")
                    {
                        baiBao.TrangThai = "Chờ tổng hợp kết quả phản biện";
                        _db.BaiBaos.Update(baiBao);
                    }
                }
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bạn đã gửi kết quả phản biện thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi khi lưu: " + ex.Message);
                await PopulateChiTietViewModelAsync(viewModel, phanBienEntry);
                return View(viewModel);
            }
        }

        private async Task PopulateChiTietViewModelAsync(ChiTietPhanBienViewModel viewModel, BaiBaoPhanBien phanBienEntry)
        {
            viewModel.TieuDeVN = phanBienEntry.BaiBao.TieuDeVn;
            viewModel.TieuDeEN = phanBienEntry.BaiBao.TieuDeEn;
            viewModel.TomTatVN = phanBienEntry.BaiBao.TomTatVn;
            viewModel.TomTatEN = phanBienEntry.BaiBao.TomTatEn;
            viewModel.TuKhoa = phanBienEntry.BaiBao.TuKhoa;
            viewModel.TaiLieuThamKhao = phanBienEntry.BaiBao.TaiLieuThamKhao;
            viewModel.LinhVuc = phanBienEntry.BaiBao.LinhVuc.TenLinhVuc;
            viewModel.HanPhanBien = phanBienEntry.HankethucPhanBien ?? DateTime.Now.AddDays(14);
            var allFiles = await _db.TapTins
                .Where(tt => tt.BaiBaoId == phanBienEntry.BaiBaoId && tt.LoaiTapTin != "Cam kết")
                .ToListAsync();

            var finalFileList = new List<TapTinViewModel>();

            if (allFiles.Any())
            {
                var filesByType = allFiles.GroupBy(f => f.LoaiTapTin);

                foreach (var group in filesByType)
                {
                    var maxDateOfThisType = group.Max(f => f.NgayTai.GetValueOrDefault());
                    var cutoffTime = maxDateOfThisType.AddMinutes(-1);

                    var validFiles = group
                        .Where(f => f.NgayTai.GetValueOrDefault() >= cutoffTime)
                        .Select(tt => new TapTinViewModel
                        {
                            LoaiTapTin = tt.LoaiTapTin,
                            TenFile = tt.TenFile,
                            FileUrl = tt.FileUrl,
                            NgayTai = tt.NgayTai.Value
                        });

                    finalFileList.AddRange(validFiles);
                }
            }
            viewModel.DanhSachTapTin = finalFileList
                .OrderByDescending(f => f.LoaiTapTin == "Chính")
                .ThenBy(f => f.LoaiTapTin)
                .ThenBy(f => f.TenFile)
                .ToList();
        }

        private void PopulateLinhVucList()
        {
            ViewBag.LinhVucList = new SelectList(_db.LinhVucs, "LinhVucId", "TenLinhVuc");
        }

        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(nguoiDungId)) return Unauthorized();

            var nguoiDung = await _db.NguoiDungs.FindAsync(nguoiDungId);
            if (nguoiDung == null) return NotFound();

            var phanBien = await _db.PhanBiens.FirstOrDefaultAsync(pb => pb.NguoiDungId == nguoiDungId);
            if (phanBien == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ phản biện.";
                return RedirectToAction("Index");
            }
            int soBaiDaLam = await _db.BaiBaoPhanBiens
                .CountAsync(bbpb => bbpb.PhanBienId == phanBien.PhanBienId
                                 && bbpb.TienDoPhanBien == "Đã hoàn thành phản biện");
            var viewModel = new HoSoPhanBienViewModel
            {
                NguoiDungId = nguoiDung.NguoiDungId,
                HoTen = nguoiDung.HoTen,
                Email = nguoiDung.Email,
                SoDienThoai = nguoiDung.SoDienThoai,
                NgaySinh = nguoiDung.NgaySinh.HasValue ? nguoiDung.NgaySinh.Value.ToDateTime(TimeOnly.MinValue) : null,
                DiaChi = nguoiDung.DiaChi,
                CoQuan = nguoiDung.CoQuan,
                HocVi = nguoiDung.HocVi,
                GioiTinh = nguoiDung.GioiTinh,
                ORCID = nguoiDung.Orcid,
                AnhDaiDienUrl = nguoiDung.AnhDaiDienUrl,
                LinhVucId = phanBien.LinhVucId,
                TrangThai = phanBien.TrangThai,
                SoBaiDaPhanBien = soBaiDaLam
            };

            PopulateLinhVucList();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoSo(HoSoPhanBienViewModel model)
        {
            var nguoiDungId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (model.NguoiDungId != nguoiDungId) return Unauthorized();

            var dbEmail = await _db.NguoiDungs.Where(nd => nd.NguoiDungId == nguoiDungId).Select(nd => nd.Email).FirstOrDefaultAsync();
            model.Email = dbEmail;

            if (!ModelState.IsValid)
            {
                PopulateLinhVucList();
                model.AnhDaiDienUrl = (await _db.NguoiDungs.FindAsync(nguoiDungId))?.AnhDaiDienUrl;
                var pbInfo = await _db.PhanBiens.FirstOrDefaultAsync(p => p.NguoiDungId == nguoiDungId);
                if (pbInfo != null)
                {
                    model.SoBaiDaPhanBien = await _db.BaiBaoPhanBiens
                       .CountAsync(b => b.PhanBienId == pbInfo.PhanBienId
                                     && b.TienDoPhanBien == "Đã hoàn thành phản biện");
                }
                return View(model);
            }
            try
            {
                var nguoiDung = await _db.NguoiDungs.FindAsync(nguoiDungId);
                var phanBien = await _db.PhanBiens.FirstOrDefaultAsync(pb => pb.NguoiDungId == nguoiDungId);

                if (nguoiDung == null || phanBien == null) return NotFound();

                nguoiDung.HoTen = model.HoTen;
                nguoiDung.SoDienThoai = model.SoDienThoai;
                nguoiDung.NgaySinh = model.NgaySinh.HasValue ? DateOnly.FromDateTime(model.NgaySinh.Value) : null;
                nguoiDung.DiaChi = model.DiaChi;
                nguoiDung.CoQuan = model.CoQuan;
                nguoiDung.HocVi = model.HocVi;
                nguoiDung.GioiTinh = model.GioiTinh;
                nguoiDung.Orcid = model.ORCID;
                phanBien.LinhVucId = model.LinhVucId;
                phanBien.TrangThai = model.TrangThai;
                string newAvatarUrl = nguoiDung.AnhDaiDienUrl;
                bool avatarChanged = false;
                if (model.AnhDaiDienMoi != null && model.AnhDaiDienMoi.Length > 0)
                {
                    string publicId = $"Avatar_{nguoiDungId}_{DateTime.Now.Ticks}";
                    string url = await _cloudinaryService.UploadImage(model.AnhDaiDienMoi.OpenReadStream(), publicId);
                    newAvatarUrl = url;
                    nguoiDung.AnhDaiDienUrl = newAvatarUrl;
                    avatarChanged = true;
                }
                _db.NguoiDungs.Update(nguoiDung);
                _db.PhanBiens.Update(phanBien);
                await _db.SaveChangesAsync();
                if (avatarChanged || model.HoTen != User.Identity.Name)
                {
                    var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    var currentProperties = authResult?.Properties;
                    var claimsIdentity = (ClaimsIdentity)User.Identity;

                    var nameClaim = claimsIdentity.FindFirst(ClaimTypes.Name);
                    if (nameClaim != null) claimsIdentity.RemoveClaim(nameClaim);
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Name, model.HoTen));

                    var avatarClaim = claimsIdentity.FindFirst("AvatarUrl");
                    if (avatarClaim != null) claimsIdentity.RemoveClaim(avatarClaim);
                    claimsIdentity.AddClaim(new Claim("AvatarUrl", newAvatarUrl ?? ""));

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        currentProperties);
                }

                TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                return RedirectToAction("HoSo");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi: " + ex.Message;
                PopulateLinhVucList();
                model.AnhDaiDienUrl = (await _db.NguoiDungs.FindAsync(nguoiDungId))?.AnhDaiDienUrl;
                var pbInfo = await _db.PhanBiens.FirstOrDefaultAsync(p => p.NguoiDungId == nguoiDungId);
                if (pbInfo != null)
                {
                    model.SoBaiDaPhanBien = await _db.BaiBaoPhanBiens
                       .CountAsync(b => b.PhanBienId == pbInfo.PhanBienId
                                     && b.TienDoPhanBien == "Đã hoàn thành phản biện");
                }
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NhanLoiPhanBien(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            try
            {
                var phanBienId = (await _db.PhanBiens.FirstOrDefaultAsync(p => p.NguoiDungId == User.FindFirstValue(ClaimTypes.NameIdentifier)))?.PhanBienId;
                if (phanBienId == null) return Unauthorized();

                var phanBienEntry = await _db.BaiBaoPhanBiens.FirstOrDefaultAsync(b => b.BaiBaoId == id && b.PhanBienId == phanBienId);

                if (phanBienEntry != null && phanBienEntry.TienDoPhanBien == "Chờ xác nhận")
                {
                    phanBienEntry.TienDoPhanBien = "Chấp nhận phản biện";
                    phanBienEntry.NgayPhanHoi = DateTime.Now;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Đã chấp nhận lời mời phản biện.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TuChoiPhanBien(string id, [FromForm] string lyDoTuChoi)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            if (string.IsNullOrWhiteSpace(lyDoTuChoi))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập lý do trước khi từ chối.";
                return RedirectToAction("ChiTietPhanBien", new { id = id });
            }

            try
            {
                var phanBienId = (await _db.PhanBiens.FirstOrDefaultAsync(p => p.NguoiDungId == User.FindFirstValue(ClaimTypes.NameIdentifier)))?.PhanBienId;
                if (phanBienId == null) return Unauthorized();

                var phanBienEntry = await _db.BaiBaoPhanBiens.FirstOrDefaultAsync(b => b.BaiBaoId == id && b.PhanBienId == phanBienId);

                if (phanBienEntry != null && phanBienEntry.TienDoPhanBien == "Chờ xác nhận")
                {
                    phanBienEntry.TienDoPhanBien = "Từ chối phản biện";
                    phanBienEntry.NgayPhanHoi = DateTime.Now;
                    phanBienEntry.LydoTuchoiPhanbien = lyDoTuChoi;
                    await _db.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Đã từ chối phản biện.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}