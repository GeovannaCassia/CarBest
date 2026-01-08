using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeiculoController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public VeiculoController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculos()
        {
            try
            {
                var veiculos = await _context.Veiculos
                    .Include(v => v.Fabricante)
                    .ToListAsync();

                if (veiculos.Count == 0)
                    return NotFound(new { mensagem = "Nenhum veículo encontrado." });

                return Ok(veiculos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar veículos.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Veiculo>> GetVeiculo(int id)
        {
            try
            {
                var veiculo = await _context.Veiculos
                    .Include(v => v.Fabricante)
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (veiculo == null)
                    return NotFound(new { mensagem = $"Veículo com ID {id} não encontrado." });

                return Ok(veiculo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar veículo.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Veiculo>> PostVeiculo(Veiculo veiculo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var fabricante = await _context.Fabricantes.FindAsync(veiculo.IdDFabricante);
                if (fabricante == null)
                    return BadRequest(new { mensagem = "Fabricante não encontrado. Cadastre o fabricante antes de criar o veículo." });

                _context.Veiculos.Add(veiculo);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetVeiculo), new { id = veiculo.Id }, veiculo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao criar veículo.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVeiculo(int id, Veiculo veiculo)
        {
            try
            {
                if (id != veiculo.Id)
                    return BadRequest(new { mensagem = "O ID informado não corresponde ao veículo enviado." });

                var existente = await _context.Veiculos.FindAsync(id);
                if (existente == null)
                    return NotFound(new { mensagem = $"Veículo com ID {id} não encontrado." });

                var fabricante = await _context.Fabricantes.FindAsync(veiculo.IdDFabricante);
                if (fabricante == null)
                    return BadRequest(new { mensagem = "Fabricante informado não existe." });

                // Atualiza os campos permitidos
                existente.Modelo = veiculo.Modelo;
                existente.AnoDeFabricacao = veiculo.AnoDeFabricacao;
                existente.IdDFabricante = veiculo.IdDFabricante;
                existente.Quilometragem = veiculo.Quilometragem;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao atualizar veículo.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeiculo(int id)
        {
            try
            {
                var veiculo = await _context.Veiculos.FindAsync(id);
                if (veiculo == null)
                    return NotFound(new { mensagem = $"Veículo com ID {id} não encontrado." });

                // Evita exclusão se o veículo estiver alugado
                bool veiculoEmUso = await _context.Alugueis.AnyAsync(a => a.IdVeiculo == id);
                if (veiculoEmUso)
                    return BadRequest(new { mensagem = "Não é possível excluir este veículo, pois ele está associado a um aluguel." });

                _context.Veiculos.Remove(veiculo);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao excluir veículo.", detalhe = ex.Message });
            }
        }


        // INNER JOIN
        [HttpGet("com-fabricante")]
        public async Task<ActionResult<IEnumerable<object>>> GetVeiculosComFabricante()
        {
            try
            {
                var veiculos = await _context.Veiculos
                    .Include(v => v.Fabricante)
                    .Select(v => new
                    {
                        v.Id,
                        v.Modelo,
                        v.AnoDeFabricacao,
                        Fabricante = v.Fabricante.Nome
                    })
                    .ToListAsync();

                if (veiculos.Count == 0)
                    return NotFound(new { mensagem = "Nenhum veículo encontrado." });

                return Ok(veiculos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar veículos com fabricante.", detalhe = ex.Message });
            }
        }
    }
}
