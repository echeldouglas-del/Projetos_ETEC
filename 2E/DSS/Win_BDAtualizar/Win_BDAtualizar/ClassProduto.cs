using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Win_BDAtualizar
{
    internal class ClassProduto
    {
        private int Cod;
        private string nome;
        private string descricao;
        private decimal valor;
        private int fornecedor;

        public int codigo
        {
            get { return Cod; }
            set { Cod = value; }
        }
        public string Produto
        {
            get { return nome; }
            set { nome = value; }
        }
        public string Desc
        {
            get { return descricao; }
            set { descricao = value; }
        }
        public decimal Value
        {
            get { return valor; }
            set { valor = value; }
        }
        public int For
        {
            get { return fornecedor; }
            set { fornecedor = value; }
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
