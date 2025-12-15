using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;


namespace QLSV
{
    public partial class XemDangKy : Form
    {
        public XemDangKy()
        {
            InitializeComponent();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            InBangDangKy bangdiem = new InBangDangKy();
            ParameterValues para = new ParameterValues();

            ParameterDiscreteValue parValue = new ParameterDiscreteValue();
            parValue.Value = txtMaSV.Text;

            para.Add(parValue);

            bangdiem.DataDefinition.ParameterFields["@masv"].ApplyCurrentValues(para);

            crystalReportViewer1.ReportSource = bangdiem;
        }
    }
}
