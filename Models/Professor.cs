using System;

namespace GestaoEscolar.API.Models
{
    public class Professor
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Especialidade { get; set; } = string.Empty; // Ex: Matemática, História
        public DateOnly DataContratacao { get; set; }
    }
}