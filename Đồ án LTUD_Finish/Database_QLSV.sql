create database QLSV
go
use QLSV
go
set dateformat dmy
go
create table  KHOA(MaKHOA char (6) not null ,TENKHOA nvarchar(30)
	constraint pk_khoa primary key (MAKHOA))
go
create table SINHVIEN(MaSV char(6) primary key , 
	HOSV nvarchar (30) not null,
	TenSV nvarchar(15) not null,
	GIOITINH char(3) check (GIOITINH in('Nam', 'Nu')), 
	NGAYSINH Date, 
	NOISINH nvarchar(50), 
	DIACHI	 NVARCHAR(50),
	Quan nvarchar(10), 
	MaKHOA char(6),
	HOCBONG int,
	constraint  FK_SV_Khoa foreign key (MaKHOA) references KHOA(MaKHOA))
go
create table MONHOC(MAMH char(6) primary key,
	TENMH nvarchar(50) not null,
	SOTIET int)

go
create table KETQUA(
	MaSV char(6) , 
	MAMH char(6), 
	DIEMTHI int, 
	constraint pk_ketqua primary key (MaSV, MaMH),
	constraint fk_KQ_SV foreign key (MaSV) references SINHVIEN(MaSV),
	constraint fk_KQ_MH foreign key (Mamh) references MONHOC(Mamh)
);
go
CREATE TABLE HOC_PHI (
    MAHP INT PRIMARY KEY NOT NULL,
    MaSV CHAR(6),
    MAMH CHAR(6),
    SoTien DECIMAL(10, 2) NOT NULL,
    HOCKY VARCHAR(10),
    NAMHOC DATE,
    CONSTRAINT fk_HP_SV FOREIGN KEY (MaSV) REFERENCES SINHVIEN(MaSV),
    CONSTRAINT fk_HP_MH FOREIGN KEY (MAMH) REFERENCES MONHOC(MAMH)
);

GO
CREATE TABLE DANGKY (
    MADK INT PRIMARY KEY NOT NULL,
    MaSV CHAR(6),
    Mamh CHAR(6),
    HOCKY VARCHAR(10),
    NAMHOC DATE,
    constraint fk_DK_SV foreign key (MASV) references SINHVIEN(MASV),
    constraint fk_DK_MH foreign key (Mamh) references MONHOC(Mamh)
);
GO
CREATE TABLE GIANGVIEN (
    MAGV CHAR(6) PRIMARY KEY,
    HOTEN VARCHAR(100),
    EMAIL VARCHAR(100),
    SODIENTHOAI VARCHAR(15),
    MaKHOA CHAR(6),
	MAMH CHAR(6),
    constraint  FK_GV_Khoa foreign key (MaKHOA) references KHOA(MaKHOA),
	constraint  FK_GV_MonHoc foreign key (MAMH) references MONHOC(MAMH))
;
GO
CREATE TABLE LOP (
    MALOP CHAR(6) PRIMARY KEY NOT NULL,
    TENLOP NVARCHAR(100),
    MAKHOA CHAR(6),
	SLSINHVIEN INT,
    constraint  FK_L_Khoa foreign key (MAKHOA) references KHOA(MaKHOA))
;


GO


		-- chen du lieu cho khoa
insert into KHOA(MAKHOA,TENKHOA)
values ('TH', N'Khoa tin hoc')
go
insert into KHOA(MAKHOA,TENKHOA)
values ('KT',N'Khoa KT-TC')
go
insert into KHOA(MAKHOA,TENKHOA)
values ('QK',N'Khoa QTKD')
go
insert into KHOA(MAKHOA,TENKHOA)
values ('AV', N'Khoa Ngoại Ngữ')
go
insert into KHOA(MAKHOA,TENKHOA)
values ('DT', N'Điện - Điện tử')

go
-- chen du lieu cho Sinhvien
set dateformat dmy
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A01',N'Nguyễn Thị', N'Hải', 'Nu','23/03/77',N'Saigon', N'12B Võ Văn Tần', 'Q3','TH', 10000)
go 
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A02',N'Trần Văn', N'Chính', 'Nam','24/12/77',N'Saigon', N'34 Nguyễn Bỉnh Khiêm', 'Q1','TH', 12000)
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A03',N'Lê Bạch', N'Yến', 'Nu','21/02/96',N'Hà Nội', N'675 Pastuer', 'Q3','TH', 10000)
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A04',N'Trần Tuấn', N'Nam', 'Nam','20/11/77',N'Long An', N'12 Điện Biên Phủ', 'BT','AV', 80000)
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A05',N'Trần Thanh', N'Triều', 'Nam','13/02/77',N'Hà Nội', N'3 Nguyễn Thiện Thuật', 'Q5','AV',80000)
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('A06',N'Trần Văn', N'Chính', 'Nam','23/03/77',N'Saigon', N'12B Võ Văn Tần', 'Q3','TH', '')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('B01',N'Trần Thanh', N'Mai', 'Nu','12/08/77',N'Bến Tre', N'32 Lê Lai', 'Q1','TH', '')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('B02',N'Trần Thu', N'Thủy', 'Nu','01/01/77',N'Saigon', N'45 Nguyễn Thái Sơn', 'BC','TH','')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('B03',N'Lê Thị', N'Thanh', 'Nu','01/01/75',N'Saigon', N'345 Nguyễn Kiệm', 'Q1','AV', '')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('B04',N'Trần Trọng', N'Kim', 'Nam','20/12/77',N'Saigon', N'123 Lê Văn Sỹ', 'Q1','AV', '')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('C01',N'Lê Hồng ', N'Thịnh', 'Nam','01/12/77',N'Saigon', N'56 Hoàng Diệu', 'TB','TH', '')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('C02',N'Hoang Chu', N'Minh', 'Nam','3/05/76',N'Saigon', N'102 Kỳ Đồng', 'TB','AV','')
go
INSERT INTO SINHVIEN(MaSV,HoSV,TenSV, GIOITINH, NgaySinh, Noisinh, Diachi, quan, makhoa, hocbong)
VALUES('C03',N'Phan Quỳnh', N'Hương', 'Nu','5/05/79',N'Saigon', N'234 Phạm Văn Hai', 'GV','AV','')


-- chen du lieu cho mon hoc
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('01', N'Cơ sở dữ liệu', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('02', N'Trí Tuệ Nhân Tạo', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('03', N'Truyền Tin', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('04', N'Đồ Họa', 60)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('05', N'Văn Phạm', 60)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('06', N'Đàm Thoại', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('07', N'Vật lý nguyên tử', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('08', N'Vật lý địa cầu', 45)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('09', N'Triết học đông phương', 75)
go
insert into monhoc (Mamh, tenmh, sotiet)
values ('10', N'Triết học tây phương', 75)
go
-- chen du lieu cho ket qua
insert into Ketqua (MaSV, MAMH, DIEMTHI)
values
	('A01','01',5),
	('A02','02',10),
	('A03','03',8),
	('C03','04',7),
	('B04','05',2),
	('B03','06',1),
	('B02','07',2),
	('C02','08',6),
	('A05','09',8),
	('A01','10',3);
	--chen du lieu cho hoc phi
	SET DATEFORMAT dmy;
INSERT INTO HOC_PHI (MAHP, MASV, MAMH, SOTIEN, HOCKY, NAMHOC)
VALUES 
	(1, 'A01', '01', 1000000, 'HK4', '2003/09/22'),
	(2, 'B01', '07', 1500000, 'HK2', '2003/09/15'),
	(3, 'C01', '06', 1500000, 'HK1', '2003/09/16'),
	(4, 'C02', '04', 1500000, 'HK3', '2003/09/11'),
	(5, 'A02', '03', 1500000, 'HK2', '2003/09/10');
	--delete HOC_PHI
go
--chen du lieu cho lop
insert into LOP(MALOP, TENLOP, MAKHOA, SLSINHVIEN)
values
('L01', 'Anh Van', 'AV', 20),
('L02', 'Tai nguyen va moi truong', 'TH', 20),
('L03', 'Kinh te', 'KT', 20),
('L04', 'Quan tri kinh doanh', 'QK', 20),
('L05', 'Dien tu', 'DT', 20);

go
--chen du lieu cho giang vien
insert into GIANGVIEN(MAGV, HOTEN, EMAIL, SODIENTHOAI, MAKHOA, MAMH)
values
	('GV01', 'Tien Huu Nguyen', 'abc@gmail.com', 123456, 'AV', '01'),
	('GV02', 'Huu Tien Nguyen', 'def@gmail.com', 34567, 'KT', '02'),
	('GV03', 'Nguyen Tien Huu ', 'ght@gmail.com', 98765, 'TH', '03')

go
--chen du lieu cho dang ky
insert into DANGKY(MADK, MASV, MAMH, HOCKY, NAMHOC)
values
	(1, 'A01', '01', 2, '2023/09/11'),
	(2, 'A02', '02', 1, '2020/02/20'),
	(3, 'A03', '03', 3, '2022/07/21')


go
SELECT * FROM HOC_PHI;
SELECT * FROM SINHVIEN;
SELECT * FROM MONHOC;
SELECT * FROM LOP;
SELECT * FROM GIANGVIEN;
SELECT * FROM DANGKY;
SELECT * FROM KHOA;
SELECT * FROM KETQUA;

