using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nimbus
{
    internal class ClassUsuario
    {
        private string nome;
        private string senha;
        private decimal pontos;
        private int ofensiva;
        private int nivel;

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public string Senha
        {
            get { return senha; }
            set { senha = value; }
        }
        public decimal Pontos
        {
            get { return pontos; }
            set { pontos = value; }
        }
        public int Ofensiva
        {
            get { return ofensiva; }
            set { ofensiva = value; }
        }
        public int Nivel
        {
            get { return nivel; }
            set { nivel = value; }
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
