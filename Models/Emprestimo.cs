using System;

namespace SistemaBiblioteca.Models
{
    public class Emprestimo
    {
        public int Id { get; set; } 
        
        public DateTime DataRetirada { get; set; } = DateTime.Now; 
        public DateTime DataDevolucaoPrevista { get; set; } = DateTime.Now.AddDays(7); 
        
        public DateTime? DataDevolucaoReal { get; set; } 
        
        public bool Devolvido { get; set; } = false; 

        public int LivroId { get; set; }
        public Livro? Livro { get; set; }
    }
}