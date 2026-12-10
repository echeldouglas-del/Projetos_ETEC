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

namespace Bd_03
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
       
        public void incluir()
        {
            try
            {
                cp.codigo = Convert.ToInt16(txtCodigo.Text);
                objdados = bd.RetornaDataSet(cp.codigo);

                    if (objdados.HasRows)
                    {
                        MessageBox.Show("Produto já Cadastrado!!!",
                                        "*** INCLUSÃO DE PRODUTOS ***",
                                         MessageBoxButtons.OK,
                                         MessageBoxIcon.Exclamation);
                        this.Limpar();

                        if (!objdados.IsClosed) { objdados.Close(); }
                    }
                    else
                    {
                        cp.Produto = txtprod.Text;
                        cp.Desc = txtdesc.Text;
                        cp.Value = decimal.Parse(txtvalor.Text);
                        cp.For = int.Parse(txtfor.Text);

                        List<MySqlParameter> colParam = new List<MySqlParameter>();
                        MySqlParameter pCodProd = new MySqlParameter("@Cod", MySqlDbType.Int16);
                        MySqlParameter pNomeProd = new MySqlParameter("@prod", MySqlDbType.VarChar);
                        MySqlParameter pDescProd = new MySqlParameter("@descr", MySqlDbType.VarChar);
                        MySqlParameter pValor = new MySqlParameter("@valor", MySqlDbType.Decimal);
                        MySqlParameter pCodFor = new MySqlParameter("@codf", MySqlDbType.Int16);

                        pCodProd.Value = cp.codigo;
                        pNomeProd.Value = cp.Produto;
                        pDescProd.Value = cp.Desc;
                        pValor.Value = cp.Value;
                        pCodFor.Value = cp.For;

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
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        
        public void Limpar()
        {
            txtCodigo.Clear();
            txtprod.Text = string.Empty;
            txtdesc.Text = string.Empty;
            txtvalor.Text = string.Empty;
            txtfor.Text = string.Empty;
            txtCodigo.Focus();


        }
        
       

        private void Fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Cancelar_Click(object sender, EventArgs e)
        {
            cp.LimparControles(this);
            txtCodigo.Focus();
        }

        private void Pesquisar_Click(object sender, EventArgs e)
        {
            this.incluir();
        }
    }
}
