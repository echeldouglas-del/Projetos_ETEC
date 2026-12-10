using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_BdProd04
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
                cmdComando.Parameters.AddWithValue("@cod", codigo);
                cmdComando.Connection = ocon;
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

        public void ExecutaComandoAlteraParam(List<MySqlParameter> colParam)
        {
            MySqlConnection ocon = new MySqlConnection();
            MySqlCommand cmdComando = new MySqlCommand();
            try
            {
                ocon = AbreBanco();
                cmdComando.CommandType = CommandType.StoredProcedure;
                cmdComando.CommandText = "Altera_Produto";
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
    }
 }
