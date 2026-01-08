using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ClienteController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            try
            {
                var clientes = await _context.Clientes.ToListAsync();
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar clientes.", detalhe = ex.Message });
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                    return NotFound(new { mensagem = $"Cliente com ID {id} não encontrado." });

                return Ok(cliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar cliente.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao criar cliente.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                    return NotFound(new { mensagem = $"Cliente com ID {id} não encontrado." });

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new { mensagem = "Erro ao excluir cliente. Verifique se há relacionamentos ativos.", detalhe = ex.InnerException?.Message ?? ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao excluir cliente.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            try
            {
                if (id != cliente.Id)
                    return BadRequest(new { mensagem = "ID informado não corresponde ao cliente enviado." });

                var existente = await _context.Clientes.FindAsync(id);
                if (existente == null)
                    return NotFound(new { mensagem = $"Cliente com ID {id} não encontrado." });

                // Atualiza campos permitidos
                existente.NomeCompleto = cliente.NomeCompleto;
                existente.Email = cliente.Email;
                existente.Telefone = cliente.Telefone;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new { mensagem = "Erro ao atualizar cliente.", detalhe = ex.InnerException?.Message ?? ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao atualizar cliente.", detalhe = ex.Message });
            }
        }

        //LEFT JOIN
        [HttpGet("clientes-e-alugueis")]
        public async Task<ActionResult<IEnumerable<object>>> GetClientesComOuSemAluguel()
        {
            try
            {
                var resultado = await _context.Clientes
                    .GroupJoin(
                        _context.Alugueis,
                        c => c.Id,
                        a => a.IdCliente,
                        (cliente, alugueis) => new
                        {
                            cliente.NomeCompleto,
                            cliente.CPF,
                            TotalDeAlugueis = alugueis.Count(),
                            Alugueis = alugueis.Select(a => new
                            {
                                a.Id,
                                a.DataDeRetirada,
                                a.DataDeDevolucao,
                                a.CustoTotal
                            })
                        })
                    .ToListAsync();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar clientes com aluguéis.", detalhe = ex.Message });
            }
        }
    }
}
