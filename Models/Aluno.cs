using System;

namespace GestaoEscolar.API.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;

        // O DateOnly salva nativamente no formato YYYY-MM-DD no banco 
        // e aceita/exibe perfeitamente a data limpa na API!
        public DateOnly DataNascimento { get; set; }
    }
}