using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    internal class Tk_Mk
    {
        private const string fileName = "tkmk.txt";
        public static void luuTaiKhoanMatKhau(string tk, string mk)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    using (File.Create(fileName)) { }
                }

                //GHI THONG TIN
                using (StreamWriter sw = new StreamWriter(fileName, true))
                {
                    sw.WriteLine(tk);
                    sw.WriteLine(mk);
                }
                MessageBox.Show("Đăng ký tài khoản thành công.");

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Đã xảy ra lỗi khi lưu thông tin tài khoản: {ex.Message}");
            }
        }
        public static bool ktraTkDaTonTai(string tk)
        {
            try
            {
                if (!File.Exists(fileName))
                    return false;

                using (StreamReader sr = new StreamReader(fileName))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line == tk)
                        {
                            return true;
                        }
                        // Bỏ qua dòng mật khẩu
                        sr.ReadLine();
                    }
                }
                // Không tìm thấy tài khoản, trả về false
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi đọc thông tin tài khoản: {ex.Message}");
                return false;
            }
        }
        public static bool KiemTraDangNhap(string taikhoan, string matkhau)
        {
            try
            {
                if (!File.Exists(fileName))
                    return false;

                using (StreamReader sr = new StreamReader(fileName))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line == taikhoan)
                        {
                            string storedPassword = sr.ReadLine();
                            return matkhau == storedPassword;
                        }
                        else
                        {
                            sr.ReadLine(); // Bỏ qua dòng mật khẩu
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi khi đọc thông tin tài khoản: {ex.Message}");
                return false;
            }
        }
    }

}

