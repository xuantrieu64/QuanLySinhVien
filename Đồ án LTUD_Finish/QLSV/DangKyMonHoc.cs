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
    public partial class DangKyMonHoc : Form
    {
        
        
            public DangKyMonHoc()
            {
                InitializeComponent();
            }

        SqlConnection conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
        public DataTable LoadDangKy()
        {
            try
            {
                DataTable dtdangky = new DataTable();

                //mo ket noi
                conn.Open();

                //command
                SqlCommand cmddk = new SqlCommand();
                cmddk.CommandText = "sp_LayDsDangKy";
                cmddk.CommandType = CommandType.StoredProcedure;
                cmddk.Connection = conn;

                SqlDataAdapter dadangky = new SqlDataAdapter(cmddk);
                dadangky.Fill(dtdangky);
                return dtdangky;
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
        public DataTable LoadMonHoc()
        {
            try
            {
                DataTable dtmh = new DataTable();
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_LayDsMonHoc";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(dtmh);
                return dtmh;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return null;
        }

        private void DangKy_Load(object sender, EventArgs e)
        {
            dgvDangKy.DataSource = LoadDangKy();

            //load lai du lieu sinh vien
            cbMasv.DataSource = LoadDangKy();
            cbMasv.DisplayMember = "masv";
            cbMasv.ValueMember = "masv";

            //load lai du lieu mon hoc
            cbMamh.DataSource = LoadMonHoc();
            cbMamh.DisplayMember = "tenmh";
            cbMamh.ValueMember = "mamh";
        }

        private void dgvDangKy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvDangKy.CurrentCell.RowIndex;
            txtMadk.Text = dgvDangKy.Rows[dong].Cells[0].Value.ToString();
            cbMasv.SelectedValue = dgvDangKy.Rows[dong].Cells[1].Value.ToString();
            cbMamh.SelectedValue = dgvDangKy.Rows[dong].Cells[2].Value.ToString();
            txtHocky.Text = dgvDangKy.Rows[dong].Cells[3].Value.ToString();
            dtNamHoc.Text = dgvDangKy.Rows[dong].Cells[4].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                //mo ket noi
                conn.Open();

                //command
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_ThemDK";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;



                cmdthem.Parameters.AddWithValue("@MADK", txtMadk.Text);
                cmdthem.Parameters.AddWithValue("@MaSV", cbMasv.SelectedValue);
                cmdthem.Parameters.AddWithValue("@Mamh", cbMamh.SelectedValue);
                cmdthem.Parameters.AddWithValue("@HOCKY", txtHocky.Text);
                cmdthem.Parameters.AddWithValue("@NAMHOC", dtNamHoc.Text);

                if (cmdthem.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them ko thanh cong");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }
            dgvDangKy.DataSource = LoadDangKy();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                //mo ket noi
                conn.Open();

                //command
                SqlCommand cmdSua = new SqlCommand();
                cmdSua.CommandText = "sp_SuaDK";
                cmdSua.CommandType = CommandType.StoredProcedure;
                cmdSua.Connection = conn;

                //tham so 
                cmdSua.Parameters.AddWithValue("@MADK", txtMadk.Text);
                cmdSua.Parameters.AddWithValue("@MaSV", cbMasv.SelectedValue);
                cmdSua.Parameters.AddWithValue("@Mamh", cbMamh.SelectedValue);
                cmdSua.Parameters.AddWithValue("@HOCKY", txtHocky.Text);
                cmdSua.Parameters.AddWithValue("@NAMHOC", dtNamHoc.Text);

                if (cmdSua.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Sua thanh cong", "Thong bao");
                }
                else
                {
                    MessageBox.Show("Sua that bai", "Thong bao");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi " + ex);
            }
            finally
            {
                //dong ket noi
                conn.Close();
            }
            //load lai du lieu cho nguoi dung
            dgvDangKy.DataSource = LoadDangKy();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                //mo ket noi
                conn.Open();

                //command
                SqlCommand cmdXoa = new SqlCommand();
                cmdXoa.CommandText = "sp_XoaDK";
                cmdXoa.CommandType = CommandType.StoredProcedure;
                cmdXoa.Connection = conn;

                cmdXoa.Parameters.AddWithValue("@MADK", txtMadk.Text);

                if (cmdXoa.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Xoa thanh cong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xoa that bai", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi " + ex);
            }
            finally
            {
                conn.Close();
            }
            dgvDangKy.DataSource = LoadDangKy();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DangKy_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult kq = MessageBox.Show("Ban co muon thoat khong?", "Thong bao",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                e.Cancel = false;
            }
        }
    }
}

