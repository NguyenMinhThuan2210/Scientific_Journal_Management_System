using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Hubs;
using TapChiKhoaHoc.Models;

namespace TapChiKhoaHoc.Services
{
    public class KiemTraHanPhanBienService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<ThongBaoHub> _hubContext;
        private readonly EmailService _emailService;

        public KiemTraHanPhanBienService(IServiceProvider serviceProvider, IHubContext<ThongBaoHub> hubContext, EmailService emailService)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
            _emailService = emailService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var hienTai = DateTime.Now;
                var thoiDiemChayTiepTheo = hienTai.Date.AddHours(8);

                if (hienTai > thoiDiemChayTiepTheo)
                {
                    thoiDiemChayTiepTheo = thoiDiemChayTiepTheo.AddDays(1);
                }

                var thoiGianCho = thoiDiemChayTiepTheo - hienTai;
                try
                {
                    await Task.Delay(thoiGianCho, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                try
                {
                    await XuLyGuiThongBao();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi service kiểm tra hạn: {ex.Message}");
                }
            }
        }

        private async Task XuLyGuiThongBao()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<QlTapchiContext>();

                var homNay = DateTime.Now.Date;
                var bayNgayToi = homNay.AddDays(7);
                var danhSachCanNhac = await db.BaiBaoPhanBiens
                    .Include(pb => pb.PhanBien.NguoiDung)
                    .Include(pb => pb.BaiBao)
                    .Where(pb => pb.TienDoPhanBien == "Chấp nhận phản biện"
                                 && pb.HankethucPhanBien != null
                                 && pb.HankethucPhanBien.Value.Date >= homNay
                                 && pb.HankethucPhanBien.Value.Date <= bayNgayToi)
                    .ToListAsync();

                if (!danhSachCanNhac.Any()) return;

                foreach (var item in danhSachCanNhac)
                {
                    var nguoiNhanId = item.PhanBien.NguoiDungId;
                    var email = item.PhanBien.NguoiDung.Email;
                    var soNgayConLai = (item.HankethucPhanBien.Value.Date - homNay).Days;
                    var linkBaiBao = $"/PhanBien/ChiTietPhanBien/{item.BaiBaoId}";
                    string tieuDe = $"[Nhắc nhở] Sắp hết hạn phản biện: {item.BaiBao.TieuDeVn}";
                    string noiDung = $"Bài báo '{item.BaiBao.TieuDeVn}' còn {soNgayConLai} ngày nữa là hết hạn phản biện ({item.HankethucPhanBien.Value:dd/MM/yyyy}). Vui lòng xử lý sớm.";
                    var thongBaoMoi = new ThongBao
                    {
                        NguoiDungId = nguoiNhanId,
                        TieuDe = "Nhắc hạn phản biện",
                        NoiDung = noiDung,
                        NgayTao = DateTime.Now,
                        DaXem = false,
                        LinkLienKet = linkBaiBao
                    };
                    db.ThongBaos.Add(thongBaoMoi);

                    await _hubContext.Clients.Group("User_" + nguoiNhanId)
                        .SendAsync("NhanThongBaoServer", noiDung);
                    string htmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #000;'>
                        <div style='background-color: rgb(0, 44, 65); color:#EECB87; padding: 20px; text-align: center;'>
                            <h2 style='margin: 0; text-transform: uppercase;'>TẠP CHÍ KHOA HỌC</h2>
                        </div>
                        <div style='padding: 20px; color: #000;'>
                            <h3 style='border-bottom: 2px solid #000; padding-bottom: 10px; color: #d9534f;'>NHẮC NHỞ HẠN PHẢN BIỆN</h3>
                            <p>Xin chào <b>{item.PhanBien.NguoiDung.HoTen}</b>,</p>
        
                            <div style='background-color: #fff0f0; border: 1px solid #d9534f; padding: 15px; margin: 20px 0;'>
                                <p style='margin-top: 0; font-weight: bold;'>Bài báo: {item.BaiBao.TieuDeVn}</p>
                                <p>Ngày hết hạn: <b>{item.HankethucPhanBien.Value:dd/MM/yyyy}</b></p>
                                <p style='margin-bottom: 0;'>{noiDung}</p>
                            </div>
                        </div>
                        <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 12px; border-top: 1px solid #000;'>
                            <p style='margin: 0;'>© 2025 Hệ thống Quản lý Tạp chí Khoa học.</p>
                        </div>
                    </div>";

                    _ = Task.Run(() => _emailService.SendEmail(email, tieuDe, htmlBody));
                }
                await db.SaveChangesAsync();
            }
        }
    }
}