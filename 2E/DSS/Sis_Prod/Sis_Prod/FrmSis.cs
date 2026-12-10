using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Win_BdProd01;
using Win_BdProd04;

namespace Sis_Prod
{
    public partial class FrmSis : Form
    {
        public FrmSis()
        {
            InitializeComponent();
        }

        string texto = "Deseja sair da aplicação?", titulo = "*** Finalizando ***";
        MessageBoxButtons botao = MessageBoxButtons.YesNo;
        MessageBoxIcon icone = MessageBoxIcon.Question;
        Object resp;
        public void Sair()
        {
            resp = MessageBox.Show(texto, titulo, botao, icone);
            if (resp.Equals(DialogResult.Yes))
            {
                Application.Exit();
            }
        }

        private void sairDoSistemaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Sair();
        }

        private void cadastroDeProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bd_03.Form1 bdprod03 = new Bd_03.Form1();
            bdprod03.ShowDialog();
        }

        private void consultaPorItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bd_02.Form1 bdprod02 = new Bd_02.Form1();
            bdprod02.ShowDialog();
        }

        private void atualizaçãoProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Win_BdProd04.FrmBdProd04 bdprod04 = new FrmBdProd04();
            bdprod04.ShowDialog();
        }

        private void eliminarProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultaGeralToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Win_BdProd01.FrmBd bdprod01 = new FrmBd();
            bdprod01.ShowDialog();
        }
    }
}
