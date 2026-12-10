using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;

namespace Win_BdProd01
{
    internal class ClassBanco
    {
        string conexao = "server=localhost;" +
                         "user id=root;" +
                         "password=master;" +
                         "database=produtos;";

        private MySqlConnection AbreBanco()
        {
            MySqlConnection ocon= new MySqlConnection(conexao);
            ocon.Open();    
            return ocon;
        }

        private void FechaBanco(MySqlConnection ocon)
        {
            if (ocon.State == ConnectionState.Open)
            {
                ocon.Close();
            }

        }

        public MySqlDataReader RetornaDataSet()
        {
            MySqlConnection ocon= new MySqlConnection(conexao);
            try
            {
                ocon=AbreBanco();
                MySqlCommand cmdComando = new MySqlCommand();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Lista_Geral";
                cmdComando.Connection=ocon;
                return cmdComando.ExecuteReader();
            }
            catch (MySqlException ex)
            {
                //throw ex;
                MessageBox.Show(ex.Message + "\n\nNenhuma conexão pôde ser feita porque a máquina de destino as recusou ativamente 127.0.0.1:3306",
                    "**** ERRO DE ACESSO ****",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return null;
        }
    }
}
