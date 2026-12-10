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

namespace Win_Exclusão
{
    public partial class Excluir : Form
    {
        ClassBanco bd = new ClassBanco();
        ClassProduto cp = new ClassProduto();
        public Excluir()
        {
            InitializeComponent();
        }

        private void Excluir_Load(object sender, EventArgs e)
        {

        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            List<MySqlParameter> colParam = new List<MySqlParameter>();
            MySqlParameter aCodProd = new MySqlParameter("@CODPROD", MySqlDbType.Int16);
            MySqlParameter aNomeProd = new MySqlParameter("@NOMEPROD", MySqlDbType.VarChar);
            MySqlParameter aDescricao = new MySqlParameter("@DESCPROD", MySqlDbType.VarChar);
            MySqlParameter aValor = new MySqlParameter("@VALOR", MySqlDbType.Decimal);
            MySqlParameter aFor = new MySqlParameter("@CODFOR", MySqlDbType.Int16);
            bd.Excluir(Convert.ToInt16(aCodProd));
        }
}
}
