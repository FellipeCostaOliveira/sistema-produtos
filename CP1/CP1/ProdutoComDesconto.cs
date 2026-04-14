using System;
using System.Collections.Generic;
using System.Text;

namespace CP1.CP1
{
    class ProdutoComDesconto : Produto
    {
        public double Desconto { get; protected set; }

        
        public ProdutoComDesconto(string nome, double precoUnitario, int quantidade, double desconto)
            : base(nome, precoUnitario, quantidade)
        {
            this.Desconto = desconto;
        }

        
        public double CalcularCustoFinal()
        {
            double custoTotal = CalcularCustoTotal();

            if (custoTotal > 5000)
            {
                double custoFinal = custoTotal - (custoTotal * (Desconto / 100));
                return custoFinal;
            }
            else
            {
                return custoTotal;
            }
        }

        public void ExibirDetalhes()
        {
            double custoTotal = CalcularCustoTotal();
            double custoFinal = CalcularCustoFinal();

            Console.WriteLine("Produto: " + Nome);
            Console.WriteLine("Preco Unitario: " + PrecoUnitario.ToString("F2"));
            Console.WriteLine("Quantidade: " + Quantidade);
            Console.WriteLine("Custo Total: " + custoTotal.ToString("F2"));

            if (custoTotal > 5000)
            {
                Console.WriteLine("Desconto Aplicado: " + Desconto + "%");
            }
            else
            {
                Console.WriteLine("Sem desconto aplicado.");
            }

            Console.WriteLine("Custo Final: " + custoFinal.ToString("F2"));
        }
    }
}