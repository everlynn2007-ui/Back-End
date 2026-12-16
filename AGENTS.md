# Luật làm bài — GAM106 - Buổi 1: Cửa hàng vật phẩm game

Đọc file này và `YEU_CAU.md` trước khi làm bất cứ việc gì.

## Nguồn chuẩn

- `YEU_CAU.md` (chép từ đề) là nguồn duy nhất. Không thêm, bớt, đổi yêu cầu.
- Chỗ chưa rõ: ghi vào mục "Giả định" trong `YEU_CAU.md`, chọn cách an toàn, báo lại.
- Không "sửa đề cho khớp code". Đề là thứ được chấm, không phải ý kiến của AI.

## Công nghệ (bắt buộc)

- ASP.NET Core Web API, C#, .NET {8 hoặc 9}. EF Core + Pomelo MySQL. Các gói EF cùng bản chính (cùng 8.x hoặc cùng 9.x).
- CSDL tạo bằng Migration. Cấm InMemory, SQLite, `EnsureCreated`, Python, Node.js.
- Tên bảng, cột, kiểu, khóa đúng sơ đồ trong `YEU_CAU.md`. Không tự đổi tên, không tự thêm bảng.

## Kiến trúc

- Controller chỉ nhận request, gọi một Service, trả kết quả.
- Service chứa nghiệp vụ. Thao tác nhiều bước ghi dữ liệu dùng transaction.
- Mọi request/response dùng DTO. Không trả entity ra ngoài.

## Lỗi

- Luôn trả JSON `{"message": "..."}` tiếng Việt có dấu.
- 400 dữ liệu sai, 401 chưa đăng nhập/token hỏng, 403 không đủ quyền, 404 không tìm thấy, 409 xung đột (trùng, sai trạng thái).

## Bảo mật

- Băm mật khẩu. Không DTO nào có `PasswordHash` hoặc mật khẩu, kể cả mặc định.
- Mọi API yêu cầu đăng nhập (FallbackPolicy), chỉ mở đăng ký và đăng nhập.
- Quyền theo vai trò trong nhóm lấy từ CSDL lúc gọi API, không tin claim cũ. Chặn cả người cùng rank nhưng khác nhóm.
- Token trong cookie HttpOnly, không trả trong body.
- Đăng xuất / đổi mật khẩu / bị khóa: token cũ phải hết dùng được.

## Chạy được trên máy khác

- `appsettings.json` có sẵn `ConnectionStrings` mẫu và `Jwt:Key` mẫu (>= 32 ký tự).
- Khởi động tự Migrate và tự tạo dữ liệu mẫu nếu bảng trống.
- Không file nào chỉ có trên máy này (user-secrets, biến môi trường).
- Với bài thi, Jwt:Key mẫu và mật khẩu MySQL mẫu trong `appsettings.json` được phép. Không dùng mật khẩu thật của tài khoản khác.

## Repo

- Không tạo file thử nghiệm, script, báo cáo, ảnh trong repo. Cần thì tạo ngoài repo.
- Không commit `bin/`, `obj/`, `.vs/`, file `.db`.
- Commit theo mã `YC-xx`. Dừng sửa trước hạn 30 phút, chạy lại clone sạch lần cuối rồi push.

## Báo cáo

- Không nói "xong" khi chưa chạy `dotnet build` thành công.
- Mỗi lần xong một yêu cầu ghi: mã YC, file đã sửa, kết quả build, cách thử trên Swagger.
- Phân biệt "đọc code thấy khớp" và "chạy thử thấy đúng".
- Sửa lỗi: tìm và giải thích nguyên nhân trước, rồi mới sửa. Mỗi lần một lỗi.

## Rà bài

- Dùng subagent mới `exam-spec`, `exam-qa-1`..`exam-qa-5`, `exam-preflight`. Không rà trong phiên đã viết code.
- Mỗi lượt rà một tiêu chí, chỉ báo cáo. Mọi kết luận phải có `file:dòng`.
- Tự tái hiện lỗi trên Swagger trước khi sửa. Chọn ngẫu nhiên 3 dòng ĐẠT để mở `file:dòng` kiểm lại.
- Clone sạch sang thư mục khác, xóa DB, chỉ sửa chuỗi kết nối, chạy `dotnet run`, thử 3–4 API.
