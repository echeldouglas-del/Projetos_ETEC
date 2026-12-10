using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Win_BdProd01
{
    public class ClassBanco
    {
        string conexao = "server=localhost;" +
                        "user id=root;" +
                        "password=master;" +
                        "database=produtos";
        private MySqlConnection AbreBanco()
        {
            MySqlConnection ocon = new MySqlConnection(conexao);
            ocon.ConnectionString = conexao;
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
            MySqlConnection ocon = new MySqlConnection(conexao);
            try
            {
                ocon = AbreBanco();

                MySqlCommand cmdComando = new MySqlCommand();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Lista_geral";
                cmdComando.Connection = ocon;
                return cmdComando.ExecuteReader();
            }
            catch (MySqlException ex)
            {
                throw ex;
            }
        }
    }

}
