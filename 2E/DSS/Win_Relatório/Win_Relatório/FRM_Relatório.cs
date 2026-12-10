using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Relatório
{
    public partial class FRM_Relatório : Form
    {
        ClassBanco bd = new ClassBanco();
        public FRM_Relatório()
        {
            InitializeComponent();
        }

        private void FRM_Relatório_Load(object sender, EventArgs e)
        {
            dataSet1BindingSource.DataSource = bd.RetornaDataSet();
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}
