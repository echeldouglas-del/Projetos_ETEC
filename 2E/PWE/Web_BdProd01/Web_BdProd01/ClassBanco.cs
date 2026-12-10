using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient;

namespace Web_BdProd01
{
    public class ClassBanco
    {
        string conexao = "server=localhost; " +
                         "user id=root; " +
                         "password=master; " +
                         "database=produtos; ";

        private MySqlConnection AbreBanco()
        {
            MySqlConnection ocon = new MySqlConnection();
            ocon.ConnectionString = conexao;
            ocon.Open();
            return ocon;
        }
        public void FechaBanco(MySqlConnection ocon)
        {
            if (ocon.State == ConnectionState.Open)
            {
                ocon.Close();
            }
        }
        public MySqlDataReader RetornaDataSet()
        {
            MySqlConnection ocon = new MySqlConnection();
            try
            {
                ocon = AbreBanco();
                MySqlCommand cmdComando = new MySqlCommand();
                cmdComando.CommandType =
                    CommandType.StoredProcedure;
                cmdComando.CommandText = "Lista_Geral";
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