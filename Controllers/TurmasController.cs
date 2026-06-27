using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Data;
using GestaoEscolar.API.Models;
using GestaoEscolar.API.DTOs; // Importa os novos DTOs

namespace GestaoEscolar.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TurmasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TurmasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/turmas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TurmaResponseDTO>>> GetTurmas()
        {
            return await _context.Turmas
                .Include(t => t.Professor)
                .Select(t => new TurmaResponseDTO
                {
                    Id = t.Id,
                    Nome = t.Nome,
                    AnoLetivo = t.AnoLetivo,
                    ProfessorId = t.ProfessorId,
                    ProfessorNome = t.Professor != null ? t.Professor.Nome : "Sem Professor"
                })
                .ToListAsync();
        }

        // GET: api/turmas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TurmaResponseDTO>> GetTurma(int id)
        {
            var turma = await _context.Turmas
                .Include(t => t.Professor)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (turma == null)
            {
                return NotFound(new { mensagem = "Turma não encontrada." });
            }

            var response = new TurmaResponseDTO
            {
                Id = turma.Id,
                Nome = turma.Nome,
                AnoLetivo = turma.AnoLetivo,
                ProfessorId = turma.ProfessorId,
                ProfessorNome = turma.Professor != null ? turma.Professor.Nome : "Sem Professor"
            };

            return Ok(response);
        }

        // POST: api/turmas
        [HttpPost]
        public async Task<ActionResult<TurmaResponseDTO>> PostTurma(TurmaCreateDTO dto)
        {
            var professorExiste = await _context.Professores.AnyAsync(p => p.Id == dto.ProfessorId);
            if (!professorExiste)
            {
                return BadRequest(new { message = $"Não existe nenhum professor com o ID {dto.ProfessorId}." });
            }

            // Mapeia o DTO para a Entidade do Banco incluindo o Id manual
            var turma = new Turma
            {
                Id = dto.Id, // <-- Repassa o ID definido manualmente por você
                Nome = dto.Nome,
                AnoLetivo = dto.AnoLetivo,
                ProfessorId = dto.ProfessorId
            };

            _context.Turmas.Add(turma);
            await _context.SaveChangesAsync();

            // Carrega o professor para gerar a resposta
            await _context.Entry(turma).Reference(t => t.Professor).LoadAsync();

            var response = new TurmaResponseDTO
            {
                Id = turma.Id,
                Nome = turma.Nome,
                AnoLetivo = turma.AnoLetivo,
                ProfessorId = turma.ProfessorId,
                ProfessorNome = turma.Professor!.Nome
            };

            return CreatedAtAction(nameof(GetTurma), new { id = turma.Id }, response);
        }

        // DELETE: api/turmas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTurma(int id)
        {
            var turma = await _context.Turmas.FindAsync(id);
            if (turma == null)
            {
                return NotFound(new { mensagem = "Turma não encontrada." });
            }

            _context.Turmas.Remove(turma);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = $"Turma {turma.Nome} removida com sucesso." });
        }
    }
}