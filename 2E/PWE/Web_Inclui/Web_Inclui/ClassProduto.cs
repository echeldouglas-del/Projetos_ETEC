using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace Web_Inclui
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
    }
}
