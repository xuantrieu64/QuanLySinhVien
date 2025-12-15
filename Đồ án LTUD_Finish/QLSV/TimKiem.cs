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
    public partial class TimKiem : Form
    {
        SqlConnection conn=null;
        public TimKiem()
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
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmdTim = new SqlCommand();
                cmdTim.CommandText = "sp_timSinhVien";
                cmdTim.CommandType = CommandType.StoredProcedure;
                cmdTim.Connection = conn;

                //SqlParameter praTim = new SqlParameter("@tensv", txtTim.Text);
                cmdTim.Parameters.AddWithValue("@tensv", txtTimKiem.Text);

                if (cmdTim.ExecuteNonQuery() < 0)
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter daTim = new SqlDataAdapter(cmdTim);
                    daTim.Fill(dt);
                    dgvTimKiem.DataSource = dt;

                    MessageBox.Show("Tim thanh cong!", "Thong bao");
                }
                else
                {
                    MessageBox.Show("Tim that bai!", "Loi");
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
        }

        private void TimKiem_Load(object sender, EventArgs e)
        {
            dgvTimKiem.DataSource = LoadSinhVien();
        }

        private void dgvTimKiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvTimKiem.CurrentCell.RowIndex;
            txtTimKiem.Text = dgvTimKiem.Rows[dong].Cells[0].Value.ToString();
        }
    }
}
