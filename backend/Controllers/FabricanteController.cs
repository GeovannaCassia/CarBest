using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FabricanteController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public FabricanteController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fabricante>>> GetFabricantes()
        {
            try
            {
                var fabricantes = await _context.Fabricantes.ToListAsync();
                return Ok(fabricantes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar fabricantes.", detalhe = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Fabricante>> GetFabricante(int id)
        {
            try
            {
                var fabricante = await _context.Fabricantes.FindAsync(id);
                if (fabricante == null)
                    return NotFound(new { mensagem = $"Fabricante com ID {id} não encontrado." });

                return Ok(fabricante);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar fabricante.", detalhe = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Fabricante>> PostFabricante(Fabricante fabricante)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _context.Fabricantes.Add(fabricante);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetFabricante), new { id = fabricante.Id }, fabricante);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao criar fabricante.", detalhe = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFabricante(int id, Fabricante fabricante)
        {
            try
            {
                if (id != fabricante.Id)
                    return BadRequest(new { mensagem = "ID informado não corresponde ao fabricante enviado." });

                var existente = await _context.Fabricantes.FindAsync(id);
                if (existente == null)
                    return NotFound(new { mensagem = $"Fabricante com ID {id} não encontrado." });

                // Atualiza apenas os campos permitidos
                existente.Nome = fabricante.Nome;
                existente.Origem = fabricante.Origem;
                existente.AnoDeFundação = fabricante.AnoDeFundação;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao atualizar fabricante.", detalhe = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFabricante(int id)
        {
            try
            {
                var fabricante = await _context.Fabricantes.FindAsync(id);
                if (fabricante == null)
                    return NotFound(new { mensagem = $"Fabricante com ID {id} não encontrado." });

                _context.Fabricantes.Remove(fabricante);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro inesperado ao excluir fabricante.", detalhe = ex.Message });
            }
        }

        // RIGHT JOIN
        [HttpGet("fabricantes-veiculos-alugados")]
        public async Task<IActionResult> GetFabricantesComVeiculosAlugados()
        {
            try
            {
                var resultado = await (
                    from f in _context.Fabricantes
                    join v in _context.Veiculos on f.Id equals v.IdDFabricante into veiculosGroup
                    from vg in veiculosGroup.DefaultIfEmpty()
                    join a in _context.Alugueis on vg.Id equals a.IdVeiculo into alugueisGroup
                    from ag in alugueisGroup.DefaultIfEmpty()
                    where ag != null // filtra apenas os veículos que realmente foram alugados
                    select new
                    {
                        Fabricante = f.Nome,
                        Veiculo = vg != null ? vg.Modelo : "Nenhum veículo cadastrado",
                        DataAluguel = ag.DataDeRetirada,
                        ClienteId = ag.IdCliente
                    }
                ).ToListAsync();

                if (resultado.Count == 0)
                    return NotFound(new { mensagem = "Nenhum fabricante com veículos alugados encontrado." });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar fabricantes e veículos alugados.", detalhe = ex.Message });
            }
        }
    }
}
