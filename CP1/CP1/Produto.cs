using System;
using System.Collections.Generic;
using System.Text;

namespace CP1.CP1
{
    class Produto
    {
        public string Nome { get; protected set; }
        public double PrecoUnitario { get; protected set; }
        public int Quantidade { get; protected set; }

        public Produto(string nome, double precoUnitario, int quantidade)
        {
            this.Nome = nome;
            this.PrecoUnitario = precoUnitario;
            this.Quantidade = quantidade;
        }

        
        public double CalcularCustoTotal()
        {
            double custoTotal = PrecoUnitario * Quantidade;
            return custoTotal;
        }
    }
}