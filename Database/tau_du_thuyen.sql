-- =====================================================
-- Bảng TÀU HỎA & DU THUYỀN cho database co_so_du_lieu_chuyen_bay
-- Chạy trong SSMS (hoặc Visual Studio > SQL Server Object Explorer).
-- Dữ liệu mẫu lấy từ các trang HTML tĩnh cũ - sửa lại theo thực tế.
-- =====================================================
USE co_so_du_lieu_chuyen_bay;
GO

IF OBJECT_ID('dbo.loai_cho_tau')    IS NOT NULL DROP TABLE dbo.loai_cho_tau;
IF OBJECT_ID('dbo.phong_du_thuyen') IS NOT NULL DROP TABLE dbo.phong_du_thuyen;
IF OBJECT_ID('dbo.chuyen_tau')      IS NOT NULL DROP TABLE dbo.chuyen_tau;
IF OBJECT_ID('dbo.du_thuyen')       IS NOT NULL DROP TABLE dbo.du_thuyen;
GO

CREATE TABLE dbo.chuyen_tau (
    ma_chuyen_tau  INT IDENTITY(1,1) PRIMARY KEY,
    mac_tau        VARCHAR(20)    NOT NULL,
    ten_tau        NVARCHAR(100)  NOT NULL,
    phu_de         NVARCHAR(150)  NULL,
    ga_di          NVARCHAR(100)  NOT NULL,
    ga_den         NVARCHAR(100)  NOT NULL,
    hanh_trinh     NVARCHAR(300)  NULL,
    gio_khoi_hanh  DATETIME2(0)   NOT NULL,
    gio_den        DATETIME2(0)   NOT NULL,
    gia_ve         DECIMAL(12,2)  NOT NULL,
    hinh_anh       NVARCHAR(255)  NULL,
    danh_gia       DECIMAL(3,1)   NULL,
    so_danh_gia    INT            NOT NULL DEFAULT 0,
    tien_ich       NVARCHAR(500)  NULL,      -- các tiện ích, ngăn cách bằng dấu phẩy
    diem_noi_bat   NVARCHAR(MAX)  NULL,      -- các đặc điểm nổi bật, ngăn cách bằng ký tự |
    gioi_thieu     NVARCHAR(MAX)  NULL,
    dieu_hanh      NVARCHAR(200)  NULL,
    nhan_noi_bat   NVARCHAR(30)   NULL,      -- khác NULL -> hiện ở trang chủ
    trang_thai     NVARCHAR(30)   NOT NULL DEFAULT N'Đang mở bán',
    CONSTRAINT ck_tau_gio CHECK (gio_den > gio_khoi_hanh)
);
CREATE INDEX idx_chuyen_tau_hanh_trinh ON dbo.chuyen_tau(ga_di, ga_den);

CREATE TABLE dbo.loai_cho_tau (
    ma_loai_cho    INT IDENTITY(1,1) PRIMARY KEY,
    ma_chuyen_tau  INT NOT NULL,
    ten_loai_cho   NVARCHAR(150) NOT NULL,
    gia            DECIMAL(12,2) NOT NULL,
    hinh_anh       NVARCHAR(255) NULL,
    icon_1         VARCHAR(40) NULL, tinh_nang_1 NVARCHAR(100) NULL,
    icon_2         VARCHAR(40) NULL, tinh_nang_2 NVARCHAR(100) NULL,
    CONSTRAINT fk_lc_tau FOREIGN KEY (ma_chuyen_tau) REFERENCES dbo.chuyen_tau(ma_chuyen_tau) ON DELETE CASCADE
);

CREATE TABLE dbo.du_thuyen (
    ma_du_thuyen   INT IDENTITY(1,1) PRIMARY KEY,
    ten_du_thuyen  NVARCHAR(150) NOT NULL,
    dia_diem       NVARCHAR(100) NOT NULL,   -- Vịnh Hạ Long, Vịnh Lan Hạ...
    nam_ha_thuy    INT NULL,
    vo_tau         NVARCHAR(50) NULL,
    so_phong       INT NOT NULL,
    so_sao         INT NOT NULL DEFAULT 5,
    gia_tu         DECIMAL(12,2) NOT NULL,   -- giá / khách thấp nhất
    hinh_anh       NVARCHAR(255) NULL,
    danh_gia       DECIMAL(3,1) NULL,
    so_danh_gia    INT NOT NULL DEFAULT 0,
    tien_ich       NVARCHAR(500) NULL,
    diem_noi_bat   NVARCHAR(MAX) NULL,
    gioi_thieu     NVARCHAR(MAX) NULL,
    dia_chi_cang   NVARCHAR(250) NULL,
    hanh_trinh     NVARCHAR(300) NULL,
    dieu_hanh      NVARCHAR(200) NULL,
    noi_bat        BIT NOT NULL DEFAULT 0,   -- 1 -> hiện ở trang chủ
    trang_thai     NVARCHAR(30) NOT NULL DEFAULT N'Đang mở bán',
    CONSTRAINT ck_dt_sao CHECK (so_sao BETWEEN 1 AND 5)
);

CREATE TABLE dbo.phong_du_thuyen (
    ma_phong        INT IDENTITY(1,1) PRIMARY KEY,
    ma_du_thuyen    INT NOT NULL,
    ten_phong       NVARCHAR(150) NOT NULL,
    dien_tich       INT NULL,
    so_nguoi_toi_da INT NOT NULL DEFAULT 2,
    gia             DECIMAL(12,2) NOT NULL,
    hinh_anh        NVARCHAR(255) NULL,
    CONSTRAINT fk_phong_dt FOREIGN KEY (ma_du_thuyen) REFERENCES dbo.du_thuyen(ma_du_thuyen) ON DELETE CASCADE
);
GO

-- ================= DỮ LIỆU MẪU: TÀU HỎA =================
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SE5',N'Tàu SE5 Bắc Nam',N'Động cơ hiện đại',N'Ga Hà Nội',N'Ga Sài Gòn',N'Ga Hà Nội ➔ Ga Đà Nẵng ➔ Ga Sài Gòn','2026-12-20 08:50:00','2026-12-21 18:55:00',850000,N'images/Tàu SE5 Bắc Nam.jpg',9.7,28,N'Khoang 4 giường nằm,Ghế mềm điều hòa,Ổ cắm sạc USB,Bán đồ ăn tận chỗ',N'Tàu SE5 là dòng tàu Thống Nhất chất lượng cao thế hệ mới của Đường Sắt Việt Nam với động cơ vận hành êm ái.|Trang bị hệ thống điều hòa không khí hiện đại toàn bộ các toa, kính ngắm cảnh góc rộng xuyên Việt.|Đầy đủ tiện ích: ổ cắm sạc USB/220V tại từng vị trí ghế & giường nằm, phục vụ đồ ăn thức uống tận nơi.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình khám phá vẻ đẹp mảnh đất hình chữ S cùng đoàn tàu Thống Nhất SE5 - Trải nghiệm ngắm nhìn danh lam thắng cảnh Việt Nam qua khung cửa sổ thơ mộng với sự phục vụ ân cần và tiện nghi hiện đại.',N'Tổng công ty Đường Sắt Việt Nam',NULL);
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE5'),N'Ghế mềm điều hòa Tàu SE5 Bắc Nam',850000,N'images/Tàu SE5 Bắc Nam.jpg','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE5'),N'Khoang 6 giường nằm điều hòa Tàu SE5 Bắc Nam',1100000,N'images/Tàu SE5 Bắc Nam.jpg','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE5'),N'Khoang 4 giường nằm VIP Tàu SE5 Bắc Nam',1440000,N'images/Tàu SE5 Bắc Nam.jpg','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SE7',N'Tàu SE7 Bắc Nam',N'Chuyến ngắm cảnh ban ngày',N'Ga Hà Nội',N'Ga Đà Nẵng',N'Ga Hà Nội ➔ Ga Vinh ➔ Ga Huế ➔ Ga Đà Nẵng','2026-12-20 06:00:00','2026-12-20 22:15:00',620000,N'images/Tàu SE7 Bắc Nam.jpg',9.5,24,N'Ghế mềm điều hòa,Khoang 6 giường,Cửa sổ ngắm cảnh rộng',N'Tàu SE7 Bắc Nam khai thác tuyến Hà Nội ➔ Đà Nẵng, khởi hành lúc 06:00 và đến nơi lúc 22:15.|Tiện ích trên tàu: Ghế mềm điều hòa, Khoang 6 giường, Cửa sổ ngắm cảnh rộng.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Hà Nội ➔ Đà Nẵng cùng Tàu SE7 Bắc Nam - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',NULL);
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE7'),N'Ghế mềm điều hòa Tàu SE7 Bắc Nam',620000,N'images/Tàu SE7 Bắc Nam.jpg','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE7'),N'Khoang 6 giường nằm điều hòa Tàu SE7 Bắc Nam',810000,N'images/Tàu SE7 Bắc Nam.jpg','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE7'),N'Khoang 4 giường nằm VIP Tàu SE7 Bắc Nam',1050000,N'images/Tàu SE7 Bắc Nam.jpg','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SP3',N'Tàu SP3 Du Lịch Sapa',N'Khoang VIP Đêm',N'Ga Hà Nội',N'Ga Lào Cai (Sapa)',N'Ga Hà Nội ➔ Ga Yên Bái ➔ Ga Lào Cai (Sapa)','2026-12-20 22:00:00','2026-12-21 05:55:00',550000,N'images/Tàu SP3.jpg',9.9,41,N'Khoang 4 giường VIP,Nệm êm cao cấp,Nước uống & khăn lạnh',N'Tàu SP3 Du Lịch Sapa khai thác tuyến Hà Nội ➔ Lào Cai (Sapa), khởi hành lúc 22:00 và đến nơi lúc 05:55.|Tiện ích trên tàu: Khoang 4 giường VIP, Nệm êm cao cấp, Nước uống & khăn lạnh.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Hà Nội ➔ Lào Cai (Sapa) cùng Tàu SP3 Du Lịch Sapa - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',NULL);
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP3'),N'Ghế mềm điều hòa Tàu SP3 Du Lịch Sapa',550000,N'images/Tàu SP3.jpg','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP3'),N'Khoang 6 giường nằm điều hòa Tàu SP3 Du Lịch Sapa',720000,N'images/Tàu SP3.jpg','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP3'),N'Khoang 4 giường nằm VIP Tàu SP3 Du Lịch Sapa',940000,N'images/Tàu SP3.jpg','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SPT2',N'Tàu SPT2 Du Lịch Biển',N'Tàu chất lượng cao',N'Ga Sài Gòn',N'Ga Nha Trang',N'Ga Sài Gòn ➔ Ga Phan Thiết ➔ Ga Nha Trang','2026-12-20 06:45:00','2026-12-20 13:50:00',480000,N'images/Tàu SPT2 Du Lịch Biển.jpg',9.6,19,N'Ghế mềm điều hòa,Nội thất mới sạch sẽ,Wifi miễn phí',N'Tàu SPT2 Du Lịch Biển khai thác tuyến Sài Gòn ➔ Nha Trang, khởi hành lúc 06:45 và đến nơi lúc 13:50.|Tiện ích trên tàu: Ghế mềm điều hòa, Nội thất mới sạch sẽ, Wifi miễn phí.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Sài Gòn ➔ Nha Trang cùng Tàu SPT2 Du Lịch Biển - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',NULL);
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SPT2'),N'Ghế mềm điều hòa Tàu SPT2 Du Lịch Biển',480000,N'images/Tàu SPT2 Du Lịch Biển.jpg','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SPT2'),N'Khoang 6 giường nằm điều hòa Tàu SPT2 Du Lịch Biển',620000,N'images/Tàu SPT2 Du Lịch Biển.jpg','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SPT2'),N'Khoang 4 giường nằm VIP Tàu SPT2 Du Lịch Biển',820000,N'images/Tàu SPT2 Du Lịch Biển.jpg','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SE3',N'Tàu SE3 / SE7',N'Giường nằm 4 điều hòa',N'Ga Sài Gòn',N'Ga Nha Trang',N'Ga Sài Gòn ➔ Ga Nha Trang','2026-12-20 07:00:00','2026-12-20 14:00:00',580000,N'images/tauhoa(1).png',9.4,22,N'Khoang 4 giường nằm,Điều hòa toàn toa,Ổ cắm sạc USB',N'Tàu SE3 / SE7 khai thác tuyến Sài Gòn ➔ Nha Trang, khởi hành lúc 07:00 và đến nơi lúc 14:00.|Tiện ích trên tàu: Khoang 4 giường nằm, Điều hòa toàn toa, Ổ cắm sạc USB.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Sài Gòn ➔ Nha Trang cùng Tàu SE3 / SE7 - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',N'Phổ biến');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE3'),N'Ghế mềm điều hòa Tàu SE3 / SE7',580000,N'images/tauhoa(1).png','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE3'),N'Khoang 6 giường nằm điều hòa Tàu SE3 / SE7',750000,N'images/tauhoa(1).png','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE3'),N'Khoang 4 giường nằm VIP Tàu SE3 / SE7',990000,N'images/tauhoa(1).png','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SE1',N'Tàu SE1 / SE5',N'Giường nằm 4 điều hòa',N'Ga Hà Nội',N'Ga Đà Nẵng',N'Ga Hà Nội ➔ Ga Đà Nẵng','2026-12-20 14:30:00','2026-12-21 06:30:00',750000,N'images/tauhoa(3).png',9.5,26,N'Khoang 4 giường nằm,Điều hòa toàn toa,Nhận vé điện tử QR Code',N'Tàu SE1 / SE5 khai thác tuyến Hà Nội ➔ Đà Nẵng, khởi hành lúc 14:30 và đến nơi lúc 06:30.|Tiện ích trên tàu: Khoang 4 giường nằm, Điều hòa toàn toa, Nhận vé điện tử QR Code.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Hà Nội ➔ Đà Nẵng cùng Tàu SE1 / SE5 - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',N'Giá tốt');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE1'),N'Ghế mềm điều hòa Tàu SE1 / SE5',750000,N'images/tauhoa(3).png','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE1'),N'Khoang 6 giường nằm điều hòa Tàu SE1 / SE5',980000,N'images/tauhoa(3).png','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SE1'),N'Khoang 4 giường nằm VIP Tàu SE1 / SE5',1280000,N'images/tauhoa(3).png','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');
INSERT INTO dbo.chuyen_tau (mac_tau,ten_tau,phu_de,ga_di,ga_den,hanh_trinh,gio_khoi_hanh,gio_den,gia_ve,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dieu_hanh,nhan_noi_bat) VALUES
(N'SP7',N'Tàu SP3 / SP7',N'VIP 2 giường nằm',N'Ga Hà Nội',N'Ga Lào Cai (Sapa)',N'Ga Hà Nội ➔ Ga Lào Cai (Sapa)','2026-12-20 08:00:00','2026-12-20 16:00:00',650000,N'images/tauhoa(2).png',9.7,31,N'Khoang 4 giường VIP,Nệm êm cao cấp,Điều hòa toàn toa',N'Tàu SP3 / SP7 khai thác tuyến Hà Nội ➔ Lào Cai (Sapa), khởi hành lúc 08:00 và đến nơi lúc 16:00.|Tiện ích trên tàu: Khoang 4 giường VIP, Nệm êm cao cấp, Điều hòa toàn toa.|Nhận vé điện tử QR Code nhanh chóng qua Zalo/SMS, không cần xếp hàng đổi vé tại ga.',N'Hành trình Hà Nội ➔ Lào Cai (Sapa) cùng Tàu SP3 / SP7 - tận hưởng chuyến đi êm ái, an toàn và ngắm nhìn phong cảnh Việt Nam qua khung cửa sổ tàu.',N'Tổng công ty Đường Sắt Việt Nam',N'Hot deal');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP7'),N'Ghế mềm điều hòa Tàu SP3 / SP7',650000,N'images/tauhoa(2).png','fa-couch',N'Ghế ngả điều hòa','fa-bolt',N'Ổ cắm điện');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP7'),N'Khoang 6 giường nằm điều hòa Tàu SP3 / SP7',840000,N'images/tauhoa(2).png','fa-bed',N'Giường nằm êm','fa-wind',N'Điều hòa toàn toa');
INSERT INTO dbo.loai_cho_tau (ma_chuyen_tau,ten_loai_cho,gia,hinh_anh,icon_1,tinh_nang_1,icon_2,tinh_nang_2) VALUES ((SELECT ma_chuyen_tau FROM dbo.chuyen_tau WHERE mac_tau=N'SP7'),N'Khoang 4 giường nằm VIP Tàu SP3 / SP7',1100000,N'images/tauhoa(2).png','fa-star',N'Khoang riêng 4 giường','fa-shield',N'Khóa cửa an toàn');

-- ================= DỮ LIỆU MẪU: DU THUYỀN =================
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Heritage Bình Chuẩn Cát Bà',N'Vịnh Hạ Long',2019,N'Kim loại',20,5,4150000,N'images/Du thuyền Heritage.jpg',9.8,12,N'Có bể bơi,Bao gồm tất cả các bữa ăn,Quầy bar,Lễ tân 24/7,Nhà hàng',N'Du thuyền Heritage Bình Chuẩn Cát Bà là du thuyền 5 sao với 20 phòng, hạ thủy năm 2019, hoạt động tại Vịnh Hạ Long.|Tiện ích nổi bật: Có bể bơi, Bao gồm tất cả các bữa ăn, Quầy bar, Lễ tân 24/7, Nhà hàng.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Hạ Long.',N'Du thuyền Heritage Bình Chuẩn Cát Bà mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Hạ Long, với 20 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng tàu khách quốc tế Hạ Long, Hạ Long, Quảng Ninh',N'Vịnh Hạ Long – Hang Sửng Sốt - Hồ Động Tiên - Đảo Titop',N'Công ty du thuyền Heritage Bình Chuẩn Cát Bà',0);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Heritage Bình Chuẩn Cát Bà'),N'Phòng Deluxe Heritage Bình Chuẩn Cát Bà',30,2,4150000,N'images/Du thuyền Heritage.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Heritage Bình Chuẩn Cát Bà'),N'Phòng Premium Heritage Bình Chuẩn Cát Bà',33,2,4770000,N'images/Du thuyền Heritage.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Heritage Bình Chuẩn Cát Bà'),N'Phòng Suite Heritage Bình Chuẩn Cát Bà',38,2,5810000,N'images/Du thuyền Heritage.jpg');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Indochine',N'Vịnh Lan Hạ',2019,N'Kim loại',43,5,4125000,N'images/Du thuyền Indochine.jpg',9.5,18,N'Bao gồm tất cả các bữa ăn,Giáp biển,Quầy bar,Lễ tân 24/7,Nhà hàng',N'Du thuyền Indochine là du thuyền 5 sao với 43 phòng, hạ thủy năm 2019, hoạt động tại Vịnh Lan Hạ.|Tiện ích nổi bật: Bao gồm tất cả các bữa ăn, Giáp biển, Quầy bar, Lễ tân 24/7, Nhà hàng.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Lan Hạ.',N'Du thuyền Indochine mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Lan Hạ, với 43 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng Gia Luận, Cát Bà, Hải Phòng',N'Vịnh Lan Hạ – Làng chài Việt Hải – Bãi tắm Ba Trái Đào',N'Công ty du thuyền Indochine',0);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Indochine'),N'Phòng Deluxe Indochine',30,2,4125000,N'images/Du thuyền Indochine.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Indochine'),N'Phòng Premium Indochine',33,2,4740000,N'images/Du thuyền Indochine.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Indochine'),N'Phòng Suite Indochine',38,2,5780000,N'images/Du thuyền Indochine.jpg');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Le Theatre',N'Vịnh Lan Hạ',2019,N'Kim loại',21,4,3700000,N'images/Du thuyền Le Theatre.jpeg',9.6,21,N'Phòng gia đình,Bao gồm tất cả các bữa ăn,Quầy bar,Lễ tân 24/7,Nhà hàng',N'Du thuyền Le Theatre là du thuyền 4 sao với 21 phòng, hạ thủy năm 2019, hoạt động tại Vịnh Lan Hạ.|Tiện ích nổi bật: Phòng gia đình, Bao gồm tất cả các bữa ăn, Quầy bar, Lễ tân 24/7, Nhà hàng.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Lan Hạ.',N'Du thuyền Le Theatre mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Lan Hạ, với 21 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng Gia Luận, Cát Bà, Hải Phòng',N'Vịnh Lan Hạ – Làng chài Việt Hải – Bãi tắm Ba Trái Đào',N'Công ty du thuyền Le Theatre',0);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Le Theatre'),N'Phòng Deluxe Le Theatre',30,2,3700000,N'images/Du thuyền Le Theatre.jpeg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Le Theatre'),N'Phòng Premium Le Theatre',33,2,4260000,N'images/Du thuyền Le Theatre.jpeg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Le Theatre'),N'Phòng Suite Le Theatre',38,2,5180000,N'images/Du thuyền Le Theatre.jpeg');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Orchid Trendy',N'Vịnh Hạ Long',2017,N'Kim loại',20,4,4150000,N'images/Du thuyền Orchid Trendy.jpg',9.7,15,N'Phòng gia đình,Bao gồm tất cả các bữa ăn,Giáp biển,Quầy bar,Lễ tân 24/7',N'Du thuyền Orchid Trendy là du thuyền 4 sao với 20 phòng, hạ thủy năm 2017, hoạt động tại Vịnh Hạ Long.|Tiện ích nổi bật: Phòng gia đình, Bao gồm tất cả các bữa ăn, Giáp biển, Quầy bar, Lễ tân 24/7.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Hạ Long.',N'Du thuyền Orchid Trendy mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Hạ Long, với 20 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng tàu khách quốc tế Hạ Long, Hạ Long, Quảng Ninh',N'Vịnh Hạ Long – Hang Sửng Sốt - Hồ Động Tiên - Đảo Titop',N'Công ty du thuyền Orchid Trendy',0);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Orchid Trendy'),N'Phòng Deluxe Orchid Trendy',30,2,4150000,N'images/Du thuyền Orchid Trendy.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Orchid Trendy'),N'Phòng Premium Orchid Trendy',33,2,4770000,N'images/Du thuyền Orchid Trendy.jpg');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Orchid Trendy'),N'Phòng Suite Orchid Trendy',38,2,5810000,N'images/Du thuyền Orchid Trendy.jpg');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Ambassador Hạ Long',N'Vịnh Hạ Long',2018,N'Kim loại',46,5,3850000,N'images/Du thuyền Ambassador.webp',9.8,45,N'Phòng gia đình,Giáp biển,Quầy bar,Lễ tân 24/7,Nhà hàng,Có bể bơi',N'Du thuyền Ambassador nổi tiếng là một trong những du thuyền sang trọng và lớn nhất vịnh Hạ Long, Ambassador cũng là du thuyền duy nhất có thang máy.|Du thuyền lớn với 46 cabin trên tàu, du khách sẽ bị choáng ngợp bởi thiết kế tinh tế và hiện đại.|Chuyến nghỉ dưỡng sang chảnh với các dịch vụ như ngâm mình trong bể sục Jacuzzi lộ thiên, thư giãn massages, check in với chiếc cầu kính và thưởng thức ẩm thực Á - Âu chuẩn sao Michelin.|Du thuyền chạy trên hải trình truyền thống đưa bạn tham quan những địa điểm nổi tiếng của vịnh Hạ Long như đảo Titop và tham quan hang Sửng Sốt.',N'Du thuyền Ambassador được thiết kế tinh tế đặc biệt với 46 cabin giống như một khách sạn sang trọng đẳng cấp giữa lòng vịnh Hạ Long chắc chắn sẽ là sự lựa chọn hoàn hảo nhất để khám phá vẻ đẹp của di sản kỳ quan thiên nhiên thế giới vịnh Hạ Long.',N'Cảng tàu khách quốc tế Hạ Long, Hạ Long, Quảng Ninh',N'Vịnh Hạ Long – Hang Sửng Sốt - Hồ Động Tiên - Đảo Titop',N'Công ty cổ phần thương mại và dịch vụ Sư Tử châu Á',1);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Ambassador Hạ Long'),N'Phòng Deluxe Ambassador Hạ Long có ban công riêng',30,2,3850000,N'images/Du thuyền Ambassador.webp');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Ambassador Hạ Long'),N'Phòng Premium Ambassador Hạ Long',33,2,4430000,N'images/Du thuyền Ambassador.webp');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Ambassador Hạ Long'),N'Phòng Suite Ambassador Hạ Long',38,2,5390000,N'images/Du thuyền Ambassador.webp');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Grand Pioneers',N'Vịnh Hạ Long',2023,N'Kim loại',56,5,5150000,N'images/grandpioneer.png',10.0,3,N'Có bể bơi,Bao gồm tất cả các bữa ăn,Quầy bar,Lễ tân 24/7,Nhà hàng,Trung tâm Spa & chăm sóc sức khỏe',N'Du thuyền Grand Pioneers là du thuyền 5 sao với 56 phòng, hạ thủy năm 2023, hoạt động tại Vịnh Hạ Long.|Tiện ích nổi bật: Có bể bơi, Bao gồm tất cả các bữa ăn, Quầy bar, Lễ tân 24/7, Nhà hàng, Trung tâm Spa & chăm sóc sức khỏe.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Hạ Long.',N'Du thuyền Grand Pioneers mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Hạ Long, với 56 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng tàu khách quốc tế Hạ Long, Hạ Long, Quảng Ninh',N'Vịnh Hạ Long – Hang Sửng Sốt - Hồ Động Tiên - Đảo Titop',N'Công ty du thuyền Grand Pioneers',1);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Grand Pioneers'),N'Phòng Deluxe Grand Pioneers',30,2,5150000,N'images/grandpioneer.png');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Grand Pioneers'),N'Phòng Premium Grand Pioneers',33,2,5920000,N'images/grandpioneer.png');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Grand Pioneers'),N'Phòng Suite Grand Pioneers',38,2,7210000,N'images/grandpioneer.png');
INSERT INTO dbo.du_thuyen (ten_du_thuyen,dia_diem,nam_ha_thuy,vo_tau,so_phong,so_sao,gia_tu,hinh_anh,danh_gia,so_danh_gia,tien_ich,diem_noi_bat,gioi_thieu,dia_chi_cang,hanh_trinh,dieu_hanh,noi_bat) VALUES
(N'Du thuyền Scarlet Pearl',N'Vịnh Hạ Long',2019,N'Kim loại',22,4,3750000,N'images/scarletpearl.png',10.0,3,N'Bao gồm tất cả các bữa ăn,Quầy bar,Lễ tân 24/7,Nhà hàng,Wi-Fi miễn phí',N'Du thuyền Scarlet Pearl là du thuyền 4 sao với 22 phòng, hạ thủy năm 2019, hoạt động tại Vịnh Hạ Long.|Tiện ích nổi bật: Bao gồm tất cả các bữa ăn, Quầy bar, Lễ tân 24/7, Nhà hàng, Wi-Fi miễn phí.|Hải trình đưa du khách khám phá những điểm đến nổi tiếng của Vịnh Hạ Long.',N'Du thuyền Scarlet Pearl mang đến trải nghiệm nghỉ dưỡng sang trọng giữa Vịnh Hạ Long, với 22 phòng nghỉ tiện nghi, ẩm thực phong phú và dịch vụ chu đáo.',N'Cảng tàu khách quốc tế Hạ Long, Hạ Long, Quảng Ninh',N'Vịnh Hạ Long – Hang Sửng Sốt - Hồ Động Tiên - Đảo Titop',N'Công ty du thuyền Scarlet Pearl',1);
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Scarlet Pearl'),N'Phòng Deluxe Scarlet Pearl',30,2,3750000,N'images/scarletpearl.png');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Scarlet Pearl'),N'Phòng Premium Scarlet Pearl',33,2,4310000,N'images/scarletpearl.png');
INSERT INTO dbo.phong_du_thuyen (ma_du_thuyen,ten_phong,dien_tich,so_nguoi_toi_da,gia,hinh_anh) VALUES ((SELECT ma_du_thuyen FROM dbo.du_thuyen WHERE ten_du_thuyen=N'Du thuyền Scarlet Pearl'),N'Phòng Suite Scarlet Pearl',38,2,5250000,N'images/scarletpearl.png');
GO
