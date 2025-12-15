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
    public partial class MonHoc : Form
    {
        SqlConnection conn=null;
        public MonHoc()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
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
            catch(Exception ex) 
            {
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return null;
        }
        private void MonHoc_Load(object sender, EventArgs e)
        {
            dgvMonHoc.DataSource = LoadMonHoc(); 
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong=dgvMonHoc.CurrentCell.RowIndex;
            txtMaMH.Text = dgvMonHoc.Rows[dong].Cells[0].Value.ToString();
            txtTenMH.Text = dgvMonHoc.Rows[dong].Cells[1].Value.ToString();
            txtSoTiet.Text = dgvMonHoc.Rows[dong].Cells[2].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_ThemMh";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                cmd.Parameters.AddWithValue("@mamh",txtMaMH.Text);
                cmd.Parameters.AddWithValue("@tenmh",txtTenMH.Text);
                cmd.Parameters.AddWithValue("@sotiet",txtSoTiet.Text);

                if(cmd.ExecuteNonQuery()>0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them khong thanh cong");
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
            dgvMonHoc.DataSource = LoadMonHoc();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_XoaMh";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                cmd.Parameters.AddWithValue("@mamh",txtMaMH.Text);
             

                if (cmd.ExecuteNonQuery() > 0)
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
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            dgvMonHoc.DataSource = LoadMonHoc();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "sp_SuaMh";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = conn;

                cmd.Parameters.AddWithValue("@mamh", txtMaMH.Text);
                cmd.Parameters.AddWithValue("@tenmh", txtTenMH.Text);
                cmd.Parameters.AddWithValue("@sotiet", txtSoTiet.Text);

                if (cmd.ExecuteNonQuery() > 0)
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
                MessageBox.Show("Loi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            dgvMonHoc.DataSource = LoadMonHoc();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MonHoc_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r = MessageBox.Show("Ban co muon thoat khong?", "Thong bao", MessageBoxButtons.YesNoCancel);
            if (r == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
