using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSV
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
           
        }

        SqlConnection conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var kq =
               MessageBox.Show("Ban co muon thoat khong?", "Thong bao", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void tt_khoa_Click(object sender, EventArgs e)
        {
            Khoa khoa = new Khoa();
            khoa.Show();
        }

        private void tt_sinhvien_Click(object sender, EventArgs e)
        {
            SinhVien sinhVien = new SinhVien();
            sinhVien.Show();
        }

        private void tt_monhoc_Click(object sender, EventArgs e)
        {
            MonHoc monHoc = new MonHoc();
            monHoc.Show();
        }

        private void tt_ketqua_Click(object sender, EventArgs e)
        {
            KetQua ketQua = new KetQua();
            ketQua.Show();
        }

        private void thôngTinHọcPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HocPhi hocPhi = new HocPhi();
            hocPhi.Show();
        }

        private void thôngTinLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Lop lop = new Lop();
            lop.Show();
        }

        private void thôngTinĐăngKýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DangKyMonHoc dangKy = new DangKyMonHoc();
            dangKy.Show();
        }

        private void thôngTinGiảngViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GiangVien giangVien = new GiangVien();
            giangVien.Show();
        }

        private void inDanhSáchSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
           XemDanhSachSinhVien xem = new XemDanhSachSinhVien();
            //xem.MdiParent = this;
            xem.Show();
           
        }

        private void iToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDangKy bangsv = new XemDangKy();
            bangsv.Show();
        }

        private void tìmKiếmTheoTênSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TimKiem timKiem = new TimKiem();
            timKiem.Show();
        }

        private void tsDangnhap_Click(object sender, EventArgs e)
        {
            DangNhap dn = new DangNhap();
            dn.Show();
        }

       

       

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void inKetQuaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemHocPhiSV hocphi = new XemHocPhiSV();
            //hocphi.MdiParent = this;
            hocphi.Show();
        }
       
    }
}
