using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AluguelController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public AluguelController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluguel>>> GetAlugueis()
        {
            try
            {
                var alugueis = await _context.Alugueis.ToListAsync();
                return Ok(alugueis);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar os aluguéis.", detalhe = ex.Message });
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Aluguel>> GetAluguel(int id)
        {
            try
            {
                var aluguel = await _context.Alugueis.FindAsync(id);
                if (aluguel == null)
                    return NotFound(new { mensagem = $"Aluguel com ID {id} não encontrado." });

                return Ok(aluguel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar o aluguel.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Aluguel>> PostAluguel(Aluguel aluguel)
        {
            try
            {
                if (!_context.Veiculos.Any(v => v.Id == aluguel.IdVeiculo))
                    return BadRequest(new { mensagem = "Veículo inválido ou inexistente." });

                if (aluguel.DataDeDevolucao.HasValue && aluguel.DataDeDevolucao < aluguel.DataDeRetirada)
                    return BadRequest(new { mensagem = "A data de devolução não pode ser anterior à data de retirada." });

                _context.Alugueis.Add(aluguel);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetAluguel), new { id = aluguel.Id }, aluguel);
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(500, new { mensagem = "Erro ao salvar no banco de dados.", detalhe = dbEx.InnerException?.Message ?? dbEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao criar o aluguel.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Aluguel>> DeleteAluguel(int id)
        {
            try
            {
                var aluguel = await _context.Alugueis.FindAsync(id);
                if (aluguel == null)
                    return NotFound(new { mensagem = $"Aluguel com ID {id} não encontrado." });

                _context.Alugueis.Remove(aluguel);
                await _context.SaveChangesAsync();

                return Ok(new { mensagem = "Aluguel removido com sucesso." });
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir o aluguel do banco.", detalhe = dbEx.InnerException?.Message ?? dbEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao excluir o aluguel.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAluguel(int id, Aluguel aluguel)
        {
            try
            {
                if (id != aluguel.Id) return BadRequest();

                var existente = await _context.Alugueis.FindAsync(id);
                if (existente == null) return NotFound();

                // Atualiza só os campos permitidos
                existente.IdCliente = aluguel.IdCliente;
                existente.IdVeiculo = aluguel.IdVeiculo;
                existente.DataDeRetirada = aluguel.DataDeRetirada;
                existente.DataDeDevolucao = aluguel.DataDeDevolucao;
                existente.KMInicial = aluguel.KMInicial;
                existente.KMFinal = aluguel.KMFinal;
                existente.CustoDiario = aluguel.CustoDiario;
                existente.CustoTotal = aluguel.CustoTotal;

                await _context.SaveChangesAsync();
                return Ok(new { mensagem = "Aluguel atualizado com sucesso." });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar o aluguel.", detalhe = ex.Message });
            }
        }

        //INNER JOIN
        [HttpGet("detalhes")]
        public async Task<ActionResult<IEnumerable<object>>> GetAlugueisComDetalhes()
        {
            try {
                var resultado = await _context.Alugueis
                .Include(a => a.Cliente)
                .Include(a => a.Veiculo)
                .Select(a => new
                {
                    AluguelId = a.Id,
                    Cliente = a.Cliente != null ? a.Cliente.NomeCompleto : "Cliente não encontrado",
                    Veiculo = a.Veiculo != null ? a.Veiculo.Modelo : "Veículo não encontrado",
                    DataInicio = a.DataDeRetirada,
                    DataFim = a.DataDeDevolucao,
                    ValorTotal = a.CustoTotal
                })
                .ToListAsync();

                if (resultado == null || resultado.Count == 0)
                    return NotFound(new { mensagem = "Nenhum aluguel encontrado." });

                return Ok(resultado);

            } catch(Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar os detalhes dos aluguéis.", detalhe = ex.Message });

            }



        }
    }
}
