using System;
using System.Collections.Generic;
using System.Linq;

namespace ExemploCRUD
{
    public class Pessoa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int Idade { get; set; }
    }

    class Program
    {
        private static readonly List<Pessoa> pessoas = new();
        private static int nextId = 1;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Sistema de Cadastro ---");
                Console.WriteLine("1. Adicionar Pessoa");
                Console.WriteLine("2. Listar Pessoas");
                Console.WriteLine("3. Atualizar Pessoa");
                Console.WriteLine("4. Remover Pessoa");
                Console.WriteLine("5. Sair");
                Console.Write("Escolha uma opção: ");

                var input = (Console.ReadLine() ?? "").Trim();
                if (!int.TryParse(input, out int opcao))
                {
                    Console.WriteLine("Opção inválida. Pressione uma tecla...");
                    Console.ReadKey(true);
                    continue;
                }

                try
                {
                    switch (opcao)
                    {
                        case 1: AdicionarPessoa(); break;
                        case 2: ListarPessoas(); break;
                        case 3: AtualizarPessoa(); break;
                        case 4: RemoverPessoa(); break;
                        case 5: return;
                        default: Console.WriteLine("Opção inválida."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }

                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey(true);
            }
        }

        static void AdicionarPessoa()
        {
            Console.Write("Nome: ");
            var nome = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome não pode ser vazio.");

            Console.Write("Idade: ");
            if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int idade) || idade < 0)
                throw new ArgumentException("Idade inválida.");

            pessoas.Add(new Pessoa { Id = nextId++, Nome = nome, Idade = idade });
            Console.WriteLine("Pessoa adicionada com sucesso!");
        }

        static void ListarPessoas()
        {
            if (!pessoas.Any())
            {
                Console.WriteLine("Nenhuma pessoa cadastrada.");
                return;
            }

            Console.WriteLine("\n--- Lista de Pessoas ---");
            foreach (var p in pessoas)
                Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Idade: {p.Idade}");
        }

        static void AtualizarPessoa()
        {
            Console.Write("ID da pessoa a ser atualizada: ");
            if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int id))
                throw new ArgumentException("ID inválido.");

            var pessoa = pessoas.FirstOrDefault(p => p.Id == id);
            if (pessoa == null)
            {
                Console.WriteLine("Pessoa não encontrada.");
                return;
            }

            Console.Write("Novo nome (deixe em branco para manter): ");
            var novoNome = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(novoNome))
                pessoa.Nome = novoNome;

            Console.Write("Nova idade (deixe em branco para manter): ");
            var novaIdadeStr = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(novaIdadeStr))
            {
                if (!int.TryParse(novaIdadeStr, out int novaIdade) || novaIdade < 0)
                    throw new ArgumentException("Idade inválida.");
                pessoa.Idade = novaIdade;
            }

            Console.WriteLine("Pessoa atualizada com sucesso!");
        }

        static void RemoverPessoa()
        {
            Console.Write("ID da pessoa a ser removida: ");
            if (!int.TryParse((Console.ReadLine() ?? "").Trim(), out int id))
                throw new ArgumentException("ID inválido.");

            var pessoa = pessoas.FirstOrDefault(p => p.Id == id);
            if (pessoa == null)
            {
                Console.WriteLine("Pessoa não encontrada.");
                return;
            }

            pessoas.Remove(pessoa);
            Console.WriteLine("Pessoa removida com sucesso!");
        }
    }
}
