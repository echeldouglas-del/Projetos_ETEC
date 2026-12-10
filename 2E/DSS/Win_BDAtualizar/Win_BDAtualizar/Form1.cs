using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_BDAtualizar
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
        public void Altera()
        {
            cp.codigo = Convert.ToInt16(txtCodigo.Text);
            objdados = bd.RetornaDataSet(cp.codigo);

            cp.Produto = nome.Text;
            cp.Desc = desc.Text;
            cp.Value = decimal.Parse(valor.Text);
            cp.For = int.Parse(For.Text);

            List<MySqlParameter> colParam = new List<MySqlParameter>();
            MySqlParameter pCodProd = new MySqlParameter("@Cod", MySqlDbType.Int16);
            MySqlParameter pNomeProd = new MySqlParameter("@prod", MySqlDbType.VarChar);
            MySqlParameter pDescProd = new MySqlParameter("@descr", MySqlDbType.VarChar);
            MySqlParameter pValor = new MySqlParameter("@valor", MySqlDbType.Decimal);
            MySqlParameter pCodFor = new MySqlParameter("@codf", MySqlDbType.Int16);

            cp.codigo = pCodProd.Value;
            cp.Produto = pNomeProd.Value;
            cp.Desc = pDescProd.Value;
            cp.Value = pValor.Value;
            cp.For = pCodFor.Value;

            colParam.Add(pCodProd);
            colParam.Add(pNomeProd);
            colParam.Add(pDescProd);
            colParam.Add(pValor);
            colParam.Add(pCodFor);

            bd.ExecutaComandoIncluiParam(colParam);
            MessageBox.Show("Cadastro Realizado com Sucesso!!!",
            "*** CADASTRO DE PRODUTO ***",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

            cp.LimparControles(this);
            txtCodigo.Focus();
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
            Application.Exit();
        }

        private void Alterar_Click(object sender, EventArgs e)
        {
            this.Altera();
        }
    }
}
