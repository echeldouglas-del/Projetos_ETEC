using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bd_02
{
    public partial class Form1 : Form
    {
        ClassProduto cp = new ClassProduto();
        ClassBanco bd = new ClassBanco();
        MySqlDataReader objdados = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
            public void Pesq()
            {
                try
                {
                    cp.codigo = Convert.ToInt16(txtCodigo.Text);
                    objdados = bd.RetornaDataSet(cp.codigo);
                    if (!objdados.HasRows)
                    {
                        MessageBox.Show("PRODUTO NÃO CADASTRADO!!!", "Pesquisa Produto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);

                    }
                    else
                    {
                        objdados.Read();
                        nome.Text = objdados["PRODUTO"].ToString();
                        desc.Text = objdados["DESCRIÇÃO"].ToString();
                        valor.Text = objdados["PREÇO UNITÁRIO"].ToString();
                        For.Text = objdados["FORNECEDOR"].ToString();
                    }
                    if (!objdados.IsClosed) { objdados.Close(); }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "*** ERRO DE PROCESSAMENTO ***",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
                public void Limpar()
            {
                txtCodigo.Clear();
                nome.Text = string.Empty;
                desc.Text = string.Empty;
                valor.Text = string.Empty;
                For.Text = string.Empty;
                txtCodigo.Focus();


            }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpar() ;
        }

        private void Pesquisar_Click(object sender, EventArgs e)
        {
            this.Pesq();
        }

        private void Cancelar_Click(object sender, EventArgs e)
        {
            this.Limpar();
        }

        private void Fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
        }
    

