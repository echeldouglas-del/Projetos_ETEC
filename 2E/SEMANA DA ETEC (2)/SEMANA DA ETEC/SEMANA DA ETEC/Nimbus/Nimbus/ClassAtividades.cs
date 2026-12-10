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
    internal class ClassAtividades
    {
        private string materia;
        private string nomeatt;
        private string descricao;
        private DateTime inicio;
        private DateTime fim;

        public string Materia
        {
            get { return materia; }
            set { materia = value; }
        }
        public string Nomeatt
        {
            get { return nomeatt; }
            set { nomeatt = value; }
        }
        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }
        public DateTime Inicio
        {
            get { return inicio; }
            set { inicio = value; }
        }
        public DateTime Fim
        {
            get { return fim; }
            set { fim = value; }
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
