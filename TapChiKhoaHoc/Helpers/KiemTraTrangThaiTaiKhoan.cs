using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TapChiKhoaHoc.Models;

namespace TapChiKhoaHoc.Helpers
{
    public class KiemTraTrangThaiTaiKhoan : CookieAuthenticationEvents
    {
        private readonly QlTapchiContext _db;

        public KiemTraTrangThaiTaiKhoan(QlTapchiContext db)
        {
            _db = db;   
        }

        public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
        {
            var userPrincipal = context.Principal;
            var userId = userPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }
            var taiKhoan = await _db.TaiKhoans
                .AsNoTracking()
                .FirstOrDefaultAsync(tk => tk.NguoiDungId == userId);
            if (taiKhoan == null || taiKhoan.TrangThai == "Khóa")
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                context.Response.Redirect("/TaiKhoan/DangNhap?error=locked");
            }
        }
    }
}