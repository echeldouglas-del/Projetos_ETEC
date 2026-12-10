using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nimbus
{
    public partial class Cadastro : Form
    {
        ClassUsuario cu = new ClassUsuario();
        ClassBanco bd = new ClassBanco();
        MySqlDataReader objdados = null;

        public Cadastro()
        {
            InitializeComponent();
        }

        public void Cadastrar()
        {
            try
            {
                cu.Nome = txtNome.Text;
                objdados = bd.RetornaDataSet(cu.Nome);

                if (!objdados.HasRows)
                {
                    MessageBox.Show("Usuário já Cadastrado!!!",
                                    "*** CADASTRO DE USUÁRIOS ***",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Exclamation);
                    this.Limpar();

                    if (!objdados.IsClosed) { objdados.Close(); }
                }
                else
                {
                    cu.Nome = txtNome.Text;
                    cu.Senha = txtSenha.Text;
                    cu.Pontos = 0;
                    cu.Ofensiva = 0;
                    cu.Nivel = 0;

                    List<MySqlParameter> colParam = new List<MySqlParameter>();
                    MySqlParameter uNome = new MySqlParameter("@nome", MySqlDbType.VarChar);
                    MySqlParameter uSenha = new MySqlParameter("@senha", MySqlDbType.VarChar);
                    MySqlParameter uPontos = new MySqlParameter("@pontos", MySqlDbType.Int16);
                    MySqlParameter uOfensiva = new MySqlParameter("@ofensiva", MySqlDbType.Int16);
                    MySqlParameter uNivel = new MySqlParameter("@nivel", MySqlDbType.Int16);


                    uNome.Value = cu.Nome;
                    uSenha.Value = cu.Senha;
                    uPontos.Value = cu.Pontos;
                    uOfensiva.Value = cu.Ofensiva;
                    uNivel.Value = cu.Nivel;

                    colParam.Add(uNome);
                    colParam.Add(uSenha);
                    colParam.Add(uPontos);
                    colParam.Add(uOfensiva);
                    colParam.Add(uNivel);

                    bd.ExecutaComandoCadastroParam(colParam);
                    MessageBox.Show("Cadastro Realizado com Sucesso!!!",
                    "*** CADASTRO DE PRODUTO ***",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                    cu.LimparControles(this);
                    txtNome.Focus();


                }
            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Login()
        {
            try
            {
                cu.Nome = txtNome.Text;
                objdados = bd.RetornaDataSet(cu.Nome);
                
                    List<MySqlParameter> colParam = new List<MySqlParameter>();
                    MySqlParameter uNome = new MySqlParameter("@nome", MySqlDbType.VarChar);
                    MySqlParameter uSenha = new MySqlParameter("@senha", MySqlDbType.VarChar);

                if (!objdados.HasRows)
                {
                    MessageBox.Show("Usuário Não Cadastrado!!!",
                                    "*** LOGIN DE USUÁRIOS ***",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Exclamation);
                    this.Limpar();

                    if (!objdados.IsClosed) { objdados.Close(); }
                }
                else
                {
                    if (Convert.ToString(uNome.Value) == txtNome.Text && Convert.ToString(uSenha.Value) == txtSenha.Text)
                    {

                    }
                    else
                    {
                        MessageBox.Show("LOGIN OU SENHA INVÁLIDOS!!!",
                                    "*** LOGIN DE USUÁRIOS ***",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Exclamation);
                        this.Limpar();
                    }
                }

            }
            catch (Exception erro)
            {
                throw erro;
            }
        }
        public void Limpar()
        {
            txtNome.Clear();
            txtNome.Text = string.Empty;
            txtSenha.Text = string.Empty;


        }

        private void Cadastro_Load(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            this.Cadastrar();
            new Form1().Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Login();
        }
    }
}
