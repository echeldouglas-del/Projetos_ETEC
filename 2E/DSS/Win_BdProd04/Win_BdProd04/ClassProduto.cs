using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_BdProd04
{
    internal class ClassProduto
    {
        private int Cod;
        private string Prod;
        private string Desc;
        private decimal Valor;
        private int For;

        public int Codigo
        {
            get { return Cod; }
            set { Cod = value; }
        }

        public string Produto
        {
            get { return Prod; }
            set { Prod = value; }
        }

        public string Descricao
        {
            get { return Desc; }
            set { Desc = value; }
        }

        public decimal ValorProd
        {
            get { return Valor; }
            set { Valor = value; }
        }

        public int Fornecedor
        {
            get { return For; }
            set { For = value; }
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
