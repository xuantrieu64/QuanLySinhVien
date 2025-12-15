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
    public partial class HocPhi : Form
    {
        SqlConnection conn=null;
        public HocPhi()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
        }

        public DataTable LoadHocPhi()
        {
            try
            {
                DataTable dthocphi = new DataTable();
                conn.Open();

                SqlCommand cmdhocphi = new SqlCommand();
                cmdhocphi.CommandText = "sp_LayDsHocPhi";
                cmdhocphi.CommandType = CommandType.StoredProcedure;
                cmdhocphi.Connection = conn;

                SqlDataAdapter dahocphi = new SqlDataAdapter(cmdhocphi);
                dahocphi.Fill(dthocphi);
                return dthocphi;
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
        private void HocPhi_Load(object sender, EventArgs e)
        {
            dgbHocPhi.DataSource = LoadHocPhi();

            cbMamh.DataSource=LoadHocPhi();
            cbMasv.DisplayMember = "masv";
            cbMasv.ValueMember = "masv";

            cbMasv.DataSource = LoadHocPhi();
            cbMamh.DisplayMember = "mamh";
            cbMamh.ValueMember = "mamh";
        }

        private void dgbHocPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong= dgbHocPhi.CurrentCell.RowIndex;
            txtMahp.Text = dgbHocPhi.Rows[dong].Cells[0].Value.ToString();
            cbMasv.SelectedValue= dgbHocPhi.Rows[dong].Cells[1].Value.ToString();
            cbMamh.SelectedValue= dgbHocPhi.Rows[dong].Cells[2].Value.ToString();
            txtSotien.Text= dgbHocPhi.Rows[dong].Cells[3].Value.ToString();
            txtHocky.Text= dgbHocPhi.Rows[dong].Cells[4].Value.ToString();
            dtNamHoc.Text= dgbHocPhi.Rows[dong].Cells[5].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdhp = new SqlCommand();
                cmdhp.CommandText = "sp_ThemHocPhi";
                cmdhp.CommandType = CommandType.StoredProcedure;
                cmdhp.Connection = conn;

                cmdhp.Parameters.AddWithValue("@mahp", txtMahp.Text);
                cmdhp.Parameters.AddWithValue("@masv", cbMasv.SelectedValue);
                cmdhp.Parameters.AddWithValue("@mamh", cbMamh.SelectedValue);
                cmdhp.Parameters.AddWithValue("@sotien", txtSotien.Text);
                cmdhp.Parameters.AddWithValue("@hocky", txtHocky.Text);
                cmdhp.Parameters.AddWithValue("@namhoc", dtNamHoc.Text);

                if (cmdhp.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them khong thanh cong");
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
            dgbHocPhi.DataSource = LoadHocPhi();
            
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdhp = new SqlCommand();
                cmdhp.CommandText = "sp_SuaHocPhi";
                cmdhp.CommandType = CommandType.StoredProcedure;
                cmdhp.Connection = conn;

                cmdhp.Parameters.AddWithValue("@mahp", txtMahp.Text);
                cmdhp.Parameters.AddWithValue("@masv", cbMasv.SelectedValue);
                cmdhp.Parameters.AddWithValue("@mamh", cbMamh.SelectedValue);
                cmdhp.Parameters.AddWithValue("@sotien", txtSotien.Text);
                cmdhp.Parameters.AddWithValue("@hocky", txtHocky.Text);
                cmdhp.Parameters.AddWithValue("@namhoc", dtNamHoc.Text);

                if (cmdhp.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Sua thanh cong");
                }
                else
                {
                    MessageBox.Show("Sua khong thanh cong");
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
            dgbHocPhi.DataSource = LoadHocPhi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdhp = new SqlCommand();
                cmdhp.CommandText = "sp_XoaHocPhi";
                cmdhp.CommandType = CommandType.StoredProcedure;
                cmdhp.Connection = conn;

                cmdhp.Parameters.AddWithValue("@mahp", txtMahp.Text);
                

                if (cmdhp.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Xoa thanh cong");
                }
                else
                {
                    MessageBox.Show("Xoa khong thanh cong");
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
            dgbHocPhi.DataSource = LoadHocPhi();
        }

        private void HocPhi_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Ban co muon thoat?", "Thong bao", MessageBoxButtons.YesNoCancel);
            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
