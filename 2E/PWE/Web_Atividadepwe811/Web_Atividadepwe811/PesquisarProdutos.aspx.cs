using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web_Atividadepwe811
{
    public partial class PesquisarProdutos : System.Web.UI.Page
    {
       ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        MySqlDataReader objdados = null;

        protected void Page_Load(object sender, EventArgs e)
        {

            //public void Pesq()

            try
            {
                cp.Codigo = Convert.ToInt16(txtCodigo.Text);
                objdados = bd.RetornaDataSet(cp.Codigo);
                if (!objdados.HasRows)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(),
                        "Pesquisa",
                        "swal('Pesquisa', " +
                        " 'Produto não Cadastrado!!!', 'error')",
                        true);
                    this.Limpar();
                }
                else
                {
                    objdados.Read();
                    lblProd.Text = objdados["PRODUTO"].ToString();
                    lblDesc.Text = objdados["DESCRIÇÃO"].ToString();
                    lblValor.Text = objdados["PREÇO UNITÁRIO"].ToString();
                    lblFor.Text = objdados["FORNECEDOR"].ToString();
                }
                if (!objdados.IsClosed)
                {
                    objdados.Close();
                }
            }
            catch (MySqlException)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(),
                                "erго",
                                "swal('Erro de Processamento', " +
                                "'A cadeia de caracteres não está em um formato correto!!!', 'error')",
                true);
            }

        }
            public void Limpar()
            {
                lblProd.Text = string.Empty;
                lblDesc.Text = string.Empty;
                lblValor.Text = string.Empty;
                lblFor.Text = string.Empty;
                txtCodigo.Focus();
            }
            protected void Page_Load(object sender, EventArgs e)
            {

            }

            protected void btnPesquisar_Click(object sender, EventArgs e)
            {
                this.Pesq();
            }

            protected void btnCancelar_Click(object sender, EventArgs e)
            {
                this.Limpar();
            }
        }
    }

    
