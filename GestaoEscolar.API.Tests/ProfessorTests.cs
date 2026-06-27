using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Models;
using GestaoEscolar.API.Data;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace GestaoEscolar.API.Tests
{
    public class ProfessorTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AtualizarProfessor_ComDadosValidos_DeveAtualizarProfessorNoBanco()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var professor = new Professor
            {
                Nome = "Antônio Carlos",
                CPF = "12345678901",
                Especialidade = "Física",
                DataContratacao = new DateOnly(2018, 7, 15)
            };
            context.Professores.Add(professor);
            await context.SaveChangesAsync();

            // Modificar os dados do professor
            professor.Nome = "Antônio Carlos da Silva";
            professor.Especialidade = "Física Avançada";

            // Act
            context.Professores.Update(professor);
            await context.SaveChangesAsync();

            // Assert
            var professorAtualizado = await context.Professores.FirstOrDefaultAsync(p => p.Id == professor.Id);
            Assert.NotNull(professorAtualizado);
            Assert.Equal("Antônio Carlos da Silva", professorAtualizado.Nome);
            Assert.Equal("Física Avançada", professorAtualizado.Especialidade);
        }

        [Fact]
        public async Task ListarTurmasPorProfessor_DeveRetornarTurmasCorretas()
        {
            // Arrange
            using var context = GetInMemoryDbContext();

            var professor1 = new Professor { Nome = "Professor A", CPF = "11111111111", Especialidade = "Matemática", DataContratacao = new DateOnly(2010, 1, 1) };
            var professor2 = new Professor { Nome = "Professor B", CPF = "22222222222", Especialidade = "Português", DataContratacao = new DateOnly(2011, 1, 1) };

            context.Professores.Add(professor1);
            context.Professores.Add(professor2);
            await context.SaveChangesAsync();

            var turma1 = new Turma { Id = 201, Nome = "Turma 1", AnoLetivo = 2024, ProfessorId = professor1.Id, Professor = professor1 };
            var turma2 = new Turma { Id = 202, Nome = "Turma 2", AnoLetivo = 2024, ProfessorId = professor1.Id, Professor = professor1 };
            var turma3 = new Turma { Id = 203, Nome = "Turma 3", AnoLetivo = 2024, ProfessorId = professor2.Id, Professor = professor2 };

            context.Turmas.Add(turma1);
            context.Turmas.Add(turma2);
            context.Turmas.Add(turma3);
            await context.SaveChangesAsync();

            // Act
            var turmasDoProfessor1 = await context.Turmas
                .Where(t => t.ProfessorId == professor1.Id)
                .ToListAsync();

            // Assert
            Assert.NotNull(turmasDoProfessor1);
            Assert.Equal(2, turmasDoProfessor1.Count);
            Assert.Contains(turmasDoProfessor1, t => t.Nome == "Turma 1");
            Assert.Contains(turmasDoProfessor1, t => t.Nome == "Turma 2");
            Assert.DoesNotContain(turmasDoProfessor1, t => t.Nome == "Turma 3");
        }
    }
}
