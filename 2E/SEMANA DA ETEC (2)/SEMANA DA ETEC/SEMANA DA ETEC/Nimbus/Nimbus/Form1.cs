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
    public partial class Form1 : Form
    {
        ClassUsuario cu = new ClassUsuario();
        ClassBanco bd = new ClassBanco();
        ClassAtividades ca = new ClassAtividades();
        MySqlDataReader objdados = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDeslogar_Click(object sender, EventArgs e)
        {
            List<MySqlParameter> colParam = new List<MySqlParameter>();
            MySqlParameter aMateria = new MySqlParameter("@materia", MySqlDbType.VarChar);
            MySqlParameter aNomeatt = new MySqlParameter("@atividade", MySqlDbType.VarChar);
            MySqlParameter aDescricao = new MySqlParameter("@descricao", MySqlDbType.VarChar);
            MySqlParameter aInicio = new MySqlParameter("@data_inicio", MySqlDbType.Date);
            MySqlParameter aFim = new MySqlParameter("@data_final", MySqlDbType.Date);
            bd.Excluir(colParam);
            new Cadastro().Show();
            this.Hide();
        }

        private void Enviar_Click(object sender, EventArgs e)
        {
            Atividades();
        }
        private void Atividades()
        {
            try
            {
                ca.Nomeatt = materia.Text;
                objdados = bd.RetornaAtividade(ca.Nomeatt);

                if (objdados.HasRows)
                {
                    MessageBox.Show("Atividade já Cadastrada!!!",
                                    "*** CADASTRO DE ATIVIDADES ***",
                                     MessageBoxButtons.OK,
                                     MessageBoxIcon.Exclamation);
                    this.Limpar();

                    if (!objdados.IsClosed) { objdados.Close(); }
                }
                else
                {
                    objdados = null;
                    ca.Materia = materia.Text;
                    ca.Nomeatt = nome_att.Text;
                    ca.Descricao = descricao.Text;
                    ca.Inicio = Convert.ToDateTime(inicio.Text);
                    ca.Fim = Convert.ToDateTime(fim.Text);

                    List<MySqlParameter> colParam = new List<MySqlParameter>();
                    MySqlParameter aMateria = new MySqlParameter("@materia", MySqlDbType.VarChar);
                    MySqlParameter aNomeatt = new MySqlParameter("@atividade", MySqlDbType.VarChar);
                    MySqlParameter aDescricao = new MySqlParameter("@descricao", MySqlDbType.VarChar);
                    MySqlParameter aInicio = new MySqlParameter("@data_inicio", MySqlDbType.Date);
                    MySqlParameter aFim = new MySqlParameter("@data_final", MySqlDbType.Date);

                    aMateria.Value = ca.Materia;
                    aNomeatt.Value = ca.Nomeatt;
                    aDescricao.Value = ca.Descricao;
                    aInicio.Value = ca.Inicio;
                    aFim.Value = ca.Fim;

                    colParam.Add(aMateria);
                    colParam.Add(aNomeatt);
                    colParam.Add(aDescricao);
                    colParam.Add(aInicio);
                    colParam.Add(aFim);

                    bd.NovaAtividade(colParam);

                    MessageBox.Show("Atividade Cadastrada com Sucesso!!!",
                    "*** CADASTRO DE ATIVIDADE ***",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Atividade Já Cadastrada!!!",
                    "*** CADASTRO DE ATIVIDADE ***",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        public void Limpar()
        {
            materia.Text = string.Empty;
            nome_att.Text = string.Empty;
            descricao.Text = string.Empty;
            inicio.Text = string.Empty;
            fim.Text = string.Empty;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            inicio.Text = monthCalendar1.SelectionStart.ToShortDateString();
            fim.Text = monthCalendar1.SelectionEnd.ToShortDateString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            inicio.Text = monthCalendar1.SelectionStart.ToShortDateString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form3().Show();
            this.Hide();
        }
    }
}
