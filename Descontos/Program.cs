using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Produto> produtos = new List<Produto>();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\n=== MENU ===");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Remover produto");
            Console.WriteLine("3 - Listar produtos com desconto");
            Console.WriteLine("0 - Sair");

            Console.Write("Opção: ");
            string opc = Console.ReadLine();

            try
            {
                switch (opc)
                {
                    case "1":
                        CadastrarProduto(produtos);
                        break;
                    case "2":
                        RemoverProduto(produtos);
                        break;
                    case "3":
                        ListarProdutos(produtos);
                        break;
                    case "0":
                        executando = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    static void CadastrarProduto(List<Produto> lista)
    {
        Console.WriteLine("\nTipo do produto:");
        Console.WriteLine("1 - Eletrônico");
        Console.WriteLine("2 - Alimento");
        Console.WriteLine("3 - Roupa");
        Console.Write("Escolha: ");
        string tipo = Console.ReadLine();

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Preço: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
            throw new Exception("Preço inválido.");

        Produto novo;

        switch (tipo)
        {
            case "1":
                novo = new Eletronico(nome, preco);
                break;
            case "2":
                novo = new Alimento(nome, preco);
                break;
            case "3":
                novo = new Roupa(nome, preco);
                break;
            default:
                throw new Exception("Tipo de produto inválido.");
        }

        lista.Add(novo);
        Console.WriteLine("Produto cadastrado!");
    }

    static void RemoverProduto(List<Produto> lista)
    {
        Console.Write("Digite o nome do produto para remover: ");
        string nome = Console.ReadLine();

        Produto p = lista.Find(x => x.Nome == nome);

        if (p == null)
            throw new Exception("Produto não encontrado.");

        lista.Remove(p);
        Console.WriteLine("Produto removido!");
    }

    static void ListarProdutos(List<Produto> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado.");
            return;
        }

        Console.WriteLine("\n--- PRODUTOS ---");
        foreach (var p in lista)
        {
            Console.WriteLine($"Nome: {p.Nome} | Preço original: R$ {p.Preco} | Com desconto: R$ {p.CalcularDesconto()}");
        }
    }
}
