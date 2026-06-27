namespace GestaoEscolar.API.DTOs
{
    public class TurmaCreateDTO
    {
        // Adicione o Id aqui para ele aparecer no Scalar para você digitar:
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int AnoLetivo { get; set; }
        public int ProfessorId { get; set; }
    }

    public class TurmaResponseDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int AnoLetivo { get; set; }
        public int ProfessorId { get; set; }
        public string ProfessorNome { get; set; } = string.Empty;
    }
}