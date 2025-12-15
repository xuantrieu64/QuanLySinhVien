using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrystalDecisions.CrystalReports.Engine;

using System.Windows.Forms;

namespace QLSV
{
    public partial class XemBangDiem : Form
    {
        public XemBangDiem()
        {
            InitializeComponent();
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            InBangDiem1SV bangdiem = new InBangDiem1SV();
            ParameterValues para = new ParameterValues();

            ParameterDiscreteValue parValue = new ParameterDiscreteValue();
            parValue.Value = txtMasv.Text;

            para.Add(parValue);

            bangdiem.DataDefinition.ParameterFields["@masv"].ApplyCurrentValues(para);

            crystalReportViewer1.ReportSource = bangdiem;
        }
    }
}
