CREATE DATABASE JollibeeDatabase;
GO
USE JollibeeDatabase;
GO
CREATE TABLE KhachHang (
    MaKH INT IDENTITY PRIMARY KEY,
    TenKH NVARCHAR(100),
    SoDT VARCHAR(15) UNIQUE,
    DiaChi NVARCHAR(200),
    DiemTichLuy INT DEFAULT 0,
    NgayDangKy DATE DEFAULT GETDATE()
);

/* --- NHÂN VIÊN --- */
CREATE TABLE NhanVien (
    MaNV INT IDENTITY PRIMARY KEY,
    HoTen NVARCHAR(100),
    ChucVu NVARCHAR(50),
    NgayVaoLam DATE,
    SoDT VARCHAR(15),
    TrangThai BIT DEFAULT 1
);

/* --- TÀI KHOẢN ĐĂNG NHẬP --- */
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(100),
    Quyen NVARCHAR(30),
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV)
);

/* --- MÓN ĂN --- */
CREATE TABLE MonAn (
    MaMon VARCHAR(10) PRIMARY KEY,
    TenMon NVARCHAR(100),
    DonGia DECIMAL(18,2),
    LoaiMon NVARCHAR(50),
    TrangThai BIT DEFAULT 1
);

/* --- COMBO --- */
CREATE TABLE Combo (
    MaCombo VARCHAR(10) PRIMARY KEY,
    TenCombo NVARCHAR(100),
    DonGia DECIMAL(18,2),
    TrangThai BIT DEFAULT 1
);


/* --- KHUYẾN MÃI (có đổi món miễn phí) --- */
CREATE TABLE KhuyenMai (
    MaKM VARCHAR(10) PRIMARY KEY,
    TenKM NVARCHAR(100),
    LoaiKM NVARCHAR(20),    -- %, VND, FREE_ITEM
    GiaTri DECIMAL(18,2),
    MaMonFree VARCHAR(10) NULL REFERENCES MonAn(MaMon),
    DiemDoi INT NULL,       -- số điểm cần đổi (20)
    NgayBD DATE,
    NgayKT DATE,
    TrangThai BIT DEFAULT 1
);

/* --- ĐƠN HÀNG --- */
CREATE TABLE DonHang (
    MaDH INT IDENTITY PRIMARY KEY,
    MaKH INT FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaNV INT FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2),
    DiemCong INT DEFAULT 0,
    MaKM VARCHAR(10) NULL FOREIGN KEY REFERENCES KhuyenMai(MaKM),
    GhiChu NVARCHAR(200)
);

/* --- CHI TIẾT ĐƠN HÀNG --- */
CREATE TABLE CT_DonHang (
    MaCT INT IDENTITY PRIMARY KEY,
    MaDH INT FOREIGN KEY REFERENCES DonHang(MaDH),
    MaMon VARCHAR(10) NULL FOREIGN KEY REFERENCES MonAn(MaMon),
    MaCombo VARCHAR(10) NULL FOREIGN KEY REFERENCES Combo(MaCombo),
    SoLuong INT,
    DonGia DECIMAL(18,2),
    ThanhTien AS (SoLuong * DonGia)
);
INSERT INTO KhachHang (TenKH, SoDT, DiaChi, DiemTichLuy)
VALUES 
(N'Nguyễn Văn A', '0901000001', N'Quận 1, TP.HCM', 120),
(N'Trần Thị B', '0901000002', N'Quận 3, TP.HCM', 80),
(N'Lê Văn C', '0901000003', N'Tân Bình, TP.HCM', 30),
(N'Phạm Thị D', '0901000004', N'Bình Thạnh, TP.HCM', 200),
(N'Hoàng Gia E', '0901000005', N'Thủ Đức, TP.HCM', 10);

INSERT INTO NhanVien (HoTen, ChucVu, NgayVaoLam, SoDT)
VALUES
(N'Nguyễn Minh Tâm', N'Thu ngân', '2022-05-10', '0912000001'),
(N'Lê Thị Hòa', N'Phục vụ', '2023-03-20', '0912000002'),
(N'Trần Quốc Bảo', N'Quản lý ca', '2021-12-15', '0912000003'),
(N'Phạm Ngọc Khánh', N'Bếp chính', '2020-08-05', '0912000004'),
(N'Đỗ Hải Yến', N'Thu ngân', '2024-01-12', '0912000005');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNV)
VALUES
('tamnv', '123456', 'Admin', 1),
('hoalt', '123456', 'User', 2),
('baotq', '123456', 'Manager', 3),
('khanhpn', '123456', 'User', 4),
('yendh', '123456', 'User', 5);

INSERT INTO MonAn (MaMon, TenMon, DonGia, LoaiMon)
VALUES
('MA01', N'Gà giòn cay', 45000, N'Gà rán'),
('MA02', N'Gà giòn không cay', 45000, N'Gà rán'),
('MA03', N'Mì Ý sốt bò bằm', 50000, N'Mì Ý'),
('MA04', N'Burger bò Jollibee', 60000, N'Burger'),
('MA05', N'Khoai tây chiên (L)', 35000, N'Món phụ'),
('MA06', N'Nước Pepsi', 15000, N'Nước uống'),
('MA07', N'Cơm gà sốt cay', 55000, N'Cơm'),
('MA08', N'Gà sốt ngọt', 48000, N'Gà rán'),
('MA09', N'Kem ốc quế', 12000, N'Tráng miệng'),
('MA10', N'Trà đào', 28000, N'Nước uống');

INSERT INTO Combo (MaCombo, TenCombo, DonGia)
VALUES
('CB01', N'Combo Gà giòn cay + Pepsi', 55000),
('CB02', N'Combo Mì Ý + Gà giòn', 90000),
('CB03', N'Combo Burger + Khoai tây + Pepsi', 95000),
('CB04', N'Combo 2 miếng gà + Pepsi', 90000),
('CB05', N'Combo gia đình (6 miếng gà)', 220000);

INSERT INTO KhuyenMai (MaKM, TenKM, LoaiKM, GiaTri, MaMonFree, DiemDoi, NgayBD, NgayKT)
VALUES
('KM01', N'Giảm 10% toàn menu', '%', 10, NULL, NULL, '2025-01-01', '2025-12-31'),
('KM02', N'Giảm 20.000 cho combo', 'VND', 20000, NULL, NULL, '2025-02-01', '2025-05-31'),
('KM03', N'Mua 2 gà tặng 1 kem', 'FREE_ITEM', 0, 'MA09', NULL, '2025-03-01', '2025-06-30'),
('KM04', N'Đổi điểm tặng gà giòn', 'FREE_ITEM', 0, 'MA01', 50, '2025-01-01', '2025-12-31'),
('KM05', N'Combo gia đình giảm 15%', '%', 15, NULL, NULL, '2025-04-01', '2025-07-01');

INSERT INTO DonHang (MaKH, MaNV, TongTien, DiemCong, MaKM, GhiChu)
VALUES
(1, 1, 150000, 15, 'KM01', N'Giảm 10%'),
(2, 2, 90000, 9, NULL, N'Không áp dụng KM'),
(3, 3, 125000, 12, 'KM03', N'Tặng kem'),
(4, 1, 220000, 22, 'KM05', N'Combo gia đình'),
(5, 5, 55000, 5, NULL, N'Mua mang về');

INSERT INTO CT_DonHang (MaDH, MaMon, MaCombo, SoLuong, DonGia)
VALUES
-- Đơn 1
(1, 'MA01', NULL, 2, 45000),
(1, 'MA06', NULL, 2, 15000),

-- Đơn 2
(2, NULL, 'CB02', 1, 90000),

-- Đơn 3
(3, 'MA02', NULL, 2, 45000),
(3, 'MA09', NULL, 1, 0),  -- free item

-- Đơn 4
(4, NULL, 'CB05', 1, 220000),

-- Đơn 5
(5, NULL, 'CB01', 1, 55000);
