using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace GestaoEscolar.API.Models
{
    public class Turma
    {
       [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty; // Ex: "1º Ano B", "9º Ano A"
        public int AnoLetivo { get; set; } // Ex: 2026

        // Relacionamento: Uma Turma tem um Professor responsável
        public int ProfessorId { get; set; }
        public Professor? Professor { get; set; }
    }
}