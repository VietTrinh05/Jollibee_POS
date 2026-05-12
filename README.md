# Hướng dẫn chạy chương trình

## Yêu cầu trước khi chạy

Trước khi chạy chương trình, cần thêm các file cơ sở dữ liệu đi kèm vào Visual Studio để hệ thống có dữ liệu mẫu.

Các file cần sử dụng gồm:

- File `.mdf`
- File `.ldf` / `.log`
- File `.sql`

## Các bước thực hiện

### 1. Thêm Database vào SQL Server

1. Mở **SQL Server Management Studio (SSMS)** hoặc Visual Studio.
2. Attach file `.mdf` vào SQL Server:
   - Chuột phải `Databases`
   - Chọn `Attach...`
   - Chọn file `.mdf`
3. Nếu thiếu file log:
   - Chọn `Remove` ở mục log cũ
   - SQL Server sẽ tự tạo file log mới.

---

### 2. Chạy file SQL

Sau khi attach database:

1. Mở file `.sql`
2. Chọn đúng database
3. Nhấn `Execute`

Mục đích:
- Tạo bảng
- Thêm dữ liệu mẫu
- Khởi tạo hệ thống

---

### 3. Cấu hình trong Visual Studio

1. Mở project bằng Visual Studio
2. Kiểm tra lại `Connection String` trong:
   - `App.config`
   - hoặc `appsettings.json`

Ví dụ:

```xml
<connectionStrings>
    <add name="MyDB"
         connectionString="Data Source=.;Initial Catalog=TenDatabase;Integrated Security=True"/>
</connectionStrings>
```

---

### 4. Chạy chương trình

- Nhấn `Start` hoặc `F5`
- Chương trình sẽ sử dụng dữ liệu mẫu từ database đã thêm.

---

## Lưu ý

- Cần cài:
  - SQL Server
  - SQL Server Management Studio (SSMS)
  - Visual Studio
- Nếu chương trình báo lỗi không tìm thấy database:
  - Kiểm tra lại tên database
  - Kiểm tra connection string
  - Đảm bảo database đã attach thành công
