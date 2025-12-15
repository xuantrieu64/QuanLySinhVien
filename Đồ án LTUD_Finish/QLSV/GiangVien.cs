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
    public partial class GiangVien : Form
    {
        SqlConnection conn = null;
        public GiangVien()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
        }

        private void GiangVien_Load(object sender, EventArgs e)
        {
            dgvGiangVien.DataSource = LoadGiangVien();

            // load lai du lieu mon hoc
            cbMakhoa.DataSource = LoadGiangVien();
            cbMakhoa.DisplayMember = "makhoa";
            cbMakhoa.ValueMember = "makhoa";
        }
        public DataTable LoadGiangVien()
        {
            DataTable dtgv = new DataTable();
            try
            {
                //mo ket noi
                conn.Open();

                //command
                SqlCommand cmdgv = new SqlCommand();
                cmdgv.CommandText = "sp_LayDsGiangVien";
                cmdgv.CommandType = CommandType.StoredProcedure;
                cmdgv.Connection = conn;

                //tham so
                SqlDataAdapter dadangky = new SqlDataAdapter(cmdgv);
                dadangky.Fill(dtgv);
                return dtgv;
            }


            catch (Exception ex)
            {
                MessageBox.Show("Loi " + ex);
            }
            finally
            {
                conn.Close();
            }
            return null;
        }

        private void dgvGiangVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvGiangVien.CurrentCell.RowIndex;
            txtMagv.Text = dgvGiangVien.Rows[dong].Cells[0].Value.ToString();
            txtHoten.Text = dgvGiangVien.Rows[dong].Cells[1].Value.ToString();
            txtEmail.Text = dgvGiangVien.Rows[dong].Cells[2].Value.ToString();
            txtSodt.Text = dgvGiangVien.Rows[dong].Cells[3].Value.ToString();
            cbMakhoa.SelectedValue = dgvGiangVien.Rows[dong].Cells[4].Value.ToString();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_ThemGV";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@MAGV", txtMagv.Text);
                cmdthem.Parameters.AddWithValue("@HOTEN", txtHoten.Text);
                cmdthem.Parameters.AddWithValue("@EMAIL", txtEmail.Text);
                cmdthem.Parameters.AddWithValue("@SODIENTHOAI", txtSodt.Text);
                cmdthem.Parameters.AddWithValue("@MaKHOA", cbMakhoa.SelectedValue);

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
            dgvGiangVien.DataSource = LoadGiangVien();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdSua = new SqlCommand();
                cmdSua.CommandText = "sp_SuaGV";
                cmdSua.CommandType = CommandType.StoredProcedure;
                cmdSua.Connection = conn;

                cmdSua.Parameters.AddWithValue("@MAGV", txtMagv.Text);
                cmdSua.Parameters.AddWithValue("@HOTEN", txtHoten.Text);
                cmdSua.Parameters.AddWithValue("@EMAIL", txtEmail.Text);
                cmdSua.Parameters.AddWithValue("@SODIENTHOAI", txtSodt.Text);
                cmdSua.Parameters.AddWithValue("@MaKHOA", cbMakhoa.SelectedValue);

                if (cmdSua.ExecuteNonQuery() > 0)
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
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }
            dgvGiangVien.DataSource = LoadGiangVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdXoa = new SqlCommand();
                cmdXoa.CommandText = "sp_XoaGV";
                cmdXoa.CommandType = CommandType.StoredProcedure;
                cmdXoa.Connection = conn;

                cmdXoa.Parameters.AddWithValue("@MAGV", txtMagv.Text);


                if (cmdXoa.ExecuteNonQuery() > 0)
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
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }
            dgvGiangVien.DataSource = LoadGiangVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GiangVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Ban co muon thoat?", "Thong bao", MessageBoxButtons.YesNoCancel);
            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}

