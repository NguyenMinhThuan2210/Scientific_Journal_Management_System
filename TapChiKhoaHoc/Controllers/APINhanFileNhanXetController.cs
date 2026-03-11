using Microsoft.AspNetCore.Mvc;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.Services;

[ApiController]
[Route("api/[controller]")]
public class APINhanFileNhanXetController : ControllerBase
{
    private readonly CloudinaryService _cloudinaryService;

    public APINhanFileNhanXetController(CloudinaryService cloudinaryService, QlTapchiContext dbContext)
    {
        _cloudinaryService = cloudinaryService;
    }

    [HttpPost("DanhGiaCuoiCung/{baiBaoId}")]
    public async Task<IActionResult> PublishFinalReview(string baiBaoId, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("Vui lòng cung cấp file.");
        }
        if (string.IsNullOrEmpty(baiBaoId))
        {
            return BadRequest("Missing required parameters (baiBaoId).");
        }
        string originalExtension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(originalExtension))
        {
            originalExtension = ".docx";
        }
        string publicId = $"review_final_{baiBaoId}_{DateTime.UtcNow.Ticks}{originalExtension}";
        try
        {
            string finalUrl;

            using (var stream = file.OpenReadStream())
            {
                finalUrl = await _cloudinaryService.UploadFile(stream, file.FileName, publicId);
            }
            return Ok(new { Url = finalUrl, Message = "Tải file và cập nhật thành công." });
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return StatusCode(500, $"Lỗi xử lý Server: {innerMessage}");
        }
    }
}