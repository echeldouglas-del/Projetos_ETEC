using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient;

namespace Win_BD02
{
    public class ClassProduto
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
            get { return Descricao; }
            set { Descricao = value; }
        }

        public decimal ValorProd
        {
            get { return ValorProd; }
            set { ValorProd = value; }
        }

        public int Fornecedor
        {
            get { return Fornecedor; }
            set { Fornecedor = value; }
        }
    }
}