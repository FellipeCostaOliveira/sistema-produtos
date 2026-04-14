using System;
using System.Collections.Generic;
using System.Text;

namespace CP1.CP1
{
    class Principal
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Produto 1:");
            Console.Write("Nome: ");
            string nome1 = Console.ReadLine()!;

            Console.Write("Preco Unitario: ");
            double preco1 = double.Parse(Console.ReadLine()!);

            Console.Write("Quantidade: ");
            int quantidade1 = int.Parse(Console.ReadLine()!);

            Console.Write("Desconto: ");
            double desconto1 = double.Parse(Console.ReadLine()!);

            
            Console.WriteLine("\nProduto 2:");
            Console.Write("Nome: ");
            string nome2 = Console.ReadLine()!;

            Console.Write("Preco Unitario: ");
            double preco2 = double.Parse(Console.ReadLine()!);

            Console.Write("Quantidade: ");
            int quantidade2 = int.Parse(Console.ReadLine()!);

            Console.Write("Desconto: ");
            double desconto2 = double.Parse(Console.ReadLine()!);

            
            ProdutoComDesconto produto1 = new ProdutoComDesconto(nome1, preco1, quantidade1, desconto1);
            ProdutoComDesconto produto2 = new ProdutoComDesconto(nome2, preco2, quantidade2, desconto2);

            
            Console.WriteLine();
            produto1.ExibirDetalhes();
            Console.WriteLine();
            produto2.ExibirDetalhes();

            
            Console.WriteLine();
            if (produto1.CalcularCustoFinal() > produto2.CalcularCustoFinal())
            {
                Console.WriteLine("O produto com maior custo final e: " + produto1.Nome);
            }
            else if (produto2.CalcularCustoFinal() > produto1.CalcularCustoFinal())
            {
                Console.WriteLine("O produto com maior custo final e: " + produto2.Nome);
            }
            else
            {
                Console.WriteLine("Os dois produtos tem o mesmo custo final.");
            }
        }
    }

}
