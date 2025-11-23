-- Xóa database nếu đang tồn tại
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QL_SPA')
BEGIN
    ALTER DATABASE QL_SPA SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QL_SPA;
END
GO

CREATE DATABASE QL_SPA
GO

USE QL_SPA
GO

-- 1. BẢNG TÀI KHOẢN (Chủ + Nhân viên)
CREATE TABLE TAIKHOAN (
    TENDANGNHAP VARCHAR(50) PRIMARY KEY,
    MATKHAU VARCHAR(100) NOT NULL,
    VAITRO NVARCHAR(20) CHECK (VAITRO IN (N'Chủ', N'Nhân viên')) NOT NULL,
    TRANGTHAI BIT DEFAULT 1 
);

-- 2. BẢNG NHÂN VIÊN
CREATE TABLE NHANVIEN (
    MANV INT PRIMARY KEY,
    HOTEN NVARCHAR(100) NOT NULL,
    GIOITINH NVARCHAR(4),
    NGAYSINH DATE,
    SDT VARCHAR(11),
    DIACHI NVARCHAR(200),
    CHUCVU NVARCHAR(50),
    LUONG DECIMAL(18,0),
    TENDANGNHAP VARCHAR(50), 
    FOREIGN KEY (TENDANGNHAP) REFERENCES TAIKHOAN(TENDANGNHAP)
);

-- 3. BẢNG KHÁCH HÀNG (do nhân viên nhập)
CREATE TABLE KHACHHANG (
    MAKH INT IDENTITY(1,1) PRIMARY KEY,
    HOTEN NVARCHAR(100) NOT NULL,
    SDT VARCHAR(11) UNIQUE,
    NGAYSINH DATE,
    GIOITINH NVARCHAR(4),
    DIACHI NVARCHAR(200)
);
-- 4. BẢNG LOẠI DỊCH VỤ
CREATE TABLE LOAIDICHVU (
    MALOAIDV INT IDENTITY(1,1) PRIMARY KEY,
    TENLOAIDV NVARCHAR(100) NOT NULL
)
-- 5. GÓI COMBO
CREATE TABLE GOIDICHVU (
    MAGOI INT IDENTITY(1,1) PRIMARY KEY,
    TENGOI NVARCHAR(200) NOT NULL,
    TONGGIA DECIMAL(18,0) NOT NULL,
    THOILUONGTONG INT, -- Tổng thời gian (VD: 180 phút)
    MOTA NTEXT -- Mô tả gói này gồm những gì
)


-- 6. BẢNG DỊCH VỤ (Các món trong menu)
CREATE TABLE DICHVU (
    MADV INT IDENTITY(1,1) PRIMARY KEY,
    TENDV NVARCHAR(200) NOT NULL, -- Ví dụ: Massage Thái, Tẩy tế bào chết
    THOILUONG INT, -- Phút
    GIATIEN DECIMAL(18,0) NOT NULL,
    MOTA NTEXT, -- Mô tả quy trình (xông hơi, ngâm chân...)
    MALOAIDV INT,
    FOREIGN KEY (MALOAIDV) REFERENCES LOAIDICHVU(MALOAIDV)
);

-- 7. BẢNG CHI TIẾT GÓI
CREATE TABLE CHITIETGOIDICHVU (
    MAGOI INT NOT NULL,
    MADV INT NOT NULL,
    SOLUONG INT DEFAULT 1, -- Số lần làm (thường là 1)
    PRIMARY KEY (MAGOI, MADV),
    FOREIGN KEY (MAGOI) REFERENCES GOIDICHVU(MAGOI),
    FOREIGN KEY (MADV) REFERENCES DICHVU(MADV)
)

-- 8. BẢNG LỊCH HẸN
CREATE TABLE LICHHEN (
    MALH INT IDENTITY(100,1) PRIMARY KEY,
    MAKH INT,
    NGAYHEN DATE,
    GIOBATDAU TIME,
    TRANGTHAI NVARCHAR(50) DEFAULT N'Đã đặt',
    FOREIGN KEY (MAKH) REFERENCES KHACHHANG(MAKH)
);

-- 9. BẢNG CHI TIẾT LỊCH HẸN
CREATE TABLE CHITIETLICHHEN (
    MA_CTLH INT IDENTITY(1,1) PRIMARY KEY,
    MALH INT,
    
    MADV INT NULL,
    MAGOI INT NULL,
    
    SOLUONG INT,
    DONGIA DECIMAL(18,0),
    THANHTIEN AS (SOLUONG * DONGIA),
    
    FOREIGN KEY (MALH) REFERENCES LICHHEN(MALH),
    FOREIGN KEY (MADV) REFERENCES DICHVU(MADV),
    FOREIGN KEY (MAGOI) REFERENCES GOIDICHVU(MAGOI),

    -- Ràng buộc: Hoặc là đặt Lẻ (MADV), hoặc là đặt Gói (MAGOI), không được cả 2
    CONSTRAINT CK_MOT_TRONG_HAI CHECK (
        (MADV IS NOT NULL AND MAGOI IS NULL) 
        OR 
        (MADV IS NULL AND MAGOI IS NOT NULL)
    )
);

--10. BẢNG KHUYẾN MÃI
CREATE TABLE KHUYENMAI (
    MAKM INT IDENTITY(1,1) PRIMARY KEY,
    TENKM NVARCHAR(200) NOT NULL,
    NGAYBD DATE NOT NULL,
    NGAYKT DATE NOT NULL,
    PHANTRAMGIAM DECIMAL(5,2) NOT NULL,
    MOTA NVARCHAR(255)
);


---------------------------------------------------------
-- DỮ LIỆU MẪU
---------------------------------------------------------

-- TÀI KHOẢN
INSERT INTO TAIKHOAN (TENDANGNHAP, MATKHAU, VAITRO)
VALUES
('admin', 'admin', N'Chủ'),
('nhanvien', 'nhanvien', N'Nhân viên');

-- NHÂN VIÊN (tất cả liên kết với nv01)
INSERT INTO NHANVIEN (MANV, HOTEN, GIOITINH, NGAYSINH, SDT, DIACHI, CHUCVU, LUONG, TENDANGNHAP)
VALUES
('1', N'Nguyễn Văn An', N'Nam', '1995-03-10', '0909012458', N'Quận 5', N'Kỹ thuật viên', 8000000, 'nhanvien'),
('2', N'Trần Thị Bích', N'Nữ', '1996-08-15', '0903001122', N'Quận 7', N'Kỹ thuật viên', 7500000, 'nhanvien'),
('3', N'Trịnh Thị Đào', N'Nữ', '1996-09-30', '0903147896', N'Bình Tân', N'Kỹ thuật viên', 7500000, 'nhanvien'),
('4', N'Lê Minh Cảnh', N'Nam', '1993-12-02', '0912003344', N'Bình Thạnh', N'Lễ tân', 6500000, 'nhanvien'),
('5', N'Phạm Gia Huy', N'Nam', '1990-05-22', '0909005566', N'Tân Phú', N'Quản lý ca', 9000000, 'nhanvien');

-- KHÁCH HÀNG (do nhân viên nhập)
INSERT INTO KHACHHANG (HOTEN, SDT, NGAYSINH, GIOITINH, DIACHI)
VALUES
(N'Nguyễn Thị Lan', '0912345678', '1999-05-12', N'Nữ', N'Quận 1'),
(N'Hoàng Minh Khoa', '0987654321', '1998-11-03', N'Nam', N'Quận 3'),
(N'Lê Thu Ngân', '0933444555', '2002-02-20', N'Nữ', N'Tân Bình'),
(N'Trần Khánh Vy', '0908123456', '1997-07-29', N'Nữ', N'Bình Thạnh');

-- LOẠI DỊCH VỤ
INSERT INTO LOAIDICHVU (TENLOAIDV) VALUES 
(N'Chăm sóc cơ thể'),
(N'Chăm sóc da'), 
(N'Thư giãn toàn thân');

-- DỊCH VỤ
-- === 1. CHĂM SÓC CƠ THỂ (Tẩy tế bào chết & Ủ dưỡng) ===
INSERT INTO DICHVU (MALOAIDV, TENDV, THOILUONG, GIATIEN, MOTA) VALUES
(1, N'Tẩy da chết Cà phê & Dầu dừa', 45, 580000, N'Tẩy sạch da...'), -- MADV = 1
(1, N'Tẩy da chết Muối biển & Tinh dầu', 45, 580000, N'Làm sạch sâu...'), -- MADV = 2
(1, N'Ủ dưỡng bùn khoáng thiên nhiên', 60, 750000, N'Đắp bùn khoáng...'), -- MADV = 3
(1, N'Ủ dưỡng toàn thân Yến mạch & Sữa non', 60, 820000, N'Giúp làn da...'); -- MADV = 4

-- === 2. CHĂM SÓC DA (Facial) ===
INSERT INTO DICHVU (MALOAIDV, TENDV, THOILUONG, GIATIEN, MOTA) VALUES
(2, N'Chăm sóc da mặt cơ bản (Basic Facial)', 60, 680000, N'Làm sạch...'), -- MADV = 5
(2, N'Chăm sóc da mụn chuyên sâu', 75, 850000, N'Lấy nhân mụn...'), -- MADV = 6
(2, N'Trẻ hóa da Collagen & Vitamin C', 90, 1200000, N'Điện di...'), -- MADV = 7
(2, N'Thải độc da mặt (Detox)', 75, 950000, N'Thải độc chì...'); -- MADV = 8

-- === 3. THƯ GIÃN TOÀN THÂN (Massage Body) ===
INSERT INTO DICHVU (MALOAIDV, TENDV, THOILUONG, GIATIEN, MOTA) VALUES
(3, N'Massage Tinh dầu Aroma (60 phút)', 60, 550000, N'Massage nhẹ nhàng...'), -- MADV = 9
(3, N'Massage Tinh dầu Aroma (90 phút)', 90, 750000, N'Liệu trình 90 phút...'), -- MADV = 10
(3, N'Massage Thái cổ truyền', 90, 800000, N'Bẻ cơ, kéo giãn...'), -- MADV = 11
(3, N'Massage Đá nóng (Hot Stone)', 90, 850000, N'Sử dụng đá bazan...'), -- MADV = 12
(3, N'Massage Bầu (Prenatal Massage)', 75, 720000, N'Bài bài massage...'); -- MADV = 13

-- GÓI DỊCH VỤ
INSERT INTO GOIDICHVU (TENGOI, THOILUONGTONG, TONGGIA, MOTA) VALUES
(N'Gói Refresh (Tươi Mới)', 120, 1100000, N'Gồm: Tẩy da chết body (45p) + Massage Aroma (60p).'), -- MAGOI = 1
(N'Gói Signature', 180, 1950000, N'Gồm: Tẩy da chết (45p) + Massage Đá nóng (90p) + Chăm sóc da mặt cơ bản (45p).'), -- MAGOI = 2
(N'Gói Couple Relax (Cho 2 người)', 90, 1400000, N'Gồm: Xông hơi thảo dược + Massage tinh dầu cho cặp đôi.'); -- MAGOI = 3

-- CHI TIẾT GÓI
-- 1. Gói Refresh (ID 1): Gồm Tẩy da chết Cà phê (ID 1) + Massage Aroma 60p (ID 9)
INSERT INTO CHITIETGOIDICHVU (MAGOI, MADV, SOLUONG) VALUES (1, 1, 1), (1, 9, 1);

-- 2. Gói Signature (ID 2): Gồm Tẩy da chết Muối (ID 2) + Đá nóng (ID 12) + Facial cơ bản (ID 5)
INSERT INTO CHITIETGOIDICHVU (MAGOI, MADV, SOLUONG) VALUES (2, 2, 1), (2, 12, 1), (2, 5, 1);

-- 3. Gói Couple (ID 3): Gồm Massage Aroma 90p (ID 10) - (Áp dụng 2 người nên số lượng là 2)
INSERT INTO CHITIETGOIDICHVU (MAGOI, MADV, SOLUONG) VALUES (3, 10, 2);

-- LỊCH HẸN
INSERT INTO LICHHEN (MAKH, NGAYHEN, GIOBATDAU, TRANGTHAI)
VALUES
(1, '2025-10-25', '09:00:00', N'Đã đặt'), -- MALH = 100
(2, '2025-10-25', '10:30:00', N'Đã đặt'), -- MALH = 101
(3, '2025-10-26', '14:00:00', N'Hoàn thành'); -- MALH = 102

-- CHI TIẾT LỊCH HẸN (*** DỮ LIỆU MẪU MỚI ***)
-- Lịch 100: Khách 1 đặt 2 dịch vụ lẻ
INSERT INTO CHITIETLICHHEN (MALH, MADV, MAGOI, SOLUONG, DONGIA) VALUES
(100, 1, NULL, 1, 580000), -- Đặt Tẩy da chết Cà phê
(100, 5, NULL, 1, 680000); -- Đặt Facial cơ bản

-- Lịch 101: Khách 2 đặt 1 Gói Combo
INSERT INTO CHITIETLICHHEN (MALH, MADV, MAGOI, SOLUONG, DONGIA) VALUES
(101, NULL, 2, 1, 1950000); -- Đặt Gói Signature (MAGOI = 2)

-- Lịch 102: Khách 3 đặt 1 dịch vụ lẻ
INSERT INTO CHITIETLICHHEN (MALH, MADV, MAGOI, SOLUONG, DONGIA) VALUES
(102, 12, NULL, 1, 850000); -- Đặt Massage Đá nóng

--KHUYẾN MÃI
INSERT INTO KHUYENMAI (TENKM, NGAYBD, NGAYKT, PHANTRAMGIAM, MOTA)
VALUES
(N'Giảm giá cuối tuần', '2025-11-01', '2025-11-03', 10, N'Giảm 10% cho tất cả dịch vụ'),
(N'Khuyến mãi mừng sinh nhật', '2025-11-01', '2025-11-30', 20, N'Giảm 20% cho khách hàng sinh nhật trong tháng');

-- Test query
SELECT * FROM DICHVU WHERE MALOAIDV = 1
SELECT * FROM DICHVU WHERE MALOAIDV = 2
SELECT * FROM DICHVU WHERE MALOAIDV = 3
SELECT * FROM GOIDICHVU 

-- Test query quan trọng nhất (Kiểm tra lịch hẹn và dịch vụ)
SELECT 
    LH.MALH, 
    KH.HOTEN, 
    LH.NGAYHEN, 
    DV.TENDV, -- Tên dịch vụ lẻ
    GOI.TENGOI, -- Tên gói
    CT.THANHTIEN
FROM LICHHEN LH
JOIN KHACHHANG KH ON LH.MAKH = KH.MAKH
JOIN CHITIETLICHHEN CT ON LH.MALH = CT.MALH
LEFT JOIN DICHVU DV ON CT.MADV = DV.MADV -- LEFT JOIN vì có thể là gói
LEFT JOIN GOIDICHVU GOI ON CT.MAGOI = GOI.MAGOI -- LEFT JOIN vì có thể là lẻ



SELECT * FROM KHACHHANG
