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
    public partial class Lop : Form
    {
        SqlConnection conn = null;
        public Lop()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
        }
        public DataTable LoadLop()
        {
            try
            {
                DataTable dtlop = new DataTable();
                conn.Open();

                SqlCommand cmdlop = new SqlCommand();
                cmdlop.CommandText = "sp_LayDsLop";
                cmdlop.CommandType = CommandType.StoredProcedure;
                cmdlop.Connection = conn;

                SqlDataAdapter dalop = new SqlDataAdapter(cmdlop);
                dalop.Fill(dtlop);
                return dtlop;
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
        private void Lop_Load(object sender, EventArgs e)
        {
            dgvLop.DataSource = LoadLop();

            cbMakhoa.DataSource=LoadLop();
            cbMakhoa.DisplayMember = "makhoa";
            cbMakhoa.ValueMember = "makhoa";
        }

        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvLop.CurrentCell.RowIndex;
            txtMalop.Text = dgvLop.Rows[dong].Cells[0].Value.ToString();
            txtTenlop.Text = dgvLop.Rows[dong].Cells[1].Value.ToString();
            cbMakhoa.SelectedValue = dgvLop.Rows[dong].Cells[2].Value.ToString();
            txtSosv.Text = dgvLop.Rows[dong].Cells[3].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdlop = new SqlCommand();
                cmdlop.CommandText = "sp_ThemLop";
                cmdlop.CommandType = CommandType.StoredProcedure;
                cmdlop.Connection = conn;

                cmdlop.Parameters.AddWithValue("@MALOP", txtMalop.Text);
                cmdlop.Parameters.AddWithValue("@TENLOP", txtTenlop.Text);
                cmdlop.Parameters.AddWithValue("@MAKHOA", cbMakhoa.SelectedValue);
                cmdlop.Parameters.AddWithValue("@SLSINHVIEN", txtSosv.Text);
              
                if (cmdlop.ExecuteNonQuery() > 0)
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
            dgvLop.DataSource = LoadLop();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdlop = new SqlCommand();
                cmdlop.CommandText = "sp_SuaLop";
                cmdlop.CommandType = CommandType.StoredProcedure;
                cmdlop.Connection = conn;

                cmdlop.Parameters.AddWithValue("@MALOP", txtMalop.Text);
                cmdlop.Parameters.AddWithValue("@TENLOP", txtTenlop.Text);
                cmdlop.Parameters.AddWithValue("@MAKHOA", cbMakhoa.SelectedValue);
                cmdlop.Parameters.AddWithValue("@SLSINHVIEN", txtSosv.Text);

                if (cmdlop.ExecuteNonQuery() > 0)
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
            dgvLop.DataSource = LoadLop();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdlop = new SqlCommand();
                cmdlop.CommandText = "sp_XoaLop";
                cmdlop.CommandType = CommandType.StoredProcedure;
                cmdlop.Connection = conn;

                cmdlop.Parameters.AddWithValue("@MALOP", txtMalop.Text);
               

                if (cmdlop.ExecuteNonQuery() > 0)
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
            dgvLop.DataSource = LoadLop();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Lop_FormClosing(object sender, FormClosingEventArgs e)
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
