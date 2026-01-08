using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public FuncionarioController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios()
        {
            try
            {
                var funcionarios = await _context.Funcionarios.ToListAsync();

                if (funcionarios.Count == 0)
                    return NotFound(new { mensagem = "Nenhum funcionário encontrado." });

                return Ok(funcionarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar funcionários.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            try
            {
                var funcionario = await _context.Funcionarios.FindAsync(id);

                if (funcionario == null)
                    return NotFound(new { mensagem = $"Funcionário com ID {id} não encontrado." });

                return Ok(funcionario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar funcionário.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(Funcionario funcionario)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.Funcionarios.Add(funcionario);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetFuncionario), new { id = funcionario.Id }, funcionario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao criar funcionário.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFuncionario(int id, Funcionario funcionario)
        {
            try
            {
                if (id != funcionario.Id)
                    return BadRequest(new { mensagem = "O ID informado não corresponde ao funcionário enviado." });

                var existente = await _context.Funcionarios.FindAsync(id);
                if (existente == null)
                    return NotFound(new { mensagem = $"Funcionário com ID {id} não encontrado." });

                // Atualiza apenas os campos permitidos
                existente.Nome = funcionario.Nome;
                existente.EmailCorporativo = funcionario.EmailCorporativo;
                existente.Cargo = funcionario.Cargo;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao atualizar funcionário.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
            try
            {
                var funcionario = await _context.Funcionarios.FindAsync(id);
                if (funcionario == null)
                    return NotFound(new { mensagem = $"Funcionário com ID {id} não encontrado." });

                // Evita excluir funcionário com alugueis
                bool temAlugueis = await _context.Alugueis.AnyAsync(a => a.IdFuncionario == id);
                if (temAlugueis)
                    return BadRequest(new { mensagem = "Não é possível excluir este funcionário, pois ele está vinculado a aluguéis." });

                _context.Funcionarios.Remove(funcionario);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao excluir funcionário.", detalhe = ex.Message });
            }
        }

        // INNER JOIN
        [HttpGet("com-alugueis")]
        public async Task<IActionResult> GetFuncionariosComAlugueis()
        {
            try
            {
                var resultado = await _context.Funcionarios
                    .Include(f => f.Alugueis)
                    .Select(f => new
                    {
                        FuncionarioId = f.Id,
                        FuncionarioNome = f.Nome,
                        Cargo = f.Cargo,
                        TotalAlugueis = f.Alugueis.Count,
                        Alugueis = f.Alugueis.Select(a => new
                        {
                            a.Id,
                            a.DataDeRetirada,
                            a.DataDeDevolucao,
                            a.CustoTotal
                        })
                    })
                    .ToListAsync();

                if (resultado.Count == 0)
                    return NotFound(new { mensagem = "Nenhum funcionário com aluguéis encontrado." });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar funcionários com aluguéis.", detalhe = ex.Message });
            }
        }
    }
}
