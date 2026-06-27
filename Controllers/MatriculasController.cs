using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Data;
using GestaoEscolar.API.Models;
using GestaoEscolar.API.DTOs;

namespace GestaoEscolar.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatriculasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/matriculas (Efetuar uma Matrícula)
        [HttpPost]
        public async Task<ActionResult<MatriculaResponseDTO>> PostMatricula(MatriculaCreateDTO dto)
        {
            // 1. Valida se o Aluno existe
            var aluno = await _context.Alunos.FindAsync(dto.AlunoId);
            if (aluno == null)
            {
                return NotFound(new { mensagem = $"Aluno com ID {dto.AlunoId} não foi encontrado." });
            }

            // 2. Valida se a Turma existe
            var turma = await _context.Turmas.FindAsync(dto.TurmaId);
            if (turma == null)
            {
                return NotFound(new { mensagem = $"Turma com ID {dto.TurmaId} não foi encontrada." });
            }

            // 3. Valida se o aluno já está matriculado nessa mesma turma
            var jaMatriculado = await _context.Matriculas
                .AnyAsync(m => m.AlunoId == dto.AlunoId && m.TurmaId == dto.TurmaId);
                
            if (jaMatriculado)
            {
                return BadRequest(new { mensagem = "Este aluno já está matriculado nesta turma." });
            }

            // 4. Cria a matrícula
            var matricula = new Matricula
            {
                AlunoId = dto.AlunoId,
                TurmaId = dto.TurmaId,
                DataMatricula = DateOnly.FromDateTime(DateTime.Now) // Data de hoje automática
            };

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            // 5. Monta o retorno limpo
            var response = new MatriculaResponseDTO
            {
                Id = matricula.Id,
                AlunoId = matricula.AlunoId,
                AlunoNome = aluno.Nome,
                TurmaId = matricula.TurmaId,
                TurmaNome = turma.Nome,
                DataMatricula = matricula.DataMatricula
            };

            return CreatedAtAction(nameof(GetMatriculaPorId), new { id = matricula.Id }, response);
        }

        // GET: api/matriculas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MatriculaResponseDTO>> GetMatriculaPorId(int id)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Turma)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null)
            {
                return NotFound(new { mensagem = "Matrícula não encontrada." });
            }

            var response = new MatriculaResponseDTO
            {
                Id = matricula.Id,
                AlunoId = matricula.AlunoId,
                AlunoNome = matricula.Aluno?.Nome ?? string.Empty,
                TurmaId = matricula.TurmaId,
                TurmaNome = matricula.Turma?.Nome ?? string.Empty,
                DataMatricula = matricula.DataMatricula
            };

            return Ok(response);
        }

        // GET: api/matriculas (Listar todas as matrículas)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MatriculaResponseDTO>>> GetMatriculas()
        {
            return await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Turma)
                .Select(m => new MatriculaResponseDTO
                {
                    Id = m.Id,
                    AlunoId = m.AlunoId,
                    AlunoNome = m.Aluno != null ? m.Aluno.Nome : string.Empty,
                    TurmaId = m.TurmaId,
                    TurmaNome = m.Turma != null ? m.Turma.Nome : string.Empty,
                    DataMatricula = m.DataMatricula
                })
                .ToListAsync();
        }
    }
}