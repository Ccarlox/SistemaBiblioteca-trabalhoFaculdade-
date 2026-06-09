using System.Collections.Generic;

namespace SistemaBiblioteca.Models
{
    public class Livro
    {
        public int Id { get; set; } // Chave primária automática
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty; 

        // Histórico de empréstimos desse livro
        public List<Emprestimo> Emprestimos { get; set; } = new();
    }
}