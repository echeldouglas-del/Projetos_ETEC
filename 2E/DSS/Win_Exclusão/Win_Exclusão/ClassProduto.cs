using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_Exclusão
{
    internal class ClassProduto
    {
        private string cod;
        public string Cod
        {
            get { return cod; }
            set { cod = value; }
        }
        public void LimparControles(Control con)
        {
            foreach (Control caixa in con.Controls)
            {
                if (caixa is TextBox)
                {
                    ((TextBox)caixa).Clear();
                }

                /* if (caixa is MaskedTextBox)
                 {
                     ((MaskedTextBox)caixa).Clear();
                 }*/
                else
                {
                    LimparControles(caixa);
                }
            }
        }
    }
}
