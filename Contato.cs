using System;

namespace GerenciadorContatos
{
    public class Contato
    {
        public string Nome { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
               
        // Construtor da classe Contato
       
        public Contato(string nome, string telefone, string email)
        {
            Nome = nome;
            Telefone = telefone;
            Email = email;
        }
         // Converte o contato para formato de arquivo (CSV)
        
        public string ToFileFormat()
        {
            return $"{Nome},{Telefone},{Email}";
        }
        // Cria um contato a partir de uma linha do arquivo
       
        public static Contato FromFileFormat(string linha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(linha))
                {
                    return null;
                }

                string[] partes = linha.Split(',');

                if (partes.Length != 3)
                {
                    return null;
                }

                string nome = partes[0].Trim();
                string telefone = partes[1].Trim();
                string email = partes[2].Trim();

                return new Contato(nome, telefone, email);
            }
            catch
            {
                return null;
            }
        }

        // Exibe as informações do contato formatadas
        
        public override string ToString()
        {
            return $"Nome: {Nome} | Telefone: {Telefone} | Email: {Email}";
        }
    }
}