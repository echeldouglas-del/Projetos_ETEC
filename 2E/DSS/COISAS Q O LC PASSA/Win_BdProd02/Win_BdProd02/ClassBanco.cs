using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Win_BdProd02
{
    internal class ClassBanco
    {
        string conexao = "server=localhost;" +
                        "user id=root;" +
                        "password=master;" +
                        "database=produtos;";

        private MySqlConnection AbreBanco()
        {
            MySqlConnection ocon = new MySqlConnection(conexao);
            ocon.Open();
            return ocon;
        }

        public void FechaBanco(MySqlConnection ocon)
        {
            if (ocon.State == ConnectionState.Open)
            {
                ocon.Clone();
            }

        }

        public MySqlDataReader RetornaDataSet(int codigo)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Pesq_Produto";
                cmdComando.Parameters.AddWithValue("@cod",codigo);
                cmdComando.Connection = ocon;
                return cmdComando.ExecuteReader();
            }
            catch (MySqlException ex)
            {
                throw ex;
            }
            finally
            {
                this.FechaBanco(ocon);
            }

          
        }
    }
}
