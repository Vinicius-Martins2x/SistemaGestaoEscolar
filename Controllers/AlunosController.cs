using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestaoEscolar.API.Data;
using GestaoEscolar.API.Models;

namespace GestaoEscolar.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AlunosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/alunos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunos()
        {
            return await _context.Alunos.ToListAsync();
        }

        // GET: api/alunos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aluno>> GetAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);

            if (aluno == null)
            {
                return NotFound(new { mensagem = "Aluno não encontrado." });
            }

            return Ok(aluno);
        }

        // POST: api/alunos
        [HttpPost]
        public async Task<ActionResult<Aluno>> PostAluno(Aluno aluno)
        {
            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAluno), new { id = aluno.Id }, aluno);
        }

        // 4. PUT: api/alunos/5 (Atualizar um aluno existente)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAluno(int id, Aluno aluno)
        {
            // Valida se o ID enviado na URL é o mesmo do corpo da requisição
            if (id != aluno.Id)
            {
                return BadRequest(new { mensagem = "O ID fornecido não coincide com o ID do aluno." });
            }

            // Avisa o Entity Framework que o objeto foi modificado
            _context.Entry(aluno).State = EntityState.Modified;

            try
            {
                // Guarda as alterações no PostgreSQL do Docker
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Caso duas pessoas tentem atualizar ao mesmo tempo ou o aluno tenha sido apagado
                if (!AlunoExists(id))
                {
                    return NotFound(new { mensagem = "Aluno não encontrado para atualização." });
                }
                else
                {
                    throw;
                }
            }

            // Retorna 24 No Content (padrão REST para atualizações bem-sucedidas sem retorno)
            return NoContent();
        }

        // 5. DELETE: api/alunos/5 (Eliminar um aluno)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound(new { mensagem = "Aluno não encontrado para exclusão." });
            }

            // Remove o registo do mapeamento do ORM
            _context.Alunos.Remove(aluno);
            
            // Aplica a remoção fisicamente no banco de dados
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = $"Aluno {aluno.Nome} removido com sucesso." });
        }

        // Método auxiliar para verificar se o aluno existe no banco
        private bool AlunoExists(int id)
        {
            return _context.Alunos.Any(e => e.Id == id);
        }
    }
}