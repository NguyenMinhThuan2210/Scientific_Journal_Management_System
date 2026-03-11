using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using System.IO;
using System.Threading.Tasks;
using TapChiKhoaHoc.ViewModels;

namespace TapChiKhoaHoc.Services
{
    public class CloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly string _uploadFolder = "ScientificJournalReviews";

        public CloudinaryService(CloudinarySettings settings)
        {
            Account account = new Account(
              settings.CloudName,
              settings.ApiKey,
              settings.ApiSecret);

            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }
        public async Task<string> UploadFile(Stream fileStream, string fileName, string publicId)
        {
            string extension = Path.GetExtension(fileName).ToLower();
            if (extension == ".pdf")
            {
                string cleanPublicId = publicId;
                if (cleanPublicId.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    cleanPublicId = cleanPublicId.Substring(0, cleanPublicId.Length - 4);
                }

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(fileName, fileStream),
                    PublicId = cleanPublicId,
                    Folder = _uploadFolder,
                    Overwrite = true
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.Error != null)
                    throw new Exception($"Lỗi upload PDF: {uploadResult.Error.Message}");

                return uploadResult.SecureUrl.ToString();
            }
            else
            {
                var uploadParams = new RawUploadParams()
                {
                    File = new FileDescription(fileName, fileStream),
                    PublicId = publicId, 
                    Folder = _uploadFolder,
                    Overwrite = true
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.Error != null)
                    throw new Exception($"Lỗi upload File Raw: {uploadResult.Error.Message}");

                return uploadResult.SecureUrl.ToString();
            }
        }
        public async Task<string> UploadImage(Stream fileStream, string publicId)
        {
            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(publicId, fileStream),
                PublicId = publicId,
                Folder = _uploadFolder,
                Transformation = new Transformation().Quality("auto").FetchFormat("auto")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.Error != null)
                throw new Exception($"Lỗi upload ảnh: {uploadResult.Error.Message}");

            return uploadResult.SecureUrl.ToString();
        }
    }
}