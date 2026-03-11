# Hệ Thống Quản Lý Bài Báo Khoa Học (Journal Management System)

Dự án Khóa luận Tốt nghiệp (Nhóm 3 thành viên) - Trường Đại học Công Thương TP.HCM (HUIT). 
Mục tiêu của dự án là số hóa và tự động hóa quy trình tiếp nhận, đánh giá phản biện, biên tập và xuất bản bài báo khoa học cho Tạp chí Khoa học Công nghệ của trường.

## Công nghệ sử dụng
* **Phân hệ Web:** C#, ASP.NET Core MVC
* **Phân hệ Desktop:** C# WinForms
* **Cơ sở dữ liệu:** SQL Server, Entity Framework Core (EF Core)
* **Quy trình / Phân tích:** Phân tích thiết kế hệ thống hướng đối tượng (UML).

## Các chức năng chính (Key Features)

Hệ thống được thiết kế tích hợp song song giữa nền tảng Web và Windows Form, phục vụ cho 4 nhóm người dùng (Role) với các luồng nghiệp vụ chuyên biệt:

### 1. Phân hệ Web (Dành cho Tác giả & Phản biện viên)
* **Quản lý Tác giả:** Nộp bài báo (upload file tài liệu), theo dõi trạng thái bài viết (Đang chờ, Đang phản biện, Yêu cầu chỉnh sửa, Đã duyệt).
* **Quản lý Phản biện:** Tiếp nhận yêu cầu phản biện từ Tổng biên tập, đánh giá bài báo, gửi nhận xét và kết quả thẩm định trực tiếp trên hệ thống.

### 2. Phân hệ WinForms (Dành cho Ban Biên Tập & Quản trị viên)
* **Quản lý luồng công việc:** Theo dõi toàn bộ danh sách bài báo nộp vào hệ thống.
* **Phân công phản biện:** Chỉ định phản biện viên phù hợp cho từng bài báo theo chuyên ngành.
* **Quản lý xuất bản (Số Tạp chí):** Tạo, sửa, xóa các số tạp chí; phân bổ các bài báo đã được duyệt vào từng số báo cụ thể.
* **Đồng bộ dữ liệu:** Quản lý tập trung cơ sở dữ liệu, đảm bảo tính nhất quán giữa thông tin trên ứng dụng Desktop và Cổng thông tin Web.

## Điểm nổi bật của dự án
* Xử lý thành công luồng trạng thái phức tạp của một bài báo khoa học (từ lúc nộp thô đến lúc xuất bản chính thức).
* Áp dụng kiến trúc MVC cho phân hệ Web, kết hợp xử lý giao diện truyền thống trên WinForms.
* Thể hiện kỹ năng làm việc nhóm (Teamwork), phân chia module rạch ròi và tích hợp mượt mà giữa 2 nền tảng công nghệ khác nhau.

## Hướng dẫn khởi chạy
1. Clone dự án về máy.
2. Cập nhật chuỗi kết nối SQL Server (Connection String) trong file `appsettings.json` (Web) và `App.config` (WinForms).
3. Chạy các file Script SQL đính kèm để khởi tạo cơ sở dữ liệu và dữ liệu mẫu.
4. Build và Run từng phân hệ tương ứng trên Visual Studio.