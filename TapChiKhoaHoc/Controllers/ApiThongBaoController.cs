using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Hubs;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.Services;
using TapChiKhoaHoc.ViewModels;
namespace TapChiKhoaHoc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiThongBaoController : ControllerBase
    {
        private readonly IHubContext<ThongBaoHub> _hubContext;
        private readonly EmailService _emailService; 
        private readonly QlTapchiContext _context; 
        public ApiThongBaoController(IHubContext<ThongBaoHub> hubContext, EmailService emailService, QlTapchiContext context) 
        {
            _hubContext = hubContext;
            _emailService = emailService;
            _context = context;
        }

        [HttpPost("GuiThongBaoChung")]
        public async Task<IActionResult> GuiThongBaoChung([FromBody] GuiThongBaoViewModel model)
        {
            if (model == null) return BadRequest("Dữ liệu trống");
            try
            {
                var thongBao = new ThongBao
                {
                    NguoiDungId = model.NguoiNhanId,
                    TieuDe = model.TieuDe,
                    NoiDung = model.NoiDung,
                    NgayTao = DateTime.Now,
                    DaXem = false,
                    LinkLienKet = "/BaiBao/DanhSach" 
                };
                _context.ThongBaos.Add(thongBao);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi lưu DB: " + ex.Message);
            }
            await _hubContext.Clients.Group("User_" + model.NguoiNhanId)
                .SendAsync("NhanThongBaoServer", model.NoiDung);

            _ = Task.Run(() =>
            {
                string bodyHtml = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                    <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                </div>
                <div style='padding: 20px; color: #000;'>
                    <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px;'>THÔNG BÁO HỆ THỐNG</h3>
                    <p>Xin chào,</p>
                    <p>Bạn nhận được thông báo mới từ hệ thống với nội dung:</p>
            
                    <div style='background-color: #f8f9fa; border-left: 5px solid rgb(0, 44, 65); padding: 15px; margin: 20px 0;'>
                        <h4 style='margin-top: 0;'>{model.TieuDe}</h4>
                        <p style='margin-bottom: 0;'>{model.NoiDung}</p>
                    </div>
                </div>
                <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                    <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                </div>
            </div>";

                _emailService.SendEmail(model.EmailNguoiNhan, model.TieuDe, bodyHtml);
            });

            return Ok(new { success = true });
        }
    }
}
