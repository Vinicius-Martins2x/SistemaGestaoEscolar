using System;

namespace GestaoEscolar.API.DTOs
{
    // O que o Scalar vai pedir (Super simples!)
    public class MatriculaCreateDTO
    {
        public int AlunoId { get; set; }
        public int TurmaId { get; set; }
    }

    // O que a API vai devolver limpo e organizado
    public class MatriculaResponseDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string AlunoNome { get; set; } = string.Empty;
        public int TurmaId { get; set; }
        public string TurmaNome { get; set; } = string.Empty;
        public DateOnly DataMatricula { get; set; }
    }
}