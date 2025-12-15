set dateformat dmy
GO
--tao cac store cho khoa
create proc sp_LayDsKhoa
	as
	select * from KHOA
	--drop proc sp_LayDsKhoa
--exec sp_LayDsKhoa
go
--THEMKHOA
create proc sp_ThemKhoa(@makhoa char (6), @tenkhoa nvarchar(30))
as
	insert into KHOA values (@makhoa, @tenkhoa)
--exec sp_ThemKhoa 'M',N'MỸ';
go
--XOAKHOA
create proc sp_XoaKhoa(@makhoa char (6))
as
	delete
	from KHOA
	where MAKHOA = @makhoa;
--exec sp_XoaKhoa 'M';
go
--SUAKHOA
create proc sp_SuaKhoa(@makhoa char (6), @tenkhoa nvarchar(30))
as
	update KHOA
	set TENKHOA = @tenkhoa
	where MAKHOA = @makhoa
--exec sp_SuaKhoa 'AV',N'cc';
go
----------------------------------------------------------------------------------------------
--TAO CAC STORE CHO MON HOC
create proc sp_LayDsMonHoc
	as
	select * from MONHOC
--exec sp_LayDsMonHoc
go
--THEMMH
create proc sp_ThemMh(@mamh char (6), @tenmh nvarchar(50), @sotiet int)
as
	insert into MONHOC values (@mamh, @tenmh, @sotiet)
--exec sp_ThemMh '11',N'LTUD', 24;
go
--XOAMH
create proc sp_XoaMh(@mamh char (6))
as
	delete
	from MONHOC
	where MAMH = @mamh;
--exec sp_XoaMh '11';
go
--SUAMH
create proc sp_SuaMh(@mamh char (6), @tenmh nvarchar(50), @sotiet int)
as
	update MONHOC
	set TENMH = @tenmh, SOTIET = @sotiet
	where MAMH = @mamh
--exec sp_SuaMh '11',N'hehehe',100;
--exec sp_LayDsMonHoc
--tao cac store cho ketqua
go
--------------------------------------------------------------------------------------------------
--TAO CAC STORE CHO KET QUA
create proc sp_LayDsKetqua
	as
	select * from KETQUA
--exec sp_LayDsKetqua
go
--THEMKQ
create proc sp_ThemKQ(@masv char(6), @mamh char(6), @diemthi int)
as
insert into KETQUA values (@masv, @mamh, @diemthi)
--exec sp_ThemKQ 'A01', '02', 7;
go
--XOAKQ
create proc sp_XoaKQ(@mamh char(6),@masv char(6))
as
	delete
	from KETQUA
	where MAMH = @mamh and MASV = @masv
--exec sp_XoaKQ '03';
go
--SUAKQ
create proc sp_SuaKQ(@masv char(6), @mamh char(6), @diemthi int)
as
	update KETQUA
	set DIEMTHI = @diemthi
	where MASV = @masv and MAMH = @mamh
--exec sp_SuaKQ 'A01', '01', 10;
--exec sp_LayDsKetqua
-----------------------------------------------------------------------------------------------------------------
--tao store cho sinhvien
go
create proc sp_LaydsSinhVien
	as	
	select * from SINHVIEN
--exec sp_LaydsSinhVien
go
--THEMSV
create proc sp_themSV ( 
	@masv char(6), @hosv nvarchar (30), @tensv nvarchar(15), @gioitinh char(3), @ngaysinh date,
	@noisinh nvarchar(50), @diachi nvarchar(50), @quan nvarchar(10),
	@makhoa char(6), @hocbong int)
	as
	insert into SINHVIEN values (@masv, @hosv, @tensv, @gioitinh, @ngaysinh, @noisinh,
								@diachi, @quan, @makhoa, @hocbong)
--exec sp_themSV 'C04', N'Nguyễn Hữu', N'Tiến', 'Nam', '2003/09/13', 'LongHai', N'duong vao trai tim em', 'Quan', 'AV', '1000000000'
--exec sp_themSV 'C05', N'Trần Văn Xuân', N'Triều', 'Nam', '2006/09/13', 'TUZU', N'duong vao trai tim em', 'Quan', 'AV', '0'
--exec sp_LaydsSinhVien
--drop proc sp_themSV
go
set dateformat dmy
go
--XOASV
create proc sp_XoaSV (@masv char (6))
	as
	delete
	from SINHVIEN
	where MASV = @masv
--exec sp_XoaSV 'C05'
--exec sp_LaydsSinhVien
go
--SUASV
create proc sp_SuaSV(
		@masv char(6), @hosv nvarchar (30), @tensv nvarchar(15), @gioitinh char(3), @ngaysinh date,
		@noisinh nvarchar(50), @diachi nvarchar(50), @quan nvarchar(10),
		@makhoa char(6), @hocbong int)
	as
	update SINHVIEN
	set HOSV = @hosv, TenSV = @tensv, GIOITINH = @gioitinh, NGAYSINH = @ngaysinh, NOISINH = @noisinh, DIACHI = @diachi, Quan = @quan, HOCBONG = @hocbong
	where MASV = @masv 
--exec sp_SuaSV 'C04', N'Nguyễn Hữu', N'Tiến', 'Nam', '2003/09/13', 'LongHai', N'duong vao trai tim em', 'Q9', 'AV', '1637821367'
--exec sp_LaydsSinhVien
--drop proc sp_SuaSV
go
-------------------------------------------------------------------------------------------------------------------------------------------------------------
--TAO STORE CHO HOCPHI
create proc sp_LayDsHocPhi
as
select * from HOC_PHI
GO
--THEMHP
create proc sp_ThemHocPhi(@mahp int, @masv CHAR(6), @mamh CHAR(6), @sotien DECIMAL(10, 2), @hocky VARCHAR(10), @namhoc DATE)
as
insert into HOC_PHI VALUES(@mahp , @masv, @mamh , @sotien , @hocky , @namhoc)
go
--SuaHP
create proc sp_SuaHocPhi(@mahp int, @masv CHAR(6), @mamh CHAR(6), @sotien DECIMAL(10, 2), @hocky VARCHAR(10), @namhoc DATE)
as
update HOC_PHI
set  MaSV= @masv,MAMH= @mamh ,SoTien= @sotien ,HOCKY= @hocky , NAMHOC= @namhoc
where MAHP=@mahp
go
--XoaHP
create proc sp_XoaHocPhi(@mahp int)
as
delete from HOC_PHI
where MAHP=@mahp
go
-----------------------------------------------------------------------------------------------------------------
--tao store cho Lop
create proc sp_LayDsLop
as
select * from LOP
GO
--THEMLOP
create proc sp_ThemLop(@MALOP CHAR(6),
    @TENLOP NVARCHAR(100),
    @MAKHOA CHAR(6),
	@SLSINHVIEN INT)
as
insert into LOP VALUES(@MALOP , @TENLOP, @MAKHOA , @SLSINHVIEN)
go
--SuaLop
create proc sp_SuaLop(@MALOP CHAR(6),
    @TENLOP NVARCHAR(100),
    @MAKHOA CHAR(6),
	@SLSINHVIEN INT)
	as
	update LOP
set  TENLOP= @TENLOP ,MAKHOA= @MAKHOA ,SLSINHVIEN= @SLSINHVIEN
where MALOP=@MALOP
go
--XoaLOP
create proc sp_XoaLop(@MALOP CHAR(6))
as
delete from LOP
where MALOP=@MALOP
go
--------------------------------------------------------------------------------------------------------------------------
--tao store cho DangKy
create proc sp_LayDsDangKy
as
select * from DANGKY
go
--ThemDangKy
create proc sp_ThemDK(
    @MADK INT,
    @MaSV CHAR(6),
    @Mamh CHAR(6),
    @HOCKY VARCHAR(10),
    @NAMHOC DATE)
as
insert into DANGKY VALUES(@MADK , @MaSV, @Mamh , @HOCKY,@NAMHOC)
go
--SuaDK
create proc sp_SuaDK(
    @MADK INT,
    @MaSV CHAR(6),
    @Mamh CHAR(6),
    @HOCKY VARCHAR(10),
    @NAMHOC DATE)
as
update DANGKY
set  MaSV= @MaSV ,Mamh= @Mamh ,HOCKY= @HOCKY, NAMHOC=@NAMHOC
where MADK=@MADK
go
--XoaDK
create proc sp_XoaDK(
    @MADK INT)
	as
delete from DANGKY
where MADK=@MADK
go
--------------------------------------------------------------------------------------------------------------------------------------
create proc sp_LayDsGiangVien
as
select * from GIANGVIEN
go
create proc sp_ThemGV(
  
    @MAGV CHAR(6),
    @HOTEN VARCHAR(100),
    @EMAIL VARCHAR(100),
    @SODIENTHOAI VARCHAR(15),
    @MaKHOA CHAR(6),
	@mamh char(6))
as
insert into GIANGVIEN VALUES(@MAGV , @HOTEN, @EMAIL , @SODIENTHOAI,@MaKHOA, @mamh)
go
create proc sp_SuaGV(
  
    @MAGV CHAR(6),
    @HOTEN VARCHAR(100),
    @EMAIL VARCHAR(100),
    @SODIENTHOAI VARCHAR(15),
    @MaKHOA CHAR(6),
	@mamh char(6))
	as
update GIANGVIEN
set  HOTEN= @HOTEN ,EMAIL= @EMAIL ,SODIENTHOAI= @SODIENTHOAI, MaKHOA=@MaKHOA, MAMH = @mamh
where MAGV=@MAGV
go
create proc sp_XoaGV(
  
    @MAGV CHAR(6))
	as
	delete from GIANGVIEN
	where MAGV=@MAGV
	go

-------------------------------------------------------------------------------------------------------------------------------------------------------------
--TAO STORE CHO TIM SINH VIEN
go
create proc sp_timSinhVien(@tensv nvarchar(15))
	as
	select * from SINHVIEN
	where TenSV = @tensv
go
--drop proc sp_timSinhVien
--exec sp_timSinhVien 'Mai'


	
--exec LayBangDiem1SV 'a02'
go
CREATE PROCEDURE LayBangHocPhi
    @masv CHAR(6)
AS
BEGIN
    SELECT 
        hp.MAHP, 
        hp.SoTien, 
        hp.HOCKY, 
        hp.NAMHOC, 
        sv.HOSV, 
        sv.TenSV, 
        mh.TENMH
    FROM 
        HOC_PHI hp
    JOIN 
        SINHVIEN sv ON hp.MaSV = sv.MaSV
    JOIN 
        MONHOC mh ON hp.MAMH = mh.MAMH
    WHERE 
        sv.MaSV = @masv;
END
GO
CREATE PROCEDURE LayBangDangKy
    @masv CHAR(6)
AS
BEGIN
    SELECT 
        dk.MADK, 
        dk.HOCKY, 
        dk.NAMHOC, 
        sv.HOSV, 
        sv.TenSV, 
        mh.TENMH
    FROM 
        DANGKY dk
    JOIN 
        SINHVIEN sv ON dk.MaSV = sv.MaSV
    JOIN 
        MONHOC mh ON dk.Mamh = mh.MAMH
    WHERE 
        sv.MaSV = @masv;
END
GO
CREATE PROCEDURE LayBangDiem
    @MaSV CHAR(6)
AS
BEGIN
    SELECT 
         S.MaSV AS 'Mã sinh viên',
        S.HoSV AS 'Họ sinh viên',
		S.TenSV AS 'Tên sinh viên',
        M.MAMH AS 'Mã môn học',
        M.TenMH AS 'Tên môn học',
        K.DiemThi AS 'Điểm thi'
    FROM 
        SINHVIEN S
    JOIN 
        KETQUA K ON S.MaSV = K.MaSV
    JOIN 
        MONHOC M ON K.MAMH = M.MAMH
    WHERE 
        S.MaSV = @MaSV
       
END

GO






