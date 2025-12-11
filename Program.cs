using System;
using System.IO;
using System.Collections.Generic;

namespace GerenciadorContatos
{
    class Program
    {        
        private static string nomeArquivo = "contatos.txt";

        static void Main(string[] args)
        {
            Console.WriteLine("📞 === GERENCIADOR DE CONTATOS === 📞\n");

            // Menu principal
            while (true)
            {
                ExibirMenu();
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarContato();
                        break;
                    case "2":
                        ListarContatos();
                        break;
                    case "3":
                        Console.WriteLine("\n✅ Encerrando programa...");
                        return;
                    default:
                        Console.WriteLine("\n❌ Opção inválida! Tente novamente.\n");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
               
        /// Exibe o menu de opções
        
        static void ExibirMenu()
        {
            Console.WriteLine("=== Gerenciador de Contatos ===");
            Console.WriteLine("1 - Adicionar novo contato");
            Console.WriteLine("2 - Listar contatos cadastrados");
            Console.WriteLine("3 - Sair");
            Console.Write("\nEscolha uma opção: ");
        }
                
        // Adiciona um novo contato ao sistema
        
        static void AdicionarContato()
        {
            Console.WriteLine("\n=== ADICIONAR NOVO CONTATO ===");

            try
            {
                // Solicita dados do contato
                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nome))
                {
                    Console.WriteLine("❌ Nome não pode estar vazio!");
                    return;
                }

                Console.Write("Telefone: ");
                string telefone = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(telefone))
                {
                    Console.WriteLine("❌ Telefone não pode estar vazio!");
                    return;
                }

                Console.Write("Email: ");
                string email = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(email))
                {
                    Console.WriteLine("❌ Email não pode estar vazio!");
                    return;
                }

                // Validação de email
                if (!email.Contains("@") || !email.Contains("."))
                {
                    Console.WriteLine("❌ Email deve conter @ e um domínio válido!");
                    return;
                }

                // Cria o contato
                Contato novoContato = new Contato(nome, telefone, email);

                // Salva no arquivo
                if (SalvarContatoNoArquivo(novoContato))
                {
                    Console.WriteLine("\n✅ Contato cadastrado com sucesso!");
                }
                else
                {
                    Console.WriteLine("\n❌ Erro ao salvar contato!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro inesperado: {ex.Message}");
            }
        }

        // Lista todos os contatos cadastrados
        
        static void ListarContatos()
        {
            Console.WriteLine("\n=== CONTATOS CADASTRADOS ===");

            // Lê contatos do arquivo
            List<Contato> contatos = LerContatosDoArquivo();

            if (contatos.Count == 0)
            {
                Console.WriteLine("Nenhum contato cadastrado.");
                return;
            }

            Console.WriteLine($"\nContatos cadastrados:\n");

            // Exibe todos os contatos
            for (int i = 0; i < contatos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {contatos[i].ToString()}");
            }

            Console.WriteLine($"\nTotal de contatos: {contatos.Count}");
        }
                
        // Salva um contato no arquivo
        
        static bool SalvarContatoNoArquivo(Contato contato)
        {
            try
            {
                // Usa AppendText para não sobrescrever o arquivo
                using (StreamWriter writer = File.AppendText(nomeArquivo))
                {
                    writer.WriteLine(contato.ToFileFormat());
                }
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("❌ Erro: Sem permissão para escrever no arquivo.");
                return false;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("❌ Erro: Diretório não encontrado.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"❌ Erro de E/S: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro inesperado ao salvar: {ex.Message}");
                return false;
            }
        }
       
        // Lê todos os contatos do arquivo
        
        static List<Contato> LerContatosDoArquivo()
        {
            List<Contato> contatos = new List<Contato>();

            try
            {
                // Verifica se o arquivo existe
                if (!File.Exists(nomeArquivo))
                {
                    return contatos; // Retorna lista vazia se arquivo não existe
                }

                // Lê todas as linhas do arquivo usando StreamReader
                using (StreamReader reader = new StreamReader(nomeArquivo))
                {
                    string linha;
                    while ((linha = reader.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(linha))
                        {
                            Contato contato = Contato.FromFileFormat(linha);
                            if (contato != null)
                            {
                                contatos.Add(contato);
                            }
                        }
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("❌ Erro: Sem permissão para ler o arquivo.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("ℹ️ Arquivo de contatos não encontrado. Será criado ao adicionar o primeiro contato.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("❌ Erro: Diretório não encontrado.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"❌ Erro de E/S ao ler arquivo: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro inesperado ao ler arquivo: {ex.Message}");
            }

            return contatos;
        }
    }
}