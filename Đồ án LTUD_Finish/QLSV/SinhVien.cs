using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLSV
{
    public partial class SinhVien : Form
    {
        SqlConnection conn=null;
        public SinhVien()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");

        }
        public DataTable LoadSinhVien()
        {
            try
            {
                DataTable dtsv = new DataTable();
                conn.Open();

                SqlCommand cmdsv = new SqlCommand();
                cmdsv.CommandText = "sp_LaydsSinhVien";
                cmdsv.CommandType = CommandType.StoredProcedure;
                cmdsv.Connection = conn;

                SqlDataAdapter dasv = new SqlDataAdapter(cmdsv);
                dasv.Fill(dtsv);
                return dtsv;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return null;
        }
        public DataTable LoadKhoa()
        {
            try
            {


                DataTable dtkhoa = new DataTable();
                conn.Open();

                SqlCommand cmdkhoa = new SqlCommand();
                cmdkhoa.CommandText = "sp_LayDsKhoa";
                cmdkhoa.CommandType = CommandType.StoredProcedure;
                cmdkhoa.Connection = conn;

                SqlDataAdapter dakhoa = new SqlDataAdapter(cmdkhoa);
                dakhoa.Fill(dtkhoa);
                return dtkhoa;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return null;
        }
        private void SinhVien_Load(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource=LoadSinhVien();
            cbMaKhoa.DataSource = LoadKhoa();
            cbMaKhoa.DisplayMember = "makhoa";
            cbMaKhoa.ValueMember = "makhoa";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdsv = new SqlCommand();
                cmdsv.CommandText = "sp_themSV";
                cmdsv.CommandType = CommandType.StoredProcedure;
                cmdsv.Connection = conn;

                cmdsv.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmdsv.Parameters.AddWithValue("@hosv", txtHoSV.Text);
                cmdsv.Parameters.AddWithValue("@tensv", txtTenSV.Text);
                if(rdNam.Checked==true)
                {
                    cmdsv.Parameters.AddWithValue("@gioitinh", rdNam.Text);
                }
                else
                {
                    cmdsv.Parameters.AddWithValue("@gioitinh", rdNu.Text);
                }
                cmdsv.Parameters.AddWithValue("@ngaysinh", dtNgaySinh.Text);
                cmdsv.Parameters.AddWithValue("@noisinh", txtNoiSinh.Text);
                cmdsv.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmdsv.Parameters.AddWithValue("@quan", txtQuan.Text);
                cmdsv.Parameters.AddWithValue("@makhoa", cbMaKhoa.SelectedValue);
                cmdsv.Parameters.AddWithValue("@hocbong", txtHocBong.Text);

                if(cmdsv.ExecuteNonQuery()>0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("them ko thanh cong");
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Loi: "+ex.Message);
            }
            finally
            {
                conn.Close();
            }
            dgvSinhVien.DataSource = LoadSinhVien();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdsv = new SqlCommand();
                cmdsv.CommandText = "sp_SuaSV";
                cmdsv.CommandType = CommandType.StoredProcedure;
                cmdsv.Connection = conn;

                cmdsv.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmdsv.Parameters.AddWithValue("@hosv", txtHoSV.Text);
                cmdsv.Parameters.AddWithValue("@tensv", txtTenSV.Text);
                if (rdNam.Checked == true)
                {
                    cmdsv.Parameters.AddWithValue("@gioitinh", rdNam.Text);
                }
                else
                {
                    cmdsv.Parameters.AddWithValue("@gioitinh", rdNu.Text);
                }
                cmdsv.Parameters.AddWithValue("@ngaysinh", dtNgaySinh.Text);
                cmdsv.Parameters.AddWithValue("@noisinh", txtNoiSinh.Text);
                cmdsv.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmdsv.Parameters.AddWithValue("@quan", txtQuan.Text);
                cmdsv.Parameters.AddWithValue("@makhoa", cbMaKhoa.SelectedValue);
                cmdsv.Parameters.AddWithValue("@hocbong", txtHocBong.Text);
                if (cmdsv.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Sua thanh cong");
                }
                else
                {
                    MessageBox.Show("Sua ko thanh cong");
                }
            }
            
            
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            dgvSinhVien.DataSource = LoadSinhVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdsv = new SqlCommand();
                cmdsv.CommandText = "sp_XoaSV";
                cmdsv.CommandType = CommandType.StoredProcedure;
                cmdsv.Connection = conn;

                cmdsv.Parameters.AddWithValue("@masv", txtMaSV.Text);
                if (cmdsv.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Xoa thanh cong");
                }
                else
                {
                    MessageBox.Show("Xoa ko thanh cong");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            dgvSinhVien.DataSource = LoadSinhVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SinhVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Ban co muon thoat?", "Thong bao", MessageBoxButtons.YesNoCancel);
            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvSinhVien.CurrentCell.RowIndex;
            txtMaSV.Text = dgvSinhVien.Rows[dong].Cells[0].Value.ToString();
            txtHoSV.Text = dgvSinhVien.Rows[dong].Cells[1].Value.ToString();
            txtTenSV.Text = dgvSinhVien.Rows[dong].Cells[2].Value.ToString();

            if (dgvSinhVien.Rows[dong].Cells[3].Value.ToString().Trim() == "Nam")
            {
                rdNam.Checked = true;
            }
            else
            {
                rdNu.Checked = true;
            }

            dtNgaySinh.Text = dgvSinhVien.Rows[dong].Cells[4].Value.ToString();
            txtNoiSinh.Text = dgvSinhVien.Rows[dong].Cells[5].Value.ToString();
            txtDiaChi.Text = dgvSinhVien.Rows[dong].Cells[6].Value.ToString();
            txtQuan.Text = dgvSinhVien.Rows[dong].Cells[7].Value.ToString();
            cbMaKhoa.SelectedValue = dgvSinhVien.Rows[dong].Cells[8].Value.ToString();
            txtHocBong.Text = dgvSinhVien.Rows[dong].Cells[9].Value.ToString();
        }
    }
}
