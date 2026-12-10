using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Win_Exclusão
{
    internal class ClassBanco
    {
        string conexao = "server=localhost;" +
                       "user id=root;" +
                       "password=master;" +
                       "database=produtos";
        public MySqlConnection AbreBanco()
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
        public void Excluir(int aCodProd)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Exclui_Produto";
                cmdComando.Parameters.AddWithValue("@cod", aCodProd);
                cmdComando.Connection = ocon;

            }
            catch (MySqlException ex)
            {
                throw ex;
            }
        }
    }
}

