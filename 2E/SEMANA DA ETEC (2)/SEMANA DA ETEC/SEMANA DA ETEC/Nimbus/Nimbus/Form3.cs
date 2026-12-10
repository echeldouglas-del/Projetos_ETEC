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
    public partial class Form3 : Form
    {
        ClassBanco bd = new ClassBanco();
        MySqlDataReader objDados;
        
        public Form3()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            objDados = bd.AtividadeDataGrid();
            while (objDados.Read())
            {
                dgvDados.Rows.Add(objDados["Materia"].ToString(), 
                objDados["Atividade"].ToString(), 
                objDados["Descricao"].ToString(),
                    objDados["Data_inicio"].ToString(),
                    objDados["Data_final"].ToString());
            }
            if (!objDados.IsClosed)
            {
                objDados.Close();
            }
        }

        private void Home_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }
    }
}
