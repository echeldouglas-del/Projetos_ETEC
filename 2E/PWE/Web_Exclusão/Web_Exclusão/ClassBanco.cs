using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;

namespace Web_Exclusão
{
    public class ClassBanco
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
        public void ExecutaComandoExcluirParam(MySqlParameter aCodprod)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Exclui_Produto";
                cmdComando.Parameters.AddWithValue("@cod", aCodprod);
                cmdComando.Connection = ocon;
                cmdComando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmdComando.Parameters.Clear();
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
                cmdComando.Parameters.AddWithValue("@cod", codigo);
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