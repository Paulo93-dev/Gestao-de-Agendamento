using System;
using System.Collections.Generic;
using System.Linq;

namespace MedManager
{
    // 1. DEFINIÇÃO DA ENTIDADE (MODELO)
    public class Paciente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Especialidade { get; set; }

        public Paciente(int id, string nome, int idade, string especialidade)
        {
            Id = id;
            Nome = nome;
            Idade = idade;
            Especialidade = especialidade;
        }

        public override string ToString()
        {
            return $"[ID: {Id}] {Nome.PadRight(20)} | Idade: {Idade} | Especialidade: {Especialidade}";
        }
    }

    // 2. LÓGICA PRINCIPAL DO SISTEMA
    class Program
    {
        // Lista em memória (Simula uma base de dados)
        static List<Paciente> baseDadosPacientes = new List<Paciente>();
        static int contadorId = 1;

        static void Main(string[] args)
        {
            bool sistemaAtivo = true;

            while (sistemaAtivo)
            {
                MostrarMenu();
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        RegistarPaciente();
                        break;
                    case "2":
                        ListarPacientes();
                        break;
                    case "3":
                        ProcurarPaciente();
                        break;
                    case "4":
                        sistemaAtivo = false;
                        Console.WriteLine("Encerrando sistema... Até breve!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Precione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("      MEDMANAGER - GESTÃO DE CLÍNICA   ");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Registar Novo Paciente");
            Console.WriteLine("2. Listar Todos os Pacientes");
            Console.WriteLine("3. Procurar Paciente por ID");
            Console.WriteLine("4. Sair");
            Console.Write("\nSelecione uma opção: ");
        }

        static void RegistarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- NOVO REGISTO ---");

            Console.Write("Nome do Paciente: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            if (!int.TryParse(Console.ReadLine(), out int idade))
            {
                Console.WriteLine("Erro: Idade deve ser um número.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Especialidade (1-Geral, 2-Pediatria, 3-Cardiologia): ");
            string espInput = Console.ReadLine();
            string especialidade = espInput switch
            {
                "1" => "Clínica Geral",
                "2" => "Pediatria",
                "3" => "Cardiologia",
                _ => "Não Definida"
            };

            // Criar objeto e adicionar à lista
            Paciente novo = new Paciente(contadorId++, nome, idade, especialidade);
            baseDadosPacientes.Add(novo);

            Console.WriteLine("\nPaciente registado com sucesso!");
            Console.WriteLine("Precione qualquer tecla para voltar ao menu.");
            Console.ReadKey();
        }

        static void ListarPacientes()
        {
            Console.Clear();
            Console.WriteLine("--- LISTAGEM DE PACIENTES ---");

            if (baseDadosPacientes.Count == 0)
            {
                Console.WriteLine("Nenhum paciente registado no sistema.");
            }
            else
            {
                foreach (var p in baseDadosPacientes)
                {
                    Console.WriteLine(p.ToString());
                }
            }

            Console.WriteLine("\nPrecione qualquer tecla para voltar.");
            Console.ReadKey();
        }

        static void ProcurarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- PESQUISA POR ID ---");
            Console.Write("Introduza o ID do paciente: ");
            
            if (int.TryParse(Console.ReadLine(), out int idPesquisa))
            {
                var paciente = baseDadosPacientes.FirstOrDefault(p => p.Id == idPesquisa);

                if (paciente != null)
                {
                    Console.WriteLine("\nResultado encontrado:");
                    Console.WriteLine(paciente.ToString());
                }
                else
                {
                    Console.WriteLine("\nPaciente não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }

            Console.WriteLine("\nPrecione qualquer tecla para voltar.");
            Console.ReadKey();
        }
    }
}
