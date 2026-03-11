using System.Text;
using System.Text.RegularExpressions;

namespace TapChiKhoaHoc.Helpers
{
    public static class CloudinaryHelper
    {
        public static string GetDownloadUrl(string originalUrl, string desiredFileName)
        {
            if (string.IsNullOrEmpty(originalUrl)) return originalUrl;
            int index = originalUrl.IndexOf("/upload/");
            if (index == -1) return originalUrl;
            string finalName = "TaiLieu";
            if (!string.IsNullOrEmpty(desiredFileName))
            {
                finalName = System.IO.Path.GetFileNameWithoutExtension(desiredFileName);
                finalName = ConvertToUnSign(finalName);
                finalName = Regex.Replace(finalName, @"[^a-zA-Z0-9_\-]", "_");
            }
            return originalUrl.Insert(index + 8, $"fl_attachment:{finalName}/");
        }
        private static string ConvertToUnSign(string s)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = s.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }
    }
}