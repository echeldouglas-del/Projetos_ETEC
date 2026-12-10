using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace Nimbus
{
    internal class ClassBanco
    {
        string conexao = "server=localhost;" +
                       "user id=root;" +
                       "password=master;" +
                       "database=cadastro";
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
        public MySqlDataReader RetornaDataSet(string Nome)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Pesq_Usuario";
                cmdComando.Parameters.AddWithValue("@nome", Nome);
                cmdComando.Connection = ocon;
                return cmdComando.ExecuteReader();

            }
            catch (MySqlException ex)
            {
                throw ex;
            }

        }
        public void ExecutaComandoCadastroParam(List<MySqlParameter> colParam)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "cadastrar";
                cmdComando.Parameters.AddWithValue("@List<MySqlParameter>", colParam);
                cmdComando.Connection = ocon;
                cmdComando.Parameters.AddRange(colParam.ToArray());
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
        /*public MySqlDataReader Login(List<MySqlParameter> colParam)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Login";
                cmdComando.Parameters.AddWithValue("@List<MySqlParameter>", colParam);
                cmdComando.Connection = ocon;
                return cmdComando.ExecuteReader();

            }
            catch (MySqlException ex)
            {
                throw ex;
            }

        }*/
    }
}
