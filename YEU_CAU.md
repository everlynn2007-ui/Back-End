# Yêu cầu đề thi — GAM106 - Buổi 1: Cửa hàng vật phẩm game

Subagent `exam-spec` đọc file này để tách bảng yêu cầu. Chép nguyên văn đề vào đây, không tóm tắt.

## Toàn văn đề

{Dán nguyên văn Phần II, III, IV của đề vào đây.}

## Sơ đồ CSDL

{Gõ lại từ hình trong đề thành bảng.}

| Bảng | Cột | Kiểu | Khóa chính | Khóa ngoại | Unique | Cho phép NULL |
|---|---|---|---|---|---|---|

## Bảng yêu cầu

Do `exam-spec` điền. Mỗi dòng một điều kiện kiểm được.

| Mã | Câu gốc trong đề | Loại | Cách kiểm | Trạng thái |
|---|---|---|---|---|

`Loại`: CSDL, Dữ liệu mẫu, Chức năng, Ràng buộc, Phân quyền, Bảo mật, Nộp bài.

## Giả định

| Chỗ đề chưa rõ | Cách hiểu chọn | Lý do |
|---|---|---|

## Bảng tự chấm trước khi nộp

Đánh dấu ô chỉ khi đã tự kiểm, không phải khi AI nói đã làm.

| Mức | Điều kiện | Đã tự kiểm? | Cách tự kiểm | Bằng chứng |
|---|---|---|---|---|
| 1 | ASP.NET Core C#, EF Core, MySQL; CSDL bằng Migration | ☐ | Xem `*.csproj` và `Migrations/` | |
| 1 | Tên bảng, cột, kiểu, khóa khớp sơ đồ | ☐ | `exam-qa-2` + mở bảng trong Workbench | |
| 1 | Clone sạch, chỉ sửa chuỗi kết nối là chạy; đủ dữ liệu mẫu | ☐ | Clone sang thư mục khác, xóa DB, `dotnet run` | |
| 1 | Swagger hiện đủ API | ☐ | Đếm API so với bảng yêu cầu | |
| 2 | Yêu cầu loại Chức năng, Ràng buộc đều ĐẠT | ☐ | `exam-qa-1` + kịch bản Swagger | |
| 2 | Thao tác nhiều bước nằm trong transaction | ☐ | `exam-qa-5`; thử ca lỗi giữa chừng | |
| 2 | Lỗi trả JSON có `message` tiếng Việt có dấu, mã HTTP đúng | ☐ | Thử 5 ca lỗi bất kỳ | |
| 2 | Không response chứa mật khẩu, `PasswordHash`, entity | ☐ | `exam-qa-5`; xem body từng API | |
| 3 | JWT; phân quyền theo Role | ☐ | `exam-qa-3` | |
| 3 | Phân quyền theo Rank đọc từ CSDL lúc gọi; chặn Leader nhóm khác | ☐ | `exam-qa-3`; kịch bản ca 10, 11 | |
| 4 | Token chỉ trong cookie HttpOnly, không có trong body | ☐ | Kịch bản ca 3 | |
| 4 | Đăng xuất, đổi mật khẩu làm token cũ hết hiệu lực | ☐ | Kịch bản ca 15 | |
| Nộp | Không `bin/`, `obj/`, `.vs/`, file rác; không mật khẩu thật; repo Public; commit trước hạn | ☐ | Nhìn GitHub bằng mắt | |
