namespace TapChiKhoaHoc.Helpers
{
    public static class TrangThaiHelper
    {
        public static string GetBadgeClass(string trangThai)
        {
            var status = trangThai?.Trim() ?? "";

            switch (status)
            {
                case "Chờ duyệt sơ bộ":
                    return "bg-secondary"; 
                case "Đang chờ phản biện":
                case "Chờ tổng hợp kết quả phản biện":
                    return "bg-info text-dark"; 

                case "Từ chối sơ bộ - yêu cầu chỉnh sửa":
                case "Chờ chỉnh sửa sau phản biện":
                case "Chờ chỉnh sửa": 
                    return "bg-warning text-dark"; 

                case "Đã duyệt sơ bộ":
                case "Sẵn sàng xuất bản":
                case "Xuất bản":
                    return "bg-success"; 

                case "Từ chối sơ bộ":
                case "Từ chối sau phản biện":
                case "Từ chối":
                    return "bg-danger"; 

                default:
                    return "bg-light text-dark border"; 
            }
        }
    }
}
