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
    public partial class Khoa : Form
    {
        SqlConnection conn = null;
        public Khoa()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");

        }
     
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvKhoa.DataSource = LoadKhoa();
            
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

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong=dgvKhoa.CurrentCell.RowIndex;
            txtMaKhoa.Text= dgvKhoa.Rows[dong].Cells[0].Value.ToString();
            txtTenKhoa.Text = dgvKhoa.Rows[dong].Cells[1].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_ThemKhoa";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@makhoa",txtMaKhoa.Text);
                cmdthem.Parameters.AddWithValue("@tenkhoa", txtTenKhoa.Text);

                if(cmdthem.ExecuteNonQuery()>0)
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
            dgvKhoa.DataSource = LoadKhoa();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_XoaKhoa";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@makhoa", txtMaKhoa.Text);
                

                if (cmdthem.ExecuteNonQuery() > 0)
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
            dgvKhoa.DataSource = LoadKhoa();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_SuaKhoa";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@makhoa", txtMaKhoa.Text);
                cmdthem.Parameters.AddWithValue("@tenkhoa", txtTenKhoa.Text);

                if (cmdthem.ExecuteNonQuery() > 0)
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
            dgvKhoa.DataSource = LoadKhoa();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Khoa_FormClosing(object sender, FormClosingEventArgs e)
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
