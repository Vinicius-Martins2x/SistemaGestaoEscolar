using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Models;
using GestaoEscolar.API.Data;
using System;
using System.Threading.Tasks;

namespace GestaoEscolar.API.Tests
{
    public class MatriculaTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task MatricularAlunoEmTurma_ComDadosValidos_DeveCriarMatriculaCorretamente()
        {
            // Arrange
            using var context = GetInMemoryDbContext();

            var aluno = new Aluno { Nome = "Maria Oliveira", Matricula = "2023004", DataNascimento = new DateOnly(2004, 5, 10) };
            var professor = new Professor { Nome = "Carlos Souza", CPF = "11122233344", Especialidade = "Matemática", DataContratacao = new DateOnly(2020, 1, 1) };
            var turma = new Turma { Id = 101, Nome = "2º Ano C", AnoLetivo = 2024, Professor = professor };

            context.Alunos.Add(aluno);
            context.Professores.Add(professor);
            context.Turmas.Add(turma);
            await context.SaveChangesAsync();

            var matricula = new Matricula
            {
                AlunoId = aluno.Id,
                TurmaId = turma.Id,
                DataMatricula = new DateOnly(2024, 3, 1)
            };

            // Act
            context.Matriculas.Add(matricula);
            await context.SaveChangesAsync();

            // Assert
            var matriculaSalva = await context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Turma)
                .FirstOrDefaultAsync(m => m.Id == matricula.Id);

            Assert.NotNull(matriculaSalva);
            Assert.Equal(aluno.Id, matriculaSalva.AlunoId);
            Assert.Equal(turma.Id, matriculaSalva.TurmaId);
            Assert.Equal(new DateOnly(2024, 3, 1), matriculaSalva.DataMatricula);
            Assert.NotNull(matriculaSalva.Aluno);
            Assert.Equal("Maria Oliveira", matriculaSalva.Aluno.Nome);
            Assert.NotNull(matriculaSalva.Turma);
            Assert.Equal("2º Ano C", matriculaSalva.Turma.Nome);
        }

        [Fact]
        public async Task ExcluirMatricula_DeveRemoverApenasMatriculaMantendoAlunoETurma()
        {
            // Arrange
            using var context = GetInMemoryDbContext();

            var aluno = new Aluno { Nome = "Pedro Santos", Matricula = "2023005", DataNascimento = new DateOnly(2003, 8, 15) };
            var professor = new Professor { Nome = "Ana Costa", CPF = "55566677788", Especialidade = "Português", DataContratacao = new DateOnly(2019, 3, 10) };
            var turma = new Turma { Id = 102, Nome = "3º Ano A", AnoLetivo = 2024, Professor = professor };

            context.Alunos.Add(aluno);
            context.Professores.Add(professor);
            context.Turmas.Add(turma);
            await context.SaveChangesAsync();

            var matricula = new Matricula
            {
                AlunoId = aluno.Id,
                TurmaId = turma.Id,
                DataMatricula = new DateOnly(2024, 2, 1)
            };
            context.Matriculas.Add(matricula);
            await context.SaveChangesAsync();

            // Act
            context.Matriculas.Remove(matricula);
            await context.SaveChangesAsync();

            // Assert
            var matriculaRemovida = await context.Matriculas.FirstOrDefaultAsync(m => m.Id == matricula.Id);
            Assert.Null(matriculaRemovida);

            var alunoExistente = await context.Alunos.FirstOrDefaultAsync(a => a.Id == aluno.Id);
            Assert.NotNull(alunoExistente);

            var turmaExistente = await context.Turmas.FirstOrDefaultAsync(t => t.Id == turma.Id);
            Assert.NotNull(turmaExistente);
        }
    }
}
