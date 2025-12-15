using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    public partial class DangKy : Form
    {
        public DangKy()
        {
            InitializeComponent();
        }

        private void txtMatkhau_TextChanged(object sender, EventArgs e)
        {

        }
        public bool kiemTraDangKy(string tk, string mk, string nhaplaiMk)
        {
            return (!string.IsNullOrEmpty(tk)
                && !string.IsNullOrEmpty(mk)
                && mk == nhaplaiMk);
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string tk = txtTaikhoan.Text;
            string mk = txtMatkhau.Text;
            string nhaplaiMk = txtNhapLaiMk.Text;

            if (kiemTraDangKy(tk, mk, nhaplaiMk))
            {
                if (Tk_Mk.ktraTkDaTonTai(tk))
                {
                    MessageBox.Show("Tài khoản đã tồn tại! Vui lòng thử lại!", "Thông báo");
                    return;
                }
                Tk_Mk.luuTaiKhoanMatKhau(tk, mk);
                this.Hide();
                DangNhap login = new DangNhap();
                login.ShowDialog();
            }
            else
            {
                MessageBox.Show("Đăng ký không thành công. Vui lòng kiểm tra lại thông tin.");
            }

        }

        private void DangKy_Load(object sender, EventArgs e)
        {

        }
    }
}
