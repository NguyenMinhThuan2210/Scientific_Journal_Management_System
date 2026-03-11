-- ====================================================================================================
--                                     TẠO VÀ XÓA DATABASE
-- ====================================================================================================
IF DB_ID('QL_TAPCHI') IS NOT NULL
    USE master;
    DROP DATABASE QL_TAPCHI;
GO
CREATE DATABASE QL_TAPCHI;
GO
USE QL_TAPCHI;
GO

-- ====================================================================================================
--                                          TẠO BẢNG
-- ====================================================================================================

-- =========================
-- 1. Người dùng & Tài khoản
-- =========================
CREATE TABLE NguoiDung (
    nguoi_dung_id VARCHAR(14) PRIMARY KEY,
    ho_ten NVARCHAR(100) NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL,
    so_dien_thoai NVARCHAR(20),
    ngay_sinh DATE,
    dia_chi NVARCHAR(255),
    co_quan NVARCHAR(255),
    hoc_vi NVARCHAR(50), --Thạc sĩ, tiến sĩ
	anh_dai_dien_URL NVARCHAR(500) NULL,
    gioi_tinh NVARCHAR(6) DEFAULT NULL
        CHECK (gioi_tinh IN (N'Nam', N'Nữ') OR gioi_tinh IS NULL),
    ORCID NVARCHAR(100)
);

CREATE TABLE TaiKhoan (
    tai_khoan_id VARCHAR(14) PRIMARY KEY ,
    nguoi_dung_id VARCHAR(14) NOT NULL,
    ten_dang_nhap NVARCHAR(50) UNIQUE NOT NULL,
    mat_khau NVARCHAR(255) NOT NULL,
    vai_tro NVARCHAR(20) NOT NULL
        CHECK (vai_tro IN (N'Tác giả', N'Phản biện', N'Biên tập', N'Tổng biên tập')),
    trang_thai NVARCHAR(20) DEFAULT N'Hoạt động'
        CHECK (trang_thai IN ( N'Hoạt động', N'Khóa')),
    ngay_tao DATETIME DEFAULT GETDATE(),
    da_doi_mat_khau_lan_dau BIT DEFAULT 0 NOT NULL, 
  
    FOREIGN KEY (nguoi_dung_id) REFERENCES NguoiDung(nguoi_dung_id)
);

-- =========================
-- 2. Lĩnh vực
-- =========================
CREATE TABLE LinhVuc (
    linh_vuc_id VARCHAR(14) PRIMARY KEY ,
    ten_linh_vuc NVARCHAR(255) NOT NULL UNIQUE,
    mo_ta NVARCHAR(500)
);


-- =========================
-- 3. Bài báo
-- =========================
CREATE TABLE BaiBao (
    bai_bao_id VARCHAR(25) PRIMARY KEY ,
    tieu_de_VN NVARCHAR(255) NOT NULL,
    tieu_de_EN NVARCHAR(255) NOT NULL,
    tom_tat_VN NVARCHAR(MAX),
    tom_tat_EN NVARCHAR(MAX),
    trang_thai NVARCHAR(50) DEFAULT N'Chờ duyệt sơ bộ'
        CHECK (trang_thai IN (N'Chờ duyệt sơ bộ',  N'Từ chối sơ bộ', N'Từ chối sơ bộ - yêu cầu chỉnh sửa', N'Đã duyệt sơ bộ', N'Đang chờ phản biện', N'Chờ tổng hợp kết quả phản biện', N'Chờ chỉnh sửa sau phản biện', N'Từ chối sau phản biện', N'Sẵn sàng xuất bản', N'Đã xuất bản' )),
    ly_do_tu_choi_so_bo NVARCHAR(MAX) NULL,
	ngay_gui DATETIME DEFAULT GETDATE(),
	ngay_xu_ly_so_bo DATETIME NULL,
	ngay_tong_hop_ket_qua_phan_bien DATETIME NULL,
	ngay_xuat_ban DATETIME NULL,
	quyet_dinh_cuoi_cung NVARCHAR(50) NULL 
		CHECK (quyet_dinh_cuoi_cung IN (N'Được đăng', N'Không được đăng', N'Sửa lại để có thể đăng', N'Sửa lại và không cần gửi phản biện')),
	file_nhan_xet_cuoi_cung_url NVARCHAR(500) NULL,
    ngon_ngu NVARCHAR(20) CHECK (ngon_ngu IN ('VN', 'EN')), -- ngôn ngữ
    linh_vuc_id VARCHAR(14) NOT NULL,
    tu_khoa NVARCHAR(255),
    tai_lieu_tham_khao NVARCHAR(MAX)
    FOREIGN KEY (linh_vuc_id) REFERENCES LinhVuc(linh_vuc_id)
);

-- =========================
-- 4. Tác giả
-- =========================
CREATE TABLE TacGia (
    tac_gia_id VARCHAR(14) PRIMARY KEY,
    linh_vuc_id VARCHAR(14) NOT NULL,
    nguoi_dung_id VARCHAR(14) NOT NULL,
    tieu_su NVARCHAR(MAX),
    FOREIGN KEY (nguoi_dung_id) REFERENCES NguoiDung(nguoi_dung_id),
    FOREIGN KEY (linh_vuc_id) REFERENCES LinhVuc(linh_vuc_id)
);

CREATE TABLE BaiBao_TacGia (
    bai_bao_id VARCHAR(25) NOT NULL,
    tac_gia_id VARCHAR(14) NOT NULL,
    vai_tro NVARCHAR(50) DEFAULT N'Thành viên'
        CHECK (vai_tro IN ( N'Tác giả chính',N'Tác giả liên hệ', N'Thành viên')),
    PRIMARY KEY (bai_bao_id, tac_gia_id,vai_tro),
    FOREIGN KEY (bai_bao_id) REFERENCES BaiBao(bai_bao_id),
    FOREIGN KEY (tac_gia_id) REFERENCES TacGia(tac_gia_id)
);

-- =========================
-- 5. Phản biện
-- =========================
CREATE TABLE PhanBien (
    phan_bien_id VARCHAR(14) PRIMARY KEY ,
    nguoi_dung_id VARCHAR(14) NOT NULL,  
    so_bai_phan_bien INT,
    linh_vuc_id VARCHAR(14) NULL,
    trang_thai NVARCHAR(20) DEFAULT N'Sẵn sàng'
        CHECK (trang_thai IN (N'Sẵn sàng', N'Bận')),
    FOREIGN KEY (nguoi_dung_id) REFERENCES NguoiDung(nguoi_dung_id),
    FOREIGN KEY (linh_vuc_id) REFERENCES LinhVuc(linh_vuc_id)

);

CREATE TABLE BaiBao_PhanBien (
    bai_bao_id VARCHAR(25) NOT NULL,
    phan_bien_id VARCHAR(14) NOT NULL,
    nhan_xet NVARCHAR(MAX) NULL,
    kien_nghi_xu_ly NVARCHAR(50) NULL 
        CHECK (kien_nghi_xu_ly IN (N'Được đăng', N'Không được đăng', N'Sửa lại để có thể đăng', N'Sửa lại và không cần gửi phản biện')),
    ngay_phan_bien DATETIME NULL, 
    ngaybatdau_phanbien DATETIME DEFAULT GETDATE(),
    hankethuc_phan_bien DATETIME DEFAULT GETDATE(),
    lydo_tuchoi_dang NVARCHAR(500) NULL,
    tien_do_phan_bien NVARCHAR(30) DEFAULT N'Chờ xác nhận' 
          CHECK (tien_do_phan_bien IN (N'Chờ xác nhận', N'Chấp nhận phản biện', N'Từ chối phản biện', N'Đã hoàn thành phản biện')),
    lydo_tuchoi_phanbien NVARCHAR(500) NULL,
    ngay_phan_hoi DATETIME NULL,
	file_gop_y_url NVARCHAR(500) NULL,
    PRIMARY KEY (bai_bao_id, phan_bien_id),
    FOREIGN KEY (phan_bien_id) REFERENCES PhanBien(phan_bien_id),
    FOREIGN KEY (bai_bao_id) REFERENCES BaiBao(bai_bao_id)

);

select * from BaiBao_PhanBien;

-- =========================
-- 6. Biên tập
-- =========================
CREATE TABLE BienTap (
    bien_tap_id VARCHAR(14) PRIMARY KEY,
    nguoi_dung_id VARCHAR(14) NOT NULL, 
    FOREIGN KEY (nguoi_dung_id) REFERENCES NguoiDung(nguoi_dung_id)
);

CREATE TABLE BaiBao_BienTap (
    bai_bao_id VARCHAR(25) NOT NULL,
    bien_tap_id VARCHAR(14) NOT NULL,
    ngay_phan_cong DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (bai_bao_id, bien_tap_id),
    FOREIGN KEY (bai_bao_id) REFERENCES BaiBao(bai_bao_id),
    FOREIGN KEY (bien_tap_id) REFERENCES BienTap(bien_tap_id)
);


-- =========================
-- 7. Quản lý file bài báo
-- =========================
CREATE TABLE TapTin (
    tap_tin_id INT PRIMARY KEY IDENTITY,
    bai_bao_id VARCHAR(25) NOT NULL,
    loai_tap_tin NVARCHAR(50)
        CHECK (loai_tap_tin IN (N'Chính', N'Phụ lục', N'Cam kết', N'Hình ảnh', N'Khác')),
    ten_file NVARCHAR(255) NULL,
    file_url NVARCHAR(500) NOT NULL,
    ngay_tai DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (bai_bao_id) REFERENCES BaiBao(bai_bao_id)
);


-- =========================
-- 8. Xuất bản: Tạp chí, Số tạp chí
-- =========================
CREATE TABLE TapChi (
    tap_chi_id INT PRIMARY KEY IDENTITY,
    ten_tap_chi NVARCHAR(255) NOT NULL,
    ISSN NVARCHAR(50)
);

CREATE TABLE SoTapChi (
    so_id INT PRIMARY KEY IDENTITY,
    tap_chi_id INT NOT NULL,
    so_phat_hanh INT NOT NULL,
    nam_phat_hanh INT NOT NULL,
    ngay_xuat_ban DATE,
    anh_bia_url NVARCHAR(500),  
	trang_thai_so_tap_chi NVARCHAR(50) DEFAULT N'Đang biên tập' 
        CHECK (trang_thai_so_tap_chi IN (N'Đang biên tập', N'Đã xuất bản', N'Đã hủy bỏ')),
    FOREIGN KEY (tap_chi_id) REFERENCES TapChi(tap_chi_id)
);


CREATE TABLE BaiBao_SoTapChi (
    bai_bao_id VARCHAR(25),
    so_id INT,
	trang_dau INT NULL,   
    trang_cuoi INT NULL,
    PRIMARY KEY (bai_bao_id, so_id),
    FOREIGN KEY (bai_bao_id) REFERENCES BaiBao(bai_bao_id),
    FOREIGN KEY (so_id) REFERENCES SoTapChi(so_id)
);
CREATE TABLE ThongBao (
    thong_bao_id INT PRIMARY KEY IDENTITY, 
    nguoi_dung_id VARCHAR(14) NOT NULL,    
    tieu_de NVARCHAR(255) NOT NULL,
    noi_dung NVARCHAR(MAX),
    ngay_tao DATETIME DEFAULT GETDATE(),
    da_xem BIT DEFAULT 0,                  
    link_lien_ket NVARCHAR(500) NULL,     
    
    FOREIGN KEY (nguoi_dung_id) REFERENCES NguoiDung(nguoi_dung_id)
);

-- ================================================================================================================================================
--                                          THÊM DỮ LIỆU
-- ================================================================================================================================================
-- =========================
-- 1. Người dùng & Tài khoản
-- =========================
SET DATEFORMAT DMY;

INSERT INTO NguoiDung(nguoi_dung_id, ho_ten, email, so_dien_thoai, ngay_sinh, dia_chi, co_quan, hoc_vi, anh_dai_dien_URL, gioi_tinh, ORCID)
VALUES
('nd0000000001',N'Nguyễn Thị Mai Hương', 'maicua2810@gmail.com', '0909090909', '28-10-2004', N'TP. HCM', N'Công ty Tạp chí MTVH', N'Công ty AIK', null, N'Nữ', null)
SELECT * FROM NguoiDung;

INSERT INTO TaiKhoan(tai_khoan_id, nguoi_dung_id, ten_dang_nhap, mat_khau, vai_tro, trang_thai, da_doi_mat_khau_lan_dau) VALUES
('tk0000000001', 'nd0000000001', 'maihuong2810', 'Admin001',  N'Tổng biên tập', N'Hoạt động', 0)
SELECT * FROM TaiKhoan;


INSERT INTO LinhVuc (linh_vuc_id, ten_linh_vuc, mo_ta)
VALUES 
('lv001', N'Quản lý kinh tế', N'Lĩnh vực về quản lý và kinh tế'),
('lv002', N'Khoa học công nghệ', N'Lĩnh vực về khoa học và công nghệ');
GO

INSERT INTO TapChi (ten_tap_chi, ISSN)
VALUES (N'Tạp Chí Khoa Học Công Nghệ MTVH', N'2810-1422');
GO

-- ================================================================================================================================================
SELECT * FROM TapChi;
SELECT * FROM SoTapChi;
select * from BaiBao_SoTapChi
Select * from TaiKhoan
SELECT * FROM NguoiDung
SELECT * FROM TacGia
SELECT * FROM PhanBien
Select * from BaiBao
Select * from BaiBao_PhanBien
Select * from BaiBao_BienTap
select * from BaiBao_TacGia
Select * from TapTin
select * from thongbao
select * from SoTapChi

SET DATEFORMAT DMY;
update SoTapChi 
set ngay_xuat_ban = '2025-12-11'
where so_id = 3

delete from TapTin where bai_bao_id = 'bb20251214225956357'
delete from BaiBao_TacGia where bai_bao_id = 'bb20251214225956357'
delete from BaiBao where bai_bao_id = 'bb20251214225956357'