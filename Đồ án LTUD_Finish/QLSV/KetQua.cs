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
    public partial class KetQua : Form
    {
        SqlConnection conn=null;
        public KetQua()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=MSI;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False;");
        }
        public DataTable LoadKetQua()
        {
            try
            {
                DataTable dtkq = new DataTable();
                conn.Open();

                SqlCommand cmdkq = new SqlCommand();
                cmdkq.CommandText = "sp_LayDsKetqua";
                cmdkq.CommandType = CommandType.StoredProcedure;
                cmdkq.Connection = conn;

                SqlDataAdapter dakq = new SqlDataAdapter(cmdkq);
                dakq.Fill(dtkq);
                return dtkq;

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return null;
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
        private void KetQua_Load(object sender, EventArgs e)
        {
            dgvKetQua.DataSource = LoadKetQua();
            

            cbMaSV.DataSource = LoadSinhVien();
            cbMaMH.DataSource = LoadMonHoc();
           

            cbMaSV.ValueMember = "masv";
            cbMaSV.DisplayMember = "masv";

            cbMaMH.ValueMember = "mamh";
            cbMaMH.DisplayMember = "mamh";

            
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                
                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_ThemKQ";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@masv",cbMaSV.SelectedValue);
                cmdthem.Parameters.AddWithValue("@mamh", cbMaMH.SelectedValue);
                cmdthem.Parameters.AddWithValue("@diemthi", txtDiemThi.Text);

                if (cmdthem.ExecuteNonQuery()>0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else
                {
                    MessageBox.Show("Them ko thanh cong");
                }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.Message);   
            }
            finally
            {
                conn.Close();
            }
            dgvKetQua.DataSource = LoadKetQua();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();


                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_XoaKQ";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@masv", cbMaSV.SelectedValue);
                cmdthem.Parameters.AddWithValue("@mamh", cbMaMH.SelectedValue);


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
            dgvKetQua.DataSource = LoadKetQua();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();


                SqlCommand cmdthem = new SqlCommand();
                cmdthem.CommandText = "sp_SuaKQ";
                cmdthem.CommandType = CommandType.StoredProcedure;
                cmdthem.Connection = conn;

                cmdthem.Parameters.AddWithValue("@masv", cbMaSV.SelectedValue);
                cmdthem.Parameters.AddWithValue("@mamh", cbMaMH.SelectedValue);
                cmdthem.Parameters.AddWithValue("@diemthi", txtDiemThi.Text);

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
            dgvKetQua.DataSource = LoadKetQua();
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void KetQua_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r;
            r=MessageBox.Show("Ban co muon thoat khong?","Thong bao",MessageBoxButtons.YesNoCancel);
            if (r==DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = dgvKetQua.CurrentCell.RowIndex;
            cbMaSV.SelectedValue = dgvKetQua.Rows[dong].Cells[0].Value.ToString();
            cbMaMH.SelectedValue = dgvKetQua.Rows[dong].Cells[1].Value.ToString();
            txtDiemThi.Text = dgvKetQua.Rows[dong].Cells[2].Value.ToString();
        }

        

        
    }
}
