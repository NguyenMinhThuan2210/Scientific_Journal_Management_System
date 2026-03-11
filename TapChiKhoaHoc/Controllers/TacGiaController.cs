using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Security.Claims;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.ViewModels;
using TapChiKhoaHoc.Services;
namespace TapChiKhoaHoc.Controllers
{
    [Authorize(Roles = "Tác giả")]
    public class TacGiaController : Controller
    {
        private readonly QlTapchiContext _db;
        private readonly CloudinaryService _cloudinaryService;

        public TacGiaController(QlTapchiContext db, CloudinaryService cloudinaryService)
        {
            _db = db;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm, string statusFilter)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tacGia = await _db.TacGia.FirstOrDefaultAsync(t => t.NguoiDungId == userId);

            if (tacGia == null)
            {
                return Unauthorized("Không tìm thấy thông tin tác giả.");
            }

            var query = _db.BaiBaos
                .Include(bb => bb.LinhVuc)
                .Include(bb => bb.BaiBaoTacGia)
                .Where(bb => bb.BaiBaoTacGia.Any(btg => btg.TacGiaId == tacGia.TacGiaId));
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(bb => bb.TieuDeVn.Contains(searchTerm) || bb.TieuDeEn.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (statusFilter == "Đang chờ phản biện")
                {
                    query = query.Where(bb => bb.TrangThai == "Đang chờ phản biện" ||
                                             bb.TrangThai == "Chờ tổng hợp kết quả phản biện");
                }
                else
                {
                    query = query.Where(bb => bb.TrangThai == statusFilter);
                }
            }
            var danhSachBaiBao = await query
                .OrderByDescending(bb => bb.NgayGui)
                .Select(bb => new TheoDoiBaiBaoViewModel 
                {
                    BaiBaoId = bb.BaiBaoId,
                    TieuDe = bb.TieuDeVn, 
                    TenLinhVuc = bb.LinhVuc.TenLinhVuc,
                    NgayGui = bb.NgayGui.Value,
                    TrangThai = bb.TrangThai
                })
                .ToListAsync();
            ViewData["CurrentSearch"] = searchTerm;
            ViewData["CurrentStatus"] = statusFilter;
            return View(danhSachBaiBao);
        }
        public async Task<IActionResult> GuiBai()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tacGia = await _db.TacGia
                                  .Include(t => t.NguoiDung)
                                  .Include(t => t.LinhVuc)
                                  .FirstOrDefaultAsync(t => t.NguoiDungId == userId);

            if (tacGia == null || tacGia.NguoiDung == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy hồ sơ tác giả của bạn.";
                return RedirectToAction("Index");
            }

            var viewModel = new GuiBaiViewModel
            {
                CurrentAuthorId = tacGia.TacGiaId,
                CurrentAuthorName = tacGia.NguoiDung.HoTen,
                CurrentAuthorEmail = tacGia.NguoiDung.Email,
                CurrentAuthorCoQuan = tacGia.NguoiDung.CoQuan,

                DanhSachLinhVuc = tacGia.LinhVuc != null ? new List<SelectListItem>
                    {
                        new SelectListItem
                        {
                            Value = tacGia.LinhVucId,
                            Text = tacGia.LinhVuc.TenLinhVuc
                        }
                    } : new List<SelectListItem>()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiBai(GuiBaiViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tacGia = await _db.TacGia
                                  .Include(t => t.NguoiDung)
                                  .Include(t => t.LinhVuc)
                                  .FirstOrDefaultAsync(t => t.NguoiDungId == userId);

            if (tacGia == null)
            {
                return Unauthorized("Không tìm thấy thông tin tác giả.");
            }
            ModelState.Remove("CurrentAuthorId");
            ModelState.Remove("CurrentAuthorName");
            ModelState.Remove("CurrentAuthorEmail");
            ModelState.Remove("CurrentAuthorCoQuan");
            ModelState.Remove("DanhSachLinhVuc");
            if (model.DongTacGia != null && model.DongTacGia.Any())
            {
                var mainAuthorCount = model.DongTacGia.Count(dtg => dtg.IsTacGiaChinh);
                if (mainAuthorCount != 1)
                {
                    ModelState.AddModelError("DongTacGia", $"Bài báo phải có đúng 1 'Tác giả chính' (hiện đang có {mainAuthorCount}).");
                }
                var contactAuthorCount = model.DongTacGia.Count(dtg => dtg.IsTacGiaLienHe);
                if (contactAuthorCount != 1)
                {
                    ModelState.AddModelError("DongTacGia", $"Bài báo phải có đúng 1 'Tác giả liên hệ' (hiện đang có {contactAuthorCount}).");
                }
                else if (!model.DongTacGia[0].IsTacGiaLienHe)
                {
                    ModelState.AddModelError("DongTacGia", "Chỉ người gửi bài (tác giả đầu tiên) mới có thể là 'Tác giả liên hệ'.");
                }
                if (model.DongTacGia[0].IsThanhVien)
                {
                    ModelState.AddModelError("DongTacGia", "Người gửi bài không thể có vai trò 'Thành viên'.");
                }
                if (model.DongTacGia.Skip(1).Any(dtg => dtg.IsTacGiaLienHe))
                {
                    ModelState.AddModelError("DongTacGia", "Chỉ người gửi bài mới được là 'Tác giả liên hệ'.");
                }
                if (model.DongTacGia.Any(dtg => dtg.IsTacGiaChinh && dtg.IsThanhVien))
                {
                    ModelState.AddModelError("DongTacGia", "Một tác giả không thể đồng thời là 'Tác giả chính' và 'Thành viên'.");
                }
            }
            else
            {
                ModelState.AddModelError("DongTacGia", "Phải có ít nhất 1 tác giả.");
            }
            if (!ModelState.IsValid)
            {
                model.DanhSachLinhVuc = tacGia.LinhVuc != null
                    ? new List<SelectListItem>
                    {
                        new SelectListItem
                        {
                            Value = tacGia.LinhVucId,
                            Text = tacGia.LinhVuc.TenLinhVuc
                        }
                    }
                    : new List<SelectListItem>();
                model.CurrentAuthorId = tacGia.TacGiaId;
                model.CurrentAuthorName = tacGia.NguoiDung.HoTen;
                model.CurrentAuthorEmail = tacGia.NguoiDung.Email;
                model.CurrentAuthorCoQuan = tacGia.NguoiDung.CoQuan;

                return View(model);
            }
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                string processedKeywords = null;
                if (!string.IsNullOrEmpty(model.TuKhoa))
                {
                    var keywords = model.TuKhoa.Split(
                            new[] { "\r\n", "\r", "\n" },
                            StringSplitOptions.RemoveEmptyEntries
                        )
                        .Select(k => k.Trim())
                        .Where(k => !string.IsNullOrEmpty(k));

                    processedKeywords = string.Join(", ", keywords);
                }
                var baiBao = new BaiBao
                {
                    BaiBaoId = $"bb{DateTime.Now:yyyyMMddHHmmssfff}",
                    TieuDeVn = model.TieuDeVN,
                    TieuDeEn = model.TieuDeEN ?? model.TieuDeVN,
                    TomTatVn = model.TomTatVN,
                    TomTatEn = model.TomTatEN ?? model.TomTatVN,
                    TrangThai = "Chờ duyệt sơ bộ",
                    NgayGui = DateTime.Now,
                    NgonNgu = model.NgonNgu,
                    LinhVucId = model.LinhVucId,
                    TuKhoa = processedKeywords,
                    TaiLieuThamKhao = model.TaiLieuThamKhao
                };
                _db.BaiBaos.Add(baiBao);
                if (model.FileChinh != null)
                {
                    string ext = Path.GetExtension(model.FileChinh.FileName);
                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_Main_{DateTime.Now.Ticks}{ext}";
                    string url = await _cloudinaryService.UploadFile(
                        model.FileChinh.OpenReadStream(),
                        model.FileChinh.FileName,
                        publicId
                    );
                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Chính",
                        TenFile = model.FileChinh.FileName, 
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }
                if (model.FilePhuLuc != null)
                {
                    string ext = Path.GetExtension(model.FilePhuLuc.FileName);
                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_PhuLuc_{DateTime.Now.Ticks}{ext}"; 

                    string url = await _cloudinaryService.UploadFile(
                        model.FilePhuLuc.OpenReadStream(),
                        model.FilePhuLuc.FileName,
                        publicId
                    );
                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Phụ lục",
                        TenFile = model.FilePhuLuc.FileName,
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }
                if (model.FileCamKet != null)
                {
                    string ext = Path.GetExtension(model.FileCamKet.FileName);
                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_CamKet_{DateTime.Now.Ticks}{ext}"; 

                    string url = await _cloudinaryService.UploadFile(
                        model.FileCamKet.OpenReadStream(),
                        model.FileCamKet.FileName,
                        publicId
                    );

                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Cam kết",
                        TenFile = model.FileCamKet.FileName,
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }
                if (model.FileHinhAnh != null && model.FileHinhAnh.Any())
                {
                    foreach (var file in model.FileHinhAnh)
                    {
                        string ext = Path.GetExtension(file.FileName);
                        string imgPublicId = $"BaiBao_{baiBao.BaiBaoId}_Img_{Guid.NewGuid()}{ext}";
                        string url = await _cloudinaryService.UploadImage(file.OpenReadStream(), imgPublicId);

                        _db.TapTins.Add(new TapTin
                        {
                            BaiBaoId = baiBao.BaiBaoId,
                            LoaiTapTin = "Hình ảnh",
                            TenFile = file.FileName, 
                            FileUrl = url,           
                            NgayTai = DateTime.Now
                        });
                    }
                }
                if (model.DongTacGia != null)
                {
                    foreach (var dongTacGia in model.DongTacGia)
                    {
                        if (string.IsNullOrEmpty(dongTacGia.TacGiaId)) continue;

                        if (dongTacGia.IsTacGiaChinh)
                        {
                            _db.BaiBaoTacGia.Add(new BaiBaoTacGium
                            {
                                BaiBaoId = baiBao.BaiBaoId,
                                TacGiaId = dongTacGia.TacGiaId,
                                VaiTro = "Tác giả chính"
                            });
                        }
                        if (dongTacGia.IsTacGiaLienHe)
                        {
                            _db.BaiBaoTacGia.Add(new BaiBaoTacGium
                            {
                                BaiBaoId = baiBao.BaiBaoId,
                                TacGiaId = dongTacGia.TacGiaId,
                                VaiTro = "Tác giả liên hệ"
                            });
                        }
                        if (dongTacGia.IsThanhVien)
                        {
                            _db.BaiBaoTacGia.Add(new BaiBaoTacGium
                            {
                                BaiBaoId = baiBao.BaiBaoId,
                                TacGiaId = dongTacGia.TacGiaId,
                                VaiTro = "Thành viên"
                            });
                        }
                    }
                }
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Nộp bài báo thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Đã xảy ra lỗi khi nộp bài: " + ex.InnerException?.Message);
                model.DanhSachLinhVuc = tacGia.LinhVuc != null
                    ? new List<SelectListItem> { new SelectListItem { Value = tacGia.LinhVucId, Text = tacGia.LinhVuc.TenLinhVuc } }
                    : new List<SelectListItem>();
                model.CurrentAuthorId = tacGia.TacGiaId;
                model.CurrentAuthorName = tacGia.NguoiDung.HoTen;
                model.CurrentAuthorEmail = tacGia.NguoiDung.Email;
                model.CurrentAuthorCoQuan = tacGia.NguoiDung.CoQuan;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }
            var tacGia = await _db.TacGia
                                .Include(t => t.NguoiDung)
                                .FirstOrDefaultAsync(t => t.NguoiDungId == userId);
            if (tacGia == null || tacGia.NguoiDung == null)
            {
                var nguoiDung = await _db.NguoiDungs.FindAsync(userId);
                if (nguoiDung == null) return NotFound("Không tìm thấy người dùng.");
                if (tacGia == null)
                {
                    var firstLinhVuc = await _db.LinhVucs.FirstOrDefaultAsync();
                    if (firstLinhVuc == null)
                    {
                        TempData["ErrorMessage"] = "Hệ thống chưa có lĩnh vực. Vui lòng liên hệ quản trị viên.";
                        return RedirectToAction("Index");
                    }
                    var tgIdStrings = await _db.TacGia
                                        .Where(t => t.TacGiaId.StartsWith("tg"))
                                        .Select(t => t.TacGiaId.Substring(2))
                                        .ToListAsync();

                    var lastTgNumericId = tgIdStrings
                                        .Select(numStr => long.Parse(numStr))
                                        .OrderByDescending(num => num)
                                        .FirstOrDefault();

                    string newTacGiaId;
                    if (lastTgNumericId == 0) newTacGiaId = "tg0000000001";
                    else newTacGiaId = $"tg{lastTgNumericId + 1:D10}";
                    tacGia = new TacGium
                    {
                        TacGiaId = newTacGiaId,
                        NguoiDungId = userId,
                        LinhVucId = firstLinhVuc.LinhVucId,
                        TieuSu = ""
                    };

                    _db.TacGia.Add(tacGia);
                    await _db.SaveChangesAsync();

                    tacGia.NguoiDung = nguoiDung;
                }
            }

            var viewModel = new HoSoTacGiaViewModel
            {
                NguoiDungId = tacGia.NguoiDung.NguoiDungId,
                HoTen = tacGia.NguoiDung.HoTen,
                Email = tacGia.NguoiDung.Email,
                SoDienThoai = tacGia.NguoiDung.SoDienThoai,
                NgaySinh = tacGia.NguoiDung.NgaySinh.HasValue
                           ? tacGia.NguoiDung.NgaySinh.Value.ToDateTime(TimeOnly.MinValue)
                           : null,
                DiaChi = tacGia.NguoiDung.DiaChi,
                CoQuan = tacGia.NguoiDung.CoQuan,
                HocVi = tacGia.NguoiDung.HocVi,
                GioiTinh = tacGia.NguoiDung.GioiTinh,
                ORCID = tacGia.NguoiDung.Orcid,
                AnhDaiDienUrl = tacGia.NguoiDung.AnhDaiDienUrl,
                TieuSu = tacGia.TieuSu,
                LinhVucId = tacGia.LinhVucId,
                DanhSachLinhVuc = new SelectList(_db.LinhVucs, "LinhVucId", "TenLinhVuc")
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoSo(HoSoTacGiaViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || model.NguoiDungId != userId)
            {
                return Unauthorized();
            }
            var dbEmail = await _db.NguoiDungs.Where(nd => nd.NguoiDungId == userId).Select(nd => nd.Email).FirstOrDefaultAsync();
            model.Email = dbEmail;

            if (!ModelState.IsValid)
            {
                model.DanhSachLinhVuc = new SelectList(_db.LinhVucs, "LinhVucId", "TenLinhVuc");
                model.AnhDaiDienUrl = (await _db.NguoiDungs.FindAsync(userId))?.AnhDaiDienUrl;
                return View(model); 
            }

            var nguoiDung = await _db.NguoiDungs.FindAsync(userId);
            var tacGia = await _db.TacGia.FirstOrDefaultAsync(t => t.NguoiDungId == userId);

            if (nguoiDung == null || tacGia == null)
            {
                return NotFound();
            }

            if (model.AnhDaiDienMoi != null && model.AnhDaiDienMoi.Length > 0)
            {
                string publicId = $"Avatar_{userId}_{DateTime.Now.Ticks}";
                string url = await _cloudinaryService.UploadImage(model.AnhDaiDienMoi.OpenReadStream(), publicId);
                nguoiDung.AnhDaiDienUrl = url;
            }

            nguoiDung.HoTen = model.HoTen;
            nguoiDung.SoDienThoai = model.SoDienThoai;
            nguoiDung.NgaySinh = model.NgaySinh.HasValue
                               ? DateOnly.FromDateTime(model.NgaySinh.Value)
                               : null;
            nguoiDung.DiaChi = model.DiaChi;
            nguoiDung.CoQuan = model.CoQuan;
            nguoiDung.HocVi = model.HocVi;
            nguoiDung.GioiTinh = model.GioiTinh;
            nguoiDung.Orcid = model.ORCID;

            tacGia.TieuSu = model.TieuSu;
            tacGia.LinhVucId = model.LinhVucId;
            try
            {
                _db.NguoiDungs.Update(nguoiDung);
                _db.TacGia.Update(tacGia);
                await _db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
                var identity = (ClaimsIdentity)User.Identity;
                var oldAvatarClaim = identity.FindFirst("AvatarUrl");
                if (oldAvatarClaim != null)
                {
                    identity.RemoveClaim(oldAvatarClaim);
                }
                identity.AddClaim(new Claim("AvatarUrl", nguoiDung.AnhDaiDienUrl ?? ""));
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, principal);
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Không thể lưu thay đổi. " + ex.Message);
                model.AnhDaiDienUrl = nguoiDung.AnhDaiDienUrl; 
                return View(model);
            }

            return RedirectToAction("HoSo");
        }

        [HttpGet]
        public async Task<IActionResult> ChiTietBaiBao(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var baiBao = await _db.BaiBaos
                .Include(b => b.LinhVuc)
                .Include(b => b.BaiBaoTacGia).ThenInclude(tg => tg.TacGia).ThenInclude(u => u.NguoiDung)
                .Include(b => b.TapTins)
                .Include(b => b.BaiBaoSoTapChis).ThenInclude(bs => bs.So)
                .FirstOrDefaultAsync(b => b.BaiBaoId == id);

            if (baiBao == null) return NotFound();

            var thongTinSo = baiBao.BaiBaoSoTapChis.FirstOrDefault();
            string? finalFileUrl = baiBao.FileNhanXetCuoiCungUrl;
            if (!string.IsNullOrEmpty(finalFileUrl) && !finalFileUrl.StartsWith("http"))
            {
                finalFileUrl = $"https://res.cloudinary.com/devhuhoz7/raw/upload/{finalFileUrl}";
            }

            var viewModel = new ChiTietBaiBaoViewModel
            {
                BaiBaoId = baiBao.BaiBaoId,
                TieuDeVn = baiBao.TieuDeVn,
                TieuDeEn = baiBao.TieuDeEn,
                TomTatVn = baiBao.TomTatVn,
                TomTatEn = baiBao.TomTatEn,
                TuKhoa = baiBao.TuKhoa,
                TenLinhVuc = baiBao.LinhVuc.TenLinhVuc,
                LinhVucId = baiBao.LinhVucId,
                LyDoTuChoiSoBo = baiBao.LyDoTuChoiSoBo,
                QuyetDinhCuoiCung = baiBao.QuyetDinhCuoiCung,
                FileNhanXetCuoiCungUrl = finalFileUrl,
                NgonNgu = baiBao.NgonNgu,
                TrangThai = baiBao.TrangThai,
                TaiLieuThamKhao = baiBao.TaiLieuThamKhao,
                NgayGui = baiBao.NgayGui,
                NgayXuLySoBo = baiBao.NgayXuLySoBo,
                NgayXuatBan = baiBao.NgayXuatBan,
                NgayTongHopKetQuaPhanBien = baiBao.NgayTongHopKetQuaPhanBien,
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
                    LoaiTapTin = f.LoaiTapTin,
                    NgayTai = f.NgayTai.HasValue ? f.NgayTai.Value : f.NgayTai ?? DateTime.MinValue
                }).ToList(),
                KetQuaPhanBien = new List<PhanBienViewModel>()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> TimKiemTacGia(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 3)
            {
                return Json(new List<object>());
            }

            var tacGiaHienTai = await _db.TacGia.FirstOrDefaultAsync(t =>
                            t.NguoiDungId == User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (tacGiaHienTai == null)
            {
                return Unauthorized();
            }
            var results = await _db.TacGia
                .Include(t => t.NguoiDung)
                .Where(t =>
                    (t.NguoiDung.HoTen.Contains(query) || t.NguoiDung.Email.Contains(query)) &&
                    t.TacGiaId != tacGiaHienTai.TacGiaId &&
                    t.LinhVucId == tacGiaHienTai.LinhVucId
                )
                .Select(t => new {
                    tacGiaId = t.TacGiaId,
                    hoTen = t.NguoiDung.HoTen,
                    email = t.NguoiDung.Email,
                    coQuan = t.NguoiDung.CoQuan
                })
                .Take(10) 
                .ToListAsync();

            return Json(results);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDongTacGia(string hoTen, string email, string coQuan, string soDienThoai)
        {
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(email))
            {
                return BadRequest("Vui lòng nhập Họ tên và Email.");
            }
            var emailDaTonTai = await _db.NguoiDungs.AnyAsync(nd => nd.Email == email);
            if (emailDaTonTai)
            {
                return BadRequest("Email này đã tồn tại. Vui lòng chọn chức năng tìm kiếm.");
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var nguoiDungGuiId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var tacGiaGui = await _db.TacGia.FirstOrDefaultAsync(t => t.NguoiDungId == nguoiDungGuiId);
                if (tacGiaGui == null || string.IsNullOrEmpty(tacGiaGui.LinhVucId))
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Lỗi: Không tìm thấy lĩnh vực của tác giả gửi bài.");
                }
                var linhVucCuaTacGia = tacGiaGui.LinhVucId;
                var lastNdId = await _db.NguoiDungs
                    .Select(x => x.NguoiDungId)
                    .Where(x => x.StartsWith("nd"))
                    .OrderByDescending(x => x.Length)
                    .ThenByDescending(x => x)         
                    .FirstOrDefaultAsync();

                long nextNdNum = 1;
                if (!string.IsNullOrEmpty(lastNdId) && lastNdId.Length > 2)
                {
                    if (long.TryParse(lastNdId.Substring(2), out long currentNum))
                    {
                        nextNdNum = currentNum + 1;
                    }
                }
                string newNguoiDungId = $"nd{nextNdNum:D10}";
                var lastTgId = await _db.TacGia
                    .Select(x => x.TacGiaId)
                    .Where(x => x.StartsWith("tg"))
                    .OrderByDescending(x => x.Length)
                    .ThenByDescending(x => x)
                    .FirstOrDefaultAsync();

                long nextTgNum = 1;
                if (!string.IsNullOrEmpty(lastTgId) && lastTgId.Length > 2)
                {
                    if (long.TryParse(lastTgId.Substring(2), out long currentNum))
                    {
                        nextTgNum = currentNum + 1;
                    }
                }
                string newTacGiaId = $"tg{nextTgNum:D10}";
                var nguoiDung = new NguoiDung
                {
                    NguoiDungId = newNguoiDungId,
                    HoTen = hoTen,
                    Email = email,
                    SoDienThoai = soDienThoai,
                    CoQuan = coQuan
                };
                _db.NguoiDungs.Add(nguoiDung);
                var linhVucMacDinh = await _db.LinhVucs.FirstOrDefaultAsync();

                var tacGia = new TacGium
                {
                    TacGiaId = newTacGiaId,
                    NguoiDungId = newNguoiDungId,
                    LinhVucId = linhVucCuaTacGia 
                };
                _db.TacGia.Add(tacGia);

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new
                {
                    tacGiaId = tacGia.TacGiaId,
                    hoTen = nguoiDung.HoTen,
                    email = nguoiDung.Email,
                    coQuan = nguoiDung.CoQuan
                });
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync();
                var errorMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                return StatusCode(500, "Lỗi CSDL: " + errorMessage);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, "Lỗi hệ thống: " + errorMessage);
            }
        }

        [HttpGet]
        public async Task<IActionResult> NopLaiBaiBao(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tacGia = await _db.TacGia.FirstOrDefaultAsync(t => t.NguoiDungId == userId);
            var baiBao = await _db.BaiBaos.FirstOrDefaultAsync(bb => bb.BaiBaoId == id);

            if (baiBao == null || tacGia == null) return NotFound();
            var allFiles = await _db.TapTins
                            .Where(tt => tt.BaiBaoId == id)
                            .OrderByDescending(tt => tt.NgayTai) 
                            .ToListAsync();
            var fileChinh = allFiles.FirstOrDefault(f => f.LoaiTapTin == "Chính");
            var filePhuLuc = allFiles.FirstOrDefault(f => f.LoaiTapTin == "Phụ lục");
            var fileCamKet = allFiles.FirstOrDefault(f => f.LoaiTapTin == "Cam kết");
            var countHinhAnh = allFiles.Count(f => f.LoaiTapTin == "Hình ảnh");
            var laTacGia = await _db.BaiBaoTacGia.AnyAsync(btg => btg.BaiBaoId == id && btg.TacGiaId == tacGia.TacGiaId);
            if (!laTacGia) return Forbid();
            if (baiBao.TrangThai != "Từ chối sơ bộ - yêu cầu chỉnh sửa" 
                && baiBao.TrangThai != "Chờ chỉnh sửa"
                && baiBao.TrangThai != "Chờ chỉnh sửa sau phản biện")
            {
                TempData["ErrorMessage"] = "Trạng thái bài báo không cho phép chỉnh sửa.";
                return RedirectToAction("ChiTietBaiBao", new { id = id });
            }

            var model = new NopLaiBaiBaoViewModel
            {
                BaiBaoId = baiBao.BaiBaoId,
                LyDoTuChoi = baiBao.LyDoTuChoiSoBo,
                TieuDeVn = baiBao.TieuDeVn,
                TieuDeEn = baiBao.TieuDeEn,
                TomTatVn = baiBao.TomTatVn,
                TomTatEn = baiBao.TomTatEn,
                TuKhoa = baiBao.TuKhoa,
                TaiLieuThamKhao = baiBao.TaiLieuThamKhao,
                OldFileChinhUrl = fileChinh?.FileUrl,
                OldFileChinhName = fileChinh?.TenFile,

                OldFilePhuLucUrl = filePhuLuc?.FileUrl,
                OldFilePhuLucName = filePhuLuc?.TenFile,

                OldFileCamKetUrl = fileCamKet?.FileUrl,
                OldFileCamKetName = fileCamKet?.TenFile,

                OldFileHinhAnhCount = countHinhAnh
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NopLaiBaiBao(NopLaiBaiBaoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var baiBao = await _db.BaiBaos.FindAsync(model.BaiBaoId);
            if (baiBao == null) return NotFound();

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                baiBao.TieuDeVn = model.TieuDeVn;
                baiBao.TieuDeEn = model.TieuDeEn;
                baiBao.TomTatVn = model.TomTatVn;       
                baiBao.TomTatEn = model.TomTatEn;
                baiBao.TuKhoa = model.TuKhoa;
                baiBao.TaiLieuThamKhao = model.TaiLieuThamKhao;
                baiBao.NgayGui = DateTime.Now;
                string trangThaiCu = baiBao.TrangThai;
                string quyetDinh = baiBao.QuyetDinhCuoiCung;
                if (trangThaiCu == "Từ chối sơ bộ - yêu cầu chỉnh sửa" || trangThaiCu == "Chờ chỉnh sửa")
                {
                    baiBao.TrangThai = "Chờ duyệt sơ bộ";
                }
                else if (trangThaiCu == "Chờ chỉnh sửa sau phản biện")
                {
                    if (quyetDinh == "Sửa lại để có thể đăng")
                    {
                        baiBao.TrangThai = "Đang chờ phản biện";
                    }
                    else if (quyetDinh == "Sửa lại và không cần gửi phản biện")
                    {
                        baiBao.TrangThai = "Chờ tổng hợp kết quả phản biện";
                    }
                    else
                    {
                        baiBao.TrangThai = "Chờ duyệt sơ bộ";
                    }
                }
                else
                {
                    baiBao.TrangThai = "Chờ duyệt sơ bộ";
                }
                if (model.FileChinhMoi != null)
                {
                    string ext = Path.GetExtension(model.FileChinhMoi.FileName);
                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_Main_{DateTime.Now.Ticks}{ext}";

                    string url = await _cloudinaryService.UploadFile(
                        model.FileChinhMoi.OpenReadStream(),
                        model.FileChinhMoi.FileName,
                        publicId
                    );

                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Chính",
                        TenFile = model.FileChinhMoi.FileName, 
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }

                if (model.FilePhuLucMoi != null)
                {
                    string ext = Path.GetExtension(model.FilePhuLucMoi.FileName);

                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_PhuLuc_{DateTime.Now.Ticks}{ext}";
                    string url = await _cloudinaryService.UploadFile(
                        model.FilePhuLucMoi.OpenReadStream(),
                        model.FilePhuLucMoi.FileName, 
                        publicId
                    );

                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Phụ lục",
                        TenFile = model.FilePhuLucMoi.FileName,
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }

                if (model.FileCamKetMoi != null)
                {
                    string ext = Path.GetExtension(model.FileCamKetMoi.FileName);
                    string publicId = $"BaiBao_{baiBao.BaiBaoId}_CamKet_{DateTime.Now.Ticks}{ext}";
                    string url = await _cloudinaryService.UploadFile(
                        model.FileCamKetMoi.OpenReadStream(),
                        model.FileCamKetMoi.FileName, 
                        publicId
                    );

                    _db.TapTins.Add(new TapTin
                    {
                        BaiBaoId = baiBao.BaiBaoId,
                        LoaiTapTin = "Cam kết",
                        TenFile = model.FileCamKetMoi.FileName,
                        FileUrl = url,
                        NgayTai = DateTime.Now
                    });
                }

                if (model.FileHinhAnhMoi != null && model.FileHinhAnhMoi.Any())
                {
                    foreach (var file in model.FileHinhAnhMoi)
                    {
                        string ext = Path.GetExtension(file.FileName); 
                        string imgPublicId = $"BaiBao_{baiBao.BaiBaoId}_Img_Resubmit_{Guid.NewGuid()}{ext}"; // Thêm đuôi vào
                        string url = await _cloudinaryService.UploadImage(file.OpenReadStream(), imgPublicId);

                        _db.TapTins.Add(new TapTin
                        {
                            BaiBaoId = baiBao.BaiBaoId,
                            LoaiTapTin = "Hình ảnh",
                            TenFile = file.FileName,
                            FileUrl = url,
                            NgayTai = DateTime.Now
                        });
                    }
                }

                _db.BaiBaos.Update(baiBao);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Đã nộp lại bài báo thành công. Vui lòng chờ biên tập viên duyệt lại.";
                return RedirectToAction("Index", new { id = model.BaiBaoId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
                return View(model);
            }
        }
    }
}