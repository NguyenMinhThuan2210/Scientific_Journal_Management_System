using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using TapChiKhoaHoc.Models; 
using TapChiKhoaHoc.Services;
using TapChiKhoaHoc.ViewModels;
namespace TapChiKhoaHoc.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly QlTapchiContext _db;
        private readonly EmailService _emailService;
        public TaiKhoanController(QlTapchiContext db, EmailService emailService)
        {
            _db = db;
            _emailService = emailService;
        }
        private async Task<string> TaoIdTuDong(string tiento, int dodaiso)
        {
            IQueryable<string> truyVanId;
            switch (tiento)
            {
                case "nd":
                    truyVanId = _db.NguoiDungs.Select(nd => nd.NguoiDungId);
                    break;
                case "tk":
                    truyVanId = _db.TaiKhoans.Select(tk => tk.TaiKhoanId);
                    break;
                case "tg":
                    truyVanId = _db.TacGia.Select(tg => tg.TacGiaId);
                    break;
                default:
                    throw new ArgumentException("Tiền tố ID không hợp lệ.");
            }
            var idCuoiCung = await truyVanId
                .Where(x => x.StartsWith(tiento))
                .OrderByDescending(x => x)
                .FirstOrDefaultAsync();

            long soThuTu = 0;

            if (!string.IsNullOrEmpty(idCuoiCung))
            {
                string phanSo = idCuoiCung.Substring(tiento.Length);
                long.TryParse(phanSo, out soThuTu);
            }

            return $"{tiento}{(soThuTu + 1).ToString("D" + dodaiso)}";
        }

        [HttpGet]
        public IActionResult DangNhap(string error = null)
        {
            if (error == "locked")
            {
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị khóa.");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var tk = await _db.TaiKhoans
                .Include(t => t.NguoiDung)
                .FirstOrDefaultAsync(t =>
                t.TenDangNhap == model.TenDangNhap || t.NguoiDung.Email == model.TenDangNhap
                );
            if (tk == null)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
                return View(model);
            }
            bool isPassWordCorrect = BCrypt.Net.BCrypt.Verify(model.MatKhau, tk.MatKhau);
            if (!isPassWordCorrect)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
                return View(model);
            }
            if (tk.VaiTro == "Phản biện" && tk.DaDoiMatKhauLanDau == false)
            {
                HttpContext.Session.SetString("ForceChange_TaiKhoanId", tk.TaiKhoanId);

                return RedirectToAction("DoiMatKhauLanDau");
            }
            if (tk.TrangThai != "Hoạt động" && tk.TrangThai != "Chưa kích hoạt")
            {
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị khóa.");
                return View(model);
            }

            if (tk.VaiTro != "Tác giả" && tk.VaiTro != "Phản biện")
            {
                ModelState.AddModelError(string.Empty, "Đăng nhập thất bại");
                return View(model);
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, tk.NguoiDung.HoTen),
                new Claim(ClaimTypes.Role, tk.VaiTro),    
                new Claim(ClaimTypes.NameIdentifier, tk.NguoiDungId), 
                new Claim("TenDangNhap", tk.TenDangNhap),
                new Claim("AvatarUrl", tk.NguoiDung.AnhDaiDienUrl ?? "")
            };
            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, 
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            };
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            if (tk.VaiTro == "Tác giả")
                return RedirectToAction("Index", "TacGia");
            else
                return RedirectToAction("Index", "PhanBien");
        }
        [HttpGet]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            ViewBag.DanhSachLinhVuc = new SelectList(_db.LinhVucs, "LinhVucId", "TenLinhVuc");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiOtp(DangKyViewModel model)
        {
            ViewBag.DanhSachLinhVuc = new SelectList(_db.LinhVucs, "LinhVucId", "TenLinhVuc");

            if (!ModelState.IsValid)
            {
                return View("DangKy", model);
            }
            bool tenDangNhapTonTai = await _db.TaiKhoans.AnyAsync(tk => tk.TenDangNhap == model.TenDangNhap);
            if (tenDangNhapTonTai)
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã được sử dụng.");
                return View("DangKy", model);
            }
            var nguoiDungHienTai = await _db.NguoiDungs.FirstOrDefaultAsync(nd => nd.Email == model.Email);
            if (nguoiDungHienTai != null)
            {
                var nguoiDungId = nguoiDungHienTai.NguoiDungId;
                bool daLaTacGia = await _db.TaiKhoans
                    .AnyAsync(tk => tk.NguoiDungId == nguoiDungId && tk.VaiTro.Contains("Tác giả"));

                if (daLaTacGia)
                {
                    ModelState.AddModelError("Email", "Email này đã được đăng ký cho tài khoản Tác giả.");
                    return View("DangKy", model);
                }
                bool daLaPhanBien = await _db.TaiKhoans
                    .AnyAsync(tk => tk.NguoiDungId == nguoiDungId && tk.VaiTro.Contains("Phản biện"));

                if (daLaPhanBien)
                {
                    TempData["DaLaPhanBien"] = true;
                    TempData["NguoiDungId"] = nguoiDungId;
                }
            }
            string otp = new Random().Next(100000, 999999).ToString();
            string subject = "MÃ OTP XÁC NHẬN ĐĂNG KÝ - TẠP CHÍ KHOA HỌC";
            string body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                    <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                </div>
                <div style='padding: 20px; color: #000; text-align: center;'>
                    <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px; text-align: left;'>XÁC NHẬN ĐĂNG KÝ TÀI KHOẢN</h3>
                    <p style='text-align: left;'>Chào mừng bạn đến với hệ thống. Mã xác thực (OTP) của bạn là:</p>
        
                    <div style='background-color: #000; color: #fff; display: inline-block; padding: 15px 30px; font-size: 32px; font-weight: bold; letter-spacing: 5px; margin: 20px 0;'>
                        {otp}
                    </div>
        
                    <p style='text-align: left;'>Mã này có hiệu lực trong vòng <b>5 phút</b>. Vui lòng không chia sẻ mã này.</p>
                </div>
                <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                    <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                </div>
            </div>";

            try
            {
                _emailService.SendEmail(model.Email, subject, body);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Không gửi được email xác nhận. Vui lòng thử lại sau.");
                Console.WriteLine(ex.Message);
                return View("DangKy", model);
            }

            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("OTPExpire", DateTime.Now.AddMinutes(5).ToString("o"));
            HttpContext.Session.SetString("DangKyData", JsonSerializer.Serialize(model));
            if (nguoiDungHienTai != null)
                HttpContext.Session.SetString("NguoiDungId", nguoiDungHienTai.NguoiDungId);
            return RedirectToAction("XacNhanOtp");
        }


        [HttpGet]
        public IActionResult XacNhanOtp()
        {
            ViewBag.ExpireTime = HttpContext.Session.GetString("OTPExpire");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanOtp(string otp)
        {
            var correctOtp = HttpContext.Session.GetString("OTP");
            var expireTimeStr = HttpContext.Session.GetString("OTPExpire");
            var jsonData = HttpContext.Session.GetString("DangKyData");
            ViewBag.ExpireTime = expireTimeStr;
            if (string.IsNullOrEmpty(correctOtp) || string.IsNullOrEmpty(expireTimeStr) || string.IsNullOrEmpty(jsonData) || !DateTime.TryParse(expireTimeStr, out var expireTime) || DateTime.Now > expireTime || otp != correctOtp)
            {
                ViewBag.Loi = (otp != correctOtp) ? "Mã OTP không đúng, vui lòng thử lại." : "Phiên làm việc hoặc OTP đã hết hạn, vui lòng đăng ký lại.";
                return View();
            }

            var model = JsonSerializer.Deserialize<DangKyViewModel>(jsonData);
            if (model == null)
            {
                ViewBag.Loi = "Dữ liệu đăng ký không hợp lệ.";
                return View();
            }

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                string nguoiDungIdToUse, newTaiKhoanId, newTacGiaId;
                var existingNguoiDung = await _db.NguoiDungs
                    .FirstOrDefaultAsync(nd => nd.Email.ToLower() == model.Email.ToLower());

                bool daLaPhanBien = false;

                if (existingNguoiDung == null)
                {
                    nguoiDungIdToUse = await TaoIdTuDong("nd", 10);

                    var nguoiDung = new NguoiDung
                    {
                        NguoiDungId = nguoiDungIdToUse,
                        HoTen = model.HoTen,
                        Email = model.Email,
                        SoDienThoai = model.SoDienThoai,
                        NgaySinh = model.NgaySinh.HasValue ? DateOnly.FromDateTime(model.NgaySinh.Value) : null,
                        DiaChi = model.DiaChi,
                        CoQuan = model.CoQuan,
                        HocVi = model.HocVi,
                        GioiTinh = model.GioiTinh,
                        Orcid = model.ORCID
                    };
                    _db.NguoiDungs.Add(nguoiDung);
                }

                else
                {
                    nguoiDungIdToUse = existingNguoiDung.NguoiDungId;
                    daLaPhanBien = await _db.PhanBiens.AnyAsync(pb => pb.NguoiDungId == nguoiDungIdToUse);
                    bool daLaTacGia = await _db.TaiKhoans
                                       .AnyAsync(tk => tk.NguoiDungId == nguoiDungIdToUse && tk.VaiTro.Contains("Tác giả"));

                    if (daLaTacGia)
                    {
                        ViewBag.Loi = "Email này đã được đăng ký cho tài khoản Tác giả.";
                        return View();
                    }
                    if (!daLaPhanBien && !daLaTacGia)
                    {
                        if (string.IsNullOrEmpty(existingNguoiDung.HoTen))
                            existingNguoiDung.HoTen = model.HoTen;

                        if (string.IsNullOrEmpty(existingNguoiDung.SoDienThoai))
                            existingNguoiDung.SoDienThoai = model.SoDienThoai;

                        if (!existingNguoiDung.NgaySinh.HasValue && model.NgaySinh.HasValue)
                            existingNguoiDung.NgaySinh = DateOnly.FromDateTime(model.NgaySinh.Value);

                        if (string.IsNullOrEmpty(existingNguoiDung.DiaChi))
                            existingNguoiDung.DiaChi = model.DiaChi;

                        if (string.IsNullOrEmpty(existingNguoiDung.CoQuan))
                            existingNguoiDung.CoQuan = model.CoQuan;

                        if (string.IsNullOrEmpty(existingNguoiDung.HocVi))
                            existingNguoiDung.HocVi = model.HocVi;

                        if (string.IsNullOrEmpty(existingNguoiDung.Orcid))
                            existingNguoiDung.Orcid = model.ORCID;

                        if (string.IsNullOrEmpty(existingNguoiDung.GioiTinh))
                            existingNguoiDung.GioiTinh = model.GioiTinh;
                    }
                    else
                    {
                        existingNguoiDung.NgaySinh = model.NgaySinh.HasValue
                            ? DateOnly.FromDateTime(model.NgaySinh.Value)
                            : existingNguoiDung.NgaySinh;

                        existingNguoiDung.HocVi = string.IsNullOrEmpty(existingNguoiDung.HocVi)
                            ? model.HocVi
                            : existingNguoiDung.HocVi;

                        existingNguoiDung.Orcid = string.IsNullOrEmpty(existingNguoiDung.Orcid)
                            ? model.ORCID
                            : existingNguoiDung.Orcid;
                    }

                    _db.NguoiDungs.Update(existingNguoiDung);
                }
                if (daLaPhanBien || existingNguoiDung == null)
                {
                    newTaiKhoanId = await TaoIdTuDong("tk", 10);

                    var taiKhoan = new TaiKhoan
                    {
                        TaiKhoanId = newTaiKhoanId,
                        NguoiDungId = nguoiDungIdToUse,
                        TenDangNhap = model.TenDangNhap,
                        MatKhau = BCrypt.Net.BCrypt.HashPassword(model.MatKhau),
                        VaiTro = "Tác giả",
                        TrangThai = "Hoạt động",
                        DaDoiMatKhauLanDau = true
                    };
                    _db.TaiKhoans.Add(taiKhoan);
                }
                else
                {
                    var existingAccount = await _db.TaiKhoans.FirstOrDefaultAsync(tk => tk.NguoiDungId == nguoiDungIdToUse);
                    if (existingAccount == null)
                    {
                        newTaiKhoanId = await TaoIdTuDong("tk", 10);

                        var taiKhoan = new TaiKhoan
                        {
                            TaiKhoanId = newTaiKhoanId,
                            NguoiDungId = nguoiDungIdToUse,
                            TenDangNhap = model.TenDangNhap,
                            MatKhau = BCrypt.Net.BCrypt.HashPassword(model.MatKhau),
                            VaiTro = "Tác giả",
                            TrangThai = "Hoạt động",
                            DaDoiMatKhauLanDau = true
                        };
                        _db.TaiKhoans.Add(taiKhoan);
                    }
                    else if (!existingAccount.VaiTro.Contains("Tác giả"))
                    {
                        existingAccount.VaiTro += ",Tác giả";
                        _db.TaiKhoans.Update(existingAccount);
                    }
                }
                var existingTacGia = await _db.TacGia.FirstOrDefaultAsync(t => t.NguoiDungId == nguoiDungIdToUse);
                if (existingTacGia == null)
                {
                    newTacGiaId = await TaoIdTuDong("tg", 10);

                    var tacGia = new TacGium
                    {
                        TacGiaId = newTacGiaId,
                        NguoiDungId = nguoiDungIdToUse,
                        LinhVucId = model.LinhVucId
                    };
                    _db.TacGia.Add(tacGia);
                }
                else
                {
                    existingTacGia.LinhVucId = model.LinhVucId;
                    _db.TacGia.Update(existingTacGia);
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("OTPExpire");
                HttpContext.Session.Remove("DangKyData");

                TempData["ThongBao"] = "Tạo tài khoản thành công! Vui lòng đăng nhập.";
                return RedirectToAction("DangNhap");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                ViewBag.Loi = "Lỗi khi lưu CSDL: " + errorMessage;
                return View();
            }
        }

        [HttpGet]
        public IActionResult QuenMatKhau()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiOtpQuenMatKhauAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Loi = "Vui lòng nhập địa chỉ email đã đăng ký.";
                return View("QuenMatKhau");
            }

            var danhSachTaiKhoan = await _db.TaiKhoans
                .Include(t => t.NguoiDung)
                .Where(t => t.NguoiDung.Email.ToLower() == email.ToLower())
                .ToListAsync();
            if (!danhSachTaiKhoan.Any())
            {
                ViewBag.Loi = "Email này chưa được đăng ký trong hệ thống.";
                return View("QuenMatKhau");
            }
            if (danhSachTaiKhoan.Count > 1)
            {
                ViewBag.Email = email;
                ViewBag.DanhSachTaiKhoan = danhSachTaiKhoan;
                return View("ChonTaiKhoanQuenMatKhau"); 
            }
            var taiKhoan = danhSachTaiKhoan.First();
            return GuiOtpTheoTaiKhoan(taiKhoan);
        }

        private IActionResult GuiOtpTheoTaiKhoan(TaiKhoan taiKhoan)
        {
            var email = taiKhoan.NguoiDung.Email;
            var otp = new Random().Next(100000, 999999).ToString();

            string subject = "YÊU CẦU ĐẶT LẠI MẬT KHẨU - TẠP CHÍ KHOA HỌC";
            string body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                    <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                </div>
                <div style='padding: 20px; color: #000; text-align: center;'>
                    <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px; text-align: left;'>YÊU CẦU ĐẶT LẠI MẬT KHẨU</h3>
                    <p style='text-align: left;'>Hệ thống nhận được yêu cầu đổi mật khẩu. Mã OTP của bạn là:</p>
            
                    <div style='background-color: #000; color: #fff; display: inline-block; padding: 15px 30px; font-size: 32px; font-weight: bold; letter-spacing: 5px; margin: 20px 0;'>
                        {otp}
                    </div>
            
                    <p style='text-align: left;'>Mã này có hiệu lực trong vòng <b>5 phút</b>.</p>
                </div>
                <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                    <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                </div>
            </div>";
            _emailService.SendEmail(email, subject, body);
            HttpContext.Session.SetString("OTP_Reset", otp);
            HttpContext.Session.SetString("OTPResetExpire", DateTime.Now.AddMinutes(5).ToString("o"));
            HttpContext.Session.SetString("ResetEmail", email);
            HttpContext.Session.SetString("ResetTaiKhoanId", taiKhoan.TaiKhoanId.ToString()); 
            TempData["SuccessMessage"] = $"Mã OTP đã được gửi đến email {email}.";
            return RedirectToAction("NhapOtpQuenMatKhau");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonTaiKhoanQuenMatKhau(string taiKhoanId)
        {
            var taiKhoan = _db.TaiKhoans
                .Include(t => t.NguoiDung)
                .FirstOrDefault(t => t.TaiKhoanId == taiKhoanId);

            if (taiKhoan == null)
            {
                ViewBag.Loi = "Không tìm thấy tài khoản được chọn.";
                return View("QuenMatKhau");
            }

            return GuiOtpTheoTaiKhoan(taiKhoan);
        }

        [HttpGet]
        public IActionResult NhapOtpQuenMatKhau()
        {
            ViewBag.ExpireTime = HttpContext.Session.GetString("OTPResetExpire");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XacNhanOtpQuenMatKhau(string otp)
        {
            var correctOtp = HttpContext.Session.GetString("OTP_Reset");
            var expireTimeStr = HttpContext.Session.GetString("OTPResetExpire");
            ViewBag.ExpireTime = expireTimeStr;

            if (string.IsNullOrEmpty(correctOtp) || string.IsNullOrEmpty(expireTimeStr))
            {
                ViewBag.Loi = "OTP không tồn tại hoặc đã hết hạn, vui lòng thử lại.";
                return View("NhapOtpQuenMatKhau");
            }

            var expireTime = DateTime.Parse(expireTimeStr);
            if (DateTime.Now > expireTime)
            {
                ViewBag.Loi = "OTP đã hết hạn, vui lòng gửi lại mã.";
                return View("NhapOtpQuenMatKhau");
            }

            if (otp != correctOtp)
            {
                ViewBag.Loi = "Mã OTP không chính xác, vui lòng thử lại.";
                return View("NhapOtpQuenMatKhau");
            }
            return RedirectToAction("DoiMatKhauMoi");
        }

        [HttpGet]
        public IActionResult DoiMatKhauMoi()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhauMoi(string matKhauMoi, string xacNhanMatKhau)
        {
            var taiKhoanId = HttpContext.Session.GetString("ResetTaiKhoanId");
            if (string.IsNullOrEmpty(taiKhoanId))
            {
                ViewBag.Loi = "Phiên làm việc đã hết hạn. Vui lòng thực hiện lại từ đầu.";
                return View();
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            var taiKhoan = await _db.TaiKhoans
                .Include(t => t.NguoiDung)
                .FirstOrDefaultAsync(t => t.TaiKhoanId == taiKhoanId);

            if (taiKhoan == null)
            {
                ViewBag.Loi = "Không tìm thấy tài khoản.";
                return View();
            }

            taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
            if (taiKhoan.TrangThai == "Chưa kích hoạt")
                taiKhoan.TrangThai = "Hoạt động";

            await _db.SaveChangesAsync();
            HttpContext.Session.Remove("OTP_Reset");
            HttpContext.Session.Remove("OTPResetExpire");
            HttpContext.Session.Remove("ResetEmail");
            HttpContext.Session.Remove("ResetTaiKhoanId");

            TempData["ThongBao"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }


        [HttpGet]
        public IActionResult GuiLaiOtpDangKy()
        {
            var jsonData = HttpContext.Session.GetString("DangKyData");
            if (string.IsNullOrEmpty(jsonData))
            {
                TempData["ErrorMessage"] = "Phiên đăng ký đã hết hạn, vui lòng bắt đầu lại.";
                return RedirectToAction("DangKy");
            }

            var model = JsonSerializer.Deserialize<DangKyViewModel>(jsonData);

            var otp = new Random().Next(100000, 999999).ToString();
            string subject = "GỬI LẠI MÃ XÁC NHẬN - TẠP CHÍ KHOA HỌC";
            string body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                    <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                </div>
                <div style='padding: 20px; color: #000; text-align: center;'>
                    <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px; text-align: left;'>GỬI LẠI MÃ ĐĂNG KÝ</h3>
                    <p style='text-align: left;'>Đây là mã OTP mới của bạn:</p>
        
                    <div style='background-color: #000; color: #fff; display: inline-block; padding: 15px 30px; font-size: 32px; font-weight: bold; letter-spacing: 5px; margin: 20px 0;'>
                        {otp}
                    </div>
        
                    <p style='text-align: left;'>Mã này có hiệu lực trong vòng <b>5 phút</b>.</p>
                </div>
                <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                    <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                </div>
            </div>";
                        _emailService.SendEmail(model.Email, subject, body);
            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("OTPExpire", DateTime.Now.AddMinutes(5).ToString("o"));

            TempData["SuccessMessage"] = "Đã gửi lại mã OTP. Vui lòng kiểm tra email.";
            return RedirectToAction("XacNhanOtp");
        }

        [HttpGet]
        public IActionResult GuiLaiOtpQuenMatKhau()
        {
            var email = HttpContext.Session.GetString("ResetEmail");
            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "Phiên đặt lại mật khẩu đã hết hạn, vui lòng bắt đầu lại.";
                return RedirectToAction("QuenMatKhau");
            }

            var otp = new Random().Next(100000, 999999).ToString();
            string subject = "GỬI LẠI MÃ ĐẶT LẠI MẬT KHẨU - TẠP CHÍ KHOA HỌC";
            string body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                    <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                </div>
                <div style='padding: 20px; color: #000; text-align: center;'>
                    <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px; text-align: left;'>GỬI LẠI MÃ ĐỔI MẬT KHẨU</h3>
                    <p style='text-align: left;'>Đây là mã OTP mới của bạn:</p>
        
                    <div style='background-color: #000; color: #fff; display: inline-block; padding: 15px 30px; font-size: 32px; font-weight: bold; letter-spacing: 5px; margin: 20px 0;'>
                        {otp}
                    </div>
        
                    <p style='text-align: left;'>Mã này có hiệu lực trong vòng <b>5 phút</b>.</p>
                </div>
                <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                    <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                </div>
            </div>";
            _emailService.SendEmail(email, subject, body);
            HttpContext.Session.SetString("OTP_Reset", otp);
            HttpContext.Session.SetString("OTPResetExpire", DateTime.Now.AddMinutes(5).ToString("o"));

            TempData["SuccessMessage"] = "Đã gửi lại mã OTP. Vui lòng kiểm tra email.";
            return RedirectToAction("NhapOtpQuenMatKhau");
        }

        [HttpGet]
        public IActionResult DoiMatKhauLanDau()
        {
            var tkId = HttpContext.Session.GetString("ForceChange_TaiKhoanId");
            if (string.IsNullOrEmpty(tkId))
            {
                return RedirectToAction("DangNhap");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhauLanDau(string matKhauMoi, string xacNhanMatKhau)
        {
            var tkId = HttpContext.Session.GetString("ForceChange_TaiKhoanId");
            if (string.IsNullOrEmpty(tkId))
            {
                return RedirectToAction("DangNhap");
            }
            if (string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
                return View();
            }
            if (matKhauMoi.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }
            var taiKhoan = await _db.TaiKhoans.FindAsync(tkId);
            if (taiKhoan == null)
            {
                ViewBag.Loi = "Tài khoản không tồn tại.";
                return RedirectToAction("DangNhap");
            }
            try
            {
                taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
                taiKhoan.DaDoiMatKhauLanDau = true;
                if (taiKhoan.TrangThai == "Chưa kích hoạt")
                {
                    taiKhoan.TrangThai = "Hoạt động";
                }

                _db.TaiKhoans.Update(taiKhoan);
                await _db.SaveChangesAsync();
                HttpContext.Session.Remove("ForceChange_TaiKhoanId");

                TempData["ThongBao"] = "Kích hoạt tài khoản thành công! Vui lòng đăng nhập lại.";
                return RedirectToAction("DangNhap");
            }
            catch (Exception ex)
            {
                ViewBag.Loi = "Lỗi hệ thống: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize] 
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin." });
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                return Json(new { success = false, message = "Mật khẩu xác nhận không khớp." });
            }

            if (matKhauMoi.Length < 6)
            {
                return Json(new { success = false, message = "Mật khẩu mới phải có ít nhất 6 ký tự." });
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Không tìm thấy thông tin người dùng." });
            }

            var taiKhoan = await _db.TaiKhoans.FirstOrDefaultAsync(tk => tk.NguoiDungId == userId);
            if (taiKhoan == null || !BCrypt.Net.BCrypt.Verify(matKhauCu, taiKhoan.MatKhau))
            {
                return Json(new { success = false, message = "Mật khẩu cũ không chính xác." });
            }
            try
            {
                taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
                if (!taiKhoan.DaDoiMatKhauLanDau)
                {
                    taiKhoan.DaDoiMatKhauLanDau = true;
                }

                _db.TaiKhoans.Update(taiKhoan);
                await _db.SaveChangesAsync();

                return Json(new { success = true, message = "Đổi mật khẩu thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}
